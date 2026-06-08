using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001546 RID: 5446
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPModuleCollection : SPBaseCollection
	{
		// Token: 0x0600DF19 RID: 57113 RVA: 0x0057F3ED File Offset: 0x0057D5ED
		internal SPModuleCollection(SPWeb web, SPModule[] rgmodule)
		{
			this.m_web = web;
			this.m_rgmodule = rgmodule;
		}

		// Token: 0x1700446F RID: 17519
		// (get) Token: 0x0600DF1A RID: 57114 RVA: 0x0057F403 File Offset: 0x0057D603
		public SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x17004470 RID: 17520
		// (get) Token: 0x0600DF1B RID: 57115 RVA: 0x0057F40B File Offset: 0x0057D60B
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_rgmodule.Length;
			}
		}

		// Token: 0x17004471 RID: 17521
		public SPModule this[int index]
		{
			get
			{
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return this.m_rgmodule[index];
			}
		}

		// Token: 0x0600DF1D RID: 57117 RVA: 0x0057F432 File Offset: 0x0057D632
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x17004472 RID: 17522
		// (get) Token: 0x0600DF1E RID: 57118 RVA: 0x0057F43B File Offset: 0x0057D63B
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600DF1F RID: 57119 RVA: 0x0057F43E File Offset: 0x0057D63E
		internal override void Undirty()
		{
		}

		// Token: 0x04008C48 RID: 35912
		private SPWeb m_web;

		// Token: 0x04008C49 RID: 35913
		private SPModule[] m_rgmodule;
	}
}
