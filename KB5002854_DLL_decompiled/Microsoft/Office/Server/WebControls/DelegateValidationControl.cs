using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class DelegateValidationControl : WebControl, IValidator
{
	public delegate void ValidationCallbackDefinition(DelegateValidationControl validator);

	private ValidationCallbackDefinition validationCallback;

	private string controlToValidate;

	private string encodedErrorMessage = string.Empty;

	private bool isInputForm;

	private string columnSpan = string.Empty;

	private string errorMessage = string.Empty;

	private bool isValid = true;

	public ValidationCallbackDefinition ValidationCallback
	{
		get
		{
			return validationCallback;
		}
		set
		{
			validationCallback = value;
		}
	}

	public string ControlToValidate
	{
		get
		{
			return controlToValidate;
		}
		set
		{
			controlToValidate = value;
		}
	}

	public string EncodedErrorMessage
	{
		get
		{
			return encodedErrorMessage;
		}
		set
		{
			encodedErrorMessage = value;
			errorMessage = string.Empty;
		}
	}

	public bool IsInputForm
	{
		get
		{
			return isInputForm;
		}
		set
		{
			isInputForm = value;
		}
	}

	public string ColumnSpan
	{
		get
		{
			return columnSpan;
		}
		set
		{
			columnSpan = value;
		}
	}

	public string ErrorMessage
	{
		get
		{
			return errorMessage;
		}
		set
		{
			if (value != null && value.Length > 0 && !errorMessage.Contains(value))
			{
				if (errorMessage == null)
				{
					errorMessage = string.Empty;
				}
				else if (errorMessage.Length > 0)
				{
					errorMessage += "<br>";
				}
				errorMessage += value;
				encodedErrorMessage = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(errorMessage);
			}
		}
	}

	public bool IsValid
	{
		get
		{
			return isValid;
		}
		set
		{
			isValid = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		Page.Validators.Add(this);
		base.OnInit(e);
	}

	public void Validate()
	{
		if (!Enabled)
		{
			isValid = true;
		}
		else if (ValidationCallback != null)
		{
			ValidationCallback(this);
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (output != null && !IsValid && EncodedErrorMessage != null && EncodedErrorMessage.Length > 0)
		{
			output.Write("\n<!-- error description begins -->\n");
			if (IsInputForm)
			{
				RenderInputFormValidationErrorBeforeMessage(output, ColumnSpan);
			}
			else
			{
				RenderValidationErrorBeforeMessage(output);
			}
			SPHttpUtility.HtmlEncode(ErrorMessage, (TextWriter)output);
			if (IsInputForm)
			{
				RenderInputFormValidationErrorAfterMessage(output);
			}
			else
			{
				RenderValidationErrorAfterMessage(output);
			}
			output.Write("\n<!-- error description ends -->\n");
		}
	}

	public static void RenderValidationErrorBeforeMessage(TextWriter output)
	{
		if (output != null)
		{
			output.Write("<table cellpadding=0 cellspacing=0 border=0 class=ms-errorinl><tr><td valign=top><img alt=\"\"");
			HttpEncodingUtility.HtmlUrlAttributeEncode("src", "/_layouts/images/crit_16.gif", output);
			output.Write(" hspace=2></td><td valign=top class=ms-error>");
		}
	}

	public static void RenderValidationErrorAfterMessage(TextWriter output)
	{
		output?.Write("</td></tr></table>");
	}

	public static void RenderValidationErrorMessage(TextWriter output, string strErrorMessage)
	{
		if (output != null)
		{
			RenderValidationErrorBeforeMessage(output);
			SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(strErrorMessage, output);
			RenderValidationErrorAfterMessage(output);
		}
	}

	public static void RenderInputFormValidationErrorBeforeMessage(TextWriter output, string strColumnSpan)
	{
		if (output != null)
		{
			output.Write("<tr><td ");
			if (strColumnSpan != null && strColumnSpan.Length > 0)
			{
				HttpEncodingUtility.HtmlAttributeEncode("colspan", strColumnSpan, output);
			}
			output.Write(" class=ms-formspacer></td><td>");
			RenderValidationErrorBeforeMessage(output);
		}
	}

	public static void RenderInputFormValidationErrorAfterMessage(TextWriter output)
	{
		if (output != null)
		{
			RenderValidationErrorAfterMessage(output);
			output.Write("</td></tr>");
		}
	}
}
