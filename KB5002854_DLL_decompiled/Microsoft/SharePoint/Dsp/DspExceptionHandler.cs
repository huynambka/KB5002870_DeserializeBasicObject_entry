using System.Xml;

namespace Microsoft.SharePoint.Dsp;

internal sealed class DspExceptionHandler
{
	internal static void ThrowSoapException(string szCode, string szError)
	{
		ThrowException(szCode, szError, fPassThrough: false);
	}

	internal static void ThrowSoapException(string szCode, string szError, bool fPassThrough)
	{
		ThrowException(szCode, szError, fPassThrough);
	}

	private static void ThrowException(string szCode, string szError, bool fPassThrough)
	{
		XmlQualifiedName code = new XmlQualifiedName(szCode, "http://schemas.xmlsoap.org/soap/envelope/");
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("detail");
		XmlElement xmlElement2 = xmlDocument.CreateElement(null, "queryResponse", "http://schemas.microsoft.com/sharepoint/dsp");
		xmlElement.AppendChild(xmlElement2);
		XmlAttribute xmlAttribute = xmlDocument.CreateAttribute(null, "status", null);
		xmlAttribute.Value = "failure";
		XmlElement xmlElement3 = xmlDocument.CreateElement(null, fPassThrough ? "ptQueryResponse" : "dsQueryResponse", "http://schemas.microsoft.com/sharepoint/dsp");
		xmlElement3.Attributes.Append(xmlAttribute);
		xmlElement2.AppendChild(xmlElement3);
		DspException ex = ((szError.Length <= 1024) ? new DspException(szError, code, null, xmlElement) : new DspException("Can not execute query.", code, null, xmlElement));
		throw ex;
	}

	internal static void ThrowSoapException(string szCode, string szError, XmlElement xelDetail)
	{
		XmlQualifiedName code = new XmlQualifiedName(szCode, "http://schemas.xmlsoap.org/soap/envelope/");
		DspException ex = new DspException(szError, code, null, xelDetail);
		throw ex;
	}

	internal static void ThrowSoapHeaderException(string szCode, string szError)
	{
		XmlQualifiedName code = new XmlQualifiedName(szCode, "http://schemas.xmlsoap.org/soap/envelope/");
		DspHeaderException ex = new DspHeaderException(szError, code);
		throw ex;
	}
}
