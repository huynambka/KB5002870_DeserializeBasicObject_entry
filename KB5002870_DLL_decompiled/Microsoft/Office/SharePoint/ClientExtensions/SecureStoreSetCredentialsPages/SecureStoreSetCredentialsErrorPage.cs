using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions.SecureStoreSetCredentialsPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SecureStoreSetCredentialsErrorPage : LayoutsPageBase
{
	protected PageLevelError pageLevelError;

	protected EncodedLiteral EncodedLiteralError;

	protected LinkButton ButtonOK;

	protected Image ImageBack;

	protected Button OkButton;

	protected bool IsRedirectionEnabled => SecureStoreSetCredentials.GetRedirectionEnabled(((Control)(object)this).Page);

	protected override void OnInit(EventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		if (SPUtility.ContextCompatibilityLevel == 14)
		{
			DialogMaster val = (DialogMaster)((Control)(object)this).Page.Master;
			val.OkButton.Visible = false;
			val.OkButton.Click += OkButton_Click;
		}
		else
		{
			OkButton.Visible = false;
		}
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		string stringFromContextOrQueryString = GetStringFromContextOrQueryString("ErrorText");
		((Literal)(object)EncodedLiteralError).Text = SPHttpUtility.NoEncode(stringFromContextOrQueryString);
		if (!IsRedirectionEnabled)
		{
			ButtonOK.Visible = false;
			ImageBack.Visible = false;
		}
	}

	protected void CancelButton_Click(object sender, EventArgs e)
	{
		if (SPContext.Current.IsPopUI)
		{
			SecureStoreSetCredentialsSslWarning.RegisterScriptToCloseDialog(((Control)(object)this).Page, returnOne: false);
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		if (SPContext.Current.IsPopUI)
		{
			SecureStoreSetCredentialsSslWarning.RegisterScriptToCloseDialog(((Control)(object)this).Page, returnOne: true);
		}
	}

	private string GetStringFromContextOrQueryString(string key)
	{
		string text = null;
		if (((Control)(object)this).Context.Items[key] is string result)
		{
			return result;
		}
		return ((Page)this).Request.QueryString[key];
	}
}
