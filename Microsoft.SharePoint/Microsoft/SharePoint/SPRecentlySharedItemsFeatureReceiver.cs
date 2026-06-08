using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001600 RID: 5632
	internal sealed class SPRecentlySharedItemsFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x0600E561 RID: 58721 RVA: 0x005A20C0 File Offset: 0x005A02C0
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			ULS.SendTraceTag(6297668U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPRecentlySharedItemsFeatureReceiver.FeatureActivated: Start");
			SPSite spsite = properties.Feature.Parent as SPSite;
			if (SPGlobal.IsSPO)
			{
				if (spsite.RootWeb.WebTemplateId != 10043)
				{
					if (spsite.RootWeb.WebTemplateId == 54)
					{
						return;
					}
					ULS.SendTraceTag(6297669U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "This feature is intended for fundamental sites only (SPO).");
					throw new InvalidOperationException("This feature can only be activated on fundamental sites.");
				}
			}
			else if (spsite.RootWeb.WebTemplateId != 54)
			{
				ULS.SendTraceTag(16831453U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "This feature can only be activated on the MySiteHost site in SharePoint Server (on-premises).");
				throw new InvalidOperationException("This feature can only be activated on my site host sites.");
			}
			this.CreateRecentlySharedItemsList(spsite);
			ULS.SendTraceTag(6297670U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPRecentlySharedItemsFeatureReceiver.FeatureActivated: End");
		}

		// Token: 0x0600E562 RID: 58722 RVA: 0x005A218C File Offset: 0x005A038C
		public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
		{
			ULS.SendTraceTag(6297671U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPRecentlySharedItemsFeatureReceiver.FeatureDeactivating: Start");
			SPSite spsite = properties.Feature.Parent as SPSite;
			SPList splist = spsite.RootWeb.Lists.TryGetList("Recently Shared Items");
			if (splist != null)
			{
				ULS.SendTraceTag(6297672U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPRecentlySharedItemsFeatureReceiver: Deleting RSI list.");
				try
				{
					splist.Delete();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6297673U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to delete RSI list. Please retry by running disable-spfeature \"RecentlySharedItems\" -Url {0}. Exception: {1}", new object[]
					{
						spsite.RootWeb.Url,
						ex.ToString()
					});
					throw;
				}
			}
			ULS.SendTraceTag(6297674U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPRecentlySharedItemsFeatureReceiver.FeatureDeactivating: End");
		}

		// Token: 0x0600E563 RID: 58723 RVA: 0x005A2258 File Offset: 0x005A0458
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			try
			{
				if (properties == null)
				{
					throw new ArgumentNullException("properties");
				}
				if (upgradeActionName == null)
				{
					throw new ArgumentNullException("upgradeActionName");
				}
				SPFeature feature = properties.Feature;
				SPSite spsite = feature.Parent as SPSite;
				if (spsite == null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "FeatureIsNotSiteScope", new object[0]));
				}
				ULS.SendTraceTag(6299712U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, string.Concat(new string[]
				{
					"Begin Do",
					upgradeActionName,
					"() [SPWeb Url=",
					spsite.RootWeb.Url,
					"]"
				}));
				if (upgradeActionName != null && upgradeActionName == "RecentlySharedItems_UpdateRSIListSchema")
				{
					this.RecentlySharedItems_UpdateRSIListSchema(spsite);
				}
				else
				{
					ULS.SendTraceTag(16831454U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPRecentlySharedItemsFeatureReceiver.FeatureUpgrading: No such upgrade action: {0}", new object[] { upgradeActionName });
				}
				ULS.SendTraceTag(6299713U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, string.Concat(new string[]
				{
					"End Do",
					upgradeActionName,
					"() [SPWeb Url=",
					spsite.RootWeb.Url,
					"]"
				}));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6299714U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPRecentlySharedItemsFeatureReceiver.FeatureUpgrading: Exception: {0}", new object[] { ex.ToString() });
				throw;
			}
			base.FeatureUpgrading(properties, upgradeActionName, parameters);
		}

		// Token: 0x0600E564 RID: 58724 RVA: 0x005A23E0 File Offset: 0x005A05E0
		internal void CreateRecentlySharedItemsList(SPSite site)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CreateRecentlySharedItemsList", TaggingUtilities.ReserveTag(8794564U), TaggingUtilities.ReserveTag(8794565U), TaggingUtilities.ReserveTag(8794566U), SPLogType.Engagement, null))
			{
				SPListCollection lists = site.RootWeb.Lists;
				SPList splist = lists.TryGetList("Recently Shared Items");
				if (splist == null)
				{
					Guid guid = lists.Add("Recently Shared Items", "SharePoint list for recently shared items", SPListTemplateType.GenericList);
					splist = lists[guid];
					splist.Hidden = true;
					splist.BreakRoleInheritance(false);
				}
				else
				{
					ULS.SendTraceTag(6297675U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPRecentlySharedItemsManager.CreateRecentlySharedItemsList: List to be created already exists. Ensuring correct list schema.");
				}
				SPListUtility.EnsureField(splist.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ItemUniqueId, SPFieldType.Guid, true);
				SPListUtility.EnsureField(splist.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SiteId, SPFieldType.Guid, true);
				SPListUtility.EnsureField(splist.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.WebId, SPFieldType.Guid, true);
				SPListUtility.EnsureField(splist.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SharedDate, SPFieldType.DateTime, true);
				SPListUtility.EnsureField(splist.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.FileSystemObjectType, SPFieldType.Text, false);
				SPListUtility.EnsureField(splist.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ItemId, SPFieldType.Integer, false);
				SPListUtility.EnsureField(splist.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRelativeUrl, SPFieldType.Text, false);
				SPListUtility.EnsureField(splist.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.RecentlySharedItemPath, SPFieldType.Text, false);
				SPListUtility.EnsureField(splist.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ParentListViewUrl, SPFieldType.Text, false);
				SPListUtility.EnsureField(splist.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRedirectedUrl, SPFieldType.Text, false);
				SPListUtility.EnsureField(splist.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRedirectedEmbedUrl, SPFieldType.Text, false);
				SPListUtility.EnsureField(splist.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRedirectedPreviewUrl, SPFieldType.Text, false);
				SPListUtility.EnsureField(splist.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SiteUrl, SPFieldType.Text, false);
				SPListUtility.EnsureField(splist.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ProgId, SPFieldType.Text, false);
				SPListUtility.EnsureField(splist.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SourceItemModifiedBy, SPFieldType.Text, false);
				SPListUtility.EnsureField(splist.Fields, "Web Url", SPFieldType.Text, false);
				SPListUtility.EnsureField(splist.Fields, "ListId", SPFieldType.Text, false);
				try
				{
					SPListUtility.EnsureField(splist.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.LinkingUrl, SPFieldType.Text, false);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6649754U), "RSI Create List - Error creating LinkingUrl field", null);
					ULS.SendExceptionTag(6649755U, ULSCat.msoulscat_WSS_DocumentSharing, ex, "SPRecentlySharedItemsManager.CreateRecentlySharedItemsList: Failed to ensure LinkingUrl field.", new object[0]);
				}
				SPListUtility.EnsureFieldAsXml(splist.Fields, SPRecentlySharedItemsFeatureReceiver.PendingSharedWithUsersFieldID, "<Field\r\n                ID=\"{99CEE0EE-0814-47B7-9B68-B09B0BA93C5F}\"\r\n                Type=\"Note\"\r\n                DisplayName=\"PendingSharedWithUsersList\"\r\n                Name=\"PendingSharedWithUsersList\"\r\n                StaticName=\"PendingSharedWithUsersList\"\r\n                Group=\"_Hidden\"\r\n                Required=\"FALSE\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                ReadOnly=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n            />");
				SPListUtility.EnsureFieldAsXml(splist.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SharedWith, "<Field\r\n                ID=\"{87A7E377-8FB7-4B4C-B2A1-934B730A0738}\"\r\n                Type=\"UserMulti\"\r\n                DisplayName=\"Shared With\"\r\n                Name=\"Shared With\"\r\n                StaticName=\"Shared With\"\r\n                Group=\"_Hidden\"\r\n                Required=\"FALSE\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                Mult=\"TRUE\"\r\n                List=\"UserInfo\"\r\n                Hidden=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n            />");
				SPListUtility.EnsureIndexedColumn(splist, "ItemUniqueId");
				SPListUtility.EnsureIndexedColumn(splist, "SiteId");
				SPListUtility.EnsureIndexedColumn(splist, "WebId");
				SPListUtility.EnsureEventReceiver(splist.EventReceivers, SPEventReceiverType.ItemAdded, typeof(SPRecentlySharedItemEventReceiver).Assembly.FullName, typeof(SPRecentlySharedItemEventReceiver).FullName);
				SPListUtility.EnsureEventReceiver(splist.EventReceivers, SPEventReceiverType.ItemUpdated, typeof(SPRecentlySharedItemEventReceiver).Assembly.FullName, typeof(SPRecentlySharedItemEventReceiver).FullName);
				splist.Update();
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x0600E565 RID: 58725 RVA: 0x005A270C File Offset: 0x005A090C
		private void RecentlySharedItems_UpdateRSIListSchema(SPSite site)
		{
			try
			{
				SPList splist = site.RootWeb.Lists.TryGetList("Recently Shared Items");
				if (splist != null)
				{
					SPRecentlySharedItemsFeatureReceiver.EnsureRecentlySharedItemsListSchema(splist);
				}
				else
				{
					ULS.SendTraceTag(24421322U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "list, [{0}], does not exist at site with URL {1}", new object[] { "Recently Shared Items", site.Url });
				}
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Error updating group document and shared with us view for SPSite: {0}. Exception: {1}.", new object[]
				{
					site.Url,
					ex.ToString()
				});
				ULS.SendTraceTag(6299715U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, text);
				throw;
			}
		}

		// Token: 0x0600E566 RID: 58726 RVA: 0x005A27C0 File Offset: 0x005A09C0
		internal static void EnsureRecentlySharedItemsListSchema(SPList list)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("RecentlySharedItems_UpdateRSIListSchema", TaggingUtilities.ReserveTag(8941954U), TaggingUtilities.ReserveTag(8941955U), TaggingUtilities.ReserveTag(8941956U), SPLogType.Engagement, null))
			{
				string fullName = typeof(SPRecentlySharedItemEventReceiver).Assembly.FullName;
				string fullName2 = typeof(SPRecentlySharedItemEventReceiver).FullName;
				SPWeb parentWeb = list.ParentWeb;
				bool allowUnsafeUpdates = parentWeb.AllowUnsafeUpdates;
				try
				{
					parentWeb.AllowUnsafeUpdates = true;
					bool flag = false;
					flag |= SPListUtility.EnsureFieldAsXml(list.Fields, SPRecentlySharedItemsFeatureReceiver.PendingSharedWithUsersFieldID, "<Field\r\n                ID=\"{99CEE0EE-0814-47B7-9B68-B09B0BA93C5F}\"\r\n                Type=\"Note\"\r\n                DisplayName=\"PendingSharedWithUsersList\"\r\n                Name=\"PendingSharedWithUsersList\"\r\n                StaticName=\"PendingSharedWithUsersList\"\r\n                Group=\"_Hidden\"\r\n                Required=\"FALSE\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                ReadOnly=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n            />");
					flag |= SPListUtility.EnsureField(list.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.RecentlySharedItemPath, SPFieldType.Text, false);
					flag |= SPListUtility.EnsureField(list.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.LinkingUrl, SPFieldType.Text, false);
					flag |= SPRecentlySharedItemsFeatureReceiver.DeleteField(list.Fields, "PendingSharedWithUsers");
					flag |= SPListUtility.EnsureField(list.Fields, "ListId", SPFieldType.Text, false);
					flag |= SPListUtility.EnsureField(list.Fields, "Web Url", SPFieldType.Text, false);
					flag |= SPListUtility.EnsureFieldType(list.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRelativeUrl, SPFieldType.Note);
					flag |= SPListUtility.EnsureFieldType(list.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.RecentlySharedItemPath, SPFieldType.Note);
					flag |= SPListUtility.EnsureFieldType(list.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ParentListViewUrl, SPFieldType.Note);
					flag |= SPListUtility.EnsureFieldType(list.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRedirectedUrl, SPFieldType.Note);
					flag |= SPListUtility.EnsureFieldType(list.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRedirectedEmbedUrl, SPFieldType.Note);
					flag |= SPListUtility.EnsureFieldType(list.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.ServerRedirectedPreviewUrl, SPFieldType.Note);
					flag |= SPListUtility.EnsureFieldType(list.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SiteUrl, SPFieldType.Note);
					flag |= SPListUtility.EnsureFieldType(list.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SourceItemModifiedBy, SPFieldType.Note);
					flag |= SPListUtility.EnsureFieldType(list.Fields, SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.LinkingUrl, SPFieldType.Note);
					flag |= SPListUtility.EnsureFieldType(list.Fields, "Web Url", SPFieldType.Note);
					flag |= SPListUtility.EnsureEventReceiver(list.EventReceivers, SPEventReceiverType.ItemAdded, fullName, fullName2);
					flag |= SPListUtility.EnsureEventReceiver(list.EventReceivers, SPEventReceiverType.ItemUpdated, fullName, fullName2);
					if (flag)
					{
						ULS.SendTraceTag(6299716U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPRecentlySharedItemsManager.EnsureRecentlySharedItemsListSchema: Upodating list '{0}' under site '{1}'.", new object[]
						{
							list.Title,
							list.ParentWeb.Url
						});
						using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ManageLists))
						{
							list.Update();
							spreliabilityMonitor.Success(null);
							goto IL_0279;
						}
					}
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8941957U), "EnsureRecentlySharedItemsListSchema: no need to update list", null);
					IL_0279:;
				}
				finally
				{
					parentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
			}
		}

		// Token: 0x0600E567 RID: 58727 RVA: 0x005A2AAC File Offset: 0x005A0CAC
		private static bool DeleteField(SPFieldCollection fields, string name)
		{
			bool flag = false;
			SPField fieldByDisplayName = fields.GetFieldByDisplayName(name, false);
			if (fieldByDisplayName != null)
			{
				ULS.SendTraceTag(6299720U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPRecentlySharedItemsManager.DeleteField: Deleting field '{0}'.", new object[] { name });
				fieldByDisplayName.Delete();
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(6299721U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPRecentlySharedItemsManager.DeleteField: Field '{0}' not found. Skipping delete.", new object[] { name });
			}
			return flag;
		}

		// Token: 0x0400905D RID: 36957
		private const int FunSiteWebTemplateID = 10043;

		// Token: 0x0400905E RID: 36958
		internal const string PendingSharedWithUsersFieldName = "PendingSharedWithUsersList";

		// Token: 0x0400905F RID: 36959
		private const string ObsoletePendingSharedWithUsersFieldName = "PendingSharedWithUsers";

		// Token: 0x04009060 RID: 36960
		private const string PendingSharedWithUsersFieldIDString = "{99CEE0EE-0814-47B7-9B68-B09B0BA93C5F}";

		// Token: 0x04009061 RID: 36961
		private const string PendingSharedWithUsersFieldSchema = "<Field\r\n                ID=\"{99CEE0EE-0814-47B7-9B68-B09B0BA93C5F}\"\r\n                Type=\"Note\"\r\n                DisplayName=\"PendingSharedWithUsersList\"\r\n                Name=\"PendingSharedWithUsersList\"\r\n                StaticName=\"PendingSharedWithUsersList\"\r\n                Group=\"_Hidden\"\r\n                Required=\"FALSE\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                ReadOnly=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n            />";

		// Token: 0x04009062 RID: 36962
		private const string SharedWithFieldIDString = "{87A7E377-8FB7-4B4C-B2A1-934B730A0738}";

		// Token: 0x04009063 RID: 36963
		internal const string SharedWithFieldName = "Shared With";

		// Token: 0x04009064 RID: 36964
		private const string SharedWithFieldSchema = "<Field\r\n                ID=\"{87A7E377-8FB7-4B4C-B2A1-934B730A0738}\"\r\n                Type=\"UserMulti\"\r\n                DisplayName=\"Shared With\"\r\n                Name=\"Shared With\"\r\n                StaticName=\"Shared With\"\r\n                Group=\"_Hidden\"\r\n                Required=\"FALSE\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                Mult=\"TRUE\"\r\n                List=\"UserInfo\"\r\n                Hidden=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n            />";

		// Token: 0x04009065 RID: 36965
		internal static Guid FeatureId = new Guid("1DC7EF66-B389-45DF-BCC1-92CC337E1DDC");

		// Token: 0x04009066 RID: 36966
		private static readonly Guid PendingSharedWithUsersFieldID = new Guid("{99CEE0EE-0814-47B7-9B68-B09B0BA93C5F}");

		// Token: 0x02001601 RID: 5633
		internal static class RSIListFieldDisplayNames
		{
			// Token: 0x04009067 RID: 36967
			internal const string WebUrl = "Web Url";

			// Token: 0x04009068 RID: 36968
			internal const string ListId = "ListId";

			// Token: 0x04009069 RID: 36969
			internal static string FileSystemObjectType = "FileSystemObjectType";

			// Token: 0x0400906A RID: 36970
			internal static string ItemUniqueId = "ItemUniqueId";

			// Token: 0x0400906B RID: 36971
			internal static string ItemId = "Item Id";

			// Token: 0x0400906C RID: 36972
			internal static string ParentListViewUrl = "Parent ListView Url";

			// Token: 0x0400906D RID: 36973
			internal static string ProgId = "Prog Id";

			// Token: 0x0400906E RID: 36974
			internal static string RecentlySharedItemPath = "RecentlySharedItemPath";

			// Token: 0x0400906F RID: 36975
			internal static string ServerRedirectedEmbedUrl = "Server Redirected Embed Url";

			// Token: 0x04009070 RID: 36976
			internal static string ServerRedirectedPreviewUrl = "Server Redirected Preview Url";

			// Token: 0x04009071 RID: 36977
			internal static string ServerRedirectedUrl = "Server Redirected Url";

			// Token: 0x04009072 RID: 36978
			internal static string ServerRelativeUrl = "Server Relative Url";

			// Token: 0x04009073 RID: 36979
			internal static string SharedDate = "Shared Date";

			// Token: 0x04009074 RID: 36980
			internal static string SharedWith = "Shared With";

			// Token: 0x04009075 RID: 36981
			internal static string SiteId = "SiteId";

			// Token: 0x04009076 RID: 36982
			internal static string SiteUrl = "Site Url";

			// Token: 0x04009077 RID: 36983
			internal static string SourceItemModifiedBy = "SourceItemModifiedBy";

			// Token: 0x04009078 RID: 36984
			internal static string WebId = "WebId";

			// Token: 0x04009079 RID: 36985
			internal static string LinkingUrl = "LinkingUrl";
		}
	}
}
