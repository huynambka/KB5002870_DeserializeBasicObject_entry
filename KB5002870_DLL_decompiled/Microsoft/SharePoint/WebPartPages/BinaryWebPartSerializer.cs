using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class BinaryWebPartSerializer : BinaryWebPartSerialization
{
	internal enum SegmentType : byte
	{
		PersonalizableProperties,
		NonPersonalizableProperties,
		IPersonalizableProperties,
		AttachedProperties,
		LinkMap,
		Unknown
	}

	private bool m_haveCalledITrackingPersonalizableBeginSave;

	private System.Web.UI.WebControls.WebParts.WebPart m_webPart;

	private Type m_webPartType;

	private SPAttachedProperties m_attachedProperties;

	private Dictionary<string, SPPersonalizablePropertyEntry>[] m_PersonalizableProperties;

	private IDictionary[] m_AttachedPropertiesDictionaries;

	private bool m_calledGetIPersonalizable;

	private PersonalizationDictionary m_iPersonalizableProperties;

	private Control m_defaultControl;

	internal string[][] UnverifiedProperties => GetUnverifiedPersonalizableProperties();

	protected System.Web.UI.WebControls.WebParts.WebPart WebPart => m_webPart;

	protected Type WebPartType => m_webPartType;

	protected SPAttachedProperties AttachedProperties => m_attachedProperties;

	internal static BinaryWebPartSerializer CreateBinaryWebPartSerializer(SPWebPartManager manager, System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (webPart is SPUserCodeWebPart)
		{
			return new SPUserCodeWebPartSerializer(manager, webPart);
		}
		if (webPart is ClientWebPart)
		{
			return new ClientWebPartSerializer(manager, webPart);
		}
		return new BinaryWebPartSerializer(manager, webPart);
	}

	protected BinaryWebPartSerializer(SPWebPartManager manager, System.Web.UI.WebControls.WebParts.WebPart webPart)
		: base(manager)
	{
		m_webPart = webPart;
		m_webPartType = webPart.GetType();
		m_attachedProperties = manager?.AttachedProperties;
	}

	protected virtual int GetManagedLinkCount()
	{
		return SPWebPartReflectionHelper.GetManagedLinkCount(WebPartType);
	}

	protected virtual void OnBeginSerialize()
	{
	}

	protected internal virtual Dictionary<string, SPPersonalizablePropertyEntry>[] GetPersonalizableProperties()
	{
		if (m_PersonalizableProperties == null)
		{
			m_PersonalizableProperties = new Dictionary<string, SPPersonalizablePropertyEntry>[1] { SPWebPartReflectionHelper.GetPersonalizableProperties(WebPartType) };
		}
		return m_PersonalizableProperties;
	}

	protected virtual IDictionary[] GetAttachedProperties()
	{
		if (m_AttachedPropertiesDictionaries == null)
		{
			m_AttachedPropertiesDictionaries = new IDictionary[1] { (AttachedProperties != null) ? AttachedProperties.GetProperties(WebPart) : null };
		}
		return m_AttachedPropertiesDictionaries;
	}

	protected virtual Dictionary<string, PropertyInfo> GetNonPersonalizableProperties()
	{
		return SPWebPartReflectionHelper.GetNonPersonalizableProperties(WebPartType);
	}

	protected virtual string[][] GetUnverifiedPersonalizableProperties()
	{
		return null;
	}

	protected virtual PersonalizationDictionary GetIPersonalizableProperties()
	{
		PersonalizationDictionary personalizationDictionary = null;
		if (m_webPart is IPersonalizable personalizable)
		{
			personalizationDictionary = new PersonalizationDictionary(2);
			personalizable.Save(personalizationDictionary);
		}
		return personalizationDictionary;
	}

	protected virtual object ConvertPropertyValueToLinkFixup(object property, object value)
	{
		return value;
	}

	protected virtual object ConvertFromLinkFixupToPropertyValue(object property, object value)
	{
		return value;
	}

	protected virtual bool DoesPersonalizedPropertValueMatchDefaultValue(SPPersonalizablePropertyEntry spPersonalizablePropertyEntry, object value, Control defaultControl)
	{
		object value2 = spPersonalizablePropertyEntry.GetValue(defaultControl);
		return object.Equals(value, value2);
	}

	protected virtual Control GetDefaultControl()
	{
		if (m_defaultControl == null)
		{
			m_defaultControl = SPWebPartReflectionHelper.GetDefaultControl(m_webPart.GetType());
		}
		return m_defaultControl;
	}

	internal static string GetWebPartControlIdToSerialize(System.Web.UI.WebControls.WebParts.WebPart webPart, SPWebPartManager manager)
	{
		if (string.IsNullOrEmpty(webPart.ID))
		{
			return null;
		}
		Guid storageKey = WSSProps.GetStorageKey(webPart, manager.AttachedProperties);
		string strA = Utility.StorageKeyToID(storageKey);
		if (string.Compare(strA, webPart.ID, StringComparison.OrdinalIgnoreCase) == 0 && !manager.HasSPWebPartConnection(webPart))
		{
			return null;
		}
		return webPart.ID;
	}

	internal IBinaryWebPartDatabaseSerializedData Serialize(SerializationMode mode, BinaryWebPartSerializerFlag binaryWebPartSerializerFlags, SPSerializationBinderBase serializationBinder)
	{
		return Serialize(mode, binaryWebPartSerializerFlags, serializationBinder, null);
	}

	private IBinaryWebPartDatabaseSerializedData Serialize(SerializationMode mode, BinaryWebPartSerializerFlag binaryWebPartSerializerFlags, SPSerializationBinderBase serializationBinder, BinaryWebPartSerializerWriter writer)
	{
		OnBeginSerialize();
		IBinaryWebPartDatabaseSerializedData binaryWebPartDatabaseSerializedData = null;
		if (!m_haveCalledITrackingPersonalizableBeginSave)
		{
			m_haveCalledITrackingPersonalizableBeginSave = true;
			if (m_webPart is ITrackingPersonalizable trackingPersonalizable)
			{
				trackingPersonalizable.BeginSave();
			}
		}
		if (AttachedProperties != null)
		{
			if (SerializationMode.UserAndShared == mode)
			{
				SaveDeletedSPConnections(PersonalizationScope.Shared);
				SaveSPDynamicConnections(PersonalizationScope.Shared);
			}
			SaveDeletedSPConnections(PersonalizationScope.User);
			SaveSPDynamicConnections(PersonalizationScope.User);
		}
		if (writer == null && m_webPart is WebPart webPart)
		{
			EffectiveWebPartType effectiveWebPartType = SPWebPartManager.GetEffectiveWebPartType(m_webPart.GetType(), SerializationTarget.Store);
			if (EffectiveWebPartType.SharePoint == effectiveWebPartType)
			{
				BinaryWebPartSerializedDwpData binaryWebPartSerializedDwpData = new BinaryWebPartSerializedDwpData(mode);
				bool flag = false;
				flag = base.WebPartManager != null && base.WebPartManager.DisableSafeControlsCheck;
				ArrayList links = new ArrayList(15);
				SPSerializationBinderBase serializationBinder2 = ((serializationBinder != null) ? serializationBinder : writer.SerializationBinder);
				if (SerializationMode.UserAndShared == mode)
				{
					DemoteStateIntoSPWebPart(serializationBinder2, webPart, PersonalizationScope.Shared, ref links);
					binaryWebPartSerializedDwpData.SetSharedData(webPart.WriteXmlGlobal(flag));
					string[] sharedDataLinks = null;
					if (links != null && links.Count > 0)
					{
						sharedDataLinks = (string[])links.ToArray(typeof(string));
					}
					binaryWebPartSerializedDwpData.SetSharedDataLinks(sharedDataLinks);
				}
				links.Clear();
				DemoteStateIntoSPWebPart(serializationBinder2, webPart, PersonalizationScope.User, ref links);
				binaryWebPartSerializedDwpData.SetUserData(webPart.WriteXmlPersonal(flag));
				binaryWebPartDatabaseSerializedData = binaryWebPartSerializedDwpData;
				webPart.LocalizePersonalizedProperties();
			}
		}
		if (binaryWebPartDatabaseSerializedData == null)
		{
			if (writer == null)
			{
				writer = new BinaryWebPartSerializerWriter(serializationBinder, mode);
			}
			if (SerializationMode.UserAndShared == mode)
			{
				Serialize(PersonalizationScope.Shared, binaryWebPartSerializerFlags, writer);
			}
			Serialize(PersonalizationScope.User, binaryWebPartSerializerFlags, writer);
			binaryWebPartDatabaseSerializedData = writer;
		}
		return binaryWebPartDatabaseSerializedData;
	}

	private void Serialize(PersonalizationScope scope, BinaryWebPartSerializerFlag binaryWebPartSerializerFlags, BinaryWebPartSerializerWriter writer)
	{
		Control defaultControl = GetDefaultControl();
		if (defaultControl is XsltListViewWebPart xsltListViewWebPart)
		{
			xsltListViewWebPart._bDefaultControl = true;
			if (base.WebPartManager != null && base.WebPartManager.Page != null && base.WebPartManager.Page is WikiEditPage)
			{
				xsltListViewWebPart._bInsideWikiPage = true;
			}
			if (m_webPart != null && m_webPart is XsltListViewWebPart { Web: not null } xsltListViewWebPart2 && !Guid.Empty.Equals(xsltListViewWebPart2.ListId))
			{
				xsltListViewWebPart.Web = xsltListViewWebPart2.Web;
				Guid listId = xsltListViewWebPart2.ListId;
				ULS.SendTraceTag(3465352u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Changing the default XLVWP's ListID to {0}", new object[1] { listId.ToString("B") }));
				xsltListViewWebPart.ListId = listId;
			}
		}
		if (binaryWebPartSerializerFlags.HasFlag(BinaryWebPartSerializerFlag.PropertyMaskNonPersonalized))
		{
			Dictionary<string, PropertyInfo> nonPersonalizableProperties = GetNonPersonalizableProperties();
			if (PersonalizationScope.Shared == scope && nonPersonalizableProperties != null && nonPersonalizableProperties.Count > 0)
			{
				ArrayList arrayList = null;
				foreach (KeyValuePair<string, PropertyInfo> item in nonPersonalizableProperties)
				{
					ArrayList propertyLinks = null;
					PropertyInfo value;
					object obj;
					try
					{
						value = item.Value;
						obj = value.GetValue(m_webPart, null);
						object value2 = value.GetValue(defaultControl, null);
						if (!binaryWebPartSerializerFlags.HasFlag(BinaryWebPartSerializerFlag.SerializeDefaultValues) && object.Equals(obj, value2))
						{
							continue;
						}
					}
					catch
					{
						continue;
					}
					if (arrayList == null)
					{
						arrayList = new ArrayList(1);
						arrayList.Add(obj);
					}
					else
					{
						arrayList[0] = obj;
					}
					try
					{
						byte[] data = Utility.SerializeArrayList(writer.SerializationBinder, arrayList);
						object[] array = BinaryWebPartSerialization.ByteArrayToObjectArray(writer.SerializationBinder, data);
						if (!object.Equals(obj, array[0]))
						{
							continue;
						}
					}
					catch
					{
						continue;
					}
					object obj4 = BinaryWebPartSerialization.TokenizeString(item.Key);
					if (AttachedProperties == null || !(obj4 is int) || 108 != (int)obj4)
					{
						if (!binaryWebPartSerializerFlags.HasFlag(BinaryWebPartSerializerFlag.NoLinkFixup))
						{
							obj = ExtractLinks(value, obj, out propertyLinks);
						}
						writer.AddNonPersonalizedProperty(item.Key, obj, scope, propertyLinks);
					}
				}
			}
		}
		if (binaryWebPartSerializerFlags.HasFlag(BinaryWebPartSerializerFlag.PropertyMaskPersonalized))
		{
			SPUserResourceCollection sPUserResourceCollection = null;
			string text = WSSProps.GetStorageKey(m_webPart, AttachedProperties).ToString();
			if (base.WebPartManager != null && base.WebPartManager.Web != null && base.WebPartManager.Web.IsMultilingual)
			{
				sPUserResourceCollection = base.WebPartManager.Web.UserResources;
			}
			Dictionary<string, SPPersonalizablePropertyEntry>[] personalizableProperties = GetPersonalizableProperties();
			if (personalizableProperties != null && personalizableProperties.Length > 0)
			{
				Dictionary<string, SPPersonalizablePropertyEntry>[] array2 = personalizableProperties;
				foreach (Dictionary<string, SPPersonalizablePropertyEntry> dictionary in array2)
				{
					if (dictionary == null || dictionary.Count <= 0)
					{
						continue;
					}
					foreach (KeyValuePair<string, SPPersonalizablePropertyEntry> item2 in dictionary)
					{
						ArrayList propertyLinks = null;
						SPPersonalizablePropertyEntry value3 = item2.Value;
						if (value3.Scope != scope)
						{
							continue;
						}
						object obj5 = value3.GetValue(m_webPart);
						XmlNode xmlNode = obj5 as XmlNode;
						string text2 = ((xmlNode == null) ? (obj5 as string) : xmlNode.InnerText);
						SPAttachedProperty sPAttachedProperty = ((AttachedProperties == null) ? null : AttachedProperties.Get(m_webPart, item2.Key + "Resource"));
						if (sPAttachedProperty != null)
						{
							SPUserResource sPUserResource = sPUserResourceCollection?["_WP{" + text + "}" + item2.Key];
							string strA = ((sPUserResource != null) ? sPUserResource.Value : SPUtility.GetLocalizedString((sPAttachedProperty.Value is XmlNode) ? ((XmlNode)sPAttachedProperty.Value).InnerText : (sPAttachedProperty.Value as string), null, (uint)CultureInfo.CurrentUICulture.LCID));
							bool flag = true;
							if (string.Compare(strA, text2, ignoreCase: false, CultureInfo.CurrentUICulture) != 0)
							{
								if (sPUserResourceCollection == null)
								{
									flag = false;
								}
								else
								{
									if (sPUserResource == null)
									{
										sPUserResource = new SPUserResource("_WP{" + text + "}" + item2.Key, text2, SPResourceType.MultiLine, sPUserResourceCollection.Parent, null, CultureInfo.CurrentUICulture);
										sPUserResourceCollection.Add(sPUserResource);
									}
									else
									{
										sPUserResource.Value = text2;
										sPUserResource.UpdateInternal();
									}
									if (base.WebPartManager.Web.Language == CultureInfo.CurrentUICulture.LCID)
									{
										flag = false;
										sPAttachedProperty.Value = obj5;
									}
								}
							}
							if (flag)
							{
								obj5 = sPAttachedProperty.Value;
							}
						}
						else if (!string.IsNullOrEmpty(text2) && text2.Contains("$Resources"))
						{
							bool flag2 = value3.GetMultilingualAttribute() != null;
							text2 = SPUtility.GetLocalizedString(text2, null, flag2 ? ((uint)CultureInfo.CurrentUICulture.LCID) : base.WebPartManager.Web.Language);
							if (flag2 && AttachedProperties != null)
							{
								if (xmlNode != null)
								{
									xmlNode.InnerText = text2;
								}
								value3.SetValue(m_webPart, (xmlNode != null) ? ((object)xmlNode) : ((object)text2));
								sPAttachedProperty = new SPAttachedProperty(obj5, isPersonalizable: false, PersonalizationScope.Shared);
								AttachedProperties.Set(m_webPart, item2.Key + "Resource", sPAttachedProperty);
							}
							else
							{
								if (xmlNode != null)
								{
									xmlNode.InnerText = text2;
									obj5 = xmlNode;
								}
								else
								{
									obj5 = text2;
								}
								value3.SetValue(m_webPart, obj5);
							}
						}
						if (binaryWebPartSerializerFlags.HasFlag(BinaryWebPartSerializerFlag.SerializeDefaultValues) || !DoesPersonalizedPropertValueMatchDefaultValue(value3, obj5, defaultControl))
						{
							if (PersonalizationScope.Shared == scope && !binaryWebPartSerializerFlags.HasFlag(BinaryWebPartSerializerFlag.NoLinkFixup))
							{
								obj5 = ExtractLinks(value3, obj5, out propertyLinks);
							}
							writer.AddPersonalizedProperty(item2.Key, obj5, scope, propertyLinks);
						}
					}
				}
			}
		}
		if (binaryWebPartSerializerFlags.HasFlag(BinaryWebPartSerializerFlag.PropertyMaskAttachedProperty))
		{
			IDictionary[] attachedProperties = GetAttachedProperties();
			if (attachedProperties != null && attachedProperties.Length > 0)
			{
				IDictionary[] array3 = attachedProperties;
				foreach (IDictionary dictionary2 in array3)
				{
					if (dictionary2 == null || dictionary2.Count <= 0)
					{
						continue;
					}
					foreach (DictionaryEntry item3 in dictionary2)
					{
						ArrayList propertyLinks = null;
						SPAttachedProperty sPAttachedProperty2 = (SPAttachedProperty)item3.Value;
						if (sPAttachedProperty2 != null && sPAttachedProperty2.IsPersonalizable && sPAttachedProperty2.Scope == scope)
						{
							string propertyName = (string)item3.Key;
							if (PersonalizationScope.Shared == scope && !binaryWebPartSerializerFlags.HasFlag(BinaryWebPartSerializerFlag.NoLinkFixup))
							{
								sPAttachedProperty2.Value = ExtractLinks(propertyName, sPAttachedProperty2.Value, sPAttachedProperty2.Fixup, sPAttachedProperty2.ConvertServerLinksToRelative, out propertyLinks);
							}
							writer.AddAttachedProperty((string)item3.Key, sPAttachedProperty2.Value, scope, propertyLinks);
						}
					}
				}
			}
		}
		if (!binaryWebPartSerializerFlags.HasFlag(BinaryWebPartSerializerFlag.PropertyMaskIPersonalizable))
		{
			return;
		}
		if (!m_calledGetIPersonalizable)
		{
			m_iPersonalizableProperties = GetIPersonalizableProperties();
			m_calledGetIPersonalizable = true;
		}
		if (m_iPersonalizableProperties == null || m_iPersonalizableProperties.Count <= 0)
		{
			return;
		}
		foreach (DictionaryEntry iPersonalizableProperty in m_iPersonalizableProperties)
		{
			PersonalizationEntry personalizationEntry = (PersonalizationEntry)iPersonalizableProperty.Value;
			if (personalizationEntry.Scope == scope)
			{
				writer.AddIPersonalizableProperty((string)iPersonalizableProperty.Key, personalizationEntry.Value, scope);
			}
		}
	}

	private void SaveDeletedSPConnections(PersonalizationScope scope)
	{
		ArrayList arrayList = new ArrayList();
		foreach (WebPartConnection aspStaticConnection in base.WebPartManager.AspStaticConnections)
		{
			if (SPWebPartManager.IsStorageWebPart(aspStaticConnection, m_webPart) && base.WebPartManager.AspConnectionDeleted(aspStaticConnection))
			{
				arrayList.Add(aspStaticConnection);
			}
		}
		foreach (WebPartConnection aspDynamicConnection in base.WebPartManager.AspDynamicConnections)
		{
			if (SPWebPartManager.IsStorageWebPart(aspDynamicConnection, m_webPart) && base.WebPartManager.AspConnectionDeleted(aspDynamicConnection))
			{
				arrayList.Add(aspDynamicConnection);
			}
		}
		if (arrayList.Count > 0)
		{
			string[] array = new string[arrayList.Count];
			for (int i = 0; i < arrayList.Count; i++)
			{
				WebPartConnection webPartConnection3 = (WebPartConnection)arrayList[i];
				array[i] = webPartConnection3.ID;
			}
			SPAttachedProperty propertyData = new SPAttachedProperty(array, isPersonalizable: true, scope);
			if (scope == PersonalizationScope.User)
			{
				AttachedProperties.Set(m_webPart, "DeletedSPConnectionsUser", propertyData);
			}
			else
			{
				AttachedProperties.Set(m_webPart, "DeletedSPConnectionsShared", propertyData);
			}
		}
		else if (base.WebPartManager.ConnectionsLoadedFromDB)
		{
			if (scope == PersonalizationScope.User)
			{
				AttachedProperties.Remove(m_webPart, "DeletedSPConnectionsUser");
			}
			else
			{
				AttachedProperties.Remove(m_webPart, "DeletedSPConnectionsShared");
			}
		}
	}

	private void SaveSPDynamicConnections(PersonalizationScope scope)
	{
		ArrayList arrayList = new ArrayList();
		foreach (SPWebPartConnection sPDynamicConnection in base.WebPartManager.SPDynamicConnections)
		{
			if (SPWebPartManager.IsStorageWebPart(sPDynamicConnection, m_webPart) && ((scope == PersonalizationScope.User && !sPDynamicConnection.IsShared) || (scope == PersonalizationScope.Shared && sPDynamicConnection.IsShared)))
			{
				arrayList.Add(sPDynamicConnection);
			}
		}
		if (arrayList.Count > 0)
		{
			SPConnectionsAttachedPropertyData value = SPConnectionsAttachedPropertyData.Create(arrayList, base.WebPartManager);
			SPAttachedProperty sPAttachedProperty = new SPAttachedProperty(value, isPersonalizable: true, scope);
			if (scope == PersonalizationScope.User)
			{
				AttachedProperties.Set(m_webPart, "SPConnectionsUser", sPAttachedProperty);
				return;
			}
			sPAttachedProperty.Fixup = true;
			sPAttachedProperty.ConvertServerLinksToRelative = false;
			AttachedProperties.Set(m_webPart, "SPConnectionsShared", sPAttachedProperty);
		}
		else if (base.WebPartManager.ConnectionsLoadedFromDB)
		{
			if (scope == PersonalizationScope.User)
			{
				AttachedProperties.Remove(m_webPart, "SPConnectionsUser");
			}
			else
			{
				AttachedProperties.Remove(m_webPart, "SPConnectionsShared");
			}
		}
	}

	private void DemoteStateIntoSPWebPart(SPSerializationBinderBase serializationBinder, System.Web.UI.WebControls.WebParts.WebPart aspWebPart, PersonalizationScope scope, ref ArrayList links)
	{
		if (aspWebPart is WebPart webPart)
		{
			webPart.DemoteAttachedProperties(serializationBinder, scope, ref links);
		}
	}

	private object ExtractLinks(object property, object value, out ArrayList propertyLinks)
	{
		propertyLinks = null;
		ManagedLinkAttribute managedLinkAttribute = null;
		if (property is SPPersonalizablePropertyEntry)
		{
			managedLinkAttribute = ((SPPersonalizablePropertyEntry)property).GetManagedLinkAttribute();
		}
		else if (property is PropertyInfo)
		{
			managedLinkAttribute = SPWebPartReflectionHelper.GetManagedLinkAttribute((PropertyInfo)property);
		}
		if (managedLinkAttribute != null)
		{
			string propertyName = string.Empty;
			if (property is SPPersonalizablePropertyEntry)
			{
				propertyName = ((SPPersonalizablePropertyEntry)property).Name;
			}
			else if (property is PropertyInfo)
			{
				propertyName = ((PropertyInfo)property).Name;
			}
			value = ConvertPropertyValueToLinkFixup(property, value);
			propertyLinks = new ArrayList(1);
			value = BinaryWebPartSerializerHelper.ExtractLinks(propertyName, value, managedLinkAttribute.Fixup, managedLinkAttribute.ConvertServerLinksToRelative, base.WebPartManager, ref propertyLinks);
			value = ConvertFromLinkFixupToPropertyValue(property, value);
			if (!(value is IList))
			{
				if (property is SPPersonalizablePropertyEntry)
				{
					((SPPersonalizablePropertyEntry)property).SetValue(m_webPart, value);
				}
				else if (property is PropertyInfo)
				{
					((PropertyInfo)property).SetValue(m_webPart, value, null);
				}
			}
		}
		return value;
	}

	private object ExtractLinks(string propertyName, object value, bool fixup, bool convertServerLinksToRelative, out ArrayList propertyLinks)
	{
		propertyLinks = new ArrayList(1);
		value = BinaryWebPartSerializerHelper.ExtractLinks(propertyName, value, fixup, convertServerLinksToRelative, base.WebPartManager, ref propertyLinks);
		return value;
	}

	internal static int SerializationVersion(byte[] userData, byte[] sharedData)
	{
		if ((sharedData != null && 1 == sharedData[0] && 5 == sharedData[1]) || (userData != null && 1 == userData[0] && 5 == userData[1]))
		{
			return 1;
		}
		return 2;
	}
}
