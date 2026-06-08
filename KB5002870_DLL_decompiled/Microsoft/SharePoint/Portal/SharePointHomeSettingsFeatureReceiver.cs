using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.UserProfiles;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SharePointHomeSettingsFeatureReceiver : SPFeatureReceiver
{
	private const string OrgLinksName = "SharePointHomeOrgLinks";

	private const string OrgLinksUrl = "Lists/SharePointHomeOrgLinks";

	private const string SharePointHomeOrgLinksAdminGroupId = "SharePointHomeOrgLinksAdminGroupId";

	private const string SharePointHomeOrgLinksEditorGroupId = "SharePointHomeOrgLinksEditorGroupId";

	private const string SharePointHomeOrgLinksViewerGroupId = "SharePointHomeOrgLinksViewerGroupId";

	private const string TitleFieldDisplayName = "Title";

	private const string UrlFieldDisplayName = "Url";

	private const string PriorityFieldDisplayName = "Priority";

	private const string SPAppFieldDisplayName = "MobileAppVisible";

	private const int priorityGranularity = 10000;

	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		CommonUtilities.ConfirmNotNull((object)receiverProperties, "receiverProperties");
		CommonUtilities.ConfirmNotNull((object)receiverProperties.Feature, "receiverProperties.Feature");
		CommonUtilities.ConfirmNotNull(receiverProperties.Feature.Parent, "receiverProperties.Feature.Parent");
		ULS.SendTraceTag(17920988u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "SharePointHomeSettings.OrgLinks: activation event handled.");
		object parent = receiverProperties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val.RootWeb != null)
		{
			SPList orgLinks = CreateOrgLinksList(val.RootWeb);
			AddOrgLinksSecuritySettings(val.RootWeb, orgLinks);
			MigrateExistedOrgLinks(orgLinks);
		}
		else
		{
			ULS.SendTraceTag(17920989u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "SharePointHomeSettings.OrgLinks: root web is empty.");
		}
		ULS.SendTraceTag(17920990u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "SharePointHomeSettings.OrgLinks: FeatureActivated end.");
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(17920991u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "SharePointHomeSettings.OrgLinks: Installed SharePointHomeSettings Feature.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(17920992u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "SharePointHomeSettings.OrgLinks: Uninstalling SharePointHomeSettings Feature.");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(17920993u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "SharePointHomeSettings.OrgLinks: Deactivating SharePointHomeSettings Feature.");
	}

	internal static SPList CreateOrgLinksList(SPWeb rootWeb)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		SPList orgLinks = null;
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(rootWeb, (CodeToRun)delegate
		{
			CommonUtilities.TryGetListByUrl(rootWeb, "Lists/SharePointHomeOrgLinks", ref orgLinks);
			if (orgLinks == null)
			{
				ULS.SendTraceTag(17920994u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeSettings.OrgLinks: The OrgLinks list does not exist. Start to create one now.");
				bool flag = false;
				SPListCollection lists = rootWeb.Lists;
				orgLinks = ProvisioningHelper.AddList(lists, "Lists/SharePointHomeOrgLinks", "SharePointHomeOrgLinks", "$Resources:spscore,SharePointHomeOrgLinksListDescription;", WssFeatureIds.CustomList, (Guid[])null, (SPListTemplateType)100, ref flag);
			}
			else
			{
				ULS.SendTraceTag(17920995u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeSettings.OrgLinks: OrgLinks '{0}' is created.", "SharePointHomeOrgLinks");
			}
		});
		if (!orgLinks.Hidden)
		{
			orgLinks = InitOrgLinks(rootWeb, orgLinks);
			orgLinks.Hidden = true;
			orgLinks.Update();
		}
		return orgLinks;
	}

	internal static SPList InitOrgLinks(SPWeb rootWeb, SPList orgLinks)
	{
		ULS.SendTraceTag(17921024u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeSettings.OrgLinks: Start to add fields on OrgLinks.");
		ProvisioningHelper.AddFieldToList(orgLinks, "Title", (SPFieldType)2, true, (bool?)null, (bool?)null);
		ProvisioningHelper.AddFieldToList(orgLinks, "Url", (SPFieldType)11, false, (bool?)null, (bool?)null);
		ProvisioningHelper.AddNumberFieldToList(orgLinks, "Priority", (SPNumberFormatTypes)(-1), false, true);
		ProvisioningHelper.AddFieldToList(orgLinks, "MobileAppVisible", (SPFieldType)8, false, (bool?)null, (bool?)null);
		ULS.SendTraceTag(17921025u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeSettings.OrgLinks: Finish adding fields on OrgLinks.");
		SPView defaultView = orgLinks.DefaultView;
		if (defaultView != null)
		{
			ULS.SendTraceTag(17921026u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeSettings.OrgLinks: Start to create default view.");
			SPViewFieldCollection viewFields = defaultView.ViewFields;
			RootProvisioner.SetDefaultPagingLimits(defaultView);
			ProvisioningHelper.AddFieldToView(orgLinks, orgLinks.Fields["Url"].Id, viewFields);
			ProvisioningHelper.AddFieldToView(orgLinks, orgLinks.Fields["Priority"].Id, viewFields);
			ProvisioningHelper.AddFieldToView(orgLinks, orgLinks.Fields["MobileAppVisible"].Id, viewFields);
			defaultView.Query = "<OrderBy><FieldRef Name=\"Priority\" Ascending=\"FALSE\" /></OrderBy>";
			defaultView.Update();
			ULS.SendTraceTag(17921027u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeSettings.OrgLinks: Finish creating default view.");
		}
		else
		{
			ULS.SendTraceTag(17921028u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeSettings.OrgLinks: doesn't have a view - skipped adding fields to view");
		}
		return orgLinks;
	}

	internal static void AddOrgLinksSecuritySettings(SPWeb rootWeb, SPList orgLinks)
	{
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected O, but got Unknown
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Expected O, but got Unknown
		SPGroup val = null;
		SPGroup val2 = null;
		SPGroup val3 = null;
		checked
		{
			CultureInfo cultureInfo = new CultureInfo((int)rootWeb.Language);
			string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,SharePointHomeSettingsAdminsGroupName;", (string)null, (uint)cultureInfo.LCID);
			string localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,SharePointHomeSettingsAdminsGroupDescription;", (string)null, (uint)cultureInfo.LCID);
			string localizedString3 = SPUtility.GetLocalizedString("$Resources:spscore,SharePointHomeSettingsContributorsGroupName;", (string)null, (uint)cultureInfo.LCID);
			string localizedString4 = SPUtility.GetLocalizedString("$Resources:spscore,SharePointHomeSettingsContributorsGroupDescription;", (string)null, (uint)cultureInfo.LCID);
			string localizedString5 = SPUtility.GetLocalizedString("$Resources:spscore,SharePointHomeSettingsViewersGroupName;", (string)null, (uint)cultureInfo.LCID);
			string localizedString6 = SPUtility.GetLocalizedString("$Resources:spscore,SharePointHomeSettingsViewersGroupDescription;", (string)null, (uint)cultureInfo.LCID);
			SPUser val4 = rootWeb.Site.Owner;
			if (val4.IsDomainGroup)
			{
				val4 = rootWeb.Site.SystemAccount;
			}
			bool flag = true;
			if (((SPMember)rootWeb.Site.SystemAccount).ID == ((SPMember)val4).ID)
			{
				flag = false;
			}
			try
			{
				ULS.SendTraceTag(17921029u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeSettings.OrgLinks: Creating SharePoint Home security groups.");
				val = CommonUtilities.AddSPGroup(rootWeb, val4, (SPGroup)null, localizedString, localizedString2, flag, true);
				val2 = CommonUtilities.AddSPGroup(rootWeb, val4, val, localizedString3, localizedString4, flag, true);
				val3 = CommonUtilities.AddSPGroup(rootWeb, val4, val, localizedString5, localizedString6, flag, false);
				ULS.SendTraceTag(17921030u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeSettings.OrgLinks: Created SharePoint security groups succesfully.");
				if (ServerApplication.IsSPO)
				{
					CommonUtilities.AddAllUsersToGroup(rootWeb.Site, val3, false);
				}
				else
				{
					CommonUtilities.AddAllUsersToGroup(rootWeb.Site, val3, true);
				}
				if (orgLinks != null)
				{
					CommonUtilities.RemoveAllPermissions((SPSecurableObject)(object)orgLinks);
					((SPSecurableObject)orgLinks).BreakRoleInheritance(false);
					if (val != null)
					{
						SPRoleAssignment val5 = new SPRoleAssignment((SPPrincipal)(object)val);
						SPRoleDefinition byType = rootWeb.RoleDefinitions.GetByType((SPRoleType)5);
						val5.RoleDefinitionBindings.Add(byType);
						((SPSecurableObject)orgLinks).RoleAssignments.Add(val5);
						if (!orgLinks.RootFolder.Properties.Contains("SharePointHomeOrgLinksAdminGroupId"))
						{
							orgLinks.RootFolder.Properties.Add("SharePointHomeOrgLinksAdminGroupId", ((SPMember)val).ID);
						}
						else
						{
							orgLinks.RootFolder.Properties["SharePointHomeOrgLinksAdminGroupId"] = ((SPMember)val).ID;
						}
					}
					if (val2 != null)
					{
						SPRoleAssignment val6 = new SPRoleAssignment((SPPrincipal)(object)val2);
						SPRoleDefinition byType2 = rootWeb.RoleDefinitions.GetByType((SPRoleType)6);
						val6.RoleDefinitionBindings.Add(byType2);
						((SPSecurableObject)orgLinks).RoleAssignments.Add(val6);
						if (!orgLinks.RootFolder.Properties.Contains("SharePointHomeOrgLinksEditorGroupId"))
						{
							orgLinks.RootFolder.Properties.Add("SharePointHomeOrgLinksEditorGroupId", ((SPMember)val2).ID);
						}
						else
						{
							orgLinks.RootFolder.Properties["SharePointHomeOrgLinksEditorGroupId"] = ((SPMember)val2).ID;
						}
					}
					if (val3 != null)
					{
						SPRoleAssignment val7 = new SPRoleAssignment((SPPrincipal)(object)val3);
						SPRoleDefinition byType3 = rootWeb.RoleDefinitions.GetByType((SPRoleType)2);
						val7.RoleDefinitionBindings.Add(byType3);
						((SPSecurableObject)orgLinks).RoleAssignments.Add(val7);
						if (!orgLinks.RootFolder.Properties.Contains("SharePointHomeOrgLinksViewerGroupId"))
						{
							orgLinks.RootFolder.Properties.Add("SharePointHomeOrgLinksViewerGroupId", ((SPMember)val3).ID);
						}
						else
						{
							orgLinks.RootFolder.Properties["SharePointHomeOrgLinksViewerGroupId"] = ((SPMember)val3).ID;
						}
					}
					orgLinks.RootFolder.Update();
				}
				else
				{
					ULS.SendTraceTag(17921031u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeSettings.OrgLinks: The OrgLinks list does not exist. finish to create one now.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(17921032u, ULSCat.msoulscat_SPS_BusinessData, ex, "SharePointHomeSettings.OrgLinks: SharePointHomeSettings failed adding security groups.");
				throw ex;
			}
		}
	}

	internal static void MigrateExistedOrgLinks(SPList orgLinks)
	{
		if (((SPBaseCollection)orgLinks.Items).Count > 0)
		{
			return;
		}
		checked
		{
			try
			{
				ULS.SendTraceTag(17921033u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeSettings.OrgLinks: Start to migrate promoted links.");
				TileData[] promotedLinksAsTiles = PromotedSitesViewWorker.GetPromotedLinksAsTiles();
				int num = promotedLinksAsTiles.Length;
				for (int i = 0; i < num; i++)
				{
					TileData val = promotedLinksAsTiles[i];
					SPListItem val2 = orgLinks.AddItem();
					((SPItem)val2)["Title"] = val.Title;
					((SPItem)val2)["Url"] = val.LinkLocation;
					((SPItem)val2)["Priority"] = 10000 * (num - i);
					((SPItem)val2)["MobileAppVisible"] = true;
					((SPItem)val2).Update();
				}
				ULS.SendTraceTag(17921034u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeSettings.OrgLinks: Finish migrating promoted links.");
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(17921035u, ULSCat.msoulscat_SPS_BusinessData, ex, "SharePointHomeSettings.OrgLinks: SharePointHomeSettings failed migrating promoted links.");
				throw ex;
			}
		}
	}

	private static void AddToGroup(SPWeb rootWeb, SPGroup group, string sid)
	{
		if (!string.IsNullOrWhiteSpace(sid))
		{
			ULS.SendTraceTag(17921038u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeSettings.OrgLinks: AddToAdminGroup group sid is '{0}'.", sid);
			SPPrincipalInfo val = SPUtility.ResolvePrincipal(rootWeb, sid, (SPPrincipalType)4, (SPPrincipalSource)8, (SPUserCollection)null, false);
			if (val == null)
			{
				ULS.SendTraceTag(17921039u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "SharePointHomeSettings.OrgLinks: Could not resolve principal.");
				throw new InvalidOperationException();
			}
			string loginName = val.LoginName;
			ULS.SendTraceTag(17921040u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeSettings.OrgLinks: AddToAdminGroup group loginName is '{0}'.", loginName);
			SPUser val2 = rootWeb.EnsureUser(loginName);
			if (val2 != null)
			{
				ULS.SendTraceTag(17921041u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomeSettings.OrgLinks: AddToAdminGroup user exist.", loginName);
				group.AddUser(val2);
			}
		}
	}
}
