using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class XslCore
{
	public const string XslNamespace = "http://www.w3.org/1999/XSL/Transform";

	public const string SharePointNamespace = "Microsoft.Sharepoint.WebControls";

	public const string ColName = "ColName";

	protected XmlDocument viewXslDom;

	protected View view;

	protected XmlNamespaceManager nsmanager;

	public static readonly CultureInfo cultureToUse = CultureInfo.InvariantCulture;

	protected XmlNamespaceManager NamespaceManager
	{
		get
		{
			EnsureNamespaceManager();
			return nsmanager;
		}
	}

	public XslCore(XmlDocument xmlDom, View thisView)
	{
		viewXslDom = xmlDom;
		view = thisView;
	}

	public XmlNode SelectFirstNode(string xPath)
	{
		if (viewXslDom != null)
		{
			return viewXslDom.SelectSingleNode(xPath, NamespaceManager);
		}
		return null;
	}

	public XmlNode GetParamNode(string paramName)
	{
		return SelectFirstNode("/xsl:stylesheet/xsl:param[@name='" + paramName + "']");
	}

	public XmlNode GetTemplateNode(string templateName)
	{
		return SelectFirstNode("/xsl:stylesheet/xsl:template[@name='" + templateName + "']");
	}

	public XmlNodeList GetNodesInsideTemplate(string templateName, string xPath)
	{
		return GetTemplateNode(templateName)?.SelectNodes(xPath, NamespaceManager);
	}

	public XmlNode GetVariableNodeInTemplate(string templateName, string variableName)
	{
		return GetTemplateNode(templateName)?.SelectSingleNode("./xsl:variable[@name='" + variableName + "']", NamespaceManager);
	}

	private void EnsureNamespaceManager()
	{
		if (nsmanager == null)
		{
			nsmanager = new XmlNamespaceManager(viewXslDom.NameTable);
			nsmanager.AddNamespace("xsl", "http://www.w3.org/1999/XSL/Transform");
			nsmanager.AddNamespace("SharePoint", "Microsoft.Sharepoint.WebControls");
		}
	}
}
