using System;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class QuickLinksPage : QuickLinksBasePage
{
	protected InputFormButtonAtBottom btnOK;

	protected InputFormButtonAtBottom btnCancel;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		btnOK.Click += ButtonSave_Click;
		btnCancel.Click += ButtonCancel_Click;
	}

	protected void ButtonSave_Click(object sender, EventArgs e)
	{
		if (ButtonSave())
		{
			ReDirect();
		}
	}

	protected void ButtonCancel_Click(object sender, EventArgs e)
	{
		ReDirect();
	}
}
