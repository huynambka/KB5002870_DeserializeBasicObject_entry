using System;
using System.Xml;
using Microsoft.IdentityModel;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal sealed class SPTrust13RequestSerializer : WSTrust13RequestSerializer
{
	private static class SPRequestSecurityTokenElementsConstants
	{
		public const string Namespace = "http://schemas.microsoft.com/sharepoint/2012/01/SPRequestSecurityTokenExtendedElements";

		public const string Prefix = "sprst";
	}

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
		if (CanSerialize(elementName))
		{
			ULS.SendTraceTag(832279u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPRequestSecurityTokenSerializer: {0} is a custom element name, invoking SPRequestToken.Serialize.", elementName);
			SerializeProperty(writer, elementName, elementValue, rst);
		}
		else
		{
			((WSTrust13RequestSerializer)this).WriteXmlElement(writer, elementName, elementValue, rst, context);
		}
	}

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
		if (!TryReadNextElement(reader, rst))
		{
			((WSTrust13RequestSerializer)this).ReadXmlElement(reader, rst, context);
		}
	}

	public override RequestSecurityToken CreateRequestSecurityToken()
	{
		return (RequestSecurityToken)(object)new SPRequestSecurityToken();
	}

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
		ULS.SendTraceTag(832281u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPRequestSecurityToken: SerializeProperty() serializing elementname:{0}, with value:{1}.", elementName, elementValue);
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlElement xmlElement = xmlDocument.CreateElement("sprst", elementName, "http://schemas.microsoft.com/sharepoint/2012/01/SPRequestSecurityTokenExtendedElements");
			xmlElement.InnerText = elementValue.ToString();
			xmlElement.WriteTo(writer);
		}
		catch
		{
			ULS.SendTraceTag(832282u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPRequestSecurityToken: SerializeProperty() failed while serializing elementname:{0}, with value:{1}.", elementName, elementValue);
			throw;
		}
	}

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
		if (rst is SPRequestSecurityToken)
		{
			string[] propertiesNames = SPRequestSecurityTokenPropertiesConstants.PropertiesNames;
			foreach (string text in propertiesNames)
			{
				if (reader.IsStartElement(text, "http://schemas.microsoft.com/sharepoint/2012/01/SPRequestSecurityTokenExtendedElements"))
				{
					((OpenObject)rst).Properties[text] = reader.ReadElementContentAsString();
					return true;
				}
			}
		}
		return false;
	}
}
