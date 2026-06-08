using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Web;
using System.Xml;
using Microsoft.Data.OData;
using Microsoft.SharePoint.Client.Rest;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Client;

public abstract class ServerStub
{
	private static Dictionary<Type, string> s_strongTypedExpandoFieldNameSuffix;

	private static Dictionary<Type, string> s_strongTypedArrayElementTypeNames;

	private static readonly InstanceAnnotationInformation[] s_emptyInstanceAnnotations;

	private static readonly MethodInformation[] s_emptyMethodInfos;

	private static readonly PropertyInformation[] s_emptyProperties;

	private Dictionary<string, InstanceAnnotationInformation> m_allInstanceAnnotations;

	private Dictionary<string, MethodInformation> m_allMethods;

	private Dictionary<string, PropertyInformation> m_allProperties;

	private Dictionary<string, string> m_memberNames;

	private Dictionary<string, ServerStub> m_extensionMethodTypes;

	private static readonly Guid MonitoredScopeRemovalKillSwitch;

	protected internal virtual Type TargetType => null;

	protected internal virtual Type TargetBaseType => null;

	protected internal virtual string TargetTypeScriptClientFullName => null;

	protected internal virtual string TargetTypeAlias => null;

	protected internal virtual ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected internal virtual bool IgnoreNullPropertiesFromResponse => false;

	protected internal virtual bool IncludeAllPropertiesInEntryDictionary => false;

	protected internal virtual bool SkipExpandoPropertyNameNormalization => false;

	protected internal virtual bool TreatNoIfMatchAsWildcard => false;

	protected internal virtual bool UpdateExistingEntityObjectWithRequestValues => true;

	protected internal virtual bool IsBeta => false;

	protected internal virtual bool ExcludedFromMetadataDocument => false;

	private string ClientTypeName
	{
		get
		{
			string text = TargetTypeScriptClientFullName;
			if (text == null)
			{
				return string.Empty;
			}
			int num = text.LastIndexOf('.');
			if (num > 0)
			{
				text = text.Substring(num + 1);
			}
			return text;
		}
	}

	protected internal virtual Guid TargetTypeId => Guid.Empty;

	protected internal virtual bool HasExpandoFields => false;

	protected internal virtual Type CollectionChildItemType => null;

	protected internal virtual bool IsClientObjectCollection => false;

	protected internal virtual bool FeedCustomWriteSupportInlineCount => false;

	protected internal virtual string CollectionIndexerMethodName => null;

	protected internal virtual string CollectionCreateEntityMethodName => null;

	protected internal virtual string PutUpdateMethodName => null;

	protected internal virtual string PatchUpdateMethodName => null;

	protected internal virtual string DeleteMethodName => null;

	protected internal virtual string ReadStreamMethodName => null;

	protected internal virtual string WriteStreamMethodName => null;

	protected internal virtual IEnumerable<string> EntityKeyPropertyNames => null;

	protected internal virtual RESTfulODataPayloadKind? CustomODataPayloadKind => null;

	internal bool IsFeed
	{
		get
		{
			if (CollectionChildItemType != null)
			{
				return IsClientObjectCollection;
			}
			return false;
		}
	}

	private static bool IsMonitoredScopeRemovalKillSwitchActive => KillSwitch.IsActivated(MonitoredScopeRemovalKillSwitch, "2018/01/06", "IsMonitoredScopeRemovalKillSwitchActive");

	static ServerStub()
	{
		s_emptyInstanceAnnotations = new InstanceAnnotationInformation[0];
		s_emptyMethodInfos = new MethodInformation[0];
		s_emptyProperties = new PropertyInformation[0];
		MonitoredScopeRemovalKillSwitch = Guid.Parse("59B10E33-0406-44E6-AD03-6E2D254620FE");
		s_strongTypedExpandoFieldNameSuffix = new Dictionary<Type, string>();
		s_strongTypedExpandoFieldNameSuffix[typeof(char)] = "$   Char";
		s_strongTypedExpandoFieldNameSuffix[typeof(byte)] = "$   Byte";
		s_strongTypedExpandoFieldNameSuffix[typeof(short)] = "$  Int16";
		s_strongTypedExpandoFieldNameSuffix[typeof(ushort)] = "$ UInt16";
		s_strongTypedExpandoFieldNameSuffix[typeof(int)] = "$  Int32";
		s_strongTypedExpandoFieldNameSuffix[typeof(uint)] = "$ UInt32";
		s_strongTypedExpandoFieldNameSuffix[typeof(long)] = "$  Int64";
		s_strongTypedExpandoFieldNameSuffix[typeof(ulong)] = "$ UInt64";
		s_strongTypedExpandoFieldNameSuffix[typeof(float)] = "$ Single";
		s_strongTypedExpandoFieldNameSuffix[typeof(double)] = "$ Double";
		s_strongTypedExpandoFieldNameSuffix[typeof(decimal)] = "$Decimal";
		s_strongTypedExpandoFieldNameSuffix[typeof(TimeSpan)] = "$     TS";
		s_strongTypedArrayElementTypeNames = new Dictionary<Type, string>();
		s_strongTypedArrayElementTypeNames[typeof(bool)] = "Boolean";
		s_strongTypedArrayElementTypeNames[typeof(char)] = "Char";
		s_strongTypedArrayElementTypeNames[typeof(byte)] = "Byte";
		s_strongTypedArrayElementTypeNames[typeof(sbyte)] = "SByte";
		s_strongTypedArrayElementTypeNames[typeof(short)] = "Int16";
		s_strongTypedArrayElementTypeNames[typeof(ushort)] = "UInt16";
		s_strongTypedArrayElementTypeNames[typeof(int)] = "Int32";
		s_strongTypedArrayElementTypeNames[typeof(uint)] = "UInt32";
		s_strongTypedArrayElementTypeNames[typeof(long)] = "Int64";
		s_strongTypedArrayElementTypeNames[typeof(ulong)] = "UInt64";
		s_strongTypedArrayElementTypeNames[typeof(DateTime)] = "DateTime";
		s_strongTypedArrayElementTypeNames[typeof(float)] = "Single";
		s_strongTypedArrayElementTypeNames[typeof(double)] = "Double";
		s_strongTypedArrayElementTypeNames[typeof(decimal)] = "Decimal";
		s_strongTypedArrayElementTypeNames[typeof(Guid)] = "Guid";
		s_strongTypedArrayElementTypeNames[typeof(string)] = "String";
		s_strongTypedArrayElementTypeNames[typeof(TimeSpan)] = "TimeSpan";
	}

	protected internal virtual string GetEntityTypeFullName(object value, ProxyContext proxyContext)
	{
		if (IsFeed)
		{
			ServerStub serverStub = ProxyMap.GetServerStub(CollectionChildItemType, proxyContext.ServiceHost);
			return serverStub.TargetTypeScriptClientFullName;
		}
		return TargetTypeScriptClientFullName;
	}

	protected internal virtual string[] GetExpandoFieldNames(object obj)
	{
		return null;
	}

	protected internal virtual object GetExpandoFieldValue(object obj, string fieldName)
	{
		return null;
	}

	protected internal virtual string GetObjectIdentity(object obj)
	{
		return null;
	}

	protected internal virtual Uri GetObjectUrlPath(object target)
	{
		return null;
	}

	protected internal virtual string GetObjectVersion(object obj)
	{
		return null;
	}

	protected internal virtual bool ShouldCheckObjectVersionForMethod(string methodName)
	{
		return false;
	}

	protected internal virtual object InvokeMethod(object obj, string methodName, XmlNodeList args, ProxyContext proxyContext, out bool isVoid)
	{
		throw new InvalidClientQueryException(Resources.GetString("ClientRequestMethodNotExist", methodName));
	}

	internal object InvokeMethodWithMonitoredScope(object target, string methodName, XmlNodeList args, ProxyContext proxyContext, out bool isVoid)
	{
		using IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(TargetType, methodName);
		try
		{
			if (!TryGetMethodInfo(methodName, proxyContext, out var method))
			{
				throw new InvalidClientQueryException(Resources.GetString("ClientRequestMethodNotExist", methodName));
			}
			proxyContext.ServiceHost.AddResourceUsageHints(method.ResourceUsageHints);
			return InvokeMethod(target, methodName, args, proxyContext, out isVoid);
		}
		catch (Exception exception)
		{
			clientServiceMonitoredScope.LogException(exception);
			throw;
		}
	}

	protected internal virtual object GetProperty(object obj, string propertyName, ProxyContext proxyContext)
	{
		throw new InvalidClientQueryException(Resources.GetString("ClientRequestFieldNotExist", propertyName));
	}

	internal object GetPropertyWithMonitoredScope(object target, string propertyName, ProxyContext proxyContext)
	{
		using IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(TargetType, "get_" + propertyName);
		try
		{
			return GetProperty(target, propertyName, proxyContext);
		}
		catch (Exception exception)
		{
			clientServiceMonitoredScope.LogException(exception);
			throw;
		}
	}

	protected internal virtual void SetProperty(object obj, string propertyName, XmlNode node, ProxyContext proxyContext)
	{
		throw new InvalidClientQueryException(Resources.GetString("ClientRequestFieldNotExist", propertyName));
	}

	internal void SetPropertyWithMonitoredScope(object target, string propertyName, XmlNode node, ProxyContext proxyContext)
	{
		using IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(TargetType, "set_" + propertyName);
		try
		{
			SetProperty(target, propertyName, node, proxyContext);
		}
		catch (Exception exception)
		{
			clientServiceMonitoredScope.LogException(exception);
			throw;
		}
	}

	protected internal virtual object InvokeConstructor(XmlNodeList args, ProxyContext proxyContext)
	{
		throw new InvalidClientQueryException(Resources.GetString("ClientRequestConstructorNotExist", TargetTypeId.ToString("D")));
	}

