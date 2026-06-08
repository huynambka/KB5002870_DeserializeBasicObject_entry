using System.Xml.Linq;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler;

internal class StatementsFragmentCompiler : AxlFragmentCompiler
{
	public override SqlString CompileXmlChunk(AxlToTSqlContext context, XElement statements)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
		foreach (XElement item in statements.Elements())
		{
			if (item != statements.FirstNode)
			{
				sqlStringBuilder.AppendLine();
			}
			sqlStringBuilder.Append(AxlFragmentCompiler.GetFragmentCompiler(item.Name.LocalName.ToString()).CompileXmlChunk(context, item));
		}
		return sqlStringBuilder.ToString();
	}
}
