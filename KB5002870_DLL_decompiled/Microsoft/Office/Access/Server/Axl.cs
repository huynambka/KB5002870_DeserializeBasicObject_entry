using System.Xml;
using System.Xml.Schema;

namespace Microsoft.Office.Access.Server;

internal static class Axl
{
	private const string AxlResourceName = "Microsoft.Office.Access.Server.Axl.xsd";

	private const string FormXamlResourceName = "formxaml.xsd";

	private const string WpfSubsetResourceName = "wpfsubset.xsd";

	private const string XamlResourceName = "xaml2006.xsd";

	private static string[] AxlSchemaResourceNames = new string[4] { "Microsoft.Office.Access.Server.Axl.xsd", "formxaml.xsd", "wpfsubset.xsd", "xaml2006.xsd" };

	private static XmlSchemaSet s_schemaSet = XmlUtilities.CreateSchemaSet(AxlSchemaResourceNames);

	internal static XmlSchemaSet AxlSchema => s_schemaSet;

	internal static XmlReader CreateAxlReader(string markup, bool validate)
	{
		return XmlUtilities.CreateXmlReader(markup, s_schemaSet, validate);
	}
}
