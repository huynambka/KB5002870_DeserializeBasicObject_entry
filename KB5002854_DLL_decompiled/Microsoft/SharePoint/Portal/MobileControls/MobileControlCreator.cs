using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.MobileControls;

[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
internal class MobileControlCreator : IMobileControlCreator
{
	private string NewLineString => "\r\n";

	private char AsciiSpaceValue
	{
		get
		{
			int value = 160;
			return Convert.ToChar(value);
		}
	}

	private string EmptyLineString => AsciiSpaceValue + NewLineString;

	public LiteralText CreateLiteralTextControl(string text, bool breakAfter)
	{
		LiteralText literalText = new LiteralText();
		literalText.Text = text;
		literalText.BreakAfter = breakAfter;
		return literalText;
	}

	public Label CreateLabelControl(string text, bool bold, bool breakAfter)
	{
		Label label = new Label();
		label.Text = RemoveNewlines(text);
		label.Font.Bold = (bold ? BooleanOption.True : BooleanOption.False);
		label.BreakAfter = breakAfter;
		return label;
	}

	public TextBox CreateTextBoxControl(string text, bool breakAfter)
	{
		TextBox textBox = new TextBox();
		textBox.Text = text;
		textBox.BreakAfter = breakAfter;
		return textBox;
	}

	public TextBox CreateTextBoxControl(string text, string id, bool breakAfter)
	{
		TextBox textBox = new TextBox();
		textBox.Text = text;
		textBox.ID = id;
		textBox.BreakAfter = breakAfter;
		return textBox;
	}

	public Link CreateLinkControl(string text, string url, bool bold, bool breakAfter, bool encodeUrl)
	{
		string navigateUrl = url;
		if (encodeUrl)
		{
			navigateUrl = SPHttpUtility.UrlPathEncode(url, true, true);
			navigateUrl = SPHttpUtility.HtmlUrlAttributeEncode(navigateUrl);
		}
		Link link = new Link();
		link.Text = RemoveNewlines(text);
		link.NavigateUrl = navigateUrl;
		link.Font.Bold = (bold ? BooleanOption.True : BooleanOption.False);
		link.BreakAfter = breakAfter;
		return link;
	}

	public Command CreateButtonControl(string text, bool breakAfter, EventHandler clickHandler)
	{
		Command command = new Command();
		command.Text = text;
		command.Format = CommandFormat.Button;
		command.BreakAfter = breakAfter;
		command.Click += clickHandler;
		return command;
	}

	public Image CreateImageControl(string imageUrl, bool breakAfter)
	{
		Image image = new Image();
		image.ImageUrl = imageUrl;
		image.BreakAfter = breakAfter;
		return image;
	}

	public TextView CreateTextViewControl(string text, bool bold, bool breakAfter)
	{
		TextView textView = new TextView();
		textView.Text = RemoveConsecutiveNewlines(text);
		textView.Font.Bold = (bold ? BooleanOption.True : BooleanOption.False);
		textView.BreakAfter = breakAfter;
		return textView;
	}

	public MobileControl CreatePhoneControl(string number, bool bold, bool breakAfter)
	{
		MobileControl mobileControl = null;
		try
		{
			PhoneCall phoneCall = new PhoneCall();
			phoneCall.PhoneNumber = number;
			phoneCall.Font.Bold = (bold ? BooleanOption.True : BooleanOption.False);
			phoneCall.BreakAfter = breakAfter;
			return phoneCall;
		}
		catch (ArgumentException)
		{
			return CreateLabelControl(number, bold, breakAfter);
		}
	}

	public Link CreateEmailControl(string text, string address, bool bold, bool breakAfter)
	{
		string text2 = address;
		if (!text2.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase))
		{
			text2 = "mailto:" + text2;
		}
		return CreateLinkControl(text, text2, bold, breakAfter, encodeUrl: true);
	}

	public Panel CreateLabeledValueControl(string text, string value, bool boldLabel, bool breakAfter)
	{
		string text2 = text;
		if (!text2.EndsWith(":", StringComparison.OrdinalIgnoreCase))
		{
			text2 += ":";
		}
		Label label = CreateLabelControl(text2, boldLabel, breakAfter: false);
		return CreateFormattedControls(breakAfter, "{0} " + value, label);
	}

	public Panel CreateFormattedControls(bool breakAfter, string format, params MobileControl[] controls)
	{
		Panel panel = new Panel();
		MobileControl[] array = CreateFormattedControlsArray(format, controls);
		MobileControl[] array2 = array;
		foreach (MobileControl child in array2)
		{
			panel.Controls.Add(child);
		}
		panel.BreakAfter = breakAfter;
		return panel;
	}

	private MobileControl[] CreateFormattedControlsArray(string format, MobileControl[] controls)
	{
		List<MobileControl> list = new List<MobileControl>();
		string text = format;
		for (int i = 0; i < controls.Length; i = checked(i + 1))
		{
			string text2 = "{" + i + "}";
			if (!text.Contains(text2))
			{
				continue;
			}
			string[] array = text.Split(new string[1] { text2 }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 0)
			{
				list.Add(controls[i]);
				text = string.Empty;
				break;
			}
			if (array.Length == 1)
			{
				if (text.IndexOf(text2) == 0)
				{
					list.Add(controls[i]);
					text = array[0];
					continue;
				}
				MobileControl[] collection = CreateFormattedControlsArray(array[0], controls);
				list.AddRange(collection);
				list.Add(controls[i]);
				text = string.Empty;
				break;
			}
			if (array.Length == 2)
			{
				MobileControl[] collection2 = CreateFormattedControlsArray(array[0], controls);
				MobileControl[] collection3 = CreateFormattedControlsArray(array[1], controls);
				list.AddRange(collection2);
				list.Add(controls[i]);
				list.AddRange(collection3);
				text = string.Empty;
			}
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			Label item = CreateLabelControl(text, bold: false, breakAfter: false);
			list.Add(item);
		}
		return list.ToArray();
	}

	public MobileControl InstantiateTemplatedControl(string templateName)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		MobileControl mobileControl = null;
		if (SPMobileUtility.IsValidTemplateName(templateName))
		{
			ITemplate templateByName = SPControlTemplateManager.GetTemplateByName(templateName);
			if (templateByName != null)
			{
				mobileControl = (MobileControl)new SPMobileComponent();
				templateByName.InstantiateIn(mobileControl);
			}
		}
		return mobileControl;
	}

	private static string RemoveNewlines(string source)
	{
		return MobileUtility.RemoveNewlines(source);
	}

	private string RemoveConsecutiveNewlines(string source)
	{
		Regex regex = new Regex("^(" + NewLineString + ")+");
		Regex regex2 = new Regex("(" + NewLineString + ")+$");
		Regex regex3 = new Regex("(\\s*" + NewLineString + "+){2,}");
		string text = source;
		if (text.StartsWith(NewLineString))
		{
			text = regex.Replace(source, string.Empty);
		}
		if (text.EndsWith(NewLineString))
		{
			text = regex2.Replace(text, string.Empty);
		}
		return regex3.Replace(text, NewLineString + EmptyLineString);
	}
}
