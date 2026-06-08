using System;
using System.Xml;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001B87 RID: 7047
	internal sealed class SPTrust13RequestSerializer : WSTrust13RequestSerializer
	{
		// Token: 0x060118C1 RID: 71873 RVA: 0x006CF2BC File Offset: 0x006CD4BC
		public override void WriteXmlElement(XmlWriter writer, string elementName, object elementValue, RequestSecurityToken rst, WSTrustSerializationContext context)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			if (elementName == null)
			{
				throw new ArgumentNullException("elementName");
			}
			if (string.IsNullOrWhiteSpace(elementName))
			{
				throw new ArgumentException(null, "elementName");
			}
			if (rst == null)
			{
				throw new ArgumentNullException("rst");
			}
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (SPTrust13RequestSerializer.CanSerialize(elementName))
			{
				ULS.SendTraceTag(832279U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPRequestSecurityTokenSerializer: {0} is a custom element name, invoking SPRequestToken.Serialize.", new object[] { elementName });
				SPTrust13RequestSerializer.SerializeProperty(writer, elementName, elementValue, rst);
				return;
			}
			base.WriteXmlElement(writer, elementName, elementValue, rst, context);
		}

		// Token: 0x060118C2 RID: 71874 RVA: 0x006CF359 File Offset: 0x006CD559
		public override void ReadXmlElement(XmlReader reader, RequestSecurityToken rst, WSTrustSerializationContext context)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (rst == null)
			{
				throw new ArgumentNullException("rst");
			}
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (!SPTrust13RequestSerializer.TryReadNextElement(reader, rst))
			{
				base.ReadXmlElement(reader, rst, context);
			}
		}

		// Token: 0x060118C3 RID: 71875 RVA: 0x006CF397 File Offset: 0x006CD597
		public override RequestSecurityToken CreateRequestSecurityToken()
		{
			return new SPRequestSecurityToken();
		}

		// Token: 0x060118C4 RID: 71876 RVA: 0x006CF3A0 File Offset: 0x006CD5A0
		internal static void SerializeProperty(XmlWriter writer, string elementName, object elementValue, RequestSecurityToken rst)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			if (elementName == null)
			{
				throw new ArgumentNullException("elementName");
			}
			if (string.IsNullOrWhiteSpace(elementName))
			{
				throw new ArgumentException(null, "elementName");
			}
			if (elementValue == null)
			{
				throw new ArgumentNullException("elementValue");
			}
			ULS.SendTraceTag(832281U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPRequestSecurityToken: SerializeProperty() serializing elementname:{0}, with value:{1}.", new object[] { elementName, elementValue });
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				XmlElement xmlElement = xmlDocument.CreateElement("sprst", elementName, "http://schemas.microsoft.com/sharepoint/2012/01/SPRequestSecurityTokenExtendedElements");
				xmlElement.InnerText = elementValue.ToString();
				xmlElement.WriteTo(writer);
			}
			catch
			{
				ULS.SendTraceTag(832282U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPRequestSecurityToken: SerializeProperty() failed while serializing elementname:{0}, with value:{1}.", new object[] { elementName, elementValue });
				throw;
			}
		}

		// Token: 0x060118C5 RID: 71877 RVA: 0x006CF478 File Offset: 0x006CD678
		internal static bool CanSerialize(string elementName)
		{
			if (elementName == null)
			{
				throw new ArgumentNullException("elementName");
			}
			if (string.IsNullOrWhiteSpace(elementName))
			{
				throw new ArgumentException(null, "elementName");
			}
			return SPRequestSecurityTokenPropertiesConstants.IsValidPropertyName(elementName);
		}

		// Token: 0x060118C6 RID: 71878 RVA: 0x006CF4A4 File Offset: 0x006CD6A4
		internal static bool TryReadNextElement(XmlReader reader, RequestSecurityToken rst)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (rst == null)
			{
				throw new ArgumentNullException("rst");
			}
			SPRequestSecurityToken sprequestSecurityToken = rst as SPRequestSecurityToken;
			if (sprequestSecurityToken != null)
			{
				foreach (string text in SPRequestSecurityTokenPropertiesConstants.PropertiesNames)
				{
					if (reader.IsStartElement(text, "http://schemas.microsoft.com/sharepoint/2012/01/SPRequestSecurityTokenExtendedElements"))
					{
						rst.Properties[text] = reader.ReadElementContentAsString();
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x02001B88 RID: 7048
		private static class SPRequestSecurityTokenElementsConstants
		{
			// Token: 0x0400B8B5 RID: 47285
			public const string Namespace = "http://schemas.microsoft.com/sharepoint/2012/01/SPRequestSecurityTokenExtendedElements";

			// Token: 0x0400B8B6 RID: 47286
			public const string Prefix = "sprst";
		}
	}
}