	internal object InvokeConstructorWithMonitoredScope(XmlNodeList args, ProxyContext proxyContext)
	{
		using IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(TargetType, "ctor");
		try
		{
			return InvokeConstructor(args, proxyContext);
		}
		catch (Exception exception)
		{
			clientServiceMonitoredScope.LogException(exception);
			throw;
		}
	}

	protected internal virtual object InvokeStaticMethod(string methodName, XmlNodeList args, ProxyContext proxyContext, out bool isVoid)
	{
		throw new InvalidClientQueryException(Resources.GetString("ClientRequestMethodNotExist", methodName));
	}

	internal object InvokeStaticMethodWithMonitoredScope(string methodName, XmlNodeList args, ProxyContext proxyContext, out bool isVoid)
	{
		using IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(TargetType, methodName);
		try
		{
			if (!TryGetMethodInfo(methodName, proxyContext, out var method))
			{
				throw new InvalidClientQueryException(Resources.GetString("ClientRequestMethodNotExist", methodName));
			}
			proxyContext.ServiceHost.AddResourceUsageHints(method.ResourceUsageHints);
			return InvokeStaticMethod(methodName, args, proxyContext, out isVoid);
		}
		catch (Exception exception)
		{
			clientServiceMonitoredScope.LogException(exception);
			throw;
		}
	}

	protected internal virtual object GetStaticProperty(string propertyName, ProxyContext proxyContext)
	{
		throw new InvalidClientQueryException(Resources.GetString("ClientRequestFieldNotExist", propertyName));
	}

	internal object GetStaticPropertyWithMonitoredScope(string propertyName, ProxyContext proxyContext)
	{
		using IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(TargetType, "get_" + propertyName);
		try
		{
			return GetStaticProperty(propertyName, proxyContext);
		}
		catch (Exception exception)
		{
			clientServiceMonitoredScope.LogException(exception);
			throw;
		}
	}

	protected internal virtual void SetStaticProperty(string propertyName, XmlNode node, ProxyContext proxyContext)
	{
		throw new InvalidClientQueryException(Resources.GetString("ClientRequestFieldNotExist", propertyName));
	}

	internal void SetStaticPropertyWithMonitoredScope(string propertyName, XmlNode node, ProxyContext proxyContext)
	{
		using IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(TargetType, "set_" + propertyName);
		try
		{
			SetStaticProperty(propertyName, node, proxyContext);
		}
		catch (Exception exception)
		{
			clientServiceMonitoredScope.LogException(exception);
			throw;
		}
	}

	protected internal virtual void WritePropertiesAsJson(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
	}

	protected virtual void OnChildItemEnumerated(object obj, object childObj, ProxyContext proxyContext)
	{
	}

	protected internal virtual void WriteAsJson(JsonWriter writer, object obj, ClientObjectQuery objectQuery, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (objectQuery == null)
		{
			throw new ArgumentNullException("objectQuery");
		}
		ClientQuery query = objectQuery.Query;
		writer.StartObjectScope();
		writer.WriteName("_ObjectType_");
		if (string.IsNullOrEmpty(TargetTypeAlias))
		{
			writer.WriteValue(TargetTypeScriptClientFullName);
		}
		else
		{
			writer.WriteValue(TargetTypeAlias);
		}
		string text = null;
		if (IsMonitoredScopeRemovalKillSwitchActive)
		{
			using IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(TargetType, "_GetObjectIdentity", MonitoredScopeType.Default);
			try
			{
				text = GetObjectIdentity(obj);
				text = Utility.AddCorrelationIdToObjectId(text, proxyContext.ServiceHost.TraceCorrelationId);
			}
			catch (Exception exception)
			{
				clientServiceMonitoredScope.LogException(exception);
				throw;
			}
		}
		else
		{
			text = GetObjectIdentity(obj);
			text = Utility.AddCorrelationIdToObjectId(text, proxyContext.ServiceHost.TraceCorrelationId);
		}
		if (!string.IsNullOrEmpty(text))
		{
			writer.WriteName("_ObjectIdentity_");
			writer.WriteValue(text);
		}
		string text2 = null;
		if (IsMonitoredScopeRemovalKillSwitchActive)
		{
			using IClientServiceMonitoredScope clientServiceMonitoredScope2 = proxyContext.ServiceHost.CreateMonitoredScope(TargetType, "_GetObjectVersion", MonitoredScopeType.Default);
			try
			{
				text2 = GetObjectVersion(obj);
			}
			catch (Exception exception2)
			{
				clientServiceMonitoredScope2.LogException(exception2);
				throw;
			}
		}
		else
		{
			text2 = GetObjectVersion(obj);
		}
		if (!string.IsNullOrEmpty(text2))
		{
			writer.WriteName("_ObjectVersion_");
			writer.WriteValue(text2);
		}
		string[] array = null;
		if (IsMonitoredScopeRemovalKillSwitchActive)
		{
			using IClientServiceMonitoredScope clientServiceMonitoredScope3 = proxyContext.ServiceHost.CreateMonitoredScope(TargetType, "_GetExpandoFieldNames", MonitoredScopeType.Default);
			try
			{
				array = GetExpandoFieldNames(obj);
			}
			catch (Exception exception3)
			{
				clientServiceMonitoredScope3.LogException(exception3);
				throw;
			}
		}
		else
		{
			array = GetExpandoFieldNames(obj);
		}
		using (proxyContext.CreatePerformanceMarkerScope(Utility.GetMonitoredScopeName(TargetType, "_SerializeToJson")))
		{
			if (objectQuery.SelectAll || query == null || query.SelectAllProperties)
			{
				WritePropertiesAsJson(writer, obj, proxyContext);
				if (array == null)
				{
					if (query != null && query.Properties.Count != 0)
					{
						foreach (ClientQueryProperty property in query.Properties)
						{
							if (!HasProperty(property.Name, valueObject: true) || ExcludeFromDefaultRetrieve(property.Name))
							{
								writer.WriteName(property.Name);
								proxyContext.BeginPerformanceMarker(property.Name);
								bool flag = CustomWriteOnePropertyValueAsJson(writer, obj, property, proxyContext);
								if (!flag)
								{
									flag = WriteOnePropertyValueAsJson(writer, obj, property, proxyContext);
								}
								proxyContext.EndPerformanceMarker(property.Name);
								if (!flag)
								{
									throw new InvalidClientQueryException(Resources.GetString("ClientRequestFieldNotExist", property.Name));
								}
							}
						}
					}
				}
				else
				{
					string[] array2 = array;
					if (query != null && query.Properties.Count != 0)
					{
						foreach (ClientQueryProperty property2 in query.Properties)
						{
							bool flag2 = HasProperty(property2.Name, valueObject: true);
							if (flag2 && !ExcludeFromDefaultRetrieve(property2.Name))
							{
								continue;
							}
							if (flag2 || HasProperty(property2.Name, valueObject: false))
							{
								writer.WriteName(property2.Name);
								proxyContext.BeginPerformanceMarker(property2.Name);
								bool flag3 = CustomWriteOnePropertyValueAsJson(writer, obj, property2, proxyContext);
								if (!flag3)
								{
									flag3 = WriteOnePropertyValueAsJson(writer, obj, property2, proxyContext);
								}
								proxyContext.EndPerformanceMarker(property2.Name);
								if (!flag3)
								{
									throw new InvalidClientQueryException(Resources.GetString("ClientRequestFieldNotExist", property2.Name));
								}
							}
							else if (Array.IndexOf(array2, property2.Name) < 0)
							{
								throw new InvalidClientQueryException(Resources.GetString("ClientRequestFieldNotExist", property2.Name));
							}
						}
					}
					bool flag4 = false;
					string[] array3 = array2;
					foreach (string text3 in array3)
					{
						if (!HasProperty(text3))
						{
							if (!flag4)
							{
								flag4 = true;
								CheckBlockedMethod("GetFieldValue", proxyContext);
							}
							string text4 = text3;
							proxyContext.BeginPerformanceMarker("Field " + text3);
							object expandoFieldValue = GetExpandoFieldValue(obj, text4);
							proxyContext.EndPerformanceMarker("Field " + text3);
							if (proxyContext.StrongTypedExpandoField)
							{
								text4 = MakeStrongTypedExpandoFieldName(text4, expandoFieldValue, proxyContext);
							}
							writer.WriteName(text4);
							DataConverter.WriteAsJson(writer, expandoFieldValue, proxyContext);
						}
					}
				}
			}
			else if (array == null)
			{
				foreach (ClientQueryProperty property3 in query.Properties)
				{
					writer.WriteName(property3.Name);
					proxyContext.BeginPerformanceMarker(property3.Name);
					bool flag5 = CustomWriteOnePropertyValueAsJson(writer, obj, property3, proxyContext);
					if (!flag5)
					{
						flag5 = WriteOnePropertyValueAsJson(writer, obj, property3, proxyContext);
					}
					proxyContext.EndPerformanceMarker(property3.Name);
					if (!flag5)
					{
						throw new InvalidClientQueryException(Resources.GetString("ClientRequestFieldNotExist", property3.Name));
					}
				}
			}
			else
			{
				bool flag6 = false;
				foreach (ClientQueryProperty property4 in query.Properties)
				{
					bool flag7 = false;
					if (HasProperty(property4.Name))
					{
						writer.WriteName(property4.Name);
						proxyContext.BeginPerformanceMarker(property4.Name);
						flag7 = CustomWriteOnePropertyValueAsJson(writer, obj, property4, proxyContext);
						if (!flag7)
						{
							flag7 = WriteOnePropertyValueAsJson(writer, obj, property4, proxyContext);
						}
						proxyContext.EndPerformanceMarker(property4.Name);
					}
					else
					{
						if (!flag6)
						{
							flag6 = true;
							CheckBlockedMethod("GetFieldValue", proxyContext);
						}
						proxyContext.BeginPerformanceMarker("Field " + property4.Name);
						object expandoFieldValue2 = GetExpandoFieldValue(obj, property4.Name);
						proxyContext.EndPerformanceMarker("Field " + property4.Name);
						string text5 = property4.Name;
						if (proxyContext.StrongTypedExpandoField)
						{
							text5 = MakeStrongTypedExpandoFieldName(text5, expandoFieldValue2, proxyContext);
						}
						writer.WriteName(text5);
						DataConverter.WriteAsJson(writer, expandoFieldValue2, proxyContext);
						flag7 = true;
					}
					if (!flag7)
					{
						throw new InvalidClientQueryException(Resources.GetString("ClientRequestFieldNotExist", property4.Name));
					}
				}
			}
		}
		WriteChildItems(writer, obj, objectQuery, proxyContext);
		writer.EndScope();
	}

