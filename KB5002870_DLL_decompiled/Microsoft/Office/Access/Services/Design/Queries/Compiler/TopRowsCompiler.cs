using System.Xml;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;

namespace Microsoft.Office.Access.Services.Design.Queries.Compiler;

internal sealed class TopRowsCompiler : BaseCompiler
{
	private const string CompilerNodeName = "TopRows";

	internal TopRowsCompiler()
		: base("TopRows")
	{
	}

	internal override void ExecuteCompilation(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, XmlReader xmlReader)
	{
		string axlAttribute = QueryUtilities.GetAxlAttribute(xmlReader, "Rows");
		queryObject.TopRows = XmlConvert.ToUInt32(axlAttribute);
	}
}
