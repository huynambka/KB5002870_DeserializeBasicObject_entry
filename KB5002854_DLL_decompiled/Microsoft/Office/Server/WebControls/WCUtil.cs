using System;
using System.Globalization;
using System.IO;
using System.Web.UI;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.WebControls;

internal static class WCUtil
{
	public static string EcmaText(LocStringId stringId)
	{
		return EcmaText(htmlEncode: false, StringResourceManager.GetString(stringId));
	}

	public static string EcmaText(bool htmlEncode, LocStringId stringId)
	{
		return EcmaText(htmlEncode, StringResourceManager.GetString(stringId));
	}

	public static string EcmaText(LocStringId stringId, params object[] formatArgs)
	{
		return EcmaText(htmlEncode: false, stringId, formatArgs);
	}

	public static string EcmaText(bool htmlEncode, LocStringId stringId, params object[] formatArgs)
	{
		return EcmaText(htmlEncode, string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(stringId), formatArgs));
	}

	public static string EcmaText(string text)
	{
		return EcmaText(htmlEncode: false, text);
	}

	public static string EcmaText(bool htmlEncode, string text)
	{
		text = SPHttpUtility.EcmaScriptStringLiteralEncode(text);
		if (!htmlEncode)
		{
			return text;
		}
		return SPHttpUtility.HtmlEncode(text);
	}

	public static Control FindControl(ControlCollection controls, string id)
	{
		if (controls == null)
		{
			throw new ArgumentNullException("controls");
		}
		if (controls.Count != 0)
		{
			foreach (Control control4 in controls)
			{
				if (string.Equals(control4.ID, id, StringComparison.Ordinal))
				{
					return control4;
				}
			}
			foreach (Control control5 in controls)
			{
				Control control3 = FindControl(control5.Controls, id);
				if (control3 != null)
				{
					return control3;
				}
			}
		}
		return null;
	}

	public static LiteralControl LiteralControl(LocStringId locId)
	{
		return new LiteralControl(Text(locId));
	}

	public static LiteralControl LiteralControl(LocStringId locId, params object[] formatArgs)
	{
		return new LiteralControl(Text(locId, formatArgs));
	}

	public static LiteralControl LiteralControl(bool htmlEncode, LocStringId locId)
	{
		return new LiteralControl(Text(htmlEncode, locId));
	}

	public static LiteralControl LiteralControl(bool htmlEncode, LocStringId locId, params object[] formatArgs)
	{
		return new LiteralControl(Text(htmlEncode, locId, formatArgs));
	}

	public static string Text(LocStringId locId)
	{
		return Text(htmlEncode: true, locId, null);
	}

	public static string Text(bool htmlEncode, LocStringId locId)
	{
		return Text(htmlEncode, locId, null);
	}

	public static string Text(LocStringId locId, params object[] formatArgs)
	{
		return Text(htmlEncode: true, locId, formatArgs);
	}

	public static string Text(bool htmlEncode, LocStringId locId, params object[] formatArgs)
	{
		string text = StringResourceManager.GetString(locId);
		if (formatArgs != null)
		{
			text = string.Format(CultureInfo.InvariantCulture, text, formatArgs);
		}
		if (!htmlEncode)
		{
			return text;
		}
		return SPHttpUtility.HtmlEncode(text);
	}

	public static void WriteHelpLinkIfValid(HtmlTextWriter output, string strHelpLinkText, string strHelpLinkAccessKey, string strContextSensitiveHelpID, string strHelpUrl)
	{
		if (strHelpLinkText != null && strHelpLinkText.Length > 0)
		{
			output.Write("<a ");
			if (strHelpLinkAccessKey != null && strHelpLinkAccessKey.Length > 0)
			{
				HttpEncodingUtility.HtmlAttributeEncode("accesskey", strHelpLinkAccessKey, output);
			}
			string text = ((strHelpUrl != null && strHelpUrl.Length > 0) ? string.Format(CultureInfo.CurrentCulture, "HelpWindowUrl('{0}')", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(strHelpUrl) }) : ((strContextSensitiveHelpID == null || strContextSensitiveHelpID.Length <= 0) ? "HelpWindow()" : string.Format(CultureInfo.CurrentCulture, "HelpWindowKey('{0}')", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(strContextSensitiveHelpID) })));
			output.Write("href=\"");
			output.WriteEncodedText("javascript:" + text);
			output.Write("\">");
			SPHttpUtility.HtmlEncode(strHelpLinkText, (TextWriter)output);
			output.Write("</a>");
		}
	}
}
