using System;
using System.Collections.Generic;

namespace Refvalue.Util
{
    public class CookieChangedEventArgs : EventArgs
    {
        public IList<CookieItem> Cookies { get; }

        public CookieChangedEventArgs(IEnumerable<CookieItem> cookies)
        {
            Cookies = new List<CookieItem>(cookies);
        }
    }
}
