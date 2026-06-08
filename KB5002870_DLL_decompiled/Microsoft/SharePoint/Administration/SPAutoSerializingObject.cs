using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("7BC1EAC1-BD03-4fcb-9F87-F97A8D8F45F8")]
[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public abstract class SPAutoSerializingObject
{
	private const BindingFlags BindFlags = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	[NonSerialized]
	internal SPPersistedObject m_ContainingObject;

	internal static Type s_PreviousVersionAutoserializingType;

	internal static Type s_PreviousVersionPersistedObjectType;

	internal static SPVolatileCache<Type, Dictionary<string, FieldInfo>> s_PersistedFieldsMap = new SPVolatileCache<Type, Dictionary<string, FieldInfo>>();

	internal static readonly Guid s_SPEED_ConfigCache_traceSPAutoSerializingObjectOnDeserializationKillSwitch = new Guid("4e00393c-d795-4070-ad0c-0da1b924875e");

	private static object s_TypeLoaderInitializationLock = new object();

	private static SPVolatileCache<Type, Type> s_TypesLoaded = new SPVolatileCache<Type, Type>("Type Loader Cache");

	internal static readonly Guid s_SPEED_ConfigCache_traceGetInstanceFromTypeKillSwitch = new Guid("3efa2052-aba8-426e-ad66-443a292567ac");

	public Hashtable UpgradedPersistedProperties
	{
		get
		{
			if (m_ContainingObject == null)
			{
				return null;
			}
			return m_ContainingObject.m_UpgradedPersistedFields;
		}
	}

	private static bool IsPreviousVersionAutoserializingType(Type type)
	{
		if (s_PreviousVersionAutoserializingType == null)
		{
			try
			{
				string typeName = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.Administration.SPAutoSerializingObject, Microsoft.SharePoint, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[2]
				{
					SPConstant.WSSv3StartBuildVersion,
					"71e9bce111e9429c"
				});
				s_PreviousVersionAutoserializingType = Type.GetType(typeName);
			}
			catch (FileLoadException)
			{
			}
		}
		if (s_PreviousVersionAutoserializingType != null)
		{
			return type.IsSubclassOf(s_PreviousVersionAutoserializingType);
		}
		return false;
	}

	private static bool IsPreviousVersionPersistedObjectType(Type type)
	{
		if (s_PreviousVersionPersistedObjectType == null)
		{
			try
			{
				string typeName = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.Administration.SPPersistedObject, Microsoft.SharePoint, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[2]
				{
					SPConstant.WSSv3StartBuildVersion,
					"71e9bce111e9429c"
				});
				s_PreviousVersionPersistedObjectType = Type.GetType(typeName);
			}
			catch (FileLoadException)
			{
			}
		}
		if (s_PreviousVersionPersistedObjectType != null)
		{
			return type.IsSubclassOf(s_PreviousVersionPersistedObjectType);
		}
		return false;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
	protected SPAutoSerializingObject()
	{
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected virtual void OnDeserialization()
	{
	}

	internal void OnDeserializationWithTrace()
	{
		if (!SPKillSwitch.IsActivated(s_SPEED_ConfigCache_traceSPAutoSerializingObjectOnDeserializationKillSwitch, "08/06/2016", "traceSPAutoSerializingObjectOnDeserialization"))
		{
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(19769370u), ULSCat.msoulscat_WSS_Topology, TraceSeverity.Verbose, string.Format(CultureInfo.InvariantCulture, "SPAutoSerializingObject.OnDeserialization: [{0}]", new object[1] { GetType().FullName })))
			{
				OnDeserialization();
				return;
			}
		}
		OnDeserialization();
	}

	protected internal virtual void UpdateParent()
	{
		m_ContainingObject.Update();
	}

	internal Dictionary<string, FieldInfo> GetPersistedFields()
	{
		Dictionary<string, FieldInfo> retval = null;
		Type type = GetType();
		if (!s_PersistedFieldsMap.TryGetValue(type, out retval))
		{
			retval = new Dictionary<string, FieldInfo>();
			AppendTypeFields(type, retval);
			s_PersistedFieldsMap[type] = retval;
		}
		return retval;
	}

	private void AppendTypeFields(Type type, Dictionary<string, FieldInfo> retval)
	{
		FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			Attribute customAttribute = Attribute.GetCustomAttribute(fieldInfo, typeof(PersistedAttribute), inherit: true);
			if (customAttribute != null)
			{
				if (retval.ContainsKey(fieldInfo.Name))
				{
					ULS.SendTraceTag(1647392874u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Found existing key {0} for type {1} at {2}. ", fieldInfo.Name, type.ToString(), Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected));
				}
				retval.Add(fieldInfo.Name, fieldInfo);
			}
		}
		if (type.BaseType != null)
		{
			AppendTypeFields(type.BaseType, retval);
		}
	}

	internal XmlDocument GetStateXml()
	{
		return GetStateXml(isDemote: false);
	}

	internal XmlDocument GetStateXml(bool isDemote)
	{
		SPPersistedObject sPPersistedObject = this as SPPersistedObject;
		if (sPPersistedObject != null)
		{
			sPPersistedObject.m_Dependencies = new List<Guid>();
			sPPersistedObject.m_ContainingObject = sPPersistedObject;
		}
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement parent = xmlDocument.CreateElement(SPConstants.SerializedObjectElement);
		xmlDocument.AppendChild(parent);
		parent.SetAttribute(SPConstants.SerializedFieldType, GetType().AssemblyQualifiedName);
		Dictionary<string, FieldInfo> persistedFields = GetPersistedFields();
		foreach (KeyValuePair<string, FieldInfo> item in persistedFields)
		{
			PersistedAttribute persistedAttribute = (PersistedAttribute)Attribute.GetCustomAttribute(item.Value, typeof(PersistedAttribute), inherit: true);
			if (!isDemote || persistedAttribute.DemoteType != PersistedAttributeDemoteType.None)
			{
				SerializeBasicObject(item.Value.Name, item.Value.GetValue(this), ref parent);
			}
		}
		return xmlDocument;
	}

	internal void SetStateXml(XmlDocument value)
	{
		SetStateXml(value, bResolveMissingTypes: false);
	}

	internal void SetStateXml(XmlDocument value, bool bResolveMissingTypes)
	{
		SetStateXml(value.DocumentElement.ChildNodes, isMerge: false, bResolveMissingTypes);
		try
		{
			ULSTraceLevel level = ULSTraceLevel.VerboseEx;
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ConfigCache, level))
			{
				XmlDocument stateXml = GetStateXml(isDemote: false);
				if (value.DocumentElement.OuterXml != stateXml.DocumentElement.OuterXml)
				{
					ULS.SendTraceTag(8128273u, ULSCat.msoulscat_WSS_ConfigCache, level, "Reserialized XML document not equal to original XML source: old [{0}] != new [{1}]", value.DocumentElement.OuterXml, stateXml.DocumentElement.OuterXml);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8128274u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPAutoSerializingObject.SetStateXml validation code threw an exception: {0}", ex.ToString());
		}
	}

	internal void SetStateXml(XmlNodeList childNodes)
	{
		SetStateXml(childNodes, isMerge: false, bResolveMissingTypes: false);
	}

	internal void SetStateXml(XmlNodeList childNodes, bool isMerge, bool bResolveMissingTypes)
	{
		Dictionary<string, FieldInfo> persistedFields = GetPersistedFields();
		foreach (XmlElement childNode in childNodes)
		{
			string attribute = childNode.GetAttribute(SPConstants.SerializedFieldName);
			if (!persistedFields.TryGetValue(attribute, out var value))
			{
				ULS.SendTraceTag(943208307u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The {0} field in the {1} class has been deleted.  The old value will be preserved in the UpgradedPersistedFields collection under the {0} key.  Consider writing upgrade code to copy this value to a new location.", new object[2]
				{
					attribute,
					GetType().ToString()
				}));
				if (UpgradedPersistedProperties != null)
				{
					UpgradedPersistedProperties[attribute] = childNode.OuterXml;
				}
				continue;
			}
			PersistedAttribute persistedAttribute = (PersistedAttribute)Attribute.GetCustomAttribute(value, typeof(PersistedAttribute), inherit: true);
			if (isMerge && persistedAttribute.MergeType == PersistedAttributeMergeType.NonMerge)
			{
				continue;
			}
			object obj = DeserializeBasicObject(childNode, isMerge, bResolveMissingTypes);
			if (isMerge && (obj == null || obj is SPPersistedObject))
			{
				ULS.SendTraceTag(1953194337u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Not merging field {0} because the source is either null or a SPPersistedObject.", new object[1] { attribute }));
				continue;
			}
			if (obj != null && obj.GetType() != value.FieldType && !obj.GetType().IsSubclassOf(value.FieldType))
			{
				ULS.SendTraceTag(943208308u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The type of the {0} field in the {1} class has changed.  The old value will be preserved in the UpgradedPersistedFields collection of this object under the {0} key.  Consider writing upgrade code to translate this value to the new type and store it in the field.  The value of the field has been set to null.", new object[2]
				{
					attribute,
					GetType().ToString()
				}));
				if (UpgradedPersistedProperties != null)
				{
					UpgradedPersistedProperties[attribute] = obj;
				}
				obj = null;
			}
			if (isMerge && obj == null)
			{
				continue;
			}
			if (isMerge && value.GetValue(this) != null)
			{
				if (IsTypeIDictionary(obj.GetType()))
				{
					CopyIDictionary(value.GetValue(this) as IDictionary, obj as IDictionary);
					continue;
				}
				if (IsTypeIList(obj.GetType()))
				{
					CopyIList(value.GetValue(this) as IList, obj as IList);
					continue;
				}
				if (IsTypeICollection(obj.GetType(), typeof(int)))
				{
					CopyICollection(value.GetValue(this) as ICollection<int>, obj as IEnumerable<int>);
					continue;
				}
				if (IsTypeICollection(obj.GetType(), typeof(string)))
				{
					CopyICollection(value.GetValue(this) as ICollection<string>, obj as IEnumerable<string>);
					continue;
				}
				if (IsTypeICollection(obj.GetType(), typeof(Guid)))
				{
					CopyICollection(value.GetValue(this) as ICollection<Guid>, obj as IEnumerable<Guid>);
					continue;
				}
			}
			value.SetValue(this, obj, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, CultureInfo.InvariantCulture);
		}
	}

	internal void SetStateXmlNew(IEnumerable<XElement> childNodes, bool isMerge, bool bResolveMissingTypes)
	{
		Dictionary<string, FieldInfo> persistedFields = GetPersistedFields();
		foreach (XElement childNode in childNodes)
		{
			string value = childNode.Attribute(SPConstants.SerializedFieldName).Value;
			if (!persistedFields.TryGetValue(value, out var value2))
			{
				ULS.SendTraceTag(8128275u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The {0} field in the {1} class has been deleted.  The old value will be preserved in the UpgradedPersistedFields collection under the {0} key.  Consider writing upgrade code to copy this value to a new location.", new object[2]
				{
					value,
					GetType().ToString()
				}));
				if (UpgradedPersistedProperties != null)
				{
					UpgradedPersistedProperties[value] = childNode.ToString(SaveOptions.DisableFormatting);
				}
				continue;
			}
			if (isMerge)
			{
				PersistedAttribute persistedAttribute = (PersistedAttribute)Attribute.GetCustomAttribute(value2, typeof(PersistedAttribute), inherit: true);
				if (persistedAttribute.MergeType == PersistedAttributeMergeType.NonMerge)
				{
					continue;
				}
			}
			object obj = DeserializeBasicObjectNew(childNode, isMerge, bResolveMissingTypes);
			if (isMerge && (obj == null || obj is SPPersistedObject))
			{
				ULS.SendTraceTag(8128276u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Not merging field {0} because the source is either null or a SPPersistedObject.", new object[1] { value }));
				continue;
			}
			if (obj != null && obj.GetType() != value2.FieldType && !obj.GetType().IsSubclassOf(value2.FieldType))
			{
				ULS.SendTraceTag(8128277u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The type of the {0} field in the {1} class has changed.  The old value will be preserved in the UpgradedPersistedFields collection of this object under the {0} key.  Consider writing upgrade code to translate this value to the new type and store it in the field.  The value of the field has been set to null.", new object[2]
				{
					value,
					GetType().ToString()
				}));
				if (UpgradedPersistedProperties != null)
				{
					UpgradedPersistedProperties[value] = obj;
				}
				obj = null;
			}
			if (isMerge && obj == null)
			{
				continue;
			}
			if (isMerge && value2.GetValue(this) != null)
			{
				if (IsTypeIDictionary(obj.GetType()))
				{
					CopyIDictionary(value2.GetValue(this) as IDictionary, obj as IDictionary);
					continue;
				}
				if (IsTypeIList(obj.GetType()))
				{
					CopyIList(value2.GetValue(this) as IList, obj as IList);
					continue;
				}
				if (IsTypeICollection(obj.GetType(), typeof(int)))
				{
					CopyICollection(value2.GetValue(this) as ICollection<int>, obj as IEnumerable<int>);
					continue;
				}
				if (IsTypeICollection(obj.GetType(), typeof(string)))
				{
					CopyICollection(value2.GetValue(this) as ICollection<string>, obj as IEnumerable<string>);
					continue;
				}
				if (IsTypeICollection(obj.GetType(), typeof(Guid)))
				{
					CopyICollection(value2.GetValue(this) as ICollection<Guid>, obj as IEnumerable<Guid>);
					continue;
				}
			}
			value2.SetValue(this, obj, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, CultureInfo.InvariantCulture);
		}
	}

	internal static SPAutoSerializingObject GetInstanceFromType(Type type, string typename)
	{
		if (!type.IsSubclassOf(typeof(SPAutoSerializingObject)))
		{
			ULS.SendTraceTag(845248627u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetInstanceFromType is called with an invalid type: {0}. One possible cause is a bad type conversion from {1}.  This message may be expected if a type has been deleted as part of an upgrade.  In this case, an upgrade action may be written to removed the obsolete object from the database.", type.AssemblyQualifiedName, typename);
			return null;
		}
		ConstructorInfo constructor = type.GetConstructor(new Type[0]);
		if (constructor == null)
		{
			throw new MissingMethodException(SPResource.GetString("DefaultConstructorRequired", type.ToString()));
		}
		SPAutoSerializingObject result = null;
		bool flag = !s_TypesLoaded.ContainsKey(type);
		using (new SPLoggingLockTag(8128278u, flag ? s_TypeLoaderInitializationLock : new object()))
		{
			try
			{
				try
				{
					if (!s_TypesLoaded.ContainsKey(type))
					{
						s_TypesLoaded[type] = type;
					}
					new PermissionSet(PermissionState.Unrestricted).Assert();
					if (!SPKillSwitch.IsActivated(s_SPEED_ConfigCache_traceGetInstanceFromTypeKillSwitch, "08/09/2016", "traceGetInstanceFromType"))
					{
						using (new SPMonitoredScope(TaggingUtilities.ReserveTag(19769371u), ULSCat.msoulscat_WSS_ConfigCache, TraceSeverity.Verbose, string.Format(CultureInfo.InvariantCulture, "SPAutoSerializingObject.GetInstanceFromType: [{0}]", new object[1] { typename })))
						{
							result = (SPAutoSerializingObject)constructor.Invoke(new object[0]);
						}
					}
					else
					{
						result = (SPAutoSerializingObject)constructor.Invoke(new object[0]);
					}
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			catch
			{
				throw;
			}
		}
		return result;
	}

	private void SerializeBasicObject(string name, object value, ref XmlElement parent)
	{
		XmlElement xmlElement;
		if (value == null)
		{
			xmlElement = parent.OwnerDocument.CreateElement(SPConstants.SerializedFieldElement);
			if (name != null)
			{
				xmlElement.SetAttribute(SPConstants.SerializedFieldName, name);
			}
			xmlElement.SetAttribute(SPConstants.SerializedFieldType, SPConstants.NullTypeValue);
			parent.AppendChild(xmlElement);
			return;
		}
		Type type = value.GetType();
		if (type.Namespace == "System")
		{
			xmlElement = parent.OwnerDocument.CreateElement(SPConstants.SerializedSystemFieldElement);
			xmlElement.SetAttribute(SPConstants.SerializedFieldType, type.Name);
		}
		else
		{
			xmlElement = parent.OwnerDocument.CreateElement(SPConstants.SerializedFieldElement);
			xmlElement.SetAttribute(SPConstants.SerializedFieldType, type.AssemblyQualifiedName);
		}
		if (name != null)
		{
			xmlElement.SetAttribute(SPConstants.SerializedFieldName, name);
		}
		if (type.IsPrimitive || type == typeof(string) || type == typeof(Guid) || type == typeof(Version) || type.IsEnum)
		{
			xmlElement.InnerText = Convert.ToString(value, CultureInfo.InvariantCulture);
		}
		else if (type.IsSubclassOf(typeof(Type)))
		{
			xmlElement.InnerText = SPTypeSerializer.SerializeType(value as Type);
		}
		else if (type == typeof(TimeSpan))
		{
			xmlElement.InnerText = Convert.ToString(((TimeSpan)value).Ticks, CultureInfo.InvariantCulture);
		}
		else if (type == typeof(DateTime))
		{
			xmlElement.InnerText = ((DateTime)value).ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
		}
		else if (type == typeof(Uri))
		{
			xmlElement.InnerText = (value as Uri).OriginalString;
		}
		else if (type.IsSubclassOf(typeof(SPPersistedObject)))
		{
			SPPersistedObject sPPersistedObject = value as SPPersistedObject;
			xmlElement.InnerText = Convert.ToString(sPPersistedObject.Id, CultureInfo.InvariantCulture);
			if (sPPersistedObject.ParentId != m_ContainingObject.Id)
			{
				m_ContainingObject.m_Dependencies.Add(sPPersistedObject.Id);
			}
		}
		else if (type.IsSubclassOf(typeof(SPAutoSerializingObject)))
		{
			SPAutoSerializingObject sPAutoSerializingObject = value as SPAutoSerializingObject;
			sPAutoSerializingObject.m_ContainingObject = m_ContainingObject;
			xmlElement.AppendChild(parent.OwnerDocument.ImportNode(sPAutoSerializingObject.GetStateXml().DocumentElement, deep: true));
		}
		else if (type.IsArray)
		{
			foreach (object item in value as Array)
			{
				SerializeBasicObject(null, item, ref xmlElement);
			}
		}
		else if (IsTypeIList(type))
		{
			foreach (object item2 in value as IList)
			{
				SerializeBasicObject(null, item2, ref xmlElement);
			}
		}
		else if (IsTypeIDictionary(type))
		{
			foreach (DictionaryEntry item3 in value as IDictionary)
			{
				SerializeBasicObject(null, item3.Key, ref xmlElement);
				SerializeBasicObject(null, item3.Value, ref xmlElement);
			}
		}
		else if (IsTypeICollection(type, typeof(int)))
		{
			foreach (int item4 in value as ICollection<int>)
			{
				SerializeBasicObject(null, item4, ref xmlElement);
			}
		}
		else if (IsTypeICollection(type, typeof(string)))
		{
			foreach (string item5 in value as ICollection<string>)
			{
				SerializeBasicObject(null, item5, ref xmlElement);
			}
		}
		else
		{
			if (!IsTypeICollection(type, typeof(Guid)))
			{
				throw new InvalidOperationException(SPResource.GetString("UnsupportedDeserializationType", type.ToString()));
			}
			foreach (Guid item6 in value as ICollection<Guid>)
			{
				SerializeBasicObject(null, item6, ref xmlElement);
			}
		}
		parent.AppendChild(xmlElement);
	}

	private Type DoAutoUpgradePersistedObjectType(Type type, string typeName)
	{
		if (type == null)
		{
			SPPersistedObject sPPersistedObject = this as SPPersistedObject;
			SPConfigurationDatabase configurationDatabase;
			if (sPPersistedObject != null)
			{
				configurationDatabase = sPPersistedObject.ConfigurationDatabase;
			}
			else
			{
				configurationDatabase = m_ContainingObject.ConfigurationDatabase;
			}
			if (configurationDatabase != null)
			{
				type = configurationDatabase.FindUpgradeConvertedType(typeName);
				if (type != null)
				{
					ULS.SendTraceTag(1702441330u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "type name [{0}] was not found on the local machine, and apparently it has been renamed to type [{1}].", typeName, type);
				}
			}
			return type;
		}
		if (IsTypeIDictionary(type))
		{
			type = AutoUpgradeGenericTypesInDictionary(type);
		}
		else if (IsTypeIList(type))
		{
			if (type.IsGenericType)
			{
				Type[] genericArguments = type.GetGenericArguments();
				Type type2 = SPTypeSerializer.LoadNewestVersionOfType(genericArguments[0].GUID, genericArguments[0].AssemblyQualifiedName);
				if (type2 != null)
				{
					ULS.SendTraceTag(1635149163u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "A newer dll with type, {0}, was found on the local machine.  An SPAutoSerializing object from the previous version has been automatically upgraded into the new type.", typeName);
					genericArguments[0] = type2;
					type = type.GetGenericTypeDefinition().MakeGenericType(genericArguments);
				}
			}
		}
		else if (type.IsEnum || IsPreviousVersionPersistedObjectType(type) || IsPreviousVersionAutoserializingType(type))
		{
			Type type3 = SPTypeSerializer.LoadNewestVersionOfType(type.GUID, typeName);
			if (type3 != null)
			{
				ULS.SendTraceTag(1635149164u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "A newer dll with type, {0}, was found on the local machine.  An SPAutoSerializing object from the previous version has been automatically upgraded into the new type.", typeName);
				type = type3;
			}
		}
		return type;
	}

	private Type AutoUpgradeGenericTypesInDictionary(Type type)
	{
		if (IsTypeIDictionary(type) && type.IsGenericType)
		{
			Type[] genericArguments = type.GetGenericArguments();
			Type type2 = SPTypeSerializer.LoadNewestVersionOfType(genericArguments[0].GUID, genericArguments[0].AssemblyQualifiedName);
			Type type3 = genericArguments[1];
			if (IsTypeIDictionary(genericArguments[1]))
			{
				if (genericArguments[1].IsGenericType)
				{
					type3 = AutoUpgradeGenericTypesInDictionary(genericArguments[1]);
				}
			}
			else
			{
				type3 = SPTypeSerializer.LoadNewestVersionOfType(genericArguments[1].GUID, genericArguments[1].AssemblyQualifiedName);
			}
			if (type2 != null)
			{
				ULS.SendTraceTag(1635149165u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "A newer dll with type, {0}, was found on the local machine.  An SPAutoSerializing object from the previous version has been automatically upgraded into the new type.", genericArguments[0].AssemblyQualifiedName);
				genericArguments[0] = type2;
			}
			if (type3 != null)
			{
				ULS.SendTraceTag(1635149166u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "A newer dll with type, {0}, was found on the local machine.  An SPAutoSerializing object from the previous version has been automatically upgraded into the new type.", genericArguments[1].AssemblyQualifiedName);
				genericArguments[1] = type3;
			}
			type = type.GetGenericTypeDefinition().MakeGenericType(genericArguments);
		}
		return type;
	}

	private object DeserializeBasicObject(XmlElement xmlValue, bool isMerge, bool bResolveMissingTypes)
	{
		object obj = null;
		if (xmlValue == null)
		{
			throw new ArgumentNullException("xmlValue");
		}
		string text = xmlValue.GetAttribute(SPConstants.SerializedFieldType);
		if (text == SPConstants.NullTypeValue)
		{
			return null;
		}
		if (xmlValue.Name == SPConstants.SerializedSystemFieldElement)
		{
			text = "System." + text;
		}
		Type type = Type.GetType(text);
		if (type == null && text == "System.Uri")
		{
			type = typeof(Uri);
		}
		if (bResolveMissingTypes)
		{
			type = DoAutoUpgradePersistedObjectType(type, text);
		}
		if (type == null)
		{
			ULS.SendTraceTag(946108729u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An {0} object is referencing the {1} type, which cannot be located on the server, {2}.  This is expected if the the type has been uninstalled.  If the type is only be available on another machine, this object should not be updated on this machine.  If it is, all values with the named type will be set to null and the old value will be stored in the UpgradedPersistedFields collection under the {3} key.  ", GetType().FullName, text, Environment.MachineName, text);
			UpgradedPersistedProperties[text] = xmlValue.OuterXml;
			return null;
		}
		if (type == typeof(string))
		{
			obj = xmlValue.InnerText;
		}
		else if (type.IsPrimitive)
		{
			object[] parameters = new object[2]
			{
				xmlValue.InnerText,
				CultureInfo.InvariantCulture
			};
			Type[] types = new Type[2]
			{
				typeof(string),
				typeof(CultureInfo)
			};
			MethodInfo method = type.GetMethod("Parse", types);
			if (method == null)
			{
				parameters = new object[1] { xmlValue.InnerText };
				Type[] types2 = new Type[1] { typeof(string) };
				method = type.GetMethod("Parse", types2);
			}
			if (method != null)
			{
				obj = method.Invoke(null, parameters);
			}
		}
		else if (type == typeof(Guid))
		{
			obj = new Guid(xmlValue.InnerText);
		}
		else if (type.IsSubclassOf(typeof(Type)))
		{
			obj = SPTypeSerializer.DeserializeType(xmlValue.InnerText, Guid.Empty, bResolveMissingTypes);
		}
		else if (type == typeof(TimeSpan))
		{
			obj = TimeSpan.FromTicks(Convert.ToInt64(xmlValue.InnerText, CultureInfo.InvariantCulture));
		}
		else if (type == typeof(DateTime))
		{
			if (!DateTime.TryParse(xmlValue.InnerText, out var result))
			{
				result = DateTime.MaxValue;
			}
			obj = result;
		}
		else if (type == typeof(Version))
		{
			obj = new Version(xmlValue.InnerText);
		}
		else if (type.IsEnum)
		{
			string innerText = xmlValue.InnerText;
			try
			{
				obj = Enum.Parse(type, innerText);
			}
			catch
			{
				obj = Enum.GetValues(type).GetValue(0);
			}
		}
		else if (type == typeof(Uri))
		{
			obj = new Uri(xmlValue.InnerText);
		}
		else if (type == typeof(SecureString))
		{
			string innerText2 = xmlValue.InnerText;
			SecureString secureString = new SecureString();
			int length = innerText2.Length;
			for (int i = 0; i < length; i++)
			{
				secureString.AppendChar(innerText2[i]);
			}
			obj = secureString;
		}
		else if (type.IsSubclassOf(typeof(SPPersistedObject)))
		{
			if (isMerge)
			{
				return null;
			}
			Guid id;
			try
			{
				id = new Guid(xmlValue.InnerText);
			}
			catch (FormatException)
			{
				ULS.SendTraceTag(946108769u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "A value of type {0} cannot be deserialized.  This may be expected if the type of the value recently changed to be a derivative of SPPersistedObject.  The field value will be set to null.  Upgrade code may need to be written to populate this field with a new value. ", type.FullName);
				return null;
			}
			SPPersistedObject sPPersistedObject = this as SPPersistedObject;
			SPConfigurationDatabase configurationDatabase;
			if (sPPersistedObject != null)
			{
				configurationDatabase = sPPersistedObject.ConfigurationDatabase;
			}
			else
			{
				configurationDatabase = m_ContainingObject.ConfigurationDatabase;
			}
			obj = configurationDatabase.GetObject(id);
		}
		else if (type.IsSubclassOf(typeof(SPAutoSerializingObject)))
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.AppendChild(xmlDocument.ImportNode(xmlValue.FirstChild, deep: true));
			obj = GetInstanceFromType(type, text);
			SPPersistedObject sPPersistedObject2 = this as SPPersistedObject;
			SPAutoSerializingObject sPAutoSerializingObject = obj as SPAutoSerializingObject;
			if (sPPersistedObject2 != null)
			{
				sPAutoSerializingObject.m_ContainingObject = sPPersistedObject2;
			}
			sPAutoSerializingObject.SetStateXml(xmlDocument.DocumentElement.ChildNodes, isMerge, bResolveMissingTypes);
			sPAutoSerializingObject.OnDeserializationWithTrace();
		}
		else if (type.IsArray)
		{
			Type elementType = type.GetElementType();
			int count = xmlValue.ChildNodes.Count;
			obj = Array.CreateInstance(elementType, count);
			for (int j = 0; j < count; j++)
			{
				(obj as Array).SetValue(DeserializeBasicObject((XmlElement)xmlValue.ChildNodes[j], isMerge, bResolveMissingTypes), j);
			}
		}
		else if (IsTypeIDictionary(type))
		{
			if (!Microsoft.SharePoint.Utilities.SPUtility.IsAllowedIDictionaryType(type))
			{
				ULS.SendTraceTag(506798168u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An unsupported IDictionary type was detected. Type: {0}, Assembly: {1}", type, type.Assembly);
				throw new InvalidOperationException(SPResource.GetString("UnsupportedDeserializationType", type.ToString()));
			}
			int count2 = xmlValue.ChildNodes.Count;
			IDictionary dictionary = (IDictionary)InvokeEmptyConstructor(type);
			int num;
			for (num = 0; num < count2; num++)
			{
				dictionary[DeserializeBasicObject((XmlElement)xmlValue.ChildNodes[num], isMerge, bResolveMissingTypes)] = DeserializeBasicObject((XmlElement)xmlValue.ChildNodes[++num], isMerge, bResolveMissingTypes);
			}
			obj = dictionary;
		}
		else if (IsTypeIList(type))
		{
			ValidateIListType(type);
			int count3 = xmlValue.ChildNodes.Count;
			IList list = (IList)InvokeEmptyConstructor(type);
			for (int k = 0; k < count3; k++)
			{
				list.Add(DeserializeBasicObject((XmlElement)xmlValue.ChildNodes[k], isMerge, bResolveMissingTypes));
			}
			obj = list;
		}
		else if (IsTypeICollection(type, typeof(int)))
		{
			ValidateICollectionType(type);
			ICollection<int> collection = InvokeEmptyConstructor(type) as ICollection<int>;
			int count4 = xmlValue.ChildNodes.Count;
			for (int l = 0; l < count4; l++)
			{
				collection.Add((int)DeserializeBasicObject((XmlElement)xmlValue.ChildNodes[l], isMerge, bResolveMissingTypes));
			}
			obj = collection;
		}
		else if (IsTypeICollection(type, typeof(string)))
		{
			ValidateICollectionType(type);
			ICollection<string> collection2 = InvokeEmptyConstructor(type) as ICollection<string>;
			int count5 = xmlValue.ChildNodes.Count;
			for (int m = 0; m < count5; m++)
			{
				collection2.Add((string)DeserializeBasicObject((XmlElement)xmlValue.ChildNodes[m], isMerge, bResolveMissingTypes));
			}
			obj = collection2;
		}
		else
		{
			if (!IsTypeICollection(type, typeof(Guid)))
			{
				throw new InvalidOperationException(SPResource.GetString("UnsupportedDeserializationType", type.ToString()));
			}
			ValidateICollectionType(type);
			ICollection<Guid> collection3 = InvokeEmptyConstructor(type) as ICollection<Guid>;
			int count6 = xmlValue.ChildNodes.Count;
			for (int n = 0; n < count6; n++)
			{
				collection3.Add((Guid)DeserializeBasicObject((XmlElement)xmlValue.ChildNodes[n], isMerge, bResolveMissingTypes));
			}
			obj = collection3;
		}
		return obj;
	}

	private object DeserializeBasicObjectNew(XElement xmlValue, bool isMerge, bool bResolveMissingTypes)
	{
		object obj = null;
		if (xmlValue == null)
		{
			throw new ArgumentNullException("xmlValue");
		}
		string text = xmlValue.Attribute(SPConstants.SerializedFieldType).Value;
		if (!(text == SPConstants.NullTypeValue))
		{
			if (!(xmlValue.Name == SPConstants.SerializedSystemFieldElement))
			{
				goto IL_0357;
			}
			switch (text)
			{
			case "String":
				break;
			case "Guid":
				goto IL_01b8;
			case "Boolean":
				goto IL_01ce;
			case "DateTime":
				goto IL_01e4;
			case "Int16":
				goto IL_0205;
			case "UInt16":
				goto IL_0220;
			case "Int32":
				goto IL_023b;
			case "UInt32":
				goto IL_0256;
			case "Int64":
				goto IL_0271;
			case "UInt64":
				goto IL_028c;
			case "Byte":
				goto IL_02a7;
			case "SByte":
				goto IL_02c2;
			case "Double":
				goto IL_02dd;
			case "Single":
				goto IL_02f8;
			case "Char":
				goto IL_0313;
			case "Uri":
				goto IL_0329;
			case "Version":
				goto IL_033a;
			default:
				goto IL_034b;
			}
			obj = xmlValue.Value;
		}
		goto IL_0b09;
		IL_0329:
		obj = new Uri(xmlValue.Value);
		goto IL_0b09;
		IL_033a:
		obj = new Version(xmlValue.Value);
		goto IL_0b09;
		IL_034b:
		text = "System." + text;
		goto IL_0357;
		IL_0357:
		Type type = SPTypeSerializer.DeserializeType(text, bThrowOnError: false);
		if (bResolveMissingTypes)
		{
			type = DoAutoUpgradePersistedObjectType(type, text);
		}
		if (type == null)
		{
			ULS.SendTraceTag(8128279u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "An {0} object is referencing the {1} type, which cannot be located on the server, {2}.  This is expected if the the type has been uninstalled.  If the type is only be available on another machine, this object should not be updated on this machine.  If it is, all values with the named type will be set to null and the old value will be stored in the UpgradedPersistedFields collection under the {3} key.  ", GetType().FullName, text, Environment.MachineName, text);
			UpgradedPersistedProperties[text] = xmlValue.ToString(SaveOptions.DisableFormatting);
			obj = null;
		}
		else if (type == typeof(string))
		{
			obj = xmlValue.Value;
		}
		else if (type.IsPrimitive)
		{
			ULS.SendTraceTag(8128280u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Encountered primitive type {0} without explicit handling.  Consider adding a case in the list of primitive types for better performance..", GetType().FullName);
			object[] parameters = new object[2]
			{
				xmlValue.Value,
				CultureInfo.InvariantCulture
			};
			Type[] types = new Type[2]
			{
				typeof(string),
				typeof(CultureInfo)
			};
			MethodInfo method = type.GetMethod("Parse", types);
			if (method == null)
			{
				parameters = new object[1] { xmlValue.Value };
				Type[] types2 = new Type[1] { typeof(string) };
				method = type.GetMethod("Parse", types2);
			}
			if (method != null)
			{
				obj = method.Invoke(null, parameters);
			}
		}
		else if (type == typeof(Guid))
		{
			obj = new Guid(xmlValue.Value);
		}
		else if (type.IsSubclassOf(typeof(Type)))
		{
			obj = SPTypeSerializer.DeserializeType(xmlValue.Value, Guid.Empty, bResolveMissingTypes);
		}
		else if (type == typeof(TimeSpan))
		{
			obj = TimeSpan.FromTicks(Convert.ToInt64(xmlValue.Value, CultureInfo.InvariantCulture));
		}
		else if (type == typeof(DateTime))
		{
			if (!DateTime.TryParse(xmlValue.Value, out var result))
			{
				result = DateTime.MaxValue;
			}
			obj = result;
		}
		else if (type == typeof(Version))
		{
			obj = new Version(xmlValue.Value);
		}
		else if (type.IsEnum)
		{
			string value = xmlValue.Value;
			try
			{
				obj = Enum.Parse(type, value);
			}
			catch
			{
				obj = Enum.GetValues(type).GetValue(0);
			}
		}
		else if (type == typeof(Uri))
		{
			obj = new Uri(xmlValue.Value);
		}
		else if (type == typeof(SecureString))
		{
			string value2 = xmlValue.Value;
			SecureString secureString = new SecureString();
			int length = value2.Length;
			for (int i = 0; i < length; i++)
			{
				secureString.AppendChar(value2[i]);
			}
			obj = secureString;
		}
		else if (type.IsSubclassOf(typeof(SPPersistedObject)))
		{
			if (isMerge)
			{
				obj = null;
			}
			else
			{
				Guid id;
				try
				{
					id = new Guid(xmlValue.Value);
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(8128282u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "A value of type {0} cannot be deserialized.  This may be expected if the type of the value recently changed to be a derivative of SPPersistedObject.  The field value will be set to null.  Upgrade code may need to be written to populate this field with a new value. ", type.FullName);
					obj = null;
					goto IL_0b09;
				}
				SPPersistedObject sPPersistedObject = this as SPPersistedObject;
				SPConfigurationDatabase configurationDatabase;
				if (sPPersistedObject != null)
				{
					configurationDatabase = sPPersistedObject.ConfigurationDatabase;
				}
				else
				{
					configurationDatabase = m_ContainingObject.ConfigurationDatabase;
				}
				obj = configurationDatabase.GetObject(id);
			}
		}
		else if (type.IsSubclassOf(typeof(SPAutoSerializingObject)))
		{
			obj = GetInstanceFromType(type, text);
			SPPersistedObject sPPersistedObject2 = this as SPPersistedObject;
			SPAutoSerializingObject sPAutoSerializingObject = obj as SPAutoSerializingObject;
			if (sPPersistedObject2 != null)
			{
				sPAutoSerializingObject.m_ContainingObject = sPPersistedObject2;
			}
			sPAutoSerializingObject.SetStateXmlNew(xmlValue.Element(SPConstants.SerializedObjectElement).Elements(), isMerge, bResolveMissingTypes);
			sPAutoSerializingObject.OnDeserializationWithTrace();
		}
		else if (type.IsArray)
		{
			Type elementType = type.GetElementType();
			int num = 0;
			foreach (XElement item in xmlValue.Elements())
			{
				_ = item;
				num++;
			}
			obj = Array.CreateInstance(elementType, num);
			int num2 = 0;
			foreach (XElement item2 in xmlValue.Elements())
			{
				(obj as Array).SetValue(DeserializeBasicObjectNew(item2, isMerge, bResolveMissingTypes), num2);
				num2++;
			}
		}
		else if (IsTypeIDictionary(type))
		{
			if (!Microsoft.SharePoint.Utilities.SPUtility.IsAllowedIDictionaryType(type))
			{
				ULS.SendTraceTag(506799262u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An unsupported IDictionary type was detected. Type: {0}, Assembly: {1}", type, type.Assembly);
				throw new InvalidOperationException(SPResource.GetString("UnsupportedDeserializationType", type.ToString()));
			}
			int num3 = 0;
			foreach (XElement item3 in xmlValue.Elements())
			{
				_ = item3;
				num3++;
			}
			IDictionary dictionary = (IDictionary)InvokeEmptyConstructor(type);
			int num4 = 0;
			XElement xmlValue2 = null;
			foreach (XElement item4 in xmlValue.Elements())
			{
				if (num4 % 2 == 0)
				{
					xmlValue2 = item4;
				}
				else
				{
					dictionary[DeserializeBasicObjectNew(xmlValue2, isMerge, bResolveMissingTypes)] = DeserializeBasicObjectNew(item4, isMerge, bResolveMissingTypes);
				}
				num4++;
			}
			obj = dictionary;
		}
		else if (IsTypeIList(type))
		{
			ValidateIListType(type);
			IList list = (IList)InvokeEmptyConstructor(type);
			foreach (XElement item5 in xmlValue.Elements())
			{
				list.Add(DeserializeBasicObjectNew(item5, isMerge, bResolveMissingTypes));
			}
			obj = list;
		}
		else if (IsTypeICollection(type, typeof(int)))
		{
			ValidateICollectionType(type);
			ICollection<int> collection = InvokeEmptyConstructor(type) as ICollection<int>;
			foreach (XElement item6 in xmlValue.Elements())
			{
				collection.Add((int)DeserializeBasicObjectNew(item6, isMerge, bResolveMissingTypes));
			}
			obj = collection;
		}
		else if (IsTypeICollection(type, typeof(string)))
		{
			ValidateICollectionType(type);
			ICollection<string> collection2 = InvokeEmptyConstructor(type) as ICollection<string>;
			foreach (XElement item7 in xmlValue.Elements())
			{
				collection2.Add((string)DeserializeBasicObjectNew(item7, isMerge, bResolveMissingTypes));
			}
			obj = collection2;
		}
		else
		{
			if (!IsTypeICollection(type, typeof(Guid)))
			{
				throw new InvalidOperationException(SPResource.GetString("UnsupportedDeserializationType", type.ToString()));
			}
			ValidateICollectionType(type);
			ICollection<Guid> collection3 = InvokeEmptyConstructor(type) as ICollection<Guid>;
			foreach (XElement item8 in xmlValue.Elements())
			{
				collection3.Add((Guid)DeserializeBasicObjectNew(item8, isMerge, bResolveMissingTypes));
			}
			obj = collection3;
		}
		goto IL_0b09;
		IL_01b8:
		obj = new Guid(xmlValue.Value);
		goto IL_0b09;
		IL_01ce:
		obj = bool.Parse(xmlValue.Value);
		goto IL_0b09;
		IL_01e4:
		if (!DateTime.TryParse(xmlValue.Value, out var result2))
		{
			result2 = DateTime.MaxValue;
		}
		obj = result2;
		goto IL_0b09;
		IL_0b09:
		ULSTraceLevel level = ULSTraceLevel.VerboseEx;
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ConfigCache, level))
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlReader reader = xmlValue.CreateReader())
			{
				xmlDocument.Load(reader);
			}
			object obj3 = DeserializeBasicObject(xmlDocument.DocumentElement, isMerge, bResolveMissingTypes);
			string text2 = ((obj == null) ? "null" : obj.ToString());
			string text3 = ((obj3 == null) ? "null" : obj3.ToString());
			ULS.SendTraceTag(8128286u, ULSCat.msoulscat_WSS_ConfigCache, level, "Deserialized basic object with type [{0}] and raw value [{1}] into [{2}] vs [{3}]", (obj == null) ? "null" : obj.GetType().FullName, xmlValue.ToString(SaveOptions.DisableFormatting), text2, text3);
			if (text2 != text3)
			{
				ULS.SendTraceTag(8128287u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "DeserializeBasicObject mismatch: old [{0}] != new [{1}] ", text3, text2);
			}
		}
		return obj;
		IL_0313:
		obj = char.Parse(xmlValue.Value);
		goto IL_0b09;
		IL_0205:
		obj = short.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
		goto IL_0b09;
		IL_0220:
		obj = ushort.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
		goto IL_0b09;
		IL_023b:
		obj = int.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
		goto IL_0b09;
		IL_0256:
		obj = uint.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
		goto IL_0b09;
		IL_0271:
		obj = long.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
		goto IL_0b09;
		IL_028c:
		obj = ulong.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
		goto IL_0b09;
		IL_02a7:
		obj = byte.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
		goto IL_0b09;
		IL_02c2:
		obj = sbyte.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
		goto IL_0b09;
		IL_02dd:
		obj = double.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
		goto IL_0b09;
		IL_02f8:
		obj = float.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
		goto IL_0b09;
	}

	private object InvokeEmptyConstructor(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		ConstructorInfo constructor = type.GetConstructor(new Type[0]);
		if (constructor == null)
		{
			throw new MissingMethodException(SPResource.GetString("DefaultConstructorRequired", type.ToString()));
		}
		return constructor.Invoke(new object[0]);
	}

	private bool IsTypeIDictionary(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		return type.GetInterface("System.Collections.IDictionary") != null;
	}

	private void CopyIDictionary(IDictionary copyTo, IDictionary copyFrom)
	{
		if (copyTo == null)
		{
			throw new ArgumentNullException("copyTo");
		}
		if (copyFrom == null)
		{
			throw new ArgumentNullException("copyFrom");
		}
		foreach (DictionaryEntry item in copyFrom)
		{
			if (!copyTo.Contains(item.Key))
			{
				copyTo.Add(item.Key, item.Value);
			}
			else if (item.Value != null)
			{
				if (IsTypeIDictionary(item.Value.GetType()) && IsTypeIDictionary(copyTo[item.Key].GetType()))
				{
					CopyIDictionary((IDictionary)copyTo[item.Key], (IDictionary)item.Value);
				}
				else
				{
					copyTo[item.Key] = item.Value;
				}
			}
		}
	}

	private bool IsTypeIList(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		return type.GetInterface("System.Collections.IList") != null;
	}

	private bool IsTypeICollection(Type type, Type collectType)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		Type type2 = type.GetInterface("System.Collections.Generic.ICollection`1");
		if (type2 != null && type2.GetGenericArguments().Length == 1 && type2.GetGenericArguments()[0] == collectType)
		{
			return true;
		}
		return false;
	}

	internal static void ValidateIListType(Type type)
	{
		if (!Microsoft.SharePoint.Utilities.SPUtility.IsAllowedIListType(type))
		{
			ULS.SendTraceTag(528781731u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "An unsupported IList type '{0}' from assembly '{1}' was detected and deserialization will be blocked. If this type is expected, please contact your farm administrator to add it to the IList allowlist.", type.FullName, type.Assembly.GetName().Name);
			throw new InvalidOperationException(SPResource.GetString("UnsupportedDeserializationType", type.ToString()));
		}
	}

	internal static void ValidateICollectionType(Type type)
	{
		if (!Microsoft.SharePoint.Utilities.SPUtility.IsAllowedICollectionType(type))
		{
			ULS.SendTraceTag(528781730u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "An unsupported ICollection type '{0}' from assembly '{1}' was detected and deserialization will be blocked. If this type is expected, please contact your farm administrator to add it to the ICollection allowlist.", type.FullName, type.Assembly.GetName().Name);
			throw new InvalidOperationException(SPResource.GetString("UnsupportedDeserializationType", type.ToString()));
		}
	}

	private void CopyIList(IList copyTo, IList copyFrom)
	{
		if (copyTo == null)
		{
			throw new ArgumentNullException("copyTo");
		}
		if (copyFrom == null)
		{
			throw new ArgumentNullException("copyFrom");
		}
		foreach (object item in copyFrom)
		{
			if (item != null && !copyTo.Contains(item))
			{
				copyTo.Add(item);
			}
		}
	}

	private void CopyICollection<T>(ICollection<T> copyTo, IEnumerable<T> copyFrom)
	{
		if (copyTo == null)
		{
			throw new ArgumentNullException("copyTo");
		}
		if (copyFrom == null)
		{
			throw new ArgumentNullException("copyFrom");
		}
		foreach (T item in copyFrom)
		{
			if (!copyTo.Contains(item))
			{
				copyTo.Add(item);
			}
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	protected SPAutoSerializingObject(SerializationInfo info, StreamingContext context)
	{
		byte[] array = (byte[])info.GetValue("xd", typeof(byte[]));
		if (array == null)
		{
			throw new ArgumentNullException();
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new MemoryStream(array)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		SetStateXml(xmlDocument);
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		XmlDocument stateXml = GetStateXml();
		using MemoryStream memoryStream = new MemoryStream();
		stateXml.Save(memoryStream);
		info.AddValue("xd", memoryStream.ToArray());
	}
}
