namespace Microsoft.Office.Project.PWA;

public class ActiveXTaskLauncherUtil
{
	public static string GenerateInitializationScript(bool showAlerts, string pwaSitePath)
	{
		return PJUtility.FormatString("\r\n\r\nvar g_ActiveXTaskLauncher = null;\r\nExecuteOrDelayUntilScriptLoaded(function(){{\r\n    window['GetTaskLaunchControl'] = function()\r\n    {{\r\n        if (g_ActiveXTaskLauncher == null)\r\n        {{\r\n            var errorMessageHashTable = {{\r\n                0 : unescape('{0}'),\r\n                1 : unescape('{1}'),\r\n                2 : unescape('{2}'),\r\n                3 : unescape('{3}'),\r\n                'IsMSProjectAvailable' : unescape('{4}'),\r\n                'IsMSProjectOffline' : unescape('{5}'),\r\n                'InvalidVersion' : unescape('{6}')\r\n            }};\r\n\r\n            g_ActiveXTaskLauncher = new ActiveXTaskLauncher('{7}' == 'True', errorMessageHashTable, {8}, unescape('{9}'));\r\n        }}\r\n\r\n        return g_ActiveXTaskLauncher;\r\n    }}\r\n}}, '{10}');\r\n   ", PJUtility.PJEscape(PJUtility.GetLocalizedString("PJQUERY_PRODUCT_NAME")), PJUtility.PJEscape(PJUtility.GetLocalizedString("PJQUERY_KILLWINPROJ")), PJUtility.PJEscape(PJUtility.GetLocalizedString("PJQUERY_OFFLINE")), PJUtility.PJEscape(PJUtility.GetLocalizedString("PJQUERY_REBOOT_FAILURE")), PJUtility.PJEscape(PJUtility.GetLocalizedString("GENERIC_ERROR_NOWINPROJ")), PJUtility.PJEscape(PJUtility.GetLocalizedString("LIBRARY_ACTIVEXVIEWPART_PROJ_IS_OFFLINE_ALERT")), PJUtility.PJEscape(PJUtility.GetLocalizedString("GENERIC_ERROR_NOWINPROJ")), showAlerts.ToString(), 48, PJUtility.PJEscape(pwaSitePath), PJUtility.PWALibraryPath("ActiveXTaskLauncher.js"));
	}
}
