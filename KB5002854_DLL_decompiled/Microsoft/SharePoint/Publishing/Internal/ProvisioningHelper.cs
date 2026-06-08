using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Workflow.Templates;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Publishing.Internal;

internal sealed class ProvisioningHelper
{
	internal enum VersioningSettings
	{
		Major,
		MajorAndMinor,
		None
	}

	private const int ErrorCodeRoleorGroupNotFound = -2146232832;

	internal static Guid approvalWorkflowId = new Guid("8AD4D8F0-93A7-4941-9657-CF3706F97D89");

	private static Guid[] assetLibraryPublishingFieldIds = new Guid[7]
	{
		SPBuiltInFieldId.CheckoutUser,
		SPBuiltInFieldId.ThumbnailOnForm,
		SPBuiltInFieldId.ImageWidth,
		SPBuiltInFieldId.ImageHeight,
		FieldId.StartDate,
		FieldId.ExpiryDate,
		SPBuiltInFieldId._ModerationStatus
	};

	private ProvisioningHelper()
	{
	}

	internal static void AddContentType(SPContentTypeCollection contentTypes, SPContentType contentType)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(896219494u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding content type (Name='{0}', Id='{1}').", contentType.Name, ((object)contentType.Id/*cast due to .constrained prefix*/).ToString());
		SPContentTypeId val = contentTypes.BestMatch(contentType.Id);
		if (!((object)((SPContentTypeId)(ref val)).Parent/*cast due to .constrained prefix*/).Equals((object)contentType.Id))
		{
			ULS.SendTraceTag(959935598u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Content type (Name='{0}', Id='{1}') does not exist, adding it now.", contentType.Name, ((object)contentType.Id/*cast due to .constrained prefix*/).ToString());
			contentTypes.Add(contentType);
		}
		ULS.SendTraceTag(896219496u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully added content type (Name='{0}', Id='{1}').", contentType.Name, ((object)contentType.Id/*cast due to .constrained prefix*/).ToString());
	}

	internal unsafe static void DeleteContentType(SPContentTypeCollection contentTypes, SPContentTypeId contentTypeId)
	{
		//IL_0079: Expected O, but got Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (contentTypes == null)
		{
			return;
		}
		SPContentTypeId val = contentTypes.BestMatch(contentTypeId);
		object obj = contentTypeId;
		if (((object)(*(SPContentTypeId*)(&val))/*cast due to .constrained prefix*/).Equals(obj) || ((object)((SPContentTypeId)(ref val)).Parent/*cast due to .constrained prefix*/).Equals((object)contentTypeId))
		{
			ULS.SendTraceTag(1717855536u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Deleting content type Id='{0}'.", ((object)(*(SPContentTypeId*)(&val))/*cast due to .constrained prefix*/).ToString());
			try
			{
				contentTypes.Delete(val);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendExceptionTag(1717855537u, ULSCat.msoulscat_CMS_Provisioning, (Exception)(object)ex2, "Cannot delete content type Id = '{0}'", ((object)(*(SPContentTypeId*)(&val))/*cast due to .constrained prefix*/).ToString());
				return;
			}
			ULS.SendTraceTag(1717855538u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Deleted content type Id='{0}'.", ((object)(*(SPContentTypeId*)(&val))/*cast due to .constrained prefix*/).ToString());
		}
	}

	internal unsafe static void DeleteContentTypeFromList(SPList list, SPContentTypeId contentTypeId)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (list != null)
		{
			ULS.SendTraceTag(1717855539u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Deleting content type Id='{0}' from list '{1}'.", ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString(), list.Title);
			DeleteContentType(list.ContentTypes, contentTypeId);
			ULS.SendTraceTag(1717855540u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully deleted content type '{0}' from list '{1}'.", ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString(), list.Title);
		}
	}

	internal static void AddContentTypeToList(SPList list, SPContentType contentType)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(896219497u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding content type (Name='{0}', Id='{1}') to list '{2}'.", contentType.Name, ((object)contentType.Id/*cast due to .constrained prefix*/).ToString(), list.Title);
		AddContentType(list.ContentTypes, contentType);
		ULS.SendTraceTag(892566072u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully added content type '{0}' to list '{1}'.", contentType.Name, list.Title);
	}

	internal static SPFolder AddFolder(SPFolder parentFolder, string folderUrl)
	{
		ULS.SendTraceTag(892566073u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding folder '{0}'.", folderUrl);
		SPFolder subFolder = SPFolderHierarchy.GetSubFolder(parentFolder, folderUrl, fEnsure: true);
		SPListItem val = null;
		try
		{
			val = subFolder.Item;
		}
		catch (SPException)
		{
		}
		if (val != null)
		{
			SPModerationInformation moderationInformation = val.ModerationInformation;
			if (moderationInformation != null)
			{
				moderationInformation.Status = (SPModerationStatusType)0;
				((SPItem)val).Update();
			}
		}
		ULS.SendTraceTag(892566115u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully added folder '{0}'.", folderUrl);
		return subFolder;
	}

	internal static SPList AddList(SPListCollection lists, string urlName, string title, string description, Guid featureId, Guid[] previousVersionFeatureIds, SPListTemplateType templateType, out bool newListCreated)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected I4, but got Unknown
		return AddList(lists, urlName, title, description, featureId, previousVersionFeatureIds, (int)templateType, out newListCreated);
	}

	internal static SPList AddList(SPListCollection lists, string urlName, string title, string description, Guid featureId, Guid[] previousVersionFeatureIds, PublishingTemplateType templateType, out bool newListCreated)
	{
		return AddList(lists, urlName, title, description, featureId, previousVersionFeatureIds, (int)templateType, out newListCreated);
	}

	private static SPList AddList(SPListCollection lists, string urlName, string title, string description, Guid featureId, Guid[] previousVersionFeatureIds, int templateType, out bool newListCreated)
	{
		//IL_009f: Expected O, but got Unknown
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		SPList val = null;
		newListCreated = false;
		ULS.SendTraceTag(913799736u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding list Url='{0}', Title='{1}' for feature Id='{2}'", urlName, title, featureId.ToString("D"));
		try
		{
			val = Store.GetListIfExists(lists, SPUtility.GetLocalizedString(title, (string)null, checked((uint)CultureInfo.CurrentCulture.LCID)));
			if (val == null && SPContext.Current != null && SPContext.Current.Web != null)
			{
				val = Store.GetListIfExists(lists, SPUtility.GetLocalizedString(title, (string)null, SPContext.Current.Web.Language));
			}
			if (val == null)
			{
				val = Store.GetListByUrl(lists.Web, urlName);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(896219500u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding list with Title='{0}', does not exist.  Creating it now.  Exception thrown was: {1}", title, ((object)ex2).ToString());
		}
		catch (FileNotFoundException ex3)
		{
			ULS.SendTraceTag(913799737u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding list with Title='{0}', does not exist.  Creating it now.  Exception thrown was: {1}", title, ex3.ToString());
		}
		if (val != null)
		{
			ULS.SendTraceTag(913799777u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "List with UrlName '{0}' or title '{1}' already exists.", urlName, title);
			bool flag = val.TemplateFeatureId.Equals(featureId);
			if (!flag && previousVersionFeatureIds != null && previousVersionFeatureIds.Length > 0)
			{
				foreach (Guid g in previousVersionFeatureIds)
				{
					if (val.TemplateFeatureId.Equals(g))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				SPManager instance = SPManager.Instance;
				if (!SPManager.PeekIsUpgradeRunning())
				{
					ULS.SendTraceTag(926443065u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "List with title '{0}' already exists. But the list's FeatureIds are not compatible. Url: '{1}', OriginalListFeatureId: '{2}', NewListFeatureId: '{3}'", title, urlName, val.TemplateFeatureId, featureId);
					throw new SPException(Resources.GetFormattedString("ErrorAreaProvisioningIncompatibleListTypes", urlName));
				}
				ULS.SendTraceTag(943289956u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "List with title '{0}' already exists. But the list's FeatureIds are not compatible. Url: '{1}', OriginalListFeatureId: '{2}', NewListFeatureId: '{3}'", title, urlName, val.TemplateFeatureId, featureId);
				string serverRelativeUrl = val.RootFolder.ServerRelativeUrl;
				string uniqueObjectUrl = UrlUtility.GetUniqueObjectUrl(lists.Web.Site, serverRelativeUrl, null, -1);
				CommonUtilities.ConfirmNotNullOrEmptyString(uniqueObjectUrl, "moveToUrl");
				ULS.SendTraceTag(943289957u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Moving list from \"{0}\" to \"{1}\" in order to make room for system list.", serverRelativeUrl, uniqueObjectUrl);
				instance.Log.InfoTag(2467232u, "<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<");
				instance.Log.InfoTag(2467233u, string.Format(CultureInfo.InvariantCulture, "Moving list from \"{0}\" to \"{1}\" in order to make room for system list.", new object[2] { serverRelativeUrl, uniqueObjectUrl }));
				instance.Log.InfoTag(2467234u, ">>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>");
				val.RootFolder.MoveTo(uniqueObjectUrl);
				val = null;
			}
		}
		if (val == null)
		{
			ULS.SendTraceTag(913799779u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding list with Title='{0}', does not exist.  Creating it now.", title);
			Guid guid = lists.Add(title, description, urlName, featureId.ToString("D"), templateType, (string)null);
			newListCreated = true;
			val = lists[guid];
		}
		ULS.SendTraceTag(892566121u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully added list Url='{0}', Title='{1}' for feature Id='{2}'.", urlName, title, featureId.ToString("D"));
		return val;
	}

	internal static void AddRoleAssignment(SPRoleAssignmentCollection roleAssignments, SPPrincipal groupOrUser, SPRoleDefinition role, bool addToCurrentScopeOnly)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		ULS.SendTraceTag(929460068u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding role assignment. RoleDefinition='{0}'. GroupOrUser='{1}'. CurrentScopeOnly='{2}'.", role.Name, groupOrUser.Name, addToCurrentScopeOnly);
		SPRoleAssignment val = new SPRoleAssignment(groupOrUser);
		val.RoleDefinitionBindings.Add(role);
		if (addToCurrentScopeOnly)
		{
			roleAssignments.AddToCurrentScopeOnly(val);
		}
		else
		{
			roleAssignments.Add(val);
		}
		ULS.SendTraceTag(929460069u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully added role assignment. RoleDefinition='{0}'. GroupOrUser='{1}'", role.Name, groupOrUser.Name);
	}

	internal static SPRoleDefinition AddRoleDefinition(SPRoleDefinitionCollection roles, string name, string description, SPBasePermissions permissions, int order)
	{
		//IL_007d: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(892566124u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding role definition. Name='{0}'.", name);
		SPRoleDefinition val = null;
		string localizedString = SPUtility.GetLocalizedString(name, (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
		try
		{
			val = roles[localizedString];
			ULS.SendTraceTag(913322602u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Role with Name='{0}' already exists.  Resetting the base permissions.", name);
			val.BasePermissions = permissions;
			val.Description = description;
			val.Order = order;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (-2146232832 != ex2.ErrorCode)
			{
				ULS.SendExceptionTag(892566126u, ULSCat.msoulscat_CMS_Provisioning, (Exception)(object)ex2, "Failed to add role definition. Name='{0}'.", name);
				throw;
			}
			val = new SPRoleDefinition();
			val.Name = name;
			val.Description = description;
			val.BasePermissions = permissions;
			val.Order = order;
			roles.Add(val);
			val = roles[localizedString];
		}
		ULS.SendTraceTag(892566127u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully added role definition. Name='{0}'.", name);
		return val;
	}

	internal static SPRoleDefinition SetRoleDefinitionOrder(SPWeb rootWeb, SPRoleType roleType, int order)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(947156273u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Setting order of role definition '{0}' on site '{1}' to '{2}'", ((object)roleType).ToString(), rootWeb.Url, order.ToString(CultureInfo.InvariantCulture));
		SPRoleDefinition val = null;
		try
		{
			val = rootWeb.RoleDefinitions.GetByType(roleType);
			val.Order = order;
			val.Update();
			ULS.SendTraceTag(947156274u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully set order of role definition '{0}' on site '{1}' to '{2}'", ((object)roleType).ToString(), rootWeb.Url, order.ToString(CultureInfo.InvariantCulture));
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(947156275u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Role definition of type '{0}' was not found on site '{1}'", ((object)roleType).ToString(), rootWeb.Url);
		}
		return val;
	}

	internal static SPGroup AddSecurityGroup(SPGroupCollection groups, string name, string description, SPUser owner, bool addOwnerToGroup)
	{
		//IL_0062: Expected O, but got Unknown
		ULS.SendTraceTag(892566128u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding security group. Name='{0}'", name);
		SPGroup val = null;
		try
		{
			val = groups[name];
			if (addOwnerToGroup)
			{
				val.AddUser(owner);
			}
			ULS.SendTraceTag(892566129u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Security group '{0}' already exists.", name);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (-2146232832 != ex2.ErrorCode)
			{
				ULS.SendExceptionTag(926248815u, ULSCat.msoulscat_CMS_Provisioning, (Exception)(object)ex2, "Failed to add security group. Name='{0}' Owner='{1}' Description='{2}'.", name, owner, description);
				throw;
			}
			SPMember val2 = (SPMember)(object)owner;
			if (((SPMemberCollection)groups).Web.AssociatedOwnerGroup != null)
			{
				val2 = (SPMember)(object)((SPMemberCollection)groups).Web.AssociatedOwnerGroup;
			}
			if (addOwnerToGroup)
			{
				groups.Add(name, val2, owner, description);
			}
			else
			{
				groups.Add(name, val2, (SPUser)null, description);
			}
			val = groups[name];
		}
		IList<SPGroup> associatedGroups = ((SPPrincipal)val).ParentWeb.AssociatedGroups;
		if (val != null && associatedGroups != null)
		{
			bool flag = true;
			foreach (SPGroup item in associatedGroups)
			{
				if (((SPMember)item).ID == ((SPMember)val).ID)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				associatedGroups.Add(val);
				ULS.SendTraceTag(946305394u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Added security group to the associatedGroups. Name='{0}'", name);
			}
		}
		ULS.SendTraceTag(892566131u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully added security group. Name='{0}'", name);
		return val;
	}

	internal static void AddSchedulingFieldsToDocLib(SPList list, SPWeb rootWeb)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SPContentType listContentType = CommonUtilities.FindContentTypeOnList(list.ContentTypes, SPBuiltInContentTypeId.Document);
		AddSchedulingFieldsToDocLibContentType(listContentType, rootWeb);
	}

	internal static void AddSchedulingFieldsToAssetLibrary(ref SPList list, SPWeb rootWeb)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		SPContentType listContentType = CommonUtilities.FindContentTypeOnList(list.ContentTypes, ContentTypeId.Image);
		if (AddSchedulingFieldsToDocLibContentType(listContentType, rootWeb))
		{
			list = list.Lists[list.ID];
		}
		SPContentType listContentType2 = CommonUtilities.FindContentTypeOnList(list.ContentTypes, ContentTypeId.Video);
		if (AddSchedulingFieldsToDocLibContentType(listContentType2, rootWeb))
		{
			list = list.Lists[list.ID];
		}
		SPContentType listContentType3 = CommonUtilities.FindContentTypeOnList(list.ContentTypes, ContentTypeId.Audio);
		AddSchedulingFieldsToDocLibContentType(listContentType3, rootWeb);
	}

	internal static bool AddSchedulingFieldsToDocLibContentType(SPContentType listContentType, SPWeb rootWeb)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		if (listContentType != null)
		{
			bool flag = false;
			if (listContentType.FieldLinks[FieldId.StartDate] == null)
			{
				listContentType.FieldLinks.Add(new SPFieldLink(rootWeb.Fields[FieldId.StartDate]));
				flag = true;
			}
			if (listContentType.FieldLinks[FieldId.ExpiryDate] == null)
			{
				listContentType.FieldLinks.Add(new SPFieldLink(rootWeb.Fields[FieldId.ExpiryDate]));
				flag = true;
			}
			if (flag)
			{
				listContentType.Update();
				return true;
			}
		}
		return false;
	}

	internal static void AddOrUpdateWebProperty(string url, Hashtable properties, string key, string value)
	{
		CommonUtilities.ConfirmNotNull(value, "value");
		ULS.SendTraceTag(913799780u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding key-value pair <'{0}','{1}'> to the web-property-bag for '{2}'", key, value, url);
		CommonUtilities.SetStringProperty(properties, key, value);
		ULS.SendTraceTag(913799781u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Finished adding key-value pair <'{0}','{1}'> to the web-property-bag for '{2}'", key, value, url);
	}

	internal static void AddOrUpdateWebProperty(string url, Hashtable properties, string key, Guid value)
	{
		ULS.SendTraceTag(913799782u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding key-value pair <'{0}','{1}'> to the web-property-bag for '{2}'", key, value.ToString(), url);
		CommonUtilities.SetGuidProperty(properties, key, value);
		ULS.SendTraceTag(913799783u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Finished adding key-value pair <'{0}','{1}'> to the web-property-bag for '{2}'", key, value, url);
	}

	internal static void RemoveWebProperty(string url, Hashtable properties, string key)
	{
		ULS.SendTraceTag(913799784u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Removing key '{0}' to the web-property-bag for '{1}'", key, url);
		if (properties.ContainsKey(key))
		{
			properties.Remove(key);
			ULS.SendTraceTag(913799785u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Finished removing key '{0}' from the web-property-bag for '{1}'", key, url);
		}
		else
		{
			ULS.SendTraceTag(913799786u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Finished removing '{0}' wasn't removed from the web-property-bag for '{1}'. Key was NOT present.", key, url);
		}
	}

	internal static bool DeleteDocLibIfEmpty(SPWeb web, string webRelativeUrl)
	{
		bool result = false;
		ULS.SendTraceTag(892566132u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Deleting doclib '{0}' from web '{1}' if empty.", webRelativeUrl, web.Url);
		try
		{
			SPDocumentLibrary docLibByUrl = CommonUtilities.GetDocLibByUrl(web, webRelativeUrl);
			if (docLibByUrl != null)
			{
				result = DeleteListIfEmpty((SPList)(object)docLibByUrl);
			}
			else
			{
				ULS.SendTraceTag(892566133u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Doclib '{0}' from web '{1}' was not found.  Null was returned from GetDocLibByUrl.", webRelativeUrl, web.Url);
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(892566134u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Doclib '{0}' from web '{1}' was not found. Exception thrown was: '{2}'.", webRelativeUrl, web.Url, ex.ToString());
		}
		ULS.SendTraceTag(892566135u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Finished deleting doclib '{0}' from web '{1}' if empty.", webRelativeUrl, web.Url);
		return result;
	}

	internal static void DeleteListIfEmpty(SPWeb parentWeb, string listUrl)
	{
		//IL_0042: Expected O, but got Unknown
		try
		{
			SPList listByUrl = Store.GetListByUrl(parentWeb, listUrl);
			if (listByUrl != null)
			{
				DeleteListIfEmpty(listByUrl);
				return;
			}
			ULS.SendTraceTag(892566136u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Attempting to delete '{0}' from web '{1}' but the list was not found (null returned) so it could not be deleted.", listUrl, parentWeb.Url);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(892566137u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Attempting to delete '{0}' from web '{1}' but the list was not found so it could not be deleted.  Exception thrown was '{2}'.", listUrl, parentWeb.Url, ((object)ex2).ToString());
		}
		catch (FileNotFoundException ex3)
		{
			ULS.SendTraceTag(913799787u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Attempting to delete '{0}' from web '{1}' but the list was not found so it could not be deleted.  Exception thrown was '{2}'.", listUrl, parentWeb.Url, ex3.ToString());
		}
	}

	internal static bool DeleteListIfEmpty(SPList list)
	{
		bool result = false;
		if (!list.AllowDeletion)
		{
			list.AllowDeletion = true;
			list.Update();
		}
		if (list.ItemCount == 0)
		{
			ULS.SendTraceTag(892566138u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Deleting list '{0}' from web '{1}' since it is empty.", list.Title, list.ParentWeb.Url);
			list.Delete();
			result = true;
			ULS.SendTraceTag(892612705u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Empty list '{0}' successfully deleted from web '{1}'.", list.Title, list.ParentWeb.Url);
		}
		else
		{
			ULS.SendTraceTag(892612706u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "List '{0}' from web '{1}' is not empty so it will not be deleted.", list.Title, list.ParentWeb.Url);
		}
		return result;
	}

	internal static void DisableApprovalWorkflowOnSubmit(SPWeb web, string webRelativeUrl, string approvalIdWebPropertyName)
	{
		SPDocumentLibrary docLibByUrl = CommonUtilities.GetDocLibByUrl(web, webRelativeUrl);
		if (docLibByUrl != null)
		{
			DisableApprovalWorkflowOnSubmit(web, (SPList)(object)docLibByUrl, approvalIdWebPropertyName);
		}
	}

	internal static void DisableApprovalWorkflowOnSubmit(SPWeb web, SPList list, string approvalIdWebPropertyName)
	{
		Guid guidProperty = CommonUtilities.GetGuidProperty(web.AllProperties, approvalIdWebPropertyName, Guid.Empty);
		if (guidProperty != Guid.Empty)
		{
			if (list.DefaultContentApprovalWorkflowId == guidProperty)
			{
				list.DefaultContentApprovalWorkflowId = Guid.Empty;
				list.Update();
				ULS.SendTraceTag(947288433u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Disabled workflow '{0}' from automatically launching after a submit on list '{1}' in web '{2}'.", guidProperty.ToString(), list.Title, web.Url);
			}
			else
			{
				ULS.SendTraceTag(947288434u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "No publishing approval workflow was enabled to launch after submit on list '{0}' in web '{1}'.", list.Title, web.Url);
			}
		}
		else
		{
			ULS.SendTraceTag(947288435u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "No publishing approval workflow was found on list '{0}' in web '{1}'.", list.Title, web.Url);
		}
	}

	internal static void EnableMultipleContentTypesOnList(SPList list, ref bool updateRequired)
	{
		ULS.SendTraceTag(892612707u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Enabling multiple content types on list '{0}' in web '{1}'.", list.Title, list.ParentWeb.Url);
		if (!list.ContentTypesEnabled)
		{
			list.ContentTypesEnabled = true;
			updateRequired = true;
		}
		ULS.SendTraceTag(892612708u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully enabled multiple content types on list '{0}' in web '{1}'.", list.Title, list.ParentWeb.Url);
	}

	internal static void EnableStandardVersioningOnList(SPList list, ref bool updateRequired)
	{
		ULS.SendTraceTag(892612709u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Enabling standard versioning on list '{0}' in web '{1}'.", list.Title, list.ParentWeb.Url);
		EnableStandardVersioningOnList(list, forceCheckout: true, ref updateRequired);
		ULS.SendTraceTag(892612710u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully enabled standard versioning on list '{0}' in web '{1}'.", list.Title, list.ParentWeb.Url);
	}

	internal static void EnableAllowEveryoneViewItems(SPList list)
	{
		ULS.SendTraceTag(892612711u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Enabling AllowEveryoneViewItems on list '{0}' in web '{1}'.", list.Title, list.ParentWeb.Url);
		list.AllowEveryoneViewItems = true;
		list.Update();
		ULS.SendTraceTag(892612712u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully enabled AllowEveryoneViewItems on list '{0}' in web '{1}'.", list.Title, list.ParentWeb.Url);
	}

	internal static void EnableStandardVersioningOnList(SPList list, bool forceCheckout, ref bool updateRequired)
	{
		ULS.SendTraceTag(947156279u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Enabling standard versioning and force checkout ('{0}') on list '{1}' in web '{2}'.", forceCheckout.ToString(), list.Title, list.ParentWeb.Url);
		EnableStandardVersioningOnList(list, forceCheckout, enableMinorVersions: true, ref updateRequired);
		ULS.SendTraceTag(947156280u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully enabled standard versioning and force checkout ('{0}') on list '{1}' in web '{2}'.", forceCheckout.ToString(), list.Title, list.ParentWeb.Url);
	}

	internal static void EnableStandardVersioningOnList(SPList list, bool forceCheckout, bool enableMinorVersions, ref bool updateRequired)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(947156281u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Enabling standard versioning and force checkout ('{0}') and minor vresions ('{1}') on list '{2}' in web '{3}'.", forceCheckout.ToString(), enableMinorVersions.ToString(), list.Title, list.ParentWeb.Url);
		if (!list.EnableVersioning)
		{
			list.EnableVersioning = true;
			updateRequired = true;
		}
		if ((int)list.DraftVersionVisibility != 1)
		{
			list.DraftVersionVisibility = (DraftVisibilityType)1;
			updateRequired = true;
		}
		if ((int)list.BaseType == 1)
		{
			if (list.EnableMinorVersions != enableMinorVersions)
			{
				list.EnableMinorVersions = enableMinorVersions;
				updateRequired = true;
			}
			if (list.ForceCheckout != forceCheckout)
			{
				list.ForceCheckout = forceCheckout;
				updateRequired = true;
			}
		}
		ULS.SendTraceTag(892612714u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully enabled standard versioning and force checkout ('{0}') on list '{1}' in web '{2}'.", forceCheckout.ToString(), list.Title, list.ParentWeb.Url);
	}

	internal static void SetVersioningOnList(SPList list, VersioningSettings versionSetting, ref bool updateRequired)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(947156321u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Setting versioning on list '{0}' in web '{1}' to '{2}'.", list.Title, list.ParentWeb.Url, versionSetting.ToString());
		if (versionSetting == VersioningSettings.Major || versionSetting == VersioningSettings.MajorAndMinor)
		{
			if (!list.EnableVersioning)
			{
				list.EnableVersioning = true;
				updateRequired = true;
			}
			if (versionSetting == VersioningSettings.MajorAndMinor)
			{
				if (!list.EnableMinorVersions)
				{
					list.EnableMinorVersions = true;
					updateRequired = true;
				}
			}
			else if (list.EnableMinorVersions)
			{
				list.EnableMinorVersions = false;
				updateRequired = true;
			}
		}
		else if (list.EnableVersioning || list.EnableMinorVersions)
		{
			list.EnableVersioning = false;
			list.EnableMinorVersions = false;
			updateRequired = true;
		}
		if ((int)list.DraftVersionVisibility != 1)
		{
			list.DraftVersionVisibility = (DraftVisibilityType)1;
			updateRequired = true;
		}
		ULS.SendTraceTag(947156322u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Finished setting versioning on list '{0}' in web '{1}' to '{2}'.", list.Title, list.ParentWeb.Url, versionSetting.ToString());
	}

	internal static void DisableCrawlOnList(SPList list)
	{
		ULS.SendTraceTag(913799788u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Setting NoCrawl on list '{0}' in web '{1}'.", list.Title, list.ParentWeb.Url);
		if (!list.NoCrawl)
		{
			list.NoCrawl = true;
			list.Update();
		}
		ULS.SendTraceTag(913799789u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully set NoCrawl on list '{0}' in web '{1}'.", list.Title, list.ParentWeb.Url);
	}

	internal static void AddOrReplaceFileInFolder(SPFolder folder, string fileName, string fileContent)
	{
		AddOrReplaceFileInFolder(folder, fileName, fileContent, allowReplace: true);
	}

	internal static void AddOrReplaceFileInFolder(SPFolder folder, string fileName, string fileContent, bool allowReplace)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		byte[] bytes = uTF8Encoding.GetBytes(fileContent);
		AddOrReplaceFileInFolder(folder, fileName, bytes, allowReplace);
	}

	internal static void AddOrReplaceFileInFolder(SPFolder folder, string fileName, byte[] fileContent, bool allowReplace)
	{
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Invalid comparison between Unknown and I4
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Invalid comparison between Unknown and I4
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		CommonUtilities.ConfirmNotNull(folder, "folder");
		SPFile val = null;
		try
		{
			val = ContentIterator.GetFileInFolder(folder, fileName);
			if (!allowReplace)
			{
				return;
			}
			if (val == null)
			{
				val = folder.Files.Add(fileName, fileContent);
				ULS.SendTraceTag(930046318u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "File successfully created: {0}", fileName);
				return;
			}
			if ((int)val.CheckOutType != 2)
			{
				val.UndoCheckOut();
				ULS.SendTraceTag(909259887u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "File was originally checked out, and the checkout was undone: {0}", fileName);
			}
			val.CheckOut();
			val.SaveBinary(fileContent);
			val.Update();
			ULS.SendTraceTag(909259888u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "File successfully checked out and new version saved: {0}", fileName);
		}
		catch (ArgumentException)
		{
			val = folder.Files.Add(fileName, fileContent);
			ULS.SendTraceTag(909259889u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "File successfully created: {0}", fileName);
		}
		finally
		{
			if ((int)val.CheckOutType != 2)
			{
				val.CheckIn("");
				ULS.SendTraceTag(913322603u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "File successfully Checked In: {0}", fileName);
			}
			if ((int)val.Level != 1)
			{
				if (val.Item.ParentList.EnableMinorVersions)
				{
					val.Publish("");
					ULS.SendTraceTag(913322604u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "File successfully Published: {0}", fileName);
				}
				val = RefreshSPFile(val);
				if (val.Item.ParentList.EnableModeration)
				{
					val.Approve("");
					ULS.SendTraceTag(909259890u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "File successfully approved: {0}", fileName);
				}
			}
		}
	}

	private static SPFile RefreshSPFile(SPFile fileToRefresh)
	{
		Guid uniqueId = fileToRefresh.UniqueId;
		SPWeb parentWeb = fileToRefresh.Item.ParentList.ParentWeb;
		return parentWeb.GetFile(uniqueId);
	}

	internal static SPField AddFieldToList(SPList list, string displayName, SPFieldType type, bool isRequired, bool? isIndexed = null, bool? enforceUniqueValues = null)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(892612715u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding field '{0}' to list '{1}' in web '{2}'.", displayName, list.Title, list.ParentWeb.Url);
		try
		{
			SPField val = list.Fields[displayName];
			ULS.SendTraceTag(896219504u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Field '{0}' on list '{1}' in web '{2}' already exists (Id = '{3}'), not adding.", displayName, list.Title, list.ParentWeb.Url, val.Id.ToString("B"));
		}
		catch (ArgumentException)
		{
			list.Fields.Add(displayName, type, isRequired);
		}
		ULS.SendTraceTag(892612716u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully added field '{0}' to list '{1}' in web '{2}'.", displayName, list.Title, list.ParentWeb.Url);
		SPField val2 = list.Fields[displayName];
		bool flag = false;
		if (isIndexed.HasValue && val2.Indexed != isIndexed.Value)
		{
			val2.Indexed = isIndexed.Value;
			flag = true;
		}
		if (enforceUniqueValues.HasValue && val2.EnforceUniqueValues != enforceUniqueValues.Value)
		{
			val2.EnforceUniqueValues = enforceUniqueValues.Value;
			flag = true;
		}
		if (flag)
		{
			val2.Update();
		}
		return val2;
	}

	internal static SPField AddNumberFieldToList(SPList list, string displayName, SPNumberFormatTypes numberFormatType, bool isRequired, bool isIndexed)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(17920985u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding number field '{0}' to list '{1}' in web '{2}'.", displayName, list.Title, list.ParentWeb.Url);
		try
		{
			SPField val = list.Fields[displayName];
			ULS.SendTraceTag(17920986u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Field '{0}' on list '{1}' in web '{2}' already exists (Id = '{3}'), not adding.", displayName, list.Title, list.ParentWeb.Url, val.Id.ToString("B"));
		}
		catch (ArgumentException)
		{
			SPFieldNumber val2 = (SPFieldNumber)list.Fields.CreateNewField(((object)(SPFieldType)9).ToString(), displayName);
			((SPField)val2).Required = isRequired;
			((SPField)val2).Indexed = isIndexed;
			val2.DisplayFormat = numberFormatType;
			list.Fields.Add((SPField)(object)val2);
			ULS.SendTraceTag(17920987u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully added field '{0}' to list '{1}' in web '{2}'.", displayName, list.Title, list.ParentWeb.Url);
		}
		return list.Fields[displayName];
	}

	internal static bool AddFieldToView(SPList list, Guid fieldId, SPViewFieldCollection viewfields)
	{
		bool result = false;
		ULS.SendTraceTag(1718905904u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding field '{0}' to view on list '{1}' in web '{2}'.", fieldId, list.Title, list.ParentWeb.Url);
		try
		{
			SPField val = list.Fields[fieldId];
			if (val != null && !viewfields.Exists(val.InternalName))
			{
				viewfields.Add(val);
				result = true;
				ULS.SendTraceTag(1718905905u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully added field '{0}' to view on list '{1}' in web '{2}'.", fieldId, list.Title, list.ParentWeb.Url);
			}
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1718905906u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Field '{0}' on list '{1}' in web '{2}' does not exist, not adding.", fieldId, list.Title, list.ParentWeb.Url);
		}
		catch (SPException)
		{
			ULS.SendTraceTag(1718905907u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Could not add field '{0}' on view for list '{1}' in web '{2}'.", fieldId, list.Title, list.ParentWeb.Url);
		}
		return result;
	}

	internal static bool RemoveFieldOnView(SPList list, Guid fieldId, SPViewFieldCollection viewfields)
	{
		bool result = false;
		ULS.SendTraceTag(1718905908u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Removing field '{0}' on view on list '{1}' in web '{2}'.", fieldId, list.Title, list.ParentWeb.Url);
		try
		{
			SPField val = list.Fields[fieldId];
			if (val != null && viewfields.Exists(val.InternalName))
			{
				viewfields.Delete(val);
				result = true;
				ULS.SendTraceTag(1718905909u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully removed field '{0}' on view on list '{1}' in web '{2}'.", fieldId, list.Title, list.ParentWeb.Url);
			}
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1718905910u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Field '{0}' on list '{1}' in web '{2}' does not exist, could not remove from view.", fieldId, list.Title, list.ParentWeb.Url);
		}
		catch (SPException)
		{
			ULS.SendTraceTag(1718905911u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Could not remove Field '{0}' on view for list '{1}' in web '{2}'", fieldId, list.Title, list.ParentWeb.Url);
		}
		return result;
	}

	internal static SPField AddFieldToListAsXml(SPList list, string fieldIdString, string fieldSchemaXml, bool addToDefaultView, out bool fieldAdded)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(942831980u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding field '{0}' as XML to list '{1}' in web '{2}'. FieldSchemaXml = [{3}]", fieldIdString, list.Title, list.ParentWeb.Url, fieldSchemaXml);
		fieldAdded = false;
		try
		{
			SPField val = list.Fields[new Guid(fieldIdString)];
			ULS.SendTraceTag(896219505u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Field '{0}' on list '{1}' in web '{2}' already exists, not adding (Id = '{3}').", fieldIdString, list.Title, list.ParentWeb.Url, val.Id.ToString("B"));
		}
		catch (ArgumentException)
		{
			SPAddFieldOptions val2 = (SPAddFieldOptions)12;
			if (addToDefaultView)
			{
				val2 = (SPAddFieldOptions)(val2 | 0x10);
			}
			list.Fields.AddFieldAsXml(fieldSchemaXml, addToDefaultView, val2);
			fieldAdded = true;
		}
		ULS.SendTraceTag(896219506u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully added field '{0}' as XML to list '{1}' in web '{2}'.", fieldIdString, list.Title, list.ParentWeb.Url);
		return list.Fields[new Guid(fieldIdString)];
	}

	internal static void ReplaceFileStreamWithRedirect(SPFile file, string redirectUrl)
	{
		ULS.SendTraceTag(892612721u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Replacing file stream of file '{0}' to redirect to '{1}'.", file.Url, redirectUrl);
		bool encoderShouldEmitUTF8Identifier = true;
		bool throwOnInvalidBytes = true;
		UTF8Encoding uTF8Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier, throwOnInvalidBytes);
		string s = "\r\n<html>\r\n<script type='text/javascript' language='javascript'>\r\nvar redirectUrl = '" + redirectUrl + "';\r\ntry\r\n{\r\n    var currentUrl = window.location.href;\r\n    var questionIndex = currentUrl.indexOf('?');\r\n    if ((questionIndex > 0) && (questionIndex + 1 < currentUrl.length))\r\n    {\r\n        redirectUrl += (redirectUrl.indexOf('?') < 0) ? '?' : '&';\r\n        redirectUrl += currentUrl.substr(questionIndex + 1);\r\n    }\r\n}\r\ncatch (ex)\r\n{\r\n}\r\nwindow.location = redirectUrl;\r\n</script>\r\n</html>";
		file.SaveBinary(uTF8Encoding.GetBytes(s));
		ULS.SendTraceTag(892612722u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully replaced file stream of file '{0}' to redirect to '{1}'.", file.Url, redirectUrl);
	}

	internal static SPException HandleProvisioningError(string eventLogMessage, Exception exception)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		ULS.ShipAssertTag(913322605u, ULSCat.msoulscat_CMS_Provisioning, exception != null);
		ULSEvent.eventCmsProvisionError_ss.Send(eventLogMessage, exception.ToString());
		string formattedString = Resources.GetFormattedString("ErrorProvisioning", eventLogMessage, exception.Message);
		return new SPException(formattedString, exception);
	}

	internal static void ReplaceAllContentTypesOnList(SPList list, SPContentType contentType)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(892612723u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Replacing all content types on list '{0}' in web '{1}' with content type '{2}'.", list.Title, list.ParentWeb.Url, contentType.Name);
		ArrayList arrayList = new ArrayList();
		foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
		{
			SPContentType val = item;
			SPContentTypeId id = val.Id;
			if (((SPContentTypeId)(ref id)).Parent != contentType.Id)
			{
				arrayList.Add(val);
			}
		}
		AddContentTypeToList(list, contentType);
		foreach (object item2 in arrayList)
		{
			list.ContentTypes.Delete(((SPContentType)item2).Id);
		}
		ULS.SendTraceTag(892612724u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully replaced all content types on list '{0}' in web '{1}' with content type '{2}'.", list.Title, list.ParentWeb.Url, contentType.Name);
	}

	internal static VersioningSettings ConvertVersioningParam(string param, string paramName)
	{
		if (param.Equals(VersioningSettings.Major.ToString(), StringComparison.OrdinalIgnoreCase))
		{
			return VersioningSettings.Major;
		}
		if (param.Equals(VersioningSettings.MajorAndMinor.ToString(), StringComparison.OrdinalIgnoreCase))
		{
			return VersioningSettings.MajorAndMinor;
		}
		if (param.Equals(VersioningSettings.None.ToString(), StringComparison.OrdinalIgnoreCase))
		{
			return VersioningSettings.None;
		}
		throw new ArgumentOutOfRangeException(paramName, Resources.GetString("ErrorInvalidVersioningParameter"));
	}

	internal static bool IsWorkflowActive(SPSite site)
	{
		bool result = true;
		if (site.Features[DlcFeatureIds.WorkflowNoCodePublishingApproval] == null)
		{
			ULS.SendTraceTag(947156326u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "IsWorkflowActive: Approval Workflow feature {0} is not active.", DlcFeatureIds.WorkflowNoCodePublishingApproval);
			result = false;
		}
		else
		{
			ULS.SendTraceTag(947156327u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "IsWorkflowActive: Approval Workflow feature is active.");
		}
		return result;
	}

	private static string GetUniqueApprovalWorkflowName(SPWorkflowAssociationCollection workflowAssociations)
	{
		string text = Resources.GetString("WorkflowApprovalWorkflowName");
		if (workflowAssociations.GetAssociationByName(text, CultureInfo.InvariantCulture) == null)
		{
			return text;
		}
		ULS.SendTraceTag(947288436u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Workflow association with title '{0}' already exists. Trying to find a new-and-unique name", text);
		int num = 0;
		string empty = string.Empty;
		SPWorkflowAssociation val = null;
		string format = "{0}{1}";
		do
		{
			num = checked(num + 1);
			empty = string.Format(CultureInfo.InvariantCulture, format, new object[2]
			{
				text,
				num.ToString(CultureInfo.InvariantCulture)
			});
			ULS.SendTraceTag(947288437u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Checking if workflow association with name '{0}' already exists.", empty);
			val = workflowAssociations.GetAssociationByName(empty, CultureInfo.InvariantCulture);
		}
		while (val != null);
		ULS.SendTraceTag(947288438u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Found a new-and-unique name for the new workflow association. Original Name: '{0}',  New Name: '{1}'", text, empty);
		return empty;
	}

	private static Guid GetApprovalWorkflowId(SPWeb web)
	{
		return OOBWorkflow.GetTemplateBaseId(web, OOBWorkflow.TemplateType.PublishingApproval);
	}

	internal static void AssociateApprovalWorkflow(SPListCollection lists, SPList list, SPList approvalTaskList, string approvalIdWebPropertyName)
	{
		SPWorkflowTemplate templateByBaseID = list.ParentWeb.WorkflowTemplates.GetTemplateByBaseID(GetApprovalWorkflowId(list.ParentWeb));
		if (templateByBaseID != null)
		{
			string uniqueApprovalWorkflowName = GetUniqueApprovalWorkflowName(list.WorkflowAssociations);
			SPList val = CreateApprovalHistoryList(lists);
			SPWorkflowAssociation val2 = SPWorkflowAssociation.CreateListAssociation(templateByBaseID, uniqueApprovalWorkflowName, approvalTaskList, val);
			val2.AllowManual = true;
			val2.AutoStartCreate = false;
			val2.AutoStartChange = false;
			val2.PermissionsManual = (SPBasePermissions)4;
			WorkflowUtilities.SetApprovalWorkflowAssociationData(val2, list.ParentWeb.Site.RootWeb);
			list.WorkflowAssociations.Add(val2);
			list.DefaultContentApprovalWorkflowId = val2.Id;
			list.Update();
			CommonUtilities.SetGuidProperty(list.ParentWeb.AllProperties, approvalIdWebPropertyName, val2.Id);
			list.ParentWeb.Update();
			ULS.SendTraceTag(947156328u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Approval workflow associated with list.");
		}
		else
		{
			ULS.SendTraceTag(947288439u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Skipped associating the approval workflow with list '{0}' because the approval workflow template was not found.", list.Title);
		}
	}

	internal static void ValidateSchedulingParameterDependencies(string listName, bool enableScheduling, ref bool enableModeration, SPFeatureProperty enableModerationProperty, ref VersioningSettings versioning, SPFeatureProperty versioningOnDocumentsProperty)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (enableScheduling && (!enableModeration || versioning != VersioningSettings.MajorAndMinor))
		{
			if (enableModerationProperty != null || versioningOnDocumentsProperty != null)
			{
				throw new SPException(Resources.GetFormattedString("ErrorSchedulingRequiresModerationAndMinorVersions", "SiteCollectionDocuments"));
			}
			ULS.SendTraceTag(947156331u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Scheduling on the '{0}' list was requested which requires moderation and minor versions.  Enabling moderation and minor versions.", listName);
			enableModeration = true;
			versioning = VersioningSettings.MajorAndMinor;
		}
	}

	internal static SPFeatureProperty GetBoolFeatureParameter(string propertyName, SPFeaturePropertyCollection properties, ref bool propertyValue, bool defaultValue)
	{
		SPFeatureProperty val = properties[propertyName];
		if (val != null)
		{
			propertyValue = Convert.ToBoolean(val.Value, CultureInfo.InvariantCulture);
		}
		else
		{
			propertyValue = defaultValue;
		}
		return val;
	}

	internal static SPFeatureProperty GetVersioningFeatureParameter(string propertyName, SPFeaturePropertyCollection properties, ref VersioningSettings propertyValue, VersioningSettings defaultValue)
	{
		SPFeatureProperty val = properties[propertyName];
		if (val != null)
		{
			propertyValue = ConvertVersioningParam(val.Value, propertyName);
		}
		else
		{
			propertyValue = defaultValue;
		}
		return val;
	}

	private static SPList CreateApprovalHistoryList(SPListCollection lists)
	{
		string text = Resources.GetString(ResourceFileType.Templates, "ListNameWorkflowHistory");
		try
		{
			bool newListCreated = false;
			SPList val = AddList(lists, "WorkflowHistory", "$Resources:cmscore,ListNameWorkflowHistory;", "$Resources:cmscore,ListDescriptionWorkflowHistory;", WssFeatureIds.WorkflowHistoryList, null, (SPListTemplateType)140, out newListCreated);
			DisableCrawlOnList(val);
			ULS.SendTraceTag(947156332u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "'{0}' history library created.", text);
			return val;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(947156333u, ULSCat.msoulscat_CMS_Provisioning, ex, "CreateApprovalHistoryList failed.");
			throw HandleProvisioningError(Resources.GetFormattedString("ErrorProvisioningLibrary", text), ex);
		}
	}

	internal static void ProvisionStyleDocumentLibrary(SPWeb rootWeb, bool createStyleSheetFolder, bool addSecuritySettings)
	{
		CommonUtility.ConfirmNotNull(rootWeb, "rootWeb");
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(rootWeb, delegate
		{
			SPList styleLibrary = CreateStyleDocumentLibrary(rootWeb.Lists, createStyleSheetFolder);
			if (addSecuritySettings)
			{
				RootProvisioner.AddSecuritySettings(rootWeb, styleLibraryOnly: true, styleLibrary, null, null, null, null, null, null, null);
				rootWeb.Update();
			}
		});
	}

	internal static SPList CreateStyleDocumentLibrary(SPListCollection lists, bool createStyleSheetFolder)
	{
		//IL_009f: Expected O, but got Unknown
		string text = Resources.GetString(ResourceFileType.Templates, "ListNameRootStyles");
		SPList val = null;
		try
		{
			bool newListCreated = false;
			bool updateRequired = false;
			val = AddList(lists, "Style Library", "$Resources:cmscore,ListNameRootStyles;", "$Resources:cmscore,ListDescriptionRootStyles;", WssFeatureIds.DocumentLibrary, null, (SPListTemplateType)101, out newListCreated);
			EnableFolderCreationOnList(val, ref updateRequired);
			if (val.AllowDeletion)
			{
				val.AllowDeletion = false;
				updateRequired = true;
			}
			if (updateRequired)
			{
				val.Update();
			}
			EnableStandardVersioningOnList(val, ref updateRequired);
			EnableAllowEveryoneViewItems(val);
			DisableCrawlOnList(val);
			val.Update();
			SPView defaultView = val.DefaultView;
			if (defaultView != null)
			{
				SPViewFieldCollection viewFields = defaultView.ViewFields;
				if (AddFieldToView(val, SPBuiltInFieldId.CheckoutUser, viewFields))
				{
					try
					{
						defaultView.Update();
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						ULS.SendExceptionTag(2744349u, ULSCat.msoulscat_CMS_Provisioning, (Exception)(object)ex2, "Failed to update the default view of the style library when try to add Check Out User field into the default view.");
					}
				}
			}
			if (createStyleSheetFolder)
			{
				AddFolder(val.RootFolder, "XSL Style Sheets");
			}
			ULS.SendTraceTag(644383u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Root '{0}' library created", text);
			return val;
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(644384u, ULSCat.msoulscat_CMS_Provisioning, ex3, "CreateStyleDocumentLibrary failed.");
			throw HandleProvisioningError(Resources.GetFormattedString("ErrorProvisioningLibrary", text), ex3);
		}
	}

	internal static SPList CreateApprovalTaskList(SPListCollection lists)
	{
		//IL_0041: Expected O, but got Unknown
		SPList val = null;
		string text = Resources.GetString(ResourceFileType.Templates, "ListNameWorkflowTasks");
		string text2 = "WorkflowTasks";
		int num = 10;
		try
		{
			bool newListCreated = false;
			for (int i = 1; i <= num; i = checked(i + 1))
			{
				try
				{
					val = AddList(lists, text2, text, "$Resources:cmscore,ListDescriptionWorkflowTasks;", WssFeatureIds.TasksList, null, (SPListTemplateType)107, out newListCreated);
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					if (!((Exception)(object)ex2).Message.Equals(Resources.GetFormattedString("ErrorAreaProvisioningIncompatibleListTypes", text2)) || i == num)
					{
						throw;
					}
					text2 = string.Format(CultureInfo.CurrentCulture, "WorkflowTasks {0}", new object[1] { i });
					text = string.Format(CultureInfo.CurrentCulture, Resources.GetString(ResourceFileType.Templates, "ListNameWorkflowTasksConflict"), new object[1] { i });
					continue;
				}
				break;
			}
			if (newListCreated)
			{
				val.EnableDeployWithDependentList = false;
				val.AllowDeletion = false;
				val.Update();
				DisableCrawlOnList(val);
			}
			ULS.SendTraceTag(947156334u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "'{0}' task library created.", text);
			return val;
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(947156335u, ULSCat.msoulscat_CMS_Provisioning, ex3, "CreateApprovalTaskList failed.");
			throw HandleProvisioningError(Resources.GetFormattedString("ErrorProvisioningLibrary", text), ex3);
		}
	}

	internal static void EnsureSearchCenterLite(SPSite site)
	{
		if (site.Features[SearchFeatureIds.SearchCenterUrl] != null)
		{
			ULS.SendTraceTag(947288440u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "SearchCenterUrl feature is already active on site '{0}'.  Skipping creation of Search Center Lite.", site.ServerRelativeUrl);
			return;
		}
		string uniqueSubWebUrl = CommonUtilities.GetUniqueSubWebUrl(site.RootWeb, "search");
		ULS.SendTraceTag(947288441u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Creating Search Center Lite at url '{0}' in site '{1}'", uniqueSubWebUrl, site.ServerRelativeUrl);
		site.AllWebs.Add(uniqueSubWebUrl, Resources.GetString(ResourceFileType.Templates, "IPPT_Portal_SearchCenterLite_DisplayName"), "", site.RootWeb.Language, CommonUtilities.GetWebTemplate(site, site.RootWeb.Language, "SRCHCENTERLITE#1"), false, false);
		ULS.SendTraceTag(947288442u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Search Center Lite successfully created at url '{0}' in site '{1}'", uniqueSubWebUrl, site.ServerRelativeUrl);
		CommonUtilities.EnableSiteFeature(site, SearchFeatureIds.SearchCenterUrl);
		ULS.SendTraceTag(947288624u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "SearchCenterUrl successfully activated on site '{0}'", site.ServerRelativeUrl);
		string text = CommonUtilities.ConcatUrls("~sitecollection", uniqueSubWebUrl);
		SearchFeaturesUtility.SetRootWebPropertyForSearchCenterUrl(site, text, null);
		ULS.SendTraceTag(947288625u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully set the search center Url to  '{0}'", text);
	}

	internal static void EnableFolderCreationOnList(SPList list, ref bool updateRequired)
	{
		if (!list.EnableFolderCreation)
		{
			if (list.ServerTemplateCanCreateFolders)
			{
				list.EnableFolderCreation = true;
				updateRequired = true;
			}
			else
			{
				ULS.SendTraceTag(1731224881u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ProvisioningHelper::EnableFolderCreationOnList(): NOT enabling folder creation on list {0} because list's server template cannot create folders.", list.Title);
			}
		}
	}

	internal static void SetFieldToIndexedAndHiddenFromEditForm(SPField field)
	{
		field.Indexed = true;
		field.ShowInEditForm = false;
		field.Update();
	}

	internal static SPField AddHiddenFieldToList(SPList list, string fieldName, SPFieldType fieldType, bool isIndexed = false, bool isRequired = false, bool enforceUniqueValues = false)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(9302498u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding field '{0}' to list '{1}' in web '{2}'.", fieldName, list.Title, list.ParentWeb.Url);
		try
		{
			SPField val = list.Fields[fieldName];
			ULS.SendTraceTag(9302499u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Field '{0}' on list '{1}' in web '{2}' already exists (Id = '{3}'), not adding.", fieldName, list.Title, list.ParentWeb.Url, val.Id.ToString("B"));
		}
		catch (ArgumentException)
		{
			list.Fields.Add(fieldName, fieldType, isRequired);
			SPField val2 = list.Fields[fieldName];
			val2.Hidden = true;
			val2.Indexed = isIndexed;
			val2.EnforceUniqueValues = enforceUniqueValues;
			val2.Update();
		}
		ULS.SendTraceTag(9302528u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Successfully added field '{0}' to list '{1}' in web '{2}'.", fieldName, list.Title, list.ParentWeb.Url);
		return list.Fields[fieldName];
	}

	internal static bool FieldExistsAndHasCorrectProperties(SPFieldCollection fields, string fieldName, SPFieldType fieldType, bool isHidden = false, bool isIndexed = false, bool isRequired = false, bool enforceUniqueValues = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		if (fields.ContainsField(fieldName))
		{
			SPField val = fields[fieldName];
			result = val.Type == fieldType && val.Hidden == isHidden && val.Required == isRequired && val.EnforceUniqueValues == enforceUniqueValues && val.Indexed == isIndexed;
		}
		return result;
	}

	internal static void SetListAsSiteAssetsLibrary(SPList list, ref bool updateRequired)
	{
		if (!list.IsSiteAssetsLibrary)
		{
			list.IsSiteAssetsLibrary = true;
			updateRequired = true;
			ULS.SendTraceTag(1594633u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "ProvisioningHelper::SetListAsSiteAssetsLibrary(): Setting list '{0}' in web '{1}' as site assets library.", list.Title, list.ParentWeb.Url);
		}
		else if (list.IsSiteAssetsLibrary)
		{
			ULS.SendTraceTag(1594634u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "ProvisioningHelper::SetListAsSiteAssetsLibrary(): List '{0}' in web '{1}' is already a site assets library.", list.Title, list.ParentWeb.Url);
		}
	}

	internal static void MarkPublishingFieldsExplicitInAssetLibraryDefaultView(SPList assetLib)
	{
		SPView defaultView = assetLib.DefaultView;
		if (defaultView == null)
		{
			return;
		}
		List<string> list = new List<string>(assetLibraryPublishingFieldIds.Length);
		Guid[] array = assetLibraryPublishingFieldIds;
		foreach (Guid guid in array)
		{
			if (assetLib.Fields.Contains(guid))
			{
				SPField val = assetLib.Fields[guid];
				if (defaultView.ViewFields.Exists(val.InternalName) && !defaultView.ViewFields.Explicit(val.InternalName))
				{
					list.Add(val.InternalName);
				}
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		CommonUtilities.LoadXmlString(xmlDocument, defaultView.GetViewXml());
		foreach (string item in list)
		{
			string text = item.Replace("'", "");
			if (xmlDocument.SelectSingleNode("descendant::FieldRef[@Name='" + text + "']") is XmlElement xmlElement)
			{
				xmlElement.SetAttribute("Explicit", "TRUE");
				ULS.SendTraceTag(1844167u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Setting FieldRef '{0}' to {1} on View '{2}' in list '{3}' on web '{4}'", text, xmlElement.OuterXml, defaultView.Title, assetLib.Title, assetLib.ParentWeb.Url);
			}
		}
		defaultView.SetViewXml(xmlDocument.OuterXml);
		defaultView.Update();
	}

	internal static string GetReusableListViewNameResourceToken(string shortResourceName)
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			return string.Format(CultureInfo.InvariantCulture, "$Resources:cmscore,{0};", new object[1] { shortResourceName });
		}
		return Resources.GetString(ResourceFileType.Satellite, shortResourceName);
	}

	internal static string GetReusableListViewName(string resourceName)
	{
		ResourceFileType fileType = ((SPUtility.ContextCompatibilityLevel < 15) ? ResourceFileType.Satellite : ResourceFileType.Templates);
		return Resources.GetString(fileType, resourceName);
	}

	internal static bool DisableSaveSiteAsTemplateOnWeb(SPWeb web)
	{
		if (web.SaveSiteAsTemplateEnabled)
		{
			web.SaveSiteAsTemplateEnabled = false;
			return true;
		}
		return false;
	}
}
