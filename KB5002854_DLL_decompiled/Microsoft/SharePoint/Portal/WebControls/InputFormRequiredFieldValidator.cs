using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormRequiredFieldValidator : RequiredFieldValidator
{
	private string m_strColumnSpan = string.Empty;

	public override string Text
	{
		get
		{
			return base.Text;
		}
		set
		{
			base.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(value);
		}
	}

	public string TextUnencoded => SPHttpUtility.HtmlEncode(Text);

	public new string ErrorMessage
	{
		get
		{
			return base.ErrorMessage;
		}
		set
		{
			base.ErrorMessage = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(value);
		}
	}

	public string ErrorMessageUnencoded => SPHttpUtility.HtmlDecode(ErrorMessage);

	public LocStringId ErrorMessageLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["ErrorMessageLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["ErrorMessageLocId"] = value;
			ErrorMessage = StringResourceManager.GetString(value);
		}
	}

	public int ErrorMessageLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)ErrorMessageLocId;
		}
		set
		{
			ErrorMessageLocId = (LocStringId)value;
		}
	}

	public string ColumnSpan
	{
		get
		{
			return m_strColumnSpan;
		}
		set
		{
			m_strColumnSpan = value;
		}
	}

	public InputFormRequiredFieldValidator()
	{
		base.EnableClientScript = false;
		base.Display = ValidatorDisplay.Dynamic;
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (!base.IsValid)
		{
			LocControlsHelper.RenderInputFormValidationErrorBeforeMessage(output, ColumnSpan);
		}
		base.Render(output);
		if (!base.IsValid)
		{
			LocControlsHelper.RenderInputFormValidationErrorAfterMessage(output);
		}
	}

	protected override void OnLoad(EventArgs ea)
	{
		if (NamingContainer.FindControl(base.ControlToValidate) is InputFormTextBox inputFormTextBox)
		{
			inputFormTextBox.IsRequired = true;
		}
		base.OnLoad(ea);
	}
}
