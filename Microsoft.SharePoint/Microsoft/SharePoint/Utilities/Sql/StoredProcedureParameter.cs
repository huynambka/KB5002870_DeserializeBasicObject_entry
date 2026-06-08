using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CE6 RID: 11494
	[Serializable]
	internal class StoredProcedureParameter
	{
		// Token: 0x0601BD35 RID: 113973 RVA: 0x00975BB8 File Offset: 0x00973DB8
		public StoredProcedureParameter(string name, TableValuedParameter tvp)
			: this(name, SqlDbType.Structured)
		{
			this.TableValuedParameter = tvp;
		}

		// Token: 0x0601BD36 RID: 113974 RVA: 0x00975BCA File Offset: 0x00973DCA
		public StoredProcedureParameter(string name, SqlDbType type)
			: this(name, type, 0)
		{
		}

		// Token: 0x0601BD37 RID: 113975 RVA: 0x00975BD5 File Offset: 0x00973DD5
		public StoredProcedureParameter(string name, SqlDbType type, int size)
			: this(name, type, size, false)
		{
		}

		// Token: 0x0601BD38 RID: 113976 RVA: 0x00975BE1 File Offset: 0x00973DE1
		public StoredProcedureParameter(string name, SqlDbType type, bool isOut)
			: this(name, type, 0, isOut)
		{
		}

		// Token: 0x0601BD39 RID: 113977 RVA: 0x00975BED File Offset: 0x00973DED
		public StoredProcedureParameter(string name, SqlDbType type, int size, bool isOut)
		{
			SqlSchema.ValidateSqlDbType(type, size);
			this.Name = name;
			this.Type = type;
			this.Size = size;
			this.IsOut = isOut;
		}

		// Token: 0x17009127 RID: 37159
		// (get) Token: 0x0601BD3A RID: 113978 RVA: 0x00975C19 File Offset: 0x00973E19
		// (set) Token: 0x0601BD3B RID: 113979 RVA: 0x00975C21 File Offset: 0x00973E21
		public string Name { get; private set; }

		// Token: 0x17009128 RID: 37160
		// (get) Token: 0x0601BD3C RID: 113980 RVA: 0x00975C2A File Offset: 0x00973E2A
		// (set) Token: 0x0601BD3D RID: 113981 RVA: 0x00975C32 File Offset: 0x00973E32
		public SqlDbType Type { get; private set; }

		// Token: 0x17009129 RID: 37161
		// (get) Token: 0x0601BD3E RID: 113982 RVA: 0x00975C3B File Offset: 0x00973E3B
		// (set) Token: 0x0601BD3F RID: 113983 RVA: 0x00975C43 File Offset: 0x00973E43
		public TableValuedParameter TableValuedParameter { get; private set; }

		// Token: 0x1700912A RID: 37162
		// (get) Token: 0x0601BD40 RID: 113984 RVA: 0x00975C4C File Offset: 0x00973E4C
		// (set) Token: 0x0601BD41 RID: 113985 RVA: 0x00975C54 File Offset: 0x00973E54
		public int Size { get; private set; }

		// Token: 0x1700912B RID: 37163
		// (get) Token: 0x0601BD42 RID: 113986 RVA: 0x00975C5D File Offset: 0x00973E5D
		// (set) Token: 0x0601BD43 RID: 113987 RVA: 0x00975C65 File Offset: 0x00973E65
		public bool IsOut { get; private set; }

		// Token: 0x0601BD44 RID: 113988 RVA: 0x00975C70 File Offset: 0x00973E70
		public override string ToString()
		{
			return this.Name + " " + ((this.TableValuedParameter != null) ? (this.TableValuedParameter.Name + " READONLY") : (SqlSchema.SqlDbTypeToString(this.Type, this.Size) + (this.IsOut ? " OUTPUT" : string.Empty)));
		}
	}
}
