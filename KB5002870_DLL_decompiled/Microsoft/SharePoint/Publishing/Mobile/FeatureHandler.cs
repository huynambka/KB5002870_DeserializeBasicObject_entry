using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Design;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Publishing.Mobile;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class FeatureHandler : SPFeatureReceiver
{
	private const string UpgradeActionReplaceChannelNameFieldWithTitleField = "ReplaceChannelNameFieldWithTitleField";

	private const string UpgradeActionReRegisterEventHandlers = "ReRegisterEventHandlers";

	private static SPBasePermissions approveOrManagePermissions = (SPBasePermissions)1082132496;

	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		CommonUtilities.ConfirmNotNull(receiverProperties, "receiverProperties");
		CommonUtilities.ConfirmNotNull(receiverProperties.Feature, "receiverProperties.Feature");
		ULS.SendTraceTag(104064u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Publishing Mobile Feature activation event handled.");
		try
		{
			SPSite currentSite = default(SPSite);
			ref SPSite reference = ref currentSite;
			object parent = receiverProperties.Feature.Parent;
			reference = (SPSite)((parent is SPSite) ? parent : null);
			CmsSecurityUtilities.RunWithWebCulture(currentSite.RootWeb, delegate
			{
				CommonUtilities.ConfirmNotCentralAdminWebApp(currentSite.RootWeb);
				ULS.SendTraceTag(104065u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Calling HandlePublishingMobileActivation() on site '{0}'.", currentSite.Url);
				HandlePublishingMobileActivation(currentSite);
				ULS.SendTraceTag(104066u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "HandlePublishingMobileActivation() completed successfully on site '{0}'.", currentSite.Url);
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(104067u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Publishing Mobile Feature activation failed. Exception: {0}.", ex.ToString());
			throw;
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties receiverProperties)
	{
		CommonUtilities.ConfirmNotNull(receiverProperties, "receiverProperties");
		CommonUtilities.ConfirmNotNull(receiverProperties.Feature, "receiverProperties.Feature");
		CommonUtilities.ConfirmNotNull(receiverProperties.Feature.Parent, "receiverProperties.Feature.Parent");
		ULS.SendTraceTag(104068u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Publishing Mobile Feature deactivation event handled.");
		try
		{
			SPSite currentSite = default(SPSite);
			ref SPSite reference = ref currentSite;
			object parent = receiverProperties.Feature.Parent;
			reference = (SPSite)((parent is SPSite) ? parent : null);
			CmsSecurityUtilities.RunWithWebCulture(currentSite.RootWeb, delegate
			{
				DeviceChannelEventReceiver.Unregister(Utilities.GetMobileChannelsList(currentSite.RootWeb), currentSite.Url);
				ULS.SendTraceTag(104069u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "DeviceChannelEventReceiver.Unregister() completed successfully on site '{0}'.", currentSite.Url);
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(104070u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Publishing Mobile Feature activation failed. Exception: {0}.", ex.ToString());
			throw;
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(104071u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Publishing Mobile feature installing.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(104072u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Publishing Mobile feature uninstalling.");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		CommonUtilities.ConfirmNotNull(upgradeActionName, "upgradeActionName");
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		ULS.SendTraceTag(911442u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Starting Publishing Mobile Feature upgrade.");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		SPWeb rootWeb = val.RootWeb;
		SPLog instance = SPLog.GetInstance(typeof(FeatureHandler));
		instance.Info("UpgradeAction for site '{0}': fetching the device channel list.", new object[1] { val.Url });
		SPList mobileChannelsList = Utilities.GetMobileChannelsList(rootWeb);
		switch (upgradeActionName)
		{
		case "ReplaceChannelNameFieldWithTitleField":
			ULS.SendTraceTag(911443u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Publishing Mobile Feature UpgradeActionReplaceChannelNameFieldWithTitleField started for '{0}'.", val.Url);
			instance.Info("UpgradeActionReplaceChannelNameFieldWithTitleField for site '{0}': replacing channel name field with title field, and deleting channel name field.", new object[1] { val.Url });
			SwitchFromChannelNameFieldToTitleField(mobileChannelsList);
			instance.Info("UpgradeActionReplaceChannelNameFieldWithTitleField for site '{0}': adding the channel alias field to the list.", new object[1] { val.Url });
			EnsureChannelAliasFieldExistsInDeviceChannelsList(mobileChannelsList, instance);
			instance.Info("UpgradeActionReplaceChannelNameFieldWithTitleField for site '{0}': updating the AllItems view.", new object[1] { val.Url });
			EnsureDeviceChannelsListDefaultViewConfiguration(mobileChannelsList);
			instance.Info("UpgradeActionReplaceChannelNameFieldWithTitleField for site '{0}' is successfully finished.", new object[1] { val.Url });
			ULS.SendTraceTag(911444u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Publishing Mobile Feature UpgradeActionReplaceChannelNameFieldWithTitleField successfully finished for '{0}'.", val.Url);
			break;
		case "ReRegisterEventHandlers":
			ULS.SendTraceTag(1061411u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Publishing Mobile Feature UpgradeActionReRegisterEventHandlers started for '{0}'.", val.Url);
			instance.Info("UpgradeActionReRegisterEventHandlers for site '{0}' is started.", new object[1] { val.Url });
			DeviceChannelEventReceiver.RegisterIfNeeded(mobileChannelsList);
			instance.Info("UpgradeActionReRegisterEventHandlers for site '{0}' is successfully finished.", new object[1] { val.Url });
			ULS.SendTraceTag(1061440u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Publishing Mobile Feature UpgradeActionReRegisterEventHandlers successfully finished for '{0}'.", val.Url);
			break;
		}
		ULS.SendTraceTag(1061441u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Publishing Mobile Feature upgrade has ended.");
	}

	private static void EnsureDeviceChannelsListContentTypes(SPList deviceChannelsList)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeCollection contentTypes = deviceChannelsList.ContentTypes;
		CommonUtilities.ConfirmNotNull(contentTypes, "contentTypes");
		List<SPContentTypeId> list = new List<SPContentTypeId>(((SPBaseCollection)contentTypes).Count);
		foreach (SPContentType item in (SPBaseCollection)contentTypes)
		{
			SPContentType val = item;
			if (val.Parent != null)
			{
				SPContentTypeId id = val.Parent.Id;
				if (((SPContentTypeId)(ref id)).IsChildOf(ContentTypeId.DeviceChannels))
				{
					continue;
				}
			}
			list.Add(val.Id);
		}
		foreach (SPContentTypeId item2 in list)
		{
			contentTypes[item2].Delete();
		}
	}

	private static void EnsureDeviceChannelsListSettings(SPList deviceChannelsList)
	{
		deviceChannelsList.AllowDeletion = false;
		deviceChannelsList.EnableVersioning = false;
		deviceChannelsList.EnableAttachments = false;
		deviceChannelsList.EnableFolderCreation = false;
		deviceChannelsList.ForceCheckout = false;
		deviceChannelsList.Hidden = true;
		deviceChannelsList.NoCrawl = true;
		deviceChannelsList.RootWebOnly = true;
		deviceChannelsList.Update();
	}

	private static bool HasApproveOrManagePermission(SPRoleAssignment roleAssignment)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I8
		bool result = false;
		foreach (SPRoleDefinition item in (SPBaseCollection)roleAssignment.RoleDefinitionBindings)
		{
			SPRoleDefinition val = item;
			if ((long)(val.BasePermissions & approveOrManagePermissions) != 0)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private static void RemoveAllRoleAssignments(SPList list)
	{
		SPRoleAssignmentCollection roleAssignments = ((SPSecurableObject)list).RoleAssignments;
		checked
		{
			for (int num = ((SPBaseCollection)roleAssignments).Count - 1; num >= 0; num--)
			{
				roleAssignments.Remove(num);
			}
		}
	}

	private static void CopyRelatedRoleAssignments(SPList masterPageGallery, SPList deviceChannelsList)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		SPRoleAssignmentCollection roleAssignments = ((SPSecurableObject)masterPageGallery).RoleAssignments;
		foreach (SPRoleAssignment item in (SPBaseCollection)roleAssignments)
		{
			SPRoleAssignment val = item;
			if (HasApproveOrManagePermission(val) || val.Member.Name.Equals(Resources.GetString("GroupNameHierarchyManagers")))
			{
				((SPSecurableObject)deviceChannelsList).RoleAssignments.Add(val);
			}
		}
	}

	private static void EnsureDeviceChannelsListPermissionSettings(SPList deviceChannelsList, SPList masterPageGallery)
	{
		((SPSecurableObject)deviceChannelsList).BreakRoleInheritance(false);
		RemoveAllRoleAssignments(deviceChannelsList);
		CopyRelatedRoleAssignments(masterPageGallery, deviceChannelsList);
	}

	private static void AddDefaultListItem(SPList deviceChannelsList)
	{
		if (deviceChannelsList.ItemCount == 0)
		{
			SPListItem val = deviceChannelsList.AddItem();
			val[FieldId.Title] = Resources.GetString(ResourceFileType.Templates, "defaultchannel_name");
			val[FieldId.ChannelAlias] = DeviceChannel.DefaultChannelAlias;
			val[FieldId.ChannelDescription] = Resources.GetString(ResourceFileType.Templates, "defaultchannel_description");
			val[FieldId.UserAgentSubstrings] = " ";
			val[FieldId.ChannelIsActive] = true;
			val[FieldId.ChannelPriority] = 0;
			((SPItem)val).Update();
		}
		else
		{
			ULS.SendTraceTag(104073u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "DeviceChannels list is not empty. Skipping the addition of the default channel.");
		}
	}

	private static void EnsureChannelAliasFieldExistsInDeviceChannelsList(SPList deviceChannelsList, SPLog upgradeLog)
	{
		if (!deviceChannelsList.Fields.Contains(FieldId.ChannelAlias))
		{
			ULS.SendTraceTag(911445u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Channel Alias field is not found on the device channels list; adding ...");
			upgradeLog.Info("Channel Alias field is not found on the device channels list; adding ...");
			SPWeb parentWeb = deviceChannelsList.ParentWeb;
			if (parentWeb.Fields.Contains(FieldId.ChannelAlias))
			{
				upgradeLog.Info("Channel Alias field is found on the web; adding to the list ...");
				deviceChannelsList.Fields.Add(parentWeb.Fields[FieldId.ChannelAlias]);
			}
			else
			{
				ULS.SendTraceTag(911446u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Channel Alias field is not found on the web, cannot add to the Device Channels list.");
			}
			upgradeLog.Info("Channel Alias field is successfully added to the device channels list.");
			ULS.SendTraceTag(911447u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Channel Alias field is successfully added to the device channels list.");
		}
	}

	private static void EnsureDeviceChannelsListDefaultViewConfiguration(SPList deviceChannelsList)
	{
		SPView defaultView = deviceChannelsList.DefaultView;
		SPViewFieldCollection viewFields = defaultView.ViewFields;
		viewFields.DeleteAll();
		viewFields.Add(deviceChannelsList.Fields[FieldId.ChannelIsActive]);
		viewFields.Add(deviceChannelsList.Fields[FieldId.Title]);
		viewFields.Add(deviceChannelsList.Fields[FieldId.ChannelAlias]);
		viewFields.Add(deviceChannelsList.Fields[FieldId.ChannelDescription]);
		defaultView.Query = "<OrderBy><FieldRef Name=\"ChannelPriority\" Ascending=\"false\"></FieldRef><FieldRef Name=\"Created\" Ascending=\"true\"></FieldRef></OrderBy>";
		defaultView.Update();
	}

	private static void RemoveDeviceChannelMappingsContentTypeFromMasterPageGallery(SPList masterPageGallery)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.RemoveContentTypeFromMasterPageGalleryNewMenu(masterPageGallery, ContentTypeId.DeviceChannelMappings);
	}

	private static void UpdateTitleFieldDisplayName(SPList masterPageGallery)
	{
		SPField val = masterPageGallery.Fields[SPBuiltInFieldId.Title];
		val.Title = Resources.GetString(ResourceFileType.Templates, "column_channelname_displayname");
		val.Update();
	}

	private static void AddMappingsFile(SPWeb web)
	{
		new MasterPageMappingsFile(web, isElevatedWeb: true);
	}

	private static void HandlePublishingMobileActivation(SPSite site)
	{
		CommonUtilities.ConfirmNotNull(site.RootWeb, "site.RootWeb");
		SPList mobileChannelsList = Utilities.GetMobileChannelsList(site.RootWeb);
		SPList catalog = site.RootWeb.GetCatalog((SPListTemplateType)116);
		CommonUtilities.ConfirmNotNull(mobileChannelsList, "deviceChannelsList");
		CommonUtilities.ConfirmNotNull(catalog, "masterPageGallery");
		EnsureDeviceChannelsListContentTypes(mobileChannelsList);
		EnsureDeviceChannelsListSettings(mobileChannelsList);
		EnsureDeviceChannelsListPermissionSettings(mobileChannelsList, catalog);
		EnsureDeviceChannelsListDefaultViewConfiguration(mobileChannelsList);
		AddDefaultListItem(mobileChannelsList);
		RemoveDeviceChannelMappingsContentTypeFromMasterPageGallery(catalog);
		UpdateTitleFieldDisplayName(mobileChannelsList);
		SetNameFieldDescription(mobileChannelsList);
		AddMappingsFile(site.RootWeb);
		Microsoft.SharePoint.Publishing.Design.FeatureHandler.CreateDeviceChannelsView(site.RootWeb, mobileChannelsList);
		DeviceChannelEventReceiver.RegisterIfNeeded(mobileChannelsList);
	}

	private static void SetNameFieldDescription(SPList deviceChannelsList)
	{
		SPFieldCollection fields = deviceChannelsList.Fields;
		SPField val = fields[FieldId.Title];
		val.Description = "$Resources:cmscore,column_channelname_description;";
		val.Update();
	}

	private static void SwitchFromChannelNameFieldToTitleField(SPList deviceChannelsList)
	{
		SPFieldCollection fields = deviceChannelsList.Fields;
		SPField val = fields[FieldId.ChannelName];
		val.AllowDeletion = true;
		val.Sealed = false;
		val.Delete();
		SPField val2 = fields[FieldId.Title];
		val2.Required = true;
		val2.Hidden = false;
		val2.Title = "$Resources:cmscore,column_channelname_displayname;";
		val2.Update();
	}
}
