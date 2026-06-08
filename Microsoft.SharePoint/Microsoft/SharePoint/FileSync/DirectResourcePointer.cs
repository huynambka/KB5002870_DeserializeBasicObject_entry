using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003467 RID: 13415
	internal class DirectResourcePointer : ISyncResourcePointer
	{
		// Token: 0x0601F489 RID: 128137 RVA: 0x00AC0FC9 File Offset: 0x00ABF1C9
		public DirectResourcePointer(Guid resourceId)
		{
			this.ResourceID = resourceId;
		}

		// Token: 0x0601F48A RID: 128138 RVA: 0x00AC0FD8 File Offset: 0x00ABF1D8
		public static DirectResourcePointer Parse(string resourceId)
		{
			Guid guid;
			if (!Guid.TryParse(resourceId, out guid))
			{
				ULS.SendTraceTag(6087636U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Failed to parse resourceId [{0}]", new object[] { resourceId });
				throw new SyncResourceNotFoundException("SyncQueryHelper.GetItemByPtr: Invalid Guid Format");
			}
			return new DirectResourcePointer(guid);
		}

		// Token: 0x0601F48B RID: 128139 RVA: 0x00AC1024 File Offset: 0x00ABF224
		public SPListItem GetItemFromList(SPList list, ISyncView view)
		{
			if (view == null)
			{
				throw new SyncArgumentNullException("view");
			}
			if (list == null)
			{
				throw new SyncArgumentNullException("list");
			}
			ULS.SendTraceTag(6087637U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Fetching resource by direct pointer ('{0}')", new object[] { this.ResourceID });
			SPListItem itemByUniqueId;
			using (new SPMonitoredScope("DirectResourcePointer.GetItemFromList"))
			{
				try
				{
					itemByUniqueId = list.GetItemByUniqueId(this.ResourceID, view.ViewFieldsXml, false, false, false, SyncUtils.EnableViewFieldsOnly);
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(6087638U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Failed to get item from list. ResourceId:[{0}]; ViewFieldsXml:[{1}]", new object[] { this.ResourceID, view.ViewFieldsXml });
					throw new SyncResourceNotFoundException("Failed to get item from list.", ex);
				}
			}
			return itemByUniqueId;
		}

		// Token: 0x0601F48C RID: 128140 RVA: 0x00AC1110 File Offset: 0x00ABF310
		public bool IsResourcePtrRootFolder(SPList list)
		{
			if (list == null)
			{
				throw new SyncArgumentNullException("list");
			}
			return this.ResourceID == list.ID || this.ResourceID == list.RootFolder.UniqueId;
		}

		// Token: 0x0601F48D RID: 128141 RVA: 0x00AC114C File Offset: 0x00ABF34C
		public override string ToString()
		{
			return this.ResourceID.ToString("n");
		}

		// Token: 0x1700A14E RID: 41294
		// (get) Token: 0x0601F48E RID: 128142 RVA: 0x00AC116C File Offset: 0x00ABF36C
		// (set) Token: 0x0601F48F RID: 128143 RVA: 0x00AC1174 File Offset: 0x00ABF374
		public Guid ResourceID { get; private set; }
	}
}
