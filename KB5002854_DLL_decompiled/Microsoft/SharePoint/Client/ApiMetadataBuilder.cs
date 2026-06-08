using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Diagnostics;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.SharePoint.Client.Rest;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Client;

internal sealed class ApiMetadataBuilder
{
	private static ConcurrentDictionary<string, ApiMetadataBuilder> s_instances = new ConcurrentDictionary<string, ApiMetadataBuilder>();

	private List<TypeInformation> m_types = new List<TypeInformation>();

	private Dictionary<string, TypeInformation> m_typeNameToTypeMap = new Dictionary<string, TypeInformation>();

	public List<TypeInformation> Types => m_types;

	private ApiMetadataBuilder(ProxyContext proxyContext)
	{
		TypeInformation type = BuildGlobalType(proxyContext);
		AddType(type);
		BuildBuiltinTypes();
		foreach (ServerStub serverStub in ProxyMap.GetServerStubs(proxyContext.ServiceHost))
		{
			if ((serverStub.ClientLibraryTargets & ClientLibraryTargets.RESTful) != ClientLibraryTargets.None)
			{
				TypeInformation type2 = BuildTypeInformation(serverStub, proxyContext);
				AddType(type2);
			}
		}
		foreach (ValueTypeConverter valueTypeConverter in ProxyMap.GetValueTypeConverters(proxyContext.ServiceHost))
		{
			if ((valueTypeConverter.ClientLibraryTargets & ClientLibraryTargets.RESTful) != ClientLibraryTargets.None)
			{
				TypeInformation type3 = BuildTypeInformation(valueTypeConverter, proxyContext);
				AddType(type3);
			}
		}
	}

	private void BuildBuiltinTypes()
	{
		BuildDictionaryEntryType();
		BuildDataRowType();
		BuildDataTableType();
	}

	private void BuildDictionaryEntryType()
	{
		TypeInformation typeInformation = new TypeInformation();
		typeInformation.IsValueObject = true;
		typeInformation.FullName = "SP.KeyValue";
		string[] array = new string[3] { "Key", "Value", "ValueType" };
		string[] array2 = array;
		foreach (string name in array2)
		{
			PropertyInformation propertyInformation = new PropertyInformation();
			propertyInformation.Name = name;
			propertyInformation.PropertyTypeFullName = "Edm.String";
			propertyInformation.PropertyType = typeof(string);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			typeInformation.Properties.Add(propertyInformation);
		}
		AddType(typeInformation);
	}

	private void BuildDataRowType()
	{
		TypeInformation typeInformation = new TypeInformation();
		typeInformation.FullName = "SP.SimpleDataRow";
		typeInformation.IsValueObject = true;
		PropertyInformation propertyInformation = new PropertyInformation();
		propertyInformation.Name = "Cells";
		propertyInformation.PropertyTypeFullName = GetCollectionType("SP.KeyValue");
		propertyInformation.PropertyODataType = ODataType.MultiValue;
		typeInformation.Properties.Add(propertyInformation);
		AddType(typeInformation);
	}

	private void BuildDataTableType()
	{
		TypeInformation typeInformation = new TypeInformation();
		typeInformation.FullName = "SP.SimpleDataTable";
		typeInformation.IsValueObject = true;
		PropertyInformation propertyInformation = new PropertyInformation();
		propertyInformation.Name = "Rows";
		propertyInformation.PropertyTypeFullName = GetCollectionType("SP.SimpleDataRow");
		propertyInformation.PropertyODataType = ODataType.MultiValue;
		typeInformation.Properties.Add(propertyInformation);
		AddType(typeInformation);
	}

	private void AddType(TypeInformation type)
	{
		m_types.Add(type);
		m_typeNameToTypeMap[type.FullName] = type;
	}

