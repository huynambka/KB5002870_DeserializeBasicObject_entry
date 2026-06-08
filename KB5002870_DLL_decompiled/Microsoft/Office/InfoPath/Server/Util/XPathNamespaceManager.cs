using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class XPathNamespaceManager
{
	internal enum BuiltInNamespaceManagerId
	{
		Snippet,
		Manifest,
		SampleData
	}

	internal static class Snippet
	{
		internal const string Namespace = "http://microsoft.office.infopath/server/binding/snippet";

		internal const string Prefix = "sn";
	}

	internal static class InfoPath
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2003";

		internal const string Prefix = "InfoPath";
	}

	internal static class Manifest
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2003/solutionDefinition";

		internal const string Prefix = "xsf";
	}

	internal static class ManifestExtensions
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2006/solutionDefinition/extensions";

		internal const string Prefix = "xsf2";
	}

	internal static class ManifestExtensionsVer3
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2009/solutionDefinition/extensions";

		internal const string Prefix = "xsf3";
	}

	internal static class XHtml
	{
		internal const string Namespace = "http://www.w3.org/1999/xhtml";

		internal const string Prefix = "xhtml";
	}

	internal static class Xmlns
	{
		internal const string Namespace = "http://www.w3.org/2000/xmlns/";

		internal const string Prefix = "xmlns";
	}

	internal static class XmlSchema
	{
		internal const string Namespace = "http://www.w3.org/2001/XMLSchema";

		internal const string Prefix = "xsd";
	}

	internal static class XmlSchemaInstance
	{
		internal const string Namespace = "http://www.w3.org/2001/XMLSchema-instance";

		internal const string Prefix = "xsi";
	}

	internal static class Xml
	{
		internal const string Namespace = "http://www.w3.org/XML/1998/namespace";

		internal const string Prefix = "xml";
	}

	internal static class Xslt
	{
		internal const string Namespace = "http://www.w3.org/1999/XSL/Transform";

		internal const string Prefix = "xsl";
	}

	internal static class MsXsl
	{
		internal const string Namespace = "urn:schemas-microsoft-com:xslt";

		internal const string Prefix = "msxsl";
	}

	internal static class Dfs
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution";

		internal const string Prefix = "dfs";
	}

	internal static class SoapEnv
	{
		internal const string Namespace = "http://schemas.xmlsoap.org/soap/envelope/";

		internal const string Prefix = "SOAP-ENV";
	}

	internal static class SharePointSoap
	{
		internal const string Namespace = "http://schemas.microsoft.com/sharepoint/soap/";

		internal const string Prefix = "spSOAP";
	}

	internal static class SharePoint
	{
		internal const string Namespace = "http://schemas.microsoft.com/sharepoint/";

		internal const string Prefix = "sp";
	}

	internal static class Extension
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2003/xslt/extension";

		internal const string Prefix = "xdExtension";
	}

	internal static class XDocument
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2003/xslt/xDocument";

		internal const string Prefix = "xdXDocument";
	}

	internal static class Solution
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2003/xslt/solution";

		internal const string Prefix = "xdSolution";
	}

	internal static class Formatting
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2003/xslt/formatting";

		internal const string Prefix = "xdFormatting";
	}

	internal static class Image
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2003/xslt/xImage";

		internal const string Prefix = "xdImage";
	}

	internal static class Util
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2003/xslt/Util";

		internal const string Prefix = "xdUtil";
	}

	internal static class Math
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2003/xslt/Math";

		internal const string Prefix = "xdMath";
	}

	internal static class Environment
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2006/xslt/environment";

		internal const string Prefix = "xdEnvironment";
	}

	internal static class ServerInfo
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2009/xslt/ServerInfo";

		internal const string Prefix = "xdServerInfo";
	}

	internal static class Date
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2003/xslt/Date";

		internal const string Prefix = "xdDate";
	}

	internal static class DigitalSignatures
	{
		internal const string Namespace = "http://www.w3.org/2000/09/xmldsig#";

		internal const string Prefix = "sig";
	}

	internal static class DigitalSignatureProperties
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2003/SignatureProperties";

		internal const string Prefix = "xdSignatureProperties";
	}

	internal static class FormsServices
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2007/formsServices";

		internal const string Prefix = "formsServices";
	}

	internal static class FormsServicesProxy
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2007/formsServicesProxy";

		internal const string Prefix = "proxy";
	}

	internal static class User
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2006/xslt/User";

		internal const string Prefix = "xdUser";
	}

	internal static class Irm
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2004/irm";

		internal const string Prefix = "irm";
	}

	internal static class IpApp
	{
		internal const string Namespace = "http://schemas.microsoft.com/office/infopath/2006/XPathExtension/ipApp";

		internal const string Prefix = "ipApp";
	}

	private static XmlNamespaceManager _buildInNamespaceManager = CreateBuiltInNamespaceManager();

	private static XmlNamespaceManager CreateBuiltInNamespaceManager()
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
		xmlNamespaceManager.AddNamespace("sn", "http://microsoft.office.infopath/server/binding/snippet");
		xmlNamespaceManager.AddNamespace("xsf", "http://schemas.microsoft.com/office/infopath/2003/solutionDefinition");
		xmlNamespaceManager.AddNamespace("xsf2", "http://schemas.microsoft.com/office/infopath/2006/solutionDefinition/extensions");
		xmlNamespaceManager.AddNamespace("xsf3", "http://schemas.microsoft.com/office/infopath/2009/solutionDefinition/extensions");
		xmlNamespaceManager.AddNamespace("InfoPath", "http://schemas.microsoft.com/office/infopath/2003");
		return xmlNamespaceManager;
	}

	internal static XmlNamespaceManager GetBuiltInManifestNamespaceManager()
	{
		return _buildInNamespaceManager;
	}
}
