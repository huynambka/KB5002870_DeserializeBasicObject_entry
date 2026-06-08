using System;

namespace Microsoft.SharePoint.Publishing.Fields;

internal delegate bool EditOrDropUrlsDelegate(IntPtr unusedPointer, int tag, int arg, ref bool drop, ref bool free, IntPtr urlIn, int urlInLength, ref IntPtr urlOut, ref int urlOutLength);
