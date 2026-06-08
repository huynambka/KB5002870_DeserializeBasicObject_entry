using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

internal class SPS2SAppUtility
{
	[Flags]
	public enum DebugPropertySource
	{
		All = 3,
		Cookie = 2,
		Header = 1
	}

	internal static bool TryOpenWeb(Uri url, out SPSite site, out SPWeb web, out bool inSPContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsExceptionForLocalResource(Uri url, Exception ex)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsContextWeb(Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsUrlOfWeb(Uri uri, SPWeb web)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string GetRequestProperty(string name, DebugPropertySource source = DebugPropertySource.All)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Uri GetPersonalUrl(ref UserProfile profile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static Uri GetServerUrl(Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
