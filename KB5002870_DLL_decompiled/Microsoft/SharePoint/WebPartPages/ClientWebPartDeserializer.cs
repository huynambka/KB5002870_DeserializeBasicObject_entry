using System;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages;

internal class ClientWebPartDeserializer : BinaryWebPartDeserializer
{
	private bool m_applyOperation;

	internal ClientWebPartDeserializer(SPWebPartManager webPartManager, SPSerializationBinderBase serializationBinder, XmlNamespaceManager xmlnsManager, byte[] userData, byte[] sharedData, string webPartIdProperty, string[] links, Type type, SPWeb spWeb, System.Web.UI.WebControls.WebParts.WebPart applyToControl, BinaryWebPartDeserializerFlag binaryWebPartDeserializerFlags, Guid? storageKey = null, string propertyResources = null)
		: base(webPartManager, serializationBinder, xmlnsManager, userData, sharedData, webPartIdProperty, links, type, spWeb, applyToControl, binaryWebPartDeserializerFlags, storageKey, propertyResources)
	{
		m_applyOperation = applyToControl != null;
	}

	protected override void OnPostApplyProperties(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (!m_applyOperation)
		{
			ClientWebPart clientWebPart = webPart as ClientWebPart;
			if (base.WebPartManager != null && base.WebPartManager.Web != null)
			{
				SPWeb web = base.WebPartManager.Web;
				clientWebPart.Web = web;
			}
		}
	}

	internal override System.Web.UI.WebControls.WebParts.WebPart Deserialize()
	{
		return base.Deserialize();
	}

	protected override void ApplyPersonalizedProperty(Control control, SPPersonalizablePropertyEntry propertyEntry, PersonalizationScope scope, string name, object value)
	{
		ClientWebPart clientWebPart = control as ClientWebPart;
		if (propertyEntry == null && clientWebPart != null)
		{
			ClientWebPartPropertyEntry.SetValue(clientWebPart, name, value);
		}
		else
		{
			base.ApplyPersonalizedProperty(control, propertyEntry, scope, name, value);
		}
	}
}
