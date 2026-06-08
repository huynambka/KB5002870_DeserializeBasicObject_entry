using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

internal static class InternalHelper
{
	internal static string GetString(string key)
	{
		return WebControlsResources.GetString(key);
	}

	public static CultureInfo GetCultureInfo()
	{
		return CultureInfo.CurrentCulture;
	}

	internal static string GetSiteHostname(string path)
	{
		string result = "";
		if (path == null)
		{
			path = "";
		}
		if (path.Length > 0 && path != "res/")
		{
			result = path;
			result = result.Remove(0, 7);
			string[] array = result.Split('/');
			result = array[0];
		}
		return result;
	}

	internal static void HandleWebControlException(ControlCollection controls, Exception ex)
	{
		controls.Clear();
		controls.Add(WebHelper.CreateErrorPanel(GetString("WebControlExceptionUserMessage")));
		Logger.Error((object)GetString("WebControlExceptionAdminMessage"), ex, (ErrorCode)20700);
	}

	public static void AddScript(Page page, Uri resourcePath, string relativePath)
	{
		Uri relativeUri = new Uri(relativePath, UriKind.Relative);
		Uri uri = new Uri(resourcePath, relativeUri);
		AddScript(page, uri.OriginalString, null);
	}

	public static void AddScript(Page page, string scriptName, string assemblyName)
	{
		ScriptManager current = ScriptManager.GetCurrent(page);
		if (current != null && HttpContext.Current.Items[scriptName] == null)
		{
			ScriptReference item = ((assemblyName != null) ? new ScriptReference(scriptName, assemblyName) : new ScriptReference(scriptName));
			current.Scripts.Add(item);
		}
	}

	public static void AddScript(Page page, string scriptName, string assemblyName, bool forceRelease)
	{
		if (!forceRelease)
		{
			AddScript(page, scriptName, assemblyName);
			return;
		}
		ScriptManager current = ScriptManager.GetCurrent(page);
		if (current != null && HttpContext.Current.Items[scriptName] == null)
		{
			ScriptReference scriptReference = ((assemblyName == null) ? new ScriptReference(scriptName) : new ScriptReference(scriptName, assemblyName));
			scriptReference.ScriptMode = ScriptMode.Release;
			current.Scripts.Add(scriptReference);
		}
	}

	internal static string ReformatLocation(string assetUrl)
	{
		Uri uri = new Uri(assetUrl, UriKind.RelativeOrAbsolute);
		string text = ((!uri.IsAbsoluteUri) ? assetUrl : uri.PathAndQuery);
		if (text.ToUpperInvariant().Contains("DISPFORM.ASPX") && text.ToUpperInvariant().Contains("ID="))
		{
			string text2 = text.Substring(0, text.IndexOf("dispform.aspx", StringComparison.OrdinalIgnoreCase));
			text2 += string.Format(CultureInfo.InvariantCulture, Constants.SPItemIdFormat, new object[1] { text.Substring(text.IndexOf("id=", StringComparison.OrdinalIgnoreCase) + 3) });
			text = text2;
		}
		return text;
	}
}
