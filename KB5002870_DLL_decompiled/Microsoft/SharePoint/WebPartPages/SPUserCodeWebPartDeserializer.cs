using System;
using System.Collections.Generic;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPUserCodeWebPartDeserializer : BinaryWebPartDeserializer
{
	private Guid m_webPartTypeID;

	private string m_assemblyFullName;

	private string m_typeFullName;

	private Guid m_solutionId;

	private string m_solutionHash;

	private string m_solutionValidatorsHash;

	private string m_solutionValidationErrorUrl;

	private string m_solutionValidationErrorMessage;

	private byte[] m_allUserProperties;

	private byte[] m_perUserProperties;

	private string[] m_links;

	private bool? m_safeAgainstScript;

	internal SPUserCodeWebPartDeserializer(SPWebPartManager webPartManager, SPSerializationBinderBase serializationBinder, XmlNamespaceManager xmlnsManager, Guid webPartTypeID, string assemblyFullName, string typeFullName, Guid solutionId, string solutionHash, string solutionValidatorsHash, string solutionValidationErrorUrl, string solutionValidationErrorMessage, byte[] userData, byte[] sharedData, string webPartIdProperty, string[] links, bool? safeAgainstScript, Type type, SPWeb spWeb, System.Web.UI.WebControls.WebParts.WebPart applyToControl, BinaryWebPartDeserializerFlag binaryWebPartDeserializerFlags)
		: base(webPartManager, serializationBinder, xmlnsManager, userData, sharedData, webPartIdProperty, links, type, spWeb, applyToControl, binaryWebPartDeserializerFlags)
	{
		m_webPartTypeID = webPartTypeID;
		m_assemblyFullName = assemblyFullName;
		m_typeFullName = typeFullName;
		m_solutionId = solutionId;
		m_solutionHash = solutionHash;
		m_solutionValidatorsHash = solutionValidatorsHash;
		m_solutionValidationErrorUrl = solutionValidationErrorUrl;
		m_solutionValidationErrorMessage = solutionValidationErrorMessage;
		m_allUserProperties = sharedData;
		m_perUserProperties = userData;
		m_links = links;
		m_safeAgainstScript = safeAgainstScript;
	}

	internal SPUserCodeWebPartDeserializer(SPWebPartManager webPartManager, SPSerializationBinderBase serializationBinder, XmlNamespaceManager xmlnsManager, Guid webPartTypeID, string assemblyFullName, string typeFullName, Guid solutionId, string solutionHash, string solutionValidatorsHash, string solutionValidationErrorUrl, string solutionValidationErrorMessage, byte[] userData, byte[] sharedData, string webPartIdProperty, string[] links, bool? safeAgainstScript, SPWeb spWeb, System.Web.UI.WebControls.WebParts.WebPart applyToControl, BinaryWebPartDeserializerFlag binaryWebPartDeserializerFlags)
		: base(webPartManager, serializationBinder, xmlnsManager, userData, sharedData, webPartIdProperty, links, typeof(SPUserCodeWebPart), spWeb, applyToControl, binaryWebPartDeserializerFlags)
	{
		m_webPartTypeID = webPartTypeID;
		m_assemblyFullName = assemblyFullName;
		m_typeFullName = typeFullName;
		m_solutionId = solutionId;
		m_solutionHash = solutionHash;
		m_solutionValidatorsHash = solutionValidatorsHash;
		m_solutionValidationErrorUrl = solutionValidationErrorUrl;
		m_solutionValidationErrorMessage = solutionValidationErrorMessage;
		m_allUserProperties = sharedData;
		m_perUserProperties = userData;
		m_links = links;
		m_safeAgainstScript = safeAgainstScript;
	}

	internal override System.Web.UI.WebControls.WebParts.WebPart Deserialize()
	{
		System.Web.UI.WebControls.WebParts.WebPart webPart = base.Deserialize();
		if (webPart is SPUserCodeWebPart)
		{
			bool propertiesDirty = m_links != null;
			SPUserCodeWebPart sPUserCodeWebPart = webPart as SPUserCodeWebPart;
			sPUserCodeWebPart.SetAssemblyFullName(m_assemblyFullName);
			sPUserCodeWebPart.SetTypeFullName(m_typeFullName);
			sPUserCodeWebPart.SetWebPartData(m_webPartTypeID, m_solutionId, m_solutionHash, m_solutionValidatorsHash, m_solutionValidationErrorUrl, m_solutionValidationErrorMessage, m_allUserProperties, m_perUserProperties, propertiesDirty);
			if (m_safeAgainstScript.HasValue || (!m_safeAgainstScript.HasValue && base.AttachedProperties != null && base.AttachedProperties.Get(sPUserCodeWebPart, "SafeAgainstScript") == null))
			{
				SPAttachedProperty propertyData = new SPAttachedProperty(m_safeAgainstScript.HasValue && m_safeAgainstScript.Value, isPersonalizable: true, PersonalizationScope.Shared);
				if (base.AttachedProperties != null)
				{
					base.AttachedProperties.Set(sPUserCodeWebPart, "SafeAgainstScript", propertyData);
				}
			}
		}
		return webPart;
	}

	protected override void ApplyPersonalizedProperty(Control control, SPPersonalizablePropertyEntry propertyEntry, PersonalizationScope scope, string name, object value)
	{
		SPUserCodeWebPart sPUserCodeWebPart = control as SPUserCodeWebPart;
		if (propertyEntry == null && sPUserCodeWebPart != null)
		{
			SPUserCodePropertyEntry.SetValue(sPUserCodeWebPart, scope, name, value);
		}
		else
		{
			base.ApplyPersonalizedProperty(control, propertyEntry, scope, name, value);
		}
	}

	protected override Dictionary<string, SPPersonalizablePropertyEntry> GetPersonalizableProperties()
	{
		return SPWebPartReflectionHelper.GetPersonalizableProperties(typeof(System.Web.UI.WebControls.WebParts.WebPart));
	}

	protected override Dictionary<string, PropertyInfo> GetNonPersonalizableProperties()
	{
		return SPWebPartReflectionHelper.GetNonPersonalizableProperties(typeof(System.Web.UI.WebControls.WebParts.WebPart));
	}

	protected override object UpdateLinks(object value)
	{
		if (value is Pair)
		{
			Pair pair = value as Pair;
			string popertyValueFromPersisted = SPUserCodePropertyPersistence.GetPopertyValueFromPersisted(pair);
			popertyValueFromPersisted = base.UpdateLinks(popertyValueFromPersisted) as string;
			value = SPUserCodePropertyPersistence.ConvertToPersisted(pair, popertyValueFromPersisted);
		}
		else
		{
			value = base.UpdateLinks(value);
		}
		return value;
	}
}
