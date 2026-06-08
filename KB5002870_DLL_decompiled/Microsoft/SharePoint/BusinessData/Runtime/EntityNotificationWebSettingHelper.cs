using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class EntityNotificationWebSettingHelper
{
	private const char SiteIdWebIdSeparator = ',';

	private AdministrationMetadataCatalog adminCatalog;

	internal EntityNotificationWebSettingHelper(AdministrationMetadataCatalog adminCatalog)
	{
		this.adminCatalog = adminCatalog;
	}

	internal bool GetWeb(out Guid siteId, out Guid webId)
	{
		string text = null;
		siteId = Guid.Empty;
		webId = Guid.Empty;
		foreach (Property property in adminCatalog.Properties)
		{
			if (property.Name.Equals(BusinessSubscriptionContants.EntityNotificationWeb))
			{
				text = property.Value as string;
				break;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		string[] array = text.Split(',');
		if (array.Length != 2)
		{
			ULS.SendTraceTag(1857419u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "EntityNotificationWeb property is screwed", adminCatalog.PartitionId);
			throw new InvalidOperationException();
		}
		siteId = new Guid(array[0]);
		webId = new Guid(array[1]);
		return true;
	}

	internal void ClearWeb()
	{
		foreach (Property property in adminCatalog.Properties)
		{
			if (property.Name.Equals(BusinessSubscriptionContants.EntityNotificationWeb))
			{
				adminCatalog.Properties.Remove(BusinessSubscriptionContants.EntityNotificationWeb);
				ULS.SendTraceTag(1857420u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Cleared EntityNotificationWeb for Partition={0} ", adminCatalog.PartitionId);
				break;
			}
		}
	}

	internal void SetWeb(SPWeb web)
	{
		string value = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3]
		{
			web.Site.ID,
			',',
			web.ID
		});
		adminCatalog.Properties.Add(BusinessSubscriptionContants.EntityNotificationWeb, value);
		ULS.SendTraceTag(1857421u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Set EntityNotificationWeb for Partition={0} at Web={1}", adminCatalog.PartitionId, web.Url);
	}
}
