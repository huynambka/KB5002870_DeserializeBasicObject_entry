using System;

namespace Microsoft.SharePoint.Win32
{
	// Token: 0x020024A6 RID: 9382
	internal static class SPWin32ErrorHelper
	{
		// Token: 0x06016EF9 RID: 93945 RVA: 0x008BF596 File Offset: 0x008BD796
		internal static uint HresultFromWin32(uint errorCode)
		{
			return (errorCode & 65535U) | 458752U | 2147483648U;
		}

		// Token: 0x0400EEBA RID: 61114
		private const int FacilityWin32 = 7;
	}
}
