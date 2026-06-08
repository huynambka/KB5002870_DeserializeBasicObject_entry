using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001488 RID: 5256
	[SubsetCallableType]
	[ClientCallableType(Name = "FileVersionEventCollection", ServerTypeId = "{098C4937-812C-449A-9D93-F4BB34E22323}", CollectionChildItemType = typeof(SPFileVersionEvent), SampleUrl = "{apiroot}/web/lists({listid})/VersionEvents")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPFileVersionEventCollection : SPBaseCollection
	{
		// Token: 0x0600D4CE RID: 54478 RVA: 0x005453D5 File Offset: 0x005435D5
		public SPFileVersionEventCollection(SPFile file)
		{
			this.m_file = file;
		}

		// Token: 0x170040FC RID: 16636
		// (get) Token: 0x0600D4CF RID: 54479 RVA: 0x005453E4 File Offset: 0x005435E4
		public override int Count
		{
			get
			{
				this.EnsureFileVersionEvents();
				return this.m_eventObjects.Count;
			}
		}

		// Token: 0x170040FD RID: 16637
		// (get) Token: 0x0600D4D0 RID: 54480 RVA: 0x005453F7 File Offset: 0x005435F7
		internal override bool IsDirty
		{
			get
			{
				return this.m_eventObjects == null;
			}
		}

		// Token: 0x170040FE RID: 16638
		public SPFileVersionEvent this[int index]
		{
			get
			{
				this.EnsureFileVersionEvents();
				if (index >= this.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this.m_eventObjects[index];
			}
		}

		// Token: 0x170040FF RID: 16639
		// (get) Token: 0x0600D4D2 RID: 54482 RVA: 0x0054542A File Offset: 0x0054362A
		private SPFileVersionEventDataAccessor VersionEventDataAccessor
		{
			get
			{
				if (this.m_dataAccessor == null)
				{
					this.m_dataAccessor = new SPFileVersionEventDataAccessor(this.m_file);
				}
				return this.m_dataAccessor;
			}
		}

		// Token: 0x0600D4D3 RID: 54483 RVA: 0x0054544B File Offset: 0x0054364B
		internal override object ItemAtIndex(int index)
		{
			return this[index];
		}

		// Token: 0x0600D4D4 RID: 54484 RVA: 0x00545454 File Offset: 0x00543654
		internal void Add(SPFileVersionEventType eventType)
		{
			if (this.m_file.Web.CurrentUser == null)
			{
				ULS.SendTraceWithCallStackTag(5904481U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to add {0} version event for {1} in {2}. Cannot determine current user.", new object[]
				{
					eventType,
					this.m_file,
					this.m_file.Web
				});
				return;
			}
			this.VersionEventDataAccessor.AddVersionEvent(new SPFileVersionEvent(-1, this.m_file, -1, eventType, this.m_file.Web.CurrentUser.ID, DateTime.UtcNow));
			this.Dirty();
		}

		// Token: 0x0600D4D5 RID: 54485 RVA: 0x005454EB File Offset: 0x005436EB
		internal void Add(SPFileVersionEventType eventType, int versionId, int userId, DateTime time)
		{
			this.VersionEventDataAccessor.AddVersionEvent(new SPFileVersionEvent(-1, this.m_file, versionId, eventType, userId, time));
			this.Dirty();
		}

		// Token: 0x0600D4D6 RID: 54486 RVA: 0x0054550F File Offset: 0x0054370F
		private void Dirty()
		{
			this.m_eventObjects = null;
		}

		// Token: 0x0600D4D7 RID: 54487 RVA: 0x00545518 File Offset: 0x00543718
		internal override void Undirty()
		{
			this.EnsureFileVersionEvents();
		}

		// Token: 0x0600D4D8 RID: 54488 RVA: 0x00545520 File Offset: 0x00543720
		private void EnsureFileVersionEvents()
		{
			this.m_eventObjects = this.VersionEventDataAccessor.GetVersionEvents();
		}

		// Token: 0x040086AA RID: 34474
		private SPFile m_file;

		// Token: 0x040086AB RID: 34475
		private List<SPFileVersionEvent> m_eventObjects;

		// Token: 0x040086AC RID: 34476
		private SPFileVersionEventDataAccessor m_dataAccessor;
	}
}
