using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls.SharePointJsApiUtils;

internal class JsApiManager
{
	public static void RegisterJsApiScript(Page page, HttpContext context)
	{
		RegisterCommonScript(page, context);
	}

	private static void RegisterCommonScript(Page page, HttpContext context)
	{
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			ScriptLink.RegisterOnDemand(page, "JsApiExtensibilityManager.js", false);
			ScriptLink.RegisterOnDemand(page, "SpsSharedApi.generated.js", false);
			ScriptLink.RegisterOnDemand(page, "SpsApiShim.generated.js", false);
			SPPageContentManager.RegisterStartupScript(page, page.GetType(), "SP.Portal.JsApi_JsApiDependencyStartUpScript", GetJsDependencyRegistrationScript());
			SPPageContentManager.RegisterStartupScript(page, page.GetType(), "SP.Portal.JsApi_ClientApiLoaderScript", "Type.registerNamespace('SP.Portal.JsApi');\r\n              SP.Portal.JsApi.ExecuteWithJsApiLoaded = function(fn) { var fnEx = window.ExecuteOrDelayUntilScriptLoaded && ExecuteOrDelayUntilScriptLoaded; fnEx && fnEx(function() { JsApi.ExtensibilityManager.ExecuteWithJsApisInNamespaceLoaded('SP.Portal.JsApi', fn); }, 'JsApiExtensibilityManager.js'); };");
			if (!string.IsNullOrEmpty(context.Request.QueryString["jsapi"]))
			{
				ScriptLink.RegisterOnDemand(page, "JsApiUtils.js", false);
				SPPageContentManager.RegisterStartupScript(page, page.GetType(), "JsApiTestInstrumentationScript", GetTestInstrumentationScript());
				SPPageContentManager.RegisterStartupScript(page, page.GetType(), "SP.Portal.JsApi_JsApiInfo", GetTestApiInfoForNamespace());
			}
		}
	}

	public static void RegisterApiOfType(ClientApi apiType, Page page)
	{
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			SPPageContentManager.RegisterStartupScript(page, page.GetType(), string.Format(CultureInfo.InvariantCulture, "{0}_JsApiStartUpScript", new object[1] { Guid.NewGuid() }), GetApiRegistrationScript((int)apiType));
		}
	}

	private static string GetApiRegistrationScript(int apiTypeId)
	{
		return string.Format(CultureInfo.InvariantCulture, "\r\n                    ExecuteOrDelayUntilScriptLoaded(function()\r\n                          {{\r\n                              JsApi.ExtensibilityManager._RegisterExpectedApi('SP.Portal.JsApi', {0});\r\n                          }},\r\n                          'JsApiExtensibilityManager.js');", new object[1] { apiTypeId.ToString(CultureInfo.InvariantCulture) });
	}

	private static string GetJsDependencyRegistrationScript()
	{
		return string.Format(CultureInfo.InvariantCulture, "\r\nwindow.CoreJsApiPresent = true;\r\nwindow.ExecuteOrDelayUntilScriptLoaded && ExecuteOrDelayUntilScriptLoaded(function()\r\n{{\r\n    var fnReg = JsApi.ExtensibilityManager._RegisterFilesForNamespace;\r\n    var ns = 'SP.Portal.JsApi'; var api = '{0}'; var shim = '{1}';\r\n    RegisterSodDep(shim, api);\r\n                                  \r\n    fnReg(ns, api, ns + '.ClientApi', {2});\r\n    fnReg(ns, shim, ns + '.ShimPlaceholder', 2);\r\n}}, \r\n                             'JsApiExtensibilityManager.js');{3}", SPHttpUtility.UrlPathEncode("SpsSharedApi.generated.js", false), SPHttpUtility.UrlPathEncode("SpsApiShim.generated.js", false), 1, string.Empty);
	}

	private static string GetTestApiInfoForNamespace()
	{
		return string.Format(CultureInfo.InvariantCulture, "\r\nif (window.JsApiTestInfo == null)\r\n{{\r\n    window.JsApiTestInfo = function() \r\n    {{\r\n        var _namespaceInfo = {{ }};\r\n        \r\n        function ToDictionary(objects, keySelector)\r\n        {{\r\n            var ret = {{ }};\r\n            \r\n            if (objects != null)\r\n            {{\r\n                for (var i = 0; i < objects.length; i++)\r\n                {{\r\n                    ret[objects[i][keySelector]] = objects[i];\r\n                }}\r\n            }}\r\n            \r\n            return ret;\r\n        }}\r\n        \r\n        return {{\r\n            GetNamespaceInfo : function(namespaceKey) {{ return _namespaceInfo[namespaceKey]; }},\r\n            \r\n            AddNamespaceInfo : function(namespace, namespaceInfoSerialized)\r\n            {{\r\n                _namespaceInfo[namespace] = {{ \r\n                    Apis: ToDictionary(namespaceInfoSerialized.Apis, 'ApiId'),\r\n                    DataTypes: ToDictionary(namespaceInfoSerialized.DataTypes, 'Name'), \r\n                    Enums: ToDictionary(namespaceInfoSerialized.Enums, 'Name') \r\n                }};\r\n            }}\r\n        }};\r\n    }}();\r\n    \r\n    \r\n    window.JsApiTestInfo.MethodFlags = \r\n    {{\r\n        None : 0,\r\n        CausesRefresh : 1,\r\n        Asynchronous : 2,\r\n        CausesStateUpdate : 4,\r\n        ReturnsControl : 8,\r\n        LogStep : 16\r\n    }};\r\n}}\r\n\r\nJsApiTestInfo.AddNamespaceInfo('{0}', {1});\r\n", new object[2] { "SP.Portal.JsApi", "{\"Apis\":[{\"ApiId\":1,\"Name\":\"ProjectSummary\",\"AllMethodsAndProperties\":[{\"Name\":\"get_IsRotationPaused\",\"ReturnType\":\"bool\",\"AsyncReturnType\":null,\"Params\":null,\"Flags\":null,\"NavigatesTo\":null,\"OpensDialog\":null,\"Comment\":null},{\"Name\":\"set_IsRotationPaused\",\"ReturnType\":null,\"AsyncReturnType\":null,\"Params\":[{\"Name\":\"value\",\"Type\":\"bool\",\"ScriptSharpType\":\"bool\",\"TypeScriptType\":\"bool\",\"Comment\":null}],\"Flags\":[4],\"NavigatesTo\":null,\"OpensDialog\":null,\"Comment\":null},{\"Name\":\"get_CountDownTextInfo\",\"ReturnType\":\"string\",\"AsyncReturnType\":null,\"Params\":null,\"Flags\":null,\"NavigatesTo\":null,\"OpensDialog\":null,\"Comment\":null},{\"Name\":\"get_CountDownDueDate\",\"ReturnType\":\"string\",\"AsyncReturnType\":null,\"Params\":null,\"Flags\":null,\"NavigatesTo\":null,\"OpensDialog\":null,\"Comment\":null},{\"Name\":\"get_LateItems\",\"ReturnType\":\"ProjectSummaryItem[]\",\"AsyncReturnType\":null,\"Params\":null,\"Flags\":null,\"NavigatesTo\":null,\"OpensDialog\":null,\"Comment\":null},{\"Name\":\"get_TotalLateItemsCount\",\"ReturnType\":\"int?\",\"AsyncReturnType\":null,\"Params\":null,\"Flags\":null,\"NavigatesTo\":null,\"OpensDialog\":null,\"Comment\":null},{\"Name\":\"get_UpcomingItems\",\"ReturnType\":\"ProjectSummaryItem[]\",\"AsyncReturnType\":null,\"Params\":null,\"Flags\":null,\"NavigatesTo\":null,\"OpensDialog\":null,\"Comment\":null},{\"Name\":\"get_TotalUpcomingItemsCount\",\"ReturnType\":\"int?\",\"AsyncReturnType\":null,\"Params\":null,\"Flags\":null,\"NavigatesTo\":null,\"OpensDialog\":null,\"Comment\":null},{\"Name\":\"get_PrimaryTaskListLink\",\"ReturnType\":\"string\",\"AsyncReturnType\":null,\"Params\":null,\"Flags\":null,\"NavigatesTo\":null,\"OpensDialog\":null,\"Comment\":null},{\"Name\":\"ShowNextHeadline\",\"ReturnType\":null,\"AsyncReturnType\":null,\"Params\":null,\"Flags\":null,\"NavigatesTo\":null,\"OpensDialog\":null,\"Comment\":null},{\"Name\":\"ShowPreviousHeadline\",\"ReturnType\":null,\"AsyncReturnType\":null,\"Params\":null,\"Flags\":null,\"NavigatesTo\":null,\"OpensDialog\":null,\"Comment\":null}],\"IsParent\":false,\"ApiType\":0,\"Comment\":null}],\"DataTypes\":[{\"Name\":\"ProjectSummaryItem\",\"Base\":null,\"Properties\":[{\"Name\":\"Name\",\"Type\":\"string\",\"ScriptSharpType\":\"string\",\"TypeScriptType\":\"string\",\"Comment\":null},{\"Name\":\"AssignTo\",\"Type\":\"string\",\"ScriptSharpType\":\"string\",\"TypeScriptType\":\"string\",\"Comment\":null},{\"Name\":\"FriendlyDate\",\"Type\":\"string\",\"ScriptSharpType\":\"string\",\"TypeScriptType\":\"string\",\"Comment\":null}],\"Comment\":null}],\"Enums\":[]}" });
	}

	private static string GetTestInstrumentationScript()
	{
		return string.Format(CultureInfo.InvariantCulture, "\r\n                \r\n                if (window.setAsyncPostBackStartFlag == null)\r\n                {{\r\n                    setAsyncPostBackStartFlag = function()\r\n                    {{ }};\r\n                }}\r\n\r\n                if (window.setAsyncPostBackDoneFlag == null)\r\n                {{\r\n                    var debugWindow;\r\n                    setAsyncPostBackDoneFlag = function()\r\n                    {{\r\n                        SP.SOD.executeFunc(\r\n                            'JsApiUtils.js',\r\n                            'JsApiUtils.InstrumentationDebugWindow',\r\n                            function()\r\n                            {{\r\n                                if (debugWindow == null)\r\n                                {{\r\n                                    debugWindow = new JsApiUtils.InstrumentationDebugWindow();\r\n                                    debugWindow.AppendLine('Loaded all jsapi files');\r\n                                    JsApi.InstrumentationManager.BindToListener(debugWindow, true, null);\r\n                                }}\r\n                                else\r\n                                {{\r\n                                    debugWindow.AppendLine('All JsApi objects on the page are initialized');\r\n                                }}\r\n                            }});\r\n                    }};\r\n                }}\r\n\r\n                \r\nfunction InitJsApiElement()\r\n{{\r\n    if (window.JsApiTest == null)\r\n    {{\r\n        window.JsApiTest = {{}};\r\n    }}\r\n\r\n    window.JsApiTest['{0}'] = document.createElement('div');\r\n    window.JsApiTest['{0}'].id = '{0}';\r\n    window.JsApiTest['{0}'].style.cssText = 'display:none';\r\n    window.JsApiTest['{0}'].RegisterInstrumentation = function()\r\n    {{\r\n        var waitCount = 0;\r\n\r\n        // cleared in GetJsApiExtensibilityManager\r\n        window.setAsyncPostBackStartFlag();\r\n\r\n        WaitForJsApiPreReqs();\r\n\r\n        return 1;\r\n\r\n        // internal functions follow\r\n        function WaitForJsApiPreReqs()\r\n        {{\r\n            // wait for the apis to be ready\r\n            if (window.SP != null && window.SP.SOD != null && window.CoreJsApiPresent != null)\r\n            {{\r\n               GetJsApiExtensibilityManager();\r\n            }}\r\n            else\r\n            {{\r\n               waitCount++;\r\n       \r\n               if (waitCount > 10)\r\n               {{\r\n                   alert('Could not load the requirements for the JsApi. This likely a page error - be sure that Script on demand is available and the server control is registered the expected JavaScript to the page' + window.location);\r\n               }}\r\n               else\r\n               {{\r\n                    setTimeout(WaitForJsApiPreReqs, 300);\r\n               }}\r\n            }}\r\n        }}\r\n\r\n        function GetJsApiExtensibilityManager()\r\n        {{\r\n            SP.SOD.executeFunc('JsApiExtensibilityManager.js', 'JsApi.ExtensibilityManager',\r\n                 function()\r\n                 {{\r\n                     // set timeout here to ensure that all other listeners for the extensibility manager get to go first.\r\n                     setTimeout(function() \r\n                        {{                    \r\n                            JsApi.InstrumentationManager.BindToTestElementForWebAutoInstrumentation(\r\n                                window.JsApiTest['{0}'], \r\n                                function() {{ window.setAsyncPostBackDoneFlag(200); }}\r\n                            );\r\n                        }}, 0);\r\n                 }});\r\n        }}\r\n    }};\r\n\r\n    AttachEvent('beforeunload', function() \r\n    {{\r\n        var elem = document.getElementById('{0}');\r\n        if (elem != null)\r\n        {{\r\n            document.body.removeChild(elem);\r\n        }}\r\n    }});\r\n\r\n    document.body.appendChild(window.JsApiTest['{0}']);\r\n\r\n    RegisterModuleInit('InitJsApiElementTag', InitJsApiElement);\r\n}};\r\n\r\nInitJsApiElement();\r\n\r\n\r\n\r\n                setTimeout(function() \r\n                {{\r\n                    JsApiTest['{0}'].RegisterInstrumentation();\r\n                }}, 0);\r\n                ", new object[1] { Guid.NewGuid().ToString() });
	}
}
