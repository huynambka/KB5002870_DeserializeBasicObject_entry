using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020015F3 RID: 5619
	[ClientCallableType(Name = "RequestUserContext", ServerTypeId = "{56E4C4BC-9C90-400C-8EFD-940E74794E3A}")]
	public class SPRequestUserContext
	{
		// Token: 0x0600E527 RID: 58663 RVA: 0x005A051C File Offset: 0x0059E71C
		private SPRequestUserContext(SPContext context)
		{
			this.context = context;
		}

		// Token: 0x170045FF RID: 17919
		// (get) Token: 0x0600E528 RID: 58664 RVA: 0x005A052B File Offset: 0x0059E72B
		[ClientCallableProperty]
		public SPUser User
		{
			get
			{
				return this.context.Web.CurrentUser;
			}
		}

		// Token: 0x17004600 RID: 17920
		// (get) Token: 0x0600E529 RID: 58665 RVA: 0x005A053D File Offset: 0x0059E73D
		public SPContext Context
		{
			get
			{
				return this.context;
			}
		}

		// Token: 0x17004601 RID: 17921
		// (get) Token: 0x0600E52A RID: 58666 RVA: 0x005A0545 File Offset: 0x0059E745
		[ClientCallableProperty]
		public static SPRequestUserContext Current
		{
			get
			{
				return new SPRequestUserContext(SPContext.Current);
			}
		}

		// Token: 0x04009016 RID: 36886
		private SPContext context;
	}
}
