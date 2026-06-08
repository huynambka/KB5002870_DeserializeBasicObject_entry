using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SharePointSharingSettings), TargetTypeId = "{07dbebdf-94bc-4a22-843a-323551f64fab}")]
internal class SharePointSharingSettingsServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[16]
	{
		"AddToGroupModeName", "GroupNameLines", "GroupRoleDefinitionNamesLines", "IsMobileView", "PanelGivePermissionsVisible", "PanelShowHideMoreOptionsVisible", "PanelSimplifiedRoleSelectorVisible", "RequiredScriptFileLinks", "RoleDefinitionNameLines", "SelectedGroup",
		"SharedWithEnabled", "SharingCssLink", "TabbedDialogEnabled", "TabToShow", "txtEmailSubjectText", "UserDisplayUrl"
	};

	private static string[] s_refProperties = new string[1] { "PickerProperties" };

	private static Guid s_targetTypeId = new Guid("{07dbebdf-94bc-4a22-843a-323551f64fab}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SharePointSharingSettings);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.SharePointSharingSettings";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SharePointSharingSettings val = (SharePointSharingSettings)((target is SharePointSharingSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AddToGroupModeName":
			CheckBlockedGetProperty("AddToGroupModeName", proxyContext);
			return val.AddToGroupModeName;
		case "GroupNameLines":
			CheckBlockedGetProperty("GroupNameLines", proxyContext);
			return val.GroupNameLines;
		case "GroupRoleDefinitionNamesLines":
			CheckBlockedGetProperty("GroupRoleDefinitionNamesLines", proxyContext);
			return val.GroupRoleDefinitionNamesLines;
		case "IsMobileView":
			CheckBlockedGetProperty("IsMobileView", proxyContext);
			return val.IsMobileView;
		case "PanelGivePermissionsVisible":
			CheckBlockedGetProperty("PanelGivePermissionsVisible", proxyContext);
			return val.PanelGivePermissionsVisible;
		case "PanelShowHideMoreOptionsVisible":
			CheckBlockedGetProperty("PanelShowHideMoreOptionsVisible", proxyContext);
			return val.PanelShowHideMoreOptionsVisible;
		case "PanelSimplifiedRoleSelectorVisible":
			CheckBlockedGetProperty("PanelSimplifiedRoleSelectorVisible", proxyContext);
			return val.PanelSimplifiedRoleSelectorVisible;
		case "PickerProperties":
			CheckBlockedGetProperty("PickerProperties", proxyContext);
			return val.PickerProperties;
		case "RequiredScriptFileLinks":
			CheckBlockedGetProperty("RequiredScriptFileLinks", proxyContext);
			return val.RequiredScriptFileLinks;
		case "RoleDefinitionNameLines":
			CheckBlockedGetProperty("RoleDefinitionNameLines", proxyContext);
			return val.RoleDefinitionNameLines;
		case "SelectedGroup":
			CheckBlockedGetProperty("SelectedGroup", proxyContext);
			return val.SelectedGroup;
		case "SharedWithEnabled":
			CheckBlockedGetProperty("SharedWithEnabled", proxyContext);
			return val.SharedWithEnabled;
		case "SharingCssLink":
			CheckBlockedGetProperty("SharingCssLink", proxyContext);
			return val.SharingCssLink;
		case "TabbedDialogEnabled":
			CheckBlockedGetProperty("TabbedDialogEnabled", proxyContext);
			return val.TabbedDialogEnabled;
		case "TabToShow":
			CheckBlockedGetProperty("TabToShow", proxyContext);
			return val.TabToShow;
		case "txtEmailSubjectText":
			CheckBlockedGetProperty("txtEmailSubjectText", proxyContext);
			return val.txtEmailSubjectText;
		case "UserDisplayUrl":
			CheckBlockedGetProperty("UserDisplayUrl", proxyContext);
			return val.UserDisplayUrl;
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
		bool flag = false;
		SharePointSharingSettings val = (SharePointSharingSettings)((target is SharePointSharingSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AddToGroupModeName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AddToGroupModeName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AddToGroupModeName, proxyContext);
			break;
		case "GroupNameLines":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GroupNameLines", proxyContext);
			flag = true;
			DataConverter.WriteAsJsonArray(writer, val.GroupNameLines, proxyContext);
			break;
		case "GroupRoleDefinitionNamesLines":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GroupRoleDefinitionNamesLines", proxyContext);
			flag = true;
			DataConverter.WriteAsJsonArray(writer, val.GroupRoleDefinitionNamesLines, proxyContext);
			break;
		case "IsMobileView":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsMobileView", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsMobileView, proxyContext);
			break;
		case "PanelGivePermissionsVisible":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PanelGivePermissionsVisible", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.PanelGivePermissionsVisible, proxyContext);
			break;
		case "PanelShowHideMoreOptionsVisible":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PanelShowHideMoreOptionsVisible", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.PanelShowHideMoreOptionsVisible, proxyContext);
			break;
		case "PanelSimplifiedRoleSelectorVisible":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PanelSimplifiedRoleSelectorVisible", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.PanelSimplifiedRoleSelectorVisible, proxyContext);
			break;
		case "PickerProperties":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PickerProperties", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.PickerProperties, field.ObjectQuery, proxyContext);
			break;
		case "RequiredScriptFileLinks":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RequiredScriptFileLinks", proxyContext);
			flag = true;
			DataConverter.WriteAsJsonArray(writer, val.RequiredScriptFileLinks, proxyContext);
			break;
		case "RoleDefinitionNameLines":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RoleDefinitionNameLines", proxyContext);
			flag = true;
			DataConverter.WriteAsJsonArray(writer, val.RoleDefinitionNameLines, proxyContext);
			break;
		case "SelectedGroup":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SelectedGroup", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.SelectedGroup, proxyContext);
			break;
		case "SharedWithEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SharedWithEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.SharedWithEnabled, proxyContext);
			break;
		case "SharingCssLink":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SharingCssLink", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.SharingCssLink, proxyContext);
			break;
		case "TabbedDialogEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TabbedDialogEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.TabbedDialogEnabled, proxyContext);
			break;
		case "TabToShow":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TabToShow", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.TabToShow, proxyContext);
			break;
		case "txtEmailSubjectText":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("txtEmailSubjectText", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.txtEmailSubjectText, proxyContext);
			break;
		case "UserDisplayUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UserDisplayUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.UserDisplayUrl, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SharePointSharingSettings val = (SharePointSharingSettings)((target is SharePointSharingSettings) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AddToGroupModeName", proxyContext);
			writer.WriteName("AddToGroupModeName");
			proxyContext.BeginPerformanceMarker("AddToGroupModeName");
			DataConverter.WriteString(writer, val.AddToGroupModeName, proxyContext);
			proxyContext.EndPerformanceMarker("AddToGroupModeName");
			CheckBlockedGetProperty("GroupNameLines", proxyContext);
			writer.WriteName("GroupNameLines");
			proxyContext.BeginPerformanceMarker("GroupNameLines");
			DataConverter.WriteAsJsonArray(writer, val.GroupNameLines, proxyContext);
			proxyContext.EndPerformanceMarker("GroupNameLines");
			CheckBlockedGetProperty("GroupRoleDefinitionNamesLines", proxyContext);
			writer.WriteName("GroupRoleDefinitionNamesLines");
			proxyContext.BeginPerformanceMarker("GroupRoleDefinitionNamesLines");
			DataConverter.WriteAsJsonArray(writer, val.GroupRoleDefinitionNamesLines, proxyContext);
			proxyContext.EndPerformanceMarker("GroupRoleDefinitionNamesLines");
			CheckBlockedGetProperty("IsMobileView", proxyContext);
			writer.WriteName("IsMobileView");
			proxyContext.BeginPerformanceMarker("IsMobileView");
			DataConverter.WriteBoolean(writer, val.IsMobileView, proxyContext);
			proxyContext.EndPerformanceMarker("IsMobileView");
			CheckBlockedGetProperty("PanelGivePermissionsVisible", proxyContext);
			writer.WriteName("PanelGivePermissionsVisible");
			proxyContext.BeginPerformanceMarker("PanelGivePermissionsVisible");
			DataConverter.WriteBoolean(writer, val.PanelGivePermissionsVisible, proxyContext);
			proxyContext.EndPerformanceMarker("PanelGivePermissionsVisible");
			CheckBlockedGetProperty("PanelShowHideMoreOptionsVisible", proxyContext);
			writer.WriteName("PanelShowHideMoreOptionsVisible");
			proxyContext.BeginPerformanceMarker("PanelShowHideMoreOptionsVisible");
			DataConverter.WriteBoolean(writer, val.PanelShowHideMoreOptionsVisible, proxyContext);
			proxyContext.EndPerformanceMarker("PanelShowHideMoreOptionsVisible");
			CheckBlockedGetProperty("PanelSimplifiedRoleSelectorVisible", proxyContext);
			writer.WriteName("PanelSimplifiedRoleSelectorVisible");
			proxyContext.BeginPerformanceMarker("PanelSimplifiedRoleSelectorVisible");
			DataConverter.WriteBoolean(writer, val.PanelSimplifiedRoleSelectorVisible, proxyContext);
			proxyContext.EndPerformanceMarker("PanelSimplifiedRoleSelectorVisible");
			CheckBlockedGetProperty("RequiredScriptFileLinks", proxyContext);
			writer.WriteName("RequiredScriptFileLinks");
			proxyContext.BeginPerformanceMarker("RequiredScriptFileLinks");
			DataConverter.WriteAsJsonArray(writer, val.RequiredScriptFileLinks, proxyContext);
			proxyContext.EndPerformanceMarker("RequiredScriptFileLinks");
			CheckBlockedGetProperty("RoleDefinitionNameLines", proxyContext);
			writer.WriteName("RoleDefinitionNameLines");
			proxyContext.BeginPerformanceMarker("RoleDefinitionNameLines");
			DataConverter.WriteAsJsonArray(writer, val.RoleDefinitionNameLines, proxyContext);
			proxyContext.EndPerformanceMarker("RoleDefinitionNameLines");
			CheckBlockedGetProperty("SelectedGroup", proxyContext);
			writer.WriteName("SelectedGroup");
			proxyContext.BeginPerformanceMarker("SelectedGroup");
			DataConverter.WriteString(writer, val.SelectedGroup, proxyContext);
			proxyContext.EndPerformanceMarker("SelectedGroup");
			CheckBlockedGetProperty("SharedWithEnabled", proxyContext);
			writer.WriteName("SharedWithEnabled");
			proxyContext.BeginPerformanceMarker("SharedWithEnabled");
			DataConverter.WriteBoolean(writer, val.SharedWithEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("SharedWithEnabled");
			CheckBlockedGetProperty("SharingCssLink", proxyContext);
			writer.WriteName("SharingCssLink");
			proxyContext.BeginPerformanceMarker("SharingCssLink");
			DataConverter.WriteString(writer, val.SharingCssLink, proxyContext);
			proxyContext.EndPerformanceMarker("SharingCssLink");
			CheckBlockedGetProperty("TabbedDialogEnabled", proxyContext);
			writer.WriteName("TabbedDialogEnabled");
			proxyContext.BeginPerformanceMarker("TabbedDialogEnabled");
			DataConverter.WriteBoolean(writer, val.TabbedDialogEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("TabbedDialogEnabled");
			CheckBlockedGetProperty("TabToShow", proxyContext);
			writer.WriteName("TabToShow");
			proxyContext.BeginPerformanceMarker("TabToShow");
			DataConverter.WriteInt32(writer, val.TabToShow, proxyContext);
			proxyContext.EndPerformanceMarker("TabToShow");
			CheckBlockedGetProperty("txtEmailSubjectText", proxyContext);
			writer.WriteName("txtEmailSubjectText");
			proxyContext.BeginPerformanceMarker("txtEmailSubjectText");
			DataConverter.WriteString(writer, val.txtEmailSubjectText, proxyContext);
			proxyContext.EndPerformanceMarker("txtEmailSubjectText");
			CheckBlockedGetProperty("UserDisplayUrl", proxyContext);
			writer.WriteName("UserDisplayUrl");
			proxyContext.BeginPerformanceMarker("UserDisplayUrl");
			DataConverter.WriteString(writer, val.UserDisplayUrl, proxyContext);
			proxyContext.EndPerformanceMarker("UserDisplayUrl");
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
			Name = "AddToGroupModeName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AddToGroupModeName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GroupNameLines",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(IEnumerable<string>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GroupNameLines",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GroupRoleDefinitionNamesLines",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(IEnumerable<string>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GroupRoleDefinitionNamesLines",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsMobileView",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsMobileView",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PanelGivePermissionsVisible",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "PanelGivePermissionsVisible",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PanelShowHideMoreOptionsVisible",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "PanelShowHideMoreOptionsVisible",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PanelSimplifiedRoleSelectorVisible",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "PanelSimplifiedRoleSelectorVisible",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PickerProperties",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PickerSettings),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PickerProperties",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RequiredScriptFileLinks",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(IEnumerable<string>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RequiredScriptFileLinks",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RoleDefinitionNameLines",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(IEnumerable<string>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RoleDefinitionNameLines",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SelectedGroup",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SelectedGroup",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SharedWithEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "SharedWithEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SharingCssLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SharingCssLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TabbedDialogEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "TabbedDialogEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TabToShow",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "TabToShow",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "txtEmailSubjectText",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "txtEmailSubjectText",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UserDisplayUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "UserDisplayUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
