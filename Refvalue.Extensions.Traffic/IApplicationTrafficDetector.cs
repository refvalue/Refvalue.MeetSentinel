using System.ComponentModel;

namespace Refvalue.Extensions.Traffic
{
    /// <summary>
    /// Provides traffic detection methods for arbitrary applications.
    /// </summary>
    public interface IApplicationTrafficDetector : INotifyPropertyChanged
    {
        /// <summary>
        /// Checks whether a zoom meeting is active.
        /// </summary>
        bool IsZoomMeetingActive { get; }

        /// <summary>
        /// Checks whether a Microsoft Teams meeting is active.
        /// </summary>
        bool IsTeamsMeetingActive { get; }

        /// <summary>
        /// Checks whether a Google meeting is active.
        /// </summary>
        bool IsGoogleMeetingActive { get; }
    }
}
