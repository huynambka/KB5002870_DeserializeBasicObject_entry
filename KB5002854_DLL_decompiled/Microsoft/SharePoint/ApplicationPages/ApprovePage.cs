using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.ApplicationPages;

public class ApprovePage : WebAdminPageBase
{
	private class ItemGroupModerationStatusSummary
	{
		public bool HasDraftItems;

		public bool HasRejectedItems;

		public bool HasApprovedItems;

		public bool HasPendingItems;

		public bool AllCommentsIdentical = true;

		public string CommonComment;

		private bool[] Statuses => new bool[4] { HasApprovedItems, HasRejectedItems, HasPendingItems, HasDraftItems };

		public bool AllStatusesIdentical()
		{
			return Statuses.Select((bool b) => b ? 1 : 0).Sum() <= 1;
		}

		public SPModerationStatusType GetCommonStatus()
		{
			int num = Array.IndexOf(Statuses, value: true);
			if (num >= 0)
			{
				return (SPModerationStatusType)num;
			}
			return (SPModerationStatusType)(-1);
		}

		public bool AllItemsHaveStatus(SPModerationStatusType moderationStatusType)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if (AllStatusesIdentical())
			{
				return GetCommonStatus() == moderationStatusType;
			}
			return false;
		}
	}

	[Serializable]
	private class ApprovePageResult
	{
		public string Comment;

		public int ModerationStatus;

		public ApprovePageResult(string comment, int moderationStatus)
		{
			Comment = comment;
			ModerationStatus = moderationStatus;
		}

		public string ToJson()
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(GetType());
			using MemoryStream memoryStream = new MemoryStream();
			dataContractJsonSerializer.WriteObject(memoryStream, this);
			return Encoding.UTF8.GetString(memoryStream.ToArray());
		}
	}

	private const string LOG_PREFIX = "ApprovePage:";

	private const string ARGUMENT_POSTBACK_SCRIPT = "\r\n        function PostBackDialogArguments() {{\r\n           // Here comes the postback code\r\n            {0}; \r\n        }} \r\n";

	protected Label LabelPageTitle;

	protected TextBox Comments;

	protected RadioButtonList RadioBtnApprovalStatus;

	protected Button BtnSubmit;

	protected InputFormSection approveDescription;

	protected HiddenField HiddenFieldItemIDs;

	protected InputFormSection approveComment;

	protected new string KEY_CancelSource = "Source";

	private readonly List<SPListItem> m_moderatedItems = new List<SPListItem>();

	private Guid m_defautlWorkflowid;

	private bool m_isBulkModeration;

	private static readonly Guid s_BulkModerationInFoldersKillSwitch = new Guid("C3DD9714-B881-4BCB-8E4E-F4755A038F2F");

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)20;

	private string Caption_ApprovalStatusDescription
	{
		get
		{
			if (m_defautlWorkflowid != Guid.Empty)
			{
				return Caption_CancelWorkflowAlert;
			}
			if (!m_isBulkModeration)
			{
				return ((UnsecuredLayoutsPageBase)this).GetResourceString("approve_approvalstatusdesc", new object[0]);
			}
			return ((UnsecuredLayoutsPageBase)this).GetResourceString("approve_approvalstatusdesc_mult", new object[0]);
		}
	}

	private string Caption_ApprovalStatusComment
	{
		get
		{
			if (!m_isBulkModeration)
			{
				return ((UnsecuredLayoutsPageBase)this).GetResourceString("approve_commentsdesc", new object[0]);
			}
			return ((UnsecuredLayoutsPageBase)this).GetResourceString("approve_commentsdesc_mult", new object[0]);
		}
	}

	private string Caption_ApprovedButton
	{
		get
		{
			if (!m_isBulkModeration)
			{
				return ((UnsecuredLayoutsPageBase)this).GetResourceString("approve_approved", new object[0]);
			}
			return ((UnsecuredLayoutsPageBase)this).GetResourceString("approve_approved_mult", new object[0]);
		}
	}

	private string Caption_RejectedButton
	{
		get
		{
			if (!m_isBulkModeration)
			{
				return ((UnsecuredLayoutsPageBase)this).GetResourceString("approve_rejected", new object[0]);
			}
			return ((UnsecuredLayoutsPageBase)this).GetResourceString("approve_rejected_mult", new object[0]);
		}
	}

	private string Caption_PendingButton
	{
		get
		{
			if (!m_isBulkModeration)
			{
				return ((UnsecuredLayoutsPageBase)this).GetResourceString("approve_pending", new object[0]);
			}
			return ((UnsecuredLayoutsPageBase)this).GetResourceString("approve_pending_mult", new object[0]);
		}
	}

	private string Caption_DraftButton
	{
		get
		{
			if (!m_isBulkModeration)
			{
				return ((UnsecuredLayoutsPageBase)this).GetResourceString("approve_draft", new object[0]);
			}
			return ((UnsecuredLayoutsPageBase)this).GetResourceString("approve_draft_mult", new object[0]);
		}
	}

	private string Caption_CancelWorkflowAlert
	{
		get
		{
			if (!m_isBulkModeration)
			{
				return ((UnsecuredLayoutsPageBase)this).GetResourceString("approve_CancleWorkflow_alert", new object[0]);
			}
			return ((UnsecuredLayoutsPageBase)this).GetResourceString("approve_CancleWorkflow_alert_mult", new object[0]);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!SPRequestParameterUtility.HasParameter(((Page)(object)this).Request, "List"))
		{
			throw new ArgumentException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "List" }));
		}
		m_isBulkModeration = SPRequestParameterUtility.HasParameter(((Page)(object)this).Request, "IsBulk");
		if (!SPRequestParameterUtility.HasParameter(((Page)(object)this).Request, "ID") && !m_isBulkModeration)
		{
			throw new ArgumentException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "ID or IsBulk" }));
		}
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPList val = contextWeb.Lists[SPRequestParameterUtility.GetValue<Guid>(((Page)(object)this).Request, "List", (SPRequestParameterSource)2)];
		if (!val.EnableModeration)
		{
			throw new InvalidOperationException();
		}
		m_defautlWorkflowid = val.DefaultContentApprovalWorkflowId;
		bool flag = !SPKillSwitch.IsActivated(s_BulkModerationInFoldersKillSwitch, "7/10/2017", "Check permissions on folder for bulk approval");
		SPSecurableObject val2 = (SPSecurableObject)(object)(flag ? val : null);
		if (!m_isBulkModeration)
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "ID", (SPRequestParameterSource)2);
			AddModeratedItem(value, val);
		}
		else if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			InitiateOrHandlePostback(val);
			if (flag)
			{
				string value2 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "RootFolder");
				SPFolder val3 = null;
				if (!string.IsNullOrEmpty(value2))
				{
					val3 = contextWeb.GetFolder(value2);
				}
				if (val3 != null && val3.Exists)
				{
					val2 = (SPSecurableObject)(object)val3.Item;
				}
				if (!((Page)(object)this).IsPostBack)
				{
					((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)val2;
					return;
				}
			}
			else if (!((Page)(object)this).IsPostBack)
			{
				((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)val;
				return;
			}
		}
		approveDescription.Description = Caption_ApprovalStatusDescription;
		if (approveComment != null)
		{
			approveComment.Description = Caption_ApprovalStatusComment;
		}
		BtnSubmit.OnClientClick = BuildSubmitButtonClientClickCode();
		if (flag)
		{
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(m_isBulkModeration ? ((object)val2) : ((object)m_moderatedItems[0]));
		}
		else
		{
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(m_isBulkModeration ? ((object)val) : ((object)m_moderatedItems[0]));
		}
		ItemGroupModerationStatusSummary itemGroupModerationStatusSummary = ComputeModerationStatusSummary();
		BuildRadioButtons(val, itemGroupModerationStatusSummary);
		string text = ((Page)(object)this).Request.Params["__EVENTTARGET"];
		if (!((Page)(object)this).IsPostBack || (!string.IsNullOrEmpty(text) && HiddenFieldItemIDs == ((Control)(object)this).Page.FindControl(text)))
		{
			InitializeControls(itemGroupModerationStatusSummary, val);
		}
	}

	private void InitiateOrHandlePostback(SPList list)
	{
		if (!((Page)(object)this).IsPostBack)
		{
			string key = "Approve_DoPostBack";
			if (!((Control)(object)this).Page.ClientScript.IsClientScriptBlockRegistered(((object)this).GetType(), key))
			{
				string postBackEventReference = ((Control)(object)this).Page.ClientScript.GetPostBackEventReference(HiddenFieldItemIDs, "");
				string script = string.Format(CultureInfo.InvariantCulture, "\r\n        function PostBackDialogArguments() {{\r\n           // Here comes the postback code\r\n            {0}; \r\n        }} \r\n", new object[1] { postBackEventReference });
				((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), key, script, addScriptTags: true);
			}
			return;
		}
		string value = HiddenFieldItemIDs.Value;
		string[] array = value.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string sItemID in array)
		{
			AddModeratedItem(sItemID, list);
		}
		string key2 = "Approve_MakeVisible";
		if (!((Control)(object)this).Page.ClientScript.IsClientScriptBlockRegistered(((object)this).GetType(), key2))
		{
			((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), key2, "_makeVisibleOnLoad = true;", addScriptTags: true);
		}
	}

	private void BuildRadioButtons(SPList list, ItemGroupModerationStatusSummary itemGroupModerationStatusSummary)
	{
		if (!itemGroupModerationStatusSummary.AllItemsHaveStatus((SPModerationStatusType)3) || !list.EnableMinorVersions)
		{
			RadioBtnApprovalStatus.Items.Add(new ListItem(Caption_ApprovedButton, "0"));
			RadioBtnApprovalStatus.Items.Add(new ListItem(Caption_RejectedButton, "1"));
		}
		if (itemGroupModerationStatusSummary.HasDraftItems)
		{
			RadioBtnApprovalStatus.Items.Add(new ListItem(Caption_DraftButton, "3"));
		}
		RadioBtnApprovalStatus.Items.Add(new ListItem(Caption_PendingButton, "2"));
	}

	private void InitializeControls(ItemGroupModerationStatusSummary itemGroupModerationStatusSummary, SPList list)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected I4, but got Unknown
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			LabelPageTitle.Text = SPHttpUtility.HtmlEncode(list.Title + ": " + ((m_moderatedItems.Count == 1) ? m_moderatedItems[0].DisplayName : ((UnsecuredLayoutsPageBase)this).GetResourceString("approve_pagetitle_mult", new object[1] { m_moderatedItems.Count })));
		}
		if (!itemGroupModerationStatusSummary.AllStatusesIdentical())
		{
			DisplayWarning(((UnsecuredLayoutsPageBase)this).GetResourceString("approve_mixedstatus", new object[0]));
		}
		else
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "action");
			RadioBtnApprovalStatus.SelectedValue = ((!string.IsNullOrEmpty(value)) ? value : Convert.ToString((int)itemGroupModerationStatusSummary.GetCommonStatus(), CultureInfo.InvariantCulture));
		}
		if (itemGroupModerationStatusSummary.AllCommentsIdentical)
		{
			Comments.Text = itemGroupModerationStatusSummary.CommonComment;
		}
		else
		{
			DisplayWarning(((UnsecuredLayoutsPageBase)this).GetResourceString("approve_mixedcomments", new object[0]));
		}
	}

	private void DisplayWarning(string htmlMessage)
	{
		bool flag = SPUtility.ContextCompatibilityLevel >= 15;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("removeAllStatus(false);");
		if (flag)
		{
			stringBuilder.Append("ExecuteOrDelayUntilScriptLoaded(function() {");
		}
		stringBuilder.AppendFormat("var statusId = addStatus('{0}', '{1}', false);", "", SPHttpUtility.EcmaScriptStringLiteralEncode(htmlMessage));
		stringBuilder.Append("setStatusPriColor(statusId, 'yellow');");
		if (flag)
		{
			stringBuilder.Append("}, 'strings.js');");
		}
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(SPPageStatusSetter), "pageStatus" + Guid.NewGuid(), stringBuilder.ToString());
	}

	private string BuildSubmitButtonClientClickCode()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		if (m_defautlWorkflowid != Guid.Empty)
		{
			stringBuilder.Append("if ( !confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(Caption_CancelWorkflowAlert) + "') )  return false;");
		}
		stringBuilder.Append(GetDisableElementCode(BtnSubmit.ClientID));
		if (SPContext.Current.Site.CompatibilityLevel >= 15)
		{
			stringBuilder.Append(GetDisableElementCode("btnCancel"));
		}
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}

	private string GetDisableElementCode(string clientID)
	{
		return string.Format(CultureInfo.InvariantCulture, "document.getElementById('{0}').disabled = true;", new object[1] { clientID });
	}

	private void AddModeratedItem(string sItemID, SPList list)
	{
		SPListItem itemById = list.GetItemById(int.Parse(sItemID, CultureInfo.InvariantCulture));
		m_moderatedItems.Add(itemById);
	}

	private ItemGroupModerationStatusSummary ComputeModerationStatusSummary()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Invalid comparison between Unknown and I4
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Invalid comparison between Unknown and I4
		ItemGroupModerationStatusSummary itemGroupModerationStatusSummary = new ItemGroupModerationStatusSummary();
		bool flag = true;
		foreach (SPListItem moderatedItem in m_moderatedItems)
		{
			SPModerationInformation moderationInformation = moderatedItem.ModerationInformation;
			if (flag)
			{
				itemGroupModerationStatusSummary.CommonComment = moderationInformation.Comment;
			}
			else if (itemGroupModerationStatusSummary.CommonComment != moderationInformation.Comment)
			{
				itemGroupModerationStatusSummary.AllCommentsIdentical = false;
			}
			flag = false;
			itemGroupModerationStatusSummary.HasApprovedItems |= (int)moderationInformation.Status == 0;
			itemGroupModerationStatusSummary.HasDraftItems |= (int)moderationInformation.Status == 3;
			itemGroupModerationStatusSummary.HasRejectedItems |= (int)moderationInformation.Status == 1;
			itemGroupModerationStatusSummary.HasPendingItems |= (int)moderationInformation.Status == 2;
		}
		return itemGroupModerationStatusSummary;
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		int num = int.Parse(RadioBtnApprovalStatus.SelectedValue);
		SPModerationStatusType spModerationStatus = (SPModerationStatusType)num;
		foreach (SPListItem moderatedItem in m_moderatedItems)
		{
			ModerateItem(moderatedItem, spModerationStatus, Comments.Text, !m_isBulkModeration);
		}
		ClosePage(new ApprovePageResult(Comments.Text, num));
	}

	private void ClosePage(ApprovePageResult pageResult)
	{
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			((Control)(object)this).Context.Response.Write(string.Format(CultureInfo.InvariantCulture, "<script type='text/javascript'>window.frameElement.commitPopup(\"{0}\");</script>", new object[1] { (pageResult == null) ? string.Empty : SPHttpUtility.EcmaScriptStringLiteralEncode(pageResult.ToJson()) }));
			((Control)(object)this).Context.Response.Flush();
		}
		else
		{
			SPUtility.Redirect("settings.aspx", (SPRedirectFlags)21, ((Control)(object)this).Context);
		}
	}

	private void ModerateItem(SPListItem moderatedItem, SPModerationStatusType spModerationStatus, string comment, bool changeApprovalStatus)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (m_defautlWorkflowid != Guid.Empty && moderatedItem.DoesUserHavePermissionsForUI(((LayoutsPageBase)this).RightsRequired))
		{
			Guid siteId = moderatedItem.ParentList.ParentWeb.Site.ID;
			Guid webId = moderatedItem.ParentList.ParentWeb.ID;
			Guid listId = moderatedItem.ParentList.ID;
			int itemId = ((SPItem)moderatedItem).ID;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005c: Expected O, but got Unknown
				SPSite val = new SPSite(siteId);
				try
				{
					SPWeb val2 = val.OpenWeb(webId);
					try
					{
						val2.AllowUnsafeUpdates = true;
						SPListItem itemById = val2.Lists[listId].GetItemById(itemId);
						SPWorkflowCollection workflows = itemById.Workflows;
						foreach (SPWorkflow item in (SPBaseCollection)workflows)
						{
							SPWorkflow val3 = item;
							if (val3.ParentAssociation.Id == m_defautlWorkflowid)
							{
								SPWorkflowManager.CancelWorkflow(val3);
							}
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
			});
		}
		if (changeApprovalStatus)
		{
			moderatedItem.ModerationInformation.Status = spModerationStatus;
			moderatedItem.ModerationInformation.Comment = comment;
			if (moderatedItem.ContentType != null)
			{
				moderatedItem.SetExtraInfo("ContentTypeId", ((object)moderatedItem.ContentType.Id/*cast due to .constrained prefix*/).ToString(), "");
			}
			((SPItem)moderatedItem).Update();
		}
	}
}
