using System.Xml;
using System.Xml.Schema;

namespace Microsoft.Office.Access.Server;

internal static class Rdl
{
	private const string RdlResourceName = "rdl.xsd";

	private static string[] RdlResourceNames = new string[1] { "rdl.xsd" };

	private static XmlSchemaSet s_schemaSet = XmlUtilities.CreateSchemaSet(RdlResourceNames);

	internal static XmlSchemaSet RdlSchema => s_schemaSet;

	internal static XmlReader CreateRdlReader(string markup, bool validate)
	{
		return XmlUtilities.CreateXmlReader(markup, s_schemaSet, validate);
	}
}
