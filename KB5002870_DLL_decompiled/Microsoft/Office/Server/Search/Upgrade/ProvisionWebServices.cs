using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("13.0.3.0")]
internal class ProvisionWebServices : ServerAction
{
	public override string Description => "Provision SearchQueryAndSiteSettingsService and SearchAdminWebService";

	public override void Upgrade()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		SearchServiceInstance searchServiceInstance = base.SearchServiceInstance;
		if ((SPPersistedObject)(object)searchServiceInstance == (SPPersistedObject)null)
		{
			((SPAction)this).Log.DebugTag(2474314u, "No SearchServiceInstance on this server. ProvisionWebServices action is skipped.");
			return;
		}
		if (searchServiceInstance.Role == Role.IndexQuery || searchServiceInstance.Role == Role.Query)
		{
			SearchQueryAndSiteSettingsServiceInstance child = ((SPPersistedObject)base.Server).GetChild<SearchQueryAndSiteSettingsServiceInstance>();
			if ((SPPersistedObject)(object)child == (SPPersistedObject)null)
			{
				((SPAction)this).Log.DebugTag(2474315u, "No SearchQueryAndSiteSettingsServiceInstance on this server.");
			}
			else if ((int)((SPPersistedObject)child).Status != 0)
			{
				SPServiceInstanceJobDefinition val = new SPServiceInstanceJobDefinition((SPServiceInstance)(object)child, true);
				((SPPersistedObject)val).Update(true);
			}
		}
		if (searchServiceInstance.Role == Role.IndexQuery || searchServiceInstance.Role == Role.Index)
		{
			SearchAdminWebServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)base.Server.ServiceInstances).GetValue<SearchAdminWebServiceInstance>();
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				((SPAction)this).Log.DebugTag(2474316u, "No SearchAdminWebServiceInstance on this server.");
			}
			else if ((int)((SPPersistedObject)value).Status != 0)
			{
				SPServiceInstanceJobDefinition val2 = new SPServiceInstanceJobDefinition((SPServiceInstance)(object)value, true);
				((SPPersistedObject)val2).Update(true);
			}
		}
	}
}
