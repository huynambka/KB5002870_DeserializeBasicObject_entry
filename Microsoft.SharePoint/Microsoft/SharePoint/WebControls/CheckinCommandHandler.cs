using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002411 RID: 9233
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class CheckinCommandHandler : SPRibbonCommandHandler, IPostBackEventHandler
	{
		// Token: 0x06016B03 RID: 92931 RVA: 0x008A9FBB File Offset: 0x008A81BB
		public CheckinCommandHandler(SPPageStateControl psc)
			: base(psc)
		{
		}

		// Token: 0x17006CCD RID: 27853
		// (get) Token: 0x06016B04 RID: 92932 RVA: 0x008A9FC4 File Offset: 0x008A81C4
		public override string ClientSideCommandId
		{
			get
			{
				return "PageStateGroupCheckin";
			}
		}

		// Token: 0x17006CCE RID: 27854
		// (get) Token: 0x06016B05 RID: 92933 RVA: 0x008A9FCB File Offset: 0x008A81CB
		protected override string WaitForCallbackStringId
		{
			get
			{
				return "PageStateWaitScreenCheckingIn";
			}
		}

		// Token: 0x17006CCF RID: 27855
		// (get) Token: 0x06016B06 RID: 92934 RVA: 0x008A9FD2 File Offset: 0x008A81D2
		public override string HandlerCommand
		{
			get
			{
				return base.DefaultPostbackHandlerCommand;
			}
		}

		// Token: 0x17006CD0 RID: 27856
		// (get) Token: 0x06016B07 RID: 92935 RVA: 0x008A9FDA File Offset: 0x008A81DA
		public override string IsEnabledHandler
		{
			get
			{
				return "SP.Ribbon.PageState.Handlers.isCheckinEnabled();";
			}
		}

		// Token: 0x06016B08 RID: 92936 RVA: 0x008A9FE4 File Offset: 0x008A81E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaisePostBackEvent(string eventArgument)
		{
			if (eventArgument == this.ClientSideCommandId)
			{
				if (!this.parentStateControl.EnsureItemSavedIfEditMode(false))
				{
					return;
				}
				if (!SPPageStateContext.IsCheckedOutByOtherUser(SPPageStateContext.ContextualFile))
				{
					SPPageStateControl.RedirectToEditPropertiesPageIfAnyMissingRequiredFields(true);
					string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, SPPageStateControl.InputCommentsClientId, SPRequestParameterSource.Form);
					SPPageStateContext.ContextualFile.CheckIn(value, SPCheckinType.MinorCheckIn);
					ULS.SendTraceTag(909402489U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Console: Checked in current page: {0}", new object[] { this.parentStateControl.ContextUri });
					PageStateUtilities.CleanRedirect(this.parentStateControl.ContextUri, false, true);
					return;
				}
				ULS.SendTraceTag(909402979U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Failed to check in page: {0}, because it is checked out to another user", new object[] { this.parentStateControl.ContextUri });
				base.SetGenericErrorMessage(SPResource.GetString("PageStatePageCheckedOutBySomebodyElse", new object[0]));
			}
		}
	}
}
