using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(ObjectSharingSettings), TargetTypeId = "{9ca08afe-29fa-4faf-86af-5bcb06e41969}")]
internal class ObjectSharingSettingsServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[36]
	{
		"AccessRequestMode", "BlockPeoplePickerAndSharing", "CanCurrentUserManageOrganizationReadonlyLink", "CanCurrentUserManageOrganizationReadWriteLink", "CanCurrentUserManageReadonlyLink", "CanCurrentUserManageReadWriteLink", "CanCurrentUserRetrieveOrganizationReadonlyLink", "CanCurrentUserRetrieveOrganizationReadWriteLink", "CanCurrentUserRetrieveReadonlyLink", "CanCurrentUserRetrieveReadWriteLink",
		"CanCurrentUserShareExternally", "CanCurrentUserShareInternally", "CanSendEmail", "CanSendLink", "CanShareFolder", "DefaultShareLinkPermission", "DefaultShareLinkType", "GroupsList", "HasEditRole", "HasReadRole",
		"InheritingWebLink", "IsGuestUser", "IsPictureLibrary", "IsUserSiteAdmin", "ItemId", "ItemName", "ItemUrl", "ListId", "PermissionsOnlyMode", "RequiredAnonymousLinkExpirationInDays",
		"Roles", "ShareByEmailEnabled", "ShowExternalSharingWarning", "SimplifiedRoles", "SupportsAclPropagation", "WebUrl"
	};

	private static string[] s_refProperties = new string[3] { "ObjectSharingInformation", "SharePointSettings", "SharingPermissions" };

	private static Guid s_targetTypeId = new Guid("{9ca08afe-29fa-4faf-86af-5bcb06e41969}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(ObjectSharingSettings);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.ObjectSharingSettings";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ObjectSharingSettings val = (ObjectSharingSettings)((target is ObjectSharingSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AccessRequestMode":
			CheckBlockedGetProperty("AccessRequestMode", proxyContext);
			return val.AccessRequestMode;
		case "BlockPeoplePickerAndSharing":
			CheckBlockedGetProperty("BlockPeoplePickerAndSharing", proxyContext);
			return val.BlockPeoplePickerAndSharing;
		case "CanCurrentUserManageOrganizationReadonlyLink":
			CheckBlockedGetProperty("CanCurrentUserManageOrganizationReadonlyLink", proxyContext);
			return val.CanCurrentUserManageOrganizationReadonlyLink;
		case "CanCurrentUserManageOrganizationReadWriteLink":
			CheckBlockedGetProperty("CanCurrentUserManageOrganizationReadWriteLink", proxyContext);
			return val.CanCurrentUserManageOrganizationReadWriteLink;
		case "CanCurrentUserManageReadonlyLink":
			CheckBlockedGetProperty("CanCurrentUserManageReadonlyLink", proxyContext);
			return val.CanCurrentUserManageReadonlyLink;
		case "CanCurrentUserManageReadWriteLink":
			CheckBlockedGetProperty("CanCurrentUserManageReadWriteLink", proxyContext);
			return val.CanCurrentUserManageReadWriteLink;
		case "CanCurrentUserRetrieveOrganizationReadonlyLink":
			CheckBlockedGetProperty("CanCurrentUserRetrieveOrganizationReadonlyLink", proxyContext);
			return val.CanCurrentUserRetrieveOrganizationReadonlyLink;
		case "CanCurrentUserRetrieveOrganizationReadWriteLink":
			CheckBlockedGetProperty("CanCurrentUserRetrieveOrganizationReadWriteLink", proxyContext);
			return val.CanCurrentUserRetrieveOrganizationReadWriteLink;
		case "CanCurrentUserRetrieveReadonlyLink":
			CheckBlockedGetProperty("CanCurrentUserRetrieveReadonlyLink", proxyContext);
			return val.CanCurrentUserRetrieveReadonlyLink;
		case "CanCurrentUserRetrieveReadWriteLink":
			CheckBlockedGetProperty("CanCurrentUserRetrieveReadWriteLink", proxyContext);
			return val.CanCurrentUserRetrieveReadWriteLink;
		case "CanCurrentUserShareExternally":
			CheckBlockedGetProperty("CanCurrentUserShareExternally", proxyContext);
			return val.CanCurrentUserShareExternally;
		case "CanCurrentUserShareInternally":
			CheckBlockedGetProperty("CanCurrentUserShareInternally", proxyContext);
			return val.CanCurrentUserShareInternally;
		case "CanSendEmail":
			CheckBlockedGetProperty("CanSendEmail", proxyContext);
			return val.CanSendEmail;
		case "CanSendLink":
			CheckBlockedGetProperty("CanSendLink", proxyContext);
			return val.CanSendLink;
		case "CanShareFolder":
			CheckBlockedGetProperty("CanShareFolder", proxyContext);
			return val.CanShareFolder;
		case "DefaultShareLinkPermission":
			CheckBlockedGetProperty("DefaultShareLinkPermission", proxyContext);
			return val.DefaultShareLinkPermission;
		case "DefaultShareLinkType":
			CheckBlockedGetProperty("DefaultShareLinkType", proxyContext);
			return val.DefaultShareLinkType;
		case "GroupsList":
			CheckBlockedGetProperty("GroupsList", proxyContext);
			return val.GroupsList;
		case "HasEditRole":
			CheckBlockedGetProperty("HasEditRole", proxyContext);
			return val.HasEditRole;
		case "HasReadRole":
			CheckBlockedGetProperty("HasReadRole", proxyContext);
			return val.HasReadRole;
		case "InheritingWebLink":
			CheckBlockedGetProperty("InheritingWebLink", proxyContext);
			return val.InheritingWebLink;
		case "IsGuestUser":
			CheckBlockedGetProperty("IsGuestUser", proxyContext);
			return val.IsGuestUser;
		case "IsPictureLibrary":
			CheckBlockedGetProperty("IsPictureLibrary", proxyContext);
			return val.IsPictureLibrary;
		case "IsUserSiteAdmin":
			CheckBlockedGetProperty("IsUserSiteAdmin", proxyContext);
			return val.IsUserSiteAdmin;
		case "ItemId":
			CheckBlockedGetProperty("ItemId", proxyContext);
			return val.ItemId;
		case "ItemName":
			CheckBlockedGetProperty("ItemName", proxyContext);
			return val.ItemName;
		case "ItemUrl":
			CheckBlockedGetProperty("ItemUrl", proxyContext);
			return val.ItemUrl;
		case "ListId":
			CheckBlockedGetProperty("ListId", proxyContext);
			return val.ListId;
		case "ObjectSharingInformation":
			CheckBlockedGetProperty("ObjectSharingInformation", proxyContext);
			return val.ObjectSharingInformation;
		case "PermissionsOnlyMode":
			CheckBlockedGetProperty("PermissionsOnlyMode", proxyContext);
			return val.PermissionsOnlyMode;
		case "RequiredAnonymousLinkExpirationInDays":
			CheckBlockedGetProperty("RequiredAnonymousLinkExpirationInDays", proxyContext);
			return val.RequiredAnonymousLinkExpirationInDays;
		case "Roles":
			CheckBlockedGetProperty("Roles", proxyContext);
			return val.Roles;
		case "ShareByEmailEnabled":
			CheckBlockedGetProperty("ShareByEmailEnabled", proxyContext);
			return val.ShareByEmailEnabled;
		case "SharePointSettings":
			CheckBlockedGetProperty("SharePointSettings", proxyContext);
			return val.SharePointSettings;
		case "SharingPermissions":
			CheckBlockedGetProperty("SharingPermissions", proxyContext);
			return val.SharingPermissions;
		case "ShowExternalSharingWarning":
			CheckBlockedGetProperty("ShowExternalSharingWarning", proxyContext);
			return val.ShowExternalSharingWarning;
		case "SimplifiedRoles":
			CheckBlockedGetProperty("SimplifiedRoles", proxyContext);
			return val.SimplifiedRoles;
		case "SupportsAclPropagation":
			CheckBlockedGetProperty("SupportsAclPropagation", proxyContext);
			return val.SupportsAclPropagation;
		case "WebUrl":
			CheckBlockedGetProperty("WebUrl", proxyContext);
			return val.WebUrl;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override bool HasProperty(string propName, bool valueObject)
	{
		if (valueObject && Array.IndexOf(s_valueProperties, propName) >= 0)
		{
			return true;
		}
		if (!valueObject && Array.IndexOf(s_refProperties, propName) >= 0)
		{
			return true;
		}
		return base.HasProperty(propName, valueObject);
	}

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		//IL_077a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c4: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		ObjectSharingSettings val = (ObjectSharingSettings)((target is ObjectSharingSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AccessRequestMode":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AccessRequestMode", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AccessRequestMode, proxyContext);
			break;
		case "BlockPeoplePickerAndSharing":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BlockPeoplePickerAndSharing", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.BlockPeoplePickerAndSharing, proxyContext);
			break;
		case "CanCurrentUserManageOrganizationReadonlyLink":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanCurrentUserManageOrganizationReadonlyLink", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanCurrentUserManageOrganizationReadonlyLink, proxyContext);
			break;
		case "CanCurrentUserManageOrganizationReadWriteLink":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanCurrentUserManageOrganizationReadWriteLink", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanCurrentUserManageOrganizationReadWriteLink, proxyContext);
			break;
		case "CanCurrentUserManageReadonlyLink":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanCurrentUserManageReadonlyLink", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanCurrentUserManageReadonlyLink, proxyContext);
			break;
		case "CanCurrentUserManageReadWriteLink":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanCurrentUserManageReadWriteLink", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanCurrentUserManageReadWriteLink, proxyContext);
			break;
		case "CanCurrentUserRetrieveOrganizationReadonlyLink":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanCurrentUserRetrieveOrganizationReadonlyLink", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanCurrentUserRetrieveOrganizationReadonlyLink, proxyContext);
			break;
		case "CanCurrentUserRetrieveOrganizationReadWriteLink":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanCurrentUserRetrieveOrganizationReadWriteLink", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanCurrentUserRetrieveOrganizationReadWriteLink, proxyContext);
			break;
		case "CanCurrentUserRetrieveReadonlyLink":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanCurrentUserRetrieveReadonlyLink", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanCurrentUserRetrieveReadonlyLink, proxyContext);
			break;
		case "CanCurrentUserRetrieveReadWriteLink":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanCurrentUserRetrieveReadWriteLink", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanCurrentUserRetrieveReadWriteLink, proxyContext);
			break;
		case "CanCurrentUserShareExternally":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanCurrentUserShareExternally", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanCurrentUserShareExternally, proxyContext);
			break;
		case "CanCurrentUserShareInternally":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanCurrentUserShareInternally", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanCurrentUserShareInternally, proxyContext);
			break;
		case "CanSendEmail":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanSendEmail", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanSendEmail, proxyContext);
			break;
		case "CanSendLink":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanSendLink", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanSendLink, proxyContext);
			break;
		case "CanShareFolder":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanShareFolder", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanShareFolder, proxyContext);
			break;
		case "DefaultShareLinkPermission":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultShareLinkPermission", proxyContext);
			flag = true;
			DataConverter.WriteEnum<Role>(writer, val.DefaultShareLinkPermission, proxyContext);
			break;
		case "DefaultShareLinkType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultShareLinkType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SharingLinkKind>(writer, val.DefaultShareLinkType, proxyContext);
			break;
		case "GroupsList":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GroupsList", proxyContext);
			flag = true;
			DataConverter.WriteDictionary(writer, val.GroupsList, proxyContext);
			break;
		case "HasEditRole":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HasEditRole", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.HasEditRole, proxyContext);
			break;
		case "HasReadRole":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HasReadRole", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.HasReadRole, proxyContext);
			break;
		case "InheritingWebLink":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("InheritingWebLink", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.InheritingWebLink, proxyContext);
			break;
		case "IsGuestUser":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsGuestUser", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsGuestUser, proxyContext);
			break;
		case "IsPictureLibrary":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsPictureLibrary", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsPictureLibrary, proxyContext);
			break;
		case "IsUserSiteAdmin":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsUserSiteAdmin", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsUserSiteAdmin, proxyContext);
			break;
		case "ItemId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ItemId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ItemId, proxyContext);
			break;
		case "ItemName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ItemName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ItemName, proxyContext);
			break;
		case "ItemUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ItemUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ItemUrl, proxyContext);
			break;
		case "ListId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.ListId, proxyContext);
			break;
		case "ObjectSharingInformation":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ObjectSharingInformation", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.ObjectSharingInformation, field.ObjectQuery, proxyContext);
			break;
		case "PermissionsOnlyMode":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PermissionsOnlyMode", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.PermissionsOnlyMode, proxyContext);
			break;
		case "RequiredAnonymousLinkExpirationInDays":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RequiredAnonymousLinkExpirationInDays", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.RequiredAnonymousLinkExpirationInDays, proxyContext);
			break;
		case "Roles":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Roles", proxyContext);
			flag = true;
			DataConverter.WriteDictionary(writer, val.Roles, proxyContext);
			break;
		case "ShareByEmailEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ShareByEmailEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ShareByEmailEnabled, proxyContext);
			break;
		case "SharePointSettings":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SharePointSettings", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.SharePointSettings, field.ObjectQuery, proxyContext);
			break;
		case "SharingPermissions":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SharingPermissions", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.SharingPermissions, field.ObjectQuery, proxyContext);
			break;
		case "ShowExternalSharingWarning":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ShowExternalSharingWarning", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ShowExternalSharingWarning, proxyContext);
			break;
		case "SimplifiedRoles":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SimplifiedRoles", proxyContext);
			flag = true;
			DataConverter.WriteDictionary(writer, val.SimplifiedRoles, proxyContext);
			break;
		case "SupportsAclPropagation":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SupportsAclPropagation", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.SupportsAclPropagation, proxyContext);
			break;
		case "WebUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WebUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.WebUrl, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		ObjectSharingSettings val = (ObjectSharingSettings)((target is ObjectSharingSettings) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AccessRequestMode", proxyContext);
			writer.WriteName("AccessRequestMode");
			proxyContext.BeginPerformanceMarker("AccessRequestMode");
			DataConverter.WriteBoolean(writer, val.AccessRequestMode, proxyContext);
			proxyContext.EndPerformanceMarker("AccessRequestMode");
			CheckBlockedGetProperty("BlockPeoplePickerAndSharing", proxyContext);
			writer.WriteName("BlockPeoplePickerAndSharing");
			proxyContext.BeginPerformanceMarker("BlockPeoplePickerAndSharing");
			DataConverter.WriteBoolean(writer, val.BlockPeoplePickerAndSharing, proxyContext);
			proxyContext.EndPerformanceMarker("BlockPeoplePickerAndSharing");
			CheckBlockedGetProperty("CanCurrentUserManageOrganizationReadonlyLink", proxyContext);
			writer.WriteName("CanCurrentUserManageOrganizationReadonlyLink");
			proxyContext.BeginPerformanceMarker("CanCurrentUserManageOrganizationReadonlyLink");
			DataConverter.WriteBoolean(writer, val.CanCurrentUserManageOrganizationReadonlyLink, proxyContext);
			proxyContext.EndPerformanceMarker("CanCurrentUserManageOrganizationReadonlyLink");
			CheckBlockedGetProperty("CanCurrentUserManageOrganizationReadWriteLink", proxyContext);
			writer.WriteName("CanCurrentUserManageOrganizationReadWriteLink");
			proxyContext.BeginPerformanceMarker("CanCurrentUserManageOrganizationReadWriteLink");
			DataConverter.WriteBoolean(writer, val.CanCurrentUserManageOrganizationReadWriteLink, proxyContext);
			proxyContext.EndPerformanceMarker("CanCurrentUserManageOrganizationReadWriteLink");
			CheckBlockedGetProperty("CanCurrentUserManageReadonlyLink", proxyContext);
			writer.WriteName("CanCurrentUserManageReadonlyLink");
			proxyContext.BeginPerformanceMarker("CanCurrentUserManageReadonlyLink");
			DataConverter.WriteBoolean(writer, val.CanCurrentUserManageReadonlyLink, proxyContext);
			proxyContext.EndPerformanceMarker("CanCurrentUserManageReadonlyLink");
			CheckBlockedGetProperty("CanCurrentUserManageReadWriteLink", proxyContext);
			writer.WriteName("CanCurrentUserManageReadWriteLink");
			proxyContext.BeginPerformanceMarker("CanCurrentUserManageReadWriteLink");
			DataConverter.WriteBoolean(writer, val.CanCurrentUserManageReadWriteLink, proxyContext);
			proxyContext.EndPerformanceMarker("CanCurrentUserManageReadWriteLink");
			CheckBlockedGetProperty("CanCurrentUserRetrieveOrganizationReadonlyLink", proxyContext);
			writer.WriteName("CanCurrentUserRetrieveOrganizationReadonlyLink");
			proxyContext.BeginPerformanceMarker("CanCurrentUserRetrieveOrganizationReadonlyLink");
			DataConverter.WriteBoolean(writer, val.CanCurrentUserRetrieveOrganizationReadonlyLink, proxyContext);
			proxyContext.EndPerformanceMarker("CanCurrentUserRetrieveOrganizationReadonlyLink");
			CheckBlockedGetProperty("CanCurrentUserRetrieveOrganizationReadWriteLink", proxyContext);
			writer.WriteName("CanCurrentUserRetrieveOrganizationReadWriteLink");
			proxyContext.BeginPerformanceMarker("CanCurrentUserRetrieveOrganizationReadWriteLink");
			DataConverter.WriteBoolean(writer, val.CanCurrentUserRetrieveOrganizationReadWriteLink, proxyContext);
			proxyContext.EndPerformanceMarker("CanCurrentUserRetrieveOrganizationReadWriteLink");
			CheckBlockedGetProperty("CanCurrentUserRetrieveReadonlyLink", proxyContext);
			writer.WriteName("CanCurrentUserRetrieveReadonlyLink");
			proxyContext.BeginPerformanceMarker("CanCurrentUserRetrieveReadonlyLink");
			DataConverter.WriteBoolean(writer, val.CanCurrentUserRetrieveReadonlyLink, proxyContext);
			proxyContext.EndPerformanceMarker("CanCurrentUserRetrieveReadonlyLink");
			CheckBlockedGetProperty("CanCurrentUserRetrieveReadWriteLink", proxyContext);
			writer.WriteName("CanCurrentUserRetrieveReadWriteLink");
			proxyContext.BeginPerformanceMarker("CanCurrentUserRetrieveReadWriteLink");
			DataConverter.WriteBoolean(writer, val.CanCurrentUserRetrieveReadWriteLink, proxyContext);
			proxyContext.EndPerformanceMarker("CanCurrentUserRetrieveReadWriteLink");
			CheckBlockedGetProperty("CanCurrentUserShareExternally", proxyContext);
			writer.WriteName("CanCurrentUserShareExternally");
			proxyContext.BeginPerformanceMarker("CanCurrentUserShareExternally");
			DataConverter.WriteBoolean(writer, val.CanCurrentUserShareExternally, proxyContext);
			proxyContext.EndPerformanceMarker("CanCurrentUserShareExternally");
			CheckBlockedGetProperty("CanCurrentUserShareInternally", proxyContext);
			writer.WriteName("CanCurrentUserShareInternally");
			proxyContext.BeginPerformanceMarker("CanCurrentUserShareInternally");
			DataConverter.WriteBoolean(writer, val.CanCurrentUserShareInternally, proxyContext);
			proxyContext.EndPerformanceMarker("CanCurrentUserShareInternally");
			CheckBlockedGetProperty("CanSendEmail", proxyContext);
			writer.WriteName("CanSendEmail");
			proxyContext.BeginPerformanceMarker("CanSendEmail");
			DataConverter.WriteBoolean(writer, val.CanSendEmail, proxyContext);
			proxyContext.EndPerformanceMarker("CanSendEmail");
			CheckBlockedGetProperty("CanSendLink", proxyContext);
			writer.WriteName("CanSendLink");
			proxyContext.BeginPerformanceMarker("CanSendLink");
			DataConverter.WriteBoolean(writer, val.CanSendLink, proxyContext);
			proxyContext.EndPerformanceMarker("CanSendLink");
			CheckBlockedGetProperty("CanShareFolder", proxyContext);
			writer.WriteName("CanShareFolder");
			proxyContext.BeginPerformanceMarker("CanShareFolder");
			DataConverter.WriteBoolean(writer, val.CanShareFolder, proxyContext);
			proxyContext.EndPerformanceMarker("CanShareFolder");
			CheckBlockedGetProperty("DefaultShareLinkPermission", proxyContext);
			writer.WriteName("DefaultShareLinkPermission");
			proxyContext.BeginPerformanceMarker("DefaultShareLinkPermission");
			DataConverter.WriteEnum<Role>(writer, val.DefaultShareLinkPermission, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultShareLinkPermission");
			CheckBlockedGetProperty("DefaultShareLinkType", proxyContext);
			writer.WriteName("DefaultShareLinkType");
			proxyContext.BeginPerformanceMarker("DefaultShareLinkType");
			DataConverter.WriteEnum<SharingLinkKind>(writer, val.DefaultShareLinkType, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultShareLinkType");
			CheckBlockedGetProperty("GroupsList", proxyContext);
			writer.WriteName("GroupsList");
			proxyContext.BeginPerformanceMarker("GroupsList");
			DataConverter.WriteDictionary(writer, val.GroupsList, proxyContext);
			proxyContext.EndPerformanceMarker("GroupsList");
			CheckBlockedGetProperty("HasEditRole", proxyContext);
			writer.WriteName("HasEditRole");
			proxyContext.BeginPerformanceMarker("HasEditRole");
			DataConverter.WriteBoolean(writer, val.HasEditRole, proxyContext);
			proxyContext.EndPerformanceMarker("HasEditRole");
			CheckBlockedGetProperty("HasReadRole", proxyContext);
			writer.WriteName("HasReadRole");
			proxyContext.BeginPerformanceMarker("HasReadRole");
			DataConverter.WriteBoolean(writer, val.HasReadRole, proxyContext);
			proxyContext.EndPerformanceMarker("HasReadRole");
			CheckBlockedGetProperty("InheritingWebLink", proxyContext);
			writer.WriteName("InheritingWebLink");
			proxyContext.BeginPerformanceMarker("InheritingWebLink");
			DataConverter.WriteString(writer, val.InheritingWebLink, proxyContext);
			proxyContext.EndPerformanceMarker("InheritingWebLink");
			CheckBlockedGetProperty("IsGuestUser", proxyContext);
			writer.WriteName("IsGuestUser");
			proxyContext.BeginPerformanceMarker("IsGuestUser");
			DataConverter.WriteBoolean(writer, val.IsGuestUser, proxyContext);
			proxyContext.EndPerformanceMarker("IsGuestUser");
			CheckBlockedGetProperty("IsPictureLibrary", proxyContext);
			writer.WriteName("IsPictureLibrary");
			proxyContext.BeginPerformanceMarker("IsPictureLibrary");
			DataConverter.WriteBoolean(writer, val.IsPictureLibrary, proxyContext);
			proxyContext.EndPerformanceMarker("IsPictureLibrary");
			CheckBlockedGetProperty("IsUserSiteAdmin", proxyContext);
			writer.WriteName("IsUserSiteAdmin");
			proxyContext.BeginPerformanceMarker("IsUserSiteAdmin");
			DataConverter.WriteBoolean(writer, val.IsUserSiteAdmin, proxyContext);
			proxyContext.EndPerformanceMarker("IsUserSiteAdmin");
			CheckBlockedGetProperty("ItemId", proxyContext);
			writer.WriteName("ItemId");
			proxyContext.BeginPerformanceMarker("ItemId");
			DataConverter.WriteString(writer, val.ItemId, proxyContext);
			proxyContext.EndPerformanceMarker("ItemId");
			CheckBlockedGetProperty("ItemName", proxyContext);
			writer.WriteName("ItemName");
			proxyContext.BeginPerformanceMarker("ItemName");
			DataConverter.WriteString(writer, val.ItemName, proxyContext);
			proxyContext.EndPerformanceMarker("ItemName");
			CheckBlockedGetProperty("ItemUrl", proxyContext);
			writer.WriteName("ItemUrl");
			proxyContext.BeginPerformanceMarker("ItemUrl");
			DataConverter.WriteString(writer, val.ItemUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ItemUrl");
			CheckBlockedGetProperty("ListId", proxyContext);
			writer.WriteName("ListId");
			proxyContext.BeginPerformanceMarker("ListId");
			DataConverter.WriteGuid(writer, val.ListId, proxyContext);
			proxyContext.EndPerformanceMarker("ListId");
			CheckBlockedGetProperty("PermissionsOnlyMode", proxyContext);
			writer.WriteName("PermissionsOnlyMode");
			proxyContext.BeginPerformanceMarker("PermissionsOnlyMode");
			DataConverter.WriteBoolean(writer, val.PermissionsOnlyMode, proxyContext);
			proxyContext.EndPerformanceMarker("PermissionsOnlyMode");
			CheckBlockedGetProperty("RequiredAnonymousLinkExpirationInDays", proxyContext);
			writer.WriteName("RequiredAnonymousLinkExpirationInDays");
			proxyContext.BeginPerformanceMarker("RequiredAnonymousLinkExpirationInDays");
			DataConverter.WriteInt32(writer, val.RequiredAnonymousLinkExpirationInDays, proxyContext);
			proxyContext.EndPerformanceMarker("RequiredAnonymousLinkExpirationInDays");
			CheckBlockedGetProperty("Roles", proxyContext);
			writer.WriteName("Roles");
			proxyContext.BeginPerformanceMarker("Roles");
			DataConverter.WriteDictionary(writer, val.Roles, proxyContext);
			proxyContext.EndPerformanceMarker("Roles");
			CheckBlockedGetProperty("ShareByEmailEnabled", proxyContext);
			writer.WriteName("ShareByEmailEnabled");
			proxyContext.BeginPerformanceMarker("ShareByEmailEnabled");
			DataConverter.WriteBoolean(writer, val.ShareByEmailEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("ShareByEmailEnabled");
			CheckBlockedGetProperty("ShowExternalSharingWarning", proxyContext);
			writer.WriteName("ShowExternalSharingWarning");
			proxyContext.BeginPerformanceMarker("ShowExternalSharingWarning");
			DataConverter.WriteBoolean(writer, val.ShowExternalSharingWarning, proxyContext);
			proxyContext.EndPerformanceMarker("ShowExternalSharingWarning");
			CheckBlockedGetProperty("SimplifiedRoles", proxyContext);
			writer.WriteName("SimplifiedRoles");
			proxyContext.BeginPerformanceMarker("SimplifiedRoles");
			DataConverter.WriteDictionary(writer, val.SimplifiedRoles, proxyContext);
			proxyContext.EndPerformanceMarker("SimplifiedRoles");
			CheckBlockedGetProperty("SupportsAclPropagation", proxyContext);
			writer.WriteName("SupportsAclPropagation");
			proxyContext.BeginPerformanceMarker("SupportsAclPropagation");
			DataConverter.WriteBoolean(writer, val.SupportsAclPropagation, proxyContext);
			proxyContext.EndPerformanceMarker("SupportsAclPropagation");
			CheckBlockedGetProperty("WebUrl", proxyContext);
			writer.WriteName("WebUrl");
			proxyContext.BeginPerformanceMarker("WebUrl");
			DataConverter.WriteString(writer, val.WebUrl, proxyContext);
			proxyContext.EndPerformanceMarker("WebUrl");
		}
	}

	protected override bool IsMethodBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsMethodBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsMethodBlocked(name, proxyContext);
	}

	protected override bool IsGetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsGetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsGetPropertyBlocked(name, proxyContext);
	}

	protected override bool IsSetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsSetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsSetPropertyBlocked(name, proxyContext);
	}

	protected override IEnumerable<PropertyInformation> GetProperties(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (PropertyInformation property in base.GetProperties(proxyContext))
		{
			yield return property;
		}
		yield return new PropertyInformation
		{
			Name = "AccessRequestMode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AccessRequestMode",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BlockPeoplePickerAndSharing",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "BlockPeoplePickerAndSharing",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanCurrentUserManageOrganizationReadonlyLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanCurrentUserManageOrganizationReadonlyLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanCurrentUserManageOrganizationReadWriteLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanCurrentUserManageOrganizationReadWriteLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanCurrentUserManageReadonlyLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanCurrentUserManageReadonlyLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanCurrentUserManageReadWriteLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanCurrentUserManageReadWriteLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanCurrentUserRetrieveOrganizationReadonlyLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanCurrentUserRetrieveOrganizationReadonlyLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanCurrentUserRetrieveOrganizationReadWriteLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanCurrentUserRetrieveOrganizationReadWriteLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanCurrentUserRetrieveReadonlyLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanCurrentUserRetrieveReadonlyLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanCurrentUserRetrieveReadWriteLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanCurrentUserRetrieveReadWriteLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanCurrentUserShareExternally",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanCurrentUserShareExternally",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanCurrentUserShareInternally",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanCurrentUserShareInternally",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanSendEmail",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanSendEmail",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanSendLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanSendLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanShareFolder",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanShareFolder",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultShareLinkPermission",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Role),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(Role)0,
			OriginalName = "DefaultShareLinkPermission",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultShareLinkType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharingLinkKind),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SharingLinkKind)0,
			OriginalName = "DefaultShareLinkType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GroupsList",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(IDictionary<string, string>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GroupsList",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HasEditRole",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HasEditRole",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HasReadRole",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HasReadRole",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "InheritingWebLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "InheritingWebLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsGuestUser",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsGuestUser",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsPictureLibrary",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsPictureLibrary",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsUserSiteAdmin",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsUserSiteAdmin",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ItemId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ItemId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ItemName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ItemName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ItemUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ItemUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ListId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ObjectSharingInformation",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPObjectSharingInformation),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ObjectSharingInformation",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PermissionsOnlyMode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "PermissionsOnlyMode",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RequiredAnonymousLinkExpirationInDays",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "RequiredAnonymousLinkExpirationInDays",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Roles",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(IDictionary<string, string>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Roles",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ShareByEmailEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ShareByEmailEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SharePointSettings",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharePointSharingSettings),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SharePointSettings",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SharingPermissions",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPSharingPermissionInformationCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SharingPermissions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ShowExternalSharingWarning",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ShowExternalSharingWarning",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SimplifiedRoles",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(IDictionary<string, string>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SimplifiedRoles",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SupportsAclPropagation",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "SupportsAclPropagation",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WebUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WebUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