	private TypeInformation BuildTypeInformation(ServerStub serverStub, ProxyContext proxyContext)
	{
		TypeInformation typeInformation = new TypeInformation();
		typeInformation.IsValueObject = false;
		typeInformation.FullName = serverStub.TargetTypeScriptClientFullName;
		if (serverStub.IsFeed)
		{
			ServerStub serverStub2 = ProxyMap.GetServerStub(serverStub.CollectionChildItemType, proxyContext.ServiceHost);
			if (serverStub2 == null)
			{
				proxyContext.ServiceHost.SendTraceTag(2213401u, TraceLevel.Error, "Cannot find server stub for type {0}", serverStub2.TargetType);
				throw new ServerProxyNotFoundException(serverStub2.CollectionChildItemType);
			}
			if (!TryGetTypeName(serverStub2.TargetType, proxyContext, out var typeName))
			{
				proxyContext.ServiceHost.SendTraceTag(2213402u, TraceLevel.Error, "Cannot get type name for type {0}", serverStub2.TargetType);
				throw new ClientServiceException();
			}
			typeInformation.BaseTypeFullName = GetCollectionType(typeName);
		}
		else
		{
			if (serverStub.TargetBaseType != null)
			{
				if (!TryGetTypeName(serverStub.TargetBaseType, proxyContext, out var typeName2))
				{
					proxyContext.ServiceHost.SendTraceTag(2213403u, TraceLevel.Error, "Cannot get type name for type {0}", serverStub.TargetBaseType);
					throw new ClientServiceException();
				}
				typeInformation.BaseTypeFullName = typeName2;
			}
			foreach (PropertyInformation value in serverStub.GetAllPropertyInfos(proxyContext).Values)
			{
				if (value.PropertyODataType != ODataType.Invalid && !value.IsStatic)
				{
					if (!TryGetTypeName(value.PropertyType, proxyContext, out var typeName3))
					{
						proxyContext.ServiceHost.SendTraceTag(2213404u, TraceLevel.Error, "Cannot get type name for {0}", value.PropertyType);
						throw new ClientServiceException();
					}
					value.PropertyTypeFullName = typeName3;
					typeInformation.Properties.Add(value);
				}
			}
			if (serverStub.CollectionChildItemType != null)
			{
				string name = "Items";
				if (!TryGetTypeName(serverStub.CollectionChildItemType, proxyContext, out var typeName4))
				{
					proxyContext.ServiceHost.SendTraceTag(2213405u, TraceLevel.Error, "Cannot get type name for {0}", serverStub.CollectionChildItemType);
					throw new ClientServiceException();
				}
				PropertyInformation propertyInformation = new PropertyInformation();
				propertyInformation.Name = name;
				propertyInformation.PropertyODataType = ODataType.MultiValue;
				propertyInformation.PropertyTypeFullName = GetCollectionType(typeName4);
				typeInformation.Properties.Add(propertyInformation);
			}
		}
		foreach (MethodInformation value2 in serverStub.GetAllMethodInfos(proxyContext).Values)
		{
			if ((value2.ClientLibraryTargets & ClientLibraryTargets.RESTful) != ClientLibraryTargets.None && !value2.IsStatic && value2.Name != ".ctor")
			{
				MethodInformation methodInformation = value2.CloneAndKeepAllParameters();
				if (UpdateParameterAndReturnTypeName(methodInformation, proxyContext))
				{
					typeInformation.Methods.Add(methodInformation);
					continue;
				}
				proxyContext.ServiceHost.SendTraceTag(2213406u, TraceLevel.Warning, "Method {0} in type {1} is not supported in REST", methodInformation.Name, serverStub.TargetTypeScriptClientFullName);
			}
		}
		IDictionary<string, ServerStub> allExtensionMethodTypes = serverStub.GetAllExtensionMethodTypes(proxyContext);
		foreach (string key in allExtensionMethodTypes.Keys)
		{
			if (!allExtensionMethodTypes[key].TryGetMethodInfo(key, proxyContext, out var methodInfo))
			{
				continue;
			}
			if (typeInformation.Methods.Any((MethodInformation m) => string.Equals(m.Name, methodInfo.Name, StringComparison.OrdinalIgnoreCase)))
			{
				proxyContext.ServiceHost.SendTraceTag(2213407u, TraceLevel.Warning, "Extension method {0} defined in type {1} conflict with existing method defined in {2}.", methodInfo.Name, allExtensionMethodTypes[key].TargetTypeScriptClientFullName, serverStub.TargetTypeScriptClientFullName);
				continue;
			}
			MethodInformation methodInformation2 = methodInfo.CloneAndRemoveFirstParameter();
			methodInformation2.IsStatic = false;
			if (UpdateParameterAndReturnTypeName(methodInformation2, proxyContext))
			{
				typeInformation.Methods.Add(methodInformation2);
				continue;
			}
			proxyContext.ServiceHost.SendTraceTag(2213408u, TraceLevel.Warning, "Method {0} in type {1} is not supported in REST", methodInformation2.Name, allExtensionMethodTypes[key].TargetTypeScriptClientFullName);
		}
		return typeInformation;
	}

