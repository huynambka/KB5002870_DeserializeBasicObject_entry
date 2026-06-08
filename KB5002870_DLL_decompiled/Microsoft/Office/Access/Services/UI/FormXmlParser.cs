using System;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.Office.Access.Services.UI;

public abstract class FormXmlParser
{
	private const string FormStyleTitle = "acc-custom";

	private const string StyleType = "text/css";

	private const string ScriptType = "text/javascript";

	public const string controlTypeAttribute = "data-moa-type";

	private const string responsiveViewTemplateAttribute = "data-moa-responsiveviewtemplate";

	private XElement m_formRoot;

	private string m_namespace;

	protected XElement FormRoot => m_formRoot;

	protected FormXmlParser(XElement formRoot)
	{
		m_formRoot = formRoot;
		m_namespace = m_formRoot.Name.NamespaceName;
	}

	internal string GetFormStyles()
	{
		return UntagElement(m_formRoot.Descendants(GetElementXName("style")).FirstOrDefault((XElement style) => style.Attribute("title") != null && "acc-custom".Equals(style.Attribute("title").Value, StringComparison.OrdinalIgnoreCase) && style.Attribute("type") != null && "text/css".Equals(style.Attribute("type").Value, StringComparison.OrdinalIgnoreCase)));
	}

	internal string GetFormExpressionScripts()
	{
		return UntagElement(m_formRoot.Descendants(GetElementXName("script")).FirstOrDefault((XElement script) => "expressionscripts".Equals(script.Attribute("id").Value, StringComparison.OrdinalIgnoreCase) && "text/javascript".Equals(script.Attribute("type").Value, StringComparison.OrdinalIgnoreCase)));
	}

	internal string GetFormType()
	{
		return GetAttributeValue("data-moa-type");
	}

	internal bool IsFormDatasheet()
	{
		if (!GetFormType().Equals("access.datasheetform", StringComparison.OrdinalIgnoreCase))
		{
			return GetFormType().Equals("access.previewdatasheetform", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	protected string GetAttributeValue(string attributeName)
	{
		XElement xElement = m_formRoot.Descendants(GetElementXName("div")).FirstOrDefault((XElement node) => null != node.Attribute(attributeName));
		if (xElement != null)
		{
			return xElement.Attribute(attributeName).Value;
		}
		return string.Empty;
	}

	protected XName GetElementXName(string element)
	{
		return XName.Get(element, m_namespace);
	}

	private static string UntagElement(XElement element)
	{
		if (element == null)
		{
			return string.Empty;
		}
		XmlReader xmlReader = element.CreateReader();
		xmlReader.MoveToContent();
		return xmlReader.ReadInnerXml();
	}
}
