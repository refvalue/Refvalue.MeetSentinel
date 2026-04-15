using System;

namespace Refvalue.MeetSentinel.Services
{
    public interface ITrayService
    {
        event EventHandler? ConfigureClicked;
        event EventHandler? ExitClicked;
    }
}
