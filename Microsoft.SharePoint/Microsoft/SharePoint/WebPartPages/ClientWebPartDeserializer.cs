using System;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02003003 RID: 12291
	internal class ClientWebPartDeserializer : BinaryWebPartDeserializer
	{
		// Token: 0x0601DC46 RID: 121926 RVA: 0x00A490A4 File Offset: 0x00A472A4
		internal ClientWebPartDeserializer(SPWebPartManager webPartManager, SPSerializationBinderBase serializationBinder, XmlNamespaceManager xmlnsManager, byte[] userData, byte[] sharedData, string webPartIdProperty, string[] links, Type type, SPWeb spWeb, WebPart applyToControl, BinaryWebPartDeserializerFlag binaryWebPartDeserializerFlags, Guid? storageKey = null, string propertyResources = null)
			: base(webPartManager, serializationBinder, xmlnsManager, userData, sharedData, webPartIdProperty, links, type, spWeb, applyToControl, binaryWebPartDeserializerFlags, storageKey, propertyResources)
		{
			this.m_applyOperation = applyToControl != null;
		}

		// Token: 0x0601DC47 RID: 121927 RVA: 0x00A490DC File Offset: 0x00A472DC
		protected override void OnPostApplyProperties(WebPart webPart)
		{
			if (!this.m_applyOperation)
			{
				ClientWebPart clientWebPart = webPart as ClientWebPart;
				if (base.WebPartManager != null && base.WebPartManager.Web != null)
				{
					SPWeb web = base.WebPartManager.Web;
					clientWebPart.Web = web;
				}
			}
		}

		// Token: 0x0601DC48 RID: 121928 RVA: 0x00A49120 File Offset: 0x00A47320
		internal override WebPart Deserialize()
		{
			return base.Deserialize();
		}

		// Token: 0x0601DC49 RID: 121929 RVA: 0x00A49138 File Offset: 0x00A47338
		protected override void ApplyPersonalizedProperty(Control control, SPPersonalizablePropertyEntry propertyEntry, PersonalizationScope scope, string name, object value)
		{
			ClientWebPart clientWebPart = control as ClientWebPart;
			if (propertyEntry == null && clientWebPart != null)
			{
				ClientWebPartPropertyEntry.SetValue(clientWebPart, name, value);
				return;
			}
			base.ApplyPersonalizedProperty(control, propertyEntry, scope, name, value);
		}

		// Token: 0x04018F03 RID: 102147
		private bool m_applyOperation;
	}
}
