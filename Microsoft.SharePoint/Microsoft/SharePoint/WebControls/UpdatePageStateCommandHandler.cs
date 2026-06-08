using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002422 RID: 9250
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class UpdatePageStateCommandHandler : SPRibbonCommandHandler, ICallbackEventHandler
	{
		// Token: 0x06016BA0 RID: 93088 RVA: 0x008AD9E4 File Offset: 0x008ABBE4
		public UpdatePageStateCommandHandler(SPPageStateControl psc)
			: base(psc)
		{
		}

		// Token: 0x17006D0C RID: 27916
		// (get) Token: 0x06016BA1 RID: 93089 RVA: 0x008AD9ED File Offset: 0x008ABBED
		public override string ClientSideCommandId
		{
			get
			{
				return "PageStateUpdatePageState";
			}
		}

		// Token: 0x06016BA2 RID: 93090 RVA: 0x008AD9F4 File Offset: 0x008ABBF4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaiseCallbackEvent(string evtHandler)
		{
		}

		// Token: 0x06016BA3 RID: 93091 RVA: 0x008AD9F6 File Offset: 0x008ABBF6
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual string GetCallbackResult()
		{
			base.RefreshPageState();
			return base.BuildReturnValue(null);
		}

		// Token: 0x17006D0D RID: 27917
		// (get) Token: 0x06016BA4 RID: 93092 RVA: 0x008ADA05 File Offset: 0x008ABC05
		public override string HandlerCommand
		{
			get
			{
				return base.DefaultCallbackHandlerCommand;
			}
		}

		// Token: 0x17006D0E RID: 27918
		// (get) Token: 0x06016BA5 RID: 93093 RVA: 0x008ADA0D File Offset: 0x008ABC0D
		public override string IsEnabledHandler
		{
			get
			{
				return "true;";
			}
		}
	}
}
