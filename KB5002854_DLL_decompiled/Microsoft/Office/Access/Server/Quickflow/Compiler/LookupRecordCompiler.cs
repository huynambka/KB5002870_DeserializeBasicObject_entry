using System.CodeDom;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Access.Server.Macro.Compiler;

namespace Microsoft.Office.Access.Server.Quickflow.Compiler;

internal class LookupRecordCompiler : QuickflowCompilerBase
{
	public override List<CodeStatement> CompileXmlChunk(XmlReader axlReader, QuickflowCompilationContext compilationContext)
	{
		List<CodeStatement> list = new List<CodeStatement>();
		if (axlReader.NodeType == XmlNodeType.Element)
		{
			if (compilationContext.InLookupRecord)
			{
				throw new CompilationException(AccessServerMessageId.ObjectCompilation_ObjectCompilationFailed, StringManager.GetString(StringManager.StringId.DataMacroActionName_LookupRecord));
			}
			QueryDataCompilationHelper queryDataCompilationHelper = new QueryDataCompilationHelper();
			queryDataCompilationHelper.ParseDataSection(axlReader);
			string text = queryDataCompilationHelper.Query;
			string text2 = queryDataCompilationHelper.Alias;
			if (text2 != null)
			{
				text2 = text2.Trim();
			}
			if (!string.IsNullOrEmpty(queryDataCompilationHelper.ListName))
			{
				text = queryDataCompilationHelper.ListName;
				text = text.Trim();
				if (string.IsNullOrEmpty(text2))
				{
					text2 = text;
				}
			}
			CodeExpressionStatement item = QuickflowCompilerBase.CompileQuickflowMethodCall("BeginLookupRecordBlock", new List<object>(3) { text2, text, queryDataCompilationHelper.WhereCondition });
			list.Add(item);
			compilationContext.InLookupRecord = true;
			List<CodeStatement> collection = QuickflowCompilerBase.QuickflowCompilers[axlReader.Name].CompileXmlChunk(axlReader, compilationContext);
			compilationContext.InLookupRecord = false;
			list.AddRange(collection);
			CodeExpressionStatement item2 = QuickflowCompilerBase.CompileQuickflowMethodCall("EndLookupRecordBlock", null);
			list.Add(item2);
			axlReader.ReadEndElement();
		}
		return list;
	}
}
