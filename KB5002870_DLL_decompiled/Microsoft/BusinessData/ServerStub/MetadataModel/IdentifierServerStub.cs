using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.ServerStub.MetadataModel;

[ServerStub(typeof(Identifier), TargetTypeId = "{86b6671b-e6e1-4f99-aa9d-d7a3ffbd6c16}")]
internal class IdentifierServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[2] { "IdentifierType", "Name" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{86b6671b-e6e1-4f99-aa9d-d7a3ffbd6c16}");

	protected override Type TargetType => typeof(Identifier);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.BusinessData.EntityIdentifier";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static string GetDefaultDisplayName_MethodProxy(Identifier target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetDefaultDisplayName();
	}

	private static bool ContainsLocalizedDisplayName_MethodProxy(Identifier target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.ContainsLocalizedDisplayName();
	}

	private static string GetLocalizedDisplayName_MethodProxy(Identifier target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetLocalizedDisplayName();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		Identifier val = (Identifier)((target is Identifier) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetDefaultDisplayName":
			isVoid = false;
			CheckBlockedMethod("GetDefaultDisplayName", proxyContext);
			return GetDefaultDisplayName_MethodProxy(val, xmlargs, proxyContext);
		case "ContainsLocalizedDisplayName":
			isVoid = false;
			CheckBlockedMethod("ContainsLocalizedDisplayName", proxyContext);
			return ContainsLocalizedDisplayName_MethodProxy(val, xmlargs, proxyContext);
		case "GetLocalizedDisplayName":
			isVoid = false;
			CheckBlockedMethod("GetLocalizedDisplayName", proxyContext);
			return GetLocalizedDisplayName_MethodProxy(val, xmlargs, proxyContext);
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
		Identifier val = (Identifier)((target is Identifier) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "IdentifierType":
			CheckBlockedGetProperty("IdentifierType", proxyContext);
			return val.IdentifierType;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return val.Name;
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
		Identifier val = (Identifier)((target is Identifier) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "IdentifierType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IdentifierType", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.IdentifierType, proxyContext);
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
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		Identifier val = (Identifier)((target is Identifier) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("IdentifierType", proxyContext);
			writer.WriteName("IdentifierType");
			proxyContext.BeginPerformanceMarker("IdentifierType");
			DataConverter.WriteString(writer, val.IdentifierType, proxyContext);
			proxyContext.EndPerformanceMarker("IdentifierType");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		Identifier val = (Identifier)((target is Identifier) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "4da630b6-36c5-4f55-8e01-5cd40e96104d:" + val.CanonicalId;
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

	private static string GetDefaultDisplayName_MethodProxy(Identifier target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetDefaultDisplayName();
	}

	private static bool ContainsLocalizedDisplayName_MethodProxy(Identifier target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.ContainsLocalizedDisplayName();
	}

	private static string GetLocalizedDisplayName_MethodProxy(Identifier target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetLocalizedDisplayName();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		Identifier val = (Identifier)((target is Identifier) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetDefaultDisplayName":
			isVoid = false;
			CheckBlockedMethod("GetDefaultDisplayName", proxyContext);
			return GetDefaultDisplayName_MethodProxy(val, xmlargs, proxyContext);
		case "ContainsLocalizedDisplayName":
			isVoid = false;
			CheckBlockedMethod("ContainsLocalizedDisplayName", proxyContext);
			return ContainsLocalizedDisplayName_MethodProxy(val, xmlargs, proxyContext);
		case "GetLocalizedDisplayName":
			isVoid = false;
			CheckBlockedMethod("GetLocalizedDisplayName", proxyContext);
			return GetLocalizedDisplayName_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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
			Name = "ContainsLocalizedDisplayName",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ContainsLocalizedDisplayName",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "GetDefaultDisplayName",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetDefaultDisplayName",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "GetLocalizedDisplayName",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetLocalizedDisplayName",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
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
			Name = "IdentifierType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "IdentifierType",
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
	}
}
