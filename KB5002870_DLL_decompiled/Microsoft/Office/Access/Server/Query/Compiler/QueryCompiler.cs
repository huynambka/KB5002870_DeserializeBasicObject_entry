using System.Xml;

namespace Microsoft.Office.Access.Server.Query.Compiler;

internal sealed class QueryCompiler : BaseCompiler
{
	private const string CompilerNodeName = "Query";

	internal QueryCompiler()
		: base("Query")
	{
	}

	internal override void ExecuteCompilation(CompilerContext context, QueryObject queryObject, XmlReader xmlReader)
	{
		string axlAttribute = QueryUtilities.GetAxlAttribute(xmlReader, "Name");
		string axlAttribute2 = QueryUtilities.GetAxlAttribute(xmlReader, "Caption");
		queryObject.Name = axlAttribute;
		queryObject.Caption = axlAttribute2;
	}
}
