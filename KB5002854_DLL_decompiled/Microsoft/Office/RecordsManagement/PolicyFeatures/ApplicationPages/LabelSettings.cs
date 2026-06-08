using System;
using System.Collections;
using System.Collections.Specialized;
using System.Drawing;
using System.Drawing.Text;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class LabelSettings : CustomSettingsControl
{
	protected const string strDefaultFontId = "_default";

	protected const double defaultWidth = 3.0;

	protected const double defaultHeight = 1.0;

	protected const int defaultFontSize = 10;

	protected const char chMetadataOpen = '{';

	protected const char chMetadataClose = '}';

	protected TextBox TextBoxLabelFormat;

	protected TextBox TextBoxWidth;

	protected TextBox TextBoxHeight;

	protected DropDownList DropDownFont;

	protected DropDownList DropDownFontSize;

	protected DropDownList DropDownStyle;

	protected DropDownList DropDownJustification;

	protected Button ButtonSampleRefresh;

	protected Button ButtonClear;

	protected System.Web.UI.WebControls.Image ImageSample;

	protected CheckBox CheckBoxEvents;

	protected CheckBox CheckBoxForceLock;

	protected RangeValidator RangeValidatorHeight;

	protected RangeValidator RangeValidatorWidth;

	protected Label LabelWidthUnit;

	protected Label LabelHeightUnit;

	private SPList list;

	private SPContentType ct;

	private PolicyLabel.Configuration configSaved;

	private bool fMetric;

	private CultureInfo cultureInfo;

	public override string CustomData
	{
		get
		{
			InitLocale();
			return PolicyLabel.PolicyFromConfiguration(GetCurrentConfiguration());
		}
		set
		{
			InitLocale();
			if (!string.IsNullOrEmpty(value))
			{
				configSaved = PolicyLabel.ConfigurationFromPolicy(value);
				SetToConfiguration(configSaved);
			}
			else
			{
				configSaved = null;
			}
		}
	}

	public override SPList List
	{
		get
		{
			return list;
		}
		set
		{
			list = value;
		}
	}

	public override SPContentType ContentType
	{
		get
		{
			return ct;
		}
		set
		{
			ct = value;
		}
	}

	public event EventHandler DataChanged;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			InitLocale();
			Label labelHeightUnit = LabelHeightUnit;
			string text = (LabelWidthUnit.Text = SPHttpUtility.HtmlEncode((string)GetGlobalResourceObject("dlcpolicy", fMetric ? "LabelSettings_MetricSizeUnit" : "LabelSettings_EnglishSizeUnit")));
			labelHeightUnit.Text = text;
			InstalledFontCollection installedFontCollection = new InstalledFontCollection();
			FontFamily[] families = installedFontCollection.Families;
			DropDownFont.Items.Clear();
			DropDownFont.Items.Add(new ListItem((string)GetGlobalResourceObject("dlcpolicy", "LabelSettings_DefaultFontName"), "_default"));
			for (int i = 0; i < families.Length; i++)
			{
				ListItem item = new ListItem(families[i].Name, families[i].Name);
				DropDownFont.Items.Add(item);
			}
			double num = (fMetric ? 1.0 : 0.25);
			double num2 = (fMetric ? 50.0 : 20.0);
			string text3 = num.ToString(CultureInfo.InvariantCulture);
			string text4 = num2.ToString(CultureInfo.InvariantCulture);
			string errorMessage = string.Format(CultureInfo.InvariantCulture, (string)GetGlobalResourceObject("dlcpolicy", "LabelSettings_ErrorInvalidDimension"), new object[2] { text3, text4 });
			RangeValidatorHeight.MinimumValue = text3;
			RangeValidatorHeight.MaximumValue = text4;
			RangeValidatorHeight.CultureInvariantValues = true;
			RangeValidatorHeight.ErrorMessage = errorMessage;
			RangeValidatorWidth.MinimumValue = text3;
			RangeValidatorWidth.MaximumValue = text4;
			RangeValidatorWidth.CultureInvariantValues = true;
			RangeValidatorWidth.ErrorMessage = errorMessage;
			if (configSaved == null)
			{
				SetDefaults(fUpdate: true);
			}
			else
			{
				SetToConfiguration(configSaved);
			}
		}
	}

	internal PolicyLabel.Configuration GetCurrentConfiguration()
	{
		PolicyLabel.Configuration defaultConfiguration = PolicyLabel.GetDefaultConfiguration();
		string strErrorMsg = null;
		if (FGetFontName(out var value))
		{
			defaultConfiguration.fontName = value;
		}
		if (FGetFontSize(out var value2))
		{
			defaultConfiguration.fontSize = value2;
		}
		if (PolicyLabel.FFontStyleFromString(DropDownStyle.SelectedValue, out var fontStyle))
		{
			defaultConfiguration.fontStyle = fontStyle;
		}
		if (PolicyLabel.FJustificationFromString(DropDownJustification.SelectedValue, out var justification))
		{
			defaultConfiguration.justification = justification;
		}
		if (FGetWidth(out var value3))
		{
			defaultConfiguration.width = value3;
		}
		if (FGetHeight(out value3))
		{
			defaultConfiguration.height = value3;
		}
		if (FGetLabelFormat(out var rgSegments, out strErrorMsg))
		{
			defaultConfiguration.segments = rgSegments;
		}
		if (CheckBoxEvents.Checked)
		{
			defaultConfiguration.events = true;
		}
		if (CheckBoxForceLock.Checked)
		{
			defaultConfiguration.forcelock = true;
		}
		return defaultConfiguration;
	}

	private bool FGetWidth(out double value)
	{
		bool result = false;
		value = 0.0;
		try
		{
			double num = 3.0;
			if (TextBoxWidth.Text.Length > 0)
			{
				num = double.Parse(TextBoxWidth.Text, cultureInfo);
				if (fMetric)
				{
					num = CentimetersToInches(num);
				}
			}
			if (num >= 0.25 && num <= 20.0)
			{
				value = num;
				result = true;
			}
		}
		catch
		{
		}
		return result;
	}

	private bool FGetHeight(out double value)
	{
		bool result = false;
		value = 0.0;
		try
		{
			double num = 1.0;
			if (TextBoxHeight.Text.Length > 0)
			{
				num = double.Parse(TextBoxHeight.Text, cultureInfo);
				if (fMetric)
				{
					num = CentimetersToInches(num);
				}
			}
			if (num >= 0.25 && num <= 20.0)
			{
				value = num;
				result = true;
			}
		}
		catch
		{
		}
		return result;
	}

	private bool FGetFontName(out string value)
	{
		bool result = false;
		value = "";
		string selectedValue = DropDownFont.SelectedValue;
		if (selectedValue != "_default")
		{
			value = selectedValue;
			result = true;
		}
		return result;
	}

	private bool FGetFontSize(out int value)
	{
		bool result = false;
		value = 0;
		try
		{
			int num = int.Parse(DropDownFontSize.SelectedValue, CultureInfo.InvariantCulture);
			if (num >= 0)
			{
				value = num;
				result = true;
			}
		}
		catch
		{
			value = 10;
		}
		return result;
	}

	private string StrFormatFromSegments(PolicyLabel.ConfigurationSegment[] rgSegments)
	{
		SPFieldCollection val = ((ct == null) ? null : ct.Fields);
		SPFieldCollection val2 = ((list == null) ? null : list.Fields);
		StringBuilder stringBuilder = new StringBuilder();
		if (rgSegments != null)
		{
			for (int i = 0; i < rgSegments.Length; i++)
			{
				if (rgSegments[i].type == PolicyLabel.ConfigurationSegmentType.Metadata)
				{
					string text = null;
					if (val != null || val2 != null)
					{
						if (val != null)
						{
							try
							{
								text = val.GetField(HttpUtility.HtmlDecode(rgSegments[i].content)).Title;
							}
							catch (ArgumentException)
							{
								text = null;
							}
						}
						if (string.IsNullOrEmpty(text) && val2 != null)
						{
							try
							{
								text = val2.GetField(HttpUtility.HtmlDecode(rgSegments[i].content)).Title;
							}
							catch (ArgumentException)
							{
								text = null;
							}
						}
					}
					if (string.IsNullOrEmpty(text))
					{
						text = rgSegments[i].content;
					}
					stringBuilder.Append('{' + text + '}');
				}
				else
				{
					stringBuilder.Append(HttpUtility.HtmlDecode(rgSegments[i].content));
				}
			}
		}
		return stringBuilder.ToString();
	}

	private bool FGetLabelFormat(out PolicyLabel.ConfigurationSegment[] rgSegments, out string strErrorMsg)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		strErrorMsg = null;
		rgSegments = null;
		SPContentType val = ((ct != null || list != null) ? ct : SPControl.GetContextWeb(Context).AvailableContentTypes[SPBuiltInContentTypeId.Item]);
		SPFieldCollection val2 = ((val == null) ? null : val.Fields);
		SPFieldCollection val3 = ((list != null) ? list.Fields : null);
		try
		{
			string text = TextBoxLabelFormat.Text;
			if (text.Length > 1024)
			{
				flag = false;
			}
			text = RemoveUnsupportedCharacters(text);
			TextBoxLabelFormat.Text = text;
			ArrayList arrayList = new ArrayList();
			int num = 0;
			int num2 = 0;
			bool flag2 = false;
			StringBuilder stringBuilder = new StringBuilder();
			for (num = 0; num < text.Length; num++)
			{
				if (!flag)
				{
					break;
				}
				if (text[num] == '{')
				{
					for (num2 = num + 1; num2 < text.Length && text[num2] == '{'; num2++)
					{
					}
					if (flag2)
					{
						flag = false;
						continue;
					}
					if ((num2 - num) % 2 == 0)
					{
						stringBuilder.Append('{', (num2 - num) / 2);
					}
					else
					{
						stringBuilder.Append('{', (num2 - num - 1) / 2);
						if (stringBuilder.Length > 0)
						{
							PolicyLabel.ConfigurationSegment configurationSegment = new PolicyLabel.ConfigurationSegment();
							configurationSegment.content = stringBuilder.ToString();
							configurationSegment.type = PolicyLabel.ConfigurationSegmentType.Literal;
							arrayList.Add(configurationSegment);
							stringBuilder = new StringBuilder();
						}
						flag2 = true;
					}
					num = num2 - 1;
				}
				else if (text[num] == '}')
				{
					for (num2 = num + 1; num2 < text.Length && text[num2] == '}'; num2++)
					{
					}
					if (!flag2)
					{
						if ((num2 - num) % 2 == 1)
						{
							flag = false;
							continue;
						}
						stringBuilder.Append('}', (num2 - num) / 2);
						num = num2 - 1;
						continue;
					}
					flag2 = false;
					if ((num2 - num) % 2 == 0)
					{
						flag = false;
						continue;
					}
					if (stringBuilder.Length > 0)
					{
						PolicyLabel.ConfigurationSegment configurationSegment2 = new PolicyLabel.ConfigurationSegment();
						configurationSegment2.content = stringBuilder.ToString();
						configurationSegment2.type = PolicyLabel.ConfigurationSegmentType.Metadata;
						arrayList.Add(configurationSegment2);
						stringBuilder = new StringBuilder();
					}
					else
					{
						flag = false;
					}
					stringBuilder.Append('}', (num2 - num - 1) / 2);
					num = num2 - 1;
				}
				else
				{
					stringBuilder.Append(text[num]);
				}
			}
			if (flag2)
			{
				flag = false;
			}
			else if (flag && stringBuilder.Length > 0)
			{
				PolicyLabel.ConfigurationSegment configurationSegment3 = new PolicyLabel.ConfigurationSegment();
				configurationSegment3.content = stringBuilder.ToString();
				configurationSegment3.type = PolicyLabel.ConfigurationSegmentType.Literal;
				arrayList.Add(configurationSegment3);
			}
			if (flag && arrayList.Count > 0)
			{
				int num3 = 0;
				SPField val4 = null;
				rgSegments = new PolicyLabel.ConfigurationSegment[arrayList.Count];
				for (num = 0; num < arrayList.Count; num++)
				{
					if (!flag)
					{
						break;
					}
					rgSegments[num] = (PolicyLabel.ConfigurationSegment)arrayList[num];
					if (rgSegments[num].type == PolicyLabel.ConfigurationSegmentType.Metadata)
					{
						num3++;
						val4 = null;
						if (val2 != null)
						{
							try
							{
								val4 = val2.GetField(rgSegments[num].content);
							}
							catch (ArgumentException)
							{
							}
						}
						if (val4 == null && val3 != null)
						{
							try
							{
								val4 = val3.GetField(rgSegments[num].content);
							}
							catch (ArgumentException)
							{
								val4 = null;
							}
						}
						if (val4 == null)
						{
							flag = false;
							strErrorMsg = string.Format(CultureInfo.InvariantCulture, (string)GetGlobalResourceObject("dlcpolicy", "LabelSettings_ErrorInvalidLabelMissingRef"), new object[1] { SPHttpUtility.HtmlEncode(rgSegments[num].content) });
						}
						else if (IsFieldDisplayableInLabel(val4))
						{
							rgSegments[num].content = val4.InternalName;
						}
						else
						{
							flag = false;
							strErrorMsg = string.Format(CultureInfo.InvariantCulture, (string)GetGlobalResourceObject("dlcpolicy", "LabelSettings_ErrorInvalidLabelInvalidRef"), new object[1] { SPHttpUtility.HtmlEncode(rgSegments[num].content) });
						}
					}
					rgSegments[num].content = SPHttpUtility.HtmlEncode(rgSegments[num].content);
				}
				if (num3 > 10)
				{
					strErrorMsg = (string)GetGlobalResourceObject("dlcpolicy", "LabelSettings_ErrorInvalidLabelTooManyRefs");
					flag = false;
				}
			}
		}
		catch
		{
		}
		if (!flag && string.IsNullOrEmpty(strErrorMsg))
		{
			strErrorMsg = (string)GetGlobalResourceObject("dlcpolicy", "LabelSettings_ErrorInvalid");
		}
		return flag;
	}

	private static string RemoveUnsupportedCharacters(string strInput)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		int num2 = 0;
		char[] anyOf = new char[3] { '\n', '\r', '\t' };
		do
		{
			num2 = strInput.IndexOfAny(anyOf, num);
			if (num2 > 0)
			{
				stringBuilder.Append(strInput.Substring(num, num2 - num));
				num = num2 + 1;
			}
		}
		while (num2 >= 0);
		stringBuilder.Append(strInput.Substring(num));
		return stringBuilder.ToString();
	}

	public void ValidateLabelFormat(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		string strErrorMsg = null;
		InitLocale();
		args.IsValid = FGetLabelFormat(out var _, out strErrorMsg);
		if (!args.IsValid)
		{
			CustomValidator customValidator = (CustomValidator)source;
			customValidator.ErrorMessage = strErrorMsg;
		}
	}

	private void SetImageSample()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		PolicyLabel.Configuration currentConfiguration = GetCurrentConfiguration();
		ImageSample.ImageUrl = "LabelImage.aspx?" + ((ct != null) ? (LabelImage.ParamContentTypeID + "=" + HttpUtility.UrlEncode(((object)ct.Id/*cast due to .constrained prefix*/).ToString()) + "&") : "") + ((list != null) ? (LabelImage.ParamListID + "=" + HttpUtility.UrlEncode(list.ID.ToString()) + "&") : "") + LabelImage.ParamPolicy + "=" + HttpUtility.UrlEncode(PolicyLabel.PolicyFromConfiguration(currentConfiguration));
	}

	private void SetToConfiguration(PolicyLabel.Configuration config)
	{
		SetDefaults(fUpdate: false);
		TextBoxLabelFormat.Text = StrFormatFromSegments(config.segments);
		TextBoxWidth.Text = PolicyDimensionToUiDimension(config.width, 3.0);
		TextBoxHeight.Text = PolicyDimensionToUiDimension(config.height, 1.0);
		if (config.fontName == null || DropDownFont.Items.FindByValue(config.fontName) != null)
		{
			DropDownFont.SelectedValue = ((config.fontName == null) ? "_default" : config.fontName);
		}
		try
		{
			DropDownFontSize.SelectedValue = config.fontSize.ToString(CultureInfo.InvariantCulture);
		}
		catch
		{
		}
		try
		{
			DropDownStyle.SelectedValue = config.fontStyle.ToString().ToLowerInvariant().Replace("_", " ");
		}
		catch
		{
		}
		try
		{
			DropDownJustification.SelectedValue = config.justification.ToString().ToLowerInvariant();
		}
		catch
		{
		}
		CheckBoxEvents.Checked = config.events;
		CheckBoxForceLock.Checked = config.forcelock;
		SetImageSample();
	}

	private void SetDefaults(bool fUpdate)
	{
		TextBoxLabelFormat.Text = string.Empty;
		TextBoxWidth.Text = string.Empty;
		TextBoxHeight.Text = string.Empty;
		DropDownFont.SelectedValue = "_default";
		DropDownFontSize.SelectedValue = "10";
		DropDownStyle.SelectedValue = "regular";
		DropDownJustification.SelectedValue = "center";
		CheckBoxEvents.Checked = false;
		CheckBoxForceLock.Checked = false;
		if (fUpdate)
		{
			SetImageSample();
		}
	}

	private string PolicyDimensionToUiDimension(double dimension, double defaultDimension)
	{
		string result = "";
		if (dimension != defaultDimension)
		{
			if (fMetric)
			{
				dimension = Math.Round(InchesToCentimeters(dimension), 2);
			}
			result = dimension.ToString(cultureInfo);
		}
		return result;
	}

	private static double InchesToCentimeters(double inches)
	{
		return inches * 2.54;
	}

	private static double CentimetersToInches(double centimeters)
	{
		return centimeters / 2.54;
	}

	private static bool IsFieldDisplayableInLabel(SPField field)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		if ((int)field.Type != 11 && (int)field.Type != 7 && (int)field.Type != 12 && (int)field.Type != 17 && field.InternalName != "Editor" && field.InternalName != "Author" && field.InternalName != "Modified_x0020_By" && field.InternalName != "Created_x0020_By" && field.InternalName != "Modified" && field.InternalName != "Created" && field.InternalName != "FileLeafRef")
		{
			return !CommonUtility.IsTaxonomyField(field);
		}
		return false;
	}

	public void BtnSampleRefresh_Click(object sender, CommandEventArgs e)
	{
		InitLocale();
		SetImageSample();
	}

	private void InitLocale()
	{
		SPWeb val = ((list != null) ? list.ParentWeb : SPControl.GetContextWeb(Context));
		cultureInfo = ((val != null) ? val.Locale : CultureInfo.CurrentCulture);
		fMetric = new RegionInfo(cultureInfo.LCID).IsMetric;
	}

	public override bool LoadPostData(string postDataKey, NameValueCollection values)
	{
		if (string.IsNullOrEmpty(postDataKey))
		{
			throw new ArgumentNullException("postDataKey");
		}
		if (values == null)
		{
			throw new ArgumentNullException("values");
		}
		string customData = CustomData;
		string text = values[postDataKey];
		if (customData != text)
		{
			CustomData = text;
			return true;
		}
		return false;
	}

	public override void RaisePostDataChangedEvent()
	{
		OnDataChanged(EventArgs.Empty);
	}

	protected virtual void OnDataChanged(EventArgs e)
	{
		if (this.DataChanged != null)
		{
			this.DataChanged(this, e);
		}
	}
}
