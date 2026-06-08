using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CE1 RID: 11489
	[Serializable]
	internal abstract class TwoAliasParameterRestriction : AliasedParameterRestriction
	{
		// Token: 0x1700911C RID: 37148
		// (get) Token: 0x0601BD0A RID: 113930 RVA: 0x0097499F File Offset: 0x00972B9F
		public string Alias2
		{
			get
			{
				return this.m_alias2;
			}
		}

		// Token: 0x0601BD0B RID: 113931 RVA: 0x009749A7 File Offset: 0x00972BA7
		public TwoAliasParameterRestriction(string alias, string alias2, string column)
			: base(alias, column)
		{
			this.m_alias2 = alias2;
		}

		// Token: 0x0601BD0C RID: 113932 RVA: 0x009749B8 File Offset: 0x00972BB8
		public override string GetParameter(Table table)
		{
			Column column = table.LookupLogicalColumns(base.ParamName);
			return string.Format(CultureInfo.InvariantCulture, "@{0} {2}, @{1} {2}", new object[]
			{
				base.Alias,
				this.Alias2,
				column.GetTypeAsString()
			});
		}

		// Token: 0x0601BD0D RID: 113933 RVA: 0x00974A04 File Offset: 0x00972C04
		public override string GetWhere(Table table)
		{
			throw new NotImplementedException();
		}

		// Token: 0x040174A8 RID: 95400
		protected string m_alias2;
	}
}
