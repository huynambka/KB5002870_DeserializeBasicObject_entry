using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler;

internal abstract class AxlFragmentCompiler
{
	private static readonly Dictionary<string, AxlFragmentCompiler> s_fragmentCompilers = new Dictionary<string, AxlFragmentCompiler>(StringComparer.Ordinal)
	{
		{
			"DataMacro",
			new MacroFragmentCompiler()
		},
		{
			"Statements",
			new StatementsFragmentCompiler()
		},
		{
			"StatementGroup",
			new StatementGroupCompiler()
		},
		{
			"Action",
			new ActionFragmentCompiler()
		},
		{
			"Comment",
			new CommentCompiler()
		},
		{
			"ConditionalBlock",
			new ConditionalBlockCompiler()
		},
		{
			"CreateRecord",
			new CreateRecordCompiler()
		},
		{
			"ForEachRecord",
			new ForEachRecordCompiler()
		},
		{
			"LookUpRecord",
			new LookupRecordCompiler()
		},
		{
			"EditRecord",
			new EditRecordCompiler()
		}
	};

	public AxlFragmentCompiler()
	{
	}

	public abstract SqlString CompileXmlChunk(AxlToTSqlContext context, XElement element);

	internal static AxlFragmentCompiler GetFragmentCompiler(string fragment)
	{
		if (s_fragmentCompilers.ContainsKey(fragment))
		{
			return s_fragmentCompilers[fragment];
		}
		throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAction, fragment);
	}
}
