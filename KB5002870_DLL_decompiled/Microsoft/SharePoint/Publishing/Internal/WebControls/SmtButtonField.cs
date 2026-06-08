using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal sealed class SmtButtonField : BoundField
{
	internal const string CheckedRadioButtonValue = "CheckedRadioButton";

	private bool isRadioButton;

	private Control parentControl;

	private ParameterCollection ctlParams;

	internal string checkboxName = "SMItem";

	internal string radioButtonName = "SMRadioItem";

	internal string checkboxCommand = "javascript:SmtGridSelectItem(this);";

	internal string radioButtonCommand = "javascript:SmtGridSelectPivotRow(this)";

	internal string checkboxHeaderCommand = "javascript:SmtGridToggleSelectAll()";

	internal ParameterCollection CtlParams
	{
		get
		{
			if (ctlParams == null)
			{
				ctlParams = new ParameterCollection();
			}
			return ctlParams;
		}
	}

	private string DefaultCheckBoxFormat => "<input type=\"checkbox\" Name=\"" + checkboxName + "\" ID=\"{0}\" Title=\"{2}\" Value=\"{1}\" onclick='" + checkboxCommand + "' Coin=\"{3}\" Mod=\"{4}\" Ver=\"{5}\" AllowDel=\"{6}\">";

	private string DefaultDisabledCheckBoxFormat => "<input type=\"checkbox\" Name=\"" + checkboxName + "\" ID=\"{0}\" Title=\"{2}\" Value=\"{1}\" disabled = \"true\" Coin=\"{3}\" Mod=\"{4}\" Ver=\"{5}\" AllowDel=\"{6}\">";

	private string DefaultRadioFormat => "<input type=\"radio\" Name=\"" + radioButtonName + "\" ID=\"{0}\" Title=\"{2}\" Value=\"{1}\" onclick=" + radioButtonCommand + " Coin=\"{3}\" Mod=\"{4}\" Ver=\"{5}\" AllowDel=\"{6}\">";

	private string DefaultCheckedRadioFormat => "<input type=\"radio\" Name=\"" + radioButtonName + "\" ID=\"{0}\" Title=\"{2}\" Value=\"{1}\" checked=\"true\" Coin=\"{3}\" Mod=\"{4}\" Ver=\"{5}\" AllowDel=\"{6}\">";

	private string DefaultSelectAllHeader
	{
		get
		{
			string text = CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/unchecka.gif");
			return "<a href='" + checkboxHeaderCommand + "' onclick='" + checkboxHeaderCommand + ";return false;'><img style='border:0' src='" + text + "' id=smtSelectAll alt='" + Resources.GetString("SmtHeaderCheckBoxTitle") + "'></a>";
		}
	}

	public SmtButtonField()
	{
		DataFormatString = DefaultCheckBoxFormat;
		HeaderText = DefaultSelectAllHeader;
	}

	public SmtButtonField(bool renderRadioButton, Control parentCtl)
	{
		isRadioButton = renderRadioButton;
		if (isRadioButton)
		{
			HeaderText = string.Empty;
		}
		else
		{
			HeaderText = DefaultSelectAllHeader;
		}
		parentControl = parentCtl;
	}

	protected override void OnDataBindField(object sender, EventArgs e)
	{
		base.OnDataBindField(sender, e);
	}

	protected override string FormatDataValue(object dataTextValue, bool encode)
	{
		string text = DataFormatString;
		string text2 = dataTextValue as string;
		ObjectSerializer objectSerializer = null;
		if (!string.IsNullOrEmpty(text2) && text2.Contains("SPWeb"))
		{
			try
			{
				objectSerializer = ObjectSerializer.GetObjectSerializer(text2);
			}
			catch (ArgumentException)
			{
			}
		}
		string text3 = string.Empty;
		string text4 = string.Empty;
		string text5 = string.Empty;
		string text6 = string.Empty;
		string text7 = "True";
		if (string.IsNullOrEmpty(text))
		{
			if (objectSerializer == null || objectSerializer.IsLayoutsFolder || !objectSerializer.DoesObjectExist)
			{
				text = DefaultDisabledCheckBoxFormat;
			}
			else
			{
				if (isRadioButton)
				{
					CtlParams.UpdateValues(HttpContext.Current, parentControl);
					IOrderedDictionary values = CtlParams.GetValues(HttpContext.Current, parentControl);
					string text8 = values["CheckedRadioButton"] as string;
					text3 = Resources.GetFormattedString("SmtRadioButtonTitleFormat", objectSerializer.Title);
					text = ((text8 == null || !(text2 == text8)) ? DefaultRadioFormat : DefaultCheckedRadioFormat);
				}
				else
				{
					text = DefaultCheckBoxFormat;
					text3 = Resources.GetFormattedString("SmtCheckBoxTitleFormat", objectSerializer.Title);
				}
				text4 = Convert.ToString(objectSerializer.IsCheckedOut, CultureInfo.InvariantCulture);
				text5 = objectSerializer.ModerationStatusAsString;
				text6 = (objectSerializer.HasCheckedInVersions ? "True" : "False");
				text7 = (objectSerializer.DeleteAllowed(checkPermissions: false) ? "True" : "False");
			}
		}
		return string.Format(CultureInfo.InvariantCulture, text, (objectSerializer == null) ? string.Empty : SPHttpUtility.HtmlEncode(objectSerializer.AutomationId), SPHttpUtility.HtmlEncode(text2), SPHttpUtility.HtmlEncode(text3), SPHttpUtility.HtmlEncode(text4), SPHttpUtility.HtmlEncode(text5), SPHttpUtility.HtmlEncode(text6), SPHttpUtility.HtmlEncode(text7));
	}
}
