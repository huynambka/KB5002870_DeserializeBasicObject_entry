using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CC6 RID: 11462
	[Serializable]
	public class Column
	{
		// Token: 0x1700910B RID: 37131
		// (get) Token: 0x0601BCAB RID: 113835 RVA: 0x00973D2B File Offset: 0x00971F2B
		internal string DefaultExpression
		{
			get
			{
				return this.m_defaultExp;
			}
		}

		// Token: 0x1700910C RID: 37132
		// (get) Token: 0x0601BCAC RID: 113836 RVA: 0x00973D33 File Offset: 0x00971F33
		internal string DefaultConstraintName
		{
			get
			{
				return this.m_defaultConstraintName;
			}
		}

		// Token: 0x1700910D RID: 37133
		// (get) Token: 0x0601BCAD RID: 113837 RVA: 0x00973D3B File Offset: 0x00971F3B
		// (set) Token: 0x0601BCAE RID: 113838 RVA: 0x00973D43 File Offset: 0x00971F43
		internal string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x1700910E RID: 37134
		// (get) Token: 0x0601BCAF RID: 113839 RVA: 0x00973D4C File Offset: 0x00971F4C
		internal bool Nullable
		{
			get
			{
				return this.m_nullable;
			}
		}

		// Token: 0x1700910F RID: 37135
		// (get) Token: 0x0601BCB0 RID: 113840 RVA: 0x00973D54 File Offset: 0x00971F54
		internal SqlDbType BaseType
		{
			get
			{
				return this.m_baseType;
			}
		}

		// Token: 0x17009110 RID: 37136
		// (get) Token: 0x0601BCB1 RID: 113841 RVA: 0x00973D5C File Offset: 0x00971F5C
		// (set) Token: 0x0601BCB2 RID: 113842 RVA: 0x00973D64 File Offset: 0x00971F64
		internal int Size
		{
			get
			{
				return this.m_size;
			}
			set
			{
				this.m_size = value;
			}
		}

		// Token: 0x17009111 RID: 37137
		// (get) Token: 0x0601BCB3 RID: 113843 RVA: 0x00973D6D File Offset: 0x00971F6D
		internal byte Scale
		{
			get
			{
				return this.m_scale;
			}
		}

		// Token: 0x17009112 RID: 37138
		// (get) Token: 0x0601BCB4 RID: 113844 RVA: 0x00973D75 File Offset: 0x00971F75
		internal byte Precision
		{
			get
			{
				return this.m_precision;
			}
		}

		// Token: 0x17009113 RID: 37139
		// (get) Token: 0x0601BCB5 RID: 113845 RVA: 0x00973D7D File Offset: 0x00971F7D
		internal bool HasDefaultExpression
		{
			get
			{
				return this.m_hasDefaultExpression || this.m_defaultExp != null;
			}
		}

		// Token: 0x17009114 RID: 37140
		// (get) Token: 0x0601BCB6 RID: 113846 RVA: 0x00973D95 File Offset: 0x00971F95
		// (set) Token: 0x0601BCB7 RID: 113847 RVA: 0x00973D9D File Offset: 0x00971F9D
		internal bool TvpNotCallableFromCSharp { get; set; }

		// Token: 0x0601BCB8 RID: 113848 RVA: 0x00973DA8 File Offset: 0x00971FA8
		public Column(string name, SqlDbType baseType, int size, bool nullable, bool hasDefaultExpression)
			: this(name, baseType, size, nullable, null, null, 0, 0, hasDefaultExpression)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
		}

		// Token: 0x0601BCB9 RID: 113849 RVA: 0x00973DD4 File Offset: 0x00971FD4
		public Column(string name, SqlDbType baseType, bool nullable, bool hasDefaultExpression, byte precision, byte scale)
			: this(name, baseType, 0, nullable, null, null, precision, scale, hasDefaultExpression)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
		}

		// Token: 0x0601BCBA RID: 113850 RVA: 0x00973E03 File Offset: 0x00972003
		internal Column(string name, CustomType t, bool nullable)
			: this(name, t, nullable, null)
		{
		}

		// Token: 0x0601BCBB RID: 113851 RVA: 0x00973E0F File Offset: 0x0097200F
		internal Column(string name, SqlDbType t, bool nullable, string defaultExpression)
			: this(name, t, 0, nullable, defaultExpression, null)
		{
		}

		// Token: 0x0601BCBC RID: 113852 RVA: 0x00973E20 File Offset: 0x00972020
		internal Column(string name, SqlDbType t, bool nullable, string defaultExpression, string defaultConstraintName)
			: this(name, t, 0, nullable, defaultExpression, defaultConstraintName, 0, 0, defaultExpression != null)
		{
		}

		// Token: 0x0601BCBD RID: 113853 RVA: 0x00973E45 File Offset: 0x00972045
		internal Column(string name, SqlDbType t, bool nullable)
			: this(name, t, 0, nullable, null, null)
		{
		}

		// Token: 0x0601BCBE RID: 113854 RVA: 0x00973E53 File Offset: 0x00972053
		internal Column(string name, SqlDbType t, int size, bool nullable)
			: this(name, t, size, nullable, null, null)
		{
		}

		// Token: 0x0601BCBF RID: 113855 RVA: 0x00973E62 File Offset: 0x00972062
		internal Column(string name, CustomType custType, bool nullable, string defaultExpression)
			: this(name, custType.Type, custType.Size, nullable, defaultExpression, null)
		{
			this.m_custType = custType;
		}

		// Token: 0x0601BCC0 RID: 113856 RVA: 0x00973E84 File Offset: 0x00972084
		internal Column(string name, SqlDbType type, int size, bool nullable, string defaultExpression)
			: this(name, type, size, nullable, defaultExpression, null, 0, 0, defaultExpression != null)
		{
		}

		// Token: 0x0601BCC1 RID: 113857 RVA: 0x00973EAC File Offset: 0x009720AC
		internal Column(string name, SqlDbType type, int size, bool nullable, string defaultExpression, string defaultConstraintName)
			: this(name, type, size, nullable, defaultExpression, defaultConstraintName, 0, 0, defaultExpression != null)
		{
		}

		// Token: 0x0601BCC2 RID: 113858 RVA: 0x00973ED4 File Offset: 0x009720D4
		internal Column(string name, SqlDbType type, int size, bool nullable, string defaultExpression, string defaultConstraintName, byte precision, byte scale, bool hasDefaultExpression)
		{
			this.m_name = name;
			this.m_baseType = type;
			this.m_nullable = nullable;
			this.m_defaultExp = defaultExpression;
			this.m_defaultConstraintName = defaultConstraintName;
			this.m_size = size;
			this.m_precision = precision;
			this.m_scale = scale;
			this.m_hasDefaultExpression = hasDefaultExpression;
			this.TvpNotCallableFromCSharp = false;
			SqlSchema.ValidateSqlDbType(type, size, precision, scale);
		}

		// Token: 0x0601BCC3 RID: 113859 RVA: 0x00973F3E File Offset: 0x0097213E
		internal string GetTypeAsString()
		{
			if (this.m_custType == null)
			{
				return SqlSchema.SqlDbTypeToString(this.BaseType, this.Size, this.Precision, this.Scale);
			}
			return this.m_custType.Name;
		}

		// Token: 0x0601BCC4 RID: 113860 RVA: 0x00973F71 File Offset: 0x00972171
		internal virtual string ToStringWithNoNullNoDefault()
		{
			return "[" + this.Name + "] " + this.GetTypeAsString();
		}

		// Token: 0x0601BCC5 RID: 113861 RVA: 0x00973F90 File Offset: 0x00972190
		public override string ToString()
		{
			return this.ToStringWithNoNullNoDefault() + (this.m_nullable ? " NULL" : " NOT NULL") + ((this.m_defaultConstraintName != null) ? (" CONSTRAINT [" + this.m_defaultConstraintName + "] ") : "") + ((this.m_defaultExp != null) ? (" DEFAULT " + this.m_defaultExp) : "");
		}

		// Token: 0x04017487 RID: 95367
		private string m_name;

		// Token: 0x04017488 RID: 95368
		private SqlDbType m_baseType;

		// Token: 0x04017489 RID: 95369
		private CustomType m_custType;

		// Token: 0x0401748A RID: 95370
		private int m_size;

		// Token: 0x0401748B RID: 95371
		private bool m_nullable;

		// Token: 0x0401748C RID: 95372
		private string m_defaultExp;

		// Token: 0x0401748D RID: 95373
		private string m_defaultConstraintName;

		// Token: 0x0401748E RID: 95374
		private bool m_hasDefaultExpression;

		// Token: 0x0401748F RID: 95375
		private byte m_precision;

		// Token: 0x04017490 RID: 95376
		private byte m_scale;
	}
}
