using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SharePointHomeCacheFeatureReceiver : SPFeatureReceiver
{
	private const string CacheListName = "SharePointHomeCacheList";

	private const string CacheListUrl = "Lists/SharePointHomeCacheList";

	private const string TitleFieldDisplayName = "Title";

	private const string ValueFieldDisplayName = "Value";

	private const string HashCodeFieldDisplayName = "HashCode";

	private const string VersionFieldDisplayName = "CacheVersion";

	private const string UpdateCacheListPermissionsUpgradeAction = "UpdateCacheListPermissions";

	private const string DropTitleIndexUpgradeAction = "DropTitleIndex";

	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		CommonUtilities.ConfirmNotNull((object)receiverProperties, "receiverProperties");
		CommonUtilities.ConfirmNotNull((object)receiverProperties.Feature, "receiverProperties.Feature");
		CommonUtilities.ConfirmNotNull(receiverProperties.Feature.Parent, "receiverProperties.Feature.Parent");
		ULS.SendTraceTag(18428891u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "SharePointHomeCacheFeatureReceiver: activation event handled.");
		object parent = receiverProperties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val.RootWeb != null)
		{
			CreateCacheList(val.RootWeb);
			UpdateCacheListPermissions(val);
		}
		else
		{
			ULS.SendTraceTag(18428892u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "SharePointHomeCacheFeatureReceiver: root web is empty.");
		}
		ULS.SendTraceTag(18428893u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "SharePointHomeCacheFeatureReceiver: FeatureActivated end.");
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
			ULS.SendTraceTag(19779609u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver.FeatureUpgrading, Starting upgrading: '{0}'", upgradeActionName);
			object parent = properties.Feature.Parent;
			SPSite val = (SPSite)((parent is SPSite) ? parent : null);
			if (val == null)
			{
				ULS.SendTraceTag(19779610u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "SharePointHomeCacheFeatureReceiver.FeatureUpgrading could not find the site.");
				return;
			}
			switch (upgradeActionName)
			{
			case "UpdateCacheListPermissions":
				ULS.SendTraceTag(19779611u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver.FeatureUpgrading, UpdateCacheListPermissionsUpgradeAction");
				UpdateCacheListPermissions(val);
				break;
			case "DropTitleIndex":
				ULS.SendTraceTag(21030560u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver.FeatureUpgrading, DropTitleIndexUpgradeAction");
				DropTitleIndex(val);
				break;
			default:
				ULS.SendTraceTag(19779612u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "SharePointHomeCacheFeatureReceiver.FeatureUpgrading: No such upgrade action: {0}", upgradeActionName);
				break;
			}
			ULS.SendTraceTag(19779613u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver.FeatureUpgrading, Completed upgrading: '{0}'", upgradeActionName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19779614u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "SharePointHomeCacheFeatureReceiver.FeatureUpgrading: Exception: {0}", ex.ToString());
			throw;
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(18428894u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "SharePointHomeCacheFeatureReceiver: Installed SharePointHomeCache Feature.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(18428895u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "SharePointHomeCacheFeatureReceiver: Uninstalling SharePointHomeCache Feature.");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(18428896u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "SharePointHomeCacheFeatureReceiver: Deactivating SharePointHomeCache Feature.");
	}

	internal static SPList CreateCacheList(SPWeb rootWeb)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		SPList cacheList = null;
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(rootWeb, (CodeToRun)delegate
		{
			CommonUtilities.TryGetListByUrl(rootWeb, "Lists/SharePointHomeCacheList", ref cacheList);
			if (cacheList == null)
			{
				ULS.SendTraceTag(18428897u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver: The CacheList list does not exist. Start to create one now.");
				bool flag = false;
				SPListCollection lists = rootWeb.Lists;
				cacheList = ProvisioningHelper.AddList(lists, "Lists/SharePointHomeCacheList", "SharePointHomeCacheList", "$Resources:spscore,SharePointHomecacheListListDescription;", WssFeatureIds.CustomList, (Guid[])null, (SPListTemplateType)100, ref flag);
			}
			else
			{
				ULS.SendTraceTag(18428898u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver: cacheList '{0}' is created.", "SharePointHomeCacheList");
			}
			if (!cacheList.Hidden)
			{
				cacheList = InitCacheList(rootWeb, cacheList);
				cacheList.Hidden = true;
				cacheList.Update();
			}
		});
		return cacheList;
	}

	private static SPList InitCacheList(SPWeb rootWeb, SPList cacheList)
	{
		ULS.SendTraceTag(18428899u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver: Start to add fields on CacheList.");
		ProvisioningHelper.AddFieldToList(cacheList, "Title", (SPFieldType)2, true, (bool?)null, (bool?)null);
		ProvisioningHelper.AddFieldToList(cacheList, "Value", (SPFieldType)3, false, (bool?)null, (bool?)null);
		ProvisioningHelper.AddFieldToList(cacheList, "HashCode", (SPFieldType)2, false, (bool?)null, (bool?)null);
		ProvisioningHelper.AddFieldToList(cacheList, "CacheVersion", (SPFieldType)2, false, (bool?)null, (bool?)null);
		ULS.SendTraceTag(18428928u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver: Finish adding fields on CacheList.");
		SPView defaultView = cacheList.DefaultView;
		if (defaultView != null)
		{
			ULS.SendTraceTag(18428929u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver: Start to create default view.");
			SPViewFieldCollection viewFields = defaultView.ViewFields;
			RootProvisioner.SetDefaultPagingLimits(defaultView);
			ProvisioningHelper.AddFieldToView(cacheList, cacheList.Fields["Value"].Id, viewFields);
			ProvisioningHelper.AddFieldToView(cacheList, cacheList.Fields["HashCode"].Id, viewFields);
			ProvisioningHelper.AddFieldToView(cacheList, cacheList.Fields["CacheVersion"].Id, viewFields);
			defaultView.Update();
			ULS.SendTraceTag(18428930u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver: Finish creating default view.");
		}
		else
		{
			ULS.SendTraceTag(18428931u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver: doesn't have a view - skipped adding fields to view");
		}
		return cacheList;
	}

	internal static bool UpdateCacheListPermissions(SPSite site)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		ULS.SendTraceTag(19779615u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver: start UpdateCacheListPermissions.");
		SPList cacheList = null;
		SPWeb rootWeb = site.RootWeb;
		bool updated = false;
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(rootWeb, (CodeToRun)delegate
		{
			CommonUtilities.TryGetListByUrl(rootWeb, "Lists/SharePointHomeCacheList", ref cacheList);
			if (cacheList != null)
			{
				ULS.SendTraceTag(19779616u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver: UpdateCacheListPermissions, start breaking role inheritance.");
				if (!((SPSecurableObject)cacheList).HasUniqueRoleAssignments)
				{
					ULS.SendTraceTag(19779617u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver: UpdateCacheListPermissions break role inheritance.");
					((SPSecurableObject)cacheList).BreakRoleInheritance(false);
					updated = true;
				}
				else
				{
					ULS.SendTraceTag(19779618u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver: UpdateCacheListPermissions cacheList already has unique role assignments.");
				}
			}
		});
		return updated;
	}

	internal static void DropTitleIndex(SPSite site)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		ULS.SendTraceTag(21030561u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver: start DropTitleIndex.");
		SPList cacheList = null;
		SPWeb rootWeb = site.RootWeb;
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(rootWeb, (CodeToRun)delegate
		{
			if (CommonUtilities.TryGetListByUrl(rootWeb, "Lists/SharePointHomeCacheList", ref cacheList))
			{
				ULS.SendTraceTag(21030562u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver: DropTitleIndex processing cache list.");
				SPFieldCollection fields = cacheList.Fields;
				if (fields != null)
				{
					if (fields.ContainsField("Title"))
					{
						bool flag = false;
						SPField val = fields["Title"];
						if (val.EnforceUniqueValues)
						{
							ULS.SendTraceTag(21030563u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver: DropTitleIndex reset EnforceUniqueValues.");
							val.EnforceUniqueValues = false;
							flag = true;
						}
						if (val.Indexed)
						{
							ULS.SendTraceTag(21030592u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver: DropTitleIndex reset Indexed.");
							val.Indexed = false;
							flag = true;
						}
						if (flag)
						{
							ULS.SendTraceTag(21030593u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver: DropIndexes updating field.");
							val.Update();
						}
					}
					else
					{
						ULS.SendTraceTag(21030594u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "SharePointHomeCacheFeatureReceiver: DropTitleIndex can't find {0} field.", "Title");
					}
				}
				else
				{
					ULS.SendTraceTag(21030595u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "SharePointHomeCacheFeatureReceiver: DropTitleIndex no fields found.");
				}
			}
			else
			{
				ULS.SendTraceTag(21030596u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "SharePointHomeCacheFeatureReceiver: DropTitleIndex cache list not found.", "Title");
			}
		});
		ULS.SendTraceTag(21030597u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeCacheFeatureReceiver: Finish DropTitleIndex.");
	}
}