	private bool UpdateParameterAndReturnTypeName(MethodInformation methodInfo, ProxyContext proxyContext)
	{
		bool result = true;
		for (int num = methodInfo.Parameters.Count - 1; num >= 0; num--)
		{
			ParameterInformation parameterInformation = methodInfo.Parameters[num];
			if (parameterInformation.RESTfulParameterSource == RESTfulParameterSource.Path && parameterInformation.ParameterODataType == ODataType.ComplexType)
			{
				ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(parameterInformation.ParameterType, proxyContext.ServiceHost);
				if (valueTypeConverter != null)
				{
					methodInfo.Parameters.RemoveAt(num);
					foreach (PropertyInformation item in valueTypeConverter.GetAllPropertyInfos(proxyContext).Values.OrderBy((PropertyInformation p) => p.Name))
					{
						ParameterInformation parameterInformation2 = new ParameterInformation();
						parameterInformation2.ParameterType = item.PropertyType;
						parameterInformation2.ParameterODataType = item.PropertyODataType;
						parameterInformation2.Name = item.Name;
						methodInfo.Parameters.Insert(num, parameterInformation2);
					}
				}
			}
		}
		string typeName;
		foreach (ParameterInformation parameter in methodInfo.Parameters)
		{
			if (TryGetTypeName(parameter.ParameterType, proxyContext, out typeName))
			{
				parameter.ParameterTypeFullName = typeName;
			}
			else
			{
				result = false;
			}
		}
		if (methodInfo.ReturnType != null)
		{
			if (TryGetTypeName(methodInfo.ReturnType, proxyContext, out typeName))
			{
				methodInfo.ReturnTypeFullName = typeName;
			}
			else
			{
				result = false;
			}
		}
		return result;
	}

	private TypeInformation BuildTypeInformation(ValueTypeConverter valueTypeConverter, ProxyContext proxyContext)
	{
		TypeInformation typeInformation = new TypeInformation();
		typeInformation.IsValueObject = true;
		typeInformation.FullName = valueTypeConverter.TargetTypeScriptClientFullName;
		foreach (PropertyInformation value in valueTypeConverter.GetAllPropertyInfos(proxyContext).Values)
		{
			if (!value.IsStatic && (value.PropertyODataType == ODataType.Primitive || value.PropertyODataType == ODataType.ComplexType || value.PropertyODataType == ODataType.MultiValue))
			{
				if (!TryGetTypeName(value.PropertyType, proxyContext, out var typeName))
				{
					proxyContext.ServiceHost.SendTraceTag(2213409u, TraceLevel.Error, "Cannot get type name for {0}", value.PropertyType);
					throw new ClientServiceException();
				}
				value.PropertyTypeFullName = typeName;
				typeInformation.Properties.Add(value);
			}
		}
		if (valueTypeConverter.CollectionChildItemType != null)
		{
			string text = valueTypeConverter.ChildItemsName;
			if (text == null)
			{
				text = "Items";
			}
			if (!TryGetTypeName(valueTypeConverter.CollectionChildItemType, proxyContext, out var typeName2))
			{
				proxyContext.ServiceHost.SendTraceTag(2213410u, TraceLevel.Error, "Cannot get type name for {0}", valueTypeConverter.CollectionChildItemType);
				throw new ClientServiceException();
			}
			PropertyInformation propertyInformation = new PropertyInformation();
			propertyInformation.Name = text;
			propertyInformation.ReadOnly = true;
			propertyInformation.PropertyODataType = ODataType.MultiValue;
			propertyInformation.PropertyTypeFullName = GetCollectionType(typeName2);
			typeInformation.Properties.Add(propertyInformation);
		}
		return typeInformation;
	}

