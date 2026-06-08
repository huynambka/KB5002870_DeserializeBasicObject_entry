using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class InputFormRequiredFieldValidator : RequiredFieldValidator
{
	public string FriendlyNameOfControlToValidate
	{
		get
		{
			string text = (string)ViewState["FriendlyNameOfControlToValidate"];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}
		set
		{
			ViewState["FriendlyNameOfControlToValidate"] = value;
		}
	}

	public string ErrorImageUrl
	{
		get
		{
			string text = (string)ViewState["ErrorImageUrl"];
			if (text != null)
			{
				return text;
			}
			return "";
		}
		set
		{
			ViewState["ErrorImageUrl"] = value;
		}
	}

	public bool BreakBefore
	{
		get
		{
			object obj = ViewState["BreakBefore"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["BreakBefore"] = value;
		}
	}

	public bool BreakAfter
	{
		get
		{
			object obj = ViewState["BreakAfter"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["BreakAfter"] = value;
		}
	}

	public override string Text
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return WebControlUtility.GetValidatorText(ErrorImageUrl, (OriginalErrorMessage == null) ? base.ErrorMessage : OriginalErrorMessage, BreakBefore, BreakAfter);
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Text = SPHttpUtility.HtmlEncode(value);
		}
	}

	private string OriginalErrorMessage
	{
		get
		{
			return ViewState["OriginalErrorMessage"] as string;
		}
		set
		{
			ViewState["OriginalErrorMessage"] = value;
		}
	}

	public InputFormRequiredFieldValidator()
	{
		InitializeWSSValidator.InitializeValidator(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		base.Display = ValidatorDisplay.Dynamic;
		base.SetFocusOnError = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Page.IsPostBack && !string.IsNullOrEmpty(OriginalErrorMessage))
		{
			base.ErrorMessage = SPHttpUtility.NoEncode(OriginalErrorMessage);
			OriginalErrorMessage = null;
		}
		if (string.IsNullOrEmpty(base.ErrorMessage))
		{
			if (string.IsNullOrEmpty(FriendlyNameOfControlToValidate))
			{
				base.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("MissingRequiredField"));
				return;
			}
			base.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("MissingRequiredFieldWithName", FriendlyNameOfControlToValidate));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		OriginalErrorMessage = base.ErrorMessage;
		base.ErrorMessage = SPHttpUtility.HtmlEncode(base.ErrorMessage);
		base.OnPreRender(e);
	}
}
