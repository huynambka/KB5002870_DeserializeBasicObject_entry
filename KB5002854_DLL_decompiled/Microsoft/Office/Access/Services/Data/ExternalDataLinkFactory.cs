using System;
using System.Collections;
using System.Globalization;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services.Data;

internal static class ExternalDataLinkFactory
{
	public static IExternalDataLink CreateLinkFromDefinition(Application app, string linkDefintion, out CultureInfo linkCulture)
	{
		return CreateSharePointLink(app, linkDefintion, out linkCulture);
	}

	private static IExternalDataLink CreateSharePointLink(Application app, string linkDefinition, out CultureInfo linkCulture)
	{
		XmlReader xmlReader = Axl.CreateAxlReader(linkDefinition, validate: true);
		XElement node = XElement.Load(xmlReader);
		XmlNameTable nameTable = xmlReader.NameTable;
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(nameTable);
		xmlNamespaceManager.AddNamespace("c", "http://schemas.microsoft.com/ado/2008/09/edm");
		xmlNamespaceManager.AddNamespace("a", "http://schemas.microsoft.com/office/accessservices/2010/12/application");
		IEnumerable source = (IEnumerable)node.XPathEvaluate("./c:EntityType/@a:InternalName", xmlNamespaceManager);
		string value = source.Cast<XAttribute>().Single().Value;
		IEnumerable source2 = (IEnumerable)node.XPathEvaluate("./c:EntityType/@a:SiteURL", xmlNamespaceManager);
		string value2 = source2.Cast<XAttribute>().Single().Value;
		IListDataLinkFactory listDataLinkFactory = ApplicationHost.SessionHost.ListDataLinkFactory;
		if (listDataLinkFactory == null)
		{
			throw new InvalidOperationException("The SharePoint data provider is not available.");
		}
		return listDataLinkFactory.CreateLink(app, value2, value, out linkCulture);
	}
}
