using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200242B RID: 9259
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ImageCrop : WebControl
	{
		// Token: 0x17006D3A RID: 27962
		// (get) Token: 0x06016C24 RID: 93220 RVA: 0x008B0A6C File Offset: 0x008AEC6C
		// (set) Token: 0x06016C25 RID: 93221 RVA: 0x008B0A74 File Offset: 0x008AEC74
		public string Src { get; set; }

		// Token: 0x17006D3B RID: 27963
		// (get) Token: 0x06016C26 RID: 93222 RVA: 0x008B0A7D File Offset: 0x008AEC7D
		// (set) Token: 0x06016C27 RID: 93223 RVA: 0x008B0A85 File Offset: 0x008AEC85
		public string PreviewContainer { get; set; }

		// Token: 0x17006D3C RID: 27964
		// (get) Token: 0x06016C28 RID: 93224 RVA: 0x008B0A8E File Offset: 0x008AEC8E
		// (set) Token: 0x06016C29 RID: 93225 RVA: 0x008B0A96 File Offset: 0x008AEC96
		public int DisplayWidth { get; set; }

		// Token: 0x17006D3D RID: 27965
		// (get) Token: 0x06016C2A RID: 93226 RVA: 0x008B0A9F File Offset: 0x008AEC9F
		// (set) Token: 0x06016C2B RID: 93227 RVA: 0x008B0AA7 File Offset: 0x008AECA7
		public bool LockAspectRatio { get; set; }

		// Token: 0x17006D3E RID: 27966
		// (get) Token: 0x06016C2C RID: 93228 RVA: 0x008B0AB0 File Offset: 0x008AECB0
		// (set) Token: 0x06016C2D RID: 93229 RVA: 0x008B0AB8 File Offset: 0x008AECB8
		public int CropWidth { get; set; }

		// Token: 0x17006D3F RID: 27967
		// (get) Token: 0x06016C2E RID: 93230 RVA: 0x008B0AC1 File Offset: 0x008AECC1
		// (set) Token: 0x06016C2F RID: 93231 RVA: 0x008B0AC9 File Offset: 0x008AECC9
		public int CropHeight { get; set; }

		// Token: 0x17006D40 RID: 27968
		// (get) Token: 0x06016C30 RID: 93232 RVA: 0x008B0AD2 File Offset: 0x008AECD2
		// (set) Token: 0x06016C31 RID: 93233 RVA: 0x008B0AEA File Offset: 0x008AECEA
		public int SelectedX
		{
			get
			{
				this.EnsureChildControls();
				return ImageCrop.ParseOrDefault(this.outX.Value);
			}
			set
			{
				this.EnsureChildControls();
				this.outX.Value = value.ToString(CultureInfo.CurrentCulture);
			}
		}

		// Token: 0x17006D41 RID: 27969
		// (get) Token: 0x06016C32 RID: 93234 RVA: 0x008B0B09 File Offset: 0x008AED09
		// (set) Token: 0x06016C33 RID: 93235 RVA: 0x008B0B21 File Offset: 0x008AED21
		public int SelectedY
		{
			get
			{
				this.EnsureChildControls();
				return ImageCrop.ParseOrDefault(this.outY.Value);
			}
			set
			{
				this.EnsureChildControls();
				this.outY.Value = value.ToString(CultureInfo.CurrentCulture);
			}
		}

		// Token: 0x17006D42 RID: 27970
		// (get) Token: 0x06016C34 RID: 93236 RVA: 0x008B0B40 File Offset: 0x008AED40
		// (set) Token: 0x06016C35 RID: 93237 RVA: 0x008B0B58 File Offset: 0x008AED58
		public int SelectedWidth
		{
			get
			{
				this.EnsureChildControls();
				return ImageCrop.ParseOrDefault(this.outW.Value);
			}
			set
			{
				this.EnsureChildControls();
				this.outW.Value = value.ToString(CultureInfo.CurrentCulture);
			}
		}

		// Token: 0x17006D43 RID: 27971
		// (get) Token: 0x06016C36 RID: 93238 RVA: 0x008B0B77 File Offset: 0x008AED77
		// (set) Token: 0x06016C37 RID: 93239 RVA: 0x008B0B8F File Offset: 0x008AED8F
		public int SelectedHeight
		{
			get
			{
				this.EnsureChildControls();
				return ImageCrop.ParseOrDefault(this.outH.Value);
			}
			set
			{
				this.EnsureChildControls();
				this.outH.Value = value.ToString(CultureInfo.CurrentCulture);
			}
		}

		// Token: 0x17006D44 RID: 27972
		// (get) Token: 0x06016C38 RID: 93240 RVA: 0x008B0BAE File Offset: 0x008AEDAE
		// (set) Token: 0x06016C39 RID: 93241 RVA: 0x008B0BB6 File Offset: 0x008AEDB6
		public string PostLoadAction { get; set; }

		// Token: 0x06016C3A RID: 93242 RVA: 0x008B0BC0 File Offset: 0x008AEDC0
		private static int ParseOrDefault(string value)
		{
			int num;
			if (int.TryParse(value, NumberStyles.Integer, CultureInfo.CurrentCulture, out num))
			{
				return num;
			}
			return 0;
		}

		// Token: 0x17006D45 RID: 27973
		// (get) Token: 0x06016C3B RID: 93243 RVA: 0x008B0BE0 File Offset: 0x008AEDE0
		private bool InitalCoordsSet
		{
			get
			{
				this.EnsureChildControls();
				return !string.IsNullOrEmpty(this.outX.Value) && !string.IsNullOrEmpty(this.outY.Value) && !string.IsNullOrEmpty(this.outW.Value) && !string.IsNullOrEmpty(this.outH.Value);
			}
		}

		// Token: 0x17006D46 RID: 27974
		// (get) Token: 0x06016C3C RID: 93244 RVA: 0x008B0C40 File Offset: 0x008AEE40
		private string StartupScript
		{
			get
			{
				this.EnsureChildControls();
				string text = ((!string.IsNullOrEmpty(this.Src)) ? SPHttpUtility.EcmaScriptStringLiteralEncode(this.Src) : string.Empty);
				return string.Format(CultureInfo.CurrentCulture, "function RenderCropTool_{0}() {{ SP.SOD.executeFunc('{12}', 'ImageCropApp.ImageCropShell', function() {{ var shell = new ImageCropApp.ImageCropShell(); " + (this.InitalCoordsSet ? "shell.setIntialRegion({13}, {14}, {15}, {16}); " : string.Empty) + "shell.init(\"{1}\", document.getElementById(\"{2}\"), document.getElementById(\"{3}\"), {4}, {5}, {6}, {7}, document.getElementById(\"{8}\"), document.getElementById(\"{9}\"), document.getElementById(\"{10}\"), document.getElementById(\"{11}\"), '{17}', '{18}');  }}); }} _spBodyOnLoadFunctionNames.push('RenderCropTool_{0}');", new object[]
				{
					this.ClientID,
					(!SPKillSwitch.IsActivated(new Guid("9AB0F50A-ED40-4772-9E76-F1B4333DE9A4"), "10/30/2017", "ImageUrlEcmaScriptStringLiteralEncode")) ? text : this.Src,
					this.containerBox.ClientID,
					(this.previewBox != null) ? this.previewBox.ClientID : this.PreviewContainer,
					this.LockAspectRatio ? "true" : "false",
					this.CropWidth,
					this.CropHeight,
					this.DisplayWidth,
					this.outX.ClientID,
					this.outY.ClientID,
					this.outW.ClientID,
					this.outH.ClientID,
					ImageCrop.javascriptFilename,
					this.SelectedX,
					this.SelectedY,
					this.SelectedWidth,
					this.SelectedHeight,
					this.CssClass,
					(!string.IsNullOrEmpty(this.PostLoadAction)) ? SPHttpUtility.EcmaScriptStringLiteralEncode(this.PostLoadAction) : string.Empty
				});
			}
		}

		// Token: 0x17006D47 RID: 27975
		// (get) Token: 0x06016C3D RID: 93245 RVA: 0x008B0DF3 File Offset: 0x008AEFF3
		private string imageCropScriptsLoadingScriptKey
		{
			get
			{
				return "UiImageCropScriptsLoadingScriptKey" + this.ClientID;
			}
		}

		// Token: 0x06016C3E RID: 93246 RVA: 0x008B0E05 File Offset: 0x008AF005
		public ImageCrop()
		{
			this.CssClass = "ms-imagecrop";
		}

		// Token: 0x06016C3F RID: 93247 RVA: 0x008B0E18 File Offset: 0x008AF018
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			this.EnsureChildControls();
			base.OnLoad(e);
		}

		// Token: 0x06016C40 RID: 93248 RVA: 0x008B0E28 File Offset: 0x008AF028
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.superContainerBox = new Panel();
			this.containerBox = new Panel();
			this.outX = new HiddenField
			{
				ID = "outX"
			};
			this.outY = new HiddenField
			{
				ID = "outY"
			};
			this.outW = new HiddenField
			{
				ID = "outW"
			};
			this.outH = new HiddenField
			{
				ID = "outH"
			};
			this.superContainerBox.Style[HtmlTextWriterStyle.Margin] = "auto";
			this.superContainerBox.Style[HtmlTextWriterStyle.Position] = "relative";
			this.superContainerBox.Controls.Add(this.containerBox);
			if (this.CropHeight != 0)
			{
				this.superContainerBox.Controls.Add(new LiteralControl("<br />"));
				this.superContainerBox.Controls.Add(new LiteralControl("<br />"));
			}
			if (string.IsNullOrEmpty(this.PreviewContainer))
			{
				this.previewBox = new Panel();
				this.superContainerBox.Controls.Add(new LiteralControl("<p>" + SPHttpUtility.HtmlEncode(SPResource.GetString("ImageCropPreview", new object[0])) + "</p>"));
				this.superContainerBox.Controls.Add(this.previewBox);
			}
			this.superContainerBox.Controls.Add(this.outX);
			this.superContainerBox.Controls.Add(this.outY);
			this.superContainerBox.Controls.Add(this.outW);
			this.superContainerBox.Controls.Add(this.outH);
			this.Controls.Add(this.superContainerBox);
			ScriptLink.RegisterOnDemand(this.Page, ImageCrop.javascriptFilename, false);
		}

		// Token: 0x06016C41 RID: 93249 RVA: 0x008B100C File Offset: 0x008AF20C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!SPPageContentManager.IsStartupScriptRegistered(this.Page, this.imageCropScriptsLoadingScriptKey))
			{
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(ImageCrop), this.imageCropScriptsLoadingScriptKey, this.StartupScript);
			}
		}

		// Token: 0x0400E897 RID: 59543
		protected Panel superContainerBox;

		// Token: 0x0400E898 RID: 59544
		protected Panel containerBox;

		// Token: 0x0400E899 RID: 59545
		protected Panel previewBox;

		// Token: 0x0400E89A RID: 59546
		protected HiddenField outX;

		// Token: 0x0400E89B RID: 59547
		protected HiddenField outY;

		// Token: 0x0400E89C RID: 59548
		protected HiddenField outW;

		// Token: 0x0400E89D RID: 59549
		protected HiddenField outH;

		// Token: 0x0400E89E RID: 59550
		private static string javascriptFilename = "sp.ui.imagecrop.js";
	}
}
