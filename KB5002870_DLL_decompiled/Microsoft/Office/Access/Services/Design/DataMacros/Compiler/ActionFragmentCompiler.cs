using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Design.DataMacros.Compiler.Actions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.DataMacros.Compiler;

internal class ActionFragmentCompiler : AxlFragmentCompiler
{
	private static readonly Dictionary<string, ActionCompilerBase> s_actionCompilers = new Dictionary<string, ActionCompilerBase>(StringComparer.Ordinal)
	{
		{
			"SetField",
			new SetFieldActionCompiler()
		},
		{
			"DeleteRecord",
			new DeleteRecordActionCompiler()
		},
		{
			"CancelRecordChange",
			new CancelRecordChangeActionCompiler()
		},
		{
			"ExitForEachRecord",
			new ExitForEachRecordActionCompiler()
		},
		{
			"RunDataMacro",
			new RunDataMacroActionCompiler()
		},
		{
			"RaiseError",
			new RaiseErrorActionCompiler()
		},
		{
			"StopMacro",
			new StopMacroActionCompiler()
		},
		{
			"SetLocalVar",
			new SetLocalVarActionCompiler()
		},
		{
			"SetReturnVar",
			new SetReturnVarActionCompiler()
		},
		{
			"SendEmail",
			new SendEmailActionCompiler()
		}
	};

	public override SqlString CompileXmlChunk(AxlToTSqlContext context, XElement actionElement)
	{
		string value = actionElement.Attribute("Name").Value;
		if (value == null)
		{
			ULS.SendTraceTag(128413u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Unexpected, "Name attribute is expected in Action node.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		if (s_actionCompilers.ContainsKey(value))
		{
			Dictionary<string, ActionArgumentValue> dictionary = ReadActionArguments(actionElement);
			ActionCompilerBase actionCompilerBase = s_actionCompilers[value];
			string actionNameLocalized = actionCompilerBase.ActionNameLocalized;
			actionCompilerBase.EnsureArgumentsAreValid(dictionary);
			XElement singleChildByName = MacroCompilationUtility.GetSingleChildByName(actionElement, "Parameters");
			if (singleChildByName == null)
			{
				return actionCompilerBase.CompileAction(context, dictionary);
			}
			if (string.Equals(value, "RunDataMacro", StringComparison.Ordinal))
			{
				return actionCompilerBase.CompileAction(context, dictionary, singleChildByName);
			}
			ULS.SendTraceTag(128414u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Action '{0}' should not take parameter arguments.", value);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidActionArgument, actionNameLocalized);
		}
		ULS.SendTraceTag(2380307u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "The action '{0}' is not a valid Data Macro action.", value);
		throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAction, value);
	}

	internal static Dictionary<string, ActionArgumentValue> ReadActionArguments(XElement actionElement)
	{
		Dictionary<string, ActionArgumentValue> dictionary = new Dictionary<string, ActionArgumentValue>();
		foreach (XElement item in from p in actionElement.Elements()
			where string.Equals(p.Name.LocalName, "Argument", StringComparison.Ordinal)
			select p)
		{
			string value = item.Attribute("Name").Value;
			string text = item.Value;
			if (value == "Name" || value == "Field")
			{
				text = text.Trim();
			}
			dictionary.Add(value, new ActionArgumentStringValue(text));
		}
		foreach (XElement item2 in from p in actionElement.Elements()
			where string.Equals(p.Name.LocalName, "ExpressionArgument", StringComparison.Ordinal)
			select p)
		{
			string value2 = item2.Attribute("Name").Value;
			XElement singleChildByName = MacroCompilationUtility.GetSingleChildByName(item2, "Expression", isRequired: true);
			dictionary.Add(value2, new ActionArgumentExpressionValue(singleChildByName));
		}
		return dictionary;
	}

	internal static void ValidateFieldOrVariableName(string name, bool allowProperties)
	{
		bool isProperty = false;
		bool hasBrackets = false;
		StringUtilities.ProcessName(name, null, stripBrackets: true, out isProperty, out hasBrackets);
		if (!allowProperties && isProperty)
		{
			ULS.SendTraceTag(128415u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Unexpected, "Variable name cannot '{0}' be a property in SetLocalVar.", name);
			throw new MacroCompilationException(AccessServerMessageId.InvalidArgument, name);
		}
	}
}
