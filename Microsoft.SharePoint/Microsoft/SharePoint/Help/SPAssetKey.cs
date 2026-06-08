using System;
using System.Globalization;

namespace Microsoft.SharePoint.Help
{
	// Token: 0x02001AD7 RID: 6871
	internal class SPAssetKey
	{
		// Token: 0x170053F8 RID: 21496
		// (get) Token: 0x060111F9 RID: 70137 RVA: 0x006A2F2A File Offset: 0x006A112A
		// (set) Token: 0x060111FA RID: 70138 RVA: 0x006A2F32 File Offset: 0x006A1132
		internal string HelpAssetUrl
		{
			get
			{
				return this.m_helpAssetUrl;
			}
			set
			{
				this.m_helpAssetUrl = value;
			}
		}

		// Token: 0x170053F9 RID: 21497
		// (get) Token: 0x060111FB RID: 70139 RVA: 0x006A2F3B File Offset: 0x006A113B
		public static string ColumnName
		{
			get
			{
				return "HelpAssetKey";
			}
		}

		// Token: 0x170053FA RID: 21498
		// (get) Token: 0x060111FC RID: 70140 RVA: 0x006A2F42 File Offset: 0x006A1142
		// (set) Token: 0x060111FD RID: 70141 RVA: 0x006A2F4A File Offset: 0x006A114A
		public Guid SiteId
		{
			get
			{
				return this.m_siteId;
			}
			set
			{
				this.m_siteId = value;
			}
		}

		// Token: 0x060111FE RID: 70142 RVA: 0x006A2F54 File Offset: 0x006A1154
		private SPAssetKey()
		{
		}

		// Token: 0x060111FF RID: 70143 RVA: 0x006A2F7C File Offset: 0x006A117C
		public SPAssetKey(string itemSiteRelativeUrl, Guid siteGuid)
		{
			if (string.IsNullOrEmpty(itemSiteRelativeUrl))
			{
				throw new ArgumentNullException("keyString");
			}
			this.m_helpAssetUrl = itemSiteRelativeUrl;
			this.m_siteId = siteGuid;
		}

		// Token: 0x06011200 RID: 70144 RVA: 0x006A2FC4 File Offset: 0x006A11C4
		public SPAssetKey(string serializedKey)
		{
			string[] array = serializedKey.Split(this.m_separator, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length < 2)
			{
				throw new ArgumentException(SPResource.GetString("HelpInvalidAssetKeyFormat", new object[0]));
			}
			this.m_helpAssetUrl = array[0];
			this.m_siteId = new Guid(array[1]);
		}

		// Token: 0x06011201 RID: 70145 RVA: 0x006A302C File Offset: 0x006A122C
		public override bool Equals(object obj)
		{
			SPAssetKey spassetKey = (SPAssetKey)obj;
			return string.Compare(this.HelpAssetUrl, spassetKey.HelpAssetUrl, StringComparison.OrdinalIgnoreCase) == 0 && this.SiteId.Equals(spassetKey.SiteId);
		}

		// Token: 0x06011202 RID: 70146 RVA: 0x006A306A File Offset: 0x006A126A
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06011203 RID: 70147 RVA: 0x006A3074 File Offset: 0x006A1274
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{1}", new object[]
			{
				this.HelpAssetUrl,
				this.m_separator[0],
				this.SiteId.ToString("D")
			});
		}

		// Token: 0x0400B54E RID: 46414
		private char[] m_separator = new char[] { ';' };

		// Token: 0x0400B54F RID: 46415
		private string m_helpAssetUrl;

		// Token: 0x0400B550 RID: 46416
		private Guid m_siteId;
	}
}
