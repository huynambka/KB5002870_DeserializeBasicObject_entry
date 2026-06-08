using System;
using System.Linq;
using System.Xml.Linq;

namespace Microsoft.Office.Access.Services.UI;

internal static class FormXmlParserFactory
{
	internal static FormXmlParser CreateFormXmlParser(string formDefinition)
	{
		if (formDefinition != null)
		{
			XElement root = XmlUtilities.ParseWithoutValidation(formDefinition);
			if (IsAppHomeForm(root))
			{
				return new AppHomeFormXmlParser(root);
			}
			return new DataBoundFormXmlParser(root);
		}
		return null;
	}

	private static bool IsAppHomeForm(XElement root)
	{
		XElement xElement = root.Descendants("div").FirstOrDefault((XElement node) => node.Attribute("data-moa-type") != null && "access.form".Equals(node.Attribute("data-moa-type").Value, StringComparison.OrdinalIgnoreCase) && "_AppHomeForm".Equals(node.Attribute("id").Value, StringComparison.OrdinalIgnoreCase));
		return xElement != null;
	}
}
