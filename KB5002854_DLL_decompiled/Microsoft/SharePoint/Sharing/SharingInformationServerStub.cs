using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ServerStub(typeof(SharingInformation), TargetTypeId = "{a683ddd7-7930-4dcc-88fe-dc326c5e514e}")]
internal class SharingInformationServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[22]
	{
		"accessRequestSettings", "anonymousLinkExpirationRestrictionDays", "blockPeoplePickerAndSharing", "canAddExternalPrincipal", "canAddInternalPrincipal", "canRequestAccessForGrantAccess", "canSendEmail", "canUseSimplifiedRoles", "currentRole", "defaultLinkKind",
		"defaultShareLinkPermission", "directUrl", "domainRestrictionSettings", "hasUniquePermissions", "microserviceShareUiUrl", "permissionsInformation", "sharedObjectType", "shareUiUrl", "sharingAbilities", "sharingStatus",
		"showExternalSharingWarning", "webUrl"
	};

	private static string[] s_refProperties = new string[1] { "pickerSettings" };

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[3] { "accessRequestSettings", "domainRestrictionSettings", "permissionsInformation" };

	private static Guid s_targetTypeId = new Guid("{a683ddd7-7930-4dcc-88fe-dc326c5e514e}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SharingInformation);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Sharing.SharingInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SharingInformation val = (SharingInformation)((target is SharingInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "accessRequestSettings":
			CheckBlockedGetProperty("accessRequestSettings", proxyContext);
			return val.AccessRequestSettings;
		case "anonymousLinkExpirationRestrictionDays":
			CheckBlockedGetProperty("anonymousLinkExpirationRestrictionDays", proxyContext);
			return val.AnonymousLinkExpirationRestrictionDays;
		case "blockPeoplePickerAndSharing":
			CheckBlockedGetProperty("blockPeoplePickerAndSharing", proxyContext);
			return val.BlockPeoplePickerAndSharing;
		case "canAddExternalPrincipal":
			CheckBlockedGetProperty("canAddExternalPrincipal", proxyContext);
			return val.CanAddExternalPrincipal;
		case "canAddInternalPrincipal":
			CheckBlockedGetProperty("canAddInternalPrincipal", proxyContext);
			return val.CanAddInternalPrincipal;
		case "canRequestAccessForGrantAccess":
			CheckBlockedGetProperty("canRequestAccessForGrantAccess", proxyContext);
			return val.CanRequestAccessForGrantAccess;
		case "canSendEmail":
			CheckBlockedGetProperty("canSendEmail", proxyContext);
			return val.CanSendEmail;
		case "canUseSimplifiedRoles":
			CheckBlockedGetProperty("canUseSimplifiedRoles", proxyContext);
			return val.CanUseSimplifiedRoles;
		case "currentRole":
			CheckBlockedGetProperty("currentRole", proxyContext);
			return val.CurrentRole;
		case "defaultLinkKind":
			CheckBlockedGetProperty("defaultLinkKind", proxyContext);
			return val.DefaultLinkKind;
		case "defaultShareLinkPermission":
			CheckBlockedGetProperty("defaultShareLinkPermission", proxyContext);
			return val.DefaultShareLinkPermission;
		case "directUrl":
			CheckBlockedGetProperty("directUrl", proxyContext);
			return val.DirectUrl;
		case "domainRestrictionSettings":
			CheckBlockedGetProperty("domainRestrictionSettings", proxyContext);
			return val.DomainRestrictionSettings;
		case "hasUniquePermissions":
			CheckBlockedGetProperty("hasUniquePermissions", proxyContext);
			return val.HasUniquePermissions;
		case "microserviceShareUiUrl":
			CheckBlockedGetProperty("microserviceShareUiUrl", proxyContext);
			return val.MicroserviceShareUiUrl;
		case "permissionsInformation":
			CheckBlockedGetProperty("permissionsInformation", proxyContext);
			return val.PermissionsInformation;
		case "pickerSettings":
			CheckBlockedGetProperty("pickerSettings", proxyContext);
			return val.PickerSettings;
		case "sharedObjectType":
			CheckBlockedGetProperty("sharedObjectType", proxyContext);
			return val.SharedObjectType;
		case "shareUiUrl":
			CheckBlockedGetProperty("shareUiUrl", proxyContext);
			return val.ShareUiUrl;
		case "sharingAbilities":
			CheckBlockedGetProperty("sharingAbilities", proxyContext);
			return val.SharingAbilities;
		case "sharingStatus":
			CheckBlockedGetProperty("sharingStatus", proxyContext);
			return val.SharingStatus;
		case "showExternalSharingWarning":
			CheckBlockedGetProperty("showExternalSharingWarning", proxyContext);
			return val.ShowExternalSharingWarning;
		case "webUrl":
			CheckBlockedGetProperty("webUrl", proxyContext);
			return val.WebUrl;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SharingInformation val = (SharingInformation)((target is SharingInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "anonymousLinkExpirationRestrictionDays":
			CheckBlockedSetProperty("anonymousLinkExpirationRestrictionDays", proxyContext);
			val.AnonymousLinkExpirationRestrictionDays = DataConverter.ToInt32(node, proxyContext);
			break;
		case "blockPeoplePickerAndSharing":
			CheckBlockedSetProperty("blockPeoplePickerAndSharing", proxyContext);
			val.BlockPeoplePickerAndSharing = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "canAddExternalPrincipal":
			CheckBlockedSetProperty("canAddExternalPrincipal", proxyContext);
			val.CanAddExternalPrincipal = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "canAddInternalPrincipal":
			CheckBlockedSetProperty("canAddInternalPrincipal", proxyContext);
			val.CanAddInternalPrincipal = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "canRequestAccessForGrantAccess":
			CheckBlockedSetProperty("canRequestAccessForGrantAccess", proxyContext);
			val.CanRequestAccessForGrantAccess = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "canSendEmail":
			CheckBlockedSetProperty("canSendEmail", proxyContext);
			val.CanSendEmail = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "canUseSimplifiedRoles":
			CheckBlockedSetProperty("canUseSimplifiedRoles", proxyContext);
			val.CanUseSimplifiedRoles = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "currentRole":
			CheckBlockedSetProperty("currentRole", proxyContext);
			val.CurrentRole = DataConverter.ToEnum<Role>(node, proxyContext);
			break;
		case "defaultLinkKind":
			CheckBlockedSetProperty("defaultLinkKind", proxyContext);
			val.DefaultLinkKind = DataConverter.ToEnum<SharingLinkKind>(node, proxyContext);
			break;
		case "defaultShareLinkPermission":
			CheckBlockedSetProperty("defaultShareLinkPermission", proxyContext);
			val.DefaultShareLinkPermission = DataConverter.ToEnum<Role>(node, proxyContext);
			break;
		case "directUrl":
			CheckBlockedSetProperty("directUrl", proxyContext);
			val.DirectUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "hasUniquePermissions":
			CheckBlockedSetProperty("hasUniquePermissions", proxyContext);
			val.HasUniquePermissions = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "microserviceShareUiUrl":
			CheckBlockedSetProperty("microserviceShareUiUrl", proxyContext);
			val.MicroserviceShareUiUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "sharedObjectType":
			CheckBlockedSetProperty("sharedObjectType", proxyContext);
			val.SharedObjectType = DataConverter.ToEnum<SPSharedObjectType>(node, proxyContext);
			break;
		case "shareUiUrl":
			CheckBlockedSetProperty("shareUiUrl", proxyContext);
			val.ShareUiUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "sharingAbilities":
			CheckBlockedSetProperty("sharingAbilities", proxyContext);
			val.SharingAbilities = DataConverter.GetObject<SharingAbilities>(node, proxyContext);
			break;
		case "sharingStatus":
			CheckBlockedSetProperty("sharingStatus", proxyContext);
			val.SharingStatus = DataConverter.ToEnum<SharingStatus>(node, proxyContext);
			break;
		case "showExternalSharingWarning":
			CheckBlockedSetProperty("showExternalSharingWarning", proxyContext);
			val.ShowExternalSharingWarning = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "webUrl":
			CheckBlockedSetProperty("webUrl", proxyContext);
			val.WebUrl = DataConverter.ToString(node, proxyContext);
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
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

	protected override bool ExcludeFromDefaultRetrieve(string propName)
	{
		if (Array.IndexOf(s_excludeFromDefaultRetrieveProperties, propName) >= 0)
		{
			return true;
		}
		return base.ExcludeFromDefaultRetrieve(propName);
	}

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0705: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e3: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SharingInformation val = (SharingInformation)((target is SharingInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "accessRequestSettings":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("accessRequestSettings", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<AccessRequestSettings>(writer, val.AccessRequestSettings, proxyContext);
			break;
		case "anonymousLinkExpirationRestrictionDays":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("anonymousLinkExpirationRestrictionDays", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.AnonymousLinkExpirationRestrictionDays, proxyContext);
			break;
		case "blockPeoplePickerAndSharing":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("blockPeoplePickerAndSharing", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.BlockPeoplePickerAndSharing, proxyContext);
			break;
		case "canAddExternalPrincipal":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("canAddExternalPrincipal", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanAddExternalPrincipal, proxyContext);
			break;
		case "canAddInternalPrincipal":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("canAddInternalPrincipal", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanAddInternalPrincipal, proxyContext);
			break;
		case "canRequestAccessForGrantAccess":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("canRequestAccessForGrantAccess", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanRequestAccessForGrantAccess, proxyContext);
			break;
		case "canSendEmail":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("canSendEmail", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanSendEmail, proxyContext);
			break;
		case "canUseSimplifiedRoles":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("canUseSimplifiedRoles", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanUseSimplifiedRoles, proxyContext);
			break;
		case "currentRole":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("currentRole", proxyContext);
			flag = true;
			DataConverter.WriteEnum<Role>(writer, val.CurrentRole, proxyContext);
			break;
		case "defaultLinkKind":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("defaultLinkKind", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SharingLinkKind>(writer, val.DefaultLinkKind, proxyContext);
			break;
		case "defaultShareLinkPermission":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("defaultShareLinkPermission", proxyContext);
			flag = true;
			DataConverter.WriteEnum<Role>(writer, val.DefaultShareLinkPermission, proxyContext);
			break;
		case "directUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("directUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DirectUrl, proxyContext);
			break;
		case "domainRestrictionSettings":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("domainRestrictionSettings", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<DomainRestrictionSettings>(writer, val.DomainRestrictionSettings, proxyContext);
			break;
		case "hasUniquePermissions":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("hasUniquePermissions", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.HasUniquePermissions, proxyContext);
			break;
		case "microserviceShareUiUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("microserviceShareUiUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.MicroserviceShareUiUrl, proxyContext);
			break;
		case "permissionsInformation":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("permissionsInformation", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<PermissionCollection>(writer, val.PermissionsInformation, proxyContext);
			break;
		case "pickerSettings":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("pickerSettings", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.PickerSettings, field.ObjectQuery, proxyContext);
			break;
		case "sharedObjectType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("sharedObjectType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPSharedObjectType>(writer, val.SharedObjectType, proxyContext);
			break;
		case "shareUiUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("shareUiUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ShareUiUrl, proxyContext);
			break;
		case "sharingAbilities":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("sharingAbilities", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SharingAbilities>(writer, val.SharingAbilities, proxyContext);
			break;
		case "sharingStatus":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("sharingStatus", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SharingStatus>(writer, val.SharingStatus, proxyContext);
			break;
		case "showExternalSharingWarning":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("showExternalSharingWarning", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ShowExternalSharingWarning, proxyContext);
			break;
		case "webUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("webUrl", proxyContext);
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
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		SharingInformation val = (SharingInformation)((target is SharingInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("anonymousLinkExpirationRestrictionDays", proxyContext);
			writer.WriteName("anonymousLinkExpirationRestrictionDays");
			proxyContext.BeginPerformanceMarker("anonymousLinkExpirationRestrictionDays");
			DataConverter.WriteInt32(writer, val.AnonymousLinkExpirationRestrictionDays, proxyContext);
			proxyContext.EndPerformanceMarker("anonymousLinkExpirationRestrictionDays");
			CheckBlockedGetProperty("blockPeoplePickerAndSharing", proxyContext);
			writer.WriteName("blockPeoplePickerAndSharing");
			proxyContext.BeginPerformanceMarker("blockPeoplePickerAndSharing");
			DataConverter.WriteBoolean(writer, val.BlockPeoplePickerAndSharing, proxyContext);
			proxyContext.EndPerformanceMarker("blockPeoplePickerAndSharing");
			CheckBlockedGetProperty("canAddExternalPrincipal", proxyContext);
			writer.WriteName("canAddExternalPrincipal");
			proxyContext.BeginPerformanceMarker("canAddExternalPrincipal");
			DataConverter.WriteBoolean(writer, val.CanAddExternalPrincipal, proxyContext);
			proxyContext.EndPerformanceMarker("canAddExternalPrincipal");
			CheckBlockedGetProperty("canAddInternalPrincipal", proxyContext);
			writer.WriteName("canAddInternalPrincipal");
			proxyContext.BeginPerformanceMarker("canAddInternalPrincipal");
			DataConverter.WriteBoolean(writer, val.CanAddInternalPrincipal, proxyContext);
			proxyContext.EndPerformanceMarker("canAddInternalPrincipal");
			CheckBlockedGetProperty("canRequestAccessForGrantAccess", proxyContext);
			writer.WriteName("canRequestAccessForGrantAccess");
			proxyContext.BeginPerformanceMarker("canRequestAccessForGrantAccess");
			DataConverter.WriteBoolean(writer, val.CanRequestAccessForGrantAccess, proxyContext);
			proxyContext.EndPerformanceMarker("canRequestAccessForGrantAccess");
			CheckBlockedGetProperty("canSendEmail", proxyContext);
			writer.WriteName("canSendEmail");
			proxyContext.BeginPerformanceMarker("canSendEmail");
			DataConverter.WriteBoolean(writer, val.CanSendEmail, proxyContext);
			proxyContext.EndPerformanceMarker("canSendEmail");
			CheckBlockedGetProperty("canUseSimplifiedRoles", proxyContext);
			writer.WriteName("canUseSimplifiedRoles");
			proxyContext.BeginPerformanceMarker("canUseSimplifiedRoles");
			DataConverter.WriteBoolean(writer, val.CanUseSimplifiedRoles, proxyContext);
			proxyContext.EndPerformanceMarker("canUseSimplifiedRoles");
			CheckBlockedGetProperty("currentRole", proxyContext);
			writer.WriteName("currentRole");
			proxyContext.BeginPerformanceMarker("currentRole");
			DataConverter.WriteEnum<Role>(writer, val.CurrentRole, proxyContext);
			proxyContext.EndPerformanceMarker("currentRole");
			CheckBlockedGetProperty("defaultLinkKind", proxyContext);
			writer.WriteName("defaultLinkKind");
			proxyContext.BeginPerformanceMarker("defaultLinkKind");
			DataConverter.WriteEnum<SharingLinkKind>(writer, val.DefaultLinkKind, proxyContext);
			proxyContext.EndPerformanceMarker("defaultLinkKind");
			CheckBlockedGetProperty("defaultShareLinkPermission", proxyContext);
			writer.WriteName("defaultShareLinkPermission");
			proxyContext.BeginPerformanceMarker("defaultShareLinkPermission");
			DataConverter.WriteEnum<Role>(writer, val.DefaultShareLinkPermission, proxyContext);
			proxyContext.EndPerformanceMarker("defaultShareLinkPermission");
			CheckBlockedGetProperty("directUrl", proxyContext);
			writer.WriteName("directUrl");
			proxyContext.BeginPerformanceMarker("directUrl");
			DataConverter.WriteString(writer, val.DirectUrl, proxyContext);
			proxyContext.EndPerformanceMarker("directUrl");
			CheckBlockedGetProperty("hasUniquePermissions", proxyContext);
			writer.WriteName("hasUniquePermissions");
			proxyContext.BeginPerformanceMarker("hasUniquePermissions");
			DataConverter.WriteBoolean(writer, val.HasUniquePermissions, proxyContext);
			proxyContext.EndPerformanceMarker("hasUniquePermissions");
			CheckBlockedGetProperty("microserviceShareUiUrl", proxyContext);
			writer.WriteName("microserviceShareUiUrl");
			proxyContext.BeginPerformanceMarker("microserviceShareUiUrl");
			DataConverter.WriteString(writer, val.MicroserviceShareUiUrl, proxyContext);
			proxyContext.EndPerformanceMarker("microserviceShareUiUrl");
			CheckBlockedGetProperty("sharedObjectType", proxyContext);
			writer.WriteName("sharedObjectType");
			proxyContext.BeginPerformanceMarker("sharedObjectType");
			DataConverter.WriteEnum<SPSharedObjectType>(writer, val.SharedObjectType, proxyContext);
			proxyContext.EndPerformanceMarker("sharedObjectType");
			CheckBlockedGetProperty("shareUiUrl", proxyContext);
			writer.WriteName("shareUiUrl");
			proxyContext.BeginPerformanceMarker("shareUiUrl");
			DataConverter.WriteString(writer, val.ShareUiUrl, proxyContext);
			proxyContext.EndPerformanceMarker("shareUiUrl");
			CheckBlockedGetProperty("sharingAbilities", proxyContext);
			writer.WriteName("sharingAbilities");
			proxyContext.BeginPerformanceMarker("sharingAbilities");
			DataConverter.WriteAsJson<SharingAbilities>(writer, val.SharingAbilities, proxyContext);
			proxyContext.EndPerformanceMarker("sharingAbilities");
			CheckBlockedGetProperty("sharingStatus", proxyContext);
			writer.WriteName("sharingStatus");
			proxyContext.BeginPerformanceMarker("sharingStatus");
			DataConverter.WriteEnum<SharingStatus>(writer, val.SharingStatus, proxyContext);
			proxyContext.EndPerformanceMarker("sharingStatus");
			CheckBlockedGetProperty("showExternalSharingWarning", proxyContext);
			writer.WriteName("showExternalSharingWarning");
			proxyContext.BeginPerformanceMarker("showExternalSharingWarning");
			DataConverter.WriteBoolean(writer, val.ShowExternalSharingWarning, proxyContext);
			proxyContext.EndPerformanceMarker("showExternalSharingWarning");
			CheckBlockedGetProperty("webUrl", proxyContext);
			writer.WriteName("webUrl");
			proxyContext.BeginPerformanceMarker("webUrl");
			DataConverter.WriteString(writer, val.WebUrl, proxyContext);
			proxyContext.EndPerformanceMarker("webUrl");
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

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SharingInformation val = (SharingInformation)((target is SharingInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "anonymousLinkExpirationRestrictionDays":
			CheckBlockedSetProperty("anonymousLinkExpirationRestrictionDays", proxyContext);
			val.AnonymousLinkExpirationRestrictionDays = node.ConvertTo<int>();
			break;
		case "blockPeoplePickerAndSharing":
			CheckBlockedSetProperty("blockPeoplePickerAndSharing", proxyContext);
			val.BlockPeoplePickerAndSharing = node.ConvertTo<bool>();
			break;
		case "canAddExternalPrincipal":
			CheckBlockedSetProperty("canAddExternalPrincipal", proxyContext);
			val.CanAddExternalPrincipal = node.ConvertTo<bool>();
			break;
		case "canAddInternalPrincipal":
			CheckBlockedSetProperty("canAddInternalPrincipal", proxyContext);
			val.CanAddInternalPrincipal = node.ConvertTo<bool>();
			break;
		case "canRequestAccessForGrantAccess":
			CheckBlockedSetProperty("canRequestAccessForGrantAccess", proxyContext);
			val.CanRequestAccessForGrantAccess = node.ConvertTo<bool>();
			break;
		case "canSendEmail":
			CheckBlockedSetProperty("canSendEmail", proxyContext);
			val.CanSendEmail = node.ConvertTo<bool>();
			break;
		case "canUseSimplifiedRoles":
			CheckBlockedSetProperty("canUseSimplifiedRoles", proxyContext);
			val.CanUseSimplifiedRoles = node.ConvertTo<bool>();
			break;
		case "currentRole":
			CheckBlockedSetProperty("currentRole", proxyContext);
			val.CurrentRole = node.ConvertTo<Role>();
			break;
		case "defaultLinkKind":
			CheckBlockedSetProperty("defaultLinkKind", proxyContext);
			val.DefaultLinkKind = node.ConvertTo<SharingLinkKind>();
			break;
		case "defaultShareLinkPermission":
			CheckBlockedSetProperty("defaultShareLinkPermission", proxyContext);
			val.DefaultShareLinkPermission = node.ConvertTo<Role>();
			break;
		case "directUrl":
			CheckBlockedSetProperty("directUrl", proxyContext);
			val.DirectUrl = node.ConvertTo<string>();
			break;
		case "hasUniquePermissions":
			CheckBlockedSetProperty("hasUniquePermissions", proxyContext);
			val.HasUniquePermissions = node.ConvertTo<bool>();
			break;
		case "microserviceShareUiUrl":
			CheckBlockedSetProperty("microserviceShareUiUrl", proxyContext);
			val.MicroserviceShareUiUrl = node.ConvertTo<string>();
			break;
		case "sharedObjectType":
			CheckBlockedSetProperty("sharedObjectType", proxyContext);
			val.SharedObjectType = node.ConvertTo<SPSharedObjectType>();
			break;
		case "shareUiUrl":
			CheckBlockedSetProperty("shareUiUrl", proxyContext);
			val.ShareUiUrl = node.ConvertTo<string>();
			break;
		case "sharingAbilities":
			CheckBlockedSetProperty("sharingAbilities", proxyContext);
			val.SharingAbilities = node.ConvertTo<SharingAbilities>();
			break;
		case "sharingStatus":
			CheckBlockedSetProperty("sharingStatus", proxyContext);
			val.SharingStatus = node.ConvertTo<SharingStatus>();
			break;
		case "showExternalSharingWarning":
			CheckBlockedSetProperty("showExternalSharingWarning", proxyContext);
			val.ShowExternalSharingWarning = node.ConvertTo<bool>();
			break;
		case "webUrl":
			CheckBlockedSetProperty("webUrl", proxyContext);
			val.WebUrl = node.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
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
			Name = "accessRequestSettings",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(AccessRequestSettings),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AccessRequestSettings",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "anonymousLinkExpirationRestrictionDays",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "AnonymousLinkExpirationRestrictionDays",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "blockPeoplePickerAndSharing",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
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
			Name = "canAddExternalPrincipal",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanAddExternalPrincipal",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "canAddInternalPrincipal",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanAddInternalPrincipal",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "canRequestAccessForGrantAccess",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanRequestAccessForGrantAccess",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "canSendEmail",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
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
			Name = "canUseSimplifiedRoles",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanUseSimplifiedRoles",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "currentRole",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Role),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(Role)0,
			OriginalName = "CurrentRole",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "defaultLinkKind",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharingLinkKind),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SharingLinkKind)0,
			OriginalName = "DefaultLinkKind",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "defaultShareLinkPermission",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Role),
			ReadOnly = false,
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
			Name = "directUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DirectUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "domainRestrictionSettings",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(DomainRestrictionSettings),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DomainRestrictionSettings",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "hasUniquePermissions",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HasUniquePermissions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "microserviceShareUiUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "MicroserviceShareUiUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "permissionsInformation",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(PermissionCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PermissionsInformation",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "pickerSettings",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(PickerSettings),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PickerSettings",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "sharedObjectType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPSharedObjectType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPSharedObjectType)0,
			OriginalName = "SharedObjectType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "shareUiUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ShareUiUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "sharingAbilities",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharingAbilities),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SharingAbilities",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "sharingStatus",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SharingStatus),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SharingStatus)0,
			OriginalName = "SharingStatus",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "showExternalSharingWarning",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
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
			Name = "webUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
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
