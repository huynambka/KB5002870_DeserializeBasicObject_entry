using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200086D RID: 2157
	internal sealed class SPAlternateStreamProviderKey : SPAutoSerializingObject
	{
		// Token: 0x170018BF RID: 6335
		// (get) Token: 0x060058A4 RID: 22692 RVA: 0x002ABE8C File Offset: 0x002AA08C
		public string Extension
		{
			get
			{
				return this.m_extension;
			}
		}

		// Token: 0x170018C0 RID: 6336
		// (get) Token: 0x060058A5 RID: 22693 RVA: 0x002ABE94 File Offset: 0x002AA094
		public string StreamType
		{
			get
			{
				return this.m_streamType;
			}
		}

		// Token: 0x060058A6 RID: 22694 RVA: 0x002ABE9C File Offset: 0x002AA09C
		public SPAlternateStreamProviderKey()
		{
		}

		// Token: 0x060058A7 RID: 22695 RVA: 0x002ABEA4 File Offset: 0x002AA0A4
		public SPAlternateStreamProviderKey(string extension, string streamType)
		{
			this.m_extension = extension;
			this.m_streamType = streamType;
		}

		// Token: 0x040035F7 RID: 13815
		[Persisted]
		private string m_extension;

		// Token: 0x040035F8 RID: 13816
		[Persisted]
		private string m_streamType;

		// Token: 0x0200086E RID: 2158
		internal class SPAlternateStreamProviderKeyComparer : IEqualityComparer<SPAlternateStreamProviderKey>
		{
			// Token: 0x060058A8 RID: 22696 RVA: 0x002ABEBC File Offset: 0x002AA0BC
			public bool Equals(SPAlternateStreamProviderKey key1, SPAlternateStreamProviderKey key2)
			{
				StringComparer ordinalIgnoreCase = StringComparer.OrdinalIgnoreCase;
				return ordinalIgnoreCase.Equals(key1.StreamType, key2.StreamType) && ordinalIgnoreCase.Equals(key1.Extension, key2.Extension);
			}

			// Token: 0x060058A9 RID: 22697 RVA: 0x002ABEF8 File Offset: 0x002AA0F8
			public int GetHashCode(SPAlternateStreamProviderKey key)
			{
				StringComparer ordinalIgnoreCase = StringComparer.OrdinalIgnoreCase;
				return ordinalIgnoreCase.GetHashCode(key.Extension) ^ ordinalIgnoreCase.GetHashCode(key.StreamType);
			}
		}
	}
}
