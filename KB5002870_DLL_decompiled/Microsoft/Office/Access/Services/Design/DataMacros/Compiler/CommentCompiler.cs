using System.Xml.Linq;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler;

internal class CommentCompiler : AxlFragmentCompiler
{
	public override SqlString CompileXmlChunk(AxlToTSqlContext context, XElement comment)
	{
		return SqlString.Comment(comment.Value, isHeader: false);
	}
}
