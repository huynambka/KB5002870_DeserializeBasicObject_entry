namespace Microsoft.SharePoint.Win32;

internal static class SPWin32ErrorHelper
{
	private const int FacilityWin32 = 7;

	internal static uint HresultFromWin32(uint errorCode)
	{
		return (errorCode & 0xFFFF) | 0x70000 | 0x80000000u;
	}
}
