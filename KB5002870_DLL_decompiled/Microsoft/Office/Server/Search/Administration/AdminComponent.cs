using System;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AdminComponent : SearchComponent
{
	private string indexLocation;

	private Guid desiredServerId;

	private string desiredIndexLocation;

	private AdminComponentSummaryState summaryState;

	internal AdminComponentSummaryState SummaryState
	{
		get
		{
			summaryState = AdminComponentSummaryState.Online;
			if (!Initialized)
			{
				if (desiredServerId != Guid.Empty)
				{
					summaryState = AdminComponentSummaryState.Initializing;
				}
				else
				{
					summaryState = AdminComponentSummaryState.NotResponding;
				}
			}
			return summaryState;
		}
	}

	public string IndexLocation
	{
		get
		{
			EnsureRefresh();
			return indexLocation;
		}
	}

	public bool Initialized
	{
		get
		{
			EnsureRefresh();
			return base.ServerId != Guid.Empty;
		}
		internal set
		{
			bool flag = value != Initialized;
			ULSTraceLevel level = (flag ? ULSTraceLevel.Medium : ULSTraceLevel.VerboseEx);
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, level))
			{
				ULS.SendTraceTag(1684680760u, ULSCat.msoulscat_SEARCH_Admin, level, "{0}: setting initialized to {1}", Context, value);
			}
			if (flag)
			{
				if (value)
				{
					base.SearchApplication.SettingsSearchApi.ReportAdminComponentState(DesiredServerName, desiredServerId, desiredIndexLocation, settingsInRegistry: true);
					RefreshServerId(desiredServerId);
					indexLocation = desiredIndexLocation;
				}
				else
				{
					base.SearchApplication.SettingsSearchApi.ReportAdminComponentState(null, Guid.Empty, null, settingsInRegistry: true);
				}
			}
		}
	}

	internal string DesiredServerName
	{
		get
		{
			EnsureRefresh();
			SPServer sPServer = GetSPServer(desiredServerId);
			if ((SPPersistedObject)(object)sPServer == (SPPersistedObject)null)
			{
				return null;
			}
			return ((SPPersistedObject)sPServer).Name;
		}
	}

	internal Guid DesiredServerId
	{
		get
		{
			EnsureRefresh();
			return desiredServerId;
		}
	}

	internal SearchServiceInstance DesiredServer
	{
		get
		{
			EnsureRefresh();
			return GetSearchServiceInstance(desiredServerId);
		}
	}

	internal string DesiredIndexLocation
	{
		get
		{
			EnsureRefresh();
			return desiredIndexLocation;
		}
	}

	internal override ComponentRole ComponentRole => ComponentRole.Admin;

	private string Context
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(((SPPersistedObject)base.SearchApplication).DisplayName);
			stringBuilder.Append(", ");
			stringBuilder.Append(base.Name);
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose))
			{
				stringBuilder.Append(" (as ");
				stringBuilder.Append(WindowsIdentity.GetCurrent().Name);
				stringBuilder.Append(")");
			}
			return stringBuilder.ToString();
		}
	}

	public void RequestMove(SearchServiceInstance serviceInstance, string indexLocation)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)serviceInstance == (SPPersistedObject)null || (SPPersistedObject)(object)((SPServiceInstance)serviceInstance).Server == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceInstance");
		}
		if (string.IsNullOrEmpty(indexLocation))
		{
			throw new ArgumentNullException("indexLocation");
		}
		if ((int)((SPPersistedObject)serviceInstance).Status != 0)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.SearchServiceInstanceNoOnline));
		}
		EnsureAdminServiceInstance(((SPServiceInstance)serviceInstance).Server);
		application.SettingsSearchApi.UpdateAdminComponent(((SPPersistedObject)((SPServiceInstance)serviceInstance).Server).Name, ((SPPersistedObject)((SPServiceInstance)serviceInstance).Server).Id, indexLocation, null);
	}

	public void Move(SearchServiceInstance serviceInstance, string indexLocation)
	{
		if ((SPPersistedObject)(object)serviceInstance == (SPPersistedObject)null || (SPPersistedObject)(object)((SPServiceInstance)serviceInstance).Server == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceInstance");
		}
		RequestMove(serviceInstance, indexLocation);
		if (!application.SettingsSearchApi.WaitForAdminComponentChange(((SPPersistedObject)((SPServiceInstance)serviceInstance).Server).Id, indexLocation))
		{
			throw new OperationCanceledException("Admin component was moved to another server.");
		}
	}

	internal AdminComponent(SearchServiceApplication application)
		: base(application)
	{
		EnsureRefresh();
	}

	internal static string MakeTemporaryIndexLocationPath(string indexLocation, string applicationGuid)
	{
		return Path.Combine(indexLocation, applicationGuid) + "-temp";
	}

	protected override void Refresh()
	{
		SearchApi.AdminComponentInfo adminComponent = application.SettingsSearchApi.GetAdminComponent();
		Refresh(adminComponent);
	}

	private void Refresh(SearchApi.AdminComponentInfo aci)
	{
		indexLocation = aci.localStoragePath;
		desiredIndexLocation = aci.desiredLocalStoragePath;
		RefreshServerNameInTable(aci.serverName);
		RefreshName(SearchApi.MakeAdminComponentName(application));
		RefreshSettingsInRegistry(aci.settingsInRegistry);
		if (aci.serverId == Guid.Empty)
		{
			if (!string.IsNullOrEmpty(aci.serverName))
			{
				SPServer value = ((SPPersistedObjectCollection<SPServer>)(object)((SPPersistedObject)base.SearchApplication).Farm.Servers).GetValue<SPServer>(aci.serverName);
				if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.NoServer), new object[1] { aci.serverName }));
				}
				ULS.SendTraceTag(1717922616u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "setting server id of admin component server {0} to {1}", aci.serverName, ((SPPersistedObject)value).Id);
				base.SearchApplication.SettingsSearchApi.SetAdminComponentServerId(((SPPersistedObject)value).Id);
				RefreshServerId(((SPPersistedObject)value).Id);
			}
		}
		else
		{
			RefreshServerId(aci.serverId);
		}
		if (aci.desiredServerId == Guid.Empty)
		{
			if (!string.IsNullOrEmpty(aci.desiredServerName))
			{
				SPServer value2 = ((SPPersistedObjectCollection<SPServer>)(object)((SPPersistedObject)base.SearchApplication).Farm.Servers).GetValue<SPServer>(aci.desiredServerName);
				if ((SPPersistedObject)(object)value2 == (SPPersistedObject)null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.NoServer), new object[1] { aci.desiredServerName }));
				}
				ULS.SendTraceTag(1718052912u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "setting desired server id of admin component server {0} to {1}", aci.desiredServerName, ((SPPersistedObject)value2).Id);
				base.SearchApplication.SettingsSearchApi.SetAdminComponentDesiredServerId(((SPPersistedObject)value2).Id);
				desiredServerId = ((SPPersistedObject)value2).Id;
			}
		}
		else
		{
			desiredServerId = aci.desiredServerId;
		}
	}

	internal void EnsureAdminServiceInstance(SPServer server)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		SearchAdminWebServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)server.ServiceInstances).GetValue<SearchAdminWebServiceInstance>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchAdminWebServiceInstanceDoesNotExist), new object[1] { server.Address });
			throw new InvalidOperationException(message);
		}
		if ((int)((SPPersistedObject)value).Status != 0)
		{
			try
			{
				SPServiceInstanceJobDefinition val = new SPServiceInstanceJobDefinition((SPServiceInstance)(object)value, true);
				((SPPersistedObject)val).Update(true);
			}
			catch (SecurityException)
			{
				string message2 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchAdminWebServiceInstanceIsOffline), new object[1] { ((SPPersistedObject)server).Name });
				throw new InvalidOperationException(message2);
			}
		}
	}

	internal bool IsSearchAdminWebServiceInstanceRunning(SPServer server)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		SearchAdminWebServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)server.ServiceInstances).GetValue<SearchAdminWebServiceInstance>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			return false;
		}
		return (int)((SPPersistedObject)value).Status == 0;
	}
}
