using System;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200240D RID: 9229
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class SaveAndStopEditCommandHandler : SPRibbonCommandHandler, IPostBackEventHandler
	{
		// Token: 0x06016AE9 RID: 92905 RVA: 0x008A9A75 File Offset: 0x008A7C75
		public SaveAndStopEditCommandHandler(SPPageStateControl psc)
			: base(psc)
		{
		}

		// Token: 0x17006CBF RID: 27839
		// (get) Token: 0x06016AEA RID: 92906 RVA: 0x008A9A7E File Offset: 0x008A7C7E
		public override string ClientSideCommandId
		{
			get
			{
				return "PageStateGroupSaveAndStop";
			}
		}

		// Token: 0x06016AEB RID: 92907 RVA: 0x008A9A85 File Offset: 0x008A7C85
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaisePostBackEvent(string eventArgument)
		{
			if (this.parentStateControl.EnsureItemSavedIfEditMode(eventArgument))
			{
				PageStateUtilities.CleanRedirect(this.parentStateControl.ContextUri, false, true);
			}
		}

		// Token: 0x17006CC0 RID: 27840
		// (get) Token: 0x06016AEC RID: 92908 RVA: 0x008A9AA7 File Offset: 0x008A7CA7
		public string ForceSaveCommand
		{
			get
			{
				return this.Page.ClientScript.GetPostBackEventReference(this, "forceSave");
			}
		}

		// Token: 0x17006CC1 RID: 27841
		// (get) Token: 0x06016AED RID: 92909 RVA: 0x008A9AC0 File Offset: 0x008A7CC0
		public override string HandlerCommand
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("SP.Ribbon.PageState.PageStateHandler.ignoreNextUnload = true;");
				stringBuilder.Append(base.DefaultPostbackHandlerCommand);
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17006CC2 RID: 27842
		// (get) Token: 0x06016AEE RID: 92910 RVA: 0x008A9AF2 File Offset: 0x008A7CF2
		public override string IsEnabledHandler
		{
			get
			{
				return "SP.Ribbon.PageState.Handlers.isSaveAndStopEditEnabled();";
			}
		}
	}
}
