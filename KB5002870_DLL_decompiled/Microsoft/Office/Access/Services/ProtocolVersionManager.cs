using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal static class ProtocolVersionManager
{
	private static IList<Version> s_serverSupportedVersions;

	internal static IList<Version> ServerSupportedVersions
	{
		get
		{
			if (s_serverSupportedVersions == null)
			{
				s_serverSupportedVersions = GetServerSupportedProtocolVersions();
			}
			return s_serverSupportedVersions;
		}
	}

	internal static Version GetBestCompatibleVersion(IEnumerable<string> protocolVersionOptions)
	{
		Version version = protocolVersionOptions.Select((string s) => Version.Parse(s)).Intersect(ServerSupportedVersions).Max();
		if (version == null)
		{
			string text = string.Join("; ", protocolVersionOptions);
			ULS.SendTraceTag(872463u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "No compatible version found. ProtocolVersionOptions='{0}'.", text);
			throw new VersioningException(AccessServerMessageId.ServerNotCompatibleWithClient, text);
		}
		return version;
	}

	internal static void EnsureApplicationSupportsVersion(string requestProtocolVersion)
	{
		if (!Version.TryParse(requestProtocolVersion, out var result) || !ServerSupportedVersions.Contains(result))
		{
			ULS.SendTraceTag(2406423u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "The server does not support the ProtocolVersion {0} in the request.", StringUtilities.ToScrubFreeVersionString(requestProtocolVersion));
			throw new VersioningException(AccessServerMessageId.AppNotCompatibleWithServer);
		}
	}

	private static IList<Version> GetServerSupportedProtocolVersions()
	{
		Version minimumVersion = ProtocolUpgradeActions.List.Last((ProtocolUpgradeAction upgradeAction) => upgradeAction.BreaksClientCompatibility).Version;
		Version maximumVersion = ServerVersion.ServerProtocolVersion;
		return (from upgradeAction in ProtocolUpgradeActions.List
			select upgradeAction.Version into version
			where version >= minimumVersion && version <= maximumVersion
			select version).ToList();
	}
}
