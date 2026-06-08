using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class BinaryWebPartDeserializer : BinaryWebPartSerialization
{
	private enum SerializedObjectLocations : byte
	{
		MajorVersion,
		MinorVersion,
		SegmentCount,
		FirstSegmentType
	}

	private SPSerializationBinderBase m_serializationBinder;

	private XmlNamespaceManager m_xmlnsManager;

	private SPWeb m_web;

	private System.Web.UI.WebControls.WebParts.WebPart m_applyToControl;

	private BinaryWebPartDeserializerFlag m_binaryWebPartDeserializerFlags;

	private Type m_type;

	private byte[] m_userData;

	private byte[] m_sharedData;

	private string[] m_links;

	private Guid m_storageKey;

	private string m_propertyResources;

	private SPAttachedProperties m_attachedProperties;

	private IDictionary m_unknownProperties;

	private PersonalizationDictionary m_iPersonalizableProperties;

	private int m_sharedMajorVersion;

	private int m_sharedMinorVersion;

	private object[] m_sharedObjects;

	private int m_userMajorVersion;

	private int m_userMinorVersion;

	private object[] m_userObjects;

	private string m_webPartIdProperty;

	private int m_linkIndex;

	private PersonalizationScope m_scope;

	private object[] m_activeObjects;

	private int m_index;

	private int m_count;

	private bool m_exportToWspAsBlob;

	private short m_segmentType;

	private bool m_HasNonPersonalizable;

	private bool m_HasAttachedProperties;

	protected SPAttachedProperties AttachedProperties => m_attachedProperties;

	protected BinaryWebPartDeserializerFlag BinaryWebPartDeserializerFlags => m_binaryWebPartDeserializerFlags;

	protected SPSerializationBinderBase SerializationBinder => m_serializationBinder;

	private IDictionary UnknownProperties => m_unknownProperties;

	private PersonalizationDictionary IPersonalizableProperties
	{
		get
		{
			return m_iPersonalizableProperties;
		}
		set
		{
			m_iPersonalizableProperties = value;
		}
	}

	internal bool HasNonPersonalizable
	{
		get
		{
			return m_HasNonPersonalizable;
		}
		set
		{
			m_HasNonPersonalizable = value;
		}
	}

	internal bool HasAttachedProperties
	{
		get
		{
			return m_HasAttachedProperties;
		}
		set
		{
			m_HasAttachedProperties = value;
		}
	}

	internal string[] Links => m_links;

	internal object[] UserObjects => m_userObjects;

	internal object[] SharedObjects => m_sharedObjects;

	internal PersonalizationScope Scope
	{
		get
		{
			return m_scope;
		}
		set
		{
			m_scope = value;
			m_activeObjects = ((m_scope == PersonalizationScope.User) ? m_userObjects : m_sharedObjects);
			m_index = 3;
		}
	}

	internal int SerializationMajorVersion
	{
		get
		{
			if (m_scope != PersonalizationScope.User)
			{
				return m_sharedMajorVersion;
			}
			return m_userMajorVersion;
		}
	}

	internal int SerializationMinorVersion
	{
		get
		{
			if (m_scope != PersonalizationScope.User)
			{
				return m_sharedMinorVersion;
			}
			return m_userMinorVersion;
		}
	}

	internal static BinaryWebPartDeserializer CreateBinaryDeserializer(SPWebPartManager webPartManager, SPSerializationBinderBase serializationBinder, XmlNamespaceManager xmlnsManager, Guid webPartTypeID, string assemblyFullName, string typeFullName, Guid solutionId, string solutionHash, string solutionValidatorsHash, string solutionValidationErrorUrl, string solutionValidationErrorMessage, byte[] userData, byte[] sharedData, string webPartIdProperty, string[] links, bool? safeAgainstScript, Type type, SPWeb spWeb, System.Web.UI.WebControls.WebParts.WebPart applyToControl, BinaryWebPartDeserializerFlag binaryWebPartDeserializerFlags, Guid? storageKey = null, string propertyResources = null)
	{
		if (type.Equals(typeof(SPUserCodeWebPart)))
		{
			return new SPUserCodeWebPartDeserializer(webPartManager, serializationBinder, xmlnsManager, webPartTypeID, assemblyFullName, typeFullName, solutionId, solutionHash, solutionValidatorsHash, solutionValidationErrorUrl, solutionValidationErrorMessage, userData, sharedData, webPartIdProperty, links, safeAgainstScript, type, spWeb, applyToControl, binaryWebPartDeserializerFlags);
		}
		if (type.Equals(typeof(ClientWebPart)))
		{
			return new ClientWebPartDeserializer(webPartManager, serializationBinder, xmlnsManager, userData, sharedData, webPartIdProperty, links, type, spWeb, applyToControl, binaryWebPartDeserializerFlags, storageKey, propertyResources);
		}
		return new BinaryWebPartDeserializer(webPartManager, serializationBinder, xmlnsManager, userData, sharedData, webPartIdProperty, links, type, spWeb, applyToControl, binaryWebPartDeserializerFlags, storageKey, propertyResources);
	}

	protected BinaryWebPartDeserializer(SPWebPartManager webPartManager, SPSerializationBinderBase serializationBinder, XmlNamespaceManager xmlnsManager, byte[] userData, byte[] sharedData, string webPartIdProperty, string[] links, Type type, SPWeb spWeb, System.Web.UI.WebControls.WebParts.WebPart applyToControl, BinaryWebPartDeserializerFlag binaryWebPartDeserializerFlags, Guid? storageKey = null, string propertyResources = null)
		: base(webPartManager)
	{
		m_serializationBinder = serializationBinder;
		m_xmlnsManager = xmlnsManager;
		m_userData = userData;
		m_sharedData = sharedData;
		m_webPartIdProperty = webPartIdProperty;
		m_links = links;
		m_storageKey = ((!storageKey.HasValue) ? Guid.Empty : storageKey.Value);
		m_propertyResources = propertyResources;
		m_type = type;
		m_web = spWeb;
		m_applyToControl = applyToControl;
		m_binaryWebPartDeserializerFlags = binaryWebPartDeserializerFlags;
		m_attachedProperties = ((webPartManager != null) ? (m_attachedProperties = webPartManager.AttachedProperties) : null);
	}

	internal virtual System.Web.UI.WebControls.WebParts.WebPart Deserialize()
	{
		string[] links = m_links;
		System.Web.UI.WebControls.WebParts.WebPart webPart = LoadInitialWebPart();
		ITrackingPersonalizable trackingPersonalizable = null;
		if (!m_binaryWebPartDeserializerFlags.HasFlag(BinaryWebPartDeserializerFlag.DataNeedsValidation))
		{
			trackingPersonalizable = webPart as ITrackingPersonalizable;
		}
		trackingPersonalizable?.BeginLoad();
		try
		{
			if (SharedObjects != null)
			{
				Scope = PersonalizationScope.Shared;
				ApplyPropertyState(webPart);
			}
			if (!string.IsNullOrEmpty(m_webPartIdProperty))
			{
				webPart.ID = m_webPartIdProperty;
			}
			if (UserObjects != null)
			{
				Scope = PersonalizationScope.User;
				ApplyPropertyState(webPart);
			}
			if (AttachedProperties != null)
			{
				Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties = GetPersonalizableProperties();
				bool isMultilingual = base.WebPartManager.Web.IsMultilingual;
				XmlDocument xmlDocument = null;
				if (isMultilingual && base.WebPartManager.Web.Language == CultureInfo.CurrentUICulture.LCID && !string.IsNullOrEmpty(m_propertyResources))
				{
					xmlDocument = new XmlDocument();
					using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(m_propertyResources));
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				foreach (KeyValuePair<string, SPPersonalizablePropertyEntry> item in personalizableProperties)
				{
					try
					{
						SPPersonalizablePropertyEntry value = item.Value;
						if (webPart is IListWebPart && (value.Name == "TemplateName" || value.Name == "ShowToolbarWithRibbon" || value.Name == "ListViewXml" || value.Name == "ViewContentTypeId" || value.Name == "GhostedXslLink" || value.Name == "BaseXsltHashKey"))
						{
							continue;
						}
						object value2 = value.GetValue(webPart);
						string text = null;
						XmlNode xmlNode = value2 as XmlNode;
						text = ((xmlNode == null) ? (value2 as string) : xmlNode.InnerText);
						if ((!isMultilingual || value.GetMultilingualAttribute() == null) && (string.IsNullOrEmpty(text) || !text.Contains("$Resources")))
						{
							continue;
						}
						if (value.GetMultilingualAttribute() != null)
						{
							SPAttachedProperty propertyData = new SPAttachedProperty(value2, isPersonalizable: false, PersonalizationScope.Shared);
							AttachedProperties.Set(webPart, value.Name + "Resource", propertyData);
						}
						if (isMultilingual)
						{
							string text2 = null;
							if (base.WebPartManager.Web.Language == CultureInfo.CurrentUICulture.LCID)
							{
								if (xmlDocument != null)
								{
									XmlNode xmlNode2 = xmlDocument.SelectSingleNode(string.Concat("*/R[@Name='_WP{", m_storageKey, "}", value.Name, "']"));
									if (xmlNode2 != null)
									{
										text2 = xmlNode2.Attributes["Value"].Value;
									}
								}
							}
							else
							{
								SPUserResource sPUserResource = base.WebPartManager.Web.UserResources[string.Concat("_WP{", m_storageKey, "}", value.Name)];
								if (sPUserResource != null)
								{
									text2 = sPUserResource.Value;
								}
							}
							text = ((text2 != null) ? text2 : SPUtility.GetLocalizedString(text, null, (uint)CultureInfo.CurrentUICulture.LCID));
						}
						else
						{
							text = SPUtility.GetLocalizedString(text, null, base.WebPartManager.Web.Language);
						}
						if (xmlNode != null)
						{
							xmlNode.InnerText = text;
							value2 = xmlNode;
						}
						else
						{
							value2 = text;
						}
						value.SetValue(webPart, value2);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(794889u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "Attemping to get/set property {0} for WebPart {1} returned error {2}.", item.Value.Name, webPart.GetType().AssemblyQualifiedName, ex.Message);
					}
				}
			}
			if (links != null && PersonalizationScope.Shared == base.WebPartManager.Scope)
			{
				((SPWebPartPersonalization)base.WebPartManager.Personalization).SetWebPartDirty(webPart);
			}
			if (IPersonalizableProperties != null && webPart is IPersonalizable personalizable)
			{
				personalizable.Load(IPersonalizableProperties);
			}
			OnPostApplyProperties(webPart);
			IDictionary unknownProperties = UnknownProperties;
			if (unknownProperties != null && webPart is IVersioningPersonalizable versioningPersonalizable)
			{
				versioningPersonalizable.Load(unknownProperties);
				unknownProperties = null;
			}
		}
		finally
		{
			trackingPersonalizable?.EndLoad();
		}
		if (m_exportToWspAsBlob)
		{
			ApplyAttachedProperty(webPart, isPersonalizable: false, PersonalizationScope.Shared, "ExportToWspAsBlob", null);
		}
		return webPart;
	}

	protected virtual Dictionary<string, SPPersonalizablePropertyEntry> GetPersonalizableProperties()
	{
		return SPWebPartReflectionHelper.GetPersonalizableProperties(m_type);
	}

	protected virtual Dictionary<string, PropertyInfo> GetNonPersonalizableProperties()
	{
		return SPWebPartReflectionHelper.GetNonPersonalizableProperties(m_type);
	}

	protected virtual void ApplyPersonalizedProperty(Control control, SPPersonalizablePropertyEntry propertyEntry, PersonalizationScope scope, string name, object value)
	{
		if (propertyEntry != null)
		{
			try
			{
				propertyEntry.SetValue(control, value);
				return;
			}
			catch
			{
				if (m_binaryWebPartDeserializerFlags.HasFlag(BinaryWebPartDeserializerFlag.IVersioningSupportForPropertySetValueErrors))
				{
					AddUnknownProperty(name, value);
					return;
				}
				throw;
			}
		}
		AddUnknownProperty(name, value);
	}

	protected virtual void ApplyAttachedProperty(Control control, bool isPersonalizable, PersonalizationScope scope, string name, object value)
	{
		if (m_attachedProperties != null)
		{
			SPAttachedProperty propertyData = new SPAttachedProperty(value, isPersonalizable, scope);
			m_attachedProperties.Set(control, name, propertyData);
		}
	}

	protected virtual System.Web.UI.WebControls.WebParts.WebPart GetInitialControlForDeserialization(Type type)
	{
		if (m_applyToControl == null)
		{
			m_applyToControl = SPWebPartReflectionHelper.GetDefaultControl(type);
		}
		return m_applyToControl;
	}

	protected virtual void OnPostApplyProperties(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
	}

	private void AddUnknownProperty(string name, object value)
	{
		if (m_unknownProperties == null)
		{
			m_unknownProperties = new HybridDictionary(2);
		}
		m_unknownProperties.Add(name, value);
	}

	private void ApplyPropertyState(Control control)
	{
		PersonalizationScope scope = Scope;
		if (2 != SerializationMajorVersion || (3 != SerializationMinorVersion && 2 != SerializationMinorVersion))
		{
			return;
		}
		string text = string.Empty;
		while (GetNextSegment())
		{
			switch (GetSegmentType())
			{
			case 4:
			{
				if (Links == null || PersonalizationScope.Shared != scope)
				{
					SkipSegment();
					break;
				}
				for (int num = ObjectCount(); num > 0; num--)
				{
					int num2 = (int)GetNextObject();
					object value5 = SharedObjects[num2];
					value5 = UpdateLinks(value5);
					SharedObjects[num2] = value5;
				}
				break;
			}
			case 1:
			{
				Dictionary<string, PropertyInfo> nonPersonalizableProperties = GetNonPersonalizableProperties();
				int num = ObjectCount();
				try
				{
					if (num > 0)
					{
						m_exportToWspAsBlob = true;
					}
					while (num > 0)
					{
						text = BinaryWebPartSerialization.ResolveTokenizedString(this);
						object nextObject = GetNextObject();
						if (!nonPersonalizableProperties.TryGetValue(text, out var value2) || (m_binaryWebPartDeserializerFlags.HasFlag(BinaryWebPartDeserializerFlag.TreatPropertyNamesAsCaseSensitive) && string.CompareOrdinal(text, value2.Name) != 0))
						{
							bool flag = true;
							bool flag2 = m_type.FullName.Equals("Microsoft.ReportingServices.SharePoint.UI.WebParts.ReportViewerWebPart");
							if (flag2 & !SPKillSwitch.IsActivated(new Guid("a7863c78-34f4-485a-891e-0f82c708060f"), "12/3/2015", "SPPPLAT_ReportViewerWebPartDeserialization"))
							{
								Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties2 = GetPersonalizableProperties();
								if (personalizableProperties2.TryGetValue(text, out var value3))
								{
									value3.SetValue(control, nextObject);
									flag = false;
								}
							}
							if (flag)
							{
								AddUnknownProperty(text, nextObject);
							}
						}
						else
						{
							try
							{
								value2.SetValue(control, nextObject, null);
							}
							catch
							{
								if (!m_binaryWebPartDeserializerFlags.HasFlag(BinaryWebPartDeserializerFlag.IVersioningSupportForPropertySetValueErrors))
								{
									throw;
								}
								AddUnknownProperty(text, nextObject);
							}
						}
						num -= 2;
					}
				}
				catch (Exception ex2)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("PropertySetError") + control.GetType().FullName + ":" + text + " - " + ex2.Message);
				}
				break;
			}
			case 0:
			{
				Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties = GetPersonalizableProperties();
				int num = ObjectCount();
				try
				{
					while (num > 0)
					{
						text = BinaryWebPartSerialization.ResolveTokenizedString(this);
						object nextObject = GetNextObject();
						if (!personalizableProperties.TryGetValue(text, out var value) || (m_binaryWebPartDeserializerFlags.HasFlag(BinaryWebPartDeserializerFlag.TreatPropertyNamesAsCaseSensitive) && string.CompareOrdinal(text, value.Name) != 0))
						{
							value = null;
						}
						ApplyPersonalizedProperty(control, value, scope, text, nextObject);
						num -= 2;
					}
				}
				catch (Exception ex)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("PropertySetError") + control.GetType().FullName + ":" + text + " - " + ex.Message);
				}
				break;
			}
			case 2:
			{
				PersonalizationDictionary personalizationDictionary = IPersonalizableProperties;
				int num = ObjectCount();
				if (personalizationDictionary == null)
				{
					personalizationDictionary = (IPersonalizableProperties = new PersonalizationDictionary(num * 2));
				}
				while (num > 0)
				{
					text = (string)GetNextObject();
					object nextObject = GetNextObject();
					PersonalizationEntry value4 = new PersonalizationEntry(nextObject, scope);
					personalizationDictionary[text] = value4;
					num -= 2;
				}
				break;
			}
			case 3:
			{
				int num = ObjectCount();
				if (num > 0)
				{
					m_exportToWspAsBlob = true;
				}
				while (num > 0)
				{
					text = BinaryWebPartSerialization.ResolveTokenizedString(this);
					object nextObject = GetNextObject();
					ApplyAttachedProperty(control, isPersonalizable: true, scope, text, nextObject);
					num -= 2;
				}
				break;
			}
			}
		}
	}

	protected virtual System.Web.UI.WebControls.WebParts.WebPart LoadInitialWebPart()
	{
		System.Web.UI.WebControls.WebParts.WebPart webPart = null;
		bool flag = false;
		bool flag2 = false;
		if (m_sharedData != null)
		{
			m_sharedMajorVersion = m_sharedData[0];
			m_sharedMinorVersion = m_sharedData[1];
			if (1 == m_sharedMajorVersion && 5 == m_sharedMinorVersion)
			{
				flag2 = true;
			}
		}
		if (m_userData != null)
		{
			m_userMajorVersion = m_userData[0];
			m_userMinorVersion = m_userData[1];
			if (1 == m_userMajorVersion && 5 == m_userMinorVersion)
			{
				flag = true;
			}
		}
		else
		{
			flag = flag2;
		}
		if (m_sharedData == null)
		{
			flag2 = flag;
		}
		if (flag2 || flag)
		{
			try
			{
				webPart = WebPart.ParseCompressed(base.WebPartManager, m_xmlnsManager, flag ? m_userData : null, flag2 ? m_sharedData : null, m_links, m_type, m_web);
				if (SPWebPartManager.GetEffectiveWebPartType(m_type, SerializationTarget.Store) == EffectiveWebPartType.AspNet)
				{
					EffectedProperties value = ((!flag2) ? EffectedProperties.User : (flag ? EffectedProperties.All : EffectedProperties.Shared));
					WSSProps.SetIsDirty(webPart, value, m_attachedProperties);
				}
			}
			catch
			{
				if (m_sharedData != null || m_userData != null)
				{
					throw;
				}
			}
		}
		if (!flag2 || !flag)
		{
			if (!flag && m_userData != null)
			{
				m_userObjects = BinaryWebPartSerialization.ByteArrayToObjectArray(SerializationBinder, m_userData);
				m_userMajorVersion = (int)m_userObjects[0];
				m_userMinorVersion = (int)m_userObjects[1];
			}
			if (!flag2 && m_sharedData != null)
			{
				m_sharedObjects = BinaryWebPartSerialization.ByteArrayToObjectArray(SerializationBinder, m_sharedData);
				m_sharedMajorVersion = (int)m_sharedObjects[0];
				m_sharedMinorVersion = (int)m_sharedObjects[1];
			}
			webPart = GetInitialControlForDeserialization(m_type);
			if (m_links != null && m_attachedProperties != null)
			{
				WSSProps.SetIsDirty(webPart, EffectedProperties.Shared, m_attachedProperties);
			}
		}
		return webPart;
	}

	internal bool GetNextSegment()
	{
		if (m_activeObjects != null && m_index >= m_activeObjects.Length)
		{
			return false;
		}
		for (m_segmentType = ((m_activeObjects[m_index] is BinaryWebPartSerializer.SegmentType) ? ((short)(BinaryWebPartSerializer.SegmentType)m_activeObjects[m_index++]) : ((short)m_activeObjects[m_index++])); m_segmentType >= 5; m_segmentType = ((m_activeObjects[m_index] is BinaryWebPartSerializer.SegmentType) ? ((short)(BinaryWebPartSerializer.SegmentType)m_activeObjects[m_index++]) : ((short)m_activeObjects[m_index++])))
		{
			m_index += 1 + (int)m_activeObjects[m_index];
			if (m_index >= m_activeObjects.Length)
			{
				return false;
			}
		}
		return true;
	}

	internal void SkipSegment()
	{
		m_index += 1 + (int)m_activeObjects[m_index];
	}

	internal short GetSegmentType()
	{
		return m_segmentType;
	}

	internal int ObjectCount()
	{
		m_count = (int)m_activeObjects[m_index++];
		return m_count;
	}

	internal object GetNextObject()
	{
		return m_activeObjects[m_index++];
	}

	private string GetNextLink()
	{
		if (Links != null)
		{
			return Links[m_linkIndex++];
		}
		return null;
	}

	protected virtual object UpdateLinks(object value)
	{
		BinaryWebPartSerializerHelper.GetNextLinkMethod getNextLink = GetNextLink;
		return BinaryWebPartSerializerHelper.UpdateLinks(value, getNextLink);
	}
}
