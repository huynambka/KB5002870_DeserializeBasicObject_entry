using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.EmailIntegration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DMSCmdPage : OperationsPage
{
	private const string CMD_QUERYPARAMETER = "Cmd";

	private const string LISTITEMID_QUERYPARAMETER = "ID";

	private const string VIEWTYPE_QUERPARAMETER = "View";

	private const string DELETE_CMD = "Delete";

	private const string MODERATE_CMD = "Moderate";

	private const int MAX_VIEW_ID = 3;

	private int ListItemID = -1;

	private string QueryCmd;

	private int ViewID = -1;

	private string ViewUrl;

	protected InputFormRadioButton rbtnApprove;

	protected InputFormRadioButton rbtnReject;

	protected InputFormSection DeleteSec;

	protected InputFormSection ApproveRejectSec;

	protected InputFormSection CommentsSec;

	protected ButtonSection ButtonSec;

	protected InputFormTextBox txtComment;

	protected Label LabelErrorMessage;

	private int ItemID
	{
		get
		{
			if (ListItemID < 0)
			{
				try
				{
					int? value = SPRequestParameterUtility.GetValue<int?>(base.Request, "ID", (SPRequestParameterSource)0, 0, (IFormatProvider)NumberFormatInfo.CurrentInfo);
					if (value.HasValue)
					{
						ListItemID = value.Value;
					}
				}
				catch (FormatException)
				{
					ListItemID = -1;
				}
			}
			return ListItemID;
		}
	}

	private int RedirectViewID
	{
		get
		{
			if (ViewID < 0)
			{
				try
				{
					int? value = SPRequestParameterUtility.GetValue<int?>(base.Request, "View", (SPRequestParameterSource)0, 0, (IFormatProvider)NumberFormatInfo.CurrentInfo);
					if (value.HasValue)
					{
						ViewID = value.Value;
						if (ViewID < 0 || ViewID > 3)
						{
							ViewID = -1;
						}
					}
				}
				catch (FormatException)
				{
					ViewID = -1;
				}
			}
			return ViewID;
		}
	}

	private string RedirectUrl
	{
		get
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			if (ViewUrl == null)
			{
				SPEWSApprovalManager val = new SPEWSApprovalManager();
				string text = null;
				text = ((RedirectViewID < 0) ? val.ApprovalList.DefaultViewUrl : val.ApprovalList.Views[RedirectViewID].ServerRelativeUrl);
				SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
				ViewUrl = contextSite.MakeFullUrl(text);
			}
			return ViewUrl;
		}
	}

	private string Cmd
	{
		get
		{
			if (string.IsNullOrEmpty(QueryCmd))
			{
				QueryCmd = SPRequestParameterUtility.GetValue<string>(base.Request, "Cmd");
			}
			return QueryCmd;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Page.IsPostBack)
		{
			return;
		}
		((Control)(object)DeleteSec).Visible = false;
		((Control)(object)ApproveRejectSec).Visible = false;
		((Control)(object)ButtonSec).Visible = false;
		((Control)(object)CommentsSec).Visible = false;
		if (string.IsNullOrEmpty(Cmd))
		{
			LabelErrorMessage.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("DMSCmd_InvalidCmd_Error", new object[0]));
			return;
		}
		if (string.Compare(Cmd, "Delete", StringComparison.OrdinalIgnoreCase) == 0)
		{
			((Control)(object)DeleteSec).Visible = true;
			((Control)(object)ButtonSec).Visible = true;
		}
		else
		{
			if (string.Compare(Cmd, "Moderate", StringComparison.OrdinalIgnoreCase) != 0)
			{
				LabelErrorMessage.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("DMSCmd_InvalidCmd_Error", new object[0]));
				return;
			}
			((Control)(object)ApproveRejectSec).Visible = true;
			((Control)(object)CommentsSec).Visible = true;
			((Control)(object)ButtonSec).Visible = true;
			((CheckBox)(object)rbtnApprove).Checked = true;
		}
		if (ItemID < 0)
		{
			LabelErrorMessage.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("DMSCmd_InvalidListItemID_Error", new object[0]));
		}
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Invalid comparison between Unknown and I4
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Expected O, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Invalid comparison between Unknown and I4
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		if (!Page.IsValid)
		{
			return;
		}
		if (ItemID < 0)
		{
			LabelErrorMessage.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("DMSCmd_InvalidListItemID_Error", new object[0]));
			return;
		}
		if (string.IsNullOrEmpty(Cmd))
		{
			LabelErrorMessage.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("DMSCmd_InvalidCmd_Error", new object[0]));
			return;
		}
		if (string.Compare(Cmd, "Delete", StringComparison.OrdinalIgnoreCase) == 0)
		{
			SPEWSApprovalManager val = new SPEWSApprovalManager();
			RequestStatus val2 = val.AdminForceDelete(ItemID);
			if ((int)val2 == 10)
			{
				LabelErrorMessage.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("DMSCmd_DeleteFail_Error", new object[0]));
				return;
			}
		}
		else
		{
			if (string.Compare(Cmd, "Moderate", StringComparison.OrdinalIgnoreCase) != 0)
			{
				LabelErrorMessage.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("DMSCmd_InvalidCmd_Error", new object[0]));
				return;
			}
			if (((CheckBox)(object)rbtnApprove).Checked)
			{
				SPEWSApprovalManager val3 = new SPEWSApprovalManager();
				try
				{
					RequestStatus val4 = val3.ExecuteJobInAD(ItemID);
					if ((int)val4 == 3)
					{
						LabelErrorMessage.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("DMSCmd_DuplicateAlias_Error", new object[0]));
						return;
					}
					if ((int)val4 != 0)
					{
						LabelErrorMessage.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("DMSCmd_ApproveFail_Error", new object[0]));
						return;
					}
				}
				catch (ArgumentException ex)
				{
					SPEWSUtil.LogException("DMSCMD::btnOk_Click", (Exception)ex);
					LabelErrorMessage.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("DMSCmd_InvalidListItemID_Error", new object[0]));
					return;
				}
			}
			else if (((CheckBox)(object)rbtnReject).Checked)
			{
				SPEWSApprovalManager val5 = new SPEWSApprovalManager();
				try
				{
					SPListItem itemById = val5.ApprovalList.GetItemById(ItemID);
					((SPItem)itemById)["_ModerationComments"] = ((TextBox)(object)txtComment).Text;
					((SPItem)itemById)["_ModerationStatus"] = 1;
					((SPItem)itemById).Update();
				}
				catch (ArgumentException ex2)
				{
					SPEWSUtil.LogException("DMSCMD::btnOk_Click", (Exception)ex2);
					LabelErrorMessage.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("DMSCmd_InvalidListItemID_Error", new object[0]));
					return;
				}
			}
		}
		base.Response.Redirect(RedirectUrl);
	}
}
