using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Session
{
	// Token: 0x02001EF8 RID: 7928
	internal class SPSiteSession : ISiteSession, ISiteSessionMeta
	{
		// Token: 0x06013A7D RID: 80509 RVA: 0x0079F1BC File Offset: 0x0079D3BC
		internal SPSiteSession(Guid siteId, string sessionId, DateTime expiration)
		{
			if (siteId == Guid.Empty)
			{
				throw new ArgumentOutOfRangeException("siteId");
			}
			if (string.IsNullOrWhiteSpace(sessionId))
			{
				throw new ArgumentNullException("sessionId");
			}
			this.SiteId = siteId;
			this.SessionId = sessionId;
			this.Expiration = expiration;
		}

		// Token: 0x17005F1A RID: 24346
		// (get) Token: 0x06013A7E RID: 80510 RVA: 0x0079F21A File Offset: 0x0079D41A
		// (set) Token: 0x06013A7F RID: 80511 RVA: 0x0079F222 File Offset: 0x0079D422
		public Guid SiteId { get; private set; }

		// Token: 0x17005F1B RID: 24347
		// (get) Token: 0x06013A80 RID: 80512 RVA: 0x0079F22B File Offset: 0x0079D42B
		// (set) Token: 0x06013A81 RID: 80513 RVA: 0x0079F233 File Offset: 0x0079D433
		public string SessionId { get; private set; }

		// Token: 0x17005F1C RID: 24348
		// (get) Token: 0x06013A82 RID: 80514 RVA: 0x0079F23C File Offset: 0x0079D43C
		// (set) Token: 0x06013A83 RID: 80515 RVA: 0x0079F244 File Offset: 0x0079D444
		public DateTime Expiration
		{
			get
			{
				return this._expiration;
			}
			set
			{
				if (value == DateTime.MinValue)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._expiration = value.ToUniversalTime();
			}
		}

		// Token: 0x17005F1D RID: 24349
		// (get) Token: 0x06013A84 RID: 80516 RVA: 0x0079F26B File Offset: 0x0079D46B
		public IEnumerable<SiteSessionItemCategory> Categories
		{
			get
			{
				return this._data.Keys;
			}
		}

		// Token: 0x17005F1E RID: 24350
		// (get) Token: 0x06013A85 RID: 80517 RVA: 0x0079F498 File Offset: 0x0079D698
		public IEnumerable<ISiteSessionItem> Items
		{
			get
			{
				foreach (KeyValuePair<SiteSessionItemCategory, Dictionary<Guid, ISiteSessionItem>> categoryItems in this._data)
				{
					KeyValuePair<SiteSessionItemCategory, Dictionary<Guid, ISiteSessionItem>> keyValuePair = categoryItems;
					foreach (KeyValuePair<Guid, ISiteSessionItem> entry in keyValuePair.Value)
					{
						KeyValuePair<Guid, ISiteSessionItem> keyValuePair2 = entry;
						yield return keyValuePair2.Value;
					}
				}
				yield break;
			}
		}

		// Token: 0x06013A86 RID: 80518 RVA: 0x0079F4B8 File Offset: 0x0079D6B8
		public bool TryGet(SiteSessionItemCategory category, Guid key, out ISiteSessionItem item)
		{
			item = null;
			Dictionary<Guid, ISiteSessionItem> dictionary;
			return this._data.TryGetValue(category, out dictionary) && dictionary.TryGetValue(key, out item);
		}

		// Token: 0x06013A87 RID: 80519 RVA: 0x0079F4E8 File Offset: 0x0079D6E8
		public bool TryGet(SiteSessionItemCategory category, out IList<ISiteSessionItem> items)
		{
			items = null;
			Dictionary<Guid, ISiteSessionItem> dictionary;
			if (this._data.TryGetValue(category, out dictionary))
			{
				items = new List<ISiteSessionItem>(dictionary.Count);
				foreach (KeyValuePair<Guid, ISiteSessionItem> keyValuePair in dictionary)
				{
					items.Add(keyValuePair.Value);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06013A88 RID: 80520 RVA: 0x0079F560 File Offset: 0x0079D760
		public void Set(ISiteSessionItem item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			Dictionary<Guid, ISiteSessionItem> dictionary;
			if (!this._data.TryGetValue(item.Category, out dictionary))
			{
				dictionary = new Dictionary<Guid, ISiteSessionItem>();
				this._data[item.Category] = dictionary;
			}
			dictionary[item.Key] = item;
		}

		// Token: 0x06013A89 RID: 80521 RVA: 0x0079F5B8 File Offset: 0x0079D7B8
		public void Set(IEnumerable<ISiteSessionItem> items)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			foreach (ISiteSessionItem siteSessionItem in items)
			{
				if (siteSessionItem != null)
				{
					this.Set(siteSessionItem);
				}
			}
		}

		// Token: 0x06013A8A RID: 80522 RVA: 0x0079F614 File Offset: 0x0079D814
		public bool Remove(SiteSessionItemCategory category, Guid key)
		{
			Dictionary<Guid, ISiteSessionItem> dictionary;
			if (this._data.TryGetValue(category, out dictionary))
			{
				dictionary.Remove(key);
				if (dictionary.Count == 0)
				{
					return this._data.Remove(category);
				}
			}
			return false;
		}

		// Token: 0x06013A8B RID: 80523 RVA: 0x0079F64F File Offset: 0x0079D84F
		public bool Remove(ISiteSessionItem item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			return this.Remove(item.Category, item.Key);
		}

		// Token: 0x06013A8C RID: 80524 RVA: 0x0079F674 File Offset: 0x0079D874
		public void Remove(IEnumerable<ISiteSessionItem> items)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			foreach (ISiteSessionItem siteSessionItem in items)
			{
				if (siteSessionItem != null)
				{
					this.Remove(siteSessionItem.Category, siteSessionItem.Key);
				}
			}
		}

		// Token: 0x06013A8D RID: 80525 RVA: 0x0079F6DC File Offset: 0x0079D8DC
		public void Clear(SiteSessionItemCategory category)
		{
			this._data.Remove(category);
		}

		// Token: 0x06013A8E RID: 80526 RVA: 0x0079F6EB File Offset: 0x0079D8EB
		public void ClearAllItems()
		{
			this._data.Clear();
		}

		// Token: 0x0400CCD8 RID: 52440
		private readonly Dictionary<SiteSessionItemCategory, Dictionary<Guid, ISiteSessionItem>> _data = new Dictionary<SiteSessionItemCategory, Dictionary<Guid, ISiteSessionItem>>();

		// Token: 0x0400CCD9 RID: 52441
		private DateTime _expiration;
	}
}
