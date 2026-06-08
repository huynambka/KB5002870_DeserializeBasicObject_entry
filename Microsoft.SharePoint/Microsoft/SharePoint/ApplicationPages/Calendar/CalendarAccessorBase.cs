using System;
using System.Collections.Generic;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D5A RID: 3418
	internal abstract class CalendarAccessorBase : ICalendarAccessor
	{
		// Token: 0x060092B6 RID: 37558 RVA: 0x003F1228 File Offset: 0x003EF428
		public CalendarAccessorBase(Guid id)
		{
			this.m_id = id;
		}

		// Token: 0x060092B7 RID: 37559 RVA: 0x003F1242 File Offset: 0x003EF442
		public virtual void AfterLoad()
		{
		}

		// Token: 0x060092B8 RID: 37560 RVA: 0x003F1244 File Offset: 0x003EF444
		public virtual void BeforeUpdate()
		{
		}

		// Token: 0x060092B9 RID: 37561
		public abstract IEnumerable<ISPCalendarItem> Retrieve(string selectedDate, string scope, Dictionary<string, string> entityInfo);

		// Token: 0x060092BA RID: 37562
		public abstract string GetFormUrl();

		// Token: 0x17002BFE RID: 11262
		// (get) Token: 0x060092BB RID: 37563 RVA: 0x003F1246 File Offset: 0x003EF446
		public Guid Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x17002BFF RID: 11263
		// (get) Token: 0x060092BC RID: 37564 RVA: 0x003F124E File Offset: 0x003EF44E
		// (set) Token: 0x060092BD RID: 37565 RVA: 0x003F1256 File Offset: 0x003EF456
		public string Title { get; set; }

		// Token: 0x17002C00 RID: 11264
		// (get) Token: 0x060092BE RID: 37566 RVA: 0x003F125F File Offset: 0x003EF45F
		// (set) Token: 0x060092BF RID: 37567 RVA: 0x003F1267 File Offset: 0x003EF467
		public string Description { get; set; }

		// Token: 0x17002C01 RID: 11265
		// (get) Token: 0x060092C0 RID: 37568 RVA: 0x003F1270 File Offset: 0x003EF470
		// (set) Token: 0x060092C1 RID: 37569 RVA: 0x003F1278 File Offset: 0x003EF478
		public string Color { get; set; }

		// Token: 0x17002C02 RID: 11266
		// (get) Token: 0x060092C2 RID: 37570 RVA: 0x003F1281 File Offset: 0x003EF481
		// (set) Token: 0x060092C3 RID: 37571 RVA: 0x003F1289 File Offset: 0x003EF489
		public string AccessorType { get; set; }

		// Token: 0x17002C03 RID: 11267
		// (get) Token: 0x060092C4 RID: 37572 RVA: 0x003F1292 File Offset: 0x003EF492
		// (set) Token: 0x060092C5 RID: 37573 RVA: 0x003F129A File Offset: 0x003EF49A
		public string LinkUrl { get; set; }

		// Token: 0x17002C04 RID: 11268
		// (get) Token: 0x060092C6 RID: 37574 RVA: 0x003F12A3 File Offset: 0x003EF4A3
		// (set) Token: 0x060092C7 RID: 37575 RVA: 0x003F12AB File Offset: 0x003EF4AB
		public bool ShowAlways { get; set; }

		// Token: 0x17002C05 RID: 11269
		// (get) Token: 0x060092C8 RID: 37576 RVA: 0x003F12B4 File Offset: 0x003EF4B4
		public Dictionary<string, string> Properties
		{
			get
			{
				return this.m_properties;
			}
		}

		// Token: 0x04005198 RID: 20888
		private Guid m_id;

		// Token: 0x04005199 RID: 20889
		private Dictionary<string, string> m_properties = new Dictionary<string, string>();
	}
}
