using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AuthenticationProvidersPage : DialogAdminPageBase
{
	protected WebApplicationSelector Selector;

	protected HiddenField Dlgval;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		((Control)(object)Selector).Visible = !base.IsPopUI;
		Dlgval.Value = (base.IsPopUI ? "1" : "0");
	}
}
