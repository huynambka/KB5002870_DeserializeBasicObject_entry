using System;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DA0 RID: 11680
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public abstract class ToolPart : EditorPartAdapter
	{
		// Token: 0x17009371 RID: 37745
		// (get) Token: 0x0601C52D RID: 116013 RVA: 0x009A7A88 File Offset: 0x009A5C88
		internal new WebPartManager WebPartManager
		{
			get
			{
				WebPartManager webPartManager = null;
				if (this.Page != null)
				{
					webPartManager = WebPartManager.GetCurrentWebPartManager(this.Page);
				}
				return webPartManager;
			}
		}

		// Token: 0x17009372 RID: 37746
		// (get) Token: 0x0601C52E RID: 116014 RVA: 0x009A7AAC File Offset: 0x009A5CAC
		internal SPWeb Web
		{
			get
			{
				if (this.WebPartManager is SPWebPartManager)
				{
					return ((SPWebPartManager)this.WebPartManager).Web;
				}
				return null;
			}
		}

		// Token: 0x17009373 RID: 37747
		// (get) Token: 0x0601C52F RID: 116015 RVA: 0x009A7ACD File Offset: 0x009A5CCD
		internal BrowserType BrowserType
		{
			get
			{
				return SmartControl.GetBrowserType(this.WebPartManager);
			}
		}

		// Token: 0x17009374 RID: 37748
		// (get) Token: 0x0601C530 RID: 116016 RVA: 0x009A7ADA File Offset: 0x009A5CDA
		public override bool Display
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17009375 RID: 37749
		// (get) Token: 0x0601C532 RID: 116018 RVA: 0x009A7AFE File Offset: 0x009A5CFE
		// (set) Token: 0x0601C531 RID: 116017 RVA: 0x009A7ADD File Offset: 0x009A5CDD
		public bool AllowMinimize
		{
			get
			{
				return this._allowMinimize;
			}
			set
			{
				this._allowMinimize = value;
				if (!this._allowMinimize && this.ChromeState == PartChromeState.Minimized)
				{
					this.ChromeState = PartChromeState.Normal;
				}
			}
		}

		// Token: 0x17009376 RID: 37750
		// (get) Token: 0x0601C534 RID: 116020 RVA: 0x009A7B0F File Offset: 0x009A5D0F
		// (set) Token: 0x0601C533 RID: 116019 RVA: 0x009A7B06 File Offset: 0x009A5D06
		public bool UseDefaultStyles
		{
			get
			{
				return this._useDefaultStyles;
			}
			set
			{
				this._useDefaultStyles = value;
			}
		}

		// Token: 0x17009377 RID: 37751
		// (get) Token: 0x0601C536 RID: 116022 RVA: 0x009A7B25 File Offset: 0x009A5D25
		// (set) Token: 0x0601C535 RID: 116021 RVA: 0x009A7B17 File Offset: 0x009A5D17
		public sealed override string Title
		{
			get
			{
				return Utility.GetMemberString(this._title);
			}
			set
			{
				Utility.SetMemberString(ref this._title, value);
			}
		}

		// Token: 0x17009378 RID: 37752
		// (get) Token: 0x0601C538 RID: 116024 RVA: 0x009A7B58 File Offset: 0x009A5D58
		// (set) Token: 0x0601C537 RID: 116023 RVA: 0x009A7B32 File Offset: 0x009A5D32
		[Obsolete("Use ChromeState instead.")]
		public FrameState FrameState
		{
			get
			{
				return WebPart.ConvertToWSSFrameState(this.ChromeState);
			}
			set
			{
				this.ChromeState = WebPart.ConvertToAspPartChromeState(value);
				if (this.ChromeState == PartChromeState.Minimized && !this._allowMinimize)
				{
					this.ChromeState = PartChromeState.Normal;
				}
			}
		}

		// Token: 0x17009379 RID: 37753
		// (get) Token: 0x0601C53A RID: 116026 RVA: 0x009A7B73 File Offset: 0x009A5D73
		// (set) Token: 0x0601C539 RID: 116025 RVA: 0x009A7B65 File Offset: 0x009A5D65
		[Obsolete("Use ChromeType instead.")]
		public FrameType FrameType
		{
			get
			{
				return WebPart.ConvertToWSSFrameType(this.ChromeType);
			}
			set
			{
				this.ChromeType = WebPart.ConvertToAspPartChromeType(value);
			}
		}

		// Token: 0x1700937A RID: 37754
		// (get) Token: 0x0601C53B RID: 116027 RVA: 0x009A7B80 File Offset: 0x009A5D80
		public string Qualifier
		{
			get
			{
				return this.ClientID;
			}
		}

		// Token: 0x0601C53C RID: 116028 RVA: 0x009A7B88 File Offset: 0x009A5D88
		protected ToolPart()
		{
			ULS.SendTraceTag(946156850U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "Usage: ToolPart instantiated: {0}", new object[] { base.GetType().ToString() });
		}

		// Token: 0x0601C53D RID: 116029 RVA: 0x009A7BE0 File Offset: 0x009A5DE0
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (!SmartControl.GetIE50UpRender(this.WebPartManager))
			{
				this.AllowMinimize = false;
			}
		}

		// Token: 0x0601C53E RID: 116030 RVA: 0x009A7C00 File Offset: 0x009A5E00
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected sealed override bool ApplyChangesInternal()
		{
			bool flag = true;
			try
			{
				this.ApplyChanges();
			}
			catch (Exception ex)
			{
				if (ex is SecurityException || ex is PolicyException)
				{
					throw;
				}
				this.ErrorText = ToolPane.GetErrorText(ex, this.WebPartManager.DisplayMode);
				flag = false;
			}
			return flag;
		}

		// Token: 0x1700937B RID: 37755
		// (get) Token: 0x0601C540 RID: 116032 RVA: 0x009A7C61 File Offset: 0x009A5E61
		// (set) Token: 0x0601C53F RID: 116031 RVA: 0x009A7C58 File Offset: 0x009A5E58
		public string ErrorText
		{
			get
			{
				return this._errorText;
			}
			set
			{
				this._errorText = value;
			}
		}

		// Token: 0x0601C541 RID: 116033 RVA: 0x009A7C69 File Offset: 0x009A5E69
		public new virtual void ApplyChanges()
		{
		}

		// Token: 0x0601C542 RID: 116034 RVA: 0x009A7C6B File Offset: 0x009A5E6B
		public virtual void CancelChanges()
		{
		}

		// Token: 0x0601C543 RID: 116035 RVA: 0x009A7C6D File Offset: 0x009A5E6D
		public override void SyncChanges()
		{
		}

		// Token: 0x1700937C RID: 37756
		// (get) Token: 0x0601C544 RID: 116036 RVA: 0x009A7C6F File Offset: 0x009A5E6F
		protected internal ToolPane ParentToolPane
		{
			get
			{
				return this.Parent as ToolPane;
			}
		}

		// Token: 0x0601C545 RID: 116037 RVA: 0x009A7C7C File Offset: 0x009A5E7C
		protected sealed override void Render(HtmlTextWriter writer)
		{
			this.RenderToolPart(writer);
		}

		// Token: 0x0601C546 RID: 116038 RVA: 0x009A7C85 File Offset: 0x009A5E85
		protected virtual void RenderToolPart(HtmlTextWriter output)
		{
			this.RenderChildren(output);
		}

		// Token: 0x04017911 RID: 96529
		private bool _allowMinimize = true;

		// Token: 0x04017912 RID: 96530
		private bool _useDefaultStyles = true;

		// Token: 0x04017913 RID: 96531
		private string _title;

		// Token: 0x04017914 RID: 96532
		private string _errorText = string.Empty;
	}
}
