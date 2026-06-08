using System;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CD8 RID: 11480
	[Serializable]
	internal class ParameterLikeRestriction : AliasedParameterLikeRestriction
	{
		// Token: 0x0601BCEC RID: 113900 RVA: 0x00974551 File Offset: 0x00972751
		public ParameterLikeRestriction(string column)
			: base(column + "Like", column)
		{
		}
	}
}
