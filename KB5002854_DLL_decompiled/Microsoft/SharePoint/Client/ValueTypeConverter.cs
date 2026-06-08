using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Data.OData;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Client;

public abstract class ValueTypeConverter
{
	private static readonly InstanceAnnotationInformation[] s_emptyInstanceAnnotations = new InstanceAnnotationInformation[0];

	private Dictionary<string, InstanceAnnotationInformation> m_allInstanceAnnotations;

	private static readonly PropertyInformation[] s_emptyProperties = new PropertyInformation[0];

	private Dictionary<string, PropertyInformation> m_allProperties;

	private Dictionary<string, string> m_memberNames;

	protected internal virtual Type TargetType => null;

	protected internal virtual Type TargetBaseType => null;

	protected internal virtual string TargetTypeScriptClientFullName => null;

	protected internal virtual string TargetTypeAlias => null;

	protected internal virtual ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected internal virtual bool IsBeta => false;

	protected internal virtual bool ExcludedFromMetadataDocument => false;

	protected internal virtual bool IgnoreNullPropertiesFromResponse => false;

	protected internal virtual Type CollectionChildItemType => null;

	protected internal virtual string ChildItemsName => null;

	protected internal virtual object InitFromXml(object obj, XmlNode node, ProxyContext context)
	{
		return obj;
	}

	protected internal virtual object InitFrom(object target, NamedClientValueCollection values, ProxyContext proxyContext)
	{
		Dictionary<string, InstanceAnnotationInformation> allInstanceAnnotationInfos = GetAllInstanceAnnotationInfos(proxyContext);
		foreach (KeyValuePair<string, InstanceAnnotationInformation> item in allInstanceAnnotationInfos)
		{
			if (values.TryGetValue(item.Key, out var value))
			{
				SetInstanceAnnotation(target, item.Key, value, proxyContext);
			}
		}
		Dictionary<string, PropertyInformation> allPropertyInfos = GetAllPropertyInfos(proxyContext);
		foreach (KeyValuePair<string, PropertyInformation> item2 in allPropertyInfos)
		{
			if (!item2.Value.ReadOnly && (ODataUtility.IsScalarProperty(item2.Value) || item2.Value.PropertyType == typeof(Stream)) && values.TryGetValue(item2.Key, out var value2))
			{
				SetProperty(target, item2.Key, value2, proxyContext);
			}
		}
		if (CollectionChildItemType != null)
		{
			if (!(target is IList list))
			{
				proxyContext.ServiceHost.SendTraceTag(2158913u, TraceLevel.Warning, "The value converter for type {0} is applied to a non IList target. Its child items will not be de-serialized.", TargetTypeScriptClientFullName);
			}
			else
			{
				string name = ((ChildItemsName != null) ? ChildItemsName : "Items");
				if (values.TryGetValue(name, out var value3))
				{
					Type expectedType = typeof(List<object>).GetGenericTypeDefinition().MakeGenericType(CollectionChildItemType);
					object obj = value3.ConvertTo(expectedType);
					if (!(obj is IEnumerable enumerable))
					{
						proxyContext.ServiceHost.SendTraceTag(2158914u, TraceLevel.Verbose, "There are no child items to be de-serialized using value converter for type {0}.", TargetTypeScriptClientFullName);
					}
					else
					{
						foreach (object item3 in enumerable)
						{
							list.Add(item3);
						}
					}
				}
			}
		}
		return target;
	}

	protected internal virtual object CreateFromXml(XmlNode node, ProxyContext context)
	{
		return null;
	}

	protected internal virtual object CustomCreateFromXml(XmlNode node, ProxyContext context)
	{
		return null;
	}

	protected internal virtual object CreateFrom(NamedClientValueCollection values, ProxyContext context)
	{
		return null;
	}

