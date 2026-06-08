using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003857 RID: 14423
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class EntityNotificationWebSettingHelper
	{
		// Token: 0x06021462 RID: 136290 RVA: 0x00B89E64 File Offset: 0x00B88064
		internal EntityNotificationWebSettingHelper(AdministrationMetadataCatalog adminCatalog)
		{
			this.adminCatalog = adminCatalog;
		}

		// Token: 0x06021463 RID: 136291 RVA: 0x00B89E74 File Offset: 0x00B88074
		internal bool GetWeb(out Guid siteId, out Guid webId)
		{
			string text = null;
			siteId = Guid.Empty;
			webId = Guid.Empty;
			foreach (Property property in this.adminCatalog.Properties)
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
			string[] array = text.Split(new char[] { ',' });
			if (array.Length != 2)
			{
				ULS.SendTraceTag(1857419U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "EntityNotificationWeb property is screwed", new object[] { this.adminCatalog.PartitionId });
				throw new InvalidOperationException();
			}
			siteId = new Guid(array[0]);
			webId = new Guid(array[1]);
			return true;
		}

		// Token: 0x06021464 RID: 136292 RVA: 0x00B89F78 File Offset: 0x00B88178
		internal void ClearWeb()
		{
			foreach (Property property in this.adminCatalog.Properties)
			{
				if (property.Name.Equals(BusinessSubscriptionContants.EntityNotificationWeb))
				{
					this.adminCatalog.Properties.Remove(BusinessSubscriptionContants.EntityNotificationWeb);
					ULS.SendTraceTag(1857420U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Cleared EntityNotificationWeb for Partition={0} ", new object[] { this.adminCatalog.PartitionId });
					break;
				}
			}
		}

		// Token: 0x06021465 RID: 136293 RVA: 0x00B8A020 File Offset: 0x00B88220
		internal void SetWeb(SPWeb web)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[]
			{
				web.Site.ID,
				',',
				web.ID
			});
			this.adminCatalog.Properties.Add(BusinessSubscriptionContants.EntityNotificationWeb, text);
			ULS.SendTraceTag(1857421U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Set EntityNotificationWeb for Partition={0} at Web={1}", new object[]
			{
				this.adminCatalog.PartitionId,
				web.Url
			});
		}

		// Token: 0x0401AF99 RID: 110489
		private const char SiteIdWebIdSeparator = ',';

		// Token: 0x0401AF9A RID: 110490
		private AdministrationMetadataCatalog adminCatalog;
	}
}
