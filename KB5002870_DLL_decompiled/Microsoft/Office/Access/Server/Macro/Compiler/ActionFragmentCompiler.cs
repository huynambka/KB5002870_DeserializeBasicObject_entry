using System;
using System.Collections.Generic;
using System.Linq;
using System.Workflow.ComponentModel;
using System.Xml;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Macro.Compiler.Actions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Compiler;

internal class ActionFragmentCompiler : AxlFragmentCompiler
{
	private static Dictionary<string, ActionCompilerBase> s_actionCompilers = new ActionCompilerBase[14]
	{
		new SetFieldActionCompiler(),
		new SendEmailActionCompiler(),
		new DeleteRecordActionCompiler(),
		new CancelRecordChangeActionCompiler(),
		new ExitForEachRecordActionCompiler(),
		new RunDataMacroActionCompiler(),
		new RaiseErrorActionCompiler(),
		new OnErrorActionCompiler(),
		new StopAllMacrosActionCompiler(),
		new StopMacroActionCompiler(),
		new LogEventActionCompiler(),
		new SetLocalVarActionCompiler(),
		new ClearMacroErrorActionCompiler(),
		new SetReturnVarActionCompiler()
	}.ToDictionary((ActionCompilerBase actionCompiler) => actionCompiler.ActionName);

	public override Activity CompileXmlChunk(AxlMacroCompilationContext context, XmlReader axlReader)
	{
		string attribute = axlReader.GetAttribute("Name");
		Activity activity = null;
		Dictionary<string, string> dictionary = ReadActionArguments(axlReader);
		string text = null;
		if (!axlReader.IsEmptyElement)
		{
			if (axlReader.NodeType == XmlNodeType.Element && axlReader.Name == "Parameters")
			{
				text = axlReader.ReadOuterXml();
			}
			if (axlReader.NodeType == XmlNodeType.EndElement && axlReader.Name == "Action")
			{
				axlReader.ReadEndElement();
			}
		}
		else
		{
			axlReader.Read();
		}
		if (attribute == null)
		{
			ULS.SendTraceTag(880440954u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Name attribute is expected in Action node.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		if (s_actionCompilers.ContainsKey(attribute))
		{
			ActionCompilerBase actionCompilerBase = s_actionCompilers[attribute];
			actionCompilerBase.EnsureArgumentsAreValid(dictionary);
			if (text == null)
			{
				return actionCompilerBase.CompileAction(context, dictionary);
			}
			return actionCompilerBase.CompileAction(context, dictionary, text);
		}
		throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAction, attribute);
	}

	internal static Dictionary<string, string> ReadActionArguments(XmlReader axlReader)
	{
		if (axlReader.NodeType != XmlNodeType.Element)
		{
			ULS.SendTraceTag(880441138u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Argument nodes are expected inside Action element.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		axlReader.ReadStartElement();
		while (axlReader.Name == "Argument" && axlReader.NodeType == XmlNodeType.Element)
		{
			string attribute = axlReader.GetAttribute("Name");
			string value = null;
			axlReader.Read();
			if (axlReader.NodeType == XmlNodeType.Text)
			{
				value = axlReader.Value;
				axlReader.Read();
			}
			dictionary.Add(attribute, value);
			axlReader.ReadEndElement();
		}
		return dictionary;
	}

	internal static void ValidateFieldOrVariableName(string name, bool allowProperties)
	{
		bool isProperty = false;
		bool hasBrackets = false;
		AbstractSyntaxTreeNode.ProcessName(name, null, null, stripBrackets: true, out isProperty, out hasBrackets);
		if (!allowProperties && isProperty)
		{
			ULS.SendTraceTag(1700948280u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Variable name cannot '{0}' be a property in SetLocalVar.", name);
			throw new ArgumentException("name");
		}
	}
}
