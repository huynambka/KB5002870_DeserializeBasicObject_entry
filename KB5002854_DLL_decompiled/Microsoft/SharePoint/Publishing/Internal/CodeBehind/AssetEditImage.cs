using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class AssetEditImage : UnsecuredLayoutsPageBase
{
	protected TextBox assetAlternateTextTextbox;

	protected AssetUrlSelector assetSelectedImage;

	protected AssetUrlSelector assetImageHyperlink;

	protected PlaceHolder assetHyperlinkSection;

	protected TextBox assetHorizontalSpacingTextbox;

	protected TextBox assetVerticalSpacingTextbox;

	protected TextBox assetBorderTextbox;

	protected TextBox assetImageHeightTextbox;

	protected TextBox assetImageWidthTextbox;

	protected RangeValidator assetImageHeightValidator;

	protected RangeValidator assetImageWidthValidator;

	protected RadioButton assetSizeRadioButtonSpecifySize;

	protected RadioButton assetSizeRadioButtonUseDefault;

	protected DropDownList assetAlignmentDropDown;

	protected CheckBox assetNewWindowCheckbox;

	protected CheckBox assetSizeRepectAspectRatio;

	protected Label assetSizeAspectRatioDynamicInstructions;

	protected DropDownList assetImageRendition;

	protected PlaceHolder assetRenditionSection;

	private bool ShouldForceImageSize
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["ShouldForceImageSize"];
			if (obj == null || !(obj is bool))
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			((Control)(object)this).ViewState["ShouldForceImageSize"] = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		MasterPage master = ((Control)(object)this).Page.Master;
		DialogMaster val = (DialogMaster)(object)((master is DialogMaster) ? master : null);
		if (val != null)
		{
			val.OkButton.Click += ButtonAssetEditImage_Click;
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				val.StrictMode = true;
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			InitializeLaunchedDialog();
		}
		string text = "    var APD_imageHeightTextFieldClientID = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(assetImageHeightTextbox.ClientID) + "\";\n    var APD_imageWidthTextFieldClientID = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(assetImageWidthTextbox.ClientID) + "\";\n    var APD_imageSpecifySizeRadioBtnClientID = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(assetSizeRadioButtonSpecifySize.ClientID) + "\";\n    var APD_imageAspectRatioCheckboxClientID = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(assetSizeRepectAspectRatio.ClientID) + "\";\n    var APD_shouldForceImageSize = " + (ShouldForceImageSize ? "true" : "false") + ";\n    var APD_imageAspectRatioInstructionsClientID = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(assetSizeAspectRatioDynamicInstructions.ClientID) + "\";\n";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(AssetEditImage), "SizeControlState", text);
		if (assetSizeRadioButtonSpecifySize.Checked && !ShouldForceImageSize)
		{
			assetImageHeightValidator.Enabled = true;
			assetImageWidthValidator.Enabled = true;
			assetImageHeightTextbox.Enabled = true;
			assetImageWidthTextbox.Enabled = true;
			assetSizeRepectAspectRatio.Enabled = true;
		}
		else
		{
			assetImageHeightValidator.Enabled = false;
			assetImageWidthValidator.Enabled = false;
			assetImageHeightTextbox.Enabled = false;
			assetImageWidthTextbox.Enabled = false;
			assetSizeRepectAspectRatio.Enabled = false;
		}
		assetSizeRepectAspectRatio.Attributes["onload"] = "APD_OnAspectRatioChecked(this);";
	}

	private void InitializeLaunchedDialog()
	{
		string text = ((Page)this).Request.QueryString["AssetUrl"];
		ImageUrlWithRendition imageUrlWithRendition = null;
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			imageUrlWithRendition = ImageUrlWithRendition.ParseUrl(text);
			if (imageUrlWithRendition != null)
			{
				text = imageUrlWithRendition.SourceUrl;
			}
		}
		assetSelectedImage.AssetUrl = text;
		assetSelectedImage.ValidateUrl = true;
		if ("true" != ((Page)this).Request.QueryString["ManageHyperlink"])
		{
			assetHyperlinkSection.Visible = false;
			assetImageHyperlink.AssetUrl = string.Empty;
			assetNewWindowCheckbox.Checked = false;
		}
		else
		{
			assetHyperlinkSection.Visible = true;
			assetImageHyperlink.AssetUrl = ((Page)this).Request.QueryString["Hyperlink"];
			assetImageHyperlink.ValidateUrl = true;
			assetNewWindowCheckbox.Checked = "_blank" == ((Page)this).Request.QueryString["Target"];
		}
		if ("false" == ((Control)(object)this).Context.Request.QueryString["AllowExternalUrls"])
		{
			assetSelectedImage.AllowExternalUrls = false;
			assetImageHyperlink.AllowExternalUrls = false;
		}
		assetAlternateTextTextbox.Text = ((Page)this).Request.QueryString["AssetText"];
		assetBorderTextbox.Text = ((Page)this).Request.QueryString["Border"];
		assetHorizontalSpacingTextbox.Text = ((Page)this).Request.QueryString["HSpacing"];
		assetVerticalSpacingTextbox.Text = ((Page)this).Request.QueryString["VSpacing"];
		string text2 = ((Page)this).Request.QueryString["Alignment"];
		if (!string.IsNullOrEmpty(text2))
		{
			text2 = text2.ToUpperInvariant();
			if (assetAlignmentDropDown.Items.FindByValue(text2) != null)
			{
				assetAlignmentDropDown.SelectedValue = text2;
			}
		}
		string text3 = ((Page)this).Request.QueryString["Height"];
		string text4 = ((Page)this).Request.QueryString["Width"];
		string text5 = ((Page)this).Request.QueryString["UseDefaultSize"];
		string text6 = ((Page)this).Request.QueryString["DisplayHeight"];
		string text7 = ((Page)this).Request.QueryString["DisplayWidth"];
		string s = ((Page)this).Request.QueryString["RenditionId"];
		bool enabled = false;
		if (!int.TryParse(s, out var result) && result > 0)
		{
			result = imageUrlWithRendition?.RenditionId ?? (-1);
			enabled = true;
		}
		bool flag = false;
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			ImageRenditionCollection renditionsCached = SiteImageRenditions.GetRenditionsCached(((UnsecuredLayoutsPageBase)this).Site.ID);
			if (renditionsCached == null || renditionsCached.Count == 0)
			{
				assetRenditionSection.Visible = false;
			}
			else
			{
				foreach (ImageRendition item in renditionsCached)
				{
					assetImageRendition.Items.Add(new ListItem(item.DisplayFullName, item.Id.ToString(CultureInfo.InvariantCulture)));
					if (result == item.Id)
					{
						assetImageRendition.SelectedIndex = checked(assetImageRendition.Items.Count - 1);
						assetImageRendition.Enabled = enabled;
						flag = true;
					}
				}
			}
		}
		int result2 = 0;
		if (int.TryParse(text6, out result2) && result2 > 0)
		{
			assetImageHeightTextbox.Text = text6;
		}
		int result3 = 0;
		if (int.TryParse(text7, out result3) && result3 > 0)
		{
			assetImageWidthTextbox.Text = text7;
		}
		if (result3 > 0 || result2 > 0 || flag)
		{
			ShouldForceImageSize = true;
			assetSizeRadioButtonSpecifySize.Checked = true;
			assetSizeRadioButtonSpecifySize.Enabled = false;
			assetSizeRadioButtonUseDefault.Enabled = false;
			assetImageWidthTextbox.Enabled = false;
			assetImageHeightTextbox.Enabled = false;
			assetSizeRepectAspectRatio.Enabled = false;
		}
		if (!ShouldForceImageSize)
		{
			result2 = 0;
			if (int.TryParse(text3, out result2) && result2 > 0)
			{
				assetImageHeightTextbox.Text = text3;
			}
			result3 = 0;
			if (int.TryParse(text4, out result3) && result3 > 0)
			{
				assetImageWidthTextbox.Text = text4;
			}
			if (text5 == "false" && (result3 > 0 || result2 > 0))
			{
				assetSizeRadioButtonSpecifySize.Checked = true;
			}
		}
		if (result3 > 0 && result2 > 0)
		{
			assetSizeRepectAspectRatio.Checked = false;
		}
		else
		{
			assetSizeRepectAspectRatio.Checked = true;
		}
	}

	private string GetResultClientScript()
	{
		bool visible = assetHyperlinkSection.Visible;
		bool flag = string.IsNullOrEmpty(assetSelectedImage.AssetUrl) || CommonUtilities.IsLinkUrlValid(assetSelectedImage.AssetUrl);
		bool flag2 = !visible || string.IsNullOrEmpty(assetImageHyperlink.AssetUrl) || CommonUtilities.IsLinkUrlValid(assetImageHyperlink.AssetUrl);
		if (!flag || !flag2)
		{
			return "alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("AssetPickerDialogInvalidUrlErrorMessageText")) + "');";
		}
		string text = "";
		string text2 = "";
		if (assetSizeRadioButtonSpecifySize.Checked)
		{
			text = assetImageWidthTextbox.Text;
			text2 = assetImageHeightTextbox.Text;
		}
		string text3 = assetSelectedImage.AssetUrl;
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			ImageUrlWithRendition imageUrlWithRendition = ImageUrlWithRendition.ParseUrl(text3);
			if (imageUrlWithRendition != null)
			{
				imageUrlWithRendition.RenditionId = ((assetImageRendition.SelectedIndex >= 0) ? Convert.ToInt32(assetImageRendition.SelectedValue, CultureInfo.InvariantCulture) : (-1));
				imageUrlWithRendition.Width = ((!string.IsNullOrEmpty(text)) ? Convert.ToInt32(text, CultureInfo.InvariantCulture) : 0);
				imageUrlWithRendition.Height = ((!string.IsNullOrEmpty(text2)) ? Convert.ToInt32(text2, CultureInfo.InvariantCulture) : 0);
				text3 = imageUrlWithRendition.CompleteUrl;
			}
		}
		string format = "\n var objImageAsset = new ImageAsset(\"{0}\");\n\nwith( objImageAsset )\n";
		string text4 = string.Format(CultureInfo.InvariantCulture, format, new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(text3) });
		text4 += "{\n";
		text4 = text4 + "  AssetText = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(assetAlternateTextTextbox.Text) + "\";\n";
		text4 = text4 + "  Alignment = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(assetAlignmentDropDown.SelectedValue) + "\";\n";
		text4 = text4 + "  HSpacing = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(assetHorizontalSpacingTextbox.Text) + "\";\n";
		text4 = text4 + "  VSpacing = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(assetVerticalSpacingTextbox.Text) + "\";\n";
		text4 = text4 + "  Border = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(assetBorderTextbox.Text) + "\";\n";
		text4 = text4 + "  Height = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "\";\n";
		text4 = text4 + "  Width = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "\";\n";
		if (visible)
		{
			text4 = text4 + "  Hyperlink = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(assetImageHyperlink.AssetUrl) + "\";\n";
			text4 = ((!assetNewWindowCheckbox.Checked) ? (text4 + "  Target = \"\";\n") : (text4 + "  Target = \"_blank\";\n"));
		}
		else
		{
			text4 += "  Hyperlink = \"\";\n";
			text4 += "  Target = \"\";\n";
		}
		text4 = ((!assetSizeRadioButtonSpecifySize.Checked) ? (text4 + "  UseDefaultSize = true;\n") : (text4 + "  UseDefaultSize = false;\n"));
		text4 += "}\n";
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			text4 += "setModalDialogReturnValue(window,objImageAsset);\n";
			return text4 + "window.close();\n";
		}
		text4 += "var modalDialog = SP.UI.ModalDialog.get_childDialog();\n";
		text4 += "if(APD_Def(modalDialog))";
		text4 += "{\n";
		text4 += "     modalDialog.set_returnValue(objImageAsset);";
		text4 += "     modalDialog.close(SP.UI.DialogResult.OK);";
		return text4 + "}\n";
	}

	protected void ButtonAssetEditImage_Click(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsValid)
		{
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(AssetEditImage), "ButtonAssetEditImageCloseDialog", GetResultClientScript());
		}
	}
}
