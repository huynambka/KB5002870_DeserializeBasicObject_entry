using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.InformationPolicy.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ExemptPolicyUI : LayoutsPageBase
{
	protected Label lbTitle;

	protected Label lbDescription;

	protected Button btnOK;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (((Page)this).IsPostBack)
		{
			return;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		string text = ((Page)this).Request.QueryString["Op"];
		if (text == "set")
		{
			lbTitle.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "exemptpolicy_set_title"));
			lbDescription.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "exemptpolicy_set_description"));
			btnOK.Text = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "exemptpolicy_set_button");
		}
		else
		{
			if (!(text == "remove"))
			{
				throw new InvalidOperationException();
			}
			lbTitle.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "exemptpolicy_remove_title"));
			lbDescription.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "exemptpolicy_remove_description"));
			btnOK.Text = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "exemptpolicy_remove_button");
		}
		SPList val = contextWeb.Lists[new Guid(((Page)this).Request.QueryString["List"])];
		SPListItem itemById = val.GetItemById(Convert.ToInt32(((Page)this).Request.QueryString["ID"], CultureInfo.InvariantCulture));
		((SPSecurableObject)itemById).CheckPermissions((SPBasePermissions)2048);
	}

	public void OKBtn_Click(object sender, EventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "ErrorSecurityValidationFailed"));
		}
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPList val2 = contextWeb.Lists[new Guid(((Page)this).Request.QueryString["List"])];
		SPListItem item = val2.GetItemById(Convert.ToInt32(((Page)this).Request.QueryString["ID"], CultureInfo.InvariantCulture));
		if (Records.IsRecord(item))
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0012: Unknown result type (might be due to invalid IL or missing references)
					//IL_001c: Expected O, but got Unknown
					CommonUtilities.BypassLocks(item, new BypassLockedItemDelegateMethod(ChangeExemptionState));
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		else
		{
			ChangeExemptionState(item);
		}
		SPUtility.Redirect(val2.DefaultViewUrl, (SPRedirectFlags)16, ((Control)(object)this).Context);
	}

	private void ChangeExemptionState(SPListItem item)
	{
		try
		{
			string text = ((Page)this).Request.QueryString["Op"];
			if (text == "set")
			{
				Policy.SetExemption(item);
				return;
			}
			if (text == "remove")
			{
				Policy.RemoveExemption(item);
				return;
			}
			throw new InvalidOperationException();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1668839736u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ExemptPolicy failed to change exemption state : {0}. Exception Message : {1}, Stack Trace : {2}", item.File.Path, ex.Message, ex.StackTrace);
		}
	}
}
