using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("DACA2A15-B9B5-43da-BEA3-6B75FBE3A883")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPService : SPPersistedUpgradableObject
{
	private SPJobDefinitionCollection m_JobDefinitions;

	[Persisted]
	private bool m_AutoProvision;

	private SPServiceApplicationCollection m_ServiceApplicationCollection;

	public SPServiceInstanceDependencyCollection Instances => new SPServiceInstanceDependencyCollection(this);

	public SPServiceApplicationCollection Applications
	{
		get
		{
			if (m_ServiceApplicationCollection == null)
			{
				m_ServiceApplicationCollection = new SPServiceApplicationCollection(this);
			}
			return m_ServiceApplicationCollection;
		}
	}

	public virtual bool Required => false;

	public virtual bool SystemService => false;

	public virtual bool Hidden => false;

	public virtual bool AutoProvision
	{
		get
		{
			if (Required || SystemService)
			{
				return true;
			}
			return m_AutoProvision;
		}
		set
		{
			m_AutoProvision = value;
		}
	}

	internal SPActionLink DisableAutoProvisionLink
	{
		get
		{
			string promptMessage = SPResource.GetString("DisableServiceAutoProvisionPrompt", TypeName);
			return new SPActionLink(SPActionLinkType.ObjectModel, null, promptMessage);
		}
	}

	public bool? CompliantWithMinRole => SPServerRoleManager.IsServiceCompliantWithMinRole(this);

	public virtual string Description => string.Empty;

	public SPJobDefinitionCollection JobDefinitions
	{
		get
		{
			SPJobDefinitionCollection sPJobDefinitionCollection = m_JobDefinitions;
			if (sPJobDefinitionCollection == null)
			{
				sPJobDefinitionCollection = (m_JobDefinitions = new SPJobDefinitionCollection(this));
			}
			return sPJobDefinitionCollection;
		}
	}

	public SPRunningJobCollection RunningJobs => new SPRunningJobCollection(this);

	public IEnumerable<SPJobHistory> JobHistoryEntries => new SPJobHistoryEntries(this);

	internal virtual bool IsMonitorable
	{
		get
		{
			if (Status == SPObjectStatus.Online)
			{
				return HasOnlineInstances();
			}
			return false;
		}
	}

	internal static IEnumerable<SPService> MonitoredServices
	{
		get
		{
			foreach (SPService svc in SPFarm.Local.Services)
			{
				if (!svc.IsMonitorable)
				{
					ULS.SendTraceTag(1718368304u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Skipping the check of the {0} service.  It is not monitorable, offline or has no online service instances.", svc.ToString(), svc.Status);
				}
				else
				{
					yield return svc;
				}
			}
		}
	}

	public SPService()
	{
	}

	protected SPService(string name, SPFarm farm)
		: base(name, farm)
	{
	}

	public override void Delete()
	{
		foreach (SPJobDefinition jobDefinition in JobDefinitions)
		{
			jobDefinition.Delete();
		}
		base.Delete();
	}

	public virtual SPAdministrationLink GetCreateApplicationLink(Type serviceApplicationType)
	{
		return null;
	}

	public virtual SPCreateApplicationOptions GetCreateApplicationOptions(Type serviceApplicationType)
	{
		return SPCreateApplicationOptions.Default;
	}

	public bool IsUserLicensedForEntity(string licensableEntity)
	{
		if (base.Farm.UserLicensingEnabled && base.Farm.UserLicenseClaimsManager.GetUserLicenses(out var userLicenses))
		{
			return base.Farm.UserLicensableEntityMappingManager.IsUserLicensedForEntity(userLicenses, licensableEntity);
		}
		return true;
	}

	protected Dictionary<string, string> GetPreconfiguredDatabaseInfo(string role, int farmId)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string value = "DB-" + role + "-" + farmId + "-";
		foreach (string key in base.Farm.InitializationSettings.Keys)
		{
			if (key.StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				string[] array = key.Split('-');
				if (array.Length != 5 || array[4].Length == 0)
				{
					ULS.SendTraceTag(5002441u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found farm initialization key that looks like a DB, but cannot be parsed: {0}", key);
					continue;
				}
				string text = array[4];
				string value2 = base.Farm.InitializationSettings.GetValue<string>(key);
				ULS.SendTraceTag(5002442u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found preconfigured DB, DBName: {0}, DBServer: {1}", text, value2);
				dictionary[text] = value2;
			}
		}
		return dictionary;
	}

	protected bool GetFirstPreconfiguredDatabase(string role, int farmId, out string dbName, out string dbServer)
	{
		dbName = null;
		dbServer = null;
		Dictionary<string, string> preconfiguredDatabaseInfo = GetPreconfiguredDatabaseInfo(role, farmId);
		if (preconfiguredDatabaseInfo.Count == 0)
		{
			ULS.SendTraceTag(5268756u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "No preconfigured service DB name found.");
			return false;
		}
		dbName = preconfiguredDatabaseInfo.Keys.First();
		if (preconfiguredDatabaseInfo.Count > 1)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string key in preconfiguredDatabaseInfo.Keys)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "DB:{0},Server:{1};", new object[2]
				{
					key,
					preconfiguredDatabaseInfo[key]
				});
			}
			ULS.SendTraceTag(5268757u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Multiple ({0}) preconfigured service DB names found.  Using first one ({1}).  DBs: {2}.", preconfiguredDatabaseInfo.Count, dbName, stringBuilder.ToString());
		}
		dbServer = preconfiguredDatabaseInfo[dbName];
		return true;
	}

	private bool HasOnlineInstances()
	{
		foreach (SPServiceInstance instance in Instances)
		{
			if (instance.Status == SPObjectStatus.Online)
			{
				return true;
			}
		}
		return false;
	}

	internal bool HasInstances()
	{
		if (Instances != null)
		{
			return Instances.Count > 0;
		}
		return false;
	}

	internal bool HasApplications()
	{
		if (Applications != null)
		{
			return Applications.Count > 0;
		}
		return false;
	}

	internal virtual void ProvisionInCustomRoles()
	{
		string text = string.Empty;
		Guid guid = Guid.Empty;
		try
		{
			foreach (SPServiceInstance instance in Instances)
			{
				text = instance.Server.Name;
				guid = instance.Server.Id;
				if (!SPServerRoleManager.IsManagedRole(instance.Server.Role) && (SPObjectStatus.Disabled == instance.Status || SPObjectStatus.Offline == instance.Status))
				{
					SPServiceInstanceJobDefinition sPServiceInstanceJobDefinition = new SPServiceInstanceJobDefinition(instance, provision: true);
					sPServiceInstanceJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
					sPServiceInstanceJobDefinition.Update();
					ULS.SendTraceTag(20246687u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Medium, "Started provisioning {0} on farm server name: '{1}', Id: '{2}'.", TypeName, text, guid.ToString());
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20246688u, ULSCat.msoulscat_WSS_Topology, ex, "FAILED to provision {0} on farm server name: '{1}', Id: '{2}'.", TypeName, text, guid.ToString());
			throw ex;
		}
	}

	internal virtual void UnprovisionInCustomRoles()
	{
		string text = string.Empty;
		Guid guid = Guid.Empty;
		try
		{
			foreach (SPServiceInstance instance in Instances)
			{
				text = instance.Server.Name;
				guid = instance.Server.Id;
				if (!SPServerRoleManager.IsManagedRole(instance.Server.Role) && instance.Status == SPObjectStatus.Online)
				{
					SPServiceInstanceJobDefinition sPServiceInstanceJobDefinition = new SPServiceInstanceJobDefinition(instance, provision: false);
					sPServiceInstanceJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
					sPServiceInstanceJobDefinition.Update();
					ULS.SendTraceTag(20246689u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Medium, "Started unprovisioning {0} on farm server name: '{1}', Id: '{2}'.", TypeName, text, guid.ToString());
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20246690u, ULSCat.msoulscat_WSS_Topology, ex, "FAILED to unprovision {0} on farm server name: '{1}', Id: '{2}'.", TypeName, text, guid.ToString());
			throw ex;
		}
	}
}
