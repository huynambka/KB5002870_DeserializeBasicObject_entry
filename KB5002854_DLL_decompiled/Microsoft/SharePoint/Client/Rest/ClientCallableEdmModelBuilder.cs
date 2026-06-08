using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Annotations;
using Microsoft.Data.Edm.Expressions;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.Edm.Library.Annotations;
using Microsoft.Data.Edm.Library.Expressions;
using Microsoft.Data.Edm.Library.Values;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Client.Rest;

internal class ClientCallableEdmModelBuilder
{
	private class ReferenceEqualityComparer<T> : IEqualityComparer<T> where T : class
	{
		public bool Equals(T x, T y)
		{
			return object.ReferenceEquals(x, y);
		}

		public int GetHashCode(T obj)
		{
			return obj.GetHashCode();
		}
	}

	private const string FakeKeyPropertyName = "Id4a81de82eeb94d6080ea5bf63e27023a";

	private EdmModel m_model;

	private EdmEntityContainer m_entityContainer;

	private EdmComplexType m_complexTypeKeyValue;

	private EdmComplexType m_complexTypeDataRow;

	private EdmComplexType m_complexTypeDataTable;

	private bool m_complexTypeKeyValueUsed;

	private bool m_complexTypeDataRowUsed;

	private bool m_complexTypeDataTableUsed;

	private Dictionary<string, EdmComplexType> m_complexTypes;

	private Dictionary<string, EdmEntityType> m_entityTypes;

	private HashSet<string> m_entitySetNames = new HashSet<string>();

	private Dictionary<IEdmEntityType, EdmEntitySet> m_entityTypeToEntitySetMap = new Dictionary<IEdmEntityType, EdmEntitySet>(new ReferenceEqualityComparer<IEdmEntityType>());

	private ConcurrentDictionary<IEdmEntityType, EdmEntitySet> m_entityTypeToEntitySetMapConcurrent = new ConcurrentDictionary<IEdmEntityType, EdmEntitySet>(new ReferenceEqualityComparer<IEdmEntityType>());

	private object m_entitySetLock = new object();

	private static readonly Guid GetOrCreateEntitySetLockKillSwitch = new Guid("FF0325B4-A0C3-48A6-85DE-15882B1FDEBE");

	private static ConcurrentDictionary<string, ClientCallableEdmModelBuilder> s_builders = new ConcurrentDictionary<string, ClientCallableEdmModelBuilder>(StringComparer.OrdinalIgnoreCase);

	internal IEnumerable<EdmEntityType> EntityTypes => m_entityTypes.Values;

	internal IEnumerable<EdmComplexType> ComplexTypes => m_complexTypes.Values;

	public IEdmModel EdmModel => (IEdmModel)(object)m_model;

	public EdmEntityContainer EntityContainer => m_entityContainer;

