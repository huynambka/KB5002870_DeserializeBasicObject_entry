using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FDF RID: 12255
	[SupportsAttributeMarkup(true)]
	[ParseChildren(true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class WikiContentWebpart : WebPart
	{
		// Token: 0x0601DA88 RID: 121480 RVA: 0x00A3A304 File Offset: 0x00A38504
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public WikiContentWebpart()
		{
			this.ChromeType = PartChromeType.None;
		}

		// Token: 0x17009872 RID: 39026
		// (get) Token: 0x0601DA89 RID: 121481 RVA: 0x00A3A31E File Offset: 0x00A3851E
		// (set) Token: 0x0601DA8A RID: 121482 RVA: 0x00A3A326 File Offset: 0x00A38526
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public string Content
		{
			get
			{
				return this._content;
			}
			set
			{
				this._content = value;
			}
		}

		// Token: 0x17009873 RID: 39027
		// (get) Token: 0x0601DA8B RID: 121483 RVA: 0x00A3A32F File Offset: 0x00A3852F
		// (set) Token: 0x0601DA8C RID: 121484 RVA: 0x00A3A337 File Offset: 0x00A38537
		public string Directive
		{
			get
			{
				return this._directive;
			}
			set
			{
				this._directive = value;
			}
		}

		// Token: 0x0601DA8D RID: 121485 RVA: 0x00A3A340 File Offset: 0x00A38540
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected internal override bool RequiresWebPartClientScript()
		{
			return false;
		}

		// Token: 0x0601DA8E RID: 121486 RVA: 0x00A3A344 File Offset: 0x00A38544
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (!this.Visible || this.Page == null)
			{
				return;
			}
			if (this.Page.AppRelativeVirtualPath == null)
			{
				this.Page.AppRelativeVirtualPath = SPRequestModuleData.specialVirtualPathForParseControl;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			try
			{
				EditingPageParser.VerifyControlOnSafeList(this.Directive + this.Content, null, contextWeb, true, false);
			}
			catch (SafeControls.UnsafeControlException ex)
			{
				ULS.SendTraceTag(539068484U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "CreateChildControls catch exception on VerifyControlOnSafeList Exception: {0}", new object[] { ex });
			}
			Control control;
			using (new AllowUnsafeControlsOverride())
			{
				control = this.Page.ParseControl(this.Directive + this.Content, false);
			}
			this.AddParsedSubObject(control);
		}

		// Token: 0x04018CDA RID: 101594
		private string _content;

		// Token: 0x04018CDB RID: 101595
		private string _directive = "<%@ Register TagPrefix=\"SharePoint\" Namespace=\"Microsoft.Sharepoint.WebControls\" Assembly=\"Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" %>";
	}
}
