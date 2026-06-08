using System;
using System.Globalization;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Upgrade;

[TargetSchemaVersion("14.0.1.0")]
internal sealed class SessionStateSharedApplicationAction : SessionStateSharedResourceProvider12Action
{
	public override string Description => "Upgrades SessionStateSharedApplications to StateServiceApplications and StateServiceApplicationProxies.";

	public override void Upgrade()
	{
		try
		{
			string name = ((SPPersistedObject)base.SharedResourceProvider12).Name;
			bool flag = (SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null && SessionStateService.GetService(SPFarm.Local).m_SessionStateEnabled;
			((SPAction)this).Log.InfoTag(2467670u, string.Format(CultureInfo.InvariantCulture, "Started SessionStateSharedApplicationAction.Upgrade: {0} ({1})", new object[2]
			{
				((SPAction)this).Description,
				name
			}));
			if (flag)
			{
				StateService service = StateService.GetService(SPFarm.Local);
				IServiceAdministration val = (IServiceAdministration)(object)service;
				SPServiceProvisioningContext val2 = null;
				((SPAction)this).Log.InfoTag(2467671u, "Starting to create application and proxy. Name: " + name);
				StateServiceApplication stateServiceApplication = (StateServiceApplication)(object)val.CreateApplication(name + "_StateServiceApp", typeof(StateServiceApplication), val2);
				((SPServiceApplication)stateServiceApplication).ServiceApplicationProxyGroup = base.SharedResourceProvider12.ProxyGroup;
				((SPPersistedObject)stateServiceApplication).Update();
				((SPPersistedObject)stateServiceApplication).Provision();
				StateServiceApplicationProxy stateServiceApplicationProxy = (StateServiceApplicationProxy)(object)val.CreateProxy(name + "_StateServiceAppProxy", (SPServiceApplication)(object)stateServiceApplication, val2);
				((SPPersistedObject)stateServiceApplicationProxy).Update();
				((SPPersistedObject)stateServiceApplicationProxy).Provision();
				((SPAction)this).Log.InfoTag(2467672u, "Finished creating application and proxy.");
				RegisterProxy((SPServiceApplicationProxy)(object)stateServiceApplicationProxy);
			}
			else
			{
				((SPAction)this).Log.InfoTag(2467673u, "Skipping SessionStateSharedApplicationAction since the SessionStateService was not enabled. Name: " + name);
			}
		}
		catch (Exception ex)
		{
			((SPAction)this).Log.InfoTag(2467674u, "SessionStateSharedApplicationAction.Upgrade encountered an unexpected exception.");
			((SPAction)this).Log.InfoTag(2467675u, ex.ToString());
			((SPAction)this).Log.InfoTag(2467676u, ex.StackTrace);
			throw;
		}
		finally
		{
			((SPAction)this).Log.InfoTag(2467677u, "Finished SessionStateSharedApplicationAction.Upgrade");
		}
	}
}
