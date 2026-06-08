using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Reflection;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.ApplicationRuntime;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPWebPartReflectionHelper
{
	internal class SerializerCacheEntry
	{
		private EffectiveWebPartType _effectiveWebPartType;

		private int _managedLinkCount;

		private Dictionary<string, SPPersonalizablePropertyEntry> _personalizableProperties;

		private Dictionary<string, PropertyInfo> _nonPersonalizableProperties;

		private Guid _webPartTypeID = Guid.Empty;

		private bool _propertiesCalculated;

		internal static Dictionary<Type, SerializerCacheEntry> s_serializerCache = new Dictionary<Type, SerializerCacheEntry>();

		internal static ReaderWriterLock s_serializerCacheLock = new ReaderWriterLock();

		internal EffectiveWebPartType EffectiveWebPartType
		{
			get
			{
				return _effectiveWebPartType;
			}
			set
			{
				_effectiveWebPartType = value;
			}
		}

		internal bool PropertiesCalculated
		{
			get
			{
				return _propertiesCalculated;
			}
			set
			{
				_propertiesCalculated = value;
			}
		}

		internal int ManagedLinkCount
		{
			get
			{
				return _managedLinkCount;
			}
			set
			{
				_managedLinkCount = value;
			}
		}

		internal Dictionary<string, SPPersonalizablePropertyEntry> PersonalizableProperties
		{
			get
			{
				return _personalizableProperties;
			}
			set
			{
				_personalizableProperties = value;
			}
		}

		internal Dictionary<string, PropertyInfo> NonPersonalizableProperties
		{
			get
			{
				return _nonPersonalizableProperties;
			}
			set
			{
				_nonPersonalizableProperties = value;
			}
		}

		internal Guid WebPartTypeID
		{
			get
			{
				return _webPartTypeID;
			}
			set
			{
				_webPartTypeID = value;
			}
		}
	}

	internal class DeclaringTypeComparer : IComparer
	{
		public int Compare(object x, object y)
		{
			Type declaringType = ((PropertyInfo)x).DeclaringType;
			Type declaringType2 = ((PropertyInfo)y).DeclaringType;
			if (declaringType == declaringType2)
			{
				return 0;
			}
			if (declaringType.IsSubclassOf(declaringType2))
			{
				return 1;
			}
			return -1;
		}
	}

	internal static Dictionary<Type, SerializerCacheEntry> s_serializerCache;

	internal static ReaderWriterLock s_serializerCacheLock;

	internal static Type s_wssWebpartType;

	internal static Type s_multilingualAttributeType;

	internal static Type s_personalizableAttributeType;

	internal static Type s_managedLinkAttributeType;

	internal static Type s_requiresDesignerPermissionAttributeType;

	internal static Type s_designerSerializationVisibilityAttributeType;

	internal static IDictionary s_excludedProperties;

	private static int s_basePersonalizablePropertyCount;

	private static int s_baseManagedLinkCount;

	static SPWebPartReflectionHelper()
	{
		s_serializerCache = new Dictionary<Type, SerializerCacheEntry>();
		s_serializerCacheLock = new ReaderWriterLock();
		s_wssWebpartType = typeof(WebPart);
		s_multilingualAttributeType = typeof(MultilingualAttribute);
		s_personalizableAttributeType = typeof(PersonalizableAttribute);
		s_managedLinkAttributeType = typeof(ManagedLinkAttribute);
		s_requiresDesignerPermissionAttributeType = typeof(RequiresDesignerPermissionAttribute);
		s_designerSerializationVisibilityAttributeType = typeof(DesignerSerializationVisibilityAttribute);
		s_basePersonalizablePropertyCount = 0;
		s_baseManagedLinkCount = 0;
		if (s_excludedProperties == null)
		{
			s_excludedProperties = new Hashtable(18);
			s_excludedProperties["ZoneID"] = ActualWebPartType.Hybrid;
			s_excludedProperties["PartOrder"] = ActualWebPartType.Hybrid;
			s_excludedProperties["ZoneIndex"] = ActualWebPartType.Hybrid;
			s_excludedProperties["FrameState"] = ActualWebPartType.Hybrid;
			s_excludedProperties["ChromeState"] = ActualWebPartType.AspNet;
			s_excludedProperties["IsIncluded"] = ActualWebPartType.Hybrid;
			s_excludedProperties["IsClosed"] = ActualWebPartType.AspNet;
			s_excludedProperties["FrameType"] = ActualWebPartType.Hybrid;
			s_excludedProperties["AllowRemove"] = ActualWebPartType.Hybrid;
			s_excludedProperties["IsVisible"] = ActualWebPartType.Hybrid;
			s_excludedProperties["DetailLink"] = ActualWebPartType.Hybrid;
			s_excludedProperties["HelpLink"] = ActualWebPartType.Hybrid;
			s_excludedProperties["Dir"] = ActualWebPartType.Hybrid;
			s_excludedProperties["PartImageSmall"] = ActualWebPartType.Hybrid;
			s_excludedProperties["MissingAssembly"] = ActualWebPartType.Hybrid;
			s_excludedProperties["PartImageLarge"] = ActualWebPartType.Hybrid;
			s_excludedProperties["IsIncludedFilter"] = ActualWebPartType.Hybrid;
			s_excludedProperties["ExportControlledProperties"] = ActualWebPartType.Hybrid;
		}
	}

	private static SerializerCacheEntry GetSerializerCacheEntry(Type type)
	{
		s_serializerCache.TryGetValue(type, out var value);
		if (value != null)
		{
			return value;
		}
		SerializerCacheEntry serializerCacheEntry = new SerializerCacheEntry();
		s_serializerCacheLock.AcquireWriterLock(-1);
		try
		{
			s_serializerCache.TryGetValue(type, out value);
			if (value == null)
			{
				s_serializerCache[type] = serializerCacheEntry;
			}
		}
		finally
		{
			s_serializerCacheLock.ReleaseWriterLock();
		}
		if (value != null)
		{
			return value;
		}
		return serializerCacheEntry;
	}

	internal static bool DerivesFromOrIsWssWebPart(Type webPartType)
	{
		if (!webPartType.IsSubclassOf(s_wssWebpartType))
		{
			return webPartType.Equals(s_wssWebpartType);
		}
		return true;
	}

	internal static System.Web.UI.WebControls.WebParts.WebPart GetDefaultControl(Type controlType)
	{
		System.Web.UI.WebControls.WebParts.WebPart webPart = null;
		if (controlType == typeof(XsltListViewWebPart))
		{
			webPart = XsltListViewWebPart.GetDefaultControl();
		}
		if (controlType == typeof(ListViewWebPart))
		{
			return new ListViewWebPart();
		}
		if (controlType == typeof(ListFormWebPart))
		{
			return new ListFormWebPart();
		}
		return ((Control)Activator.CreateInstance(controlType)) as System.Web.UI.WebControls.WebParts.WebPart;
	}

	internal static Guid GetWebPartTypeID(Type type)
	{
		SerializerCacheEntry value = null;
		Guid guid = Guid.Empty;
		s_serializerCache.TryGetValue(type, out value);
		if (value != null)
		{
			guid = value.WebPartTypeID;
		}
		if (object.Equals(Guid.Empty, guid))
		{
			string fullName = type.Assembly.FullName;
			guid = SafeControls.GetTypeId(type, fullName);
			value = GetSerializerCacheEntry(type);
			value.WebPartTypeID = guid;
		}
		return guid;
	}

	internal static EffectiveWebPartType GetEffectiveWebPartType(Type type)
	{
		SerializerCacheEntry reflectedProperties = GetReflectedProperties(type);
		return reflectedProperties.EffectiveWebPartType;
	}

	internal static Dictionary<string, SPPersonalizablePropertyEntry> GetPersonalizableProperties(Type controlType)
	{
		SerializerCacheEntry reflectedProperties = GetReflectedProperties(controlType);
		return reflectedProperties.PersonalizableProperties;
	}

	internal static Dictionary<string, PropertyInfo> GetNonPersonalizableProperties(Type controlType)
	{
		SerializerCacheEntry reflectedProperties = GetReflectedProperties(controlType);
		return reflectedProperties.NonPersonalizableProperties;
	}

	internal static int GetManagedLinkCount(Type controlType)
	{
		SerializerCacheEntry reflectedProperties = GetReflectedProperties(controlType);
		return reflectedProperties.ManagedLinkCount;
	}

	internal static Dictionary<string, SPPersonalizablePropertyEntry> CreatePersonalizablePropertyDictionary()
	{
		return new Dictionary<string, SPPersonalizablePropertyEntry>(StringComparer.OrdinalIgnoreCase);
	}

	internal static Dictionary<string, PropertyInfo> CreateNonPersonalizablePropertyDictionary()
	{
		return new Dictionary<string, PropertyInfo>(StringComparer.OrdinalIgnoreCase);
	}

	internal static ManagedLinkAttribute GetManagedLinkAttribute(PropertyInfo propertyInfo)
	{
		ManagedLinkAttribute managedLinkAttribute = Attribute.GetCustomAttribute(propertyInfo, s_managedLinkAttributeType, inherit: true) as ManagedLinkAttribute;
		if (managedLinkAttribute == null)
		{
			string name = propertyInfo.Name;
			if (string.Compare(name, "HelpUrl", StringComparison.Ordinal) == 0 || string.Compare(name, "TitleUrl", StringComparison.Ordinal) == 0 || string.Compare(name, "CatalogIconImageUrl", StringComparison.Ordinal) == 0 || string.Compare(name, "TitleIconImageUrl", StringComparison.Ordinal) == 0)
			{
				managedLinkAttribute = new ManagedLinkAttribute();
			}
		}
		return managedLinkAttribute;
	}

	internal static MultilingualAttribute GetMultilingualAttribute(PropertyInfo propertyInfo)
	{
		MultilingualAttribute multilingualAttribute = Attribute.GetCustomAttribute(propertyInfo, s_multilingualAttributeType, inherit: true) as MultilingualAttribute;
		if (multilingualAttribute == null)
		{
			string name = propertyInfo.Name;
			if (string.Compare(name, "Title", StringComparison.Ordinal) == 0 || string.Compare(name, "Description", StringComparison.Ordinal) == 0 || string.Compare(name, "ImportErrorMessage", StringComparison.Ordinal) == 0)
			{
				multilingualAttribute = new MultilingualAttribute();
			}
		}
		return multilingualAttribute;
	}

	internal static RequiresDesignerPermissionAttribute GetRequiresDesignerPermissionAttribute(PropertyInfo propertyInfo)
	{
		return Attribute.GetCustomAttribute(propertyInfo, s_requiresDesignerPermissionAttributeType, inherit: true) as RequiresDesignerPermissionAttribute;
	}

	private static SerializerCacheEntry GetReflectedProperties(Type controlType)
	{
		bool flag = false;
		SerializerCacheEntry value = null;
		s_serializerCacheLock.AcquireReaderLock(-1);
		try
		{
			s_serializerCache.TryGetValue(controlType, out value);
			if (value != null && value.PropertiesCalculated)
			{
				flag = true;
			}
		}
		finally
		{
			s_serializerCacheLock.ReleaseReaderLock();
		}
		if (flag)
		{
			return value;
		}
		int managedLinkCount = 0;
		GetAspNetPersonalizablePropertyInfo(controlType, out var propertyEntries, out var propertyEntriesNonPersonalizable, out managedLinkCount);
		EffectiveWebPartType effectiveWebPartType = GetEffectiveWebPartType(controlType, propertyEntries, propertyEntriesNonPersonalizable, managedLinkCount);
		if (EffectiveWebPartType.SharePoint == effectiveWebPartType)
		{
			Dictionary<string, PropertyInfo> dictionary = propertyEntriesNonPersonalizable;
			propertyEntriesNonPersonalizable = CreateNonPersonalizablePropertyDictionary();
			foreach (string key in dictionary.Keys)
			{
				bool flag2 = false;
				PropertyInfo propertyInfo = dictionary[key];
				if (typeof(WebPart).IsAssignableFrom(propertyInfo.DeclaringType) && propertyInfo.DeclaringType != typeof(WebPart))
				{
					WebPartStorageAttribute webPartStorageAttributeForXmlDeserialization = WebPartStorageAttribute.GetWebPartStorageAttributeForXmlDeserialization(controlType, propertyInfo);
					if (webPartStorageAttributeForXmlDeserialization != null && webPartStorageAttributeForXmlDeserialization.Storage != Storage.None)
					{
						PersonalizableAttribute pa = new PersonalizableAttribute((webPartStorageAttributeForXmlDeserialization.Storage != Storage.Personal) ? PersonalizationScope.Shared : PersonalizationScope.User, webPartStorageAttributeForXmlDeserialization.ControlledExport);
						propertyEntries[key] = new SPPropertyInfoPropertyEntry(propertyInfo, pa, isWebPartBaseProperty: false, isVersion1Property: true);
						flag2 = true;
					}
				}
				if (!flag2)
				{
					propertyEntriesNonPersonalizable[key] = propertyInfo;
				}
			}
		}
		Dictionary<string, PropertyInfo> dictionary2 = propertyEntriesNonPersonalizable;
		propertyEntriesNonPersonalizable = new Dictionary<string, PropertyInfo>();
		foreach (string key2 in dictionary2.Keys)
		{
			PropertyInfo propertyInfo2 = dictionary2[key2];
			if (!(Attribute.GetCustomAttribute(propertyInfo2, s_designerSerializationVisibilityAttributeType, inherit: true) is DesignerSerializationVisibilityAttribute { Visibility: DesignerSerializationVisibility.Hidden }))
			{
				propertyEntriesNonPersonalizable.Add(key2, propertyInfo2);
			}
		}
		s_serializerCacheLock.AcquireWriterLock(-1);
		try
		{
			if (value == null)
			{
				value = new SerializerCacheEntry();
			}
			value.ManagedLinkCount = managedLinkCount;
			value.PersonalizableProperties = propertyEntries;
			value.NonPersonalizableProperties = propertyEntriesNonPersonalizable;
			value.EffectiveWebPartType = effectiveWebPartType;
			value.PropertiesCalculated = true;
			s_serializerCache[controlType] = value;
			return value;
		}
		finally
		{
			s_serializerCacheLock.ReleaseWriterLock();
		}
	}

	private static EffectiveWebPartType GetEffectiveWebPartType(Type controlType, Dictionary<string, SPPersonalizablePropertyEntry> propertyEntries, Dictionary<string, PropertyInfo> nonPersonalizationProperties, int managedLinkCount)
	{
		EffectiveWebPartType result = EffectiveWebPartType.AspNet;
		if (controlType.IsSubclassOf(typeof(WebPart)))
		{
			Type type = controlType.GetInterface(typeof(IPersonalizable).ToString());
			if (null == type)
			{
				GetBaseWSSWebPartPropertyInfo(out var personalizablePropertyCount, out var baseManagedLinkCount);
				if (personalizablePropertyCount != propertyEntries.Count || baseManagedLinkCount != managedLinkCount)
				{
					result = EffectiveWebPartType.AspNet;
				}
				else
				{
					Type type2 = controlType;
					bool flag = false;
					IDictionary dictionary = new HybridDictionary(2);
					while (null != type2 && !type2.Equals(typeof(WebPart)))
					{
						dictionary[type2] = 1;
						object[] customAttributes = type2.GetCustomAttributes(inherit: false);
						object[] array = customAttributes;
						foreach (object obj in array)
						{
							if ("System.Xml.Serialization" == obj.GetType().Namespace)
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							break;
						}
						type2 = type2.BaseType;
					}
					if (!flag)
					{
						foreach (KeyValuePair<string, PropertyInfo> nonPersonalizationProperty in nonPersonalizationProperties)
						{
							PropertyInfo value = nonPersonalizationProperty.Value;
							if (dictionary[value.DeclaringType] == null)
							{
								continue;
							}
							Attribute[] customAttributes2 = Attribute.GetCustomAttributes(value, inherit: true);
							Attribute[] array2 = customAttributes2;
							foreach (Attribute attribute in array2)
							{
								if ("System.Xml.Serialization" == attribute.GetType().Namespace)
								{
									flag = true;
									break;
								}
							}
							if (flag)
							{
								break;
							}
						}
					}
					result = (flag ? EffectiveWebPartType.SharePoint : EffectiveWebPartType.AspNet);
				}
			}
			else
			{
				result = EffectiveWebPartType.AspNet;
			}
		}
		return result;
	}

	private static void GetBaseWSSWebPartPropertyInfo(out int personalizablePropertyCount, out int baseManagedLinkCount)
	{
		if (s_basePersonalizablePropertyCount == 0)
		{
			GetAspNetPersonalizablePropertyInfo(typeof(WebPart), out var propertyEntries, out var _, out var managedLinkCount);
			s_baseManagedLinkCount = managedLinkCount;
			s_basePersonalizablePropertyCount = propertyEntries.Count;
		}
		personalizablePropertyCount = s_basePersonalizablePropertyCount;
		baseManagedLinkCount = s_baseManagedLinkCount;
	}

	private static void GetAspNetPersonalizablePropertyInfo(Type controlType, out Dictionary<string, SPPersonalizablePropertyEntry> propertyEntries, out Dictionary<string, PropertyInfo> propertyEntriesNonPersonalizable, out int managedLinkCount)
	{
		propertyEntries = CreatePersonalizablePropertyDictionary();
		propertyEntriesNonPersonalizable = CreateNonPersonalizablePropertyDictionary();
		managedLinkCount = 0;
		BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public;
		PropertyInfo[] properties = controlType.GetProperties(bindingAttr);
		bool flag = DerivesFromOrIsWssWebPart(controlType);
		Array.Sort(properties, new DeclaringTypeComparer());
		bool flag2 = false;
		bool flag3 = true;
		if (properties == null || properties.Length == 0)
		{
			return;
		}
		foreach (PropertyInfo propertyInfo in properties)
		{
			string name = propertyInfo.Name;
			MethodInfo getMethod = propertyInfo.GetGetMethod();
			if (getMethod == null)
			{
				propertyEntries.Remove(name);
				propertyEntriesNonPersonalizable.Remove(name);
				continue;
			}
			ParameterInfo[] parameters = getMethod.GetParameters();
			if (parameters != null && parameters.Length != 0)
			{
				propertyEntries.Remove(name);
				propertyEntriesNonPersonalizable.Remove(name);
				continue;
			}
			PersonalizableAttribute personalizableAttribute = Attribute.GetCustomAttribute(propertyInfo, s_personalizableAttributeType, inherit: true) as PersonalizableAttribute;
			if (personalizableAttribute != null && personalizableAttribute.IsPersonalizable)
			{
				if (propertyInfo.GetSetMethod() == null)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("ReadOnlyPersonalizableProperty") + controlType.FullName + ":" + propertyInfo.Name);
				}
				if (!flag2 && propertyInfo.DeclaringType == typeof(System.Web.UI.WebControls.WebParts.WebPart))
				{
					flag2 = true;
				}
				if (flag3 && flag2 && propertyInfo.DeclaringType != typeof(System.Web.UI.WebControls.WebParts.WebPart) && propertyInfo.DeclaringType != typeof(WebPart))
				{
					flag3 = false;
				}
				propertyEntries[name] = new SPPropertyInfoPropertyEntry(propertyInfo, personalizableAttribute, flag3, isVersion1Property: false);
				propertyEntriesNonPersonalizable.Remove(name);
				if (Attribute.GetCustomAttribute(propertyInfo, s_managedLinkAttributeType, inherit: true) is ManagedLinkAttribute { Fixup: not false })
				{
					if (personalizableAttribute.Scope == PersonalizationScope.User)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("PersonalizableManagedLink") + controlType.FullName + ":" + propertyInfo.Name);
					}
					managedLinkCount++;
				}
			}
			else if (personalizableAttribute == null && null != propertyInfo.GetSetMethod())
			{
				object obj = s_excludedProperties[name];
				if (obj != null)
				{
					ActualWebPartType actualWebPartType = (ActualWebPartType)obj;
					if (ActualWebPartType.AspNet == actualWebPartType || flag)
					{
						propertyEntries.Remove(name);
						propertyEntriesNonPersonalizable.Remove(name);
						continue;
					}
				}
				propertyEntriesNonPersonalizable[name] = propertyInfo;
				if (Attribute.GetCustomAttribute(propertyInfo, s_managedLinkAttributeType, inherit: true) is ManagedLinkAttribute { Fixup: not false })
				{
					managedLinkCount++;
				}
				propertyEntries.Remove(name);
			}
			else
			{
				propertyEntries.Remove(name);
				propertyEntriesNonPersonalizable.Remove(name);
			}
		}
	}
}
