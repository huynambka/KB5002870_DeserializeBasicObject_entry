using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003468 RID: 13416
	internal class RelativeResourcePointer : ISyncResourcePointer
	{
		// Token: 0x0601F490 RID: 128144 RVA: 0x00AC117D File Offset: 0x00ABF37D
		public RelativeResourcePointer(string resourceId, string relationshipName)
		{
			this.ParentResourceID = resourceId;
			this.RelationshipName = relationshipName;
		}

		// Token: 0x0601F491 RID: 128145 RVA: 0x00AC1193 File Offset: 0x00ABF393
		public RelativeResourcePointer(Guid resourceId, string relationshipName)
		{
			this.ParentResourceID = resourceId.ToString("n");
			this.RelationshipName = relationshipName;
		}

		// Token: 0x0601F492 RID: 128146 RVA: 0x00AC11B4 File Offset: 0x00ABF3B4
		public SPListItem GetItemFromList(SPList list, ISyncView view)
		{
			throw new SyncNotSupportedException();
		}

		// Token: 0x0601F493 RID: 128147 RVA: 0x00AC11BB File Offset: 0x00ABF3BB
		public bool IsResourcePtrRootFolder(SPList list)
		{
			throw new SyncNotSupportedException();
		}

		// Token: 0x0601F494 RID: 128148 RVA: 0x00AC11C2 File Offset: 0x00ABF3C2
		public override string ToString()
		{
			return this.ParentResourceID + "/" + this.RelationshipName;
		}

		// Token: 0x1700A14F RID: 41295
		// (get) Token: 0x0601F495 RID: 128149 RVA: 0x00AC11DA File Offset: 0x00ABF3DA
		// (set) Token: 0x0601F496 RID: 128150 RVA: 0x00AC11E2 File Offset: 0x00ABF3E2
		public string ParentResourceID { get; set; }

		// Token: 0x1700A150 RID: 41296
		// (get) Token: 0x0601F497 RID: 128151 RVA: 0x00AC11EB File Offset: 0x00ABF3EB
		// (set) Token: 0x0601F498 RID: 128152 RVA: 0x00AC11F3 File Offset: 0x00ABF3F3
		public string RelationshipName { get; set; }
	}
}
