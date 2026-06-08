using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFieldLink), TargetTypeId = "{e2d99203-868f-4211-ac76-f6bca0ff94ee}")]
internal class SPFieldLinkServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[8] { "DisplayName", "FieldInternalName", "Hidden", "Id", "Name", "ReadOnly", "Required", "ShowInDisplayForm" };

	private static string[] s_refProperties = new string[0];

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[3] { "DisplayName", "ReadOnly", "ShowInDisplayForm" };

	private static Guid s_targetTypeId = new Guid("{e2d99203-868f-4211-ac76-f6bca0ff94ee}");

	private static string[] s_keyProperties = new string[1] { "Id" };

	protected override Type TargetType => typeof(SPFieldLink);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.FieldLink";

	protected override string DeleteMethodName => "DeleteObject";

	protected override IEnumerable<string> EntityKeyPropertyNames => s_keyProperties;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void DeleteObject_MethodProxy(SPFieldLink target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldLink val = (SPFieldLink)((target is SPFieldLink) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "DeleteObject")
		{
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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
		SPFieldLink val = (SPFieldLink)((target is SPFieldLink) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "DisplayName":
			CheckBlockedGetProperty("DisplayName", proxyContext);
			return val.DisplayName;
		case "FieldInternalName":
			CheckBlockedGetProperty("FieldInternalName", proxyContext);
			return val.FieldInternalName;
		case "Hidden":
			CheckBlockedGetProperty("Hidden", proxyContext);
			return val.Hidden;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return val.Id;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return val.Name;
		case "ReadOnly":
			CheckBlockedGetProperty("ReadOnly", proxyContext);
			return val.ReadOnly;
		case "Required":
			CheckBlockedGetProperty("Required", proxyContext);
			return val.Required;
		case "ShowInDisplayForm":
			CheckBlockedGetProperty("ShowInDisplayForm", proxyContext);
			return val.ShowInDisplayForm;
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
		SPFieldLink val = (SPFieldLink)((target is SPFieldLink) ? target : null);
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
		case "DisplayName":
			CheckBlockedSetProperty("DisplayName", proxyContext);
			val.DisplayName = DataConverter.ToString(node, proxyContext);
			break;
		case "Hidden":
			CheckBlockedSetProperty("Hidden", proxyContext);
			val.Hidden = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ReadOnly":
			CheckBlockedSetProperty("ReadOnly", proxyContext);
			val.ReadOnly = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Required":
			CheckBlockedSetProperty("Required", proxyContext);
			val.Required = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ShowInDisplayForm":
			CheckBlockedSetProperty("ShowInDisplayForm", proxyContext);
			val.ShowInDisplayForm = DataConverter.ToBoolean(node, proxyContext);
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
		bool flag = false;
		SPFieldLink val = (SPFieldLink)((target is SPFieldLink) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "DisplayName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DisplayName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DisplayName, proxyContext);
			break;
		case "FieldInternalName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FieldInternalName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.FieldInternalName, proxyContext);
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
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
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
		case "ReadOnly":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ReadOnly", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ReadOnly, proxyContext);
			break;
		case "Required":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Required", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Required, proxyContext);
			break;
		case "ShowInDisplayForm":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ShowInDisplayForm", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ShowInDisplayForm, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPFieldLink val = (SPFieldLink)((target is SPFieldLink) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("FieldInternalName", proxyContext);
			writer.WriteName("FieldInternalName");
			proxyContext.BeginPerformanceMarker("FieldInternalName");
			DataConverter.WriteString(writer, val.FieldInternalName, proxyContext);
			proxyContext.EndPerformanceMarker("FieldInternalName");
			CheckBlockedGetProperty("Hidden", proxyContext);
			writer.WriteName("Hidden");
			proxyContext.BeginPerformanceMarker("Hidden");
			DataConverter.WriteBoolean(writer, val.Hidden, proxyContext);
			proxyContext.EndPerformanceMarker("Hidden");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, val.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("Required", proxyContext);
			writer.WriteName("Required");
			proxyContext.BeginPerformanceMarker("Required");
			DataConverter.WriteBoolean(writer, val.Required, proxyContext);
			proxyContext.EndPerformanceMarker("Required");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPFieldLink val = (SPFieldLink)((target is SPFieldLink) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		SPFieldLink val = (SPFieldLink)((target is SPFieldLink) ? target : null);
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

	private static void DeleteObject_MethodProxy(SPFieldLink target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldLink val = (SPFieldLink)((target is SPFieldLink) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "DeleteObject")
		{
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFieldLink val = (SPFieldLink)((target is SPFieldLink) ? target : null);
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
		case "DisplayName":
			CheckBlockedSetProperty("DisplayName", proxyContext);
			val.DisplayName = node.ConvertTo<string>();
			break;
		case "Hidden":
			CheckBlockedSetProperty("Hidden", proxyContext);
			val.Hidden = node.ConvertTo<bool>();
			break;
		case "ReadOnly":
			CheckBlockedSetProperty("ReadOnly", proxyContext);
			val.ReadOnly = node.ConvertTo<bool>();
			break;
		case "Required":
			CheckBlockedSetProperty("Required", proxyContext);
			val.Required = node.ConvertTo<bool>();
			break;
		case "ShowInDisplayForm":
			CheckBlockedSetProperty("ShowInDisplayForm", proxyContext);
			val.ShowInDisplayForm = node.ConvertTo<bool>();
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
			Name = "DeleteObject",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Delete",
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
			Name = "DisplayName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DisplayName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FieldInternalName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FieldInternalName",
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
			ReadOnly = false,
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
			Name = "Id",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "Id",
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
			Name = "ReadOnly",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ReadOnly",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Required",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Required",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ShowInDisplayForm",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ShowInDisplayForm",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
