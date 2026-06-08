using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.SearchAndProcess;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;
using Microsoft.SharePoint.WorkflowUtil;

namespace Microsoft.Office.Workflow;

[Guid("609a42eb-6701-46b4-a68a-6c6bf0e99745")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class BulkWorkflowWIJD : SPWorkItemJobDefinition
{
	internal const string JobName = "BulkWorkflow";

	private SearchAndProcessWIJD.SearchAndProcessWorkItemCoreState m_timerJobState;

	public override bool EnableBackup => true;

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.BulkWorkflowWIJD_Title);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.BulkWorkflowWIJD_Description);

	public static Guid BulkWorkflowWIType => new Guid("0bc7de05-bb37-4748-bae6-cde15b674fc1");

	public static string BulkWorkflowJobName => "BulkWorkflow";

	public static string BulkWorkflowTitle => Utility.GetResourceString(PolicyResourceManager.Ids.BulkWorkflowWIJD_Title);

	public BulkWorkflowWIJD()
	{
	}

	public BulkWorkflowWIJD(SPWebApplication webApplication)
		: base(BulkWorkflowJobName, webApplication)
	{
	}

	public override Guid WorkItemType()
	{
		return BulkWorkflowWIType;
	}

	public override void Execute(SPJobState jobState)
	{
		DateTime now = DateTime.Now;
		ULS.SendTraceTag(1634693988u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "'Bulk Workflow' Timer Job has started", null);
		m_timerJobState = new SearchAndProcessWIJD.SearchAndProcessWorkItemCoreState();
		try
		{
			((SPWorkItemJobDefinition)this).Execute(jobState);
		}
		finally
		{
			m_timerJobState.Dispose();
			m_timerJobState = null;
		}
		DateTime now2 = DateTime.Now;
		ULS.SendTraceTag(1634693989u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "'Bulk Workflow' Timer Job has finished.\nTime Spent: {0}", now2.Subtract(now).ToString());
	}

	protected override bool ProcessWorkItem(SPContentDatabase db, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		TimerJobUtility timerJobUtility = new TimerJobUtility("'Bulk Workflow' Timer Job", jobState);
		return timerJobUtility.ProcessWorkItem(workItems, workItem, m_timerJobState, delegate(SPWorkItem wi, WorkItemTimerJobState timerJobState)
		{
			CultureUtility.RunWithWebCulture(timerJobState.Web, delegate
			{
				ProcessWorkItemCore(wi, (SearchAndProcessWIJD.SearchAndProcessWorkItemCoreState)timerJobState);
			});
		});
	}

	private static void ProcessWorkItemCore(SPWorkItem wi, SearchAndProcessWIJD.SearchAndProcessWorkItemCoreState timerJobState)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected O, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected O, but got Unknown
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected O, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected O, but got Unknown
		try
		{
			BulkWorkflowWorkItem bulkWorkflowWorkItem = BulkWorkflowWorkItem.Deserialize(wi.TextPayload);
			SPUser user = timerJobState.User;
			string email = user.Email;
			string emailStyles = timerJobState.EmailStyles;
			SPSite val = new SPSite(wi.SiteId, user.UserToken);
			try
			{
				SPWeb val2 = val.OpenWeb(wi.WebId);
				try
				{
					SPWorkflowTemplate val3 = val2.WorkflowTemplates[bulkWorkflowWorkItem.WorkflowTemplateId];
					string strTaskFormName = (string)val3["Task" + bulkWorkflowWorkItem.TaskType.ToString(CultureInfo.InvariantCulture) + "_BulkActionableFormName"];
					string name = val3.Name;
					SPWorkflowAssociation val4 = null;
					Guid empty = Guid.Empty;
					SPWorkflow val5 = null;
					int num = 0;
					Hashtable hashtable = new Hashtable();
					Guid empty2 = Guid.Empty;
					StringBuilder stringBuilder = null;
					StringBuilder stringBuilder2 = null;
					int num2 = 0;
					int num3 = 0;
					SPListItemCollectionPosition pos = null;
					do
					{
						ArrayList filtersList = new ArrayList();
						SPListItemCollection listItems = BulkWrkTaskUtil.GetListItems(bulkWorkflowWorkItem.GetQueryString(), val2, ref pos, ref filtersList, wi.Created);
						if (stringBuilder == null)
						{
							stringBuilder = EmailBodyHeaderStart(emailStyles, val2, filtersList, strTaskFormName, name, bulkWorkflowWorkItem, wi.Created);
						}
						foreach (SPListItem item in (SPBaseCollection)listItems)
						{
							SPListItem val6 = item;
							empty = new Guid((string)((SPItem)val6)["WorkflowInstanceID"]);
							num = (int)((SPItem)val6)["TaskType"];
							val5 = new SPWorkflow(val2, empty);
							empty2 = val5.AssociationId;
							if (!hashtable.Contains(empty2))
							{
								val4 = val5.ParentAssociation;
								hashtable[empty2] = val4;
							}
							else
							{
								val4 = (SPWorkflowAssociation)hashtable[empty2];
							}
							if (!(val4.BaseId == bulkWorkflowWorkItem.WorkflowTemplateId) || num != bulkWorkflowWorkItem.TaskType)
							{
								continue;
							}
							num2++;
							string text = (string)val6[SPBuiltInFieldId.WorkflowLink];
							SPFieldUrlValue val7 = new SPFieldUrlValue(text);
							string description = val7.Description;
							string url = val7.Url;
							string strItem = "<A HREF='" + url + "'>" + description + "</A>";
							bool flag = false;
							string text2 = string.Empty;
							Hashtable hashtable2 = XmlUtil.XmlToHashtable(bulkWorkflowWorkItem.FormData);
							FormUtil.ConvertToWSSTypes(val6, hashtable2);
							try
							{
								flag = SPWorkflowTask.AlterTask(val6, hashtable2, true);
							}
							catch (Exception ex)
							{
								flag = false;
								text2 = ex.Message;
							}
							if (!flag)
							{
								num3++;
								if (num3 == 1)
								{
									stringBuilder2 = EmailBodyTableStart();
								}
								if (string.IsNullOrEmpty(text2))
								{
									text2 = Utility.GetResourceString(PolicyResourceManager.Ids.BulkWorkflowWIJD_TaskFailure);
								}
								EmailBodyTableAddRow(stringBuilder2, strItem, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_Error), text2, num2 % 2);
							}
						}
					}
					while (pos != null);
					if (num2 == 0)
					{
						EmailBodyShortFinish(stringBuilder, val2, num2, num3, Utility.GetResourceString(PolicyResourceManager.Ids.BulkWorkflowWIJd_NoBulkActionableTasks));
						Utility.EmailBodyClose(stringBuilder, val2);
						Utility.SendEmail(val.WebApplication, bulkWorkflowWorkItem.UsersToNotify, email, Utility.GetResourceString(PolicyResourceManager.Ids.BulkWorkflowWIJd_EmailNotification), stringBuilder.ToString(), bIsBodyHtml: true);
					}
					else if (num3 == 0)
					{
						string strMessage = ((num2 == 1) ? Utility.GetResourceString(PolicyResourceManager.Ids.BulkWorkflowWIJD_SuccessfulCompletionSingular) : string.Format(CultureInfo.InvariantCulture, Utility.GetResourceString(PolicyResourceManager.Ids.BulkWorkflowWIJD_SuccessfulCompletionPlural), new object[1] { num2 }));
						EmailBodyShortFinish(stringBuilder, val2, num2, num3, strMessage);
						Utility.EmailBodyClose(stringBuilder, val2);
						Utility.SendEmail(val.WebApplication, bulkWorkflowWorkItem.UsersToNotify, email, Utility.GetResourceString(PolicyResourceManager.Ids.BulkWorkflowWIJd_EmailNotification), stringBuilder.ToString(), bIsBodyHtml: true);
					}
					else
					{
						EmailBodyHeaderFinish(stringBuilder, num2, num3, val2);
						stringBuilder.Append(stringBuilder2.ToString());
						Utility.EmailBodyFrameEnd(stringBuilder);
						Utility.EmailBodyClose(stringBuilder, val2);
						Utility.SendEmail(val.WebApplication, bulkWorkflowWorkItem.UsersToNotify, email, Utility.GetResourceString(PolicyResourceManager.Ids.BulkWorkflowWIJd_EmailNotification), stringBuilder.ToString(), bIsBodyHtml: true);
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex2)
		{
			ULSEvent.eventExceptionInWorkflowBulkTaskCompletion.Send(ex2.Message, ex2.StackTrace);
		}
	}

	private static StringBuilder EmailBodyHeaderStart(string strStyles, SPWeb web, ArrayList filtersList, string strTaskFormName, string strTemplateName, BulkWorkflowWorkItem bwwi, DateTime workItemCreated)
	{
		StringBuilder stringBuilder = Utility.EmailBodyStart(strStyles, web);
		Utility.AddEmailTitle(stringBuilder, Utility.GetResourceString(PolicyResourceManager.Ids.BulkWorkflowWIJD_Title));
		Utility.EmailBodyFrameStart(stringBuilder);
		Utility.EmailBodyHeaderFrameStart(stringBuilder);
		Utility.EmailBodyHeaderAddField(stringBuilder, Utility.GetResourceString(PolicyResourceManager.Ids.BulkWorkflowWIJd_WFTemplateName), SPHttpUtility.HtmlEncode(strTemplateName));
		Utility.EmailBodyHeaderAddField(stringBuilder, Utility.GetResourceString(PolicyResourceManager.Ids.BulkWorkflowWIJd_TaskName), SPHttpUtility.HtmlEncode(strTaskFormName));
		string uriString = bwwi.GetQueryString()["Source"];
		Uri uri = new Uri(uriString);
		Utility.EmailBodyHeaderAddField(stringBuilder, Utility.GetResourceString(PolicyResourceManager.Ids.BulkWorkflowWIJd_TaskListName), "<A HREF='" + uri.GetLeftPart(UriPartial.Path) + "'>" + uri.GetLeftPart(UriPartial.Path) + "</A>");
		for (int i = 0; i < filtersList.Count; i++)
		{
			FilterField filterField = (FilterField)filtersList[i];
			Utility.EmailBodyHeaderAddField(stringBuilder, Utility.GetResourceString(PolicyResourceManager.Ids.BulkWorkflowWIJd_FilterField), SPHttpUtility.HtmlEncode(filterField.DisplayName));
			Utility.EmailBodyHeaderAddField(stringBuilder, Utility.GetResourceString(PolicyResourceManager.Ids.BulkWorkflowWIJd_FilterValue), SPHttpUtility.HtmlEncode(filterField.Value));
		}
		Utility.EmailBodyHeaderAddField(stringBuilder, Utility.GetResourceString(PolicyResourceManager.Ids.BulkWorkflowWIJd_ProcessedBefore), web.RegionalSettings.TimeZone.UTCToLocalTime(workItemCreated).ToString());
		Utility.EmailBodyHeaderAddField(stringBuilder, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_StartedAt), web.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow).ToString());
		return stringBuilder;
	}

	private static void EmailBodyHeaderFinish(StringBuilder sbEmailBody, int cItemsProcessed, int cItemsFailed, SPWeb web)
	{
		Utility.EmailBodyHeaderAddField(sbEmailBody, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_CompletedAt), web.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow).ToString());
		Utility.EmailBodyHeaderAddField(sbEmailBody, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_ItemsProcessed), cItemsProcessed.ToString(CultureInfo.CurrentCulture));
		Utility.EmailBodyHeaderAddField(sbEmailBody, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_ItemsFailed), cItemsFailed.ToString(CultureInfo.CurrentCulture));
		Utility.EmailBodyHeaderFrameEnd(sbEmailBody);
	}

	private static void EmailBodyShortFinish(StringBuilder sbEmailBody, SPWeb web, int cProcessed, int cFailed, string strMessage)
	{
		EmailBodyHeaderFinish(sbEmailBody, cProcessed, cFailed, web);
		Utility.EmailBodyErrorMsg(sbEmailBody, strMessage);
		Utility.EmailBodyFrameEnd(sbEmailBody);
	}

	private static StringBuilder EmailBodyTableStart()
	{
		StringBuilder stringBuilder = new StringBuilder();
		EmailBodyTableAddRow(stringBuilder, Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_Items), Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_Result), Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_Message), 2);
		return stringBuilder;
	}

	private static void EmailBodyTableAddRow(StringBuilder sbEmailBodyTable, string strItem, string strResult, string strMessage, int styleID)
	{
		string text;
		string text2;
		switch (styleID)
		{
		case 0:
			text = "vb";
			text2 = "digestlabel";
			break;
		case 1:
			text = "altvb";
			text2 = "altdigestlabel";
			break;
		case 2:
			text = "vh";
			text2 = "vh";
			break;
		default:
			text = "vh";
			text2 = "vh";
			break;
		}
		Utility.EmailBodyTableRowStart(sbEmailBodyTable);
		Utility.EmailBodyTableAddCol(sbEmailBodyTable, "class=noheight", "&nbsp;");
		Utility.EmailBodyTableAddCol(sbEmailBodyTable, "class=" + text2 + " colSpan=2", strItem);
		Utility.EmailBodyTableAddCol(sbEmailBodyTable, "class=" + text, strResult);
		Utility.EmailBodyTableAddCol(sbEmailBodyTable, "class=" + text, strMessage);
		Utility.EmailBodyTableAddCol(sbEmailBodyTable, "class=noheight", "&nbsp;");
		Utility.EmailBodyTableRowEnd(sbEmailBodyTable);
	}
}
