using System;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200240C RID: 9228
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class DontSaveAndStopCommandHandler : SPRibbonCommandHandler, IPostBackEventHandler
	{
		// Token: 0x06016AE4 RID: 92900 RVA: 0x008A999C File Offset: 0x008A7B9C
		public DontSaveAndStopCommandHandler(SPPageStateControl psc)
			: base(psc)
		{
		}

		// Token: 0x17006CBC RID: 27836
		// (get) Token: 0x06016AE5 RID: 92901 RVA: 0x008A99A5 File Offset: 0x008A7BA5
		public override string ClientSideCommandId
		{
			get
			{
				return "PageStateGroupDontSaveAndStop";
			}
		}

		// Token: 0x17006CBD RID: 27837
		// (get) Token: 0x06016AE6 RID: 92902 RVA: 0x008A99AC File Offset: 0x008A7BAC
		public override string HandlerCommand
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("if (confirm('");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("PageStateExitNoSaveConfirmation", new object[0])));
				stringBuilder.Append("')) {");
				stringBuilder.Append(base.DefaultPostbackHandlerCommand);
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17006CBE RID: 27838
		// (get) Token: 0x06016AE7 RID: 92903 RVA: 0x008A9A12 File Offset: 0x008A7C12
		public override string IsEnabledHandler
		{
			get
			{
				return "SP.Ribbon.PageState.Handlers.isDontSaveAndStopEnabled();";
			}
		}

		// Token: 0x06016AE8 RID: 92904 RVA: 0x008A9A1C File Offset: 0x008A7C1C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaisePostBackEvent(string eventArgument)
		{
			if (eventArgument == this.ClientSideCommandId)
			{
				ULS.SendTraceTag(909402417U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Console: Current page exited without saving: {0}", new object[] { this.parentStateControl.ContextUri });
				PageStateUtilities.CleanRedirect(this.parentStateControl.ContextUri, false, true);
			}
		}
	}
}
