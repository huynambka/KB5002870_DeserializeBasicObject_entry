using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPListTemplate), TargetTypeId = "{d772ecd1-daa3-4cb1-9ea1-feea1e383fb2}")]
internal class SPListTemplateServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[12]
	{
		"AllowsFolderCreation", "BaseType", "Description", "FeatureId", "Hidden", "ImageUrl", "InternalName", "IsCustomTemplate", "Name", "OnQuickLaunch",
		"ListTemplateTypeKind", "Unique"
	};

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{d772ecd1-daa3-4cb1-9ea1-feea1e383fb2}");

	protected override Type TargetType => typeof(SPListTemplate);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.ListTemplate";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static Stream GetGlobalSchemaXml_MethodProxy(SPListTemplate target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetGlobalSchemaXml();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPListTemplate val = (SPListTemplate)((target is SPListTemplate) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetGlobalSchemaXml")
		{
			isVoid = false;
			CheckBlockedMethod("GetGlobalSchemaXml", proxyContext);
			return GetGlobalSchemaXml_MethodProxy(val, xmlargs, proxyContext);
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPListTemplate val = (SPListTemplate)((target is SPListTemplate) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AllowsFolderCreation":
			CheckBlockedGetProperty("AllowsFolderCreation", proxyContext);
			return val.AllowsFolderCreation;
		case "BaseType":
			CheckBlockedGetProperty("BaseType", proxyContext);
			return val.BaseType;
		case "Description":
			CheckBlockedGetProperty("Description", proxyContext);
			return val.Description;
		case "FeatureId":
			CheckBlockedGetProperty("FeatureId", proxyContext);
			return val.FeatureId;
		case "Hidden":
			CheckBlockedGetProperty("Hidden", proxyContext);
			return val.Hidden;
		case "ImageUrl":
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			return val.ImageUrl;
		case "InternalName":
			CheckBlockedGetProperty("InternalName", proxyContext);
			return val.InternalName;
		case "IsCustomTemplate":
			CheckBlockedGetProperty("IsCustomTemplate", proxyContext);
			return val.IsCustomTemplate;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return val.Name;
		case "OnQuickLaunch":
			CheckBlockedGetProperty("OnQuickLaunch", proxyContext);
			return val.OnQuickLaunch;
		case "ListTemplateTypeKind":
			CheckBlockedGetProperty("ListTemplateTypeKind", proxyContext);
			return val.Type_Client;
		case "Unique":
			CheckBlockedGetProperty("Unique", proxyContext);
			return val.Unique;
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
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPListTemplate val = (SPListTemplate)((target is SPListTemplate) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AllowsFolderCreation":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowsFolderCreation", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowsFolderCreation, proxyContext);
			break;
		case "BaseType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaseType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPBaseType>(writer, val.BaseType, proxyContext);
			break;
		case "Description":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Description", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Description, proxyContext);
			break;
		case "FeatureId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FeatureId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.FeatureId, proxyContext);
			break;
		case "Hidden":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Hidden", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Hidden, proxyContext);
			break;
		case "ImageUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ImageUrl, proxyContext);
			break;
		case "InternalName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("InternalName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.InternalName, proxyContext);
			break;
		case "IsCustomTemplate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsCustomTemplate", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsCustomTemplate, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Name, proxyContext);
			break;
		case "OnQuickLaunch":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OnQuickLaunch", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.OnQuickLaunch, proxyContext);
			break;
		case "ListTemplateTypeKind":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListTemplateTypeKind", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.Type_Client, proxyContext);
			break;
		case "Unique":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Unique", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Unique, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		SPListTemplate val = (SPListTemplate)((target is SPListTemplate) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AllowsFolderCreation", proxyContext);
			writer.WriteName("AllowsFolderCreation");
			proxyContext.BeginPerformanceMarker("AllowsFolderCreation");
			DataConverter.WriteBoolean(writer, val.AllowsFolderCreation, proxyContext);
			proxyContext.EndPerformanceMarker("AllowsFolderCreation");
			CheckBlockedGetProperty("BaseType", proxyContext);
			writer.WriteName("BaseType");
			proxyContext.BeginPerformanceMarker("BaseType");
			DataConverter.WriteEnum<SPBaseType>(writer, val.BaseType, proxyContext);
			proxyContext.EndPerformanceMarker("BaseType");
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("FeatureId", proxyContext);
			writer.WriteName("FeatureId");
			proxyContext.BeginPerformanceMarker("FeatureId");
			DataConverter.WriteGuid(writer, val.FeatureId, proxyContext);
			proxyContext.EndPerformanceMarker("FeatureId");
			CheckBlockedGetProperty("Hidden", proxyContext);
			writer.WriteName("Hidden");
			proxyContext.BeginPerformanceMarker("Hidden");
			DataConverter.WriteBoolean(writer, val.Hidden, proxyContext);
			proxyContext.EndPerformanceMarker("Hidden");
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			writer.WriteName("ImageUrl");
			proxyContext.BeginPerformanceMarker("ImageUrl");
			DataConverter.WriteString(writer, val.ImageUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ImageUrl");
			CheckBlockedGetProperty("InternalName", proxyContext);
			writer.WriteName("InternalName");
			proxyContext.BeginPerformanceMarker("InternalName");
			DataConverter.WriteString(writer, val.InternalName, proxyContext);
			proxyContext.EndPerformanceMarker("InternalName");
			CheckBlockedGetProperty("IsCustomTemplate", proxyContext);
			writer.WriteName("IsCustomTemplate");
			proxyContext.BeginPerformanceMarker("IsCustomTemplate");
			DataConverter.WriteBoolean(writer, val.IsCustomTemplate, proxyContext);
			proxyContext.EndPerformanceMarker("IsCustomTemplate");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("OnQuickLaunch", proxyContext);
			writer.WriteName("OnQuickLaunch");
			proxyContext.BeginPerformanceMarker("OnQuickLaunch");
			DataConverter.WriteBoolean(writer, val.OnQuickLaunch, proxyContext);
			proxyContext.EndPerformanceMarker("OnQuickLaunch");
			CheckBlockedGetProperty("ListTemplateTypeKind", proxyContext);
			writer.WriteName("ListTemplateTypeKind");
			proxyContext.BeginPerformanceMarker("ListTemplateTypeKind");
			DataConverter.WriteInt32(writer, val.Type_Client, proxyContext);
			proxyContext.EndPerformanceMarker("ListTemplateTypeKind");
			CheckBlockedGetProperty("Unique", proxyContext);
			writer.WriteName("Unique");
			proxyContext.BeginPerformanceMarker("Unique");
			DataConverter.WriteBoolean(writer, val.Unique, proxyContext);
			proxyContext.EndPerformanceMarker("Unique");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPListTemplate val = (SPListTemplate)((target is SPListTemplate) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + SPObjectFactory.GetCanonicalId(val);
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		SPListTemplate val = (SPListTemplate)((target is SPListTemplate) ? target : null);
		if (val == null)
		{
			return null;
		}
		return SPObjectUrlPath.GetUrlPath(val);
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

	private static Stream GetGlobalSchemaXml_MethodProxy(SPListTemplate target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetGlobalSchemaXml();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPListTemplate val = (SPListTemplate)((target is SPListTemplate) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetGlobalSchemaXml")
		{
			isVoid = false;
			CheckBlockedMethod("GetGlobalSchemaXml", proxyContext);
			return GetGlobalSchemaXml_MethodProxy(val, xmlargs, proxyContext);
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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
			Name = "GetGlobalSchemaXml",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetGlobalSchemaXml",
			WildcardPath = false,
			ReturnType = typeof(Stream),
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
			Name = "AllowsFolderCreation",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowsFolderCreation",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BaseType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPBaseType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPBaseType)0,
			OriginalName = "BaseType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Description",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Description",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FeatureId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "FeatureId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Hidden",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Hidden",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ImageUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ImageUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "InternalName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "InternalName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsCustomTemplate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsCustomTemplate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Name",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Name",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OnQuickLaunch",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "OnQuickLaunch",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListTemplateTypeKind",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Type_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Unique",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Unique",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
