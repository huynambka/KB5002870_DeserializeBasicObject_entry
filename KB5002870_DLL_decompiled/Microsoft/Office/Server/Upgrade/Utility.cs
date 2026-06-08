using System;
using System.Diagnostics;
using System.Reflection;

namespace Microsoft.Office.Server.Upgrade;

internal class Utility
{
	private static Version s_verCurrentBuild;

	internal static Version CurrentBuildVersion
	{
		get
		{
			if (null == s_verCurrentBuild)
			{
				s_verCurrentBuild = new Version(FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion);
			}
			return s_verCurrentBuild;
		}
	}
}
