using System;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CE0 RID: 11488
	[Serializable]
	internal class ConstantOrConstantRestriction : Restriction
	{
		// Token: 0x0601BD04 RID: 113924 RVA: 0x00974879 File Offset: 0x00972A79
		public ConstantOrConstantRestriction(string column, string constant1, params string[] constant2)
			: base(column)
		{
			this.SetConstants(constant1, constant2);
		}

		// Token: 0x1700911B RID: 37147
		// (get) Token: 0x0601BD05 RID: 113925 RVA: 0x0097488A File Offset: 0x00972A8A
		// (set) Token: 0x0601BD06 RID: 113926 RVA: 0x00974892 File Offset: 0x00972A92
		public bool ShouldUseInIndexSeek
		{
			get
			{
				return this.m_shouldUseInIndexSeek;
			}
			set
			{
				this.m_shouldUseInIndexSeek = value;
			}
		}

		// Token: 0x0601BD07 RID: 113927 RVA: 0x0097489C File Offset: 0x00972A9C
		public void SetConstants(string constant1, params string[] constant2)
		{
			this.m_constants = new string[constant2.Length + 1];
			this.m_constants[0] = constant1;
			for (int i = 0; i < constant2.Length; i++)
			{
				this.m_constants[i + 1] = constant2[i];
			}
		}

		// Token: 0x0601BD08 RID: 113928 RVA: 0x009748DD File Offset: 0x00972ADD
		public override string GetParameter(Table table)
		{
			return null;
		}

		// Token: 0x0601BD09 RID: 113929 RVA: 0x009748E0 File Offset: 0x00972AE0
		public override string GetWhere(Table table)
		{
			Column column = table.LookupLogicalColumns(base.ParamName);
			if (column == null || column.Nullable)
			{
				throw new InvalidOperationException(base.GetType().Name + " " + table.Name + base.ParamName);
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("(");
			for (int i = 0; i < this.m_constants.Length; i++)
			{
				if (i != 0)
				{
					stringBuilder.Append(" OR ");
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} = {1}", new object[]
				{
					column.Name,
					this.m_constants[i]
				});
			}
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}

		// Token: 0x040174A6 RID: 95398
		[NonSerialized]
		private bool m_shouldUseInIndexSeek;

		// Token: 0x040174A7 RID: 95399
		private string[] m_constants;
	}
}
