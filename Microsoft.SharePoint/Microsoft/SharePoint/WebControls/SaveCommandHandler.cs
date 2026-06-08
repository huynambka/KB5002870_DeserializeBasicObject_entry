using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200240A RID: 9226
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class SaveCommandHandler : SPRibbonCommandHandler, IPostBackEventHandler
	{
		// Token: 0x06016ADA RID: 92890 RVA: 0x008A981E File Offset: 0x008A7A1E
		public SaveCommandHandler(SPPageStateControl psc)
			: base(psc)
		{
		}

		// Token: 0x17006CB7 RID: 27831
		// (get) Token: 0x06016ADB RID: 92891 RVA: 0x008A9827 File Offset: 0x008A7A27
		public override string ClientSideCommandId
		{
			get
			{
				return "PageStateGroupSave";
			}
		}

		// Token: 0x06016ADC RID: 92892 RVA: 0x008A9830 File Offset: 0x008A7A30
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaisePostBackEvent(string eventArgument)
		{
			if (eventArgument == this.ClientSideCommandId)
			{
				if (!this.parentStateControl.EnsureItemSavedIfEditMode(false))
				{
					return;
				}
				string text = PageStateUtilities.AddQueryStringParameterToUrl(this.parentStateControl.ContextUri, "ControlMode", "Edit");
				text = PageStateUtilities.AddQueryStringParameterToUrl(text, "DisplayMode", "Design");
				SPRedirectFlags spredirectFlags = SPRedirectFlags.DoNotEncodeUrl;
				SPUtility.Redirect(text, spredirectFlags, HttpContext.Current);
			}
		}

		// Token: 0x17006CB8 RID: 27832
		// (get) Token: 0x06016ADD RID: 92893 RVA: 0x008A9896 File Offset: 0x008A7A96
		public override string HandlerCommand
		{
			get
			{
				return base.DefaultPostbackHandlerCommand;
			}
		}

		// Token: 0x17006CB9 RID: 27833
		// (get) Token: 0x06016ADE RID: 92894 RVA: 0x008A989E File Offset: 0x008A7A9E
		public override string IsEnabledHandler
		{
			get
			{
				return "SP.Ribbon.PageState.Handlers.isSaveEnabled();";
			}
		}
	}
}