	internal void WriteAsJsonWithMonitoredScope(JsonWriter writer, object value, ClientObjectQuery objectQuery, ProxyContext proxyContext, MonitoredScopeType scopeType)
	{
		if (IsMonitoredScopeRemovalKillSwitchActive)
		{
			using (IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(TargetType, "_SerializeToJson", scopeType))
			{
				try
				{
					WriteAsJson(writer, value, objectQuery, proxyContext);
					return;
				}
				catch (Exception exception)
				{
					clientServiceMonitoredScope.LogException(exception);
					throw;
				}
			}
		}
		WriteAsJson(writer, value, objectQuery, proxyContext);
	}

	private static string MakeStrongTypedExpandoFieldName(string fieldName, object fieldValue, ProxyContext proxyContext)
	{
		if (fieldValue == null)
		{
			return fieldName;
		}
		string value = null;
		if (s_strongTypedExpandoFieldNameSuffix.TryGetValue(fieldValue.GetType(), out value))
		{
			return fieldName + value;
		}
		if (fieldValue.GetType().IsArray)
		{
			Type elementType = fieldValue.GetType().GetElementType();
			if (s_strongTypedArrayElementTypeNames.TryGetValue(elementType, out var value2))
			{
				return fieldName + "$" + value2 + "$  Array";
			}
			ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(elementType, proxyContext.ServiceHost);
			if (valueTypeConverter != null)
			{
				return fieldName + "$" + valueTypeConverter.TargetTypeScriptClientFullName + "$  Array";
			}
		}
		return fieldName;
	}

	private void WriteChildItems(JsonWriter writer, object obj, ClientObjectQuery objectQuery, ProxyContext proxyContext)
	{
		ClientQuery childItemQuery = objectQuery.ChildItemQuery;
		if (!objectQuery.SelectAll && childItemQuery == null)
		{
			return;
		}
		IEnumerable enumerable = obj as IEnumerable;
		if (childItemQuery != null && enumerable == null)
		{
			throw new InvalidClientQueryException();
		}
		if (enumerable == null)
		{
			return;
		}
		if (childItemQuery != null && objectQuery.SelectAll)
		{
			childItemQuery.SelectAllProperties = true;
		}
		writer.WriteName("_Child_Items_");
		writer.StartArrayScope();
		enumerable = ((childItemQuery == null || childItemQuery.QueryableExpression == null) ? EnumerateChildItems(enumerable, proxyContext) : Process(enumerable, childItemQuery.QueryableExpression, proxyContext));
		ClientObjectQuery objectQuery2 = new ClientObjectQuery(selectAll: false, childItemQuery, null);
		foreach (object item in enumerable)
		{
			if (item == null)
			{
				writer.WriteNullValue();
				continue;
			}
			Type type = item.GetType();
			ServerStub serverStub = ProxyMap.GetServerStub(type, proxyContext.ServiceHost);
			if (serverStub == null)
			{
				DataConverter.WriteAsJson(writer, item, proxyContext);
			}
			else
			{
				serverStub.WriteAsJsonWithMonitoredScope(writer, item, objectQuery2, proxyContext, MonitoredScopeType.Default);
			}
		}
		writer.EndScope();
	}

