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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200230A RID: 8970
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRibbonScriptManager
	{
		// Token: 0x06016044 RID: 90180 RVA: 0x0086B1F8 File Offset: 0x008693F8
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
			ScriptLink.RegisterScriptAfterUI(control, control.Page, "CUI.js", false, true);
			ScriptLink.RegisterScriptAfterUI(control, control.Page, "SP.Ribbon.js", false, true);
			ScriptLink.RegisterScriptAfterUI(control, control.Page, scriptPath, localizable, true);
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
			ScriptManager.RegisterClientScriptBlock(control.Page, control.GetType(), functionName, stringBuilder.ToString(), false);
		}

		// Token: 0x06016045 RID: 90181 RVA: 0x0086B338 File Offset: 0x00869538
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
			if (commands == null)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			using (EcmaScriptWriter ecmaScriptWriter = new EcmaScriptWriter(stringBuilder, CultureInfo.InvariantCulture))
			{
				ecmaScriptWriter.WriteBeginScript();
				this.WriteGetCommandsMethod(ecmaScriptWriter, functionName, commands);
				ecmaScriptWriter.WriteEndScript();
			}
			ScriptManager.RegisterClientScriptBlock(control.Page, control.GetType(), functionName, stringBuilder.ToString(), false);
		}

		// Token: 0x06016046 RID: 90182 RVA: 0x0086B3C8 File Offset: 0x008695C8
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
			if (commands == null)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			using (EcmaScriptWriter ecmaScriptWriter = new EcmaScriptWriter(stringBuilder, CultureInfo.InvariantCulture))
			{
				ecmaScriptWriter.WriteBeginScript();
				this.WriteCommandEnabledMethod(ecmaScriptWriter, functionName, commands);
				ecmaScriptWriter.WriteEndScript();
			}
			ScriptManager.RegisterClientScriptBlock(control.Page, control.GetType(), functionName, stringBuilder.ToString(), false);
		}

		// Token: 0x06016047 RID: 90183 RVA: 0x0086B458 File Offset: 0x00869658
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
			if (commands == null)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			using (EcmaScriptWriter ecmaScriptWriter = new EcmaScriptWriter(stringBuilder, CultureInfo.InvariantCulture))
			{
				ecmaScriptWriter.WriteBeginScript();
				this.WriteHandleCommandMethod(ecmaScriptWriter, functionName, commands);
				ecmaScriptWriter.WriteEndScript();
			}
			ScriptManager.RegisterClientScriptBlock(control.Page, control.GetType(), functionName, stringBuilder.ToString(), false);
		}

		// Token: 0x06016048 RID: 90184 RVA: 0x0086B4E8 File Offset: 0x008696E8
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
				this.WriteGetMenuXmlMethod(ecmaScriptWriter, functionName, menu);
				ecmaScriptWriter.WriteEndScript();
			}
			ScriptManager.RegisterClientScriptBlock(control.Page, control.GetType(), functionName, stringBuilder.ToString(), false);
		}

		// Token: 0x06016049 RID: 90185 RVA: 0x0086B574 File Offset: 0x00869774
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
			ScriptManager.RegisterClientScriptBlock(control.Page, control.GetType(), text3, stringBuilder.ToString(), false);
		}

		// Token: 0x0601604A RID: 90186 RVA: 0x0086B79C File Offset: 0x0086999C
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
				this.WriteCommandIdArray(scriptWriter, commands);
			}
			scriptWriter.WriteLine(";");
			scriptWriter.WriteEndMethod();
		}

		// Token: 0x0601604B RID: 90187 RVA: 0x0086B808 File Offset: 0x00869A08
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
			foreach (IRibbonCommand ribbonCommand in commands)
			{
				if (flag)
				{
					scriptWriter.Write(", ");
				}
				else
				{
					flag = true;
				}
				scriptWriter.WriteStringLiteral(ribbonCommand.Id);
			}
			scriptWriter.Write("]");
		}

		// Token: 0x0601604C RID: 90188 RVA: 0x0086B89C File Offset: 0x00869A9C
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
			foreach (IRibbonCommand ribbonCommand in commands)
			{
				if (ribbonCommand.EnabledStatement == null)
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
					scriptWriter.WriteStringLiteral(ribbonCommand.Id);
					scriptWriter.Write(")");
				}
			}
			if (flag)
			{
				scriptWriter.WriteLine(") {");
				scriptWriter.WriteLine("  return true; }");
			}
			foreach (IRibbonCommand ribbonCommand2 in commands)
			{
				if (ribbonCommand2.EnabledStatement != null)
				{
					scriptWriter.Write(" if (commandId === ");
					scriptWriter.WriteStringLiteral(ribbonCommand2.Id);
					scriptWriter.Write(") { return ");
					scriptWriter.Write(ribbonCommand2.EnabledStatement);
					scriptWriter.WriteLine("; }");
				}
			}
			scriptWriter.WriteLine(" return false;");
			scriptWriter.WriteEndMethod();
		}

		// Token: 0x0601604D RID: 90189 RVA: 0x0086B9EC File Offset: 0x00869BEC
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
			foreach (IRibbonCommand ribbonCommand in commands)
			{
				if (ribbonCommand.HandlerStatement != null)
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
					scriptWriter.WriteStringLiteral(ribbonCommand.Id);
					scriptWriter.Write(") { ");
					scriptWriter.Write(ribbonCommand.HandlerStatement);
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

		// Token: 0x0601604E RID: 90190 RVA: 0x0086BAE0 File Offset: 0x00869CE0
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
			scriptWriter.WriteStringLiteral(SPRibbonScriptManager.GetMenuXml(menu));
			scriptWriter.WriteLine(";");
			scriptWriter.WriteEndMethod();
		}

		// Token: 0x0601604F RID: 90191 RVA: 0x0086BB40 File Offset: 0x00869D40
		private static string GetMenuXml(IRibbonMenu menu)
		{
			if (menu == null)
			{
				return null;
			}
			string text;
			using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
			{
				using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
				{
					menu.Render(xmlTextWriter);
				}
				text = stringWriter.ToString();
			}
			return text;
		}
	}
}