	private TypeInformation BuildGlobalType(ProxyContext proxyContext)
	{
		TypeInformation typeInformation = new TypeInformation();
		typeInformation.IsValueObject = false;
		typeInformation.FullName = "";
		foreach (ServerStub serverStub in ProxyMap.GetServerStubs(proxyContext.ServiceHost))
		{
			if ((serverStub.ClientLibraryTargets & ClientLibraryTargets.RESTful) == 0)
			{
				continue;
			}
			foreach (PropertyInformation value in serverStub.GetAllPropertyInfos(proxyContext).Values)
			{
				if (value.IsStatic && value.PropertyODataType != ODataType.Invalid)
				{
					MethodInformation methodInformation = new MethodInformation();
					methodInformation.Name = ODataUtility.GetGlobalFunctionImportName(serverStub.TargetTypeScriptClientFullName + "." + value.Name);
					methodInformation.ReturnType = value.PropertyType;
					methodInformation.ReturnODataType = value.PropertyODataType;
					methodInformation.IsStatic = true;
					if (UpdateParameterAndReturnTypeName(methodInformation, proxyContext))
					{
						typeInformation.Methods.Add(methodInformation);
						continue;
					}
					proxyContext.ServiceHost.SendTraceTag(2213411u, TraceLevel.Warning, "Method {0} is not supported in REST", methodInformation.Name);
				}
			}
			foreach (MethodInformation value2 in serverStub.GetAllMethodInfos(proxyContext).Values)
			{
				if (value2.IsStatic && (value2.ClientLibraryTargets & ClientLibraryTargets.RESTful) != ClientLibraryTargets.None && !value2.RESTfulExtensionMethod)
				{
					MethodInformation methodInformation2 = value2.CloneAndKeepAllParameters();
					methodInformation2.Name = ODataUtility.GetGlobalFunctionImportName(serverStub.TargetTypeScriptClientFullName + "." + value2.Name);
					methodInformation2.IsStatic = true;
					if (UpdateParameterAndReturnTypeName(methodInformation2, proxyContext))
					{
						typeInformation.Methods.Add(methodInformation2);
						continue;
					}
					proxyContext.ServiceHost.SendTraceTag(2213440u, TraceLevel.Warning, "Method {0} is not supported in REST", methodInformation2.Name);
				}
			}
		}
		foreach (KeyValuePair<string, UrlSegmentAliasInfo> item in ProxyMap.GetUrlSegmentAliasMap(proxyContext.ServiceHost))
		{
			string key = item.Key;
			Type resourceType = item.Value.ResourceType;
			if (resourceType != null && !key.StartsWith("$", StringComparison.OrdinalIgnoreCase))
			{
				MethodInformation methodInformation3 = new MethodInformation();
				methodInformation3.Name = ODataUtility.GetGlobalFunctionImportName(key);
				methodInformation3.IsStatic = true;
				methodInformation3.ReturnType = resourceType;
				if (UpdateParameterAndReturnTypeName(methodInformation3, proxyContext))
				{
					typeInformation.Methods.Add(methodInformation3);
					continue;
				}
				proxyContext.ServiceHost.SendTraceTag(2213441u, TraceLevel.Warning, "Method {0} is not supported in REST", methodInformation3.Name);
			}
		}
		return typeInformation;
	}

	public TypeInformation GetTypeInformationByFullName(string name)
	{
		return m_typeNameToTypeMap[name];
	}

	public TypeInformation GetTypeInformation(ServerStub serverStub)
	{
		if (serverStub == null)
		{
			throw new ArgumentNullException("serverStub");
		}
		return m_typeNameToTypeMap[serverStub.TargetTypeScriptClientFullName];
	}

	public TypeInformation GetTypeInformation(ValueTypeConverter valueTypeConverter)
	{
		if (valueTypeConverter == null)
		{
			throw new ArgumentNullException("valueTypeConverter");
		}
		return m_typeNameToTypeMap[valueTypeConverter.TargetTypeScriptClientFullName];
	}

	public static ApiMetadataBuilder GetInstance(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		string urlPathPartitionOrDefault = proxyContext.UrlPathPartitionOrDefault;
		return s_instances.GetOrAdd(urlPathPartitionOrDefault, (string key) => CreateApiMetadataBuilder(proxyContext));
	}

	private static ApiMetadataBuilder CreateApiMetadataBuilder(ProxyContext proxyContext)
	{
		using (proxyContext.ServiceHost.CreateSuppressBlockedServerStubAssemblyCheckScope())
		{
			return new ApiMetadataBuilder(proxyContext);
		}
	}

	internal static bool TryGetTypeName(Type type, ProxyContext proxyContext, out string typeName)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (EdmTypeUtility.TryGetEdmPrimitiveTypeReference(type, out var primitiveTypeReference))
		{
			typeName = ExtensionMethods.FullName((IEdmTypeReference)(object)primitiveTypeReference);
			return true;
		}
		if (type == typeof(StringCollection))
		{
			typeName = GetCollectionType("Edm.String");
			return true;
		}
		if (Utility.IsStringKeyDictionary(type, out var _))
		{
			typeName = GetCollectionType("SP.KeyValue");
			return true;
		}
		if (type == typeof(DataRow))
		{
			typeName = "SP.SimpleDataRow";
			return true;
		}
		if (type == typeof(DataTable))
		{
			typeName = "SP.SimpleDataTable";
			return true;
		}
		ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(type, proxyContext.ServiceHost);
		if (valueTypeConverter != null)
		{
			typeName = valueTypeConverter.TargetTypeScriptClientFullName;
			return true;
		}
		ServerStub serverStub = ProxyMap.GetServerStub(type, proxyContext.ServiceHost);
		if (serverStub != null)
		{
			typeName = serverStub.TargetTypeScriptClientFullName;
			return true;
		}
		Type elementType = ExpressionUtility.GetElementType(type);
		if (elementType != null && TryGetTypeName(elementType, proxyContext, out var typeName2))
		{
			typeName = GetCollectionType(typeName2);
			return true;
		}
		typeName = null;
		return false;
	}

	private static string GetCollectionType(string type)
	{
		return Utility.GetCollectionTypeName(type);
	}
}
