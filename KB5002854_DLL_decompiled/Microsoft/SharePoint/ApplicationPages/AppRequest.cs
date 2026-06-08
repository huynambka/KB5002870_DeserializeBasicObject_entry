using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AppRequest : StorefrontDialogBase
{
	protected Label RequestedUserSeatsText;

	protected Label RequestJustificationText;

	protected Label RequestStatusText;

	protected Label ApprovedByText;

	protected Label ApproverCommentsText;

	protected EncodedLiteral PageTitle;

	protected Button ButtonHide;

	protected Button ButtonWithdraw;

	protected Button ButtonCancel;

	private string requestID;

	private SPAppRequest m_appRequest;

	private string RequestID
	{
		get
		{
			if (requestID == null)
			{
				requestID = GetFormParameter("requestid");
			}
			return requestID;
		}
	}

	private SPAppRequest CurrentAppRequest
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected O, but got Unknown
			CodeToRunElevated val = null;
			if (m_appRequest == null)
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						//IL_000a: Unknown result type (might be due to invalid IL or missing references)
						//IL_0010: Expected O, but got Unknown
						SPAppRequestsAccessor val2 = new SPAppRequestsAccessor(SPContext.Current.Web);
						try
						{
							m_appRequest = GetAppRequestById(val2);
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			return m_appRequest;
		}
	}

	protected bool IsPermissionRequest => (int)CurrentAppRequest.Status == 128;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Invalid comparison between Unknown and I4
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Invalid comparison between Unknown and I4
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Invalid comparison between Unknown and I4
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Invalid comparison between Unknown and I4
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Invalid comparison between Unknown and I4
		((LayoutsPageBase)this).OnLoad(e);
		SQM.DpIncrementOne((SQMDP)11335);
		SPAppRequest currentAppRequest = CurrentAppRequest;
		((Literal)(object)PageTitle).Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequests_AppRequest_PageTitle", new object[1] { currentAppRequest.Title });
		RequestedUserSeatsText.Text = SPEncode.HtmlEncode(currentAppRequest.GetSeatsAsLocalizedText(CultureInfo.CurrentUICulture));
		RequestJustificationText.Text = SPEncode.HtmlEncode(currentAppRequest.Justification);
		RequestStatusText.Text = SPEncode.HtmlEncode(currentAppRequest.GetStatusAsLocalizedText(CultureInfo.CurrentUICulture));
		ApproverCommentsText.Text = SPEncode.HtmlEncode(currentAppRequest.ApproverComments);
		if (!string.IsNullOrWhiteSpace(currentAppRequest.ApproverName))
		{
			ApprovedByText.Text = SPEncode.HtmlEncode(currentAppRequest.ApproverName);
		}
		if ((int)currentAppRequest.Status == 1 || (int)currentAppRequest.Status == 2)
		{
			ButtonHide.Visible = false;
		}
		else if ((int)currentAppRequest.Status == 4 || (int)currentAppRequest.Status == 8)
		{
			ButtonWithdraw.Visible = false;
		}
		else if ((int)currentAppRequest.Status == 128)
		{
			RequestedUserSeatsText.Visible = false;
			ApproverCommentsText.Visible = false;
			ApprovedByText.Visible = false;
			ButtonHide.Visible = false;
			ButtonWithdraw.Visible = true;
		}
		else
		{
			ButtonWithdraw.Visible = false;
			ButtonHide.Visible = false;
		}
	}

	private SPAppRequest GetAppRequestById(SPAppRequestsAccessor accessor)
	{
		return SPAppRequestsAccessor.GetAppRequestFromId(RequestID, accessor);
	}

	protected void ButtonHide_Click(object sender, EventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		ValidateFormDigest();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected O, but got Unknown
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Invalid comparison between Unknown and I4
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Invalid comparison between Unknown and I4
			SPAppRequestsAccessor val = new SPAppRequestsAccessor(SPContext.Current.Web);
			try
			{
				SPAppRequest appRequestById = GetAppRequestById(val);
				bool flag = true;
				if ((int)appRequestById.Status == 4)
				{
					appRequestById.Status = (SPAppRequestStatus)32;
				}
				else if ((int)appRequestById.Status == 8)
				{
					appRequestById.Status = (SPAppRequestStatus)64;
				}
				else
				{
					flag = false;
				}
				if (flag)
				{
					SQM.DpIncrementOne((SQMDP)11326);
					SPUserEngagement.WriteLog("AppPurchaseRequestHide", (Dictionary<string, object>)null);
					val.UpdateAppRequest(appRequestById);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		CloseDialog();
	}

	protected void ButtonWithdraw_Click(object sender, EventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		ValidateFormDigest();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected O, but got Unknown
			SPAppRequestsAccessor val = new SPAppRequestsAccessor(SPContext.Current.Web);
			try
			{
				SPAppRequest appRequestById = GetAppRequestById(val);
				if (IsPermissionRequest)
				{
					SQM.DpIncrementOne((SQMDP)11336);
					SPUserEngagement.WriteLog("AppPermissionRequestWithdraw", (Dictionary<string, object>)null);
					val.DeleteRequest(appRequestById);
				}
				else
				{
					SQM.DpIncrementOne((SQMDP)11327);
					SPUserEngagement.WriteLog("AppPurchaseRequestWithdraw", (Dictionary<string, object>)null);
					appRequestById.Status = (SPAppRequestStatus)16;
					val.UpdateAppRequest(appRequestById);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		CloseDialog();
	}

	protected void ButtonCancel_Click(object sender, EventArgs e)
	{
		CloseDialog();
	}

	private void CloseDialog()
	{
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			string s = "<script type=\"text/javascript\">window.frameElement.commonModalDialogClose(0, null);</script>";
			((Page)(object)this).Response.Clear();
			((Page)(object)this).Response.Write(s);
			((Page)(object)this).Response.End();
		}
		else
		{
			SPUtility.Redirect("addanapp.aspx", (SPRedirectFlags)21, ((Control)(object)this).Context);
		}
	}

	private string GetFormParameter(string parameterKey)
	{
		return ((Control)(object)this).Page.Request[parameterKey];
	}

	private static void ValidateFormDigest()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
	}
}
