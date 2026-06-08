using System;
using System.Collections;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WebControls;

internal class PageStateUtilities
{
	internal const string PagePreviewQueryStringParameter = "PagePreview";

	internal const string DisplayModeKey = "DisplayMode";

	internal const string ControlModeKey = "ControlMode";

	internal const string ToolPaneViewKey = "ToolPaneView";

	private static readonly Regex layoutsUrl = new Regex("(^|/)(_layouts|_admin)/", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	internal static string RemoveAllQueryStringParameters(string url)
	{
		return url.Split('?')[0].Split('#')[0];
	}

	internal static string PreviewUrl(Uri url)
	{
		return AddQueryStringParameterToUrl(CleanDisplayModeUrl(url.PathAndQuery), "PagePreview", "true");
	}

	internal static bool IsDocLibListItem(SPListItem item)
	{
		if (item != null)
		{
			return item.ID != 0;
		}
		return false;
	}

	internal static SPModerationStatusType GetModerationStatus(SPListItem item)
	{
		SPModerationStatusType result = SPModerationStatusType.Draft;
		object value = item.GetValue(SPBuiltInFieldId._ModerationStatus, bThrowException: false);
		if (value != null)
		{
			string value2 = value.ToString();
			if (!string.IsNullOrEmpty(value2))
			{
				result = (SPModerationStatusType)Enum.Parse(typeof(SPModerationStatusType), value2, ignoreCase: true);
			}
		}
		return result;
	}

	internal static bool IsFormPage()
	{
		bool flag = IsLayoutsUrl(SPAlternateUrl.ContextUri.AbsolutePath);
		SPContext current = SPContext.Current;
		bool result = current.FormContext.FormMode != SPControlMode.Invalid && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ID"));
		if (!flag)
		{
			return result;
		}
		return true;
	}

	internal static bool IsLayoutsUrl(string url)
	{
		return layoutsUrl.IsMatch(url);
	}

	internal static void CleanRedirect(string url, bool encodeUrl, bool endResponse)
	{
		if (url != null && url.Length > 0)
		{
			SPRedirectFlags sPRedirectFlags = SPRedirectFlags.Default;
			if (!endResponse)
			{
				sPRedirectFlags |= SPRedirectFlags.DoNotEndResponse;
			}
			if (!encodeUrl)
			{
				sPRedirectFlags |= SPRedirectFlags.DoNotEncodeUrl;
			}
			SPUtility.Redirect(CleanDisplayModeUrl(url), sPRedirectFlags, HttpContext.Current);
		}
		else
		{
			ULS.SendTraceTag(1718235762u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "CleanRedirect request to a null/empty URL.");
		}
	}

	internal static string CleanDisplayModeUrl(string url)
	{
		string text = "DisplayMode";
		string text2 = "ToolPaneView";
		string text3 = "ControlMode";
		string[] array = url.Split('?');
		string text4 = array[0];
		string text5 = string.Empty;
		if (array.Length > 1)
		{
			text5 = array[1];
		}
		string[] array2 = text5.Split('&');
		StringBuilder stringBuilder = new StringBuilder();
		string[] array3 = array2;
		foreach (string text6 in array3)
		{
			if (!text6.StartsWith(text + "=", StringComparison.OrdinalIgnoreCase) && !text6.StartsWith(text2 + "=", StringComparison.OrdinalIgnoreCase) && !text6.StartsWith(text3 + "=", StringComparison.OrdinalIgnoreCase) && text6.Length != 0)
			{
				stringBuilder.Append(text6 + "&");
			}
		}
		if (stringBuilder.ToString().Length != 0)
		{
			text4 = text4 + "?" + stringBuilder.ToString();
		}
		return text4;
	}

	internal static string AddQueryStringParameterToUrl(string url, string paramName, string paramValue)
	{
		string text = SPHttpUtility.UrlKeyValueEncode(paramName) + "=" + SPHttpUtility.UrlKeyValueEncode(paramValue);
		string[] array = url.Split('?');
		string text2 = array[0];
		string text3 = string.Empty;
		if (array.Length > 1)
		{
			text3 = array[1];
		}
		if (text3.Length == 0)
		{
			return url + "?" + text;
		}
		if (!text3.Contains(paramName))
		{
			return url + "&" + text;
		}
		string[] array2 = text3.Split('&');
		StringBuilder stringBuilder = new StringBuilder();
		string[] array3 = array2;
		foreach (string text4 in array3)
		{
			if (!text4.StartsWith(paramName + "=", StringComparison.OrdinalIgnoreCase) && text4.Length != 0)
			{
				stringBuilder.Append(text4 + "&");
			}
		}
		stringBuilder.Append(text);
		return text2 + "?" + stringBuilder.ToString();
	}

	internal static void JsonizeHashtable(StringBuilder sb, Hashtable t)
	{
		sb.Append("{");
		foreach (DictionaryEntry item in t)
		{
			sb.Append("'");
			sb.Append(SPHttpUtility.EcmaScriptStringLiteralEncode((string)item.Key));
			sb.Append("':'");
			sb.Append(SPHttpUtility.EcmaScriptStringLiteralEncode((string)item.Value));
			sb.Append("',");
		}
		if (t.Count > 0)
		{
			sb.Remove(sb.Length - 1, 1);
		}
		sb.Append("};");
	}

	public static void CancelWorkflowAppropriately(SPWorkflow workflow, SPSite site)
	{
		bool flag = false;
		try
		{
			Guid id = new Guid("B21BCC38-2C23-4b64-8E7D-C32C43AD42CF");
			SPWorkflowManager workflowManager = site.WorkflowManager;
			workflowManager.ModifyWorkflow(workflow, workflow.Modifications[id], null);
			flag = true;
			ULS.SendTraceTag(947531888u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Simple cancellation on workflow: {0} for item: {1} ", workflow.AssociationId.ToString(), workflow.ParentItem.Url);
		}
		catch (ArgumentNullException)
		{
			flag = false;
		}
		catch (ArgumentException)
		{
			flag = false;
		}
		catch (SPException)
		{
			flag = false;
		}
		if (!flag)
		{
			SPWorkflowManager.CancelWorkflow(workflow);
			ULS.SendTraceTag(947531889u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPWorkflowManager.CancelWorkflow(), full cancellation on workflow: {0} for item: {1} ", workflow.AssociationId.ToString(), workflow.ParentItem.Url);
		}
	}

	internal static string GetTaskNavigationUrl(SPWorkflowTask task)
	{
		SPList parentList = task.ParentList;
		StringBuilder stringBuilder = new StringBuilder();
		string text = SPWorkflowTask.GetEditFormUrlForTask(task);
		if (text.StartsWith("~", StringComparison.Ordinal))
		{
			text = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text);
		}
		stringBuilder.Append(SPUtility.ConcatUrls(SPPageStateContext.ContextualWeb.Url, text));
		stringBuilder.Append("?List=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(parentList.ID.ToString("B", CultureInfo.InvariantCulture)));
		stringBuilder.Append("&ID=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(task.ID.ToString(CultureInfo.InvariantCulture)));
		stringBuilder.Append("&Source=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(CleanDisplayModeUrl(SPAlternateUrl.ContextUri.PathAndQuery)));
		return stringBuilder.ToString();
	}

	internal static bool CurrentUserHasApprovalTask(SPListItem listItem)
	{
		return GetCurrentUserApprovalTask(listItem) != null;
	}

	internal static SPWorkflowTask GetCurrentUserApprovalTask(SPListItem listItem)
	{
		SPWorkflowTask result = null;
		SPUser contextualUser = SPPageStateContext.ContextualUser;
		Guid defaultContentApprovalWorkflowId = listItem.ParentList.DefaultContentApprovalWorkflowId;
		if (contextualUser != null && defaultContentApprovalWorkflowId != Guid.Empty)
		{
			int iD = contextualUser.ID;
			SPWorkflowCollection itemActiveWorkflows = SPGlobal.WorkflowManager.GetItemActiveWorkflows(listItem);
			foreach (SPWorkflow item in itemActiveWorkflows)
			{
				if (!(item.AssociationId == defaultContentApprovalWorkflowId))
				{
					continue;
				}
				foreach (SPWorkflowTask task in item.Tasks)
				{
					if (GetIsTaskAssignedToUserOrGroup(task, iD))
					{
						result = task;
						break;
					}
				}
			}
		}
		return result;
	}

	internal static SPWorkflow GetRunningDefaultApprovalWorkflow(SPListItem listItem)
	{
		Guid defaultContentApprovalWorkflowId = listItem.ParentList.DefaultContentApprovalWorkflowId;
		if (defaultContentApprovalWorkflowId != Guid.Empty)
		{
			SPWorkflowCollection itemActiveWorkflows = SPGlobal.WorkflowManager.GetItemActiveWorkflows(listItem);
			foreach (SPWorkflow item in itemActiveWorkflows)
			{
				if (item.AssociationId == defaultContentApprovalWorkflowId)
				{
					return item;
				}
			}
		}
		return null;
	}

	private static bool GetIsTaskAssignedToUserOrGroup(SPWorkflowTask task, int userId)
	{
		bool flag = false;
		SPFieldLookupValue sPFieldLookupValue = new SPFieldLookupValue(task[SPBuiltInFieldId.AssignedTo].ToString());
		int lookupId = sPFieldLookupValue.LookupId;
		if (lookupId == userId)
		{
			return true;
		}
		return SPPageStateContext.ContextualWeb.IsCurrentUserMemberOfGroup(lookupId);
	}

	internal static string SetFormFieldInJavascript(string formName, string fieldName, string encodedJavascriptValue)
	{
		return string.Format(CultureInfo.InvariantCulture, "if (document.forms['{0}']['{1}'] != null) document.forms['{0}']['{1}'].value = {2};", new object[3]
		{
			SPHttpUtility.EcmaScriptStringLiteralEncode(formName),
			fieldName,
			encodedJavascriptValue
		});
	}
}
