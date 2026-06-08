using System;

namespace Microsoft.SharePoint.Session
{
	// Token: 0x02001EF7 RID: 7927
	internal class SPSessionItem : ISiteSessionItem
	{
		// Token: 0x06013A73 RID: 80499 RVA: 0x0079F101 File Offset: 0x0079D301
		internal SPSessionItem()
		{
		}

		// Token: 0x06013A74 RID: 80500 RVA: 0x0079F109 File Offset: 0x0079D309
		internal SPSessionItem(SiteSessionItemCategory category, Guid key, int value)
		{
			if (key == Guid.Empty)
			{
				throw new ArgumentOutOfRangeException("name");
			}
			this.Category = category;
			this.Key = key;
			this.IntValue = value;
		}

		// Token: 0x17005F16 RID: 24342
		// (get) Token: 0x06013A75 RID: 80501 RVA: 0x0079F13E File Offset: 0x0079D33E
		// (set) Token: 0x06013A76 RID: 80502 RVA: 0x0079F146 File Offset: 0x0079D346
		public SiteSessionItemCategory Category { get; set; }

		// Token: 0x17005F17 RID: 24343
		// (get) Token: 0x06013A77 RID: 80503 RVA: 0x0079F14F File Offset: 0x0079D34F
		// (set) Token: 0x06013A78 RID: 80504 RVA: 0x0079F157 File Offset: 0x0079D357
		public Guid Key { get; set; }

		// Token: 0x17005F18 RID: 24344
		// (get) Token: 0x06013A79 RID: 80505 RVA: 0x0079F160 File Offset: 0x0079D360
		// (set) Token: 0x06013A7A RID: 80506 RVA: 0x0079F168 File Offset: 0x0079D368
		public int IntValue { get; set; }

		// Token: 0x17005F19 RID: 24345
		// (get) Token: 0x06013A7B RID: 80507 RVA: 0x0079F171 File Offset: 0x0079D371
		// (set) Token: 0x06013A7C RID: 80508 RVA: 0x0079F17C File Offset: 0x0079D37C
		public DateTime? Expiration
		{
			get
			{
				return this._expiration;
			}
			set
			{
				if (value != null)
				{
					this._expiration = new DateTime?(value.Value.ToUniversalTime());
					return;
				}
				this._expiration = null;
			}
		}

		// Token: 0x0400CCD4 RID: 52436
		private DateTime? _expiration;
	}
}
