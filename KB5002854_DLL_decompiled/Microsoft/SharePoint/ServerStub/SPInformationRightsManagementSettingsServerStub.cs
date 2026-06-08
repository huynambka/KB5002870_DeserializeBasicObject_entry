using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPInformationRightsManagementSettings), TargetTypeId = "{dc0556de-b544-4702-b2dc-9886ac31b25f}")]
internal class SPInformationRightsManagementSettingsServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[15]
	{
		"AllowPrint", "AllowScript", "AllowWriteCopy", "DisableDocumentBrowserView", "DocumentAccessExpireDays", "DocumentLibraryProtectionExpireDate", "EnableDocumentAccessExpire", "EnableDocumentBrowserPublishingView", "EnableGroupProtection", "EnableLicenseCacheExpire",
		"GroupName", "LicenseCacheExpireDays", "PolicyDescription", "PolicyTitle", "TemplateId"
	};

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{dc0556de-b544-4702-b2dc-9886ac31b25f}");

	protected override Type TargetType => typeof(SPInformationRightsManagementSettings);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.InformationRightsManagementSettings";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void Reset_MethodProxy(SPInformationRightsManagementSettings target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Reset();
	}

	private static void Update_MethodProxy(SPInformationRightsManagementSettings target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPInformationRightsManagementSettings val = (SPInformationRightsManagementSettings)((target is SPInformationRightsManagementSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Reset":
			isVoid = true;
			CheckBlockedMethod("Reset", proxyContext);
			Reset_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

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
		SPInformationRightsManagementSettings val = (SPInformationRightsManagementSettings)((target is SPInformationRightsManagementSettings) ? target : null);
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
		case "LicenseCacheExpireDays":
			CheckBlockedGetProperty("LicenseCacheExpireDays", proxyContext);
			return val.LicenseCacheExpireDays;
		case "PolicyDescription":
			CheckBlockedGetProperty("PolicyDescription", proxyContext);
			return val.PolicyDescription;
		case "PolicyTitle":
			CheckBlockedGetProperty("PolicyTitle", proxyContext);
			return val.PolicyTitle;
		case "TemplateId":
			CheckBlockedGetProperty("TemplateId", proxyContext);
			return val.TemplateId;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPInformationRightsManagementSettings val = (SPInformationRightsManagementSettings)((target is SPInformationRightsManagementSettings) ? target : null);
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
		case "AllowPrint":
			CheckBlockedSetProperty("AllowPrint", proxyContext);
			val.AllowPrint = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "AllowScript":
			CheckBlockedSetProperty("AllowScript", proxyContext);
			val.AllowScript = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "AllowWriteCopy":
			CheckBlockedSetProperty("AllowWriteCopy", proxyContext);
			val.AllowWriteCopy = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "DisableDocumentBrowserView":
			CheckBlockedSetProperty("DisableDocumentBrowserView", proxyContext);
			val.DisableDocumentBrowserView = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "DocumentAccessExpireDays":
			CheckBlockedSetProperty("DocumentAccessExpireDays", proxyContext);
			val.DocumentAccessExpireDays = DataConverter.ToInt32(node, proxyContext);
			break;
		case "DocumentLibraryProtectionExpireDate":
			CheckBlockedSetProperty("DocumentLibraryProtectionExpireDate", proxyContext);
			val.DocumentLibraryProtectionExpireDate = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "EnableDocumentAccessExpire":
			CheckBlockedSetProperty("EnableDocumentAccessExpire", proxyContext);
			val.EnableDocumentAccessExpire = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "EnableDocumentBrowserPublishingView":
			CheckBlockedSetProperty("EnableDocumentBrowserPublishingView", proxyContext);
			val.EnableDocumentBrowserPublishingView = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "EnableGroupProtection":
			CheckBlockedSetProperty("EnableGroupProtection", proxyContext);
			val.EnableGroupProtection = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "EnableLicenseCacheExpire":
			CheckBlockedSetProperty("EnableLicenseCacheExpire", proxyContext);
			val.EnableLicenseCacheExpire = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "GroupName":
			CheckBlockedSetProperty("GroupName", proxyContext);
			val.GroupName = DataConverter.ToString(node, proxyContext);
			break;
		case "LicenseCacheExpireDays":
			CheckBlockedSetProperty("LicenseCacheExpireDays", proxyContext);
			val.LicenseCacheExpireDays = DataConverter.ToInt32(node, proxyContext);
			break;
		case "PolicyDescription":
			CheckBlockedSetProperty("PolicyDescription", proxyContext);
			val.PolicyDescription = DataConverter.ToString(node, proxyContext);
			break;
		case "PolicyTitle":
			CheckBlockedSetProperty("PolicyTitle", proxyContext);
			val.PolicyTitle = DataConverter.ToString(node, proxyContext);
			break;
		case "TemplateId":
			CheckBlockedSetProperty("TemplateId", proxyContext);
			val.TemplateId = DataConverter.ToString(node, proxyContext);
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

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		bool flag = false;
		SPInformationRightsManagementSettings val = (SPInformationRightsManagementSettings)((target is SPInformationRightsManagementSettings) ? target : null);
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
		SPInformationRightsManagementSettings val = (SPInformationRightsManagementSettings)((target is SPInformationRightsManagementSettings) ? target : null);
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

	private static void Reset_MethodProxy(SPInformationRightsManagementSettings target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Reset();
	}

	private static void Update_MethodProxy(SPInformationRightsManagementSettings target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPInformationRightsManagementSettings val = (SPInformationRightsManagementSettings)((target is SPInformationRightsManagementSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Reset":
			isVoid = true;
			CheckBlockedMethod("Reset", proxyContext);
			Reset_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPInformationRightsManagementSettings val = (SPInformationRightsManagementSettings)((target is SPInformationRightsManagementSettings) ? target : null);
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
		case "AllowPrint":
			CheckBlockedSetProperty("AllowPrint", proxyContext);
			val.AllowPrint = node.ConvertTo<bool>();
			break;
		case "AllowScript":
			CheckBlockedSetProperty("AllowScript", proxyContext);
			val.AllowScript = node.ConvertTo<bool>();
			break;
		case "AllowWriteCopy":
			CheckBlockedSetProperty("AllowWriteCopy", proxyContext);
			val.AllowWriteCopy = node.ConvertTo<bool>();
			break;
		case "DisableDocumentBrowserView":
			CheckBlockedSetProperty("DisableDocumentBrowserView", proxyContext);
			val.DisableDocumentBrowserView = node.ConvertTo<bool>();
			break;
		case "DocumentAccessExpireDays":
			CheckBlockedSetProperty("DocumentAccessExpireDays", proxyContext);
			val.DocumentAccessExpireDays = node.ConvertTo<int>();
			break;
		case "DocumentLibraryProtectionExpireDate":
			CheckBlockedSetProperty("DocumentLibraryProtectionExpireDate", proxyContext);
			val.DocumentLibraryProtectionExpireDate = node.ConvertTo<DateTime>();
			break;
		case "EnableDocumentAccessExpire":
			CheckBlockedSetProperty("EnableDocumentAccessExpire", proxyContext);
			val.EnableDocumentAccessExpire = node.ConvertTo<bool>();
			break;
		case "EnableDocumentBrowserPublishingView":
			CheckBlockedSetProperty("EnableDocumentBrowserPublishingView", proxyContext);
			val.EnableDocumentBrowserPublishingView = node.ConvertTo<bool>();
			break;
		case "EnableGroupProtection":
			CheckBlockedSetProperty("EnableGroupProtection", proxyContext);
			val.EnableGroupProtection = node.ConvertTo<bool>();
			break;
		case "EnableLicenseCacheExpire":
			CheckBlockedSetProperty("EnableLicenseCacheExpire", proxyContext);
			val.EnableLicenseCacheExpire = node.ConvertTo<bool>();
			break;
		case "GroupName":
			CheckBlockedSetProperty("GroupName", proxyContext);
			val.GroupName = node.ConvertTo<string>();
			break;
		case "LicenseCacheExpireDays":
			CheckBlockedSetProperty("LicenseCacheExpireDays", proxyContext);
			val.LicenseCacheExpireDays = node.ConvertTo<int>();
			break;
		case "PolicyDescription":
			CheckBlockedSetProperty("PolicyDescription", proxyContext);
			val.PolicyDescription = node.ConvertTo<string>();
			break;
		case "PolicyTitle":
			CheckBlockedSetProperty("PolicyTitle", proxyContext);
			val.PolicyTitle = node.ConvertTo<string>();
			break;
		case "TemplateId":
			CheckBlockedSetProperty("TemplateId", proxyContext);
			val.TemplateId = node.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
	}

	protected override IEnumerable<MethodInformation> GetMethods(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (MethodInformation method in base.GetMethods(proxyContext))
		{
			yield return method;
		}
		yield return new MethodInformation
		{
			Name = "Reset",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Reset",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "Update",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Update",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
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
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowPrint",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowScript",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowScript",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowWriteCopy",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowWriteCopy",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DisableDocumentBrowserView",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "DisableDocumentBrowserView",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DocumentAccessExpireDays",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "DocumentAccessExpireDays",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DocumentLibraryProtectionExpireDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "DocumentLibraryProtectionExpireDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnableDocumentAccessExpire",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "EnableDocumentAccessExpire",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnableDocumentBrowserPublishingView",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "EnableDocumentBrowserPublishingView",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnableGroupProtection",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "EnableGroupProtection",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnableLicenseCacheExpire",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "EnableLicenseCacheExpire",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GroupName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GroupName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LicenseCacheExpireDays",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "LicenseCacheExpireDays",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PolicyDescription",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PolicyDescription",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PolicyTitle",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PolicyTitle",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TemplateId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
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
