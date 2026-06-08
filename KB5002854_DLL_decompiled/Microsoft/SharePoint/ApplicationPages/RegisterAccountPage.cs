using System;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class RegisterAccountPage : OperationsPage
{
	protected RegisterAccountControl registerAccountControl;

	public override string PageToRedirectOnCancel
	{
		get
		{
			string text = registerAccountControl.UrlReferrer;
			if (string.IsNullOrEmpty(text))
			{
				text = base.PageToRedirectOnCancel;
			}
			return text;
		}
	}

	public string PageToRedirectOnCancelPopup => PageToRedirectOnCancel;

	protected override void OnInit(EventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		base.OnInit(e);
		registerAccountControl.AccountCreated += new AccountCreatedEventHandler(registerAccountControl_AccountCreated);
	}

	public override void Validate()
	{
		registerAccountControl.Validate();
		base.Validate();
	}

	private void registerAccountControl_AccountCreated()
	{
		string urlReferrer = registerAccountControl.UrlReferrer;
		if (string.IsNullOrEmpty(urlReferrer))
		{
			RedirectToOperationsPage();
		}
		else
		{
			SPUtility.Redirect(urlReferrer, (SPRedirectFlags)16, Context);
		}
	}
}
