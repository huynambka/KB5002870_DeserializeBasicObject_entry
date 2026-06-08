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

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x0200301F RID: 12319
	internal class SPWebPartReflectionHelper
	{
		// Token: 0x0601DD26 RID: 122150 RVA: 0x00A4E2A4 File Offset: 0x00A4C4A4
		static SPWebPartReflectionHelper()
		{
			if (SPWebPartReflectionHelper.s_excludedProperties == null)
			{
				SPWebPartReflectionHelper.s_excludedProperties = new Hashtable(18);
				SPWebPartReflectionHelper.s_excludedProperties["ZoneID"] = ActualWebPartType.Hybrid;
				SPWebPartReflectionHelper.s_excludedProperties["PartOrder"] = ActualWebPartType.Hybrid;
				SPWebPartReflectionHelper.s_excludedProperties["ZoneIndex"] = ActualWebPartType.Hybrid;
				SPWebPartReflectionHelper.s_excludedProperties["FrameState"] = ActualWebPartType.Hybrid;
				SPWebPartReflectionHelper.s_excludedProperties["ChromeState"] = ActualWebPartType.AspNet;
				SPWebPartReflectionHelper.s_excludedProperties["IsIncluded"] = ActualWebPartType.Hybrid;
				SPWebPartReflectionHelper.s_excludedProperties["IsClosed"] = ActualWebPartType.AspNet;
				SPWebPartReflectionHelper.s_excludedProperties["FrameType"] = ActualWebPartType.Hybrid;
				SPWebPartReflectionHelper.s_excludedProperties["AllowRemove"] = ActualWebPartType.Hybrid;
				SPWebPartReflectionHelper.s_excludedProperties["IsVisible"] = ActualWebPartType.Hybrid;
				SPWebPartReflectionHelper.s_excludedProperties["DetailLink"] = ActualWebPartType.Hybrid;
				SPWebPartReflectionHelper.s_excludedProperties["HelpLink"] = ActualWebPartType.Hybrid;
				SPWebPartReflectionHelper.s_excludedProperties["Dir"] = ActualWebPartType.Hybrid;
				SPWebPartReflectionHelper.s_excludedProperties["PartImageSmall"] = ActualWebPartType.Hybrid;
				SPWebPartReflectionHelper.s_excludedProperties["MissingAssembly"] = ActualWebPartType.Hybrid;
				SPWebPartReflectionHelper.s_excludedProperties["PartImageLarge"] = ActualWebPartType.Hybrid;
				SPWebPartReflectionHelper.s_excludedProperties["IsIncludedFilter"] = ActualWebPartType.Hybrid;
				SPWebPartReflectionHelper.s_excludedProperties["ExportControlledProperties"] = ActualWebPartType.Hybrid;
			}
		}

		// Token: 0x0601DD27 RID: 122151 RVA: 0x00A4E4BC File Offset: 0x00A4C6BC
		private static SPWebPartReflectionHelper.SerializerCacheEntry GetSerializerCacheEntry(Type type)
		{
			SPWebPartReflectionHelper.SerializerCacheEntry serializerCacheEntry;
			SPWebPartReflectionHelper.s_serializerCache.TryGetValue(type, out serializerCacheEntry);
			if (serializerCacheEntry != null)
			{
				return serializerCacheEntry;
			}
			SPWebPartReflectionHelper.SerializerCacheEntry serializerCacheEntry2 = new SPWebPartReflectionHelper.SerializerCacheEntry();
			SPWebPartReflectionHelper.s_serializerCacheLock.AcquireWriterLock(-1);
			try
			{
				SPWebPartReflectionHelper.s_serializerCache.TryGetValue(type, out serializerCacheEntry);
				if (serializerCacheEntry == null)
				{
					SPWebPartReflectionHelper.s_serializerCache[type] = serializerCacheEntry2;
				}
			}
			finally
			{
				SPWebPartReflectionHelper.s_serializerCacheLock.ReleaseWriterLock();
			}
			if (serializerCacheEntry != null)
			{
				return serializerCacheEntry;
			}
			return serializerCacheEntry2;
		}

		// Token: 0x0601DD28 RID: 122152 RVA: 0x00A4E530 File Offset: 0x00A4C730
		internal static bool DerivesFromOrIsWssWebPart(Type webPartType)
		{
			return webPartType.IsSubclassOf(SPWebPartReflectionHelper.s_wssWebpartType) || webPartType.Equals(SPWebPartReflectionHelper.s_wssWebpartType);
		}

		// Token: 0x0601DD29 RID: 122153 RVA: 0x00A4E54C File Offset: 0x00A4C74C
		internal static WebPart GetDefaultControl(Type controlType)
		{
			WebPart webPart;
			if (controlType == typeof(XsltListViewWebPart))
			{
				webPart = XsltListViewWebPart.GetDefaultControl();
			}
			if (controlType == typeof(ListViewWebPart))
			{
				webPart = new ListViewWebPart();
			}
			else if (controlType == typeof(ListFormWebPart))
			{
				webPart = new ListFormWebPart();
			}
			else
			{
				webPart = ((Control)Activator.CreateInstance(controlType)) as WebPart;
			}
			return webPart;
		}

		// Token: 0x0601DD2A RID: 122154 RVA: 0x00A4E5BC File Offset: 0x00A4C7BC
		internal static Guid GetWebPartTypeID(Type type)
		{
			SPWebPartReflectionHelper.SerializerCacheEntry serializerCacheEntry = null;
			Guid guid = Guid.Empty;
			SPWebPartReflectionHelper.s_serializerCache.TryGetValue(type, out serializerCacheEntry);
			if (serializerCacheEntry != null)
			{
				guid = serializerCacheEntry.WebPartTypeID;
			}
			if (object.Equals(Guid.Empty, guid))
			{
				string fullName = type.Assembly.FullName;
				guid = SafeControls.GetTypeId(type, fullName);
				serializerCacheEntry = SPWebPartReflectionHelper.GetSerializerCacheEntry(type);
				serializerCacheEntry.WebPartTypeID = guid;
			}
			return guid;
		}

		// Token: 0x0601DD2B RID: 122155 RVA: 0x00A4E624 File Offset: 0x00A4C824
		internal static EffectiveWebPartType GetEffectiveWebPartType(Type type)
		{
			SPWebPartReflectionHelper.SerializerCacheEntry reflectedProperties = SPWebPartReflectionHelper.GetReflectedProperties(type);
			return reflectedProperties.EffectiveWebPartType;
		}

		// Token: 0x0601DD2C RID: 122156 RVA: 0x00A4E640 File Offset: 0x00A4C840
		internal static Dictionary<string, SPPersonalizablePropertyEntry> GetPersonalizableProperties(Type controlType)
		{
			SPWebPartReflectionHelper.SerializerCacheEntry reflectedProperties = SPWebPartReflectionHelper.GetReflectedProperties(controlType);
			return reflectedProperties.PersonalizableProperties;
		}

		// Token: 0x0601DD2D RID: 122157 RVA: 0x00A4E65C File Offset: 0x00A4C85C
		internal static Dictionary<string, PropertyInfo> GetNonPersonalizableProperties(Type controlType)
		{
			SPWebPartReflectionHelper.SerializerCacheEntry reflectedProperties = SPWebPartReflectionHelper.GetReflectedProperties(controlType);
			return reflectedProperties.NonPersonalizableProperties;
		}

		// Token: 0x0601DD2E RID: 122158 RVA: 0x00A4E678 File Offset: 0x00A4C878
		internal static int GetManagedLinkCount(Type controlType)
		{
			SPWebPartReflectionHelper.SerializerCacheEntry reflectedProperties = SPWebPartReflectionHelper.GetReflectedProperties(controlType);
			return reflectedProperties.ManagedLinkCount;
		}

		// Token: 0x0601DD2F RID: 122159 RVA: 0x00A4E692 File Offset: 0x00A4C892
		internal static Dictionary<string, SPPersonalizablePropertyEntry> CreatePersonalizablePropertyDictionary()
		{
			return new Dictionary<string, SPPersonalizablePropertyEntry>(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x0601DD30 RID: 122160 RVA: 0x00A4E69E File Offset: 0x00A4C89E
		internal static Dictionary<string, PropertyInfo> CreateNonPersonalizablePropertyDictionary()
		{
			return new Dictionary<string, PropertyInfo>(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x0601DD31 RID: 122161 RVA: 0x00A4E6AC File Offset: 0x00A4C8AC
		internal static ManagedLinkAttribute GetManagedLinkAttribute(PropertyInfo propertyInfo)
		{
			ManagedLinkAttribute managedLinkAttribute = Attribute.GetCustomAttribute(propertyInfo, SPWebPartReflectionHelper.s_managedLinkAttributeType, true) as ManagedLinkAttribute;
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

		// Token: 0x0601DD32 RID: 122162 RVA: 0x00A4E714 File Offset: 0x00A4C914
		internal static MultilingualAttribute GetMultilingualAttribute(PropertyInfo propertyInfo)
		{
			MultilingualAttribute multilingualAttribute = Attribute.GetCustomAttribute(propertyInfo, SPWebPartReflectionHelper.s_multilingualAttributeType, true) as MultilingualAttribute;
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

		// Token: 0x0601DD33 RID: 122163 RVA: 0x00A4E770 File Offset: 0x00A4C970
		internal static RequiresDesignerPermissionAttribute GetRequiresDesignerPermissionAttribute(PropertyInfo propertyInfo)
		{
			return Attribute.GetCustomAttribute(propertyInfo, SPWebPartReflectionHelper.s_requiresDesignerPermissionAttributeType, true) as RequiresDesignerPermissionAttribute;
		}

		// Token: 0x0601DD34 RID: 122164 RVA: 0x00A4E790 File Offset: 0x00A4C990
		private static SPWebPartReflectionHelper.SerializerCacheEntry GetReflectedProperties(Type controlType)
		{
			bool flag = false;
			SPWebPartReflectionHelper.SerializerCacheEntry serializerCacheEntry = null;
			SPWebPartReflectionHelper.s_serializerCacheLock.AcquireReaderLock(-1);
			try
			{
				SPWebPartReflectionHelper.s_serializerCache.TryGetValue(controlType, out serializerCacheEntry);
				if (serializerCacheEntry != null && serializerCacheEntry.PropertiesCalculated)
				{
					flag = true;
				}
			}
			finally
			{
				SPWebPartReflectionHelper.s_serializerCacheLock.ReleaseReaderLock();
			}
			if (flag)
			{
				return serializerCacheEntry;
			}
			int num = 0;
			Dictionary<string, SPPersonalizablePropertyEntry> dictionary;
			Dictionary<string, PropertyInfo> dictionary2;
			SPWebPartReflectionHelper.GetAspNetPersonalizablePropertyInfo(controlType, out dictionary, out dictionary2, out num);
			EffectiveWebPartType effectiveWebPartType = SPWebPartReflectionHelper.GetEffectiveWebPartType(controlType, dictionary, dictionary2, num);
			if (EffectiveWebPartType.SharePoint == effectiveWebPartType)
			{
				Dictionary<string, PropertyInfo> dictionary3 = dictionary2;
				dictionary2 = SPWebPartReflectionHelper.CreateNonPersonalizablePropertyDictionary();
				foreach (string text in dictionary3.Keys)
				{
					bool flag2 = false;
					PropertyInfo propertyInfo = dictionary3[text];
					if (typeof(WebPart).IsAssignableFrom(propertyInfo.DeclaringType) && propertyInfo.DeclaringType != typeof(WebPart))
					{
						WebPartStorageAttribute webPartStorageAttributeForXmlDeserialization = WebPartStorageAttribute.GetWebPartStorageAttributeForXmlDeserialization(controlType, propertyInfo);
						if (webPartStorageAttributeForXmlDeserialization != null && webPartStorageAttributeForXmlDeserialization.Storage != Storage.None)
						{
							PersonalizableAttribute personalizableAttribute = new PersonalizableAttribute((webPartStorageAttributeForXmlDeserialization.Storage == Storage.Personal) ? PersonalizationScope.User : PersonalizationScope.Shared, webPartStorageAttributeForXmlDeserialization.ControlledExport);
							dictionary[text] = new SPPropertyInfoPropertyEntry(propertyInfo, personalizableAttribute, false, true);
							flag2 = true;
						}
					}
					if (!flag2)
					{
						dictionary2[text] = propertyInfo;
					}
				}
			}
			Dictionary<string, PropertyInfo> dictionary4 = dictionary2;
			dictionary2 = new Dictionary<string, PropertyInfo>();
			foreach (string text2 in dictionary4.Keys)
			{
				PropertyInfo propertyInfo2 = dictionary4[text2];
				DesignerSerializationVisibilityAttribute designerSerializationVisibilityAttribute = Attribute.GetCustomAttribute(propertyInfo2, SPWebPartReflectionHelper.s_designerSerializationVisibilityAttributeType, true) as DesignerSerializationVisibilityAttribute;
				if (designerSerializationVisibilityAttribute == null || designerSerializationVisibilityAttribute.Visibility != DesignerSerializationVisibility.Hidden)
				{
					dictionary2.Add(text2, propertyInfo2);
				}
			}
			SPWebPartReflectionHelper.s_serializerCacheLock.AcquireWriterLock(-1);
			try
			{
				if (serializerCacheEntry == null)
				{
					serializerCacheEntry = new SPWebPartReflectionHelper.SerializerCacheEntry();
				}
				serializerCacheEntry.ManagedLinkCount = num;
				serializerCacheEntry.PersonalizableProperties = dictionary;
				serializerCacheEntry.NonPersonalizableProperties = dictionary2;
				serializerCacheEntry.EffectiveWebPartType = effectiveWebPartType;
				serializerCacheEntry.PropertiesCalculated = true;
				SPWebPartReflectionHelper.s_serializerCache[controlType] = serializerCacheEntry;
			}
			finally
			{
				SPWebPartReflectionHelper.s_serializerCacheLock.ReleaseWriterLock();
			}
			return serializerCacheEntry;
		}

		// Token: 0x0601DD35 RID: 122165 RVA: 0x00A4E9CC File Offset: 0x00A4CBCC
		private static EffectiveWebPartType GetEffectiveWebPartType(Type controlType, Dictionary<string, SPPersonalizablePropertyEntry> propertyEntries, Dictionary<string, PropertyInfo> nonPersonalizationProperties, int managedLinkCount)
		{
			EffectiveWebPartType effectiveWebPartType = EffectiveWebPartType.AspNet;
			if (controlType.IsSubclassOf(typeof(WebPart)))
			{
				Type @interface = controlType.GetInterface(typeof(IPersonalizable).ToString());
				if (null == @interface)
				{
					int num;
					int num2;
					SPWebPartReflectionHelper.GetBaseWSSWebPartPropertyInfo(out num, out num2);
					if (num != propertyEntries.Count || num2 != managedLinkCount)
					{
						effectiveWebPartType = EffectiveWebPartType.AspNet;
					}
					else
					{
						Type type = controlType;
						bool flag = false;
						IDictionary dictionary = new HybridDictionary(2);
						while (null != type && !type.Equals(typeof(WebPart)))
						{
							dictionary[type] = 1;
							object[] customAttributes = type.GetCustomAttributes(false);
							foreach (object obj in customAttributes)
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
							type = type.BaseType;
						}
						if (!flag)
						{
							foreach (KeyValuePair<string, PropertyInfo> keyValuePair in nonPersonalizationProperties)
							{
								PropertyInfo value = keyValuePair.Value;
								if (dictionary[value.DeclaringType] != null)
								{
									Attribute[] customAttributes2 = Attribute.GetCustomAttributes(value, true);
									foreach (Attribute attribute in customAttributes2)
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
						}
						effectiveWebPartType = (flag ? EffectiveWebPartType.SharePoint : EffectiveWebPartType.AspNet);
					}
				}
				else
				{
					effectiveWebPartType = EffectiveWebPartType.AspNet;
				}
			}
			return effectiveWebPartType;
		}

		// Token: 0x0601DD36 RID: 122166 RVA: 0x00A4EB70 File Offset: 0x00A4CD70
		private static void GetBaseWSSWebPartPropertyInfo(out int personalizablePropertyCount, out int baseManagedLinkCount)
		{
			if (SPWebPartReflectionHelper.s_basePersonalizablePropertyCount == 0)
			{
				Dictionary<string, SPPersonalizablePropertyEntry> dictionary;
				Dictionary<string, PropertyInfo> dictionary2;
				int num;
				SPWebPartReflectionHelper.GetAspNetPersonalizablePropertyInfo(typeof(WebPart), out dictionary, out dictionary2, out num);
				SPWebPartReflectionHelper.s_baseManagedLinkCount = num;
				SPWebPartReflectionHelper.s_basePersonalizablePropertyCount = dictionary.Count;
			}
			personalizablePropertyCount = SPWebPartReflectionHelper.s_basePersonalizablePropertyCount;
			baseManagedLinkCount = SPWebPartReflectionHelper.s_baseManagedLinkCount;
		}

		// Token: 0x0601DD37 RID: 122167 RVA: 0x00A4EBB8 File Offset: 0x00A4CDB8
		private static void GetAspNetPersonalizablePropertyInfo(Type controlType, out Dictionary<string, SPPersonalizablePropertyEntry> propertyEntries, out Dictionary<string, PropertyInfo> propertyEntriesNonPersonalizable, out int managedLinkCount)
		{
			propertyEntries = SPWebPartReflectionHelper.CreatePersonalizablePropertyDictionary();
			propertyEntriesNonPersonalizable = SPWebPartReflectionHelper.CreateNonPersonalizablePropertyDictionary();
			managedLinkCount = 0;
			BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public;
			PropertyInfo[] properties = controlType.GetProperties(bindingFlags);
			bool flag = SPWebPartReflectionHelper.DerivesFromOrIsWssWebPart(controlType);
			Array.Sort(properties, new SPWebPartReflectionHelper.DeclaringTypeComparer());
			bool flag2 = false;
			bool flag3 = true;
			if (properties != null && properties.Length != 0)
			{
				foreach (PropertyInfo propertyInfo in properties)
				{
					string name = propertyInfo.Name;
					MethodInfo getMethod = propertyInfo.GetGetMethod();
					if (getMethod == null)
					{
						propertyEntries.Remove(name);
						propertyEntriesNonPersonalizable.Remove(name);
					}
					else
					{
						ParameterInfo[] parameters = getMethod.GetParameters();
						if (parameters != null && parameters.Length != 0)
						{
							propertyEntries.Remove(name);
							propertyEntriesNonPersonalizable.Remove(name);
						}
						else
						{
							PersonalizableAttribute personalizableAttribute = Attribute.GetCustomAttribute(propertyInfo, SPWebPartReflectionHelper.s_personalizableAttributeType, true) as PersonalizableAttribute;
							if (personalizableAttribute != null && personalizableAttribute.IsPersonalizable)
							{
								if (propertyInfo.GetSetMethod() == null)
								{
									throw new WebPartPageUserException(WebPartPageResource.GetString("ReadOnlyPersonalizableProperty") + controlType.FullName + ":" + propertyInfo.Name);
								}
								if (!flag2 && propertyInfo.DeclaringType == typeof(WebPart))
								{
									flag2 = true;
								}
								if (flag3 && flag2 && propertyInfo.DeclaringType != typeof(WebPart) && propertyInfo.DeclaringType != typeof(WebPart))
								{
									flag3 = false;
								}
								propertyEntries[name] = new SPPropertyInfoPropertyEntry(propertyInfo, personalizableAttribute, flag3, false);
								propertyEntriesNonPersonalizable.Remove(name);
								ManagedLinkAttribute managedLinkAttribute = Attribute.GetCustomAttribute(propertyInfo, SPWebPartReflectionHelper.s_managedLinkAttributeType, true) as ManagedLinkAttribute;
								if (managedLinkAttribute != null && managedLinkAttribute.Fixup)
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
								object obj = SPWebPartReflectionHelper.s_excludedProperties[name];
								if (obj != null)
								{
									ActualWebPartType actualWebPartType = (ActualWebPartType)obj;
									if (ActualWebPartType.AspNet == actualWebPartType || flag)
									{
										propertyEntries.Remove(name);
										propertyEntriesNonPersonalizable.Remove(name);
										goto IL_0283;
									}
								}
								propertyEntriesNonPersonalizable[name] = propertyInfo;
								ManagedLinkAttribute managedLinkAttribute = Attribute.GetCustomAttribute(propertyInfo, SPWebPartReflectionHelper.s_managedLinkAttributeType, true) as ManagedLinkAttribute;
								if (managedLinkAttribute != null && managedLinkAttribute.Fixup)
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
					IL_0283:;
				}
			}
		}

		// Token: 0x04018FA0 RID: 102304
		internal static Dictionary<Type, SPWebPartReflectionHelper.SerializerCacheEntry> s_serializerCache = new Dictionary<Type, SPWebPartReflectionHelper.SerializerCacheEntry>();

		// Token: 0x04018FA1 RID: 102305
		internal static ReaderWriterLock s_serializerCacheLock = new ReaderWriterLock();

		// Token: 0x04018FA2 RID: 102306
		internal static Type s_wssWebpartType = typeof(WebPart);

		// Token: 0x04018FA3 RID: 102307
		internal static Type s_multilingualAttributeType = typeof(MultilingualAttribute);

		// Token: 0x04018FA4 RID: 102308
		internal static Type s_personalizableAttributeType = typeof(PersonalizableAttribute);

		// Token: 0x04018FA5 RID: 102309
		internal static Type s_managedLinkAttributeType = typeof(ManagedLinkAttribute);

		// Token: 0x04018FA6 RID: 102310
		internal static Type s_requiresDesignerPermissionAttributeType = typeof(RequiresDesignerPermissionAttribute);

		// Token: 0x04018FA7 RID: 102311
		internal static Type s_designerSerializationVisibilityAttributeType = typeof(DesignerSerializationVisibilityAttribute);

		// Token: 0x04018FA8 RID: 102312
		internal static IDictionary s_excludedProperties;

		// Token: 0x04018FA9 RID: 102313
		private static int s_basePersonalizablePropertyCount = 0;

		// Token: 0x04018FAA RID: 102314
		private static int s_baseManagedLinkCount = 0;

		// Token: 0x02003020 RID: 12320
		internal class SerializerCacheEntry
		{
			// Token: 0x1700993C RID: 39228
			// (get) Token: 0x0601DD39 RID: 122169 RVA: 0x00A4EE60 File Offset: 0x00A4D060
			// (set) Token: 0x0601DD3A RID: 122170 RVA: 0x00A4EE68 File Offset: 0x00A4D068
			internal EffectiveWebPartType EffectiveWebPartType
			{
				get
				{
					return this._effectiveWebPartType;
				}
				set
				{
					this._effectiveWebPartType = value;
				}
			}

			// Token: 0x1700993D RID: 39229
			// (get) Token: 0x0601DD3B RID: 122171 RVA: 0x00A4EE71 File Offset: 0x00A4D071
			// (set) Token: 0x0601DD3C RID: 122172 RVA: 0x00A4EE79 File Offset: 0x00A4D079
			internal bool PropertiesCalculated
			{
				get
				{
					return this._propertiesCalculated;
				}
				set
				{
					this._propertiesCalculated = value;
				}
			}

			// Token: 0x1700993E RID: 39230
			// (get) Token: 0x0601DD3D RID: 122173 RVA: 0x00A4EE82 File Offset: 0x00A4D082
			// (set) Token: 0x0601DD3E RID: 122174 RVA: 0x00A4EE8A File Offset: 0x00A4D08A
			internal int ManagedLinkCount
			{
				get
				{
					return this._managedLinkCount;
				}
				set
				{
					this._managedLinkCount = value;
				}
			}

			// Token: 0x1700993F RID: 39231
			// (get) Token: 0x0601DD3F RID: 122175 RVA: 0x00A4EE93 File Offset: 0x00A4D093
			// (set) Token: 0x0601DD40 RID: 122176 RVA: 0x00A4EE9B File Offset: 0x00A4D09B
			internal Dictionary<string, SPPersonalizablePropertyEntry> PersonalizableProperties
			{
				get
				{
					return this._personalizableProperties;
				}
				set
				{
					this._personalizableProperties = value;
				}
			}

			// Token: 0x17009940 RID: 39232
			// (get) Token: 0x0601DD41 RID: 122177 RVA: 0x00A4EEA4 File Offset: 0x00A4D0A4
			// (set) Token: 0x0601DD42 RID: 122178 RVA: 0x00A4EEAC File Offset: 0x00A4D0AC
			internal Dictionary<string, PropertyInfo> NonPersonalizableProperties
			{
				get
				{
					return this._nonPersonalizableProperties;
				}
				set
				{
					this._nonPersonalizableProperties = value;
				}
			}

			// Token: 0x17009941 RID: 39233
			// (get) Token: 0x0601DD43 RID: 122179 RVA: 0x00A4EEB5 File Offset: 0x00A4D0B5
			// (set) Token: 0x0601DD44 RID: 122180 RVA: 0x00A4EEBD File Offset: 0x00A4D0BD
			internal Guid WebPartTypeID
			{
				get
				{
					return this._webPartTypeID;
				}
				set
				{
					this._webPartTypeID = value;
				}
			}

			// Token: 0x04018FAB RID: 102315
			private EffectiveWebPartType _effectiveWebPartType;

			// Token: 0x04018FAC RID: 102316
			private int _managedLinkCount;

			// Token: 0x04018FAD RID: 102317
			private Dictionary<string, SPPersonalizablePropertyEntry> _personalizableProperties;

			// Token: 0x04018FAE RID: 102318
			private Dictionary<string, PropertyInfo> _nonPersonalizableProperties;

			// Token: 0x04018FAF RID: 102319
			private Guid _webPartTypeID = Guid.Empty;

			// Token: 0x04018FB0 RID: 102320
			private bool _propertiesCalculated;

			// Token: 0x04018FB1 RID: 102321
			internal static Dictionary<Type, SPWebPartReflectionHelper.SerializerCacheEntry> s_serializerCache = new Dictionary<Type, SPWebPartReflectionHelper.SerializerCacheEntry>();

			// Token: 0x04018FB2 RID: 102322
			internal static ReaderWriterLock s_serializerCacheLock = new ReaderWriterLock();
		}

		// Token: 0x02003021 RID: 12321
		internal class DeclaringTypeComparer : IComparer
		{
			// Token: 0x0601DD47 RID: 122183 RVA: 0x00A4EEF0 File Offset: 0x00A4D0F0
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
	}
}
