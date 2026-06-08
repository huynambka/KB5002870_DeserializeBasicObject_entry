using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionUserObjectForXsltCommand
{
	internal ExtensionUserObjectForXsltCommand()
	{
	}

	public static object get_username()
	{
		return GetUserNameInternal();
	}

	internal static string GetUserNameInternal()
	{
		return GlobalStorage.GetItem<XmlFormHost>(GlobalItems.XmlForm)?.MainDocument.CachedUserName;
	}
}
