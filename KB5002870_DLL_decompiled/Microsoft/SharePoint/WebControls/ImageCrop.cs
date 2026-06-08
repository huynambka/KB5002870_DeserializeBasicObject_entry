using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ImageCrop : WebControl
{
	protected Panel superContainerBox;

	protected Panel containerBox;

	protected Panel previewBox;

	protected HiddenField outX;

	protected HiddenField outY;

	protected HiddenField outW;

	protected HiddenField outH;

	private static string javascriptFilename = "sp.ui.imagecrop.js";

	public string Src { get; set; }

	public string PreviewContainer { get; set; }

	public int DisplayWidth { get; set; }

	public bool LockAspectRatio { get; set; }

	public int CropWidth { get; set; }

	public int CropHeight { get; set; }

	public int SelectedX
	{
		get
		{
			EnsureChildControls();
			return ParseOrDefault(outX.Value);
		}
		set
		{
			EnsureChildControls();
			outX.Value = value.ToString(CultureInfo.CurrentCulture);
		}
	}

	public int SelectedY
	{
		get
		{
			EnsureChildControls();
			return ParseOrDefault(outY.Value);
		}
		set
		{
			EnsureChildControls();
			outY.Value = value.ToString(CultureInfo.CurrentCulture);
		}
	}

	public int SelectedWidth
	{
		get
		{
			EnsureChildControls();
			return ParseOrDefault(outW.Value);
		}
		set
		{
			EnsureChildControls();
			outW.Value = value.ToString(CultureInfo.CurrentCulture);
		}
	}

	public int SelectedHeight
	{
		get
		{
			EnsureChildControls();
			return ParseOrDefault(outH.Value);
		}
		set
		{
			EnsureChildControls();
			outH.Value = value.ToString(CultureInfo.CurrentCulture);
		}
	}

	public string PostLoadAction { get; set; }

	private bool InitalCoordsSet
	{
		get
		{
			EnsureChildControls();
			if (!string.IsNullOrEmpty(outX.Value) && !string.IsNullOrEmpty(outY.Value) && !string.IsNullOrEmpty(outW.Value))
			{
				return !string.IsNullOrEmpty(outH.Value);
			}
			return false;
		}
	}

	private string StartupScript
	{
		get
		{
			EnsureChildControls();
			string text = ((!string.IsNullOrEmpty(Src)) ? SPHttpUtility.EcmaScriptStringLiteralEncode(Src) : string.Empty);
			return string.Format(CultureInfo.CurrentCulture, "function RenderCropTool_{0}() {{ SP.SOD.executeFunc('{12}', 'ImageCropApp.ImageCropShell', function() {{ var shell = new ImageCropApp.ImageCropShell(); " + (InitalCoordsSet ? "shell.setIntialRegion({13}, {14}, {15}, {16}); " : string.Empty) + "shell.init(\"{1}\", document.getElementById(\"{2}\"), document.getElementById(\"{3}\"), {4}, {5}, {6}, {7}, document.getElementById(\"{8}\"), document.getElementById(\"{9}\"), document.getElementById(\"{10}\"), document.getElementById(\"{11}\"), '{17}', '{18}');  }}); }} _spBodyOnLoadFunctionNames.push('RenderCropTool_{0}');", ClientID, (!SPKillSwitch.IsActivated(new Guid("9AB0F50A-ED40-4772-9E76-F1B4333DE9A4"), "10/30/2017", "ImageUrlEcmaScriptStringLiteralEncode")) ? text : Src, containerBox.ClientID, (previewBox != null) ? previewBox.ClientID : PreviewContainer, LockAspectRatio ? "true" : "false", CropWidth, CropHeight, DisplayWidth, outX.ClientID, outY.ClientID, outW.ClientID, outH.ClientID, javascriptFilename, SelectedX, SelectedY, SelectedWidth, SelectedHeight, CssClass, (!string.IsNullOrEmpty(PostLoadAction)) ? SPHttpUtility.EcmaScriptStringLiteralEncode(PostLoadAction) : string.Empty);
		}
	}

	private string imageCropScriptsLoadingScriptKey => "UiImageCropScriptsLoadingScriptKey" + ClientID;

	private static int ParseOrDefault(string value)
	{
		if (int.TryParse(value, NumberStyles.Integer, CultureInfo.CurrentCulture, out var result))
		{
			return result;
		}
		return 0;
	}

	public ImageCrop()
	{
		CssClass = "ms-imagecrop";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		EnsureChildControls();
		base.OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		superContainerBox = new Panel();
		containerBox = new Panel();
		outX = new HiddenField
		{
			ID = "outX"
		};
		outY = new HiddenField
		{
			ID = "outY"
		};
		outW = new HiddenField
		{
			ID = "outW"
		};
		outH = new HiddenField
		{
			ID = "outH"
		};
		superContainerBox.Style[HtmlTextWriterStyle.Margin] = "auto";
		superContainerBox.Style[HtmlTextWriterStyle.Position] = "relative";
		superContainerBox.Controls.Add(containerBox);
		if (CropHeight != 0)
		{
			superContainerBox.Controls.Add(new LiteralControl("<br />"));
			superContainerBox.Controls.Add(new LiteralControl("<br />"));
		}
		if (string.IsNullOrEmpty(PreviewContainer))
		{
			previewBox = new Panel();
			superContainerBox.Controls.Add(new LiteralControl("<p>" + SPHttpUtility.HtmlEncode(SPResource.GetString("ImageCropPreview")) + "</p>"));
			superContainerBox.Controls.Add(previewBox);
		}
		superContainerBox.Controls.Add(outX);
		superContainerBox.Controls.Add(outY);
		superContainerBox.Controls.Add(outW);
		superContainerBox.Controls.Add(outH);
		Controls.Add(superContainerBox);
		ScriptLink.RegisterOnDemand(Page, javascriptFilename, localizable: false);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!SPPageContentManager.IsStartupScriptRegistered(Page, imageCropScriptsLoadingScriptKey))
		{
			SPPageContentManager.RegisterStartupScript(Page, typeof(ImageCrop), imageCropScriptsLoadingScriptKey, StartupScript);
		}
	}
}