	private ClientCallableEdmModelBuilder(ProxyContext proxyContext)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		m_model = new EdmModel();
		m_entityContainer = CreateEntityContainer(proxyContext);
		m_complexTypes = new Dictionary<string, EdmComplexType>();
		m_entityTypes = new Dictionary<string, EdmEntityType>();
		BuildBuiltinTypes(proxyContext);
		foreach (ValueTypeConverter valueTypeConverter in ProxyMap.GetValueTypeConverters(proxyContext.ServiceHost))
		{
			if ((valueTypeConverter.ClientLibraryTargets & ClientLibraryTargets.RESTful) != ClientLibraryTargets.None)
			{
				GetOrCreateComplexType(valueTypeConverter, proxyContext);
			}
		}
		foreach (ServerStub serverStub in ProxyMap.GetServerStubs(proxyContext.ServiceHost))
		{
			if (IsServerStubRESTful(serverStub, proxyContext))
			{
				ServerStub serverStubEntity = GetServerStubEntity(serverStub, proxyContext);
				GetOrCreateEntityType(serverStubEntity, proxyContext);
			}
		}
		BuildEntitySets(m_entityContainer, proxyContext);
		BuildFunctions(m_entityContainer, proxyContext);
		BuildEntitySets(m_entityContainer, proxyContext);
		BuildNavigationAssociationSets(m_entityContainer);
		RemoveUnusedBuiltinTypes(proxyContext);
		foreach (EdmComplexType value in m_complexTypes.Values)
		{
			m_model.AddElement((IEdmSchemaElement)(object)value);
		}
		foreach (EdmEntityType value2 in m_entityTypes.Values)
		{
			m_model.AddElement((IEdmSchemaElement)(object)value2);
		}
		m_model.AddElement((IEdmSchemaElement)(object)m_entityContainer);
	}

	private static bool IsServerStubRESTful(ServerStub serverStub, ProxyContext proxyContext)
	{
		if ((serverStub.ClientLibraryTargets & ClientLibraryTargets.RESTful) != ClientLibraryTargets.None)
		{
			return true;
		}
		if (proxyContext.ServiceHost.IsFeatureEnabled(ClientServiceExpFeatureId.CheckBaseClassRestful) && serverStub.TargetBaseType != null)
		{
			ServerStub serverStub2 = ProxyMap.GetServerStub(serverStub.TargetBaseType, proxyContext.ServiceHost);
			if (serverStub2 != null)
			{
				return IsServerStubRESTful(serverStub2, proxyContext);
			}
		}
		return false;
	}

	private ServerStub GetServerStubEntity(ServerStub serverStub, ProxyContext proxyContext)
	{
		if (serverStub.IsFeed)
		{
			return ProxyMap.GetServerStub(serverStub.CollectionChildItemType, proxyContext.ServiceHost);
		}
		return serverStub;
	}

	private void BuildBuiltinTypes(ProxyContext proxyContext)
	{
		BuildDictionaryEntryType(proxyContext);
		BuildDataRowType();
		BuildDataTableType();
	}

	private void RemoveUnusedBuiltinTypes(ProxyContext proxyContext)
	{
		string urlPathPartitionOrDefault = proxyContext.UrlPathPartitionOrDefault;
		if (!string.IsNullOrEmpty(urlPathPartitionOrDefault))
		{
			if (!m_complexTypeKeyValueUsed)
			{
				m_complexTypes.Remove("SP.KeyValue");
			}
			if (!m_complexTypeDataRowUsed)
			{
				m_complexTypes.Remove("SP.SimpleDataRow");
			}
			if (!m_complexTypeDataTableUsed)
			{
				m_complexTypes.Remove("SP.SimpleDataTable");
			}
		}
	}

	private void BuildDictionaryEntryType(ProxyContext proxyContext)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		EdmComplexType val = new EdmComplexType("SP", "KeyValue");
		((EdmStructuredType)val).AddStructuralProperty("Key", GetEdmTypeReference(typeof(string), proxyContext));
		((EdmStructuredType)val).AddStructuralProperty("Value", GetEdmTypeReference(typeof(string), proxyContext));
		((EdmStructuredType)val).AddStructuralProperty("ValueType", GetEdmTypeReference(typeof(string), proxyContext));
		m_complexTypes.Add("SP.KeyValue", val);
		m_complexTypeKeyValue = val;
	}

	private void BuildDataRowType()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		SplitName("SP.SimpleDataRow", out var namespaceName, out var name);
		EdmComplexType val = new EdmComplexType(namespaceName, name);
		IEdmTypeReference val2 = (IEdmTypeReference)new EdmComplexTypeReference((IEdmComplexType)(object)m_complexTypeKeyValue, true);
		EdmCollectionTypeReference val3 = new EdmCollectionTypeReference((IEdmCollectionType)new EdmCollectionType(val2), true);
		((EdmStructuredType)val).AddStructuralProperty("Cells", (IEdmTypeReference)(object)val3);
		m_complexTypes.Add("SP.SimpleDataRow", val);
		m_complexTypeDataRow = val;
	}

	private void BuildDataTableType()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		SplitName("SP.SimpleDataTable", out var namespaceName, out var name);
		EdmComplexType val = new EdmComplexType(namespaceName, name);
		IEdmTypeReference val2 = (IEdmTypeReference)new EdmComplexTypeReference((IEdmComplexType)(object)m_complexTypeDataRow, true);
		EdmCollectionTypeReference val3 = new EdmCollectionTypeReference((IEdmCollectionType)new EdmCollectionType(val2), true);
		((EdmStructuredType)val).AddStructuralProperty("Rows", (IEdmTypeReference)(object)val3);
		m_complexTypes.Add("SP.SimpleDataTable", val);
		m_complexTypeDataTable = val;
	}

	private void BuildEntitySets(EdmEntityContainer entityContainer, ProxyContext proxyContext)
	{
		IDictionary<string, UrlSegmentAliasInfo> urlSegmentAliasMap = ProxyMap.GetUrlSegmentAliasMap(proxyContext.ServiceHost);
		foreach (string item in urlSegmentAliasMap.Keys.OrderBy((string alias) => alias))
		{
			Type resourceType = urlSegmentAliasMap[item].ResourceType;
			if (resourceType != null)
			{
				ServerStub serverStub = ProxyMap.GetServerStub(resourceType, proxyContext.ServiceHost);
				if (serverStub != null)
				{
					serverStub = GetServerStubEntity(serverStub, proxyContext);
					EdmEntityType orCreateEntityType = GetOrCreateEntityType(serverStub, proxyContext);
					string name = EntitySetNameFromAlias(item);
					GetOrCreateEntitySet(entityContainer, (IEdmEntityType)(object)orCreateEntityType, name);
				}
			}
		}
		foreach (EdmEntityType item2 in m_entityTypes.Values.OrderBy((EdmEntityType et) => ExtensionMethods.FullName((IEdmSchemaElement)(object)et)))
		{
			GetOrCreateEntitySet(entityContainer, (IEdmEntityType)(object)item2);
		}
	}

	private void BuildNavigationAssociationSets(EdmEntityContainer entityContainer)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (EdmEntityType item in m_entityTypes.Values.OrderBy((EdmEntityType et) => ExtensionMethods.FullName((IEdmSchemaElement)(object)et)))
		{
			EdmEntitySet orCreateEntitySet = GetOrCreateEntitySet(entityContainer, (IEdmEntityType)(object)item);
			if (hashSet.Contains(((EdmNamedElement)orCreateEntitySet).Name))
			{
				continue;
			}
			foreach (IEdmNavigationProperty item2 in ExtensionMethods.DeclaredNavigationProperties((IEdmEntityType)(object)item))
			{
				EdmEntitySet val = null;
				val = GetOrCreateEntitySet(entityContainer, ExtensionMethods.ToEntityType(item2));
				orCreateEntitySet.AddNavigationTarget(item2, (IEdmEntitySet)(object)val);
			}
			hashSet.Add(((EdmNamedElement)orCreateEntitySet).Name);
		}
	}

	private string EntitySetNameFromAlias(string alias)
	{
		if (!alias.EndsWith("s", StringComparison.OrdinalIgnoreCase))
		{
			alias += "s";
		}
		return alias.Substring(0, 1).ToUpperInvariant() + alias.Substring(1);
	}

	private IEdmEntityType GetLowestBaseNonAbstractEntityType(IEdmEntityType entityType)
	{
		IEdmEntityType val = entityType;
		while (ExtensionMethods.BaseEntityType(val) != null && !((IEdmStructuredType)ExtensionMethods.BaseEntityType(val)).IsAbstract)
		{
			val = ExtensionMethods.BaseEntityType(val);
		}
		return val;
	}

	private void BuildFunctions(EdmEntityContainer entityContainer, ProxyContext proxyContext)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected O, but got Unknown
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected O, but got Unknown
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Expected O, but got Unknown
		IDictionary<string, UrlSegmentAliasInfo> urlSegmentAliasMap = ProxyMap.GetUrlSegmentAliasMap(proxyContext.ServiceHost);
		foreach (string item in urlSegmentAliasMap.Keys.OrderBy((string alias) => alias))
		{
			Type resourceType = urlSegmentAliasMap[item].ResourceType;
			if (resourceType != null && !item.StartsWith("$", StringComparison.OrdinalIgnoreCase))
			{
				IEdmTypeReference edmTypeReference = GetEdmTypeReference(resourceType, proxyContext);
				EdmFunctionImport val = new EdmFunctionImport((IEdmEntityContainer)(object)entityContainer, item, edmTypeReference, (IEdmExpression)(object)GetEdmEntitySetReferenceExpression(resourceType, entityContainer, proxyContext), false, true, false);
				entityContainer.AddElement((IEdmEntityContainerElement)(object)val);
			}
		}
		foreach (ServerStub serverStub in ProxyMap.GetServerStubs(proxyContext.ServiceHost))
		{
			if (IsServerStubRESTful(serverStub, proxyContext) && serverStub.TryGetMethodInfo(".ctor", proxyContext, out var method) && (method.ClientLibraryTargets & ClientLibraryTargets.RESTful) != ClientLibraryTargets.None)
			{
				IEdmTypeReference edmTypeReference2 = GetEdmTypeReference(serverStub.TargetType, proxyContext);
				EdmFunctionImport val2 = new EdmFunctionImport((IEdmEntityContainer)(object)entityContainer, ODataUtility.GetGlobalFunctionImportName(serverStub.TargetTypeScriptClientFullName), edmTypeReference2, (IEdmExpression)(object)GetEdmEntitySetReferenceExpression(serverStub.TargetType, entityContainer, proxyContext), false, true, false);
				if (AddFunctionParameters((EdmFunctionBase)(object)val2, method, proxyContext))
				{
					if (method.IsBeta)
					{
						AddIsBetaValueAnnotation((IEdmVocabularyAnnotatable)(object)val2);
					}
					entityContainer.AddElement((IEdmEntityContainerElement)(object)val2);
				}
			}
			foreach (PropertyInformation value in serverStub.GetAllPropertyInfos(proxyContext).Values)
			{
				if (value.IsStatic)
				{
					IEdmTypeReference edmTypeReference3 = GetEdmTypeReference(value.PropertyType, proxyContext);
					if (edmTypeReference3 != null)
					{
						EdmEntitySetReferenceExpression edmEntitySetReferenceExpression = GetEdmEntitySetReferenceExpression(value.PropertyType, entityContainer, proxyContext);
						EdmFunctionImport val3 = new EdmFunctionImport((IEdmEntityContainer)(object)entityContainer, ODataUtility.GetGlobalFunctionImportName(serverStub.TargetTypeScriptClientFullName + "." + value.Name), edmTypeReference3, (IEdmExpression)(object)edmEntitySetReferenceExpression, false, true, false);
						entityContainer.AddElement((IEdmEntityContainerElement)(object)val3);
					}
				}
			}
			foreach (MethodInformation value2 in serverStub.GetAllMethodInfos(proxyContext).Values)
			{
				MethodInformation methodInformation = value2;
				if ((!methodInformation.IsStatic && !IsServerStubRESTful(serverStub, proxyContext)) || !(methodInformation.Name != ".ctor") || (methodInformation.ClientLibraryTargets & ClientLibraryTargets.RESTful) == 0 || !IsValidReturnType(methodInformation, proxyContext, out var returnType))
				{
					continue;
				}
				EdmEntitySetReferenceExpression val4 = null;
				if (methodInformation.ReturnType != null && methodInformation.ReturnType != typeof(void))
				{
					val4 = GetEdmEntitySetReferenceExpression(methodInformation.ReturnType, entityContainer, proxyContext);
				}
				bool flag = methodInformation.OperationType != OperationType.Read;
				bool flag2;
				string text;
				if (methodInformation.IsStatic)
				{
					if (methodInformation.RESTfulExtensionMethod)
					{
						flag2 = true;
						text = methodInformation.Name;
					}
					else
					{
						flag2 = false;
						text = ODataUtility.GetGlobalFunctionImportName(serverStub.TargetTypeScriptClientFullName + "." + methodInformation.Name);
					}
				}
				else
				{
					flag2 = true;
					text = methodInformation.Name;
				}
				bool flag3 = !flag && val4 != null;
				EdmFunctionImport val5 = new EdmFunctionImport((IEdmEntityContainer)(object)entityContainer, text, returnType, (IEdmExpression)(object)val4, flag, flag3, flag2);
				if (!methodInformation.IsStatic)
				{
					((EdmFunctionBase)val5).AddParameter("this", GetEdmTypeReference(serverStub.TargetType, proxyContext));
				}
				if (AddFunctionParameters((EdmFunctionBase)(object)val5, methodInformation, proxyContext))
				{
					if (methodInformation.IsBeta)
					{
						AddIsBetaValueAnnotation((IEdmVocabularyAnnotatable)(object)val5);
					}
					entityContainer.AddElement((IEdmEntityContainerElement)(object)val5);
				}
			}
		}
	}

	private void AddIsBetaValueAnnotation(IEdmVocabularyAnnotatable target)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_001c: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		EdmValueAnnotation val = new EdmValueAnnotation(target, (IEdmTerm)new EdmValueTerm("Com.Microsoft.VisualStudio.CodeGen", "IsBeta", (EdmPrimitiveTypeKind)2), (IEdmExpression)new EdmBooleanConstant(true));
		m_model.AddVocabularyAnnotation((IEdmVocabularyAnnotation)(object)val);
	}

	private bool IsValidReturnType(MethodInformation methodInfo, ProxyContext proxyContext, out IEdmTypeReference returnType)
	{
		if (methodInfo.ReturnType == null || methodInfo.ReturnType == typeof(void))
		{
			returnType = null;
			return true;
		}
		if (methodInfo.ReturnType == typeof(Stream) || methodInfo.ReturnODataType != ODataType.Invalid)
		{
			returnType = GetEdmTypeReference(methodInfo.ReturnType, proxyContext);
			return returnType != null;
		}
		returnType = null;
		return false;
	}

	private EdmEntitySetReferenceExpression GetEdmEntitySetReferenceExpression(Type type, EdmEntityContainer entityContainer, ProxyContext proxyContext)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		EdmEntitySetReferenceExpression result = null;
		ServerStub serverStub = ProxyMap.GetServerStub(type, proxyContext.ServiceHost);
		if (serverStub != null)
		{
			serverStub = GetServerStubEntity(serverStub, proxyContext);
			result = new EdmEntitySetReferenceExpression((IEdmEntitySet)(object)GetOrCreateEntitySet(entityContainer, (IEdmEntityType)(object)GetOrCreateEntityType(serverStub, proxyContext)));
		}
		return result;
	}

	private bool AddFunctionParameters(EdmFunctionBase func, MethodInformation methodInfo, ProxyContext proxyContext)
	{
		foreach (ParameterInformation parameter in methodInfo.Parameters)
		{
			if (!ODataUtility.IsSupportedParameter(parameter, allowStream: true))
			{
				proxyContext.ServiceHost.SendTraceTag(6411805u, TraceLevel.Warning, "The type of parameter {0}, {1} is not supported", parameter.Name, parameter.ParameterType.FullName);
				return false;
			}
			IEdmTypeReference edmTypeReference = GetEdmTypeReference(parameter.ParameterType, proxyContext);
			if (edmTypeReference == null)
			{
				proxyContext.ServiceHost.SendTraceTag(6411806u, TraceLevel.Warning, "The type of parameter {0}, {1} is not supported", parameter.Name, parameter.ParameterType.FullName);
				return false;
			}
			if (parameter.ParameterODataType == ODataType.ComplexType && parameter.RESTfulParameterSource == RESTfulParameterSource.Path && EdmTypeSemantics.IsComplex(edmTypeReference))
			{
				IEdmComplexType val = ExtensionMethods.ComplexDefinition(EdmTypeSemantics.AsComplex(edmTypeReference));
				foreach (IEdmProperty item in ExtensionMethods.Properties((IEdmStructuredType)(object)val))
				{
					func.AddParameter(((IEdmNamedElement)item).Name, item.Type);
				}
			}
			else
			{
				func.AddParameter(parameter.Name, edmTypeReference);
			}
		}
		return true;
	}

	internal EdmEntitySet GetOrCreateEntitySet(EdmEntityContainer entityContainer, IEdmEntityType edmEntityType)
	{
		return GetOrCreateEntitySet(entityContainer, edmEntityType, null);
	}

	private EdmEntitySet GetOrCreateEntitySet(EdmEntityContainer entityContainer, IEdmEntityType edmEntityType, string name)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected O, but got Unknown
		if (KillSwitch.IsActivated(GetOrCreateEntitySetLockKillSwitch, "03/07/2017", "GetOrCreateEntitySetLockKillSwitch"))
		{
			edmEntityType = GetLowestBaseNonAbstractEntityType(edmEntityType);
			if (m_entityTypeToEntitySetMap.TryGetValue(edmEntityType, out var value))
			{
				return value;
			}
			if (name == null)
			{
				name = ((IEdmNamedElement)edmEntityType).Name;
				name += "s";
			}
			if (!m_entitySetNames.Contains(name))
			{
				m_entitySetNames.Add(name);
			}
			else
			{
				int num = 1;
				do
				{
					name += num.ToString(CultureInfo.InvariantCulture);
					num++;
				}
				while (m_entitySetNames.Contains(name));
				m_entitySetNames.Add(name);
			}
			EdmEntitySet val = new EdmEntitySet((IEdmEntityContainer)(object)entityContainer, name, edmEntityType);
			m_entityTypeToEntitySetMap[edmEntityType] = val;
			entityContainer.AddElement((IEdmEntityContainerElement)(object)val);
			return val;
		}
		edmEntityType = GetLowestBaseNonAbstractEntityType(edmEntityType);
		if (m_entityTypeToEntitySetMapConcurrent.TryGetValue(edmEntityType, out var value2))
		{
			return value2;
		}
		if (name == null)
		{
			name = ((IEdmNamedElement)edmEntityType).Name;
			name += "s";
		}
		lock (m_entitySetLock)
		{
			if (m_entityTypeToEntitySetMapConcurrent.TryGetValue(edmEntityType, out value2))
			{
				return value2;
			}
			if (!m_entitySetNames.Contains(name))
			{
				m_entitySetNames.Add(name);
			}
			else
			{
				int num2 = 1;
				do
				{
					name += num2.ToString(CultureInfo.InvariantCulture);
					num2++;
				}
				while (m_entitySetNames.Contains(name));
				m_entitySetNames.Add(name);
			}
			EdmEntitySet val2 = new EdmEntitySet((IEdmEntityContainer)(object)entityContainer, name, edmEntityType);
			m_entityTypeToEntitySetMapConcurrent[edmEntityType] = val2;
			m_entityTypeToEntitySetMap[edmEntityType] = val2;
			entityContainer.AddElement((IEdmEntityContainerElement)(object)val2);
			return val2;
		}
	}

	private EdmComplexType GetOrCreateComplexType(ValueTypeConverter valueTypeConverter, ProxyContext proxyContext)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		EdmComplexType value = null;
		if (m_complexTypes.TryGetValue(valueTypeConverter.TargetTypeScriptClientFullName, out value))
		{
			return value;
		}
		ValueTypeConverter valueTypeConverter2 = null;
		EdmComplexType val = null;
		if (valueTypeConverter.TargetBaseType != null)
		{
			valueTypeConverter2 = ProxyMap.GetValueTypeConverter(valueTypeConverter.TargetBaseType, proxyContext.ServiceHost);
			if (valueTypeConverter2 != null)
			{
				val = GetOrCreateComplexType(valueTypeConverter2, proxyContext);
			}
		}
		string targetTypeScriptClientFullName = valueTypeConverter.TargetTypeScriptClientFullName;
		SplitName(targetTypeScriptClientFullName, out var namespaceName, out var name);
		value = new EdmComplexType(namespaceName, name, (IEdmComplexType)(object)val, false);
		m_complexTypes[targetTypeScriptClientFullName] = value;
		if (valueTypeConverter.IsBeta)
		{
			AddIsBetaValueAnnotation((IEdmVocabularyAnnotatable)(object)value);
		}
		foreach (PropertyInformation value2 in valueTypeConverter.GetAllPropertyInfos(proxyContext).Values)
		{
			bool flag = false;
			if (valueTypeConverter2 != null && valueTypeConverter2.GetAllPropertyInfos(proxyContext).ContainsKey(value2.Name))
			{
				flag = true;
			}
			if (!flag && ODataUtility.IsScalarProperty(value2))
			{
				EdmProperty val2 = CreateEdmProperty((EdmStructuredType)(object)value, value2, isKey: false, proxyContext);
				if (val2 != null && value2.IsBeta)
				{
					AddIsBetaValueAnnotation((IEdmVocabularyAnnotatable)(object)val2);
				}
			}
		}
		CreateChildItemsProperty(value, valueTypeConverter, valueTypeConverter2, proxyContext);
		return value;
	}

	private EdmProperty CreateChildItemsProperty(EdmComplexType declaringType, ValueTypeConverter valueTypeConverter, ValueTypeConverter baseTypeConverter, ProxyContext proxyContext)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		if (valueTypeConverter.CollectionChildItemType != null && (baseTypeConverter == null || baseTypeConverter.CollectionChildItemType == null))
		{
			string text = valueTypeConverter.ChildItemsName;
			if (text == null)
			{
				text = "Items";
			}
			IEdmTypeReference edmTypeReference = GetEdmTypeReference(valueTypeConverter.CollectionChildItemType, proxyContext);
			if (edmTypeReference != null)
			{
				EdmCollectionTypeReference val = new EdmCollectionTypeReference((IEdmCollectionType)new EdmCollectionType(edmTypeReference), true);
				return (EdmProperty)(object)((EdmStructuredType)declaringType).AddStructuralProperty(text, (IEdmTypeReference)(object)val);
			}
		}
		return null;
	}

	private EdmEntityType GetOrCreateEntityType(ServerStub serverStub, ProxyContext proxyContext)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected O, but got Unknown
		EdmEntityType value = null;
		if (m_entityTypes.TryGetValue(serverStub.TargetTypeScriptClientFullName, out value))
		{
			return value;
		}
		EdmEntityType val = null;
		ServerStub serverStub2 = null;
		if (serverStub.TargetBaseType != null)
		{
			serverStub2 = ProxyMap.GetServerStub(serverStub.TargetBaseType, proxyContext.ServiceHost);
			if (serverStub2 != null)
			{
				val = GetOrCreateEntityType(serverStub2, proxyContext);
			}
		}
		string targetTypeScriptClientFullName = serverStub.TargetTypeScriptClientFullName;
		SplitName(targetTypeScriptClientFullName, out var namespaceName, out var name);
		bool isAbstract = serverStub.TargetType.IsAbstract;
		value = new EdmEntityType(namespaceName, name, (IEdmEntityType)(object)val, isAbstract, serverStub.HasExpandoFields);
		m_entityTypes[targetTypeScriptClientFullName] = value;
		if (serverStub.IsBeta)
		{
			AddIsBetaValueAnnotation((IEdmVocabularyAnnotatable)(object)value);
		}
		IEnumerable<string> enumerable = null;
		List<IEdmStructuralProperty> list = new List<IEdmStructuralProperty>();
		if (val == null)
		{
			enumerable = serverStub.EntityKeyPropertyNames;
			if (enumerable == null || enumerable.Count() == 0)
			{
				enumerable = GuessKeyPropertyNames(serverStub, value, proxyContext, out var fakeProp);
				if (fakeProp != null)
				{
					list.Add((IEdmStructuralProperty)(object)fakeProp);
				}
			}
		}
		foreach (PropertyInformation value2 in serverStub.GetAllPropertyInfos(proxyContext).Values)
		{
			if (!ODataUtility.IsScalarProperty(value2) && value2.PropertyODataType != ODataType.Entity && value2.PropertyODataType != ODataType.Feed)
			{
				continue;
			}
			bool flag = false;
			if (val != null && serverStub2 != null && serverStub2.GetAllPropertyInfos(proxyContext).ContainsKey(value2.Name))
			{
				flag = true;
			}
			if (!flag)
			{
				bool flag2 = false;
				if (value2.PropertyODataType == ODataType.Primitive && enumerable != null && enumerable.Contains(value2.Name))
				{
					flag2 = true;
				}
				EdmProperty val2 = CreateEdmProperty((EdmStructuredType)(object)value, value2, flag2, proxyContext);
				if (val2 != null && flag2)
				{
					EdmStructuralProperty item = (EdmStructuralProperty)val2;
					list.Add((IEdmStructuralProperty)(object)item);
				}
				if (val2 != null && value2.IsBeta)
				{
					AddIsBetaValueAnnotation((IEdmVocabularyAnnotatable)(object)val2);
				}
			}
		}
		CreateChildItemsProperty(value, serverStub, serverStub2, proxyContext);
		if (val == null)
		{
			value.AddKeys((IEnumerable<IEdmStructuralProperty>)list);
		}
		return value;
	}

	private string[] GuessKeyPropertyNames(ServerStub serverStub, EdmEntityType entityType, ProxyContext proxyContext, out EdmStructuralProperty fakeProp)
	{
		string[] result = null;
		fakeProp = null;
		if (serverStub.GetAllPropertyInfos(proxyContext).TryGetValue("Id", out var value) && value.PropertyODataType == ODataType.Primitive)
		{
			result = new string[1] { value.Name };
		}
		else if (serverStub.GetAllPropertyInfos(proxyContext).TryGetValue("Name", out value) && value.PropertyODataType == ODataType.Primitive)
		{
			result = new string[1] { value.Name };
		}
		else if (serverStub.GetAllPropertyInfos(proxyContext).TryGetValue(entityType.Name + "Id", out value) && value.PropertyODataType == ODataType.Primitive)
		{
			result = new string[1] { value.Name };
		}
		else
		{
			bool flag = false;
			foreach (PropertyInformation item in serverStub.GetAllPropertyInfos(proxyContext).Values.OrderBy((PropertyInformation p) => p.Name))
			{
				if (item.PropertyODataType == ODataType.Primitive)
				{
					result = new string[1] { item.Name };
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				fakeProp = ((EdmStructuredType)entityType).AddStructuralProperty("Id4a81de82eeb94d6080ea5bf63e27023a", (EdmPrimitiveTypeKind)14, false);
				result = new string[1] { "Id4a81de82eeb94d6080ea5bf63e27023a" };
			}
		}
		return result;
	}

	private EdmProperty CreateChildItemsProperty(EdmEntityType declaringType, ServerStub serverStub, ServerStub baseServerStub, ProxyContext proxyContext)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		if (serverStub.CollectionChildItemType != null && (baseServerStub == null || baseServerStub.CollectionChildItemType == null))
		{
			string text = "Items";
			IEdmTypeReference edmTypeReference = GetEdmTypeReference(serverStub.CollectionChildItemType, proxyContext);
			if (edmTypeReference != null)
			{
				return (EdmProperty)(object)((EdmStructuredType)declaringType).AddStructuralProperty(text, (IEdmTypeReference)new EdmCollectionTypeReference((IEdmCollectionType)new EdmCollectionType(edmTypeReference), true));
			}
		}
		return null;
	}

	private static IEdmEntityType GetEntityType(IEdmTypeReference type)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		IEdmEntityType result = null;
		if (EdmTypeSemantics.IsEntity(type))
		{
			return (IEdmEntityType)type.Definition;
		}
		if (EdmTypeSemantics.IsCollection(type))
		{
			type = ((IEdmCollectionType)type.Definition).ElementType;
			if (EdmTypeSemantics.IsEntity(type))
			{
				result = (IEdmEntityType)type.Definition;
			}
		}
		return result;
	}

	private EdmProperty CreateEdmProperty(EdmStructuredType declaringType, PropertyInformation prop, bool isKey, ProxyContext proxyContext)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected O, but got Unknown
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected O, but got Unknown
		EdmProperty result = null;
		EdmEntityType val = (EdmEntityType)(object)((declaringType is EdmEntityType) ? declaringType : null);
		switch (prop.PropertyODataType)
		{
		case ODataType.Primitive:
		{
			Type type = prop.PropertyType;
			if (prop.RESTfulPropertyType != null)
			{
				type = prop.RESTfulPropertyType;
			}
			IEdmTypeReference edmTypeReference3 = GetEdmTypeReference(type, proxyContext);
			if (isKey)
			{
				IEdmPrimitiveTypeReference val3 = (IEdmPrimitiveTypeReference)edmTypeReference3;
				result = (EdmProperty)(object)declaringType.AddStructuralProperty(prop.Name, ExtensionMethods.PrimitiveKind(val3), false);
			}
			else
			{
				result = (EdmProperty)(object)declaringType.AddStructuralProperty(prop.Name, edmTypeReference3);
			}
			break;
		}
		case ODataType.ComplexType:
		{
			IEdmTypeReference edmTypeReference4 = GetEdmTypeReference(prop.PropertyType, proxyContext);
			if (edmTypeReference4 != null)
			{
				result = (EdmProperty)(object)declaringType.AddStructuralProperty(prop.Name, edmTypeReference4);
			}
			break;
		}
		case ODataType.MultiValue:
		{
			IEdmTypeReference edmTypeReference2 = GetEdmTypeReference(prop.PropertyType, proxyContext);
			if (edmTypeReference2 != null)
			{
				result = (EdmProperty)(object)declaringType.AddStructuralProperty(prop.Name, edmTypeReference2);
			}
			break;
		}
		case ODataType.Entity:
		{
			if (val == null)
			{
				break;
			}
			IEdmTypeReference edmTypeReference5 = GetEdmTypeReference(prop.PropertyType, proxyContext);
			if (edmTypeReference5 != null)
			{
				IEdmEntityType entityType2 = GetEntityType(edmTypeReference5);
				if (entityType2 != null)
				{
					EdmNavigationPropertyInfo val4 = new EdmNavigationPropertyInfo();
					val4.ContainsTarget = false;
					val4.Name = prop.Name;
					val4.Target = entityType2;
					val4.TargetMultiplicity = (EdmMultiplicity)1;
					result = (EdmProperty)(object)val.AddUnidirectionalNavigation(val4);
				}
			}
			break;
		}
		case ODataType.Feed:
		{
			if (val == null)
			{
				break;
			}
			IEdmTypeReference edmTypeReference = GetEdmTypeReference(prop.PropertyType, proxyContext);
			if (edmTypeReference != null)
			{
				IEdmEntityType entityType = GetEntityType(edmTypeReference);
				if (entityType != null)
				{
					EdmNavigationPropertyInfo val2 = new EdmNavigationPropertyInfo();
					val2.ContainsTarget = false;
					val2.Name = prop.Name;
					val2.Target = entityType;
					val2.TargetMultiplicity = (EdmMultiplicity)3;
					result = (EdmProperty)(object)val.AddUnidirectionalNavigation(val2);
				}
			}
			break;
		}
		}
		return result;
	}

	internal IEdmTypeReference GetEdmTypeReference(Type type, ProxyContext proxyContext)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected O, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected O, but got Unknown
		if (EdmTypeUtility.TryGetEdmPrimitiveTypeReference(type, out var primitiveTypeReference))
		{
			return (IEdmTypeReference)(object)primitiveTypeReference;
		}
		IEdmTypeReference val = null;
		if (type == typeof(StringCollection))
		{
			IEdmTypeReference edmPrimitiveTypeReference = (IEdmTypeReference)(object)EdmTypeUtility.GetEdmPrimitiveTypeReference(typeof(string));
			return (IEdmTypeReference)(object)BuildCollectionTypeReference(edmPrimitiveTypeReference);
		}
		if (Utility.IsStringKeyDictionary(type, out var _))
		{
			EdmComplexTypeReference elementEdmTypeRef = new EdmComplexTypeReference((IEdmComplexType)(object)m_complexTypeKeyValue, true);
			m_complexTypeKeyValueUsed = true;
			return (IEdmTypeReference)(object)BuildCollectionTypeReference((IEdmTypeReference)(object)elementEdmTypeRef);
		}
		if (type == typeof(DataRow))
		{
			val = (IEdmTypeReference)new EdmComplexTypeReference((IEdmComplexType)(object)m_complexTypeDataRow, true);
			m_complexTypeKeyValueUsed = true;
			m_complexTypeDataRowUsed = true;
			return val;
		}
		if (type == typeof(DataTable))
		{
			val = (IEdmTypeReference)new EdmComplexTypeReference((IEdmComplexType)(object)m_complexTypeDataTable, true);
			m_complexTypeKeyValueUsed = true;
			m_complexTypeDataRowUsed = true;
			m_complexTypeDataTableUsed = true;
			return val;
		}
		ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(type, proxyContext.ServiceHost);
		if (valueTypeConverter != null)
		{
			EdmComplexType orCreateComplexType = GetOrCreateComplexType(valueTypeConverter, proxyContext);
			return (IEdmTypeReference)new EdmComplexTypeReference((IEdmComplexType)(object)orCreateComplexType, true);
		}
		ServerStub serverStub = ProxyMap.GetServerStub(type, proxyContext.ServiceHost);
		if (serverStub != null)
		{
			if (serverStub.IsFeed)
			{
				ServerStub serverStub2 = ProxyMap.GetServerStub(serverStub.CollectionChildItemType, proxyContext.ServiceHost);
				if (serverStub2 == null)
				{
					throw new ServerProxyNotFoundException(serverStub.CollectionChildItemType);
				}
				EdmEntityType orCreateEntityType = GetOrCreateEntityType(serverStub2, proxyContext);
				return (IEdmTypeReference)(object)BuildCollectionTypeReference((IEdmTypeReference)new EdmEntityTypeReference((IEdmEntityType)(object)orCreateEntityType, true));
			}
			EdmEntityType orCreateEntityType2 = GetOrCreateEntityType(serverStub, proxyContext);
			return (IEdmTypeReference)new EdmEntityTypeReference((IEdmEntityType)(object)orCreateEntityType2, true);
		}
		Type elementType = ExpressionUtility.GetElementType(type);
		if (elementType != null)
		{
			IEdmTypeReference edmTypeReference = GetEdmTypeReference(elementType, proxyContext);
			if (edmTypeReference != null)
			{
				if (EdmTypeSemantics.IsEntity(edmTypeReference))
				{
					return (IEdmTypeReference)(object)BuildCollectionTypeReference(edmTypeReference);
				}
				if (EdmTypeSemantics.IsPrimitive(edmTypeReference) || EdmTypeSemantics.IsComplex(edmTypeReference))
				{
					return (IEdmTypeReference)(object)BuildCollectionTypeReference(edmTypeReference);
				}
			}
		}
		proxyContext.ServiceHost.SendTraceTag(6411807u, TraceLevel.Warning, "Cannot get EdmTypeReference for type {0}", type.FullName);
		return null;
	}

	internal IEdmSchemaType GetEdmSchemaType(string typeName)
	{
		if (m_complexTypes.TryGetValue(typeName, out var value))
		{
			return (IEdmSchemaType)(object)value;
		}
		if (m_entityTypes.TryGetValue(typeName, out var value2))
		{
			return (IEdmSchemaType)(object)value2;
		}
		return null;
	}

	internal IEdmTypeReference GetEdmTypeReference(string typeName, ProxyContext proxyContext)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		if (Utility.TryGetCollectionElementTypeName(typeName, out var elementTypeName))
		{
			IEdmTypeReference edmTypeReference = GetEdmTypeReference(elementTypeName, proxyContext);
			if (edmTypeReference == null)
			{
				return null;
			}
			return (IEdmTypeReference)(object)BuildCollectionTypeReference(edmTypeReference);
		}
		if (EdmTypeUtility.TryGetEdmPrimitiveTypeReference(typeName, out var primitiveTypeReference))
		{
			return (IEdmTypeReference)(object)primitiveTypeReference;
		}
		if (m_complexTypes.TryGetValue(typeName, out var value))
		{
			return (IEdmTypeReference)new EdmComplexTypeReference((IEdmComplexType)(object)value, true);
		}
		if (m_entityTypes.TryGetValue(typeName, out var value2))
		{
			return (IEdmTypeReference)new EdmEntityTypeReference((IEdmEntityType)(object)value2, true);
		}
		return null;
	}

	private void SplitName(string fullName, out string namespaceName, out string name)
	{
		Utility.SplitName(fullName, out namespaceName, out name);
	}

	internal IEdmFunctionImport CreateFunctionImportForMethodBodyParser(MethodInformation clientMethod, List<string> parameterNames, ProxyContext proxyContext)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		if (clientMethod == null)
		{
			throw new ArgumentNullException("clientMethod");
		}
		if (parameterNames == null)
		{
			throw new ArgumentNullException("parameterNames");
		}
		IEdmTypeReference val = null;
		if (clientMethod.ReturnType != null && clientMethod.ReturnType != typeof(void))
		{
			val = GetEdmTypeReference(clientMethod.ReturnType, proxyContext);
			if (val == null && clientMethod.ReturnType != typeof(Stream))
			{
				throw new InvalidClientQueryException(Resources.GetString("NotSupportedReturnTypeInMethod", clientMethod.Name));
			}
		}
		EdmEntityContainer val2 = CreateEntityContainer(proxyContext);
		EdmFunctionImport val3 = new EdmFunctionImport((IEdmEntityContainer)(object)val2, clientMethod.Name, val);
		foreach (string parameterName in parameterNames)
		{
			ParameterInformation parameter = clientMethod.GetParameter(parameterName);
			IEdmTypeReference edmTypeReference = GetEdmTypeReference(parameter.ParameterType, proxyContext);
			if (edmTypeReference == null)
			{
				throw new InvalidClientQueryException(Resources.GetString("NotSupportedParameterInMethod", clientMethod.Name, parameter.Name));
			}
			((EdmFunctionBase)val3).AddParameter(parameter.Name, edmTypeReference);
		}
		return (IEdmFunctionImport)(object)val3;
	}

	internal static EdmCollectionTypeReference BuildCollectionTypeReference(IEdmTypeReference elementEdmTypeRef)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		return new EdmCollectionTypeReference((IEdmCollectionType)new EdmCollectionType(elementEdmTypeRef), true);
	}

	internal static ClientCallableEdmModelBuilder GetInstance(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		string urlPathPartitionOrDefault = proxyContext.UrlPathPartitionOrDefault;
		return s_builders.GetOrAdd(urlPathPartitionOrDefault, (string key) => CreateClientCallableEdmModelBuilder(proxyContext));
	}

	internal static EdmEntityContainer CreateEntityContainer(ProxyContext proxyContext)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		string entityContainerFullName = ProxyMap.GetEntityContainerFullName(proxyContext.ServiceHost);
		string namespaceName;
		string name;
		if (!string.IsNullOrEmpty(entityContainerFullName))
		{
			Utility.SplitName(entityContainerFullName, out namespaceName, out name);
		}
		else
		{
			namespaceName = "SP";
			name = "ApiData";
		}
		return new EdmEntityContainer(namespaceName, name);
	}

	private static ClientCallableEdmModelBuilder CreateClientCallableEdmModelBuilder(ProxyContext proxyContext)
	{
		using (proxyContext.ServiceHost.CreateSuppressBlockedServerStubAssemblyCheckScope())
		{
			return new ClientCallableEdmModelBuilder(proxyContext);
		}
	}
}
