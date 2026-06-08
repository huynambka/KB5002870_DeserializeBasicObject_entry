using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.ApplicationPages;

public class WorkflowAdminPage : DialogAdminPageBase
{
	protected RadioButton UserDefinedOn;

	protected RadioButton UserDefinedOff;

	protected RadioButton NoPermissionEmailOn;

	protected RadioButton NoPermissionEmailOff;

	protected RadioButton OffsiteParticipantsOn;

	protected RadioButton OffsiteParticipantsOff;

	protected WebApplicationSelector Selector;

	protected Button BtnOK;

	protected override void OnLoad(EventArgs args)
	{
		base.OnLoad(args);
		if (!base.IsPostBack)
		{
			OnContextChange(null, null);
		}
	}

	protected void OnContextChange(object sender, EventArgs e)
	{
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		bool flag = (SPPersistedObject)(object)currentItem != (SPPersistedObject)null;
		UserDefinedOn.Enabled = flag;
		UserDefinedOff.Enabled = flag;
		NoPermissionEmailOn.Enabled = flag;
		NoPermissionEmailOff.Enabled = flag;
		OffsiteParticipantsOn.Enabled = flag;
		OffsiteParticipantsOff.Enabled = flag;
		BtnOK.Enabled = flag;
		if (flag)
		{
			UserDefinedOn.Checked = currentItem.UserDefinedWorkflowsEnabled;
			UserDefinedOff.Checked = !UserDefinedOn.Checked;
			NoPermissionEmailOn.Checked = currentItem.EmailToNoPermissionWorkflowParticipantsEnabled;
			NoPermissionEmailOff.Checked = !NoPermissionEmailOn.Checked;
			OffsiteParticipantsOn.Checked = currentItem.ExternalWorkflowParticipantsEnabled;
			OffsiteParticipantsOff.Checked = !OffsiteParticipantsOn.Checked;
		}
	}

	protected void BtnOK_Click(object sender, EventArgs args)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.UserDefinedWorkflowsEnabled = UserDefinedOn.Checked;
		((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.EmailToNoPermissionWorkflowParticipantsEnabled = NoPermissionEmailOn.Checked;
		((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.ExternalWorkflowParticipantsEnabled = OffsiteParticipantsOn.Checked;
		((SPPersistedObject)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem).Update();
		foreach (SPSite item in (SPBaseCollection)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.Sites)
		{
			SPSite val = item;
			SPWorkflowManager.EnableDeclarativeWorkflows(val, UserDefinedOn.Checked);
		}
		EndOperation();
	}
}
