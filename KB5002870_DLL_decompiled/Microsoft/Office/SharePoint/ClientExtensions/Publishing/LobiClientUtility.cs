using System;
using System.Collections.Generic;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal static class LobiClientUtility
{
	internal const string Version14 = "14.0.0.0";

	internal const string Version15 = "15.0.0.0";

	internal const string Version16 = "16.0.0.0";

	internal const int MajorVerison14 = 14;

	internal const int MajorVerison15 = 15;

	internal const int MajorVerison16 = 16;

	internal const string DotNet35 = "3.5";

	internal const string DotNet40 = "4.0";

	internal const string DotNet45 = "4.0";

	internal const string DotNet20FrameworkVerison = "2.0.50727";

	internal const string DotNet40FrameworkVerison = "4.0.30319";

	internal const string DotNet45FrameworkVerison = "4.0.30319.17929";

	internal const string SqlCe35 = "3.5";

	internal const string SqlCe40 = "4.0";

	internal const int MinimumSupportedVersion = 14;

	internal const int CurrentVersion = 16;

	internal static IDictionary<int, LobiClientInfo> OfficeClientVersions = new Dictionary<int, LobiClientInfo>
	{
		{
			14,
			new LobiClientInfo
			{
				DotNetVersion = new Version("3.5"),
				DotNetRuntimeVersion = new Version("2.0.50727"),
				OfficeAssemblyVersion = new Version("14.0.0.0"),
				SqlCeVersion = new Version("3.5")
			}
		},
		{
			15,
			new LobiClientInfo
			{
				DotNetVersion = new Version("4.0"),
				DotNetRuntimeVersion = new Version("4.0.30319"),
				OfficeAssemblyVersion = new Version("15.0.0.0"),
				SqlCeVersion = new Version("4.0")
			}
		},
		{
			16,
			new LobiClientInfo
			{
				DotNetVersion = new Version("4.0"),
				DotNetRuntimeVersion = new Version("4.0.30319.17929"),
				OfficeAssemblyVersion = new Version("16.0.0.0"),
				SqlCeVersion = new Version("4.0")
			}
		}
	};

	internal static LobiClientInfo GetOfficeClientInfo(Version clientVersion)
	{
		LobiClientInfo lobiClientInfo = OfficeClientVersions[14];
		if (clientVersion == null)
		{
			return OfficeClientVersions[14];
		}
		if (clientVersion != null && OfficeClientVersions.ContainsKey(clientVersion.Major))
		{
			return OfficeClientVersions[clientVersion.Major];
		}
		if (clientVersion != null && clientVersion.Major > 16)
		{
			return OfficeClientVersions[16];
		}
		throw new ArgumentOutOfRangeException("clientVersion", "The client version specified is not supported");
	}

	internal static bool IsCurrentVersion(LobiClientInfo clientInfo)
	{
		if (clientInfo.OfficeAssemblyVersion.Major == 16)
		{
			return true;
		}
		return false;
	}

	internal static bool IsOfficeClientVersion14(LobiClientInfo clientInfo)
	{
		if (clientInfo.OfficeAssemblyVersion.Major == 14)
		{
			return true;
		}
		return false;
	}
}
