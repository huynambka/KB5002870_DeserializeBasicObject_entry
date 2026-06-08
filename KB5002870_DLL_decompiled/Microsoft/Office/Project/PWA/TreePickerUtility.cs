using System.Collections;
using System.Globalization;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.ClientOM;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA;

public static class TreePickerUtility
{
	public static void RegisterTreePickerCssAndJavaScript(Page page)
	{
		ScriptLink.RegisterOnDemand(page, PJUtility.PWALibraryPath("ProjectServerTreepicker.js"), false);
		ScriptLink.RegisterScriptAfterUI(page, PJUtility.PWAResxFile(new string[1] { "TreePicker" }), false);
	}

	public static void WriteDefaultToggleTreeFunction(HttpResponse response, TreePickerDropper treePicker, string functionName)
	{
		response.Write(string.Format(CultureInfo.InvariantCulture, "\r\nfunction {0}()\r\n{{\r\n    SP.SOD.executeOrDelayUntilEventNotified(\r\n        function() \r\n        {{\r\n           {1}.set_visible(!{1}.get_visible());\r\n           {1}.focus();\r\n        }}, '{1}_Ready');\r\n}}", new object[2] { functionName, treePicker.TreePickerClientObj }));
	}

	public static void WriteTreePickerPageJsApiImplementation(HttpResponse response, string jsapiName)
	{
		response.Write(string.Format(CultureInfo.InvariantCulture, "\r\nPJ.{0}Impl = function()\r\n{{\r\n    var ret = {{\r\n        GetTreePicker : function(fieldName, fnCallback) \r\n        {{\r\n            SP.SOD.executeFunc('{1}', 'ProjectServer.TreePicker', function() \r\n            {{ \r\n                var listener = ProjectServer.TreePicker.TreePickerListener.get_instance();\r\n                if (listener != null)\r\n                {{\r\n                    listener.getTreePicker(fieldName, fnCallback);\r\n                }}\r\n                else\r\n                {{\r\n                    fnCallback(false, null);\r\n                }}\r\n            }});\r\n        }}\r\n    }};\r\n\r\n    SP.SOD.executeFunc('{2}', 'PJ.{0}', function() {{ PJ.{0}.WrapImplementationInApiAndMarkInitComplete(ret); }});\r\n\r\n    return ret;\r\n}}();\r\n", new object[3]
		{
			jsapiName,
			PJUtility.PWALibraryPath("ProjectServerTreepicker.js"),
			PJUtility.PWALibraryPath("ps.core.js")
		}));
	}

	public static string GetTreePickerConstructor(string fieldName, string targetDivId, string pwaSiteUrl, string modelJson, IList preselected, SelectionModel selectionMode, SelectionOptions selectionOptions, SearchMode searchOptions, string callbackFunction, int width, int height, PJContext pjContext)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return string.Format(CultureInfo.InvariantCulture, " new ProjectServer.TreePicker.TreePickerControl(unescape('{0}'), '{1}', {2}, {3}, {4}, {5}, {6}, {7}, ProjectServer.TreePicker.TabBehavior.DefaultBrowserBehavior, {8}, {9}, {10}, {11})", PJUtility.PJEscape(fieldName), targetDivId, pwaSiteUrl, modelJson, javaScriptSerializer.Serialize(preselected), javaScriptSerializer.Serialize(selectionMode), javaScriptSerializer.Serialize(selectionOptions), javaScriptSerializer.Serialize(searchOptions), pjContext.IsLanguageCultureRightToLeft ? javaScriptSerializer.Serialize(TextDirection.Rtl) : javaScriptSerializer.Serialize(TextDirection.Ltr), string.IsNullOrEmpty(callbackFunction) ? "''" : callbackFunction, javaScriptSerializer.Serialize(width), javaScriptSerializer.Serialize(height));
	}
}
