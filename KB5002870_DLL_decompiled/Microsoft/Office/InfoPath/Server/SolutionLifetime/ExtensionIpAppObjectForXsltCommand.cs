using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionIpAppObjectForXsltCommand
{
	internal ExtensionIpAppObjectForXsltCommand()
	{
	}

	public static object getmajorversion()
	{
		return GetMajorVersionInternal();
	}

	internal static int GetMajorVersionInternal()
	{
		XmlFormHost item = GlobalStorage.GetItem<XmlFormHost>(GlobalItems.XmlForm);
		switch (item.MainDocument.Solution.Information.MinimalClientToOpen)
		{
		case ClientVersion.InfoPath11:
		case ClientVersion.InfoPath11Sp1:
		case ClientVersion.InfoPath11Sp2:
			return 11;
		case ClientVersion.InfoPath12:
			return 12;
		case ClientVersion.InfoPath14:
			return 14;
		case ClientVersion.InfoPath15:
			return 15;
		default:
			return 99;
		}
	}
}
