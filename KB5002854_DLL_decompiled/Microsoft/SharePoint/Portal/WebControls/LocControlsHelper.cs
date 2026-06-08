using System;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class LocControlsHelper
{
	private static bool ShouldShowSettingsDropDownHelper(ControlCollection ColControls)
	{
		foreach (Control ColControl in ColControls)
		{
			WebPartZone val = (WebPartZone)(object)((ColControl is WebPartZone) ? ColControl : null);
			if (val != null)
			{
				if (val.AllowPersonalization)
				{
					return true;
				}
			}
			else if (ShouldShowSettingsDropDownHelper(ColControl.Controls))
			{
				return true;
			}
		}
		return false;
	}

	public static bool ShouldShowSettingsDropDown(Page page)
	{
		if (!SiteInfo.HasPermissions((SPRights)262144))
		{
			return ShouldShowSettingsDropDownHelper(page.Controls);
		}
		return true;
	}

	public static string NavUrlGet(object objValue)
	{
		if (objValue == null)
		{
			return string.Empty;
		}
		return (string)objValue;
	}

	public static string GetValidUrl(string strValue, bool fAllowScriptInUrl)
	{
		if (fAllowScriptInUrl || (!fAllowScriptInUrl && SPUrlUtility.IsProtocolAllowed(strValue)))
		{
			return strValue;
		}
		UriFormatException ex = new UriFormatException("Invalid URI: URI does not have valid protocol.");
		ULS.SendTraceTag(930115949u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.High, string.Format(CultureInfo.CurrentCulture, "Exception thrown while trying to Validate URL: {0}." + ex.ToString(), new object[1] { strValue }));
		return string.Empty;
	}

	public static void RenderInputFormLabel(HtmlTextWriter output, Control ctl, bool fIsRequired, bool fIsIndented, string strLabelText, bool fLabelForControl, ContentDirection direction)
	{
		string arg = string.Empty;
		string arg2 = string.Empty;
		if (fLabelForControl && ctl.ClientID != null && ctl.ClientID.Length > 0)
		{
			arg = " id=\"" + HttpEncodingUtility.HtmlAttributeEncode(ctl.ClientID) + "_Label\"";
			arg2 = " for=\"" + HttpEncodingUtility.HtmlAttributeEncode(ctl.ClientID) + "\"";
		}
		if (direction == ContentDirection.LeftToRight)
		{
			arg = "dir=\"ltr\"";
		}
		if (direction == ContentDirection.RightToLeft)
		{
			arg = "dir=\"rtl\"";
		}
		if (strLabelText != null && strLabelText.Length > 0)
		{
			output.Write("<tr><td class=\"ms-authoringcontrols\" style=\"padding-bottom:2px\" colspan=\"2\" {0}><label {1}>", arg, arg2);
			if (fIsIndented)
			{
				output.Write("&nbsp;&nbsp;&nbsp;");
			}
			SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(strLabelText, (TextWriter)output);
			if (fIsRequired)
			{
				output.Write("&nbsp;<span class='ms-formvalidation'>*</span>");
			}
			output.Write("</label></td></tr>");
		}
	}

	public static void RenderInputFormLabel(HtmlTextWriter output, WebControl ctl, bool fIsRequired, bool fIsIndented, string strLabelText, bool fLabelForControl, ContentDirection direction)
	{
		string arg = string.Empty;
		string arg2 = string.Empty;
		if (fLabelForControl && ctl.ClientID != null && ctl.ClientID.Length > 0)
		{
			arg = " id=\"" + HttpEncodingUtility.HtmlAttributeEncode(ctl.ClientID) + "_Label\"";
			arg2 = " for=\"" + HttpEncodingUtility.HtmlAttributeEncode(ctl.ClientID) + "\"";
		}
		if (direction == ContentDirection.LeftToRight)
		{
			arg = "dir=\"ltr\"";
		}
		if (direction == ContentDirection.RightToLeft)
		{
			arg = "dir=\"rtl\"";
		}
		if (strLabelText != null && strLabelText.Length > 0)
		{
			output.Write("<tr><td class=\"ms-authoringcontrols\" style=\"padding-bottom:2px\" colspan=\"2\" {0}><label {1}>", arg, arg2);
			if (!ctl.Enabled)
			{
				output.Write("<span disabled='disabled'>");
			}
			if (fIsIndented)
			{
				output.Write("&nbsp;&nbsp;&nbsp;");
			}
			SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(strLabelText, (TextWriter)output);
			if (fIsRequired)
			{
				output.Write("&nbsp;<span class='ms-formvalidation'>*</span>");
			}
			if (!ctl.Enabled)
			{
				output.Write("</span>");
			}
			output.Write("</label></td></tr>");
		}
	}

	public static string GetInputFormLabelHorizontalAlignment(HorizontalAlign ha, bool fReverseHorizontalAlignIfRTL)
	{
		if (ha == HorizontalAlign.NotSet)
		{
			return string.Empty;
		}
		string text = " align=";
		switch (ha)
		{
		case HorizontalAlign.Center:
			text += "'center'";
			break;
		case HorizontalAlign.Justify:
			text += "'justify'";
			break;
		case HorizontalAlign.Left:
			text += (fReverseHorizontalAlignIfRTL ? SiteInfo.ReverseAlignValueIfRTL("left") : "'left'");
			break;
		case HorizontalAlign.Right:
			text += (fReverseHorizontalAlignIfRTL ? SiteInfo.ReverseAlignValueIfRTL("right") : "'right'");
			break;
		}
		return text;
	}

	public static void RenderValidationErrorBeforeMessage(HtmlTextWriter output)
	{
		output.Write("<table cellpadding='0' cellspacing='0' border='0' class='ms-authoringcontrols'><tr><td valign='top'><img alt=\"\"");
		HttpEncodingUtility.HtmlUrlAttributeEncode("src", ResourceFilePath.SharedOrStsGlobalAdminImageUrl("crit_16.gif"), output);
		output.Write(" hspace='2'/></td><td valign='top' class='ms-errorinl'>");
	}

	public static void RenderValidationErrorAfterMessage(HtmlTextWriter output)
	{
		output.Write("</td></tr></table>");
	}

	public static void RenderValidationErrorMessage(HtmlTextWriter output, string strErrorMessage)
	{
		RenderValidationErrorBeforeMessage(output);
		SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(strErrorMessage, (TextWriter)output);
		RenderValidationErrorAfterMessage(output);
	}

	public static void RenderInputFormValidationErrorBeforeMessage(HtmlTextWriter output, string strColumnSpan)
	{
		output.Write("<tr><td ");
		if (strColumnSpan != null && strColumnSpan.Length > 0)
		{
			HttpEncodingUtility.HtmlAttributeEncode("colspan", strColumnSpan, output);
		}
		output.Write(" class='ms-formspacer'></td><td>");
		RenderValidationErrorBeforeMessage(output);
	}

	public static void RenderInputFormValidationErrorAfterMessage(HtmlTextWriter output)
	{
		RenderValidationErrorAfterMessage(output);
		output.Write("</td></tr>");
	}

	public static void RenderStylesheetLink(HtmlTextWriter output, string strStyleSheetUrl)
	{
		output.Write("<link rel=\"stylesheet\" type=\"text/css\" ");
		HttpEncodingUtility.HtmlUrlAttributeEncode("href", strStyleSheetUrl, output);
		output.Write(" />");
	}

	public static void RenderIncludedScriptBlock(HtmlTextWriter output, string strScriptUrl)
	{
		output.Write("<script ");
		HttpEncodingUtility.HtmlUrlAttributeEncode("src", strScriptUrl, output);
		output.Write("></script>");
	}

	[Obsolete("WSS no longer supports redirecting (http get) to error.aspx page.  Use SPUtility.TransferToErrorPage instead.")]
	public static void RenderRedirectMetaTagForNonScriptableClient(HtmlTextWriter output)
	{
	}
}
