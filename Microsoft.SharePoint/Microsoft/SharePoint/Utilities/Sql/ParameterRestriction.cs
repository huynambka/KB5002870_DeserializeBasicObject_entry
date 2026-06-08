using System;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CD0 RID: 11472
	[Serializable]
	internal class ParameterRestriction : AliasedParameterRestriction
	{
		// Token: 0x0601BCDD RID: 113885 RVA: 0x009741E9 File Offset: 0x009723E9
		public ParameterRestriction(string column)
			: base(column, column)
		{
		}
	}
}
