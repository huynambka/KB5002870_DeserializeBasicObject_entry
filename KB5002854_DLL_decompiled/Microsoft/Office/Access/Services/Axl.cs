using System;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;

namespace Microsoft.Office.Access.Services;

internal static class Axl
{
	private const string AxlResourceName = "Microsoft.Office.Access.Services.Axl.xsd";

	private const string CsdlAnnotationResourceName = "CSDLAnnotationSchema.xsd";

	private const string CsdlCodeGenerationResourceName = "CSDLCGSchema.xsd";

	private const string CsdlResourceName = "CSDLSchema.xsd";

	public static readonly XNamespace AxlNamespace = "http://schemas.microsoft.com/office/accessservices/2010/12/application";

	public static readonly XNamespace CsdlNamespace = "http://schemas.microsoft.com/ado/2008/09/edm";

	private static readonly string[] SchemaResourceNames = new string[4] { "CSDLAnnotationSchema.xsd", "CSDLCGSchema.xsd", "CSDLSchema.xsd", "Microsoft.Office.Access.Services.Axl.xsd" };

	private static readonly Lazy<XmlSchemaSet> AxlSchemaSet = new Lazy<XmlSchemaSet>(CreateAxlSchema, LazyThreadSafetyMode.ExecutionAndPublication);

	public static XmlSchemaSet SchemaSet => AxlSchemaSet.Value;

	private static XmlSchemaSet CreateAxlSchema()
	{
		return XmlUtilities.CreateSchemaSet(SchemaResourceNames);
	}

	public static XElement Parse(string xml)
	{
		return XmlUtilities.ValidateAndParse(SchemaSet, xml);
	}

	public static XmlReader CreateAxlReader(string xml, bool validate)
	{
		return XmlUtilities.CreateXmlReader(SchemaSet, xml, validate);
	}
}
