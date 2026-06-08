using System.Xml;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Queries.Compiler;

internal sealed class TopPercentCompiler : BaseCompiler
{
	private const string CompilerNodeName = "TopPercent";

	internal TopPercentCompiler()
		: base("TopPercent")
	{
	}

	internal override void ExecuteCompilation(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, XmlReader xmlReader)
	{
		string axlAttribute = QueryUtilities.GetAxlAttribute(xmlReader, "Percent");
		queryObject.TopPercent = XmlConvert.ToSingle(axlAttribute);
		if (float.IsNaN(queryObject.TopPercent.Value))
		{
			ULS.SendTraceTag(804992u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "TopPercentCompiler.ExecuteCompilation: invalid percentage provided for TopPercent.");
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
	}
}
