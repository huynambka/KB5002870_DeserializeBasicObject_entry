using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002127 RID: 8487
	internal class SPDocumentLibraryRollbackEvents
	{
		// Token: 0x170063E7 RID: 25575
		// (get) Token: 0x06014D30 RID: 85296 RVA: 0x008088E1 File Offset: 0x00806AE1
		// (set) Token: 0x06014D31 RID: 85297 RVA: 0x008088E9 File Offset: 0x00806AE9
		public long StartChangeNumber { get; set; }

		// Token: 0x170063E8 RID: 25576
		// (get) Token: 0x06014D32 RID: 85298 RVA: 0x008088F2 File Offset: 0x00806AF2
		// (set) Token: 0x06014D33 RID: 85299 RVA: 0x008088FA File Offset: 0x00806AFA
		public DateTime DateTimeUtcToRestore { get; set; }

		// Token: 0x170063E9 RID: 25577
		// (get) Token: 0x06014D34 RID: 85300 RVA: 0x00808903 File Offset: 0x00806B03
		// (set) Token: 0x06014D35 RID: 85301 RVA: 0x0080890B File Offset: 0x00806B0B
		public SPChangeToken LastHandledChangeToken { get; set; }

		// Token: 0x170063EA RID: 25578
		// (get) Token: 0x06014D36 RID: 85302 RVA: 0x00808914 File Offset: 0x00806B14
		// (set) Token: 0x06014D37 RID: 85303 RVA: 0x0080891C File Offset: 0x00806B1C
		public int LastHandledIndex { get; set; }

		// Token: 0x170063EB RID: 25579
		// (get) Token: 0x06014D38 RID: 85304 RVA: 0x00808925 File Offset: 0x00806B25
		// (set) Token: 0x06014D39 RID: 85305 RVA: 0x0080892D File Offset: 0x00806B2D
		public bool ExceededMaxCapacity { get; set; }

		// Token: 0x170063EC RID: 25580
		// (get) Token: 0x06014D3A RID: 85306 RVA: 0x00808936 File Offset: 0x00806B36
		// (set) Token: 0x06014D3B RID: 85307 RVA: 0x0080893E File Offset: 0x00806B3E
		public int TotalNumberOfEventsToRestore { get; set; }

		// Token: 0x170063ED RID: 25581
		// (get) Token: 0x06014D3C RID: 85308 RVA: 0x00808947 File Offset: 0x00806B47
		// (set) Token: 0x06014D3D RID: 85309 RVA: 0x0080894F File Offset: 0x00806B4F
		public bool ContainsError { get; set; }

		// Token: 0x170063EE RID: 25582
		// (get) Token: 0x06014D3E RID: 85310 RVA: 0x00808958 File Offset: 0x00806B58
		// (set) Token: 0x06014D3F RID: 85311 RVA: 0x00808960 File Offset: 0x00806B60
		public string ErrorInfo { get; set; }

		// Token: 0x06014D40 RID: 85312 RVA: 0x00808969 File Offset: 0x00806B69
		public SPDocumentLibraryRollbackEvents()
		{
			this.events = new List<SPDocumentLibraryRollBackEvent>();
			this.LastHandledIndex = -1;
			this.ContainsError = false;
			this.LastHandledChangeToken = new SPChangeToken();
		}

		// Token: 0x170063EF RID: 25583
		// (get) Token: 0x06014D41 RID: 85313 RVA: 0x00808995 File Offset: 0x00806B95
		public List<SPDocumentLibraryRollBackEvent> Events
		{
			get
			{
				return this.events;
			}
		}

		// Token: 0x06014D42 RID: 85314 RVA: 0x0080899D File Offset: 0x00806B9D
		public void AddEvent(SPDocumentLibraryRollBackEvent restoreEvent)
		{
			if (restoreEvent == null)
			{
				throw new ArgumentException("restoreEvent can't be null.");
			}
			this.events.Add(restoreEvent);
		}

		// Token: 0x06014D43 RID: 85315 RVA: 0x008089B9 File Offset: 0x00806BB9
		public void AddEvents(SPDocumentLibraryRollbackEvents eventsToAdd)
		{
			if (eventsToAdd == null)
			{
				throw new ArgumentException("eventsToAdd can't be null or empty.");
			}
			this.events.AddRange(eventsToAdd.Events);
		}

		// Token: 0x06014D44 RID: 85316 RVA: 0x008089DC File Offset: 0x00806BDC
		public int GetEventCountByStatus(SPDocumentLibraryRestoreStatus status)
		{
			int num = 0;
			foreach (SPDocumentLibraryRollBackEvent spdocumentLibraryRollBackEvent in this.events)
			{
				if (spdocumentLibraryRollBackEvent.RestoreStatus == status)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x0400D8A9 RID: 55465
		private List<SPDocumentLibraryRollBackEvent> events;
	}
}
