using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPRecentlySharedItemsFeatureReceiver : SPFeatureReceiver
{
	internal static class RSIListFieldDisplayNames
	{
		internal const string WebUrl = "Web Url";

		internal const string ListId = "ListId";

		internal static string FileSystemObjectType = "FileSystemObjectType";

		internal static string ItemUniqueId = "ItemUniqueId";

		internal static string ItemId = "Item Id";

		internal static string ParentListViewUrl = "Parent ListView Url";

		internal static string ProgId = "Prog Id";

		internal static string RecentlySharedItemPath = "RecentlySharedItemPath";

		internal static string ServerRedirectedEmbedUrl = "Server Redirected Embed Url";

		internal static string ServerRedirectedPreviewUrl = "Server Redirected Preview Url";

		internal static string ServerRedirectedUrl = "Server Redirected Url";

		internal static string ServerRelativeUrl = "Server Relative Url";

		internal static string SharedDate = "Shared Date";

		internal static string SharedWith = "Shared With";

		internal static string SiteId = "SiteId";

		internal static string SiteUrl = "Site Url";

		internal static string SourceItemModifiedBy = "SourceItemModifiedBy";

		internal static string WebId = "WebId";

		internal static string LinkingUrl = "LinkingUrl";
	}

	private const int FunSiteWebTemplateID = 10043;

	internal const string PendingSharedWithUsersFieldName = "PendingSharedWithUsersList";

	private const string ObsoletePendingSharedWithUsersFieldName = "PendingSharedWithUsers";

	private const string PendingSharedWithUsersFieldIDString = "{99CEE0EE-0814-47B7-9B68-B09B0BA93C5F}";

	private const string PendingSharedWithUsersFieldSchema = "<Field\r\n                ID=\"{99CEE0EE-0814-47B7-9B68-B09B0BA93C5F}\"\r\n                Type=\"Note\"\r\n                DisplayName=\"PendingSharedWithUsersList\"\r\n                Name=\"PendingSharedWithUsersList\"\r\n                StaticName=\"PendingSharedWithUsersList\"\r\n                Group=\"_Hidden\"\r\n                Required=\"FALSE\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                ReadOnly=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n            />";

	private const string SharedWithFieldIDString = "{87A7E377-8FB7-4B4C-B2A1-934B730A0738}";

	internal const string SharedWithFieldName = "Shared With";

	private const string SharedWithFieldSchema = "<Field\r\n                ID=\"{87A7E377-8FB7-4B4C-B2A1-934B730A0738}\"\r\n                Type=\"UserMulti\"\r\n                DisplayName=\"Shared With\"\r\n                Name=\"Shared With\"\r\n                StaticName=\"Shared With\"\r\n                Group=\"_Hidden\"\r\n                Required=\"FALSE\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                Mult=\"TRUE\"\r\n                List=\"UserInfo\"\r\n                Hidden=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n            />";

	internal static Guid FeatureId = new Guid("1DC7EF66-B389-45DF-BCC1-92CC337E1DDC");

	private static readonly Guid PendingSharedWithUsersFieldID = new Guid("{99CEE0EE-0814-47B7-9B68-B09B0BA93C5F}");

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(6297668u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPRecentlySharedItemsFeatureReceiver.FeatureActivated: Start");
		SPSite sPSite = properties.Feature.Parent as SPSite;
		if (SPGlobal.IsSPO)
		{
			if (sPSite.RootWeb.WebTemplateId != 10043)
			{
				if (sPSite.RootWeb.WebTemplateId == 54)
				{
					return;
				}
				ULS.SendTraceTag(6297669u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "This feature is intended for fundamental sites only (SPO).");
				throw new InvalidOperationException("This feature can only be activated on fundamental sites.");
			}
		}
		else if (sPSite.RootWeb.WebTemplateId != 54)
		{
			ULS.SendTraceTag(16831453u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "This feature can only be activated on the MySiteHost site in SharePoint Server (on-premises).");
			throw new InvalidOperationException("This feature can only be activated on my site host sites.");
		}
		CreateRecentlySharedItemsList(sPSite);
		ULS.SendTraceTag(6297670u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPRecentlySharedItemsFeatureReceiver.FeatureActivated: End");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(6297671u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPRecentlySharedItemsFeatureReceiver.FeatureDeactivating: Start");
		SPSite sPSite = properties.Feature.Parent as SPSite;
		SPList sPList = sPSite.RootWeb.Lists.TryGetList("Recently Shared Items");
		if (sPList != null)
		{
			ULS.SendTraceTag(6297672u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPRecentlySharedItemsFeatureReceiver: Deleting RSI list.");
			try
			{
				sPList.Delete();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6297673u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to delete RSI list. Please retry by running disable-spfeature \"RecentlySharedItems\" -Url {0}. Exception: {1}", sPSite.RootWeb.Url, ex.ToString());
				throw;
			}
		}
		ULS.SendTraceTag(6297674u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPRecentlySharedItemsFeatureReceiver.FeatureDeactivating: End");
	}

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
			if (!(feature.Parent is SPSite sPSite))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "FeatureIsNotSiteScope"));
			}
			ULS.SendTraceTag(6299712u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Begin Do" + upgradeActionName + "() [SPWeb Url=" + sPSite.RootWeb.Url + "]");
			string text;
			if ((text = upgradeActionName) != null && text == "RecentlySharedItems_UpdateRSIListSchema")
			{
				RecentlySharedItems_UpdateRSIListSchema(sPSite);
			}
			else
			{
				ULS.SendTraceTag(16831454u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPRecentlySharedItemsFeatureReceiver.FeatureUpgrading: No such upgrade action: {0}", upgradeActionName);
			}
			ULS.SendTraceTag(6299713u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "End Do" + upgradeActionName + "() [SPWeb Url=" + sPSite.RootWeb.Url + "]");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6299714u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPRecentlySharedItemsFeatureReceiver.FeatureUpgrading: Exception: {0}", ex.ToString());
			throw;
		}
		base.FeatureUpgrading(properties, upgradeActionName, parameters);
	}

	internal void CreateRecentlySharedItemsList(SPSite site)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreateRecentlySharedItemsList", TaggingUtilities.ReserveTag(8794564u), TaggingUtilities.ReserveTag(8794565u), TaggingUtilities.ReserveTag(8794566u));
		SPListCollection lists = site.RootWeb.Lists;
		SPList sPList = lists.TryGetList("Recently Shared Items");
		if (sPList == null)
		{
			Guid uniqueID = lists.Add("Recently Shared Items", "SharePoint list for recently shared items", SPListTemplateType.GenericList);
			sPList = lists[uniqueID];
			sPList.Hidden = true;
			sPList.BreakRoleInheritance(copyRoleAssignments: false);
		}
		else
		{
			ULS.SendTraceTag(6297675u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPRecentlySharedItemsManager.CreateRecentlySharedItemsList: List to be created already exists. Ensuring correct list schema.");
		}
		SPListUtility.EnsureField(sPList.Fields, RSIListFieldDisplayNames.ItemUniqueId, SPFieldType.Guid, required: true);
		SPListUtility.EnsureField(sPList.Fields, RSIListFieldDisplayNames.SiteId, SPFieldType.Guid, required: true);
		SPListUtility.EnsureField(sPList.Fields, RSIListFieldDisplayNames.WebId, SPFieldType.Guid, required: true);
		SPListUtility.EnsureField(sPList.Fields, RSIListFieldDisplayNames.SharedDate, SPFieldType.DateTime, required: true);
		SPListUtility.EnsureField(sPList.Fields, RSIListFieldDisplayNames.FileSystemObjectType, SPFieldType.Text, required: false);
		SPListUtility.EnsureField(sPList.Fields, RSIListFieldDisplayNames.ItemId, SPFieldType.Integer, required: false);
		SPListUtility.EnsureField(sPList.Fields, RSIListFieldDisplayNames.ServerRelativeUrl, SPFieldType.Text, required: false);
		SPListUtility.EnsureField(sPList.Fields, RSIListFieldDisplayNames.RecentlySharedItemPath, SPFieldType.Text, required: false);
		SPListUtility.EnsureField(sPList.Fields, RSIListFieldDisplayNames.ParentListViewUrl, SPFieldType.Text, required: false);
		SPListUtility.EnsureField(sPList.Fields, RSIListFieldDisplayNames.ServerRedirectedUrl, SPFieldType.Text, required: false);
		SPListUtility.EnsureField(sPList.Fields, RSIListFieldDisplayNames.ServerRedirectedEmbedUrl, SPFieldType.Text, required: false);
		SPListUtility.EnsureField(sPList.Fields, RSIListFieldDisplayNames.ServerRedirectedPreviewUrl, SPFieldType.Text, required: false);
		SPListUtility.EnsureField(sPList.Fields, RSIListFieldDisplayNames.SiteUrl, SPFieldType.Text, required: false);
		SPListUtility.EnsureField(sPList.Fields, RSIListFieldDisplayNames.ProgId, SPFieldType.Text, required: false);
		SPListUtility.EnsureField(sPList.Fields, RSIListFieldDisplayNames.SourceItemModifiedBy, SPFieldType.Text, required: false);
		SPListUtility.EnsureField(sPList.Fields, "Web Url", SPFieldType.Text, required: false);
		SPListUtility.EnsureField(sPList.Fields, "ListId", SPFieldType.Text, required: false);
		try
		{
			SPListUtility.EnsureField(sPList.Fields, RSIListFieldDisplayNames.LinkingUrl, SPFieldType.Text, required: false);
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6649754u), "RSI Create List - Error creating LinkingUrl field");
			ULS.SendExceptionTag(6649755u, ULSCat.msoulscat_WSS_DocumentSharing, ex, "SPRecentlySharedItemsManager.CreateRecentlySharedItemsList: Failed to ensure LinkingUrl field.");
		}
		SPListUtility.EnsureFieldAsXml(sPList.Fields, PendingSharedWithUsersFieldID, "<Field\r\n                ID=\"{99CEE0EE-0814-47B7-9B68-B09B0BA93C5F}\"\r\n                Type=\"Note\"\r\n                DisplayName=\"PendingSharedWithUsersList\"\r\n                Name=\"PendingSharedWithUsersList\"\r\n                StaticName=\"PendingSharedWithUsersList\"\r\n                Group=\"_Hidden\"\r\n                Required=\"FALSE\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                ReadOnly=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n            />");
		SPListUtility.EnsureFieldAsXml(sPList.Fields, RSIListFieldDisplayNames.SharedWith, "<Field\r\n                ID=\"{87A7E377-8FB7-4B4C-B2A1-934B730A0738}\"\r\n                Type=\"UserMulti\"\r\n                DisplayName=\"Shared With\"\r\n                Name=\"Shared With\"\r\n                StaticName=\"Shared With\"\r\n                Group=\"_Hidden\"\r\n                Required=\"FALSE\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                Mult=\"TRUE\"\r\n                List=\"UserInfo\"\r\n                Hidden=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n            />");
		SPListUtility.EnsureIndexedColumn(sPList, "ItemUniqueId");
		SPListUtility.EnsureIndexedColumn(sPList, "SiteId");
		SPListUtility.EnsureIndexedColumn(sPList, "WebId");
		SPListUtility.EnsureEventReceiver(sPList.EventReceivers, SPEventReceiverType.ItemAdded, typeof(SPRecentlySharedItemEventReceiver).Assembly.FullName, typeof(SPRecentlySharedItemEventReceiver).FullName);
		SPListUtility.EnsureEventReceiver(sPList.EventReceivers, SPEventReceiverType.ItemUpdated, typeof(SPRecentlySharedItemEventReceiver).Assembly.FullName, typeof(SPRecentlySharedItemEventReceiver).FullName);
		sPList.Update();
		sPReliabilityMonitor.Success();
	}

	private void RecentlySharedItems_UpdateRSIListSchema(SPSite site)
	{
		try
		{
			SPList sPList = site.RootWeb.Lists.TryGetList("Recently Shared Items");
			if (sPList != null)
			{
				EnsureRecentlySharedItemsListSchema(sPList);
				return;
			}
			ULS.SendTraceTag(24421322u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "list, [{0}], does not exist at site with URL {1}", "Recently Shared Items", site.Url);
		}
		catch (Exception ex)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "Error updating group document and shared with us view for SPSite: {0}. Exception: {1}.", new object[2]
			{
				site.Url,
				ex.ToString()
			});
			ULS.SendTraceTag(6299715u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, output);
			throw;
		}
	}

	internal static void EnsureRecentlySharedItemsListSchema(SPList list)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RecentlySharedItems_UpdateRSIListSchema", TaggingUtilities.ReserveTag(8941954u), TaggingUtilities.ReserveTag(8941955u), TaggingUtilities.ReserveTag(8941956u));
		string fullName = typeof(SPRecentlySharedItemEventReceiver).Assembly.FullName;
		string fullName2 = typeof(SPRecentlySharedItemEventReceiver).FullName;
		SPWeb parentWeb = list.ParentWeb;
		bool allowUnsafeUpdates = parentWeb.AllowUnsafeUpdates;
		try
		{
			parentWeb.AllowUnsafeUpdates = true;
			bool flag = false;
			flag |= SPListUtility.EnsureFieldAsXml(list.Fields, PendingSharedWithUsersFieldID, "<Field\r\n                ID=\"{99CEE0EE-0814-47B7-9B68-B09B0BA93C5F}\"\r\n                Type=\"Note\"\r\n                DisplayName=\"PendingSharedWithUsersList\"\r\n                Name=\"PendingSharedWithUsersList\"\r\n                StaticName=\"PendingSharedWithUsersList\"\r\n                Group=\"_Hidden\"\r\n                Required=\"FALSE\"\r\n                Sealed=\"TRUE\"\r\n                AllowDeletion=\"FALSE\"\r\n                ReadOnly=\"TRUE\"\r\n                ShowInDisplayForm=\"FALSE\"\r\n                ShowInEditForm=\"FALSE\"\r\n                ShowInListSettings=\"FALSE\"\r\n                Viewable=\"FALSE\"\r\n            />");
			flag |= SPListUtility.EnsureField(list.Fields, RSIListFieldDisplayNames.RecentlySharedItemPath, SPFieldType.Text, required: false);
			flag |= SPListUtility.EnsureField(list.Fields, RSIListFieldDisplayNames.LinkingUrl, SPFieldType.Text, required: false);
			flag |= DeleteField(list.Fields, "PendingSharedWithUsers");
			flag |= SPListUtility.EnsureField(list.Fields, "ListId", SPFieldType.Text, required: false);
			flag |= SPListUtility.EnsureField(list.Fields, "Web Url", SPFieldType.Text, required: false);
			flag |= SPListUtility.EnsureFieldType(list.Fields, RSIListFieldDisplayNames.ServerRelativeUrl, SPFieldType.Note);
			flag |= SPListUtility.EnsureFieldType(list.Fields, RSIListFieldDisplayNames.RecentlySharedItemPath, SPFieldType.Note);
			flag |= SPListUtility.EnsureFieldType(list.Fields, RSIListFieldDisplayNames.ParentListViewUrl, SPFieldType.Note);
			flag |= SPListUtility.EnsureFieldType(list.Fields, RSIListFieldDisplayNames.ServerRedirectedUrl, SPFieldType.Note);
			flag |= SPListUtility.EnsureFieldType(list.Fields, RSIListFieldDisplayNames.ServerRedirectedEmbedUrl, SPFieldType.Note);
			flag |= SPListUtility.EnsureFieldType(list.Fields, RSIListFieldDisplayNames.ServerRedirectedPreviewUrl, SPFieldType.Note);
			flag |= SPListUtility.EnsureFieldType(list.Fields, RSIListFieldDisplayNames.SiteUrl, SPFieldType.Note);
			flag |= SPListUtility.EnsureFieldType(list.Fields, RSIListFieldDisplayNames.SourceItemModifiedBy, SPFieldType.Note);
			flag |= SPListUtility.EnsureFieldType(list.Fields, RSIListFieldDisplayNames.LinkingUrl, SPFieldType.Note);
			flag |= SPListUtility.EnsureFieldType(list.Fields, "Web Url", SPFieldType.Note);
			flag |= SPListUtility.EnsureEventReceiver(list.EventReceivers, SPEventReceiverType.ItemAdded, fullName, fullName2);
			if (flag | SPListUtility.EnsureEventReceiver(list.EventReceivers, SPEventReceiverType.ItemUpdated, fullName, fullName2))
			{
				ULS.SendTraceTag(6299716u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPRecentlySharedItemsManager.EnsureRecentlySharedItemsListSchema: Upodating list '{0}' under site '{1}'.", list.Title, list.ParentWeb.Url);
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ManageLists))
				{
					list.Update();
					sPReliabilityMonitor.Success();
					return;
				}
			}
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8941957u), "EnsureRecentlySharedItemsListSchema: no need to update list");
		}
		finally
		{
			parentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	private static bool DeleteField(SPFieldCollection fields, string name)
	{
		bool result = false;
		SPField fieldByDisplayName = fields.GetFieldByDisplayName(name, bThrowException: false);
		if (fieldByDisplayName != null)
		{
			ULS.SendTraceTag(6299720u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPRecentlySharedItemsManager.DeleteField: Deleting field '{0}'.", name);
			fieldByDisplayName.Delete();
			result = true;
		}
		else
		{
			ULS.SendTraceTag(6299721u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPRecentlySharedItemsManager.DeleteField: Field '{0}' not found. Skipping delete.", name);
		}
		return result;
	}
}
