using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A11 RID: 2577
	internal sealed class SPResourceTrackingRuleKey : SPAutoSerializingObject
	{
		// Token: 0x17001EA4 RID: 7844
		// (get) Token: 0x06006C12 RID: 27666 RVA: 0x0032E18A File Offset: 0x0032C38A
		internal static IEqualityComparer<SPResourceTrackingRuleKey> DefaultComparer
		{
			get
			{
				return new SPResourceTrackingRuleKey.Comparer();
			}
		}

		// Token: 0x06006C13 RID: 27667 RVA: 0x0032E191 File Offset: 0x0032C391
		public SPResourceTrackingRuleKey()
		{
		}

		// Token: 0x06006C14 RID: 27668 RVA: 0x0032E199 File Offset: 0x0032C399
		internal SPResourceTrackingRuleKey(SPResourceKind kind, string appliesTo)
		{
			this.m_kind = kind;
			this.m_appliesTo = appliesTo;
		}

		// Token: 0x17001EA5 RID: 7845
		// (get) Token: 0x06006C15 RID: 27669 RVA: 0x0032E1AF File Offset: 0x0032C3AF
		internal SPResourceKind Kind
		{
			get
			{
				return this.m_kind;
			}
		}

		// Token: 0x17001EA6 RID: 7846
		// (get) Token: 0x06006C16 RID: 27670 RVA: 0x0032E1B7 File Offset: 0x0032C3B7
		internal string AppliesTo
		{
			get
			{
				return this.m_appliesTo;
			}
		}

		// Token: 0x04003F8E RID: 16270
		[Persisted]
		private SPResourceKind m_kind;

		// Token: 0x04003F8F RID: 16271
		[Persisted]
		private string m_appliesTo;

		// Token: 0x02000A12 RID: 2578
		private class Comparer : IEqualityComparer<SPResourceTrackingRuleKey>
		{
			// Token: 0x06006C17 RID: 27671 RVA: 0x0032E1BF File Offset: 0x0032C3BF
			internal Comparer()
			{
			}

			// Token: 0x06006C18 RID: 27672 RVA: 0x0032E1C7 File Offset: 0x0032C3C7
			bool IEqualityComparer<SPResourceTrackingRuleKey>.Equals(SPResourceTrackingRuleKey key1, SPResourceTrackingRuleKey key2)
			{
				return key1.m_kind == key2.m_kind && SPResourceTrackingRuleKey.Comparer.s_nameComparer.Equals(key1.m_appliesTo, key2.m_appliesTo);
			}

			// Token: 0x06006C19 RID: 27673 RVA: 0x0032E1EF File Offset: 0x0032C3EF
			int IEqualityComparer<SPResourceTrackingRuleKey>.GetHashCode(SPResourceTrackingRuleKey key)
			{
				if (key.m_appliesTo == null)
				{
					return key.m_kind.GetHashCode();
				}
				return key.m_kind.GetHashCode() ^ SPResourceTrackingRuleKey.Comparer.s_nameComparer.GetHashCode(key.m_appliesTo);
			}

			// Token: 0x04003F90 RID: 16272
			private static StringComparer s_nameComparer = StringComparer.OrdinalIgnoreCase;
		}
	}
}
