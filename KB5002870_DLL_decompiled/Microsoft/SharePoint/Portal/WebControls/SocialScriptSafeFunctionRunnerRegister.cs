using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal static class SocialScriptSafeFunctionRunnerRegister
{
	private const string ScriptKey = "SafeFunctionRunner";

	private const string ClientFunctionName = "SafeRunFunction";

	public static void RegisterSafeFunctionRunner(Page page)
	{
		if (!SPPageContentManager.IsClientScriptBlockRegistered(page, "SafeFunctionRunner"))
		{
			DebugStringBuilder debugStringBuilder = new DebugStringBuilder();
			debugStringBuilder.AppendLine("");
			debugStringBuilder.AppendLine("var __SafeRunFunctionLoadedScripts = new Array();");
			debugStringBuilder.AppendLine("function SafeRunFunction(fnc, script, type)");
			debugStringBuilder.AppendLine("{");
			debugStringBuilder.AppendLine("    if (!_spBodyOnLoadCalled)");
			debugStringBuilder.AppendLine("    {");
			debugStringBuilder.AppendLine("        __QueueFunctionForSafeRunFunction(fnc, script, type);");
			debugStringBuilder.AppendLine("        return;");
			debugStringBuilder.AppendLine("    }");
			debugStringBuilder.AppendLine("");
			debugStringBuilder.AppendLine("    var executed = ExecuteOrDelayUntilScriptLoaded(fnc, script);");
			debugStringBuilder.AppendLine("    if (executed)");
			debugStringBuilder.AppendLine("    {");
			debugStringBuilder.AppendLine("        return;");
			debugStringBuilder.AppendLine("    }");
			debugStringBuilder.AppendLine("");
			debugStringBuilder.AppendLine("    var loaded = false;");
			debugStringBuilder.AppendLine("    for (var i = 0; i < __SafeRunFunctionLoadedScripts.length; i++)");
			debugStringBuilder.AppendLine("    {");
			debugStringBuilder.AppendLine("        if (__SafeRunFunctionLoadedScripts[i].toLowerCase() != script.toLowerCase())");
			debugStringBuilder.AppendLine("        {");
			debugStringBuilder.AppendLine("            continue;");
			debugStringBuilder.AppendLine("        }");
			debugStringBuilder.AppendLine("");
			debugStringBuilder.AppendLine("        loaded = true;");
			debugStringBuilder.AppendLine("        break;");
			debugStringBuilder.AppendLine("    }");
			debugStringBuilder.AppendLine("    if (loaded)");
			debugStringBuilder.AppendLine("    {");
			debugStringBuilder.AppendLine("        return;");
			debugStringBuilder.AppendLine("    }");
			debugStringBuilder.AppendLine("    __SafeRunFunctionLoadedScripts.push(script);");
			debugStringBuilder.AppendLine("");
			debugStringBuilder.AppendLine("    SP.SOD.executeFunc(script, type, function(){});");
			debugStringBuilder.AppendLine("}");
			debugStringBuilder.AppendLine("");
			debugStringBuilder.AppendLine("var __SafeRunFunctionQueue = null;");
			debugStringBuilder.AppendLine("function __QueueFunctionForSafeRunFunction(fnc, script, type)");
			debugStringBuilder.AppendLine("{");
			debugStringBuilder.AppendLine("    if (!__SafeRunFunctionQueue)");
			debugStringBuilder.AppendLine("    {");
			debugStringBuilder.AppendLine("        __SafeRunFunctionQueue = new Array();");
			debugStringBuilder.AppendLine("    }");
			debugStringBuilder.AppendLine("");
			debugStringBuilder.AppendLine("    var container = new Object();");
			debugStringBuilder.AppendLine("    container['Function'] = fnc;");
			debugStringBuilder.AppendLine("    container['Script']   = script;");
			debugStringBuilder.AppendLine("    container['Type']     = type;");
			debugStringBuilder.AppendLine("");
			debugStringBuilder.AppendLine("    __SafeRunFunctionQueue.push(container);");
			debugStringBuilder.AppendLine("}");
			debugStringBuilder.AppendLine("");
			debugStringBuilder.AppendLine("function __ProcessQueuedFunctions()");
			debugStringBuilder.AppendLine("{");
			debugStringBuilder.AppendLine("    if (!__SafeRunFunctionQueue || ");
			debugStringBuilder.AppendLine("         __SafeRunFunctionQueue.length <= 0)");
			debugStringBuilder.AppendLine("    {");
			debugStringBuilder.AppendLine("        return;");
			debugStringBuilder.AppendLine("    }");
			debugStringBuilder.AppendLine("");
			debugStringBuilder.AppendLine("    for (var i = 0; i < __SafeRunFunctionQueue.length; i++)");
			debugStringBuilder.AppendLine("    {");
			debugStringBuilder.AppendLine("        var container = __SafeRunFunctionQueue[i];");
			debugStringBuilder.AppendLine("        var fnc    = container['Function'];");
			debugStringBuilder.AppendLine("        var script = container['Script'];");
			debugStringBuilder.AppendLine("        var type   = container['Type'];");
			debugStringBuilder.AppendLine("");
			debugStringBuilder.AppendLine("        SafeRunFunction(fnc, script, type);");
			debugStringBuilder.AppendLine("    }");
			debugStringBuilder.AppendLine("");
			debugStringBuilder.AppendLine("    __SafeRunFunctionQueue = null;");
			debugStringBuilder.AppendLine("}");
			debugStringBuilder.AppendLine("_spBodyOnLoadFunctionNames.push('__ProcessQueuedFunctions');");
			SPPageContentManager.RegisterClientScriptBlock(page, typeof(SocialScriptSafeFunctionRunnerRegister), "SafeFunctionRunner", debugStringBuilder.ToString());
		}
	}

	public static string BuildClientFunctionScript(string function, string scriptFile, string type)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}({1}, '{2}', '{3}');", "SafeRunFunction", function, scriptFile, type);
	}
}
