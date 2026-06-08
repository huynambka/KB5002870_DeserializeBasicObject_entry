using System.Xml.Linq;

namespace System.Data;

internal static class Constants
{
	private const string MSD_NS = "urn:schemas-microsoft-com:xml-msdata";

	private const string MSD_DATATYPE = "DataType";

	private const string MSD_EXPRESSION = "Expression";

	private const string MSD_INSTANCETYPE = "InstanceType";

	internal const string DATATABLE_BINARYFORMATTER_XMLSCHEMA = "XmlSchema";

	internal const string DATATABLE_BINARYFORMATTER_XMLDIFFGRAM = "XmlDiffGram";

	internal static readonly XName MSD_DATATYPE_XName = XName.Get("DataType", "urn:schemas-microsoft-com:xml-msdata");

	internal static readonly XName MSD_EXPRESSION_XName = XName.Get("Expression", "urn:schemas-microsoft-com:xml-msdata");

	internal static readonly XName MSD_INSTANCETYPE_XName = XName.Get("InstanceType", "urn:schemas-microsoft-com:xml-msdata");
}
