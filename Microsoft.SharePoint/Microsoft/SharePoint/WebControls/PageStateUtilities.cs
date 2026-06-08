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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200241F RID: 9247
	internal class PageStateUtilities
	{
		// Token: 0x06016B75 RID: 93045 RVA: 0x008ACB98 File Offset: 0x008AAD98
		internal static string RemoveAllQueryStringParameters(string url)
		{
			return url.Split(new char[] { '?' })[0].Split(new char[] { '#' })[0];
		}

		// Token: 0x06016B76 RID: 93046 RVA: 0x008ACBCE File Offset: 0x008AADCE
		internal static string PreviewUrl(Uri url)
		{
			return PageStateUtilities.AddQueryStringParameterToUrl(PageStateUtilities.CleanDisplayModeUrl(url.PathAndQuery), "PagePreview", "true");
		}

		// Token: 0x06016B77 RID: 93047 RVA: 0x008ACBEA File Offset: 0x008AADEA
		internal static bool IsDocLibListItem(SPListItem item)
		{
			return item != null && item.ID != 0;
		}

		// Token: 0x06016B78 RID: 93048 RVA: 0x008ACC00 File Offset: 0x008AAE00
		internal static SPModerationStatusType GetModerationStatus(SPListItem item)
		{
			SPModerationStatusType spmoderationStatusType = SPModerationStatusType.Draft;
			object value = item.GetValue(SPBuiltInFieldId._ModerationStatus, false);
			if (value != null)
			{
				string text = value.ToString();
				if (!string.IsNullOrEmpty(text))
				{
					spmoderationStatusType = (SPModerationStatusType)Enum.Parse(typeof(SPModerationStatusType), text, true);
				}
			}
			return spmoderationStatusType;
		}

		// Token: 0x06016B79 RID: 93049 RVA: 0x008ACC48 File Offset: 0x008AAE48
		internal static bool IsFormPage()
		{
			bool flag = PageStateUtilities.IsLayoutsUrl(SPAlternateUrl.ContextUri.AbsolutePath);
			SPContext spcontext = SPContext.Current;
			bool flag2 = spcontext.FormContext.FormMode != SPControlMode.Invalid && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ID"));
			return flag || flag2;
		}

		// Token: 0x06016B7A RID: 93050 RVA: 0x008ACC9E File Offset: 0x008AAE9E
		internal static bool IsLayoutsUrl(string url)
		{
			return PageStateUtilities.layoutsUrl.IsMatch(url);
		}

		// Token: 0x06016B7B RID: 93051 RVA: 0x008ACCAC File Offset: 0x008AAEAC
		internal static void CleanRedirect(string url, bool encodeUrl, bool endResponse)
		{
			if (url != null && url.Length > 0)
			{
				SPRedirectFlags spredirectFlags = SPRedirectFlags.Default;
				if (!endResponse)
				{
					spredirectFlags |= SPRedirectFlags.DoNotEndResponse;
				}
				if (!encodeUrl)
				{
					spredirectFlags |= SPRedirectFlags.DoNotEncodeUrl;
				}
				SPUtility.Redirect(PageStateUtilities.CleanDisplayModeUrl(url), spredirectFlags, HttpContext.Current);
				return;
			}
			ULS.SendTraceTag(1718235762U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "CleanRedirect request to a null/empty URL.");
		}

		// Token: 0x06016B7C RID: 93052 RVA: 0x008ACD00 File Offset: 0x008AAF00
		internal static string CleanDisplayModeUrl(string url)
		{
			string text = "DisplayMode";
			string text2 = "ToolPaneView";
			string text3 = "ControlMode";
			string[] array = url.Split(new char[] { '?' });
			string text4 = array[0];
			string text5 = string.Empty;
			if (array.Length > 1)
			{
				text5 = array[1];
			}
			string[] array2 = text5.Split(new char[] { '&' });
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text6 in array2)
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

		// Token: 0x06016B7D RID: 93053 RVA: 0x008ACE0C File Offset: 0x008AB00C
		internal static string AddQueryStringParameterToUrl(string url, string paramName, string paramValue)
		{
			string text = SPHttpUtility.UrlKeyValueEncode(paramName) + "=" + SPHttpUtility.UrlKeyValueEncode(paramValue);
			string[] array = url.Split(new char[] { '?' });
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
			string[] array2 = text3.Split(new char[] { '&' });
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text4 in array2)
			{
				if (!text4.StartsWith(paramName + "=", StringComparison.OrdinalIgnoreCase) && text4.Length != 0)
				{
					stringBuilder.Append(text4 + "&");
				}
			}
			stringBuilder.Append(text);
			return text2 + "?" + stringBuilder.ToString();
		}

		// Token: 0x06016B7E RID: 93054 RVA: 0x008ACF10 File Offset: 0x008AB110
		internal static void JsonizeHashtable(StringBuilder sb, Hashtable t)
		{
			sb.Append("{");
			foreach (object obj in t)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				sb.Append("'");
				sb.Append(SPHttpUtility.EcmaScriptStringLiteralEncode((string)dictionaryEntry.Key));
				sb.Append("':'");
				sb.Append(SPHttpUtility.EcmaScriptStringLiteralEncode((string)dictionaryEntry.Value));
				sb.Append("',");
			}
			if (t.Count > 0)
			{
				sb.Remove(sb.Length - 1, 1);
			}
			sb.Append("};");
		}

		// Token: 0x06016B7F RID: 93055 RVA: 0x008ACFE4 File Offset: 0x008AB1E4
		public static void CancelWorkflowAppropriately(SPWorkflow workflow, SPSite site)
		{
			bool flag = false;
			try
			{
				Guid guid = new Guid("B21BCC38-2C23-4b64-8E7D-C32C43AD42CF");
				SPWorkflowManager workflowManager = site.WorkflowManager;
				workflowManager.ModifyWorkflow(workflow, workflow.Modifications[guid], null);
				flag = true;
				ULS.SendTraceTag(947531888U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Simple cancellation on workflow: {0} for item: {1} ", new object[]
				{
					workflow.AssociationId.ToString(),
					workflow.ParentItem.Url
				});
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
				ULS.SendTraceTag(947531889U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPWorkflowManager.CancelWorkflow(), full cancellation on workflow: {0} for item: {1} ", new object[]
				{
					workflow.AssociationId.ToString(),
					workflow.ParentItem.Url
				});
			}
		}

		// Token: 0x06016B80 RID: 93056 RVA: 0x008AD0EC File Offset: 0x008AB2EC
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
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(PageStateUtilities.CleanDisplayModeUrl(SPAlternateUrl.ContextUri.PathAndQuery)));
			return stringBuilder.ToString();
		}

		// Token: 0x06016B81 RID: 93057 RVA: 0x008AD1C2 File Offset: 0x008AB3C2
		internal static bool CurrentUserHasApprovalTask(SPListItem listItem)
		{
			return PageStateUtilities.GetCurrentUserApprovalTask(listItem) != null;
		}

		// Token: 0x06016B82 RID: 93058 RVA: 0x008AD1D0 File Offset: 0x008AB3D0
		internal static SPWorkflowTask GetCurrentUserApprovalTask(SPListItem listItem)
		{
			SPWorkflowTask spworkflowTask = null;
			SPUser contextualUser = SPPageStateContext.ContextualUser;
			Guid defaultContentApprovalWorkflowId = listItem.ParentList.DefaultContentApprovalWorkflowId;
			if (contextualUser != null && defaultContentApprovalWorkflowId != Guid.Empty)
			{
				int id = contextualUser.ID;
				SPWorkflowCollection itemActiveWorkflows = SPGlobal.WorkflowManager.GetItemActiveWorkflows(listItem);
				foreach (object obj in itemActiveWorkflows)
				{
					SPWorkflow spworkflow = (SPWorkflow)obj;
					if (spworkflow.AssociationId == defaultContentApprovalWorkflowId)
					{
						foreach (object obj2 in spworkflow.Tasks)
						{
							SPWorkflowTask spworkflowTask2 = (SPWorkflowTask)obj2;
							if (PageStateUtilities.GetIsTaskAssignedToUserOrGroup(spworkflowTask2, id))
							{
								spworkflowTask = spworkflowTask2;
								break;
							}
						}
					}
				}
			}
			return spworkflowTask;
		}

		// Token: 0x06016B83 RID: 93059 RVA: 0x008AD2D0 File Offset: 0x008AB4D0
		internal static SPWorkflow GetRunningDefaultApprovalWorkflow(SPListItem listItem)
		{
			Guid defaultContentApprovalWorkflowId = listItem.ParentList.DefaultContentApprovalWorkflowId;
			if (defaultContentApprovalWorkflowId != Guid.Empty)
			{
				SPWorkflowCollection itemActiveWorkflows = SPGlobal.WorkflowManager.GetItemActiveWorkflows(listItem);
				foreach (object obj in itemActiveWorkflows)
				{
					SPWorkflow spworkflow = (SPWorkflow)obj;
					if (spworkflow.AssociationId == defaultContentApprovalWorkflowId)
					{
						return spworkflow;
					}
				}
			}
			return null;
		}

		// Token: 0x06016B84 RID: 93060 RVA: 0x008AD360 File Offset: 0x008AB560
		private static bool GetIsTaskAssignedToUserOrGroup(SPWorkflowTask task, int userId)
		{
			SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue(task[SPBuiltInFieldId.AssignedTo].ToString());
			int lookupId = spfieldLookupValue.LookupId;
			return lookupId == userId || SPPageStateContext.ContextualWeb.IsCurrentUserMemberOfGroup(lookupId);
		}

		// Token: 0x06016B85 RID: 93061 RVA: 0x008AD3A4 File Offset: 0x008AB5A4
		internal static string SetFormFieldInJavascript(string formName, string fieldName, string encodedJavascriptValue)
		{
			return string.Format(CultureInfo.InvariantCulture, "if (document.forms['{0}']['{1}'] != null) document.forms['{0}']['{1}'].value = {2};", new object[]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(formName),
				fieldName,
				encodedJavascriptValue
			});
		}

		// Token: 0x0400E864 RID: 59492
		internal const string PagePreviewQueryStringParameter = "PagePreview";

		// Token: 0x0400E865 RID: 59493
		internal const string DisplayModeKey = "DisplayMode";

		// Token: 0x0400E866 RID: 59494
		internal const string ControlModeKey = "ControlMode";

		// Token: 0x0400E867 RID: 59495
		internal const string ToolPaneViewKey = "ToolPaneView";

		// Token: 0x0400E868 RID: 59496
		private static readonly Regex layoutsUrl = new Regex("(^|/)(_layouts|_admin)/", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);
	}
}
