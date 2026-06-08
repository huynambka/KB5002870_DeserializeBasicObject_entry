using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200148B RID: 5259
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFieldIndex
	{
		// Token: 0x0600D4D9 RID: 54489 RVA: 0x00545533 File Offset: 0x00543733
		internal SPFieldIndex(SPFieldIndexCollection parent, Guid idIndex, ArrayList arrFields, bool bComplete)
		{
			this.m_parent = parent;
			this.m_arrFieldIds = arrFields;
			this.m_guidId = idIndex;
			this.m_bIsComplete = bComplete;
		}

		// Token: 0x17004100 RID: 16640
		// (get) Token: 0x0600D4DA RID: 54490 RVA: 0x00545558 File Offset: 0x00543758
		public Guid Id
		{
			get
			{
				return this.m_guidId;
			}
		}

		// Token: 0x17004101 RID: 16641
		// (get) Token: 0x0600D4DB RID: 54491 RVA: 0x00545560 File Offset: 0x00543760
		public int FieldCount
		{
			get
			{
				if (this.m_arrFieldIds == null)
				{
					return 1;
				}
				return this.m_arrFieldIds.Count;
			}
		}

		// Token: 0x17004102 RID: 16642
		// (get) Token: 0x0600D4DC RID: 54492 RVA: 0x00545577 File Offset: 0x00543777
		internal bool IsComplete
		{
			get
			{
				return this.m_bIsComplete;
			}
		}

		// Token: 0x0600D4DD RID: 54493 RVA: 0x00545580 File Offset: 0x00543780
		public Guid GetField(int index)
		{
			int fieldCount = this.FieldCount;
			if (index < 0 || index >= fieldCount)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (fieldCount == 1)
			{
				return this.Id;
			}
			return (Guid)this.m_arrFieldIds[index];
		}

		// Token: 0x0600D4DE RID: 54494 RVA: 0x005455BE File Offset: 0x005437BE
		public void Delete()
		{
			this.m_parent.Delete(this.m_guidId);
		}

		// Token: 0x040086B6 RID: 34486
		private SPFieldIndexCollection m_parent;

		// Token: 0x040086B7 RID: 34487
		private ArrayList m_arrFieldIds;

		// Token: 0x040086B8 RID: 34488
		private Guid m_guidId;

		// Token: 0x040086B9 RID: 34489
		private bool m_bIsComplete;
	}
}
