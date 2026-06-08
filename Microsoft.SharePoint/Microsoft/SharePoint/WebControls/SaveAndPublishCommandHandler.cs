using System;
using System.Security.Permissions;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200240F RID: 9231
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class SaveAndPublishCommandHandler : PublishCommandHandler
	{
		// Token: 0x06016AF9 RID: 92921 RVA: 0x008A9EA3 File Offset: 0x008A80A3
		public SaveAndPublishCommandHandler(SPPageStateControl psc)
			: base(psc)
		{
		}

		// Token: 0x17006CC7 RID: 27847
		// (get) Token: 0x06016AFA RID: 92922 RVA: 0x008A9EAC File Offset: 0x008A80AC
		public override string ClientSideCommandId
		{
			get
			{
				return "PageStateGroupSaveAndPublish";
			}
		}

		// Token: 0x17006CC8 RID: 27848
		// (get) Token: 0x06016AFB RID: 92923 RVA: 0x008A9EB3 File Offset: 0x008A80B3
		public override string IsEnabledHandler
		{
			get
			{
				return "SP.Ribbon.PageState.Handlers.isSaveAndPublishEnabled();";
			}
		}
	}
}
