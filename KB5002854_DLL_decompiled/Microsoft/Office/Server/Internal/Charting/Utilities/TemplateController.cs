using System.Data;
using System.Globalization;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.Utilities;

internal class TemplateController
{
	private XPathDocument xDocument;

	private XPathNavigator xNavigator;

	private XmlReader xReader;

	public TemplateController(string fileName)
	{
		xReader = XmlReader.Create(fileName);
		xDocument = new XPathDocument(xReader);
		xNavigator = xDocument.CreateNavigator();
	}

	public DataTable LoadCategories()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = SPContext.Current.Web.Locale;
		dataTable.Columns.Add("value", typeof(string));
		dataTable.Columns.Add("text", typeof(string));
		XPathNodeIterator xPathNodeIterator = xNavigator.Select("/Metadata/Categories/Category");
		while (xPathNodeIterator.MoveNext())
		{
			XPathNavigator current = xPathNodeIterator.Current;
			dataTable.Rows.Add(current.GetAttribute("id", ""), SPUtility.GetLocalizedString("$Resources:mosschart," + current.GetAttribute("text", "") + ";", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID)));
		}
		return dataTable;
	}

	public DataTable LoadTemplatesByCategoryId(string categoryId)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = SPContext.Current.Web.Locale;
		dataTable.Columns.Add("value", typeof(string));
		dataTable.Columns.Add("text", typeof(string));
		dataTable.Columns.Add("dimensions", typeof(string));
		XPathNodeIterator xPathNodeIterator = xNavigator.Select(string.Format(CultureInfo.InvariantCulture, "/Metadata/Templates/Template[@categoryId='{0}']", new object[1] { categoryId }));
		while (xPathNodeIterator.MoveNext())
		{
			XPathNavigator current = xPathNodeIterator.Current;
			dataTable.Rows.Add(current.GetAttribute("id", ""), SPUtility.GetLocalizedString("$Resources:mosschart," + current.GetAttribute("text", "") + ";", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID)), current.GetAttribute("dimensions", ""));
		}
		return dataTable;
	}

	public string FindCategoryByTemplate(string templateId)
	{
		XPathNodeIterator xPathNodeIterator = xNavigator.Select(string.Format(CultureInfo.InvariantCulture, "/Metadata/Templates/Template[@id='{0}']", new object[1] { templateId }));
		if (xPathNodeIterator.MoveNext())
		{
			XPathNavigator current = xPathNodeIterator.Current;
			return current.GetAttribute("categoryId", "");
		}
		return null;
	}
}
