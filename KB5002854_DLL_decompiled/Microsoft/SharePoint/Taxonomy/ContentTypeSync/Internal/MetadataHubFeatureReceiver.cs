using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;

internal sealed class MetadataHubFeatureReceiver : SPFeatureReceiver
{
	private static readonly Guid PublishActionFeatureId = new Guid("DD903064-C9D8-4718-B4E7-8AB9BD039FFF");

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			throw new InvalidOperationException();
		}
		SPWeb currentWeb = val.RootWeb;
		ULS.SendTraceTag(947482987u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Activating MetadataHub feature");
		CultureUtility.RunWithWebCulture(currentWeb, delegate
		{
			EnsureCabListExists(currentWeb);
			EnsureLogList(currentWeb, isApplicationLog: true);
		});
		((StringDictionary)(object)currentWeb.Properties)["MetadataHubPreviousToken"] = ((object)currentWeb.CurrentChangeToken).ToString();
		currentWeb.Properties.Update();
		ULS.SendTraceTag(947482988u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Activating MetadataPublish feature on the root web");
		if (currentWeb.Features[PublishActionFeatureId] == null)
		{
			currentWeb.Features.Add(PublishActionFeatureId);
			ULS.SendTraceTag(947482989u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Activated MetadataPublish feature on the root web");
		}
		ULS.SendTraceTag(947482990u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Activated MetadataHub feature");
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "21ABFB05-8F2E-4595-A8BD-86FFBECA8114" })]
	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			throw new InvalidOperationException();
		}
		SPWeb rootWeb = val.RootWeb;
		ULS.SendTraceTag(947482991u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Deactivating MetadataHub feature");
		SyndicationUtility.RemoveList(rootWeb, "PackageList");
		SyndicationUtility.RemoveList(rootWeb, "ContentTypeAppLog");
		if (((StringDictionary)(object)rootWeb.Properties).ContainsKey("MetadataHubPreviousToken"))
		{
			((StringDictionary)(object)rootWeb.Properties).Remove("MetadataHubPreviousToken");
			rootWeb.Properties.Update();
		}
		ULS.SendTraceTag(947482992u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Removing MetadataPublish feature from the root web");
		if (rootWeb.Features[PublishActionFeatureId] != null)
		{
			rootWeb.Features.Remove(PublishActionFeatureId);
			ULS.SendTraceTag(947483191u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Removed MetadataPublish feature from the root web");
		}
		ULS.SendTraceTag(947483238u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Deactivated MetadataHub feature");
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		if (properties != null && properties.Feature != null)
		{
			object parent = properties.Feature.Parent;
			SPSite val = (SPSite)((parent is SPSite) ? parent : null);
			if (val != null && !string.IsNullOrEmpty(upgradeActionName) && upgradeActionName.Equals("RepublishContentTypes"))
			{
				ULS.SendTraceTag(6676823u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Republishing content types on upgrade");
				RepublishContentTypes(val);
				ULS.SendTraceTag(6676824u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished republishing content types");
			}
		}
	}

	private static void EnsureCabListExists(SPWeb rootWeb)
	{
		SPList val = HubConstants.GetPackageList(rootWeb);
		if (val == null)
		{
			Guid guid = rootWeb.Lists.Add("PackageList", Resources.GetString("CabListDescription"), (SPListTemplateType)100);
			val = rootWeb.Lists.GetList(guid, false);
			val.Title = Resources.GetString("CabListTitle");
			val.Hidden = true;
			val.AllowDeletion = false;
			val.Update();
		}
		else
		{
			bool flag = false;
			if (!val.Hidden)
			{
				val.Hidden = true;
				flag = true;
			}
			if (val.AllowDeletion)
			{
				val.AllowDeletion = false;
				flag = true;
			}
			if (flag)
			{
				val.Update();
			}
		}
		SyndicationUtility.AddFieldIfNotExisting(val, HubConstants.FieldIdStoreId, "StoreId", Resources.GetString("FieldDisplayNameStoreId"), (SPFieldType)14, isRequired: true);
		SyndicationUtility.AddFieldIfNotExisting(val, HubConstants.FieldIdStoreName, "StoreName", Resources.GetString("FieldDisplayNameStoreName"), (SPFieldType)2, isRequired: true);
		SyndicationUtility.AddFieldIfNotExisting(val, HubConstants.FieldIdPackageType, "PackageType", Resources.GetString("FieldDisplayNamePackageType"), (SPFieldType)14, isRequired: true);
		SyndicationUtility.AddFieldIfNotExisting(val, HubConstants.FieldIdPackageId, "PackageId", Resources.GetString("FieldDisplayNamePackageId"), (SPFieldType)2, isRequired: true, isIndexed: true);
		SyndicationUtility.AddFieldIfNotExisting(val, HubConstants.FieldIdUnpublished, "Unpublished", Resources.GetString("FieldDisplayNameUnpublished"), (SPFieldType)8, isRequired: true);
		RemoveViewField(val, SPBuiltInFieldId.LinkTitle);
		SetupListSecurity(val);
	}

	internal static void EnsureLogList(SPWeb rootWeb, bool isApplicationLog)
	{
		SPList val = SyndicationUtility.GetLogList(rootWeb, isApplicationLog);
		if (val == null)
		{
			string text = (isApplicationLog ? "lists/ContentTypeAppLog" : "lists/ContentTypeSyncLog");
			string text2 = (isApplicationLog ? Resources.GetString("ApplicationLogListDescription") : Resources.GetString("SubscriberLogListDescription"));
			string text3 = (isApplicationLog ? "$Resources:osrvcore,ContentTypeApplicationErrorLog;" : "$Resources:osrvcore,ContentTypeSyncErrorLog;");
			Guid guid = rootWeb.Lists.Add(text3, text2, text, Guid.Empty.ToString(), 100, (string)null);
			val = rootWeb.Lists.GetList(guid, false);
			val.Hidden = true;
			val.AllowDeletion = false;
			val.Update();
		}
		else
		{
			bool flag = false;
			if (!val.Hidden)
			{
				val.Hidden = true;
				flag = true;
			}
			if (val.AllowDeletion)
			{
				val.AllowDeletion = false;
				flag = true;
			}
			if (flag)
			{
				val.Update();
			}
		}
		if (isApplicationLog)
		{
			SyndicationUtility.AddFieldIfNotExisting(val, HubConstants.FieldIdStoreId, "StoreId", "$Resources:osrvcore,TaxFieldDisplayNameStoreId;", (SPFieldType)14, isRequired: true);
			SyndicationUtility.AddFieldIfNotExisting(val, HubConstants.FieldIdStoreName, "StoreName", "$Resources:osrvcore,TaxFieldDisplayNameStoreName;", (SPFieldType)2, isRequired: true);
			SyndicationUtility.AddFieldIfNotExisting(val, HubConstants.FieldIdSubscriberSiteUrl, "SiteUrl", "$Resources:osrvcore,TaxFieldDisplayNameSubscriberSiteUrl;", (SPFieldType)11, isRequired: true);
		}
		SyndicationUtility.AddFieldIfNotExisting(val, SyndicationUtility.FieldIdPublishedObjectName, "PublishedObjectName", "$Resources:osrvcore,TaxFieldDisplayNamePublishedObjectName;", (SPFieldType)2, isRequired: false);
		SyndicationUtility.AddFieldIfNotExisting(val, SyndicationUtility.FieldIdFailureStage, "Failure Stage", "$Resources:osrvcore,TaxFieldDisplayNameFailureStage;", (SPFieldType)2, isRequired: true);
		SyndicationUtility.AddFieldIfNotExisting(val, SyndicationUtility.FieldIdFailureMessage, "Failure Message", "$Resources:osrvcore,TaxFieldDisplayNameFailureMessage;", (SPFieldType)2, isRequired: true);
		SyndicationUtility.AddFieldIfNotExisting(val, SyndicationUtility.FieldIdFailureTime, "Failure Time", "$Resources:osrvcore,TaxFieldDisplayNameFailureTime;", (SPFieldType)4, isRequired: true);
		SetupListSecurity(val);
	}

	private static void SetupListSecurity(SPList list)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I8
		ULS.SendTraceTag(1668965431u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Setting up list security for list {0}", list.Title);
		bool flag = false;
		if (!((SPSecurableObject)list).HasUniqueRoleAssignments)
		{
			((SPSecurableObject)list).BreakRoleInheritance(false);
			flag = true;
		}
		if (list.EnableFolderCreation)
		{
			list.EnableFolderCreation = false;
			flag = true;
		}
		if (list.AllowEveryoneViewItems)
		{
			list.AllowEveryoneViewItems = false;
			flag = true;
		}
		if ((long)list.AnonymousPermMask64 != 0)
		{
			list.AnonymousPermMask64 = (SPBasePermissions)0;
			flag = true;
		}
		if (flag)
		{
			list.Update();
			ULS.SendTraceTag(1668965432u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Updated security for list {0}", list.Title);
		}
		else
		{
			ULS.SendTraceTag(1701262442u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "No need to update security for list {0}", list.Title);
		}
	}

	private static void RemoveViewField(SPList list, Guid fieldGuid)
	{
		SPField val = null;
		try
		{
			val = list.Fields[fieldGuid];
		}
		catch (ArgumentException)
		{
			val = null;
		}
		if (val != null)
		{
			SPView defaultView = list.DefaultView;
			SPViewFieldCollection viewFields = defaultView.ViewFields;
			if (viewFields.Exists(val.InternalName))
			{
				viewFields.Delete(val);
			}
			defaultView.Update();
		}
	}

	private static void RepublishContentTypes(SPSite site)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ContentTypePublisher contentTypePublisher = new ContentTypePublisher(site);
			foreach (SPContentType item in (SPBaseCollection)site.RootWeb.ContentTypes)
			{
				SPContentType val = item;
				if (contentTypePublisher.IsPublished(val))
				{
					ULS.SendTraceTag(6676826u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Republishing content type " + val.Id);
					contentTypePublisher.Publish(val);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6676827u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Exception while republishing content types during hub feature upgrade: {0}", ex.ToString());
		}
	}
}
