using System.Xml;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;

namespace Microsoft.Office.Access.Services.Design.Queries.Compiler;

internal sealed class QueryCompiler : BaseCompiler
{
	private const string CompilerNodeName = "Query";

	internal QueryCompiler()
		: base("Query")
	{
	}

	internal override void ExecuteCompilation(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, XmlReader xmlReader)
	{
		string axlAttribute = QueryUtilities.GetAxlAttribute(xmlReader, "Distinct");
		bool isDistinct = false;
		if (!string.IsNullOrEmpty(axlAttribute))
		{
			isDistinct = XmlConvert.ToBoolean(axlAttribute);
		}
		queryObject.IsDistinct = isDistinct;
	}
}
