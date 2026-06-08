using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003048 RID: 12360
	internal class DatabaseSchema : Schema
	{
		// Token: 0x170099CE RID: 39374
		// (get) Token: 0x0601DE9F RID: 122527 RVA: 0x00A523B0 File Offset: 0x00A505B0
		// (set) Token: 0x0601DEA0 RID: 122528 RVA: 0x00A523B8 File Offset: 0x00A505B8
		public string SqlSchema { get; set; }

		// Token: 0x170099CF RID: 39375
		// (get) Token: 0x0601DEA1 RID: 122529 RVA: 0x00A523C1 File Offset: 0x00A505C1
		internal SqlSession SqlSession
		{
			get
			{
				if (this.m_sqlSession == null)
				{
					this.m_sqlSession = SqlSession.GetSession(this.m_dsn.ToString());
				}
				return this.m_sqlSession;
			}
		}

		// Token: 0x0601DEA2 RID: 122530 RVA: 0x00A523E7 File Offset: 0x00A505E7
		private bool SkipSchema(string strSchema)
		{
			return string.Compare(strSchema, "sys", true) == 0 || (!string.IsNullOrEmpty(this.SqlSchema) && string.Compare(this.SqlSchema, strSchema, true) != 0);
		}

		// Token: 0x0601DEA3 RID: 122531 RVA: 0x00A52418 File Offset: 0x00A50618
		private bool SkipTable(string name)
		{
			return name == "dtproperties";
		}

		// Token: 0x0601DEA4 RID: 122532 RVA: 0x00A5242A File Offset: 0x00A5062A
		private bool SkipSProc(string name)
		{
			return name.StartsWith("dt_");
		}

		// Token: 0x170099D0 RID: 39376
		// (get) Token: 0x0601DEA5 RID: 122533 RVA: 0x00A5243C File Offset: 0x00A5063C
		[Schema.PropertyAttribute]
		internal EquatableDictionary<string, DatabaseSchema.Table> Tables
		{
			get
			{
				if (this.m_dictTables == null)
				{
					this.m_dictTables = new EquatableDictionary<string, DatabaseSchema.Table>(this);
					SqlCommand sqlCommand = new SqlCommand("sp_tables");
					sqlCommand.CommandType = CommandType.StoredProcedure;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@table_type", SqlDbType.NVarChar, 128);
					sqlParameter.Value = "'TABLE'";
					using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							string @string = sqlDataReader.GetString(1);
							if (!this.SkipSchema(@string) && !sqlDataReader.IsDBNull(2))
							{
								string text = sqlDataReader.GetString(2);
								if (!this.SkipTable(text))
								{
									text = string.Format("{0}.{1}", @string, text);
									this.m_dictTables.Add(text, new DatabaseSchema.Table(text, this));
								}
							}
						}
					}
				}
				return this.m_dictTables;
			}
		}

		// Token: 0x170099D1 RID: 39377
		// (get) Token: 0x0601DEA6 RID: 122534 RVA: 0x00A52520 File Offset: 0x00A50720
		[Schema.PropertyAttribute]
		internal EquatableDictionary<string, DatabaseSchema.View> Views
		{
			get
			{
				if (this.m_dictViews == null)
				{
					this.m_dictViews = new EquatableDictionary<string, DatabaseSchema.View>(this);
					SqlCommand sqlCommand = new SqlCommand("sp_tables");
					sqlCommand.CommandType = CommandType.StoredProcedure;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@table_type", SqlDbType.NVarChar, 128);
					sqlParameter.Value = "'VIEW'";
					using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							string @string = sqlDataReader.GetString(1);
							if (!this.SkipSchema(@string) && !sqlDataReader.IsDBNull(2))
							{
								string text = string.Format("{0}.{1}", @string, sqlDataReader.GetString(2));
								this.m_dictViews.Add(text, new DatabaseSchema.View(text, this));
							}
						}
					}
				}
				return this.m_dictViews;
			}
		}

		// Token: 0x170099D2 RID: 39378
		// (get) Token: 0x0601DEA7 RID: 122535 RVA: 0x00A525F8 File Offset: 0x00A507F8
		[Schema.PropertyAttribute]
		internal EquatableDictionary<string, string> SProcs
		{
			get
			{
				if (this.m_dictSProcs == null)
				{
					this.m_dictSProcs = new EquatableDictionary<string, string>(this);
					using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(new SqlCommand(this.m_sqlstrSProcs)))
					{
						while (sqlDataReader.Read())
						{
							string @string = sqlDataReader.GetString(0);
							if (!this.SkipSchema(@string) && !sqlDataReader.IsDBNull(1))
							{
								string text = sqlDataReader.GetString(1);
								if (!this.SkipSProc(text))
								{
									text = string.Format("{0}.{1}", @string, text);
									this.m_dictSProcs.Add(text, text);
								}
							}
						}
					}
				}
				return this.m_dictSProcs;
			}
		}

		// Token: 0x0601DEA8 RID: 122536 RVA: 0x00A526A4 File Offset: 0x00A508A4
		public DatabaseSchema(SqlConnectionStringBuilder dsn)
			: base(dsn.InitialCatalog)
		{
			this.m_dsn = dsn;
		}

		// Token: 0x04019040 RID: 102464
		private SqlSession m_sqlSession;

		// Token: 0x04019041 RID: 102465
		private SqlConnectionStringBuilder m_dsn;

		// Token: 0x04019042 RID: 102466
		private EquatableDictionary<string, DatabaseSchema.Table> m_dictTables;

		// Token: 0x04019043 RID: 102467
		private EquatableDictionary<string, DatabaseSchema.View> m_dictViews;

		// Token: 0x04019044 RID: 102468
		private EquatableDictionary<string, string> m_dictSProcs;

		// Token: 0x04019045 RID: 102469
		private string m_sqlstrSProcs = "SELECT S.name, O.name FROM sys.objects AS O INNER JOIN sys.schemas AS S ON O.schema_id = S.schema_id WHERE O.type = 'P'";

		// Token: 0x02003049 RID: 12361
		internal class Table : Schema
		{
			// Token: 0x170099D3 RID: 39379
			// (get) Token: 0x0601DEA9 RID: 122537 RVA: 0x00A526C4 File Offset: 0x00A508C4
			internal SqlSession SqlSession
			{
				get
				{
					return (this.m_schParent as DatabaseSchema).SqlSession;
				}
			}

			// Token: 0x0601DEAA RID: 122538 RVA: 0x00A526D8 File Offset: 0x00A508D8
			private void BindTableName(SqlCommand sqlCmd)
			{
				string text = "dbo";
				string text2 = this.Name;
				if (text2.IndexOf(".") > 0)
				{
					string[] array = this.Name.Split(new char[] { '.' }, StringSplitOptions.RemoveEmptyEntries);
					text = array[0];
					text2 = array[1];
				}
				sqlCmd.Parameters.AddWithValue("@table_name", text2);
				sqlCmd.Parameters.AddWithValue("@table_owner", text);
			}

			// Token: 0x170099D4 RID: 39380
			// (get) Token: 0x0601DEAB RID: 122539 RVA: 0x00A52748 File Offset: 0x00A50948
			[Schema.PropertyAttribute]
			private EquatableDictionary<string, DatabaseSchema.Table.Column> Columns
			{
				get
				{
					if (this.m_dictColumns == null)
					{
						this.m_dictColumns = new EquatableDictionary<string, DatabaseSchema.Table.Column>(this);
						SqlCommand sqlCommand = new SqlCommand("sp_columns");
						sqlCommand.CommandType = CommandType.StoredProcedure;
						this.BindTableName(sqlCommand);
						using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
						{
							while (sqlDataReader.Read())
							{
								if (!sqlDataReader.IsDBNull(3))
								{
									string @string = sqlDataReader.GetString(3);
									this.m_dictColumns.Add(@string, new DatabaseSchema.Table.Column(@string, sqlDataReader, this));
								}
							}
						}
					}
					return this.m_dictColumns;
				}
			}

			// Token: 0x170099D5 RID: 39381
			// (get) Token: 0x0601DEAC RID: 122540 RVA: 0x00A527E4 File Offset: 0x00A509E4
			[Schema.PropertyAttribute]
			private EquatableDictionary<string, DatabaseSchema.Table.Index> Indexes
			{
				get
				{
					if (this.m_dictIndexes == null)
					{
						this.m_dictIndexes = new EquatableDictionary<string, DatabaseSchema.Table.Index>(this);
						SqlCommand sqlCommand = new SqlCommand("sp_helpindex");
						sqlCommand.CommandType = CommandType.StoredProcedure;
						SqlParameter sqlParameter = sqlCommand.Parameters.Add("@objname", SqlDbType.NVarChar, 776);
						sqlParameter.Value = this.Name;
						using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
						{
							while (sqlDataReader.Read())
							{
								if (!sqlDataReader.IsDBNull(0))
								{
									string @string = sqlDataReader.GetString(0);
									this.m_dictIndexes.Add(@string, new DatabaseSchema.Table.Index(@string, sqlDataReader, this));
								}
							}
						}
					}
					return this.m_dictIndexes;
				}
			}

			// Token: 0x170099D6 RID: 39382
			// (get) Token: 0x0601DEAD RID: 122541 RVA: 0x00A528A0 File Offset: 0x00A50AA0
			[Schema.PropertyAttribute]
			private EquatableDictionary<string, DatabaseSchema.Table.Trigger> Triggers
			{
				get
				{
					if (this.m_dictTriggers == null)
					{
						this.m_dictTriggers = new EquatableDictionary<string, DatabaseSchema.Table.Trigger>(this);
						SqlCommand sqlCommand = new SqlCommand("sp_helptrigger");
						sqlCommand.CommandType = CommandType.StoredProcedure;
						SqlParameter sqlParameter = sqlCommand.Parameters.Add("@tabname", SqlDbType.NVarChar, 776);
						sqlParameter.Value = this.Name;
						using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
						{
							while (sqlDataReader.Read())
							{
								if (!sqlDataReader.IsDBNull(0))
								{
									string @string = sqlDataReader.GetString(0);
									this.m_dictTriggers.Add(@string, new DatabaseSchema.Table.Trigger(@string, sqlDataReader, this));
								}
							}
						}
					}
					return this.m_dictTriggers;
				}
			}

			// Token: 0x170099D7 RID: 39383
			// (get) Token: 0x0601DEAE RID: 122542 RVA: 0x00A5295C File Offset: 0x00A50B5C
			[Schema.PropertyAttribute]
			private DatabaseSchema.Table.PrimaryKey PrimaryKeys
			{
				get
				{
					if (this.m_pKey == null)
					{
						SqlCommand sqlCommand = new SqlCommand("sp_pkeys");
						sqlCommand.CommandType = CommandType.StoredProcedure;
						this.BindTableName(sqlCommand);
						using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
						{
							if (sqlDataReader.HasRows)
							{
								sqlDataReader.Read();
								string @string = sqlDataReader.GetString(5);
								this.m_pKey = new DatabaseSchema.Table.PrimaryKey(@string, sqlDataReader, this);
							}
						}
					}
					return this.m_pKey;
				}
			}

			// Token: 0x0601DEAF RID: 122543 RVA: 0x00A529E0 File Offset: 0x00A50BE0
			internal Table(string strName, DatabaseSchema db)
				: base(strName, db)
			{
			}

			// Token: 0x04019047 RID: 102471
			private EquatableDictionary<string, DatabaseSchema.Table.Column> m_dictColumns;

			// Token: 0x04019048 RID: 102472
			private EquatableDictionary<string, DatabaseSchema.Table.Index> m_dictIndexes;

			// Token: 0x04019049 RID: 102473
			private EquatableDictionary<string, DatabaseSchema.Table.Trigger> m_dictTriggers;

			// Token: 0x0401904A RID: 102474
			private DatabaseSchema.Table.PrimaryKey m_pKey;

			// Token: 0x0200304A RID: 12362
			internal class Column : Schema
			{
				// Token: 0x170099D8 RID: 39384
				// (get) Token: 0x0601DEB0 RID: 122544 RVA: 0x00A529EA File Offset: 0x00A50BEA
				[Schema.PropertyAttribute]
				internal short? DataType
				{
					get
					{
						return this.m_dataType;
					}
				}

				// Token: 0x170099D9 RID: 39385
				// (get) Token: 0x0601DEB1 RID: 122545 RVA: 0x00A529F2 File Offset: 0x00A50BF2
				[Schema.PropertyAttribute]
				internal string TypeName
				{
					get
					{
						return this.m_typeName;
					}
				}

				// Token: 0x170099DA RID: 39386
				// (get) Token: 0x0601DEB2 RID: 122546 RVA: 0x00A529FA File Offset: 0x00A50BFA
				[Schema.PropertyAttribute]
				internal int? Precision
				{
					get
					{
						return this.m_precision;
					}
				}

				// Token: 0x170099DB RID: 39387
				// (get) Token: 0x0601DEB3 RID: 122547 RVA: 0x00A52A02 File Offset: 0x00A50C02
				[Schema.PropertyAttribute]
				internal int? Length
				{
					get
					{
						return this.m_length;
					}
				}

				// Token: 0x170099DC RID: 39388
				// (get) Token: 0x0601DEB4 RID: 122548 RVA: 0x00A52A0A File Offset: 0x00A50C0A
				[Schema.PropertyAttribute]
				internal short? Scale
				{
					get
					{
						return this.m_scale;
					}
				}

				// Token: 0x170099DD RID: 39389
				// (get) Token: 0x0601DEB5 RID: 122549 RVA: 0x00A52A12 File Offset: 0x00A50C12
				[Schema.PropertyAttribute]
				internal short? Radix
				{
					get
					{
						return this.m_radix;
					}
				}

				// Token: 0x170099DE RID: 39390
				// (get) Token: 0x0601DEB6 RID: 122550 RVA: 0x00A52A1A File Offset: 0x00A50C1A
				[Schema.PropertyAttribute]
				internal short? Nullable
				{
					get
					{
						return this.m_nullable;
					}
				}

				// Token: 0x170099DF RID: 39391
				// (get) Token: 0x0601DEB7 RID: 122551 RVA: 0x00A52A22 File Offset: 0x00A50C22
				internal string ColumnDefault
				{
					get
					{
						return this.m_columnDefault;
					}
				}

				// Token: 0x170099E0 RID: 39392
				// (get) Token: 0x0601DEB8 RID: 122552 RVA: 0x00A52A2A File Offset: 0x00A50C2A
				[Schema.PropertyAttribute]
				internal short SqlDataType
				{
					get
					{
						return this.m_sqlDataType;
					}
				}

				// Token: 0x170099E1 RID: 39393
				// (get) Token: 0x0601DEB9 RID: 122553 RVA: 0x00A52A32 File Offset: 0x00A50C32
				[Schema.PropertyAttribute]
				internal short? SqlDateTimeSubType
				{
					get
					{
						return this.m_sqlDateTimeSubType;
					}
				}

				// Token: 0x170099E2 RID: 39394
				// (get) Token: 0x0601DEBA RID: 122554 RVA: 0x00A52A3A File Offset: 0x00A50C3A
				[Schema.PropertyAttribute]
				internal int? CharOctentLength
				{
					get
					{
						return this.m_charOctetLength;
					}
				}

				// Token: 0x0601DEBB RID: 122555 RVA: 0x00A52A44 File Offset: 0x00A50C44
				internal Column(string strName, SqlDataReader dr, DatabaseSchema.Table table)
					: base(strName, table)
				{
					if (!dr.IsDBNull(4))
					{
						this.m_dataType = new short?(dr.GetInt16(4));
					}
					if (!dr.IsDBNull(5))
					{
						this.m_typeName = dr.GetString(5);
					}
					if (!dr.IsDBNull(6))
					{
						this.m_precision = new int?(dr.GetInt32(6));
					}
					if (!dr.IsDBNull(7))
					{
						this.m_length = new int?(dr.GetInt32(7));
					}
					if (!dr.IsDBNull(8))
					{
						this.m_scale = new short?(dr.GetInt16(8));
					}
					if (!dr.IsDBNull(9))
					{
						this.m_radix = new short?(dr.GetInt16(9));
					}
					if (!dr.IsDBNull(10))
					{
						this.m_nullable = new short?(dr.GetInt16(10));
					}
					if (!dr.IsDBNull(12))
					{
						this.m_columnDefault = dr.GetString(12);
					}
					this.m_sqlDataType = dr.GetInt16(13);
					if (!dr.IsDBNull(14))
					{
						this.m_sqlDateTimeSubType = new short?(dr.GetInt16(14));
					}
					if (!dr.IsDBNull(15))
					{
						this.m_charOctetLength = new int?(dr.GetInt32(15));
					}
				}

				// Token: 0x0401904B RID: 102475
				private short m_sqlDataType;

				// Token: 0x0401904C RID: 102476
				private int? m_precision;

				// Token: 0x0401904D RID: 102477
				private int? m_length;

				// Token: 0x0401904E RID: 102478
				private int? m_charOctetLength;

				// Token: 0x0401904F RID: 102479
				private short? m_dataType;

				// Token: 0x04019050 RID: 102480
				private short? m_scale;

				// Token: 0x04019051 RID: 102481
				private short? m_radix;

				// Token: 0x04019052 RID: 102482
				private short? m_nullable;

				// Token: 0x04019053 RID: 102483
				private short? m_sqlDateTimeSubType;

				// Token: 0x04019054 RID: 102484
				private string m_columnDefault;

				// Token: 0x04019055 RID: 102485
				private string m_typeName;
			}

			// Token: 0x0200304B RID: 12363
			internal class Trigger : Schema
			{
				// Token: 0x170099E3 RID: 39395
				// (get) Token: 0x0601DEBC RID: 122556 RVA: 0x00A52B75 File Offset: 0x00A50D75
				[Schema.PropertyAttribute]
				internal bool IsUpdate
				{
					get
					{
						return this.m_isUpdate;
					}
				}

				// Token: 0x170099E4 RID: 39396
				// (get) Token: 0x0601DEBD RID: 122557 RVA: 0x00A52B7D File Offset: 0x00A50D7D
				[Schema.PropertyAttribute]
				internal bool IsDelete
				{
					get
					{
						return this.m_isDelete;
					}
				}

				// Token: 0x170099E5 RID: 39397
				// (get) Token: 0x0601DEBE RID: 122558 RVA: 0x00A52B85 File Offset: 0x00A50D85
				[Schema.PropertyAttribute]
				internal bool IsInsert
				{
					get
					{
						return this.m_isInsert;
					}
				}

				// Token: 0x170099E6 RID: 39398
				// (get) Token: 0x0601DEBF RID: 122559 RVA: 0x00A52B8D File Offset: 0x00A50D8D
				[Schema.PropertyAttribute]
				internal bool IsAfter
				{
					get
					{
						return this.m_isAfter;
					}
				}

				// Token: 0x0601DEC0 RID: 122560 RVA: 0x00A52B98 File Offset: 0x00A50D98
				internal Trigger(string strName, SqlDataReader dr, DatabaseSchema.Table table)
					: base(strName, table)
				{
					if (!dr.IsDBNull(2))
					{
						this.m_isUpdate = dr.GetInt32(2) != 0;
					}
					if (!dr.IsDBNull(3))
					{
						this.m_isDelete = dr.GetInt32(3) != 0;
					}
					if (!dr.IsDBNull(4))
					{
						this.m_isInsert = dr.GetInt32(4) != 0;
					}
					if (!dr.IsDBNull(5))
					{
						this.m_isAfter = dr.GetInt32(5) != 0;
					}
				}

				// Token: 0x04019056 RID: 102486
				private bool m_isUpdate;

				// Token: 0x04019057 RID: 102487
				private bool m_isDelete;

				// Token: 0x04019058 RID: 102488
				private bool m_isInsert;

				// Token: 0x04019059 RID: 102489
				private bool m_isAfter;
			}

			// Token: 0x0200304C RID: 12364
			internal class Index : Schema
			{
				// Token: 0x170099E7 RID: 39399
				// (get) Token: 0x0601DEC1 RID: 122561 RVA: 0x00A52C1D File Offset: 0x00A50E1D
				internal string Description
				{
					get
					{
						return this.m_description;
					}
				}

				// Token: 0x170099E8 RID: 39400
				// (get) Token: 0x0601DEC2 RID: 122562 RVA: 0x00A52C25 File Offset: 0x00A50E25
				[Schema.PropertyAttribute]
				internal string Keys
				{
					get
					{
						return this.m_keys;
					}
				}

				// Token: 0x0601DEC3 RID: 122563 RVA: 0x00A52C2D File Offset: 0x00A50E2D
				internal Index(string strName, SqlDataReader dr, DatabaseSchema.Table table)
					: base(strName, table)
				{
					if (!dr.IsDBNull(1))
					{
						this.m_description = dr.GetString(1);
					}
					if (!dr.IsDBNull(2))
					{
						this.m_keys = dr.GetString(2);
					}
				}

				// Token: 0x0401905A RID: 102490
				private string m_description;

				// Token: 0x0401905B RID: 102491
				private string m_keys;
			}

			// Token: 0x0200304D RID: 12365
			private class PrimaryKey : Schema
			{
				// Token: 0x170099E9 RID: 39401
				// (get) Token: 0x0601DEC4 RID: 122564 RVA: 0x00A52C63 File Offset: 0x00A50E63
				[Schema.PropertyAttribute]
				internal EquatableList<string> Columns
				{
					get
					{
						if (this.m_lstColumns == null)
						{
							this.m_lstColumns = new EquatableList<string>(this);
						}
						return this.m_lstColumns;
					}
				}

				// Token: 0x0601DEC5 RID: 122565 RVA: 0x00A52C7F File Offset: 0x00A50E7F
				internal PrimaryKey(string strName, SqlDataReader dr, DatabaseSchema.Table table)
					: base(strName, table)
				{
					this.Columns.Add(dr.GetString(3));
					while (dr.Read())
					{
						this.Columns.Add(dr.GetString(3));
					}
				}

				// Token: 0x0401905C RID: 102492
				private EquatableList<string> m_lstColumns;
			}
		}

		// Token: 0x0200304E RID: 12366
		internal class View : DatabaseSchema.Table
		{
			// Token: 0x0601DEC6 RID: 122566 RVA: 0x00A52CB7 File Offset: 0x00A50EB7
			internal View(string strName, DatabaseSchema db)
				: base(strName, db)
			{
			}
		}
	}
}
