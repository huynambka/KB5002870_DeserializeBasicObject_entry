using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000783 RID: 1923
	[AttributeUsage(AttributeTargets.Field)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class PersistedAttribute : Attribute
	{
		// Token: 0x06004AFB RID: 19195 RVA: 0x002477CC File Offset: 0x002459CC
		public PersistedAttribute()
		{
		}

		// Token: 0x06004AFC RID: 19196 RVA: 0x002477D4 File Offset: 0x002459D4
		public PersistedAttribute(PersistedAttributeMergeType MergeType)
		{
			this.m_MergeType = MergeType;
		}

		// Token: 0x06004AFD RID: 19197 RVA: 0x002477E3 File Offset: 0x002459E3
		internal PersistedAttribute(PersistedAttributeDemoteType demoteType)
		{
			this.m_DemoteType = demoteType;
		}

		// Token: 0x170014A0 RID: 5280
		// (get) Token: 0x06004AFE RID: 19198 RVA: 0x002477F2 File Offset: 0x002459F2
		public PersistedAttributeMergeType MergeType
		{
			get
			{
				return this.m_MergeType;
			}
		}

		// Token: 0x170014A1 RID: 5281
		// (get) Token: 0x06004AFF RID: 19199 RVA: 0x002477FA File Offset: 0x002459FA
		internal PersistedAttributeDemoteType DemoteType
		{
			get
			{
				return this.m_DemoteType;
			}
		}

		// Token: 0x04002E71 RID: 11889
		private PersistedAttributeMergeType m_MergeType;

		// Token: 0x04002E72 RID: 11890
		private PersistedAttributeDemoteType m_DemoteType;
	}
}
