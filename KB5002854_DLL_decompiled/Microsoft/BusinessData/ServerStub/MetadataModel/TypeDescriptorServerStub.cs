using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.ServerStub.MetadataModel;

[ServerStub(typeof(TypeDescriptor), TargetTypeId = "{d981a4b4-5fbd-4c46-9101-5c5e67d4ab3b}")]
internal class TypeDescriptorServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[5] { "ContainsReadOnly", "IsCollection", "IsReadOnly", "Name", "TypeName" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{d981a4b4-5fbd-4c46-9101-5c5e67d4ab3b}");

	protected override Type TargetType => typeof(TypeDescriptor);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.BusinessData.TypeDescriptor";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static bool ContainsLocalizedDisplayName_MethodProxy(TypeDescriptor target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.ContainsLocalizedDisplayName();
	}

	private static string GetLocalizedDisplayName_MethodProxy(TypeDescriptor target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetLocalizedDisplayName();
	}

	private static string GetDefaultDisplayName_MethodProxy(TypeDescriptor target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetDefaultDisplayName();
	}

	private static bool IsRoot_MethodProxy(TypeDescriptor target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.IsRoot();
	}

	private static bool IsLeaf_MethodProxy(TypeDescriptor target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.IsLeaf();
	}

	private static TypeDescriptorCollection GetChildTypeDescriptors_MethodProxy(TypeDescriptor target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetChildTypeDescriptors();
	}

	private static TypeDescriptor GetParentTypeDescriptor_MethodProxy(TypeDescriptor target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetParentTypeDescriptor();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		TypeDescriptor val = (TypeDescriptor)((target is TypeDescriptor) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "ContainsLocalizedDisplayName":
			isVoid = false;
			CheckBlockedMethod("ContainsLocalizedDisplayName", proxyContext);
			return ContainsLocalizedDisplayName_MethodProxy(val, xmlargs, proxyContext);
		case "GetLocalizedDisplayName":
			isVoid = false;
			CheckBlockedMethod("GetLocalizedDisplayName", proxyContext);
			return GetLocalizedDisplayName_MethodProxy(val, xmlargs, proxyContext);
		case "GetDefaultDisplayName":
			isVoid = false;
			CheckBlockedMethod("GetDefaultDisplayName", proxyContext);
			return GetDefaultDisplayName_MethodProxy(val, xmlargs, proxyContext);
		case "IsRoot":
			isVoid = false;
			CheckBlockedMethod("IsRoot", proxyContext);
			return IsRoot_MethodProxy(val, xmlargs, proxyContext);
		case "IsLeaf":
			isVoid = false;
			CheckBlockedMethod("IsLeaf", proxyContext);
			return IsLeaf_MethodProxy(val, xmlargs, proxyContext);
		case "GetChildTypeDescriptors":
			isVoid = false;
			CheckBlockedMethod("GetChildTypeDescriptors", proxyContext);
			return GetChildTypeDescriptors_MethodProxy(val, xmlargs, proxyContext);
		case "GetParentTypeDescriptor":
			isVoid = false;
			CheckBlockedMethod("GetParentTypeDescriptor", proxyContext);
			return GetParentTypeDescriptor_MethodProxy(val, xmlargs, proxyContext);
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
		TypeDescriptor val = (TypeDescriptor)((target is TypeDescriptor) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ContainsReadOnly":
			CheckBlockedGetProperty("ContainsReadOnly", proxyContext);
			return val.ContainsReadOnly;
		case "IsCollection":
			CheckBlockedGetProperty("IsCollection", proxyContext);
			return val.IsCollection;
		case "IsReadOnly":
			CheckBlockedGetProperty("IsReadOnly", proxyContext);
			return val.IsReadOnly;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return val.Name;
		case "TypeName":
			CheckBlockedGetProperty("TypeName", proxyContext);
			return val.TypeName;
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
		TypeDescriptor val = (TypeDescriptor)((target is TypeDescriptor) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "ContainsReadOnly":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ContainsReadOnly", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ContainsReadOnly, proxyContext);
			break;
		case "IsCollection":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsCollection", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsCollection, proxyContext);
			break;
		case "IsReadOnly":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsReadOnly", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsReadOnly, proxyContext);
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
		case "TypeName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TypeName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.TypeName, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		TypeDescriptor val = (TypeDescriptor)((target is TypeDescriptor) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ContainsReadOnly", proxyContext);
			writer.WriteName("ContainsReadOnly");
			proxyContext.BeginPerformanceMarker("ContainsReadOnly");
			DataConverter.WriteBoolean(writer, val.ContainsReadOnly, proxyContext);
			proxyContext.EndPerformanceMarker("ContainsReadOnly");
			CheckBlockedGetProperty("IsCollection", proxyContext);
			writer.WriteName("IsCollection");
			proxyContext.BeginPerformanceMarker("IsCollection");
			DataConverter.WriteBoolean(writer, val.IsCollection, proxyContext);
			proxyContext.EndPerformanceMarker("IsCollection");
			CheckBlockedGetProperty("IsReadOnly", proxyContext);
			writer.WriteName("IsReadOnly");
			proxyContext.BeginPerformanceMarker("IsReadOnly");
			DataConverter.WriteBoolean(writer, val.IsReadOnly, proxyContext);
			proxyContext.EndPerformanceMarker("IsReadOnly");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("TypeName", proxyContext);
			writer.WriteName("TypeName");
			proxyContext.BeginPerformanceMarker("TypeName");
			DataConverter.WriteString(writer, val.TypeName, proxyContext);
			proxyContext.EndPerformanceMarker("TypeName");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		TypeDescriptor val = (TypeDescriptor)((target is TypeDescriptor) ? target : null);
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

	private static bool ContainsLocalizedDisplayName_MethodProxy(TypeDescriptor target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.ContainsLocalizedDisplayName();
	}

	private static string GetLocalizedDisplayName_MethodProxy(TypeDescriptor target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetLocalizedDisplayName();
	}

	private static string GetDefaultDisplayName_MethodProxy(TypeDescriptor target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetDefaultDisplayName();
	}

	private static bool IsRoot_MethodProxy(TypeDescriptor target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.IsRoot();
	}

	private static bool IsLeaf_MethodProxy(TypeDescriptor target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.IsLeaf();
	}

	private static TypeDescriptorCollection GetChildTypeDescriptors_MethodProxy(TypeDescriptor target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetChildTypeDescriptors();
	}

	private static TypeDescriptor GetParentTypeDescriptor_MethodProxy(TypeDescriptor target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetParentTypeDescriptor();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		TypeDescriptor val = (TypeDescriptor)((target is TypeDescriptor) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "ContainsLocalizedDisplayName":
			isVoid = false;
			CheckBlockedMethod("ContainsLocalizedDisplayName", proxyContext);
			return ContainsLocalizedDisplayName_MethodProxy(val, xmlargs, proxyContext);
		case "GetLocalizedDisplayName":
			isVoid = false;
			CheckBlockedMethod("GetLocalizedDisplayName", proxyContext);
			return GetLocalizedDisplayName_MethodProxy(val, xmlargs, proxyContext);
		case "GetDefaultDisplayName":
			isVoid = false;
			CheckBlockedMethod("GetDefaultDisplayName", proxyContext);
			return GetDefaultDisplayName_MethodProxy(val, xmlargs, proxyContext);
		case "IsRoot":
			isVoid = false;
			CheckBlockedMethod("IsRoot", proxyContext);
			return IsRoot_MethodProxy(val, xmlargs, proxyContext);
		case "IsLeaf":
			isVoid = false;
			CheckBlockedMethod("IsLeaf", proxyContext);
			return IsLeaf_MethodProxy(val, xmlargs, proxyContext);
		case "GetChildTypeDescriptors":
			isVoid = false;
			CheckBlockedMethod("GetChildTypeDescriptors", proxyContext);
			return GetChildTypeDescriptors_MethodProxy(val, xmlargs, proxyContext);
		case "GetParentTypeDescriptor":
			isVoid = false;
			CheckBlockedMethod("GetParentTypeDescriptor", proxyContext);
			return GetParentTypeDescriptor_MethodProxy(val, xmlargs, proxyContext);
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
			Name = "GetChildTypeDescriptors",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetChildTypeDescriptors",
			WildcardPath = false,
			ReturnType = typeof(TypeDescriptorCollection),
			ReturnODataType = ODataType.Feed,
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
		yield return new MethodInformation
		{
			Name = "GetParentTypeDescriptor",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetParentTypeDescriptor",
			WildcardPath = false,
			ReturnType = typeof(TypeDescriptor),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "IsLeaf",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "IsLeaf",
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
			Name = "IsRoot",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "IsRoot",
			WildcardPath = false,
			ReturnType = typeof(bool),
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
			Name = "ContainsReadOnly",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ContainsReadOnly",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsCollection",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsCollection",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsReadOnly",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsReadOnly",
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
			Name = "TypeName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TypeName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