	protected internal virtual object CustomCreateFrom(NamedClientValueCollection values, ProxyContext context)
	{
		return null;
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

	protected internal virtual void WriteAsJson(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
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
		if (!CustomWritePropertiesAsJson(writer, obj, proxyContext))
		{
			WritePropertiesAsJson(writer, obj, proxyContext);
		}
		if (CollectionChildItemType != null && obj is IEnumerable enumerable)
		{
			if (ChildItemsName == null)
			{
				writer.WriteName("_Child_Items_");
			}
			else
			{
				writer.WriteName(ChildItemsName);
			}
			writer.StartArrayScope();
			foreach (object item in enumerable)
			{
				DataConverter.WriteAsJson(writer, item, proxyContext);
			}
			writer.EndScope();
		}
		writer.EndScope();
	}

	protected internal virtual void WritePropertiesAsJson(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
	}

	protected internal virtual bool CustomWritePropertiesAsJson(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		return false;
	}

	internal Dictionary<string, InstanceAnnotationInformation> GetAllInstanceAnnotationInfos(ProxyContext proxyContext)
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

	protected internal virtual object GetInstanceAnnotation(object obj, string instanceAnnotationName, ProxyContext proxyContext)
	{
		throw new InvalidClientQueryException(Resources.GetString("ClientRequestFieldNotExist", instanceAnnotationName));
	}

	protected virtual IEnumerable<InstanceAnnotationInformation> GetInstanceAnnotationInformations(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		return s_emptyInstanceAnnotations;
	}

	protected internal virtual void SetInstanceAnnotation(object target, string instanceAnnotationName, ClientValue value, ProxyContext proxyContext)
	{
		throw new InvalidClientQueryException(Resources.GetString("ClientRequestFieldNotExist", instanceAnnotationName));
	}

	protected internal virtual void SetProperty(object target, string propertyName, ClientValue value, ProxyContext proxyContext)
	{
		throw new InvalidClientQueryException(Resources.GetString("ClientRequestFieldNotExist", propertyName));
	}

	protected virtual IEnumerable<PropertyInformation> GetProperties(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		return s_emptyProperties;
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

	protected string GetMemberName(string memberName, ProxyContext proxyContext)
	{
		if (proxyContext.CaseInsensitiveMemberName)
		{
			Dictionary<string, string> dictionary = m_memberNames;
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				foreach (string key in GetAllPropertyInfos(proxyContext).Keys)
				{
					dictionary[key] = key;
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

	internal ODataComplexValue GetODataValue(object value, ProxyContext proxyContext)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		ODataComplexValue val = new ODataComplexValue();
		val.Properties = GetODataProperties(value, proxyContext);
		val.TypeName = TargetTypeScriptClientFullName;
		return val;
	}

	private IEnumerable<ODataProperty> GetODataProperties(object value, ProxyContext proxyContext)
	{
		IEnumerable<PropertyInformation> propInfos = GetAllPropertyInfos(proxyContext).Values;
		foreach (PropertyInformation propInfo in propInfos)
		{
			object propValue = GetProperty(value, propInfo.Name, proxyContext);
			if (propValue == null && propInfo.PropertyODataType == ODataType.MultiValue)
			{
				if (propInfo.PropertyType.GetConstructor(Type.EmptyTypes) != null)
				{
					propValue = Activator.CreateInstance(propInfo.PropertyType);
				}
				else
				{
					Type elementType = ExpressionUtility.GetElementType(propInfo.PropertyType);
					propValue = Array.CreateInstance(elementType, 0);
				}
			}
			if (propInfo.RESTfulPropertyType != null)
			{
				propValue = Convert.ChangeType(propValue, propInfo.RESTfulPropertyType, CultureInfo.InvariantCulture);
			}
			ODataProperty val = new ODataProperty();
			val.Name = propInfo.Name;
			val.Value = ODataConvert.ToODataValue(propValue, proxyContext);
			yield return val;
		}
		if (CollectionChildItemType != null && value is IEnumerable collection)
		{
			ODataCollectionValue multiValue = ODataConvert.ToODataMultiValue(collection, CollectionChildItemType, proxyContext);
			string propName = ChildItemsName;
			if (propName == null)
			{
				propName = "Items";
			}
			ODataProperty val2 = new ODataProperty();
			val2.Name = propName;
			val2.Value = multiValue;
			yield return val2;
		}
	}
}
