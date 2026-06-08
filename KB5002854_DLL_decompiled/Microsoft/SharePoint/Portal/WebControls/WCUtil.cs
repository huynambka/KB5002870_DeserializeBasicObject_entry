using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal static class WCUtil
{
	public static string EcmaText(LocStringId stringId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return EcmaText(htmlEncode: false, StringResourceManager.GetString(stringId));
	}

	public static string EcmaText(bool htmlEncode, LocStringId stringId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return EcmaText(htmlEncode, StringResourceManager.GetString(stringId));
	}

	public static string EcmaText(LocStringId stringId, params object[] formatArgs)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return EcmaText(htmlEncode: false, stringId, formatArgs);
	}

	public static string EcmaText(bool htmlEncode, LocStringId stringId, params object[] formatArgs)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new LiteralControl(Text(locId));
	}

	public static LiteralControl LiteralControl(LocStringId locId, params object[] formatArgs)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new LiteralControl(Text(locId, formatArgs));
	}

	public static LiteralControl LiteralControl(bool htmlEncode, LocStringId locId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return new LiteralControl(Text(htmlEncode, locId));
	}

	public static LiteralControl LiteralControl(bool htmlEncode, LocStringId locId, params object[] formatArgs)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return new LiteralControl(Text(htmlEncode, locId, formatArgs));
	}

	public static string Text(LocStringId locId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return Text(htmlEncode: true, locId, null);
	}

	public static string Text(bool htmlEncode, LocStringId locId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return Text(htmlEncode, locId, null);
	}

	public static string Text(LocStringId locId, params object[] formatArgs)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return Text(htmlEncode: true, locId, formatArgs);
	}

	public static string Text(bool htmlEncode, LocStringId locId, params object[] formatArgs)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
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
}
