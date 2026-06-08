using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPEffectiveInformationRightsManagementSettings), TargetTypeId = "{7763bd9a-b98e-491d-82a8-252cbf76c64e}")]
internal class SPEffectiveInformationRightsManagementSettingsServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[17]
	{
		"AllowPrint", "AllowScript", "AllowWriteCopy", "DisableDocumentBrowserView", "DocumentAccessExpireDays", "DocumentLibraryProtectionExpireDate", "EnableDocumentAccessExpire", "EnableDocumentBrowserPublishingView", "EnableGroupProtection", "EnableLicenseCacheExpire",
		"GroupName", "IrmEnabled", "LicenseCacheExpireDays", "PolicyDescription", "PolicyTitle", "SettingSource", "TemplateId"
	};

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{7763bd9a-b98e-491d-82a8-252cbf76c64e}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPEffectiveInformationRightsManagementSettings);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.EffectiveInformationRightsManagementSettings";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPEffectiveInformationRightsManagementSettings val = (SPEffectiveInformationRightsManagementSettings)((target is SPEffectiveInformationRightsManagementSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AllowPrint":
			CheckBlockedGetProperty("AllowPrint", proxyContext);
			return val.AllowPrint;
		case "AllowScript":
			CheckBlockedGetProperty("AllowScript", proxyContext);
			return val.AllowScript;
		case "AllowWriteCopy":
			CheckBlockedGetProperty("AllowWriteCopy", proxyContext);
			return val.AllowWriteCopy;
		case "DisableDocumentBrowserView":
			CheckBlockedGetProperty("DisableDocumentBrowserView", proxyContext);
			return val.DisableDocumentBrowserView;
		case "DocumentAccessExpireDays":
			CheckBlockedGetProperty("DocumentAccessExpireDays", proxyContext);
			return val.DocumentAccessExpireDays;
		case "DocumentLibraryProtectionExpireDate":
			CheckBlockedGetProperty("DocumentLibraryProtectionExpireDate", proxyContext);
			return val.DocumentLibraryProtectionExpireDate;
		case "EnableDocumentAccessExpire":
			CheckBlockedGetProperty("EnableDocumentAccessExpire", proxyContext);
			return val.EnableDocumentAccessExpire;
		case "EnableDocumentBrowserPublishingView":
			CheckBlockedGetProperty("EnableDocumentBrowserPublishingView", proxyContext);
			return val.EnableDocumentBrowserPublishingView;
		case "EnableGroupProtection":
			CheckBlockedGetProperty("EnableGroupProtection", proxyContext);
			return val.EnableGroupProtection;
		case "EnableLicenseCacheExpire":
			CheckBlockedGetProperty("EnableLicenseCacheExpire", proxyContext);
			return val.EnableLicenseCacheExpire;
		case "GroupName":
			CheckBlockedGetProperty("GroupName", proxyContext);
			return val.GroupName;
		case "IrmEnabled":
			CheckBlockedGetProperty("IrmEnabled", proxyContext);
			return val.IrmEnabled;
		case "LicenseCacheExpireDays":
			CheckBlockedGetProperty("LicenseCacheExpireDays", proxyContext);
			return val.LicenseCacheExpireDays;
		case "PolicyDescription":
			CheckBlockedGetProperty("PolicyDescription", proxyContext);
			return val.PolicyDescription;
		case "PolicyTitle":
			CheckBlockedGetProperty("PolicyTitle", proxyContext);
			return val.PolicyTitle;
		case "SettingSource":
			CheckBlockedGetProperty("SettingSource", proxyContext);
			return val.SettingSource;
		case "TemplateId":
			CheckBlockedGetProperty("TemplateId", proxyContext);
			return val.TemplateId;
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
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPEffectiveInformationRightsManagementSettings val = (SPEffectiveInformationRightsManagementSettings)((target is SPEffectiveInformationRightsManagementSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AllowPrint":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowPrint", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowPrint, proxyContext);
			break;
		case "AllowScript":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowScript", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowScript, proxyContext);
			break;
		case "AllowWriteCopy":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowWriteCopy", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowWriteCopy, proxyContext);
			break;
		case "DisableDocumentBrowserView":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DisableDocumentBrowserView", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.DisableDocumentBrowserView, proxyContext);
			break;
		case "DocumentAccessExpireDays":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DocumentAccessExpireDays", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.DocumentAccessExpireDays, proxyContext);
			break;
		case "DocumentLibraryProtectionExpireDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DocumentLibraryProtectionExpireDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.DocumentLibraryProtectionExpireDate, proxyContext);
			break;
		case "EnableDocumentAccessExpire":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EnableDocumentAccessExpire", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.EnableDocumentAccessExpire, proxyContext);
			break;
		case "EnableDocumentBrowserPublishingView":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EnableDocumentBrowserPublishingView", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.EnableDocumentBrowserPublishingView, proxyContext);
			break;
		case "EnableGroupProtection":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EnableGroupProtection", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.EnableGroupProtection, proxyContext);
			break;
		case "EnableLicenseCacheExpire":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EnableLicenseCacheExpire", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.EnableLicenseCacheExpire, proxyContext);
			break;
		case "GroupName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GroupName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.GroupName, proxyContext);
			break;
		case "IrmEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IrmEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IrmEnabled, proxyContext);
			break;
		case "LicenseCacheExpireDays":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LicenseCacheExpireDays", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.LicenseCacheExpireDays, proxyContext);
			break;
		case "PolicyDescription":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PolicyDescription", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.PolicyDescription, proxyContext);
			break;
		case "PolicyTitle":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PolicyTitle", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.PolicyTitle, proxyContext);
			break;
		case "SettingSource":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SettingSource", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPEffectiveInformationRightsManagementSettingsSource>(writer, val.SettingSource, proxyContext);
			break;
		case "TemplateId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TemplateId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.TemplateId, proxyContext);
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
		SPEffectiveInformationRightsManagementSettings val = (SPEffectiveInformationRightsManagementSettings)((target is SPEffectiveInformationRightsManagementSettings) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AllowPrint", proxyContext);
			writer.WriteName("AllowPrint");
			proxyContext.BeginPerformanceMarker("AllowPrint");
			DataConverter.WriteBoolean(writer, val.AllowPrint, proxyContext);
			proxyContext.EndPerformanceMarker("AllowPrint");
			CheckBlockedGetProperty("AllowScript", proxyContext);
			writer.WriteName("AllowScript");
			proxyContext.BeginPerformanceMarker("AllowScript");
			DataConverter.WriteBoolean(writer, val.AllowScript, proxyContext);
			proxyContext.EndPerformanceMarker("AllowScript");
			CheckBlockedGetProperty("AllowWriteCopy", proxyContext);
			writer.WriteName("AllowWriteCopy");
			proxyContext.BeginPerformanceMarker("AllowWriteCopy");
			DataConverter.WriteBoolean(writer, val.AllowWriteCopy, proxyContext);
			proxyContext.EndPerformanceMarker("AllowWriteCopy");
			CheckBlockedGetProperty("DisableDocumentBrowserView", proxyContext);
			writer.WriteName("DisableDocumentBrowserView");
			proxyContext.BeginPerformanceMarker("DisableDocumentBrowserView");
			DataConverter.WriteBoolean(writer, val.DisableDocumentBrowserView, proxyContext);
			proxyContext.EndPerformanceMarker("DisableDocumentBrowserView");
			CheckBlockedGetProperty("DocumentAccessExpireDays", proxyContext);
			writer.WriteName("DocumentAccessExpireDays");
			proxyContext.BeginPerformanceMarker("DocumentAccessExpireDays");
			DataConverter.WriteInt32(writer, val.DocumentAccessExpireDays, proxyContext);
			proxyContext.EndPerformanceMarker("DocumentAccessExpireDays");
			CheckBlockedGetProperty("DocumentLibraryProtectionExpireDate", proxyContext);
			writer.WriteName("DocumentLibraryProtectionExpireDate");
			proxyContext.BeginPerformanceMarker("DocumentLibraryProtectionExpireDate");
			DataConverter.WriteDateTime(writer, val.DocumentLibraryProtectionExpireDate, proxyContext);
			proxyContext.EndPerformanceMarker("DocumentLibraryProtectionExpireDate");
			CheckBlockedGetProperty("EnableDocumentAccessExpire", proxyContext);
			writer.WriteName("EnableDocumentAccessExpire");
			proxyContext.BeginPerformanceMarker("EnableDocumentAccessExpire");
			DataConverter.WriteBoolean(writer, val.EnableDocumentAccessExpire, proxyContext);
			proxyContext.EndPerformanceMarker("EnableDocumentAccessExpire");
			CheckBlockedGetProperty("EnableDocumentBrowserPublishingView", proxyContext);
			writer.WriteName("EnableDocumentBrowserPublishingView");
			proxyContext.BeginPerformanceMarker("EnableDocumentBrowserPublishingView");
			DataConverter.WriteBoolean(writer, val.EnableDocumentBrowserPublishingView, proxyContext);
			proxyContext.EndPerformanceMarker("EnableDocumentBrowserPublishingView");
			CheckBlockedGetProperty("EnableGroupProtection", proxyContext);
			writer.WriteName("EnableGroupProtection");
			proxyContext.BeginPerformanceMarker("EnableGroupProtection");
			DataConverter.WriteBoolean(writer, val.EnableGroupProtection, proxyContext);
			proxyContext.EndPerformanceMarker("EnableGroupProtection");
			CheckBlockedGetProperty("EnableLicenseCacheExpire", proxyContext);
			writer.WriteName("EnableLicenseCacheExpire");
			proxyContext.BeginPerformanceMarker("EnableLicenseCacheExpire");
			DataConverter.WriteBoolean(writer, val.EnableLicenseCacheExpire, proxyContext);
			proxyContext.EndPerformanceMarker("EnableLicenseCacheExpire");
			CheckBlockedGetProperty("GroupName", proxyContext);
			writer.WriteName("GroupName");
			proxyContext.BeginPerformanceMarker("GroupName");
			DataConverter.WriteString(writer, val.GroupName, proxyContext);
			proxyContext.EndPerformanceMarker("GroupName");
			CheckBlockedGetProperty("IrmEnabled", proxyContext);
			writer.WriteName("IrmEnabled");
			proxyContext.BeginPerformanceMarker("IrmEnabled");
			DataConverter.WriteBoolean(writer, val.IrmEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("IrmEnabled");
			CheckBlockedGetProperty("LicenseCacheExpireDays", proxyContext);
			writer.WriteName("LicenseCacheExpireDays");
			proxyContext.BeginPerformanceMarker("LicenseCacheExpireDays");
			DataConverter.WriteInt32(writer, val.LicenseCacheExpireDays, proxyContext);
			proxyContext.EndPerformanceMarker("LicenseCacheExpireDays");
			CheckBlockedGetProperty("PolicyDescription", proxyContext);
			writer.WriteName("PolicyDescription");
			proxyContext.BeginPerformanceMarker("PolicyDescription");
			DataConverter.WriteString(writer, val.PolicyDescription, proxyContext);
			proxyContext.EndPerformanceMarker("PolicyDescription");
			CheckBlockedGetProperty("PolicyTitle", proxyContext);
			writer.WriteName("PolicyTitle");
			proxyContext.BeginPerformanceMarker("PolicyTitle");
			DataConverter.WriteString(writer, val.PolicyTitle, proxyContext);
			proxyContext.EndPerformanceMarker("PolicyTitle");
			CheckBlockedGetProperty("SettingSource", proxyContext);
			writer.WriteName("SettingSource");
			proxyContext.BeginPerformanceMarker("SettingSource");
			DataConverter.WriteEnum<SPEffectiveInformationRightsManagementSettingsSource>(writer, val.SettingSource, proxyContext);
			proxyContext.EndPerformanceMarker("SettingSource");
			CheckBlockedGetProperty("TemplateId", proxyContext);
			writer.WriteName("TemplateId");
			proxyContext.BeginPerformanceMarker("TemplateId");
			DataConverter.WriteString(writer, val.TemplateId, proxyContext);
			proxyContext.EndPerformanceMarker("TemplateId");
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
			Name = "AllowPrint",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowPrint",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowScript",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowScript",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowWriteCopy",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowWriteCopy",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DisableDocumentBrowserView",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "DisableDocumentBrowserView",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DocumentAccessExpireDays",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "DocumentAccessExpireDays",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DocumentLibraryProtectionExpireDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "DocumentLibraryProtectionExpireDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnableDocumentAccessExpire",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "EnableDocumentAccessExpire",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnableDocumentBrowserPublishingView",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "EnableDocumentBrowserPublishingView",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnableGroupProtection",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "EnableGroupProtection",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnableLicenseCacheExpire",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "EnableLicenseCacheExpire",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GroupName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GroupName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IrmEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IrmEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LicenseCacheExpireDays",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "LicenseCacheExpireDays",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PolicyDescription",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PolicyDescription",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PolicyTitle",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PolicyTitle",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SettingSource",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPEffectiveInformationRightsManagementSettingsSource),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPEffectiveInformationRightsManagementSettingsSource)0,
			OriginalName = "SettingSource",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TemplateId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TemplateId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
