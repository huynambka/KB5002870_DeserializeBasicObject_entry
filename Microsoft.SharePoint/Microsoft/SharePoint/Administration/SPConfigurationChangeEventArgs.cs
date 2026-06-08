using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008A2 RID: 2210
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPConfigurationChangeEventArgs : EventArgs
	{
		// Token: 0x06005B2A RID: 23338 RVA: 0x002B9BFB File Offset: 0x002B7DFB
		internal SPConfigurationChangeEventArgs(SPFarm farm, Guid objectId, SPPersistedObjectChangeEvent changeEvent)
		{
			this.m_Farm = farm;
			this.m_ObjectId = objectId;
			this.m_ChangeEvent = changeEvent;
		}

		// Token: 0x17001981 RID: 6529
		// (get) Token: 0x06005B2B RID: 23339 RVA: 0x002B9C18 File Offset: 0x002B7E18
		public Guid ObjectId
		{
			get
			{
				return this.m_ObjectId;
			}
		}

		// Token: 0x17001982 RID: 6530
		// (get) Token: 0x06005B2C RID: 23340 RVA: 0x002B9C20 File Offset: 0x002B7E20
		internal SPFarm Farm
		{
			get
			{
				return this.m_Farm;
			}
		}

		// Token: 0x17001983 RID: 6531
		// (get) Token: 0x06005B2D RID: 23341 RVA: 0x002B9C28 File Offset: 0x002B7E28
		public SPPersistedObjectChangeEvent ChangeEvent
		{
			get
			{
				return this.m_ChangeEvent;
			}
		}

		// Token: 0x040036F3 RID: 14067
		private SPFarm m_Farm;

		// Token: 0x040036F4 RID: 14068
		private Guid m_ObjectId;

		// Token: 0x040036F5 RID: 14069
		private SPPersistedObjectChangeEvent m_ChangeEvent;
	}
}
