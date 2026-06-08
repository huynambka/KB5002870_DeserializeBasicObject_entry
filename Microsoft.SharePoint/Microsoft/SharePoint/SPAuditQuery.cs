using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001297 RID: 4759
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPAuditQuery
	{
		// Token: 0x0600BC83 RID: 48259 RVA: 0x004C7C88 File Offset: 0x004C5E88
		public SPAuditQuery(SPSite site)
		{
			this.m_alEvents = new List<SPAuditEventType>();
			this.m_dtStart = DateTime.MinValue;
			this.m_dtEnd = DateTime.MaxValue;
			this.m_userId = -1;
			this.m_site = site;
			this.m_RowLimit = 2147483647U;
		}

		// Token: 0x0600BC84 RID: 48260 RVA: 0x004C7CD5 File Offset: 0x004C5ED5
		public void AddEventRestriction(SPAuditEventType eventId)
		{
			if (!this.m_alEvents.Contains(eventId))
			{
				this.m_alEvents.Add(eventId);
			}
		}

		// Token: 0x0600BC85 RID: 48261 RVA: 0x004C7CF1 File Offset: 0x004C5EF1
		public void RestrictToListItem(SPListItem listItem)
		{
			this.m_listItem = listItem;
			this.m_list = listItem.ParentList;
		}

		// Token: 0x0600BC86 RID: 48262 RVA: 0x004C7D06 File Offset: 0x004C5F06
		public void RestrictToList(SPList list)
		{
			if (this.m_list != list)
			{
				this.m_listItem = null;
				this.m_list = list;
			}
		}

		// Token: 0x0600BC87 RID: 48263 RVA: 0x004C7D1F File Offset: 0x004C5F1F
		public void RestrictToUser(int userId)
		{
			this.m_userId = userId;
		}

		// Token: 0x0600BC88 RID: 48264 RVA: 0x004C7D28 File Offset: 0x004C5F28
		public void SetRangeStart(DateTime start)
		{
			if (start.Kind == DateTimeKind.Local)
			{
				start = start.ToUniversalTime();
			}
			if (start > this.m_dtEnd)
			{
				throw new ArgumentException();
			}
			this.m_dtStart = start;
		}

		// Token: 0x0600BC89 RID: 48265 RVA: 0x004C7D58 File Offset: 0x004C5F58
		public void SetRangeEnd(DateTime end)
		{
			if (end.Kind == DateTimeKind.Local)
			{
				end = end.ToUniversalTime();
			}
			if (end < this.m_dtStart)
			{
				throw new ArgumentException();
			}
			this.m_dtEnd = end;
		}

		// Token: 0x0600BC8A RID: 48266 RVA: 0x004C7D88 File Offset: 0x004C5F88
		internal void SetHasMoreItemsForNextStart(bool hasMoreItems, DateTime resume)
		{
			this.m_hasMoreItems = new bool?(hasMoreItems);
			if (hasMoreItems)
			{
				if (resume <= this.m_dtStart)
				{
					throw new ArgumentException("resumeStart");
				}
				this.SetRangeStart(resume);
			}
		}

		// Token: 0x0600BC8B RID: 48267 RVA: 0x004C7DB9 File Offset: 0x004C5FB9
		internal void SetHasMoreItemsForNextEndLimit(bool hasMoreItems, DateTime resume)
		{
			this.m_hasMoreItems = new bool?(hasMoreItems);
			if (hasMoreItems)
			{
				if (resume >= this.m_dtEnd)
				{
					throw new ArgumentException("resumeEnd");
				}
				this.SetRangeEnd(resume);
			}
		}

		// Token: 0x1700385B RID: 14427
		// (get) Token: 0x0600BC8C RID: 48268 RVA: 0x004C7DEA File Offset: 0x004C5FEA
		internal SPSite Site
		{
			get
			{
				return this.m_site;
			}
		}

		// Token: 0x1700385C RID: 14428
		// (get) Token: 0x0600BC8D RID: 48269 RVA: 0x004C7DF2 File Offset: 0x004C5FF2
		internal bool IsSetEvents
		{
			get
			{
				return this.m_alEvents.Count > 0;
			}
		}

		// Token: 0x1700385D RID: 14429
		// (get) Token: 0x0600BC8E RID: 48270 RVA: 0x004C7E02 File Offset: 0x004C6002
		internal List<SPAuditEventType> Events
		{
			get
			{
				return this.m_alEvents;
			}
		}

		// Token: 0x1700385E RID: 14430
		// (get) Token: 0x0600BC8F RID: 48271 RVA: 0x004C7E0A File Offset: 0x004C600A
		internal bool IsSetListItemId
		{
			get
			{
				return this.m_listItem != null;
			}
		}

		// Token: 0x1700385F RID: 14431
		// (get) Token: 0x0600BC90 RID: 48272 RVA: 0x004C7E18 File Offset: 0x004C6018
		internal Guid ListItemId
		{
			get
			{
				if (!this.IsSetListItemId)
				{
					return Guid.Empty;
				}
				return this.m_listItem.UniqueId;
			}
		}

		// Token: 0x17003860 RID: 14432
		// (get) Token: 0x0600BC91 RID: 48273 RVA: 0x004C7E33 File Offset: 0x004C6033
		internal bool IsSetListId
		{
			get
			{
				return this.m_list != null;
			}
		}

		// Token: 0x17003861 RID: 14433
		// (get) Token: 0x0600BC92 RID: 48274 RVA: 0x004C7E44 File Offset: 0x004C6044
		internal string DirName
		{
			get
			{
				if (!this.IsSetListId)
				{
					return null;
				}
				return this.m_list.ParentWeb.GetServerRelativeUrlFromUrl(this.m_list.RootFolderUrl).TrimStart(new char[] { '/' });
			}
		}

		// Token: 0x17003862 RID: 14434
		// (get) Token: 0x0600BC93 RID: 48275 RVA: 0x004C7E88 File Offset: 0x004C6088
		internal bool IsSetStartTime
		{
			get
			{
				return this.m_dtStart != DateTime.MinValue;
			}
		}

		// Token: 0x17003863 RID: 14435
		// (get) Token: 0x0600BC94 RID: 48276 RVA: 0x004C7E9A File Offset: 0x004C609A
		internal DateTime StartTime
		{
			get
			{
				return this.m_dtStart;
			}
		}

		// Token: 0x17003864 RID: 14436
		// (get) Token: 0x0600BC95 RID: 48277 RVA: 0x004C7EA2 File Offset: 0x004C60A2
		internal bool IsSetEndTime
		{
			get
			{
				return this.m_dtEnd != DateTime.MaxValue;
			}
		}

		// Token: 0x17003865 RID: 14437
		// (get) Token: 0x0600BC96 RID: 48278 RVA: 0x004C7EB4 File Offset: 0x004C60B4
		internal DateTime EndTime
		{
			get
			{
				return this.m_dtEnd;
			}
		}

		// Token: 0x17003866 RID: 14438
		// (get) Token: 0x0600BC97 RID: 48279 RVA: 0x004C7EBC File Offset: 0x004C60BC
		internal bool IsSetUser
		{
			get
			{
				return this.m_userId != -1;
			}
		}

		// Token: 0x17003867 RID: 14439
		// (get) Token: 0x0600BC98 RID: 48280 RVA: 0x004C7ECA File Offset: 0x004C60CA
		internal int User
		{
			get
			{
				return this.m_userId;
			}
		}

		// Token: 0x17003868 RID: 14440
		// (get) Token: 0x0600BC99 RID: 48281 RVA: 0x004C7ED2 File Offset: 0x004C60D2
		// (set) Token: 0x0600BC9A RID: 48282 RVA: 0x004C7EDA File Offset: 0x004C60DA
		public uint RowLimit
		{
			get
			{
				return this.m_RowLimit;
			}
			set
			{
				this.m_RowLimit = value;
			}
		}

		// Token: 0x17003869 RID: 14441
		// (get) Token: 0x0600BC9B RID: 48283 RVA: 0x004C7EE3 File Offset: 0x004C60E3
		public bool? HasMoreItems
		{
			get
			{
				return this.m_hasMoreItems;
			}
		}

		// Token: 0x04006F42 RID: 28482
		private List<SPAuditEventType> m_alEvents;

		// Token: 0x04006F43 RID: 28483
		private SPList m_list;

		// Token: 0x04006F44 RID: 28484
		private SPListItem m_listItem;

		// Token: 0x04006F45 RID: 28485
		private DateTime m_dtStart;

		// Token: 0x04006F46 RID: 28486
		private DateTime m_dtEnd;

		// Token: 0x04006F47 RID: 28487
		private int m_userId;

		// Token: 0x04006F48 RID: 28488
		private SPSite m_site;

		// Token: 0x04006F49 RID: 28489
		private uint m_RowLimit;

		// Token: 0x04006F4A RID: 28490
		private bool? m_hasMoreItems;
	}
}