	private IQueryable ProcessTakeQueryable(IQueryable objQuery, XmlElement expression, ProxyContext proxyContext)
	{
		XmlAttribute xmlAttribute = expression.Attributes["Count"];
		if (xmlAttribute == null)
		{
			throw new InvalidClientQueryException();
		}
		int result = 0;
		if (!int.TryParse(xmlAttribute.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
		{
			throw new InvalidClientQueryException();
		}
		XmlElement childElement = Utility.GetChildElement(expression, 0);
		if (childElement == null)
		{
			throw new InvalidClientQueryException();
		}
		IQueryable queryable = ProcessQueryable(objQuery, childElement, proxyContext);
		return queryable.Provider.CreateQuery(Expression.Call(typeof(Queryable), "Take", new Type[1] { queryable.ElementType }, queryable.Expression, Expression.Constant(result, typeof(int))));
	}

	private IQueryable ProcessTakeQueryable(IQueryable objQuery, int count)
	{
		return objQuery.Provider.CreateQuery(Expression.Call(typeof(Queryable), "Take", new Type[1] { objQuery.ElementType }, objQuery.Expression, Expression.Constant(count, typeof(int))));
	}

	private IQueryable ProcessSkipQueryable(IQueryable objQuery, int count)
	{
		return objQuery.Provider.CreateQuery(Expression.Call(typeof(Queryable), "Skip", new Type[1] { objQuery.ElementType }, objQuery.Expression, Expression.Constant(count, typeof(int))));
	}

	private IEnumerable ProcessTakeEnumerable(IEnumerable objEnum, XmlElement expression, ProxyContext proxyContext)
	{
		XmlAttribute xmlAttribute = expression.Attributes["Count"];
		if (xmlAttribute == null)
		{
			throw new InvalidClientQueryException();
		}
		int result = 0;
		if (!int.TryParse(xmlAttribute.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
		{
			throw new InvalidClientQueryException();
		}
		XmlElement childElement = Utility.GetChildElement(expression, 0);
		if (childElement == null)
		{
			throw new InvalidClientQueryException();
		}
		IEnumerable objEnum2 = ProcessEnumerable(objEnum, childElement, proxyContext);
		return ProcessTakeEnumerable(objEnum2, result, proxyContext);
	}

	private IEnumerable ProcessSkipEnumerable(IEnumerable objEnum, int count, ProxyContext proxyContext)
	{
		foreach (object objChild in objEnum)
		{
			count--;
			if (count < 0)
			{
				yield return objChild;
			}
		}
	}

	private IEnumerable ProcessTakeEnumerable(IEnumerable objEnum, int count, ProxyContext proxyContext)
	{
		if (count <= 0)
		{
			yield break;
		}
		foreach (object item in objEnum)
		{
			yield return item;
			int num;
			count = (num = count - 1);
			if (num == 0)
			{
				break;
			}
		}
	}

	private IQueryable ProcessWhereQueryable(IQueryable objQuery, XmlElement expression, ProxyContext proxyContext)
	{
		if (!(proxyContext.RequestProcessor is ClientMethodsProcessor clientMethodsProcessor))
		{
			throw new InvalidOperationException();
		}
		XmlElement xmlElement = (XmlElement)expression.SelectSingleNode("cq:Object", ClientMethodsProcessor.NamespaceManager);
		if (xmlElement == null)
		{
			throw new InvalidClientQueryException();
		}
		xmlElement = Utility.GetChildElement(xmlElement, 0);
		if (xmlElement == null)
		{
			throw new InvalidClientQueryException();
		}
		IQueryable queryable = ProcessQueryable(objQuery, xmlElement, proxyContext);
		XmlElement xmlElement2 = (XmlElement)expression.SelectSingleNode("cq:Test", ClientMethodsProcessor.NamespaceManager);
		XmlElement xmlElement3 = (XmlElement)xmlElement2.SelectSingleNode("cq:Body", ClientMethodsProcessor.NamespaceManager);
		if (xmlElement3 != null)
		{
			xmlElement3 = Utility.GetChildElement(xmlElement3, 0);
		}
		string text = null;
		XmlElement xmlElement4 = (XmlElement)xmlElement2.SelectSingleNode("cq:Parameters/cq:Parameter", ClientMethodsProcessor.NamespaceManager);
		if (xmlElement4 != null && xmlElement4.Attributes["Name"] != null)
		{
			text = xmlElement4.Attributes["Name"].Value;
		}
		if (xmlElement3 == null || string.IsNullOrEmpty(text))
		{
			throw new InvalidClientQueryException();
		}
		ParameterExpression parameterExpression = Expression.Parameter(queryable.ElementType, text);
		Expression expression2 = clientMethodsProcessor.GetExpression(xmlElement3, parameterExpression);
		return queryable.Provider.CreateQuery(Expression.Call(typeof(Queryable), "Where", new Type[1] { queryable.ElementType }, queryable.Expression, Expression.Lambda(expression2, parameterExpression)));
	}

	private IEnumerable ProcessWhereEnumerable(IEnumerable objEnum, XmlElement expression, ProxyContext proxyContext)
	{
		if (!(proxyContext.RequestProcessor is ClientMethodsProcessor requestProcessor))
		{
			throw new InvalidOperationException();
		}
		XmlElement objects = (XmlElement)expression.SelectSingleNode("cq:Object", ClientMethodsProcessor.NamespaceManager);
		if (objects == null)
		{
			throw new InvalidClientQueryException();
		}
		objects = Utility.GetChildElement(objects, 0);
		if (objects == null)
		{
			throw new InvalidClientQueryException();
		}
		objEnum = ProcessEnumerable(objEnum, objects, proxyContext);
		XmlElement test = (XmlElement)expression.SelectSingleNode("cq:Test", ClientMethodsProcessor.NamespaceManager);
		XmlElement filterBody = (XmlElement)test.SelectSingleNode("cq:Body", ClientMethodsProcessor.NamespaceManager);
		if (filterBody != null)
		{
			filterBody = Utility.GetChildElement(filterBody, 0);
		}
		string parName = null;
		XmlElement xePar = (XmlElement)test.SelectSingleNode("cq:Parameters/cq:Parameter", ClientMethodsProcessor.NamespaceManager);
		if (xePar != null && xePar.Attributes["Name"] != null)
		{
			parName = xePar.Attributes["Name"].Value;
		}
		if (filterBody == null || string.IsNullOrEmpty(parName) || proxyContext.RequestProcessor == null)
		{
			throw new InvalidClientQueryException();
		}
		foreach (object objChild in objEnum)
		{
			if (filterBody != null && !string.IsNullOrEmpty(parName))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary[parName] = objChild;
				object obj = requestProcessor.EvaluateExpressionWithContextParameters(filterBody, dictionary);
				if (obj == null || !(obj is bool))
				{
					throw new InvalidClientQueryException();
				}
				if (!(bool)obj)
				{
					continue;
				}
			}
			yield return objChild;
		}
	}

	private IQueryable ProcessOfTypeQueryable(IQueryable objQuery, XmlElement expression, ProxyContext proxyContext)
	{
		if (!(proxyContext.RequestProcessor is ClientMethodsProcessor))
		{
			throw new InvalidOperationException();
		}
		Type typeFromTypeOrTypeIdAttribute = Utility.GetTypeFromTypeOrTypeIdAttribute(expression, proxyContext.ServiceHost);
		XmlElement childElement = Utility.GetChildElement(expression, 0);
		if (childElement == null)
		{
			throw new InvalidClientQueryException();
		}
		IQueryable source = ProcessQueryable(objQuery, childElement, proxyContext);
		return ProcessOfTypeQueryable(source, typeFromTypeOrTypeIdAttribute);
	}

	private IQueryable ProcessOfTypeQueryable(IQueryable source, Type type)
	{
		return source.Provider.CreateQuery(Expression.Call(typeof(Queryable), "OfType", new Type[1] { type }, source.Expression));
	}

	private IEnumerable ProcessOfTypeEnumerable(IEnumerable objEnum, XmlElement expression, ProxyContext proxyContext)
	{
		if (!(proxyContext.RequestProcessor is ClientMethodsProcessor))
		{
			throw new InvalidOperationException();
		}
		Type typeFromTypeOrTypeIdAttribute = Utility.GetTypeFromTypeOrTypeIdAttribute(expression, proxyContext.ServiceHost);
		XmlElement childElement = Utility.GetChildElement(expression, 0);
		if (childElement == null)
		{
			throw new InvalidClientQueryException();
		}
		objEnum = ProcessEnumerable(objEnum, childElement, proxyContext);
		return ProcessOfTypeEnumerable(objEnum, typeFromTypeOrTypeIdAttribute);
	}

	private IEnumerable ProcessOfTypeEnumerable(IEnumerable objEnum, Type type)
	{
		foreach (object objChild in objEnum)
		{
			if (objChild != null && type.IsAssignableFrom(objChild.GetType()))
			{
				yield return objChild;
			}
		}
	}

	private IQueryable ProcessOrderByQueryable(IQueryable objQuery, XmlElement expression, Stack<XmlElement> expressions, ProxyContext proxyContext)
	{
		expressions.Push(expression);
		XmlElement xmlElement = (XmlElement)expression.SelectSingleNode("cq:Object", ClientMethodsProcessor.NamespaceManager);
		if (xmlElement == null)
		{
			throw new InvalidClientQueryException();
		}
		xmlElement = Utility.GetChildElement(xmlElement, 0);
		if (xmlElement == null)
		{
			throw new InvalidClientQueryException();
		}
		if (expression.Name == "OrderBy" || expression.Name == "OrderByDescending")
		{
			if (!(proxyContext.RequestProcessor is ClientMethodsProcessor clientMethodsProcessor))
			{
				throw new InvalidOperationException();
			}
			objQuery = ProcessQueryable(objQuery, xmlElement, proxyContext);
			foreach (XmlElement expression3 in expressions)
			{
				expression = expression3;
				XmlElement xmlElement2 = (XmlElement)expression.SelectSingleNode("cq:Test", ClientMethodsProcessor.NamespaceManager);
				XmlElement xmlElement3 = (XmlElement)xmlElement2.SelectSingleNode("cq:Body", ClientMethodsProcessor.NamespaceManager);
				if (xmlElement3 != null)
				{
					xmlElement3 = Utility.GetChildElement(xmlElement3, 0);
				}
				string text = null;
				XmlElement xmlElement4 = (XmlElement)xmlElement2.SelectSingleNode("cq:Parameters/cq:Parameter", ClientMethodsProcessor.NamespaceManager);
				if (xmlElement4 != null && xmlElement4.Attributes["Name"] != null)
				{
					text = xmlElement4.Attributes["Name"].Value;
				}
				if (xmlElement3 == null || string.IsNullOrEmpty(text))
				{
					throw new InvalidClientQueryException();
				}
				ParameterExpression parameterExpression = Expression.Parameter(objQuery.ElementType, text);
				Expression expression2 = clientMethodsProcessor.GetExpression(xmlElement3, parameterExpression);
				objQuery = objQuery.Provider.CreateQuery(Expression.Call(typeof(Queryable), expression.Name, new Type[2] { objQuery.ElementType, expression2.Type }, objQuery.Expression, Expression.Lambda(expression2, parameterExpression)));
			}
		}
		else
		{
			if (!(expression.Name == "ThenBy") && !(expression.Name == "ThenByDescending"))
			{
				throw new InvalidClientQueryException();
			}
			objQuery = ProcessOrderByQueryable(objQuery, xmlElement, expressions, proxyContext);
		}
		return objQuery;
	}

	private IEnumerable ProcessOrderByEnumerable(IEnumerable objEnum, XmlElement expression, Stack<XmlElement> expressions, ProxyContext proxyContext)
	{
		expressions.Push(expression);
		XmlElement objects = (XmlElement)expression.SelectSingleNode("cq:Object", ClientMethodsProcessor.NamespaceManager);
		if (objects == null)
		{
			throw new InvalidClientQueryException();
		}
		objects = Utility.GetChildElement(objects, 0);
		if (objects == null)
		{
			throw new InvalidClientQueryException();
		}
		if (expression.Name == "OrderBy" || expression.Name == "OrderByDescending")
		{
			ClientMethodsProcessor requestProcessor = proxyContext.RequestProcessor as ClientMethodsProcessor;
			if (requestProcessor == null)
			{
				throw new InvalidOperationException();
			}
			objEnum = ProcessEnumerable(objEnum, objects, proxyContext);
			foreach (XmlElement expression2 in expressions)
			{
				expression = expression2;
				XmlElement xmlElement = (XmlElement)expression.SelectSingleNode("cq:Test", ClientMethodsProcessor.NamespaceManager);
				XmlElement filterBody = (XmlElement)xmlElement.SelectSingleNode("cq:Body", ClientMethodsProcessor.NamespaceManager);
				if (filterBody != null)
				{
					filterBody = Utility.GetChildElement(filterBody, 0);
				}
				string parameterName = null;
				XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("cq:Parameters/cq:Parameter", ClientMethodsProcessor.NamespaceManager);
				if (xmlElement2 != null && xmlElement2.Attributes["Name"] != null)
				{
					parameterName = xmlElement2.Attributes["Name"].Value;
				}
				if (filterBody == null || string.IsNullOrEmpty(parameterName))
				{
					throw new InvalidClientQueryException();
				}
				objEnum = expression.Name switch
				{
					"OrderBy" => from object o in objEnum
						orderby EvaluateFilterBody(o, filterBody, parameterName, requestProcessor)
						select o, 
					"OrderByDescending" => from object o in objEnum
						orderby EvaluateFilterBody(o, filterBody, parameterName, requestProcessor) descending
						select o, 
					"ThenBy" => ((IOrderedEnumerable<object>)objEnum).ThenBy((object o) => EvaluateFilterBody(o, filterBody, parameterName, requestProcessor)), 
					"ThenByDescending" => ((IOrderedEnumerable<object>)objEnum).ThenByDescending((object o) => EvaluateFilterBody(o, filterBody, parameterName, requestProcessor)), 
					_ => throw new InvalidClientQueryException(), 
				};
			}
		}
		else
		{
			if (!(expression.Name == "ThenBy") && !(expression.Name == "ThenByDescending"))
			{
				throw new InvalidClientQueryException();
			}
			objEnum = ProcessOrderByEnumerable(objEnum, objects, expressions, proxyContext);
		}
		foreach (object item in objEnum)
		{
			yield return item;
		}
	}

	private object EvaluateFilterBody(object objChild, XmlElement filterBody, string parameterName, ClientMethodsProcessor requestProcessor)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary[parameterName] = objChild;
		return requestProcessor.EvaluateExpressionWithContextParameters(filterBody, dictionary);
	}

	internal IEnumerable Process(IEnumerable objEnum, ClientQueryableExpression expression, ProxyContext proxyContext)
	{
		if (expression == null)
		{
			throw new ArgumentNullException("expression");
		}
		IQueryable queryable = objEnum as IQueryable;
		if (expression is XmlClientQueryableExpression xmlClientQueryableExpression)
		{
			if (queryable != null)
			{
				return ProcessQueryable(queryable, xmlClientQueryableExpression.Element, proxyContext);
			}
			return ProcessEnumerable(objEnum, xmlClientQueryableExpression.Element, proxyContext);
		}
		if (expression is RestClientQueryableExpression expression2)
		{
			if (queryable != null)
			{
				return ProcessRestQueryable(queryable, expression2, proxyContext);
			}
			return ProcessRestEnumerable(objEnum, expression2, proxyContext);
		}
		throw new InvalidOperationException();
	}

	private IQueryable ProcessQueryable(IQueryable objQuery, XmlElement expression, ProxyContext proxyContext)
	{
		if (expression == null)
		{
			throw new InvalidClientQueryException();
		}
		switch (expression.Name)
		{
		case "Take":
			return ProcessTakeQueryable(objQuery, expression, proxyContext);
		case "OfType":
			return ProcessOfTypeQueryable(objQuery, expression, proxyContext);
		case "Where":
			return ProcessWhereQueryable(objQuery, expression, proxyContext);
		case "OrderBy":
		case "OrderByDescending":
		case "ThenBy":
		case "ThenByDescending":
			return ProcessOrderByQueryable(objQuery, expression, new Stack<XmlElement>(), proxyContext);
		case "QueryableObject":
			return objQuery;
		default:
			throw new InvalidClientQueryException();
		}
	}

	private IEnumerable ProcessEnumerable(IEnumerable objEnum, XmlElement expression, ProxyContext proxyContext)
	{
		if (expression == null)
		{
			throw new InvalidClientQueryException();
		}
		switch (expression.Name)
		{
		case "Take":
			return ProcessTakeEnumerable(objEnum, expression, proxyContext);
		case "OfType":
			return ProcessOfTypeEnumerable(objEnum, expression, proxyContext);
		case "Where":
			return ProcessWhereEnumerable(objEnum, expression, proxyContext);
		case "OrderBy":
		case "OrderByDescending":
		case "ThenBy":
		case "ThenByDescending":
			return ProcessOrderByEnumerable(objEnum, expression, new Stack<XmlElement>(), proxyContext);
		case "QueryableObject":
			return EnumerateChildItems(objEnum, proxyContext);
		default:
			throw new InvalidClientQueryException();
		}
	}

	internal IEnumerable EnumerateChildItems(IEnumerable objEnum, ProxyContext proxyContext)
	{
		foreach (object objChild in objEnum)
		{
			yield return objChild;
			OnChildItemEnumerated(objEnum, objChild, proxyContext);
		}
	}

	private IEnumerable ProcessRestEnumerable(IEnumerable objEnum, RestClientQueryableExpression expression, ProxyContext proxyContext)
	{
		if (objEnum == null)
		{
			throw new ArgumentNullException("objEnum");
		}
		if (expression == null)
		{
			throw new ArgumentNullException("expression");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		IEnumerable enumerable = EnumerateChildItems(objEnum, proxyContext);
		if (expression.OfTypeFilter != null)
		{
			enumerable = ProcessOfTypeEnumerable(enumerable, expression.OfTypeFilter);
		}
		if (expression.Filter != null)
		{
			enumerable = ProcessRestWhereEnumerable(enumerable, expression.Filter, proxyContext);
		}
		if (expression.OrderBys != null)
		{
			enumerable = ProcessRestOrderByEnumerable(enumerable, expression.OrderBys, proxyContext);
		}
		if (expression.Skip.HasValue)
		{
			enumerable = ProcessSkipEnumerable(enumerable, expression.Skip.Value, proxyContext);
		}
		if (expression.Take.HasValue)
		{
			enumerable = ProcessTakeEnumerable(enumerable, expression.Take.Value, proxyContext);
		}
		return enumerable;
	}

	private IQueryable ProcessRestQueryable(IQueryable objQuery, RestClientQueryableExpression expression, ProxyContext proxyContext)
	{
		if (objQuery == null)
		{
			throw new ArgumentNullException("objQuery");
		}
		if (expression == null)
		{
			throw new ArgumentNullException("expression");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (expression.OfTypeFilter != null)
		{
			objQuery = ProcessOfTypeQueryable(objQuery, expression.OfTypeFilter);
		}
		if (expression.Filter != null)
		{
			objQuery = ProcessRestWhereQueryable(objQuery, expression.Filter, proxyContext);
		}
		if (expression.OrderBys != null)
		{
			objQuery = ProcessRestOrderByQueryable(objQuery, expression.OrderBys, proxyContext);
		}
		if (expression.Skip.HasValue)
		{
			objQuery = ProcessSkipQueryable(objQuery, expression.Skip.Value);
		}
		if (expression.Take.HasValue)
		{
			objQuery = ProcessTakeQueryable(objQuery, expression.Take.Value);
		}
		return objQuery;
	}

	private IEnumerable ProcessRestWhereEnumerable(IEnumerable objEnum, EdmParserNode filter, ProxyContext proxyContext)
	{
		RESTfulExpressionEvaluator evaluator = new RESTfulExpressionEvaluator(proxyContext);
		foreach (object objChild in objEnum)
		{
			bool hasValue;
			object filterValue = evaluator.EvaluateExpressionInternal(objChild, filter, out hasValue);
			if (hasValue && Convert.ToBoolean(filterValue, CultureInfo.InvariantCulture))
			{
				yield return objChild;
			}
		}
	}

	private IQueryable ProcessRestWhereQueryable(IQueryable objQuery, EdmParserNode filter, ProxyContext proxyContext)
	{
		RESTfulExpressionEvaluator rESTfulExpressionEvaluator = new RESTfulExpressionEvaluator(proxyContext);
		ParameterExpression parameterExpression = Expression.Parameter(objQuery.ElementType, "p");
		Expression expression = rESTfulExpressionEvaluator.GetExpression(filter, parameterExpression);
		return objQuery.Provider.CreateQuery(Expression.Call(typeof(Queryable), "Where", new Type[1] { objQuery.ElementType }, objQuery.Expression, Expression.Lambda(expression, parameterExpression)));
	}

	private IEnumerable ProcessRestOrderByEnumerable(IEnumerable objEnum, IList<EdmParserNode> orderBys, ProxyContext proxyContext)
	{
		RESTfulExpressionEvaluator evaluator = new RESTfulExpressionEvaluator(proxyContext);
		foreach (var item in orderBys.Select((EdmParserNode o, int i) => new { o, i }))
		{
			EdmParserNode orderBy = item.o;
			if (item.i == 0)
			{
				if (orderBy.TokenType == Tokens.Asc)
				{
					objEnum = from object o in objEnum
						orderby evaluator.EvaluateExpressionInternalNullIfNotHasValue(o, orderBy.Exp1)
						select o;
					continue;
				}
				if (orderBy.TokenType != Tokens.Desc)
				{
					throw new InvalidOperationException();
				}
				objEnum = from object o in objEnum
					orderby evaluator.EvaluateExpressionInternalNullIfNotHasValue(o, orderBy.Exp1) descending
					select o;
			}
			else if (orderBy.TokenType == Tokens.Asc)
			{
				objEnum = ((IOrderedEnumerable<object>)objEnum).ThenBy((object o) => evaluator.EvaluateExpressionInternalNullIfNotHasValue(o, orderBy.Exp1));
			}
			else
			{
				if (orderBy.TokenType != Tokens.Desc)
				{
					throw new InvalidOperationException();
				}
				objEnum = ((IOrderedEnumerable<object>)objEnum).ThenByDescending((object o) => evaluator.EvaluateExpressionInternalNullIfNotHasValue(o, orderBy.Exp1));
			}
		}
		foreach (object item2 in objEnum)
		{
			yield return item2;
		}
	}

	private IQueryable ProcessRestOrderByQueryable(IQueryable objQuery, IList<EdmParserNode> orderBys, ProxyContext proxyContext)
	{
		RESTfulExpressionEvaluator rESTfulExpressionEvaluator = new RESTfulExpressionEvaluator(proxyContext);
		ParameterExpression parameterExpression = Expression.Parameter(objQuery.ElementType, "p");
		foreach (var item in orderBys.Select((EdmParserNode o2, int i) => new
		{
			o = o2,
			i = i
		}))
		{
			EdmParserNode o = item.o;
			Expression expression = rESTfulExpressionEvaluator.GetExpression(o.Exp1, parameterExpression);
			string methodName;
			if (item.i == 0)
			{
				if (o.TokenType == Tokens.Asc)
				{
					methodName = "OrderBy";
				}
				else
				{
					if (o.TokenType != Tokens.Desc)
					{
						throw new InvalidOperationException();
					}
					methodName = "OrderByDescending";
				}
			}
			else if (o.TokenType == Tokens.Asc)
			{
				methodName = "ThenBy";
			}
			else
			{
				if (o.TokenType != Tokens.Desc)
				{
					throw new InvalidOperationException();
				}
				methodName = "ThenByDescending";
			}
			objQuery = objQuery.Provider.CreateQuery(Expression.Call(typeof(Queryable), methodName, new Type[2] { objQuery.ElementType, expression.Type }, objQuery.Expression, Expression.Lambda(expression, parameterExpression)));
		}
		return objQuery;
	}

	protected internal virtual bool CustomWriteOnePropertyValueAsJson(JsonWriter writer, object obj, ClientQueryProperty field, ProxyContext proxyContext)
	{
		return false;
	}

	protected internal virtual bool WriteOnePropertyValueAsJson(JsonWriter writer, object obj, ClientQueryProperty field, ProxyContext proxyContext)
	{
		return false;
	}

	protected internal virtual bool HasProperty(string propName, bool valueObject)
	{
		return false;
	}

	internal bool HasProperty(string propName)
	{
		if (!HasProperty(propName, valueObject: true))
		{
			return HasProperty(propName, valueObject: false);
		}
		return true;
	}

	protected internal virtual bool ExcludeFromDefaultRetrieve(string propName)
	{
		return false;
	}

	protected static XmlNode GetArgument(XmlNodeList xmlargs, int i)
	{
		if (xmlargs == null)
		{
			throw new ArgumentNullException("xmlargs");
		}
		if (i < xmlargs.Count)
		{
			return xmlargs[i];
		}
		return null;
	}

	protected static ClientValue GetArgument(ClientValueCollection args, int i)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		return args.GetItemAtIndexOrDefaultValue(i);
	}

	protected void WriteQueryResult(JsonWriter writer, object obj, ClientObjectQuery objQuery, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (obj == null)
		{
			writer.WriteNullValue();
			return;
		}
		Type type = obj.GetType();
		ServerStub serverStub = ProxyMap.GetServerStub(type, proxyContext.ServiceHost);
		if (serverStub == null)
		{
			throw new ServerProxyNotFoundException(type);
		}
		serverStub.WriteAsJsonWithMonitoredScope(writer, obj, objQuery, proxyContext, MonitoredScopeType.Api);
	}

	protected virtual bool IsGetPropertyBlocked(string propName, ProxyContext proxyContext)
	{
		return false;
	}

	protected internal void CheckBlockedGetProperty(string propName, ProxyContext proxyContext)
	{
		if (IsGetPropertyBlocked(propName, proxyContext))
		{
			throw new ApiBlockedException(Resources.GetString("BlockedGetProperty", propName, ClientTypeName, TargetTypeId.ToString("B")));
		}
		if (proxyContext.ServiceHost.ShouldCheckRequiredResourceRight && TryGetPropertyInfo(propName, proxyContext, out var property))
		{
			CheckRequiredResourceRight(proxyContext, property.Name, property.RequiredRight);
		}
	}

	protected virtual bool IsSetPropertyBlocked(string propName, ProxyContext proxyContext)
	{
		return false;
	}

	protected internal void CheckBlockedSetProperty(string propName, ProxyContext proxyContext)
	{
		if (IsSetPropertyBlocked(propName, proxyContext))
		{
			throw new ApiBlockedException(Resources.GetString("BlockedSetProperty", propName, ClientTypeName, TargetTypeId.ToString("B")));
		}
		if (proxyContext.ServiceHost.ShouldCheckRequiredResourceRight && TryGetPropertyInfo(propName, proxyContext, out var property))
		{
			CheckRequiredResourceRight(proxyContext, property.Name, property.RequiredRight);
		}
	}

	protected virtual bool IsMethodBlocked(string methodName, ProxyContext proxyContext)
	{
		return false;
	}

	protected internal void CheckBlockedMethod(string methodName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (IsMethodBlocked(methodName, proxyContext))
		{
			throw new ApiBlockedException(Resources.GetString("BlockedMethod", methodName, ClientTypeName, TargetTypeId.ToString("B")));
		}
		if (proxyContext.OnlyAllowReadOperation)
		{
			MethodInformation method = null;
			if (TryGetMethodInfo(methodName, proxyContext, out method) && method.Name != ".ctor" && method.OperationType != OperationType.Read)
			{
				ClientServiceException ex = new ClientServiceException(Resources.GetString("HttpMethodNotMeetResourceRequirement", HttpContext.Current.Request.HttpMethod, methodName, method.OperationType.ToString()));
				ex.ErrorInformation = new ErrorInformation();
				ex.ErrorInformation.HttpStatusCode = HttpStatusCode.MethodNotAllowed;
				throw ex;
			}
		}
		if (proxyContext.ServiceHost.ShouldCheckRequiredResourceRight && TryGetMethodInfo(methodName, proxyContext, out var method2))
		{
			CheckRequiredResourceRight(proxyContext, method2.Name, method2.RequiredRight);
		}
	}

	private void CheckRequiredResourceRight(ProxyContext proxyContext, string memberName, ResourceRight right)
	{
		if (!proxyContext.ServiceHost.DoesRequestHaveRequiredResourceRight(right))
		{
			proxyContext.ServiceHost.SendTraceTag(2450439u, TraceLevel.Error, "The request does not have required permission to access {0}.{1}", TargetTypeScriptClientFullName, memberName);
			throw new UnauthorizedAccessException();
		}
	}

	protected internal virtual void OnQuerying(object obj, ClientQuery query, ClientQuery childItemQuery)
	{
	}

	protected internal virtual void OnRESTfulQuerying(object obj, RESTfulQuery query)
	{
	}

	protected virtual IEnumerable<MethodInformation> GetMethods(ProxyContext proxyContext)
	{
		return s_emptyMethodInfos;
	}

	internal Dictionary<string, InstanceAnnotationInformation> GetAllInstanceAnnotations(ProxyContext proxyContext)
	{
		Dictionary<string, InstanceAnnotationInformation> dictionary = m_allInstanceAnnotations;
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, InstanceAnnotationInformation>();
			foreach (InstanceAnnotationInformation instanceAnnotationInformation in GetInstanceAnnotationInformations(proxyContext))
			{
				dictionary[instanceAnnotationInformation.FullName] = instanceAnnotationInformation;
			}
			m_allInstanceAnnotations = dictionary;
		}
		return dictionary;
	}

	internal bool TryGetInstanceAnnotation(string name, ProxyContext proxyContext, out InstanceAnnotationInformation instanceAnnotation)
	{
		return GetAllInstanceAnnotations(proxyContext).TryGetValue(name, out instanceAnnotation);
	}

	protected virtual IEnumerable<InstanceAnnotationInformation> GetInstanceAnnotationInformations(ProxyContext proxyContext)
	{
		return s_emptyInstanceAnnotations;
	}

	protected internal virtual object GetInstanceAnnotation(object obj, string instanceAnnotationName, ProxyContext proxyContext)
	{
		throw new InvalidClientQueryException(Resources.GetString("ClientRequestFieldNotExist", instanceAnnotationName));
	}

	protected internal virtual void SetInstanceAnnotation(object target, string instanceAnnotationName, ClientValue value, ProxyContext proxyContext)
	{
		throw new InvalidClientQueryException(Resources.GetString("ClientRequestFieldNotExist", instanceAnnotationName));
	}

	protected virtual IEnumerable<PropertyInformation> GetProperties(ProxyContext proxyContext)
	{
		return s_emptyProperties;
	}

	protected internal virtual void SetProperty(object target, string propertyName, ClientValue value, ProxyContext proxyContext)
	{
		throw new InvalidClientQueryException(Resources.GetString("ClientRequestFieldNotExist", propertyName));
	}

	protected internal virtual object InvokeMethod(object target, string methodName, ClientValueCollection args, ProxyContext proxyContext, out bool isVoid)
	{
		throw new InvalidClientQueryException(Resources.GetString("ClientRequestMethodNotExist", methodName));
	}

	internal object InvokeMethodWithMonitoredScope(object target, string methodName, ClientValueCollection args, ProxyContext proxyContext, out bool isVoid)
	{
		using IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(TargetType, methodName);
		try
		{
			if (!TryGetMethodInfo(methodName, proxyContext, out var method))
			{
				throw new InvalidClientQueryException(Resources.GetString("ClientRequestMethodNotExist", methodName));
			}
			proxyContext.ServiceHost.AddResourceUsageHints(method.ResourceUsageHints);
			return InvokeMethod(target, methodName, args, proxyContext, out isVoid);
		}
		catch (Exception exception)
		{
			clientServiceMonitoredScope.LogException(exception);
			throw;
		}
	}

	protected internal virtual object InvokeConstructor(ClientValueCollection args, ProxyContext proxyContext)
	{
		throw new InvalidClientQueryException(Resources.GetString("ClientRequestConstructorNotExist", TargetTypeId.ToString("D")));
	}

	internal object InvokeConstructorWithMonitoredScope(ClientValueCollection args, ProxyContext proxyContext)
	{
		using IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(TargetType, "ctor");
		try
		{
			return InvokeConstructor(args, proxyContext);
		}
		catch (Exception exception)
		{
			clientServiceMonitoredScope.LogException(exception);
			throw;
		}
	}

	protected internal virtual object InvokeStaticMethod(string methodName, ClientValueCollection args, ProxyContext proxyContext, out bool isVoid)
	{
		throw new InvalidClientQueryException(Resources.GetString("ClientRequestMethodNotExist", methodName));
	}

	internal object InvokeStaticMethodWithMonitoredScope(string methodName, ClientValueCollection args, ProxyContext proxyContext, out bool isVoid)
	{
		using IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(TargetType, methodName);
		try
		{
			if (!TryGetMethodInfo(methodName, proxyContext, out var method))
			{
				throw new InvalidClientQueryException(Resources.GetString("ClientRequestMethodNotExist", methodName));
			}
			proxyContext.ServiceHost.AddResourceUsageHints(method.ResourceUsageHints);
			return InvokeStaticMethod(methodName, args, proxyContext, out isVoid);
		}
		catch (Exception exception)
		{
			clientServiceMonitoredScope.LogException(exception);
			throw;
		}
	}

	protected virtual string GetObjectETag(object value)
	{
		return null;
	}

	internal string GetObjectETagHttpHeaderValue(object value)
	{
		string objectETag = GetObjectETag(value);
		if (objectETag == null)
		{
			return null;
		}
		if (objectETag.IndexOf('"') >= 0)
		{
			throw new ClientServiceException();
		}
		return "\"" + objectETag + "\"";
	}

	protected internal virtual RESTfulQueryResult GetRESTfulQueryResult(object target, RESTfulQuery query)
	{
		return null;
	}

	protected virtual bool CustomWrite(object value, Uri path, ODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
	{
		return false;
	}

	protected internal virtual bool TryWriteToODataWriter(object value, Uri path, RESTfulODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
	{
		return false;
	}

	protected internal virtual void WriteCustomODataPayload(object value, RESTfulODataMessageWriter messageWriter)
	{
	}

	protected internal virtual bool TryGetObjectFromUrlPathSegment(object value, string pathSegment, ProxyContext proxyContext, out object result)
	{
		result = null;
		return false;
	}

	internal bool TryGetObjectFromUrlPathSegmentWithMonitoredScope(object value, string pathSegment, ProxyContext proxyContext, out object result)
	{
		using IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(TargetType, pathSegment);
		try
		{
			return TryGetObjectFromUrlPathSegment(value, pathSegment, proxyContext, out result);
		}
		catch (Exception exception)
		{
			clientServiceMonitoredScope.LogException(exception);
			throw;
		}
	}

	internal void Write(object value, Uri path, ODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (IsMonitoredScopeRemovalKillSwitchActive)
		{
			using (IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(TargetType, "_SerializeToOData"))
			{
				try
				{
					if (CustomWrite(value, path, writer, query, proxyContext))
					{
						if (IsFeed && query.InlineCount.HasValue && query.InlineCount.Value && !FeedCustomWriteSupportInlineCount)
						{
							proxyContext.ServiceHost.SendTraceTag(5592533u, TraceLevel.Warning, "The request specified $inlinecount but {0} does not support $inlinecount", TargetTypeScriptClientFullName);
						}
					}
					else if (IsFeed)
					{
						WriteAsFeed(value, writer, query, proxyContext);
					}
					else
					{
						WriteAsEntityWithMonitoredScope(value, path, writer, query, proxyContext, MonitoredScopeType.Default);
					}
					return;
				}
				catch (Exception exception)
				{
					clientServiceMonitoredScope.LogException(exception);
					throw;
				}
			}
		}
		if (CustomWrite(value, path, writer, query, proxyContext))
		{
			if (IsFeed && query.InlineCount.HasValue && query.InlineCount.Value && !FeedCustomWriteSupportInlineCount)
			{
				proxyContext.ServiceHost.SendTraceTag(35975176u, TraceLevel.Warning, "The request specified $inlinecount but {0} does not support $inlinecount", TargetTypeScriptClientFullName);
			}
		}
		else if (IsFeed)
		{
			WriteAsFeed(value, writer, query, proxyContext);
		}
		else
		{
			WriteAsEntityWithMonitoredScope(value, path, writer, query, proxyContext, MonitoredScopeType.Default);
		}
	}

	private void WriteAsFeed(object value, ODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		RESTfulQueryResult rESTfulQueryResult = GetRESTfulQueryResult(value, query);
		IEnumerable enumerable;
		if (rESTfulQueryResult == null)
		{
			OnRESTfulQuerying(value, query);
			enumerable = value as IEnumerable;
			if (enumerable != null)
			{
				RestClientQueryableExpression restClientQueryableExpression = query.QueryableExpression;
				if (restClientQueryableExpression == null)
				{
					restClientQueryableExpression = new RestClientQueryableExpression();
				}
				enumerable = Process(enumerable, restClientQueryableExpression, proxyContext);
			}
		}
		else
		{
			enumerable = rESTfulQueryResult;
		}
		ODataFeed val = new ODataFeed();
		val.Id = Utility.GetUniqueODataId();
		if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
		{
			JsonLightUtility.LightupJsonLightWriter(query, val, value, proxyContext);
		}
		if (enumerable != null && query.InlineCount.HasValue && query.InlineCount.Value)
		{
			if (rESTfulQueryResult != null && rESTfulQueryResult.InlineCount.HasValue)
			{
				val.Count = rESTfulQueryResult.InlineCount.Value;
			}
			else
			{
				long num = 0L;
				foreach (object item in enumerable)
				{
					if (item != null)
					{
						num++;
					}
				}
				val.Count = num;
			}
		}
		if (rESTfulQueryResult != null && !string.IsNullOrEmpty(rESTfulQueryResult.NextPageSkipToken))
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection["$skiptoken"] = rESTfulQueryResult.NextPageSkipToken;
			Uri currentRestUri = Utility.GetCurrentRestUri(proxyContext, nameValueCollection);
			val.NextPageLink = currentRestUri;
		}
		else if (rESTfulQueryResult != null && rESTfulQueryResult.NextLink != null)
		{
			val.NextPageLink = rESTfulQueryResult.NextLink;
		}
		writer.WriteStart(val);
		if (enumerable != null)
		{
			RESTfulQuery rESTfulQuery = new RESTfulQuery();
			rESTfulQuery.Expand = query.Expand;
			rESTfulQuery.Select = query.Select;
			foreach (object item2 in enumerable)
			{
				if (item2 != null)
				{
					ProxyMap.GetServerStub(item2.GetType(), proxyContext.ServiceHost)?.Write(item2, null, writer, rESTfulQuery, proxyContext);
				}
			}
		}
		writer.WriteEnd();
	}

	private void WriteAsEntityWithMonitoredScope(object value, Uri path, ODataWriter writer, RESTfulQuery query, ProxyContext proxyContext, MonitoredScopeType scopeType)
	{
		if (IsMonitoredScopeRemovalKillSwitchActive)
		{
			using (IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(TargetType, "_WriteAsEntity", scopeType))
			{
				try
				{
					WriteAsEntity(value, path, writer, query, proxyContext);
					return;
				}
				catch (Exception exception)
				{
					clientServiceMonitoredScope.LogException(exception);
					throw;
				}
			}
		}
		WriteAsEntity(value, path, writer, query, proxyContext);
	}

	private void WriteAsEntity(object value, Uri path, ODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		OnRESTfulQuerying(value, query);
		ODataEntry val = new ODataEntry();
		if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
		{
			JsonLightUtility.LightupJsonLightWriter((ODataItem)(object)val, value, proxyContext, null);
		}
		if (path == null)
		{
			if (IsMonitoredScopeRemovalKillSwitchActive)
			{
				using IClientServiceMonitoredScope clientServiceMonitoredScope = proxyContext.ServiceHost.CreateMonitoredScope(TargetType, "_GetObjectUrlPath", MonitoredScopeType.Default);
				try
				{
					path = GetObjectUrlPath(value);
				}
				catch (Exception exception)
				{
					clientServiceMonitoredScope.LogException(exception);
					throw;
				}
			}
			else
			{
				path = GetObjectUrlPath(value);
			}
		}
		if (path == null)
		{
			path = new Uri(TargetTypeScriptClientFullName + Guid.NewGuid().ToString(), UriKind.Relative);
		}
		val.Id = new Uri(proxyContext.ServiceHost.ServiceBaseUriWithPathPartition, path.ToString()).ToString();
		val.EditLink = path;
		val.TypeName = TargetTypeScriptClientFullName;
		if (ODataMetadataHelper.ShouldAddTypeNameAnnotation(proxyContext.MetadataLevel))
		{
			SerializationTypeNameAnnotation val2 = new SerializationTypeNameAnnotation();
			val2.TypeName = TargetTypeScriptClientFullName;
			((ODataAnnotatable)val).SetAnnotation<SerializationTypeNameAnnotation>(val2);
		}
		string text = null;
		if (IsMonitoredScopeRemovalKillSwitchActive)
		{
			using IClientServiceMonitoredScope clientServiceMonitoredScope2 = proxyContext.ServiceHost.CreateMonitoredScope(TargetType, "_GetETag", MonitoredScopeType.Default);
			try
			{
				text = GetObjectETagHttpHeaderValue(value);
			}
			catch (Exception exception2)
			{
				clientServiceMonitoredScope2.LogException(exception2);
				throw;
			}
		}
		else
		{
			text = GetObjectETagHttpHeaderValue(value);
		}
		if (!string.IsNullOrEmpty(text))
		{
			val.ETag = text;
		}
		if (IsMonitoredScopeRemovalKillSwitchActive)
		{
			using (proxyContext.CreatePerformanceMarkerScope(Utility.GetMonitoredScopeName(TargetType, "_WriteAsEntity")))
			{
				val.Properties = GetODataScalarProperties(value, query, proxyContext, includeExpandoField: true);
				writer.WriteStart(val);
				WriteNavigationProperties(value, path, writer, query, proxyContext);
				writer.WriteEnd();
				return;
			}
		}
		val.Properties = GetODataScalarProperties(value, query, proxyContext, includeExpandoField: true);
		writer.WriteStart(val);
		WriteNavigationProperties(value, path, writer, query, proxyContext);
		writer.WriteEnd();
	}

	internal void WriteNavigationProperties(object value, Uri path, ODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		foreach (PropertyInformation value2 in GetAllPropertyInfos(proxyContext).Values)
		{
			if (value2.IsStatic || (value2.PropertyODataType != ODataType.Entity && value2.PropertyODataType != ODataType.Feed) || !query.ShouldSelectProperty(value2.Name, ODataMetadataHelper.ShouldExcludeNavigationLinkFromDefaultRetrival(proxyContext.MetadataLevel)))
			{
				continue;
			}
			ODataNavigationLink val = new ODataNavigationLink();
			val.IsCollection = value2.PropertyODataType == ODataType.Feed;
			Uri uri = Utility.AppendRelativeUrl(path, value2.Name);
			val.Name = value2.Name;
			val.Url = uri;
			if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
			{
				val.AssociationLinkUrl = null;
			}
			writer.WriteStart(val);
			object obj = null;
			if (query.ShouldExpandProperty(value2.Name))
			{
				if (IsMonitoredScopeRemovalKillSwitchActive)
				{
					proxyContext.BeginPerformanceMarker(value2.Name);
					obj = GetProperty(value, value2.Name, proxyContext);
					proxyContext.EndPerformanceMarker(value2.Name);
				}
				else
				{
					obj = GetProperty(value, value2.Name, proxyContext);
				}
				if (obj != null)
				{
					ProxyMap.GetServerStub(obj.GetType(), proxyContext.ServiceHost)?.Write(obj, uri, writer, query.CreateQueryForProperty(value2.Name), proxyContext);
				}
			}
			writer.WriteEnd();
		}
	}

	internal void WriteNavigationProperties(object value, Uri path, RESTfulODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
	{
		foreach (PropertyInformation value2 in GetAllPropertyInfos(proxyContext).Values)
		{
			if (value2.IsStatic || (value2.PropertyODataType != ODataType.Entity && value2.PropertyODataType != ODataType.Feed) || !query.ShouldSelectProperty(value2.Name, ODataMetadataHelper.ShouldExcludeNavigationLinkFromDefaultRetrival(proxyContext.MetadataLevel)))
			{
				continue;
			}
			RESTfulODataNavigationLink rESTfulODataNavigationLink = new RESTfulODataNavigationLink();
			rESTfulODataNavigationLink.IsCollection = value2.PropertyODataType == ODataType.Feed;
			Uri uri = Utility.AppendRelativeUrl(path, value2.Name);
			rESTfulODataNavigationLink.Name = value2.Name;
			rESTfulODataNavigationLink.Url = uri;
			writer.WriteStart(rESTfulODataNavigationLink);
			object obj = null;
			if (query.ShouldExpandProperty(value2.Name))
			{
				if (IsMonitoredScopeRemovalKillSwitchActive)
				{
					proxyContext.BeginPerformanceMarker(value2.Name);
					obj = GetProperty(value, value2.Name, proxyContext);
					proxyContext.EndPerformanceMarker(value2.Name);
				}
				else
				{
					obj = GetProperty(value, value2.Name, proxyContext);
				}
				if (obj != null)
				{
					ServerStub serverStub = ProxyMap.GetServerStub(obj.GetType(), proxyContext.ServiceHost);
					if (serverStub != null)
					{
						if (proxyContext.ODataSerializer == null)
						{
							throw new InvalidOperationException();
						}
						proxyContext.ODataSerializer.Write(obj, serverStub, uri, writer, query.CreateQueryForProperty(value2.Name), proxyContext);
					}
				}
			}
			writer.WriteEnd();
		}
	}

	internal IEnumerable<ODataProperty> GetODataScalarProperties(object value, RESTfulQuery query, ProxyContext proxyContext, bool includeExpandoField)
	{
		IEnumerable<RESTfulODataProperty> clientServiceODataScalarProperties = GetClientServiceODataScalarProperties(value, query, proxyContext, includeExpandoField);
		return clientServiceODataScalarProperties.Select((RESTfulODataProperty p) => ODataConvert.ToODataProperty(p, proxyContext));
	}

	internal IEnumerable<RESTfulODataProperty> GetClientServiceODataScalarProperties(object value, RESTfulQuery query, ProxyContext proxyContext, bool includeExpandoField)
	{
		foreach (PropertyInformation propInfo in GetAllPropertyInfos(proxyContext).Values)
		{
			if (!propInfo.IsStatic && ODataUtility.IsScalarProperty(propInfo) && query.ShouldSelectProperty(propInfo.Name, propInfo.ExcludeFromDefaultRetrieval))
			{
				proxyContext.BeginPerformanceMarker(propInfo.Name);
				object propValue = GetProperty(value, propInfo.Name, proxyContext);
				proxyContext.EndPerformanceMarker(propInfo.Name);
				if (propValue == null && propInfo.PropertyODataType == ODataType.MultiValue && proxyContext.ServiceHost.IsFeatureEnabled(ClientServiceExpFeatureId.MultiValueNullToEmptyArray))
				{
					Type elementType = ExpressionUtility.GetElementType(propInfo.PropertyType);
					propValue = Array.CreateInstance(elementType, 0);
				}
				if (propInfo.RESTfulPropertyType != null)
				{
					propValue = Convert.ChangeType(propValue, propInfo.RESTfulPropertyType, CultureInfo.InvariantCulture);
				}
				yield return new RESTfulODataProperty
				{
					Name = propInfo.Name,
					Value = propValue
				};
			}
		}
		if (includeExpandoField)
		{
			proxyContext.BeginPerformanceMarker("_GetExpandoFieldNames");
			string[] fieldNames = GetExpandoFieldNames(value);
			proxyContext.EndPerformanceMarker("_GetExpandoFieldNames");
			if (fieldNames != null)
			{
				bool checkedGetFieldValue = false;
				try
				{
					string[] array = fieldNames;
					foreach (string fieldName in array)
					{
						string normalizedPropertyName = ODataUtility.NormalizePropertyName(fieldName);
						bool useNormalizedPropertyName = normalizedPropertyName != fieldName;
						if (!HasProperty(fieldName) && (!useNormalizedPropertyName || !HasProperty(normalizedPropertyName)) && (query.ShouldSelectProperty(fieldName) || (useNormalizedPropertyName && query.ShouldSelectProperty(normalizedPropertyName))))
						{
							if (!checkedGetFieldValue)
							{
								checkedGetFieldValue = true;
								CheckBlockedMethod("GetFieldValue", proxyContext);
							}
							proxyContext.BeginPerformanceMarker("Field " + fieldName);
							object fieldValue = GetExpandoFieldValue(value, fieldName);
							proxyContext.EndPerformanceMarker("Field " + fieldName);
							yield return new RESTfulODataProperty
							{
								Name = normalizedPropertyName,
								Value = fieldValue
							};
						}
					}
				}
				finally
				{
				}
			}
		}
		if (CollectionChildItemType != null && value is IEnumerable collection)
		{
			IEnumerable enu = EnumerateChildItems(collection, proxyContext);
			yield return new RESTfulODataProperty
			{
				Name = "Items",
				Value = enu,
				CollectionChildItemType = CollectionChildItemType
			};
		}
	}

	internal Dictionary<string, MethodInformation> GetAllMethodInfos(ProxyContext proxyContext)
	{
		Dictionary<string, MethodInformation> dictionary = m_allMethods;
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, MethodInformation>();
			foreach (MethodInformation method in GetMethods(proxyContext))
			{
				dictionary[method.Name] = method;
			}
			m_allMethods = dictionary;
		}
		return dictionary;
	}

	internal bool TryGetMethodInfo(string name, ProxyContext proxyContext, out MethodInformation method)
	{
		name = GetMemberName(name, proxyContext);
		return GetAllMethodInfos(proxyContext).TryGetValue(name, out method);
	}

	internal Dictionary<string, PropertyInformation> GetAllPropertyInfos(ProxyContext proxyContext)
	{
		Dictionary<string, PropertyInformation> dictionary = m_allProperties;
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, PropertyInformation>();
			foreach (PropertyInformation property in GetProperties(proxyContext))
			{
				dictionary[property.Name] = property;
			}
			m_allProperties = dictionary;
		}
		return dictionary;
	}

	internal bool TryGetPropertyInfo(string name, ProxyContext proxyContext, out PropertyInformation property)
	{
		name = GetMemberName(name, proxyContext);
		return GetAllPropertyInfos(proxyContext).TryGetValue(name, out property);
	}

	internal IDictionary<string, ServerStub> GetAllExtensionMethodTypes(ProxyContext proxyContext)
	{
		Dictionary<string, ServerStub> dictionary = m_extensionMethodTypes;
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, ServerStub>(StringComparer.OrdinalIgnoreCase);
			foreach (ServerStub serverStub in ProxyMap.GetServerStubs(proxyContext.ServiceHost))
			{
				foreach (MethodInformation value2 in serverStub.GetAllMethodInfos(proxyContext).Values)
				{
					if (value2.IsStatic && value2.RESTfulExtensionMethod && value2.Parameters.Count > 0 && value2.Parameters[0].ParameterType != null && value2.Parameters[0].ParameterType.IsAssignableFrom(TargetType))
					{
						if (dictionary.TryGetValue(value2.Name, out var value))
						{
							proxyContext.ServiceHost.SendTraceTag(5895822u, TraceLevel.Error, "Method {0} was defined as extension method of {1} in both {2} and {3}", value2.Name, value2.Parameters[0].ParameterType.FullName, value.TargetType.FullName, serverStub.TargetType.FullName);
						}
						else
						{
							dictionary[value2.Name] = serverStub;
						}
					}
				}
			}
			m_extensionMethodTypes = dictionary;
		}
		return dictionary;
	}

	protected string GetMemberName(string memberName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (proxyContext.CaseInsensitiveMemberName)
		{
			Dictionary<string, string> dictionary = m_memberNames;
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				foreach (string key in GetAllMethodInfos(proxyContext).Keys)
				{
					dictionary[key] = key;
				}
				foreach (string key2 in GetAllPropertyInfos(proxyContext).Keys)
				{
					dictionary[key2] = key2;
				}
				m_memberNames = dictionary;
			}
			if (dictionary.TryGetValue(memberName, out var value))
			{
				memberName = value;
			}
		}
		return memberName;
	}

	protected static void LogPoundPercentUnsafeAPIInvocation(ProxyContext proxyContext, string declaringTypeName, string methodInfo)
	{
		if (proxyContext != null && !string.IsNullOrEmpty(declaringTypeName) && !string.IsNullOrEmpty(methodInfo))
		{
			proxyContext.ServiceHost.SendTraceTag(19775762u, TraceLevel.Verbose, "PoundPercentUnsafeAPI invoked in CSOM layer - {0}::{1}", declaringTypeName, methodInfo);
		}
	}
}
