using System;
using System.Collections.Specialized;
using Microsoft.Office.Access.Server.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server;

internal static class VersioningUtilities
{
	private const string AccessServicesVersionPropertyKey = "AccessServicesVersion";

	private const string CompileVersionPropertyKey = "AccessServicesCompileVersion";

	public static AccessServerInformation GetServerInformation(SPWeb web)
	{
		if (web != null)
		{
			AccessServerWebServiceApplication.GetLocal(null);
		}
		AccessServerInformation accessServerInformation = new AccessServerInformation();
		accessServerInformation.MinimumAccessServicesVersion = new AccessServicesVersion(1, 2);
		accessServerInformation.MaximumAccessServicesVersion = new AccessServicesVersion(1, 2);
		accessServerInformation.SiteVersion = GetAccessServicesVersion(web);
		return accessServerInformation;
	}

	public static AccessServicesVersion GetAccessServicesVersion(SPWeb web)
	{
		if (web != null && web.AllProperties.ContainsKey("___MSysASOId"))
		{
			SPPropertyBag properties = web.Properties;
			if (((StringDictionary)(object)properties).ContainsKey("AccessServicesVersion"))
			{
				string version = ((StringDictionary)(object)properties)["AccessServicesVersion"];
				Version version2 = new Version(version);
				return new AccessServicesVersion(version2.Major, version2.Minor);
			}
			return new AccessServicesVersion(0, 0);
		}
		return new AccessServicesVersion(-1, 0);
	}

	public static void SetAccessServicesVersion(SPWeb web, AccessServicesVersion version)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		if (version != null)
		{
			if (!IsSupportedVersion(version))
			{
				throw new ArgumentException("Unsupported version.");
			}
			SPPropertyBag properties = web.Properties;
			if (((StringDictionary)(object)properties).ContainsKey("AccessServicesVersion"))
			{
				((StringDictionary)(object)properties)["AccessServicesVersion"] = version.ToString();
			}
			else
			{
				((StringDictionary)(object)properties).Add("AccessServicesVersion", version.ToString());
			}
			GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
			try
			{
				properties.Update();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	public static void EnsureAccessServicesVersion(SPWeb web)
	{
		AccessServicesVersion accessServicesVersion = GetAccessServicesVersion(web);
		if (!IsSupportedVersion(accessServicesVersion))
		{
			ULS.SendTraceTag(1701918771u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Verbose, "AccessServicesVersion {0} not supported:", accessServicesVersion);
			string localizedString = SPUtility.GetLocalizedString("$Resources:AccsrvWss,OpenInAccess;", "AccsrvWss", web.Language);
			string text = web.ServerRelativeUrl + "/" + SPUtility.GetLayoutsFolder(web.Site) + "/accsrv/OpenInAccess.aspx";
			SPUtility.TransferToErrorPage(StringManager.GetString(StringManager.StringId.VersionNotSupported, StringManager.EncodingType.NoEncoding) + "\n\n{0}", localizedString, text);
		}
	}

	public static bool IsSupportedVersion(AccessServicesVersion version)
	{
		if (version != null)
		{
			AccessServerInformation serverInformation = GetServerInformation(null);
			if (version >= serverInformation.MinimumAccessServicesVersion && version <= serverInformation.MaximumAccessServicesVersion)
			{
				return true;
			}
			ULS.SendTraceTag(1701655663u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Verbose, "AccessServicesVersion {0} not supported by the server: {1}:", version, serverInformation);
			return false;
		}
		return false;
	}

	public static bool HasSupportedCompileVersion(SPWeb web)
	{
		Version serverCompileVersion = GetServerCompileVersion(web);
		if (serverCompileVersion != null)
		{
			return serverCompileVersion.Build == ServerVersion.CoreAssemblyVersion.Build;
		}
		return false;
	}

	public static Version GetServerCompileVersion(SPWeb web)
	{
		Version version = null;
		if (web == null)
		{
			throw new AccessArgumentException(new ArgumentException("web"));
		}
		if (web.AllProperties.ContainsKey("AccessServicesCompileVersion"))
		{
			version = new Version((string)web.AllProperties["AccessServicesCompileVersion"]);
		}
		else
		{
			AccessServerWebServiceApplication.GetLocal(web.Site);
		}
		ULS.SendTraceTag(1731355240u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "VersioningUtilities.GetServerCompileVersion: Site '{0}' was compiled using assembly version '{1}'.", web.Url, (version == null) ? null : version);
		return version;
	}

	public static void SetServerCompileVersion(SPWeb web)
	{
		SetServerCompileVersion(web, ServerVersion.CoreAssemblyVersion.ToString());
	}

	internal static void SetServerCompileVersion(SPWeb web, string version)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		if (web == null)
		{
			throw new AccessArgumentException(new ArgumentException("web"));
		}
		bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
		try
		{
			web.AllowUnsafeUpdates = true;
			web.AllProperties["AccessServicesCompileVersion"] = version;
			GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
			try
			{
				web.Update();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		finally
		{
			web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		ULS.SendTraceTag(1731355241u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "VersioningUtilities.SetServerCompileVersion: Version = '{0}'.", version);
	}
}
