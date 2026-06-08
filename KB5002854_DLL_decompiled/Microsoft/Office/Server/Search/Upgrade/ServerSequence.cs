using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[ActionBaseType(typeof(ServerAction))]
[Guid("67404F49-0660-4FAA-BB1D-BDD1704FCCB2")]
[TargetSchemaVersion("13.0.3.0")]
[TargetUpgradableObject(typeof(SPServer))]
internal sealed class ServerSequence : SPPersistedObjectSequence, IBuildVersioned
{
	private static readonly Guid BuildVersionGuid = new Guid("53D65723-A256-48D7-A477-1D3466089EEF");

	private SPServer m_server;

	internal SPServer Server
	{
		get
		{
			if ((SPPersistedObject)(object)m_server == (SPPersistedObject)null)
			{
				ref SPServer server = ref m_server;
				object upgradableObject = ((SPSequence)this).UpgradableObject;
				server = (SPServer)((upgradableObject is SPServer) ? upgradableObject : null);
			}
			return m_server;
		}
	}

	internal SearchServiceInstance SearchServiceInstance => ((SPPersistedObjectCollection<SPServiceInstance>)(object)Server.ServiceInstances).GetValue<SearchServiceInstance>();

	public override bool CanUpgrade
	{
		get
		{
			if (!((SPPersistedObject)Server).Id.Equals(((SPPersistedObject)SPServer.Local).Id))
			{
				return false;
			}
			return ((SPSequence)this).CanUpgrade;
		}
	}

	Version IBuildVersioned.BuildVersion
	{
		get
		{
			Version version = ((SPPersistedObjectSequence)this).GetVersion(BuildVersionGuid);
			if (version == null)
			{
				version = Constant.OSearch2010RTMVersion;
			}
			((SPDelegate)this).Log.DebugTag(2474569u, string.Format(CultureInfo.InvariantCulture, "Search ServerSequence returns BuildVersion '{0}'", new object[1] { (version == null) ? "(null)" : version.ToString() }));
			return version;
		}
		set
		{
			((SPDelegate)this).Log.DebugTag(2474570u, string.Format(CultureInfo.InvariantCulture, "Setting Search ServerSequence version (guid '{0}') to BuildVersion '{1}'", new object[2]
			{
				BuildVersionGuid.ToString(),
				(value == null) ? "(null)" : value.ToString()
			}));
			((SPPersistedObjectSequence)this).SetVersion(BuildVersionGuid, value);
		}
	}

	Version IBuildVersioned.TargetBuildVersion
	{
		get
		{
			((SPDelegate)this).Log.DebugTag(2474571u, string.Format(CultureInfo.InvariantCulture, "Search ServerSequence returns TargetBuildVersion '{0}'", new object[1] { SearchAdminUtils.CurrentBuildVersion.ToString() }));
			return SearchAdminUtils.CurrentBuildVersion;
		}
	}

	Version IBuildVersioned.MinSupportedBuildVersion => Constant.OSearch2010RTMVersion;

	public override void PreUpgrade()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if ((int)SPManager.Instance.Mode == 0)
		{
			((SPDelegate)this).Log.DebugTag(2474572u, string.Format(CultureInfo.InvariantCulture, "Ensuring that the Microsoft Search Server Windows service ('{0}') from the previous product version is disabled. This service should already have been stopped by PSC.", new object[1] { "OSearch" }));
			try
			{
				SPWindowsServiceInstance.Disable("OSearch");
			}
			catch (Win32Exception ex)
			{
				((SPDelegate)this).Log.DebugTag(2474573u, "Cannot disable/stop the old Microsoft Search Server Windows service. Ignoring error " + ex.ErrorCode + " in B2B scenarios.");
			}
		}
		SearchServiceInstance searchServiceInstance = SearchServiceInstance;
		if ((SPPersistedObject)(object)searchServiceInstance != (SPPersistedObject)null)
		{
			((SPDelegate)this).Log.DebugTag(2474574u, string.Format(CultureInfo.InvariantCulture, "Microsoft Search Server service instance: Status = '{0}'", new object[1] { ((object)((SPPersistedObject)searchServiceInstance).Status).ToString() }));
			((SPDelegate)this).Log.DebugTag(2474575u, string.Format(CultureInfo.InvariantCulture, "Ensuring that the Microsoft Search Server Windows service ('{0}') is stopped", new object[1] { ((SPPersistedObject)((SPServiceInstance)searchServiceInstance).Service).Name }));
			((SPWindowsServiceInstance)searchServiceInstance).Stop();
		}
		((SPActionSequence)this).PreUpgrade();
	}

	public override void PostUpgrade()
	{
		SearchServiceInstance searchServiceInstance = SearchServiceInstance;
		if ((SPPersistedObject)(object)searchServiceInstance == (SPPersistedObject)null)
		{
			((SPDelegate)this).Log.DebugTag(2474576u, "There's no Microsoft Search Server service instance on this server. Skipping post upgrade.");
		}
	}
}
