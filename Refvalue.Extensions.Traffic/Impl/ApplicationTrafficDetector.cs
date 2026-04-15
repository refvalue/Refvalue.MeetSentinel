using System.ComponentModel;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using PacketDotNet;
using Refvalue.Util;
using SharpPcap;
using SharpPcap.LibPcap;

namespace Refvalue.Extensions.Traffic.Impl
{
    internal class ApplicationTrafficDetector : IApplicationTrafficDetector, IDisposable
    {
        private bool _disposedValue;
        private int _isZoomMeetingActive;
        private int _isTeamsMeetingActive;
        private int _is_googleMeetingActive;

        private Timer _timer;
        private ILiveDevice _device;
        private readonly Dictionary<string, ValueTuple<string, Action>> _keywordActionMapping;

        /// <summary>
        /// Occurs when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Indicates whether a Zoom meeting is active.
        /// </summary>
        public bool IsZoomMeetingActive => Interlocked.CompareExchange(ref _isZoomMeetingActive, 0, 0) != 0;

        /// <summary>
        /// Indicates whether a Mircosoft Teams meeting is active.
        /// </summary>
        public bool IsTeamsMeetingActive => Interlocked.CompareExchange(ref _isTeamsMeetingActive, 0, 0) != 0;

        /// <summary>
        /// Indicates whether a Google meeting is active.
        /// </summary>
        public bool IsGoogleMeetingActive => Interlocked.CompareExchange(ref _is_googleMeetingActive, 0, 0) != 0;

        /// <summary>
        /// Creates an instance.
        /// </summary>
        public ApplicationTrafficDetector()
        {
            var googleTuple = new ValueTuple<string, Action>(nameof(IsGoogleMeetingActive), () => Interlocked.Exchange(ref _is_googleMeetingActive, 1));

            _keywordActionMapping = new Dictionary<string, ValueTuple<string, Action>>(StringComparer.OrdinalIgnoreCase)
            {
                { "zoom.exe", (nameof(IsZoomMeetingActive), () => Interlocked.Exchange(ref _isZoomMeetingActive, 1)) },
                { "ms-teams.exe", (nameof(IsTeamsMeetingActive), () => Interlocked.Exchange(ref _isTeamsMeetingActive, 1)) },
                { "msedge.exe", googleTuple},
                { "chrome.exe", googleTuple},
                { "firefox.exe",googleTuple },
                { "opera.exe", googleTuple },
            };

            _timer = new Timer(OnTimerCallback);
            _timer.Change(0, 2000);

            _device = GetDefaultPcapDevice() ?? throw new InvalidOperationException("No suitable network device found for packet capture.");
            _device.OnPacketArrival += OnPacketArrival;
            _device.Open(DeviceModes.Promiscuous);
            _device.Filter = "udp and (portrange 8801-8810 or portrange 3478-3481)";
            _device.StartCapture();
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        private void OnTimerCallback(object? state)
        {
            void reset(string name, ref int flag)
            {
                if (Interlocked.Exchange(ref flag, 0) != 0)
                {
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
                }
            }

            reset(nameof(IsZoomMeetingActive), ref _isZoomMeetingActive);
            reset(nameof(IsTeamsMeetingActive), ref _isTeamsMeetingActive);
            reset(nameof(IsGoogleMeetingActive), ref _is_googleMeetingActive);
        }

        private void OnPacketArrival(object sender, PacketCapture e)
        {
            if (e.GetPacket() is RawCapture rawPacket)
            {
                var l2Packet = Packet.ParsePacket(rawPacket.LinkLayerType, rawPacket.Data);

                if (l2Packet.Extract<UdpPacket>() is UdpPacket udpPacket && NetUtil.GetUdpPortProcess([udpPacket.SourcePort, udpPacket.DestinationPort]) is Process process)
                {
                    using (process)
                    {
                        if (_keywordActionMapping.TryGetValue(process.MainModule?.ModuleName ?? string.Empty, out var setter))
                        {
                            setter.Item2.Invoke();
                            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(setter.Item1));
                        }
                    }
                }
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposedValue)
            {
                if (disposing)
                {
                }

                _device.Dispose();
                _disposedValue = true;
            }
        }

        private static LibPcapLiveDevice? GetDefaultPcapDevice()
        {
            string GetLocalIp()
            {
                using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, System.Net.Sockets.ProtocolType.IP);

                socket.Connect("1.1.1.1", 65530);

                return ((System.Net.IPEndPoint)socket.LocalEndPoint!).Address.ToString();
            }

            var localIp = GetLocalIp();

            return LibPcapLiveDeviceList.Instance.FirstOrDefault(dev =>
                dev.Addresses.Any(a =>
                    a.Addr?.ipAddress != null &&
                    a.Addr.ipAddress.AddressFamily == AddressFamily.InterNetwork &&
                    a.Addr.ipAddress.ToString() == localIp
                )
            );
        }

        ~ApplicationTrafficDetector()
        {
            Dispose(disposing: false);
        }
    }
}
