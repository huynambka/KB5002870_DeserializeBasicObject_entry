using System.Xml.Linq;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler;

internal class LookupRecordCompiler : AxlFragmentCompiler
{
	public override SqlString CompileXmlChunk(AxlToTSqlContext context, XElement lookupRecordNode)
	{
		return ForEachRecordCompiler.CompileXmlChunk(context, lookupRecordNode, isLookupRecord: true);
	}
}
