using System;
using System.Collections;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint
{
	// Token: 0x020016F2 RID: 5874
	internal class SPVersionHistory
	{
		// Token: 0x0600EF54 RID: 61268 RVA: 0x005DDFD4 File Offset: 0x005DC1D4
		public SPVersionHistory(string versionHistory)
		{
			this.m_strVersionHistory = ((versionHistory != null) ? versionHistory : string.Empty);
		}

		// Token: 0x0600EF55 RID: 61269 RVA: 0x005DDFF4 File Offset: 0x005DC1F4
		public void SetVersion(Guid guid, uint version)
		{
			if (version == 0U)
			{
				return;
			}
			if (this.m_versions != null)
			{
				this.RemoveVersion(guid);
				this.m_versions.Add(version, guid);
				return;
			}
			if (this.m_strVersionHistory.Length > 0)
			{
				object strVersionHistory = this.m_strVersionHistory;
				this.m_strVersionHistory = string.Concat(new object[]
				{
					strVersionHistory,
					',',
					guid.ToString("N"),
					':',
					version.ToString(CultureInfo.InvariantCulture)
				});
				return;
			}
			this.m_strVersionHistory = guid.ToString("N") + ':' + version.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600EF56 RID: 61270 RVA: 0x005DE0B9 File Offset: 0x005DC2B9
		public uint CurrentVersion()
		{
			this.EnsureParsedVH();
			if (this.m_versions.Count > 0)
			{
				return (uint)this.m_versions.GetKey(this.m_versions.Count - 1);
			}
			return 0U;
		}

		// Token: 0x0600EF57 RID: 61271 RVA: 0x005DE0F0 File Offset: 0x005DC2F0
		public uint RemoveVersion(Guid guid)
		{
			this.EnsureParsedVH();
			uint num = 0U;
			for (int i = 0; i < this.m_versions.Count; i++)
			{
				if ((Guid)this.m_versions.GetByIndex(i) == guid)
				{
					num = (uint)this.m_versions.GetKey(i);
					this.m_versions.RemoveAt(i);
				}
			}
			this.m_strVersionHistory = null;
			return num;
		}

		// Token: 0x0600EF58 RID: 61272 RVA: 0x005DE15C File Offset: 0x005DC35C
		public uint RemoveOldVersions(uint changes)
		{
			this.EnsureParsedVH();
			while (this.m_currentVersion + changes - (uint)this.m_versions.GetKey(this.m_oldestIndex) > 2147483647U)
			{
				this.m_versions.RemoveAt(this.m_oldestIndex);
				if (this.m_oldestIndex == this.m_versions.Count)
				{
					this.m_oldestIndex = 0;
				}
			}
			return this.m_currentVersion;
		}

		// Token: 0x0600EF59 RID: 61273 RVA: 0x005DE1C8 File Offset: 0x005DC3C8
		public override string ToString()
		{
			if (this.m_strVersionHistory != null)
			{
				return this.m_strVersionHistory;
			}
			StringBuilder stringBuilder = new StringBuilder(256);
			IList keyList = this.m_versions.GetKeyList();
			IList valueList = this.m_versions.GetValueList();
			for (int i = 0; i < this.m_versions.Count; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(',');
				}
				stringBuilder.Append(((Guid)valueList[i]).ToString("N"));
				stringBuilder.Append(':');
				stringBuilder.Append(((uint)keyList[i]).ToString(CultureInfo.InvariantCulture));
			}
			this.m_strVersionHistory = stringBuilder.ToString();
			return this.m_strVersionHistory;
		}

		// Token: 0x0600EF5A RID: 61274 RVA: 0x005DE288 File Offset: 0x005DC488
		private void EnsureParsedVH()
		{
			if (this.m_versions != null)
			{
				return;
			}
			Hashtable hashtable = new Hashtable(8);
			this.m_versions = new SortedList(8);
			string[] array = this.m_strVersionHistory.Split(new char[] { ':', ',' });
			for (int i = 0; i < array.Length; i += 2)
			{
				Guid guid = new Guid(array[i]);
				uint num = uint.Parse(array[i + 1], CultureInfo.InvariantCulture);
				if (hashtable.Contains(guid))
				{
					this.m_versions.RemoveAt((int)hashtable[guid]);
				}
				this.m_versions.Add(num, guid);
				hashtable[guid] = this.m_versions.IndexOfKey(num);
			}
			if (this.m_versions.Count > 0)
			{
				this.m_oldestIndex = 0;
				this.m_currentVersion = (uint)this.m_versions.GetKey(this.m_versions.Count - 1);
				uint num2 = (uint)this.m_versions.GetKey(0);
				if (this.m_currentVersion - num2 > 2147483647U)
				{
					for (int j = 1; j < this.m_versions.Count; j++)
					{
						uint num3 = (uint)this.m_versions.GetKey(j);
						if (num3 - num2 > 2147483647U)
						{
							this.m_oldestIndex = j;
							this.m_currentVersion = num2;
							break;
						}
						num2 = num3;
					}
				}
				while (this.m_versions.Count > 8)
				{
					this.m_versions.RemoveAt(this.m_oldestIndex);
					if (this.m_oldestIndex == this.m_versions.Count)
					{
						this.m_oldestIndex = 0;
					}
				}
			}
		}

		// Token: 0x040095DA RID: 38362
		public const int MaxVersions = 8;

		// Token: 0x040095DB RID: 38363
		internal const char valueDelim = ':';

		// Token: 0x040095DC RID: 38364
		private const char guidDelim = ',';

		// Token: 0x040095DD RID: 38365
		private const string guidFormat = "N";

		// Token: 0x040095DE RID: 38366
		private string m_strVersionHistory;

		// Token: 0x040095DF RID: 38367
		private SortedList m_versions;

		// Token: 0x040095E0 RID: 38368
		private int m_oldestIndex = -1;

		// Token: 0x040095E1 RID: 38369
		private uint m_currentVersion;
	}
}
