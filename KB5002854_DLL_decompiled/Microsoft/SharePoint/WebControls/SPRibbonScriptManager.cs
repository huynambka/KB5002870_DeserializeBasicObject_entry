using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRibbonScriptManager
{
	internal void RegisterInitializeFunction(Control control, string functionName, string scriptPath, bool localizable, string initializeStatement)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		if (string.IsNullOrEmpty(functionName))
		{
			throw new ArgumentNullException("functionName");
		}
		if (string.IsNullOrEmpty(scriptPath))
		{
			throw new ArgumentNullException("scriptPath");
		}
		if (string.IsNullOrEmpty(initializeStatement))
		{
			throw new ArgumentNullException("initializeStatement");
		}
		ScriptLink.RegisterScriptAfterUI(control, control.Page, "CUI.js", localizable: false, defer: true);
		ScriptLink.RegisterScriptAfterUI(control, control.Page, "SP.Ribbon.js", localizable: false, defer: true);
		ScriptLink.RegisterScriptAfterUI(control, control.Page, scriptPath, localizable, defer: true);
		StringBuilder stringBuilder = new StringBuilder();
		using (EcmaScriptWriter ecmaScriptWriter = new EcmaScriptWriter(stringBuilder, CultureInfo.InvariantCulture))
		{
			ecmaScriptWriter.WriteBeginScript();
			ecmaScriptWriter.WriteBeginMethod(functionName, null);
			ecmaScriptWriter.Write(" ");
			ecmaScriptWriter.Write(initializeStatement);
			ecmaScriptWriter.WriteLine(";");
			ecmaScriptWriter.WriteEndMethod();
			ecmaScriptWriter.Write("ExecuteOrDelayUntilScriptLoaded(");
			ecmaScriptWriter.Write(functionName);
			ecmaScriptWriter.Write(", \"");
			ecmaScriptWriter.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(scriptPath));
			ecmaScriptWriter.WriteLine("\");");
			ecmaScriptWriter.WriteEndScript();
		}
		ScriptManager.RegisterClientScriptBlock(control.Page, control.GetType(), functionName, stringBuilder.ToString(), addScriptTags: false);
	}

	public void RegisterGetCommandsFunction(Control control, string functionName, IEnumerable<IRibbonCommand> commands)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		if (string.IsNullOrEmpty(functionName))
		{
			throw new ArgumentNullException("functionName");
		}
		if (commands != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (EcmaScriptWriter ecmaScriptWriter = new EcmaScriptWriter(stringBuilder, CultureInfo.InvariantCulture))
			{
				ecmaScriptWriter.WriteBeginScript();
				WriteGetCommandsMethod(ecmaScriptWriter, functionName, commands);
				ecmaScriptWriter.WriteEndScript();
			}
			ScriptManager.RegisterClientScriptBlock(control.Page, control.GetType(), functionName, stringBuilder.ToString(), addScriptTags: false);
		}
	}

	public void RegisterCommandEnabledFunction(Control control, string functionName, IEnumerable<IRibbonCommand> commands)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		if (string.IsNullOrEmpty(functionName))
		{
			throw new ArgumentNullException("functionName");
		}
		if (commands != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (EcmaScriptWriter ecmaScriptWriter = new EcmaScriptWriter(stringBuilder, CultureInfo.InvariantCulture))
			{
				ecmaScriptWriter.WriteBeginScript();
				WriteCommandEnabledMethod(ecmaScriptWriter, functionName, commands);
				ecmaScriptWriter.WriteEndScript();
			}
			ScriptManager.RegisterClientScriptBlock(control.Page, control.GetType(), functionName, stringBuilder.ToString(), addScriptTags: false);
		}
	}

	public void RegisterHandleCommandFunction(Control control, string functionName, IEnumerable<IRibbonCommand> commands)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		if (string.IsNullOrEmpty(functionName))
		{
			throw new ArgumentNullException("functionName");
		}
		if (commands != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (EcmaScriptWriter ecmaScriptWriter = new EcmaScriptWriter(stringBuilder, CultureInfo.InvariantCulture))
			{
				ecmaScriptWriter.WriteBeginScript();
				WriteHandleCommandMethod(ecmaScriptWriter, functionName, commands);
				ecmaScriptWriter.WriteEndScript();
			}
			ScriptManager.RegisterClientScriptBlock(control.Page, control.GetType(), functionName, stringBuilder.ToString(), addScriptTags: false);
		}
	}

	public void RegisterGetMenuXmlFunction(Control control, string functionName, IRibbonMenu menu)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		if (string.IsNullOrEmpty(functionName))
		{
			throw new ArgumentNullException("functionName");
		}
		StringBuilder stringBuilder = new StringBuilder();
		using (EcmaScriptWriter ecmaScriptWriter = new EcmaScriptWriter(stringBuilder, CultureInfo.InvariantCulture))
		{
			ecmaScriptWriter.WriteBeginScript();
			WriteGetMenuXmlMethod(ecmaScriptWriter, functionName, menu);
			ecmaScriptWriter.WriteEndScript();
		}
		ScriptManager.RegisterClientScriptBlock(control.Page, control.GetType(), functionName, stringBuilder.ToString(), addScriptTags: false);
	}

	internal void RegisterPageComponent(Control control, string scriptName, string scriptPath, string typeName)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		if (string.IsNullOrEmpty(scriptName))
		{
			throw new ArgumentNullException("scriptName");
		}
		if (string.IsNullOrEmpty(scriptPath))
		{
			throw new ArgumentNullException("scriptPath");
		}
		if (string.IsNullOrEmpty(typeName))
		{
			throw new ArgumentNullException("typeName");
		}
		string text = typeName.Replace('.', '_') + "$";
		string text2 = text + "addPageComponent";
		string text3 = text + "registerPageComponent";
		StringBuilder stringBuilder = new StringBuilder();
		using (EcmaScriptWriter ecmaScriptWriter = new EcmaScriptWriter(stringBuilder, CultureInfo.InvariantCulture))
		{
			ecmaScriptWriter.WriteBeginScript();
			ecmaScriptWriter.WriteBeginMethod(text2, null);
			ecmaScriptWriter.WriteLine("var pageManager = SP.Ribbon.PageManager.get_instance();");
			ecmaScriptWriter.Write("if (null !== pageManager) { pageManager.addPageComponent(new ");
			ecmaScriptWriter.Write(typeName);
			ecmaScriptWriter.WriteLine("());");
			ecmaScriptWriter.WriteLine("SP.Ribbon.PageManager.get_instance().get_commandDispatcher().executeCommand(Commands.CommandIds.ApplicationStateChanged, null);");
			ecmaScriptWriter.WriteLine(" }");
			ecmaScriptWriter.WriteEndMethod();
			ecmaScriptWriter.WriteBeginMethod(text3, null);
			ecmaScriptWriter.Write("RegisterSod(");
			ecmaScriptWriter.WriteStringLiteral(scriptName);
			ecmaScriptWriter.Write(", ");
			ecmaScriptWriter.WriteStringLiteral(scriptPath);
			ecmaScriptWriter.WriteLine(");");
			ecmaScriptWriter.WriteLine("var isDefined = 'undefined';");
			ecmaScriptWriter.WriteLine("try {");
			ecmaScriptWriter.Write("isDefined = typeof(");
			ecmaScriptWriter.Write(typeName);
			ecmaScriptWriter.WriteLine(");");
			ecmaScriptWriter.WriteLine("}");
			ecmaScriptWriter.WriteLine("catch(e) {}");
			ecmaScriptWriter.Write("EnsureScript(");
			ecmaScriptWriter.WriteStringLiteral(scriptName);
			ecmaScriptWriter.Write(", isDefined, ");
			ecmaScriptWriter.Write(text2);
			ecmaScriptWriter.WriteLine(");");
			ecmaScriptWriter.WriteEndMethod();
			ecmaScriptWriter.Write("ExecuteOrDelayUntilScriptLoaded(");
			ecmaScriptWriter.Write(text3);
			ecmaScriptWriter.WriteLine(", 'SP.Ribbon.js');");
			ecmaScriptWriter.WriteEndScript();
		}
		ScriptManager.RegisterClientScriptBlock(control.Page, control.GetType(), text3, stringBuilder.ToString(), addScriptTags: false);
	}

	private void WriteGetCommandsMethod(EcmaScriptWriter scriptWriter, string methodName, IEnumerable<IRibbonCommand> commands)
	{
		if (scriptWriter == null)
		{
			throw new ArgumentNullException("scriptWriter");
		}
		if (string.IsNullOrEmpty(methodName))
		{
			throw new ArgumentNullException("methodName");
		}
		scriptWriter.WriteBeginMethod(methodName, null);
		scriptWriter.Write(" return ");
		if (commands == null)
		{
			scriptWriter.Write("[]");
		}
		else
		{
			WriteCommandIdArray(scriptWriter, commands);
		}
		scriptWriter.WriteLine(";");
		scriptWriter.WriteEndMethod();
	}

	private void WriteCommandIdArray(EcmaScriptWriter scriptWriter, IEnumerable<IRibbonCommand> commands)
	{
		if (scriptWriter == null)
		{
			throw new ArgumentNullException("scriptWriter");
		}
		if (commands == null)
		{
			scriptWriter.Write("null");
			return;
		}
		scriptWriter.Write("[");
		bool flag = false;
		foreach (IRibbonCommand command in commands)
		{
			if (flag)
			{
				scriptWriter.Write(", ");
			}
			else
			{
				flag = true;
			}
			scriptWriter.WriteStringLiteral(command.Id);
		}
		scriptWriter.Write("]");
	}

	private void WriteCommandEnabledMethod(EcmaScriptWriter scriptWriter, string methodName, IEnumerable<IRibbonCommand> commands)
	{
		if (scriptWriter == null)
		{
			throw new ArgumentNullException("scriptWriter");
		}
		if (string.IsNullOrEmpty(methodName))
		{
			throw new ArgumentNullException("methodName");
		}
		if (commands == null)
		{
			return;
		}
		scriptWriter.WriteBeginMethod(methodName, "commandId");
		bool flag = false;
		foreach (IRibbonCommand command in commands)
		{
			if (command.EnabledStatement == null)
			{
				if (flag)
				{
					scriptWriter.Write(" || (commandId === ");
				}
				else
				{
					flag = true;
					scriptWriter.Write(" if ((commandId === ");
				}
				scriptWriter.WriteStringLiteral(command.Id);
				scriptWriter.Write(")");
			}
		}
		if (flag)
		{
			scriptWriter.WriteLine(") {");
			scriptWriter.WriteLine("  return true; }");
		}
		foreach (IRibbonCommand command2 in commands)
		{
			if (command2.EnabledStatement != null)
			{
				scriptWriter.Write(" if (commandId === ");
				scriptWriter.WriteStringLiteral(command2.Id);
				scriptWriter.Write(") { return ");
				scriptWriter.Write(command2.EnabledStatement);
				scriptWriter.WriteLine("; }");
			}
		}
		scriptWriter.WriteLine(" return false;");
		scriptWriter.WriteEndMethod();
	}

	private void WriteHandleCommandMethod(EcmaScriptWriter scriptWriter, string methodName, IEnumerable<IRibbonCommand> commands)
	{
		if (scriptWriter == null)
		{
			throw new ArgumentNullException("scriptWriter");
		}
		if (string.IsNullOrEmpty(methodName))
		{
			throw new ArgumentNullException("methodName");
		}
		if (commands == null)
		{
			return;
		}
		scriptWriter.WriteBeginMethod(methodName, "commandId, properties, sequence");
		bool flag = false;
		foreach (IRibbonCommand command in commands)
		{
			if (command.HandlerStatement != null)
			{
				if (flag)
				{
					scriptWriter.Write(" else if (commandId === ");
				}
				else
				{
					scriptWriter.Write(" if (commandId === ");
					flag = true;
				}
				scriptWriter.WriteStringLiteral(command.Id);
				scriptWriter.Write(") { ");
				scriptWriter.Write(command.HandlerStatement);
				scriptWriter.WriteLine("; }");
			}
		}
		if (flag)
		{
			scriptWriter.WriteLine(" else return false;");
			scriptWriter.WriteLine(" return true;");
		}
		else
		{
			scriptWriter.WriteLine(" return false;");
		}
		scriptWriter.WriteEndMethod();
	}

	private void WriteGetMenuXmlMethod(EcmaScriptWriter scriptWriter, string methodName, IRibbonMenu menu)
	{
		if (scriptWriter == null)
		{
			throw new ArgumentNullException("scriptWriter");
		}
		if (string.IsNullOrEmpty(methodName))
		{
			throw new ArgumentNullException("methodName");
		}
		scriptWriter.WriteBeginMethod(methodName, null);
		scriptWriter.Write(" return ");
		scriptWriter.WriteStringLiteral(GetMenuXml(menu));
		scriptWriter.WriteLine(";");
		scriptWriter.WriteEndMethod();
	}

	private static string GetMenuXml(IRibbonMenu menu)
	{
		if (menu == null)
		{
			return null;
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		using (XmlTextWriter xmlWriter = new XmlTextWriter(stringWriter))
		{
			menu.Render(xmlWriter);
		}
		return stringWriter.ToString();
	}
}
