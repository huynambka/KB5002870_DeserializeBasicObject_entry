using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler;

internal class StatementGroupCompiler : AxlFragmentCompiler
{
	public override SqlString CompileXmlChunk(AxlToTSqlContext context, XElement element)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
		IEnumerable<XElement> enumerable = from p in element.Elements()
			where string.Equals(p.Name.LocalName, "Statements", StringComparison.OrdinalIgnoreCase)
			select p;
		foreach (XElement item in enumerable)
		{
			sqlStringBuilder.Append(AxlFragmentCompiler.GetFragmentCompiler(item.Name.LocalName.ToString()).CompileXmlChunk(context, item));
		}
		return sqlStringBuilder.ToString();
	}
}
