using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200154F RID: 5455
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SubscriptionSendToConnectionsCache
	{
		// Token: 0x0600DFB6 RID: 57270 RVA: 0x00585E4C File Offset: 0x0058404C
		private static SPAsyncCache<SPSiteSubscriptionIdentifier, Collection<SPOfficialFileHost>> InitSubscriptionSendToConnectionsCache()
		{
			return new SPAsyncCache<SPSiteSubscriptionIdentifier, Collection<SPOfficialFileHost>>("SubscriptionSendToConnectionsCache", new SPAsyncCache<SPSiteSubscriptionIdentifier, Collection<SPOfficialFileHost>>.RefreshCallback(SubscriptionSendToConnectionsCache.GetSiteSubscriptionConnections))
			{
				CacheDuration = new TimeSpan(3, 0, 0)
			};
		}

		// Token: 0x0600DFB7 RID: 57271 RVA: 0x00585E80 File Offset: 0x00584080
		public static ICollection<SPOfficialFileHost> GetCachedSiteSubscriptionConnections(SPSiteSubscriptionIdentifier siteSubscriptionId)
		{
			bool flag = HttpContext.Current != null;
			if (!(siteSubscriptionId == SPSiteSubscriptionIdentifier.Default))
			{
				return SubscriptionSendToConnectionsCache.s_cachedConnections.GetValue(siteSubscriptionId, flag);
			}
			SPServiceContext spserviceContext = SPServiceContext.Current;
			if (spserviceContext == null || spserviceContext.SiteSubscriptionId == Guid.Empty)
			{
				return null;
			}
			return SubscriptionSendToConnectionsCache.s_cachedConnections.GetValue(spserviceContext.SiteSubscriptionId, flag);
		}

		// Token: 0x0600DFB8 RID: 57272 RVA: 0x00585EEC File Offset: 0x005840EC
		public static Collection<SPOfficialFileHost> GetSiteSubscriptionConnections(SPSiteSubscriptionIdentifier currentSiteSubscriptionId)
		{
			Collection<SPOfficialFileHost> collection = null;
			SPSiteSubscriptionSettings spsiteSubscriptionSettings;
			if (currentSiteSubscriptionId == SPSiteSubscriptionIdentifier.Default)
			{
				SPServiceContext spserviceContext = SPServiceContext.Current;
				if (spserviceContext == null || spserviceContext.SiteSubscriptionId == Guid.Empty)
				{
					return null;
				}
				spsiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(spserviceContext.SiteSubscriptionId);
			}
			else
			{
				spsiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(currentSiteSubscriptionId);
			}
			if (spsiteSubscriptionSettings != null)
			{
				string subscriptionConnectionsString = SubscriptionSendToConnectionsCache.GetSubscriptionConnectionsString(spsiteSubscriptionSettings);
				collection = ((!string.IsNullOrEmpty(subscriptionConnectionsString)) ? OfficialFile.DeserializeConnections(subscriptionConnectionsString) : new Collection<SPOfficialFileHost>());
			}
			return collection;
		}

		// Token: 0x0600DFB9 RID: 57273 RVA: 0x00585F68 File Offset: 0x00584168
		internal static string GetSubscriptionConnectionsString(SPSiteSubscriptionSettings settings)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in OfficialFile.OfficialFileHostProperties)
			{
				string text2;
				try
				{
					settings.TryGetProperty(text, out text2);
				}
				catch (Exception ex)
				{
					text2 = null;
					ULS.SendTraceTag(20476249U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "Fail to get site subscription value for property {0}. Exception {1}", new object[]
					{
						text,
						ex.ToString()
					});
				}
				if (string.IsNullOrEmpty(text2))
				{
					break;
				}
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("__HOSTSEPARATOR__");
				}
				stringBuilder.Append(text2);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04008CA1 RID: 36001
		private const int CachedItemExpirationPolicy = 3;

		// Token: 0x04008CA2 RID: 36002
		private static readonly SPAsyncCache<SPSiteSubscriptionIdentifier, Collection<SPOfficialFileHost>> s_cachedConnections = SubscriptionSendToConnectionsCache.InitSubscriptionSendToConnectionsCache();
	}
}
