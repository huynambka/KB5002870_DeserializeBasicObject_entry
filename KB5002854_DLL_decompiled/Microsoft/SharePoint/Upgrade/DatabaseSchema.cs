using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

internal class DatabaseSchema : Schema
{
	internal class Table : Schema
	{
		internal class Column : Schema
		{
			private short m_sqlDataType;

			private int? m_precision;

			private int? m_length;

			private int? m_charOctetLength;

			private short? m_dataType;

			private short? m_scale;

			private short? m_radix;

			private short? m_nullable;

			private short? m_sqlDateTimeSubType;

			private string m_columnDefault;

			private string m_typeName;

			[Property]
			internal short? DataType => m_dataType;

			[Property]
			internal string TypeName => m_typeName;

			[Property]
			internal int? Precision => m_precision;

			[Property]
			internal int? Length => m_length;

			[Property]
			internal short? Scale => m_scale;

			[Property]
			internal short? Radix => m_radix;

			[Property]
			internal short? Nullable => m_nullable;

			internal string ColumnDefault => m_columnDefault;

			[Property]
			internal short SqlDataType => m_sqlDataType;

			[Property]
			internal short? SqlDateTimeSubType => m_sqlDateTimeSubType;

			[Property]
			internal int? CharOctentLength => m_charOctetLength;

			internal Column(string strName, SqlDataReader dr, Table table)
				: base(strName, table)
			{
				if (!dr.IsDBNull(4))
				{
					m_dataType = dr.GetInt16(4);
				}
				if (!dr.IsDBNull(5))
				{
					m_typeName = dr.GetString(5);
				}
				if (!dr.IsDBNull(6))
				{
					m_precision = dr.GetInt32(6);
				}
				if (!dr.IsDBNull(7))
				{
					m_length = dr.GetInt32(7);
				}
				if (!dr.IsDBNull(8))
				{
					m_scale = dr.GetInt16(8);
				}
				if (!dr.IsDBNull(9))
				{
					m_radix = dr.GetInt16(9);
				}
				if (!dr.IsDBNull(10))
				{
					m_nullable = dr.GetInt16(10);
				}
				if (!dr.IsDBNull(12))
				{
					m_columnDefault = dr.GetString(12);
				}
				m_sqlDataType = dr.GetInt16(13);
				if (!dr.IsDBNull(14))
				{
					m_sqlDateTimeSubType = dr.GetInt16(14);
				}
				if (!dr.IsDBNull(15))
				{
					m_charOctetLength = dr.GetInt32(15);
				}
			}
		}

		internal class Trigger : Schema
		{
			private bool m_isUpdate;

			private bool m_isDelete;

			private bool m_isInsert;

			private bool m_isAfter;

			[Property]
			internal bool IsUpdate => m_isUpdate;

			[Property]
			internal bool IsDelete => m_isDelete;

			[Property]
			internal bool IsInsert => m_isInsert;

			[Property]
			internal bool IsAfter => m_isAfter;

			internal Trigger(string strName, SqlDataReader dr, Table table)
				: base(strName, table)
			{
				if (!dr.IsDBNull(2))
				{
					m_isUpdate = dr.GetInt32(2) != 0;
				}
				if (!dr.IsDBNull(3))
				{
					m_isDelete = dr.GetInt32(3) != 0;
				}
				if (!dr.IsDBNull(4))
				{
					m_isInsert = dr.GetInt32(4) != 0;
				}
				if (!dr.IsDBNull(5))
				{
					m_isAfter = dr.GetInt32(5) != 0;
				}
			}
		}

		internal class Index : Schema
		{
			private string m_description;

			private string m_keys;

			internal string Description => m_description;

			[Property]
			internal string Keys => m_keys;

			internal Index(string strName, SqlDataReader dr, Table table)
				: base(strName, table)
			{
				if (!dr.IsDBNull(1))
				{
					m_description = dr.GetString(1);
				}
				if (!dr.IsDBNull(2))
				{
					m_keys = dr.GetString(2);
				}
			}
		}

		private class PrimaryKey : Schema
		{
			private EquatableList<string> m_lstColumns;

			[Property]
			internal EquatableList<string> Columns
			{
				get
				{
					if (m_lstColumns == null)
					{
						m_lstColumns = new EquatableList<string>(this);
					}
					return m_lstColumns;
				}
			}

			internal PrimaryKey(string strName, SqlDataReader dr, Table table)
				: base(strName, table)
			{
				Columns.Add(dr.GetString(3));
				while (dr.Read())
				{
					Columns.Add(dr.GetString(3));
				}
			}
		}

		private EquatableDictionary<string, Column> m_dictColumns;

		private EquatableDictionary<string, Index> m_dictIndexes;

		private EquatableDictionary<string, Trigger> m_dictTriggers;

		private PrimaryKey m_pKey;

		internal SqlSession SqlSession => (m_schParent as DatabaseSchema).SqlSession;

		[Property]
		private EquatableDictionary<string, Column> Columns
		{
			get
			{
				if (m_dictColumns == null)
				{
					m_dictColumns = new EquatableDictionary<string, Column>(this);
					SqlCommand sqlCommand = new SqlCommand("sp_columns");
					sqlCommand.CommandType = CommandType.StoredProcedure;
					BindTableName(sqlCommand);
					using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
					while (sqlDataReader.Read())
					{
						string text = null;
						if (!sqlDataReader.IsDBNull(3))
						{
							text = sqlDataReader.GetString(3);
							m_dictColumns.Add(text, new Column(text, sqlDataReader, this));
						}
					}
				}
				return m_dictColumns;
			}
		}

		[Property]
		private EquatableDictionary<string, Index> Indexes
		{
			get
			{
				if (m_dictIndexes == null)
				{
					m_dictIndexes = new EquatableDictionary<string, Index>(this);
					SqlCommand sqlCommand = new SqlCommand("sp_helpindex");
					sqlCommand.CommandType = CommandType.StoredProcedure;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@objname", SqlDbType.NVarChar, 776);
					sqlParameter.Value = Name;
					using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
					while (sqlDataReader.Read())
					{
						string text = null;
						if (!sqlDataReader.IsDBNull(0))
						{
							text = sqlDataReader.GetString(0);
							m_dictIndexes.Add(text, new Index(text, sqlDataReader, this));
						}
					}
				}
				return m_dictIndexes;
			}
		}

		[Property]
		private EquatableDictionary<string, Trigger> Triggers
		{
			get
			{
				if (m_dictTriggers == null)
				{
					m_dictTriggers = new EquatableDictionary<string, Trigger>(this);
					SqlCommand sqlCommand = new SqlCommand("sp_helptrigger");
					sqlCommand.CommandType = CommandType.StoredProcedure;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@tabname", SqlDbType.NVarChar, 776);
					sqlParameter.Value = Name;
					using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
					while (sqlDataReader.Read())
					{
						string text = null;
						if (!sqlDataReader.IsDBNull(0))
						{
							text = sqlDataReader.GetString(0);
							m_dictTriggers.Add(text, new Trigger(text, sqlDataReader, this));
						}
					}
				}
				return m_dictTriggers;
			}
		}

		[Property]
		private PrimaryKey PrimaryKeys
		{
			get
			{
				if (m_pKey == null)
				{
					SqlCommand sqlCommand = new SqlCommand("sp_pkeys");
					sqlCommand.CommandType = CommandType.StoredProcedure;
					BindTableName(sqlCommand);
					using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
					string text = null;
					if (sqlDataReader.HasRows)
					{
						sqlDataReader.Read();
						text = sqlDataReader.GetString(5);
						m_pKey = new PrimaryKey(text, sqlDataReader, this);
					}
				}
				return m_pKey;
			}
		}

		private void BindTableName(SqlCommand sqlCmd)
		{
			string value = "dbo";
			string text = Name;
			if (text.IndexOf(".") > 0)
			{
				string[] array = Name.Split(new char[1] { '.' }, StringSplitOptions.RemoveEmptyEntries);
				value = array[0];
				text = array[1];
			}
			sqlCmd.Parameters.AddWithValue("@table_name", text);
			sqlCmd.Parameters.AddWithValue("@table_owner", value);
		}

		internal Table(string strName, DatabaseSchema db)
			: base(strName, db)
		{
		}
	}

	internal class View : Table
	{
		internal View(string strName, DatabaseSchema db)
			: base(strName, db)
		{
		}
	}

	private SqlSession m_sqlSession;

	private SqlConnectionStringBuilder m_dsn;

	private EquatableDictionary<string, Table> m_dictTables;

	private EquatableDictionary<string, View> m_dictViews;

	private EquatableDictionary<string, string> m_dictSProcs;

	private string m_sqlstrSProcs = "SELECT S.name, O.name FROM sys.objects AS O INNER JOIN sys.schemas AS S ON O.schema_id = S.schema_id WHERE O.type = 'P'";

	public string SqlSchema { get; set; }

	internal SqlSession SqlSession
	{
		get
		{
			if (m_sqlSession == null)
			{
				m_sqlSession = SqlSession.GetSession(m_dsn.ToString());
			}
			return m_sqlSession;
		}
	}

	[Property]
	internal EquatableDictionary<string, Table> Tables
	{
		get
		{
			if (m_dictTables == null)
			{
				m_dictTables = new EquatableDictionary<string, Table>(this);
				SqlCommand sqlCommand = new SqlCommand("sp_tables");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@table_type", SqlDbType.NVarChar, 128);
				sqlParameter.Value = "'TABLE'";
				using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
				while (sqlDataReader.Read())
				{
					string text = null;
					string text2 = sqlDataReader.GetString(1);
					if (!SkipSchema(text2) && !sqlDataReader.IsDBNull(2))
					{
						text = sqlDataReader.GetString(2);
						if (!SkipTable(text))
						{
							text = $"{text2}.{text}";
							m_dictTables.Add(text, new Table(text, this));
						}
					}
				}
			}
			return m_dictTables;
		}
	}

	[Property]
	internal EquatableDictionary<string, View> Views
	{
		get
		{
			if (m_dictViews == null)
			{
				m_dictViews = new EquatableDictionary<string, View>(this);
				SqlCommand sqlCommand = new SqlCommand("sp_tables");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@table_type", SqlDbType.NVarChar, 128);
				sqlParameter.Value = "'VIEW'";
				using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
				while (sqlDataReader.Read())
				{
					string text = null;
					string text2 = sqlDataReader.GetString(1);
					if (!SkipSchema(text2) && !sqlDataReader.IsDBNull(2))
					{
						text = $"{text2}.{sqlDataReader.GetString(2)}";
						m_dictViews.Add(text, new View(text, this));
					}
				}
			}
			return m_dictViews;
		}
	}

	[Property]
	internal EquatableDictionary<string, string> SProcs
	{
		get
		{
			if (m_dictSProcs == null)
			{
				m_dictSProcs = new EquatableDictionary<string, string>(this);
				using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(new SqlCommand(m_sqlstrSProcs));
				while (sqlDataReader.Read())
				{
					string text = sqlDataReader.GetString(0);
					if (!SkipSchema(text) && !sqlDataReader.IsDBNull(1))
					{
						string text2 = sqlDataReader.GetString(1);
						if (!SkipSProc(text2))
						{
							text2 = $"{text}.{text2}";
							m_dictSProcs.Add(text2, text2);
						}
					}
				}
			}
			return m_dictSProcs;
		}
	}

	private bool SkipSchema(string strSchema)
	{
		if (string.Compare(strSchema, "sys", ignoreCase: true) == 0)
		{
			return true;
		}
		if (!string.IsNullOrEmpty(SqlSchema) && string.Compare(SqlSchema, strSchema, ignoreCase: true) != 0)
		{
			return true;
		}
		return false;
	}

	private bool SkipTable(string name)
	{
		if (name == "dtproperties")
		{
			return true;
		}
		return false;
	}

	private bool SkipSProc(string name)
	{
		if (name.StartsWith("dt_"))
		{
			return true;
		}
		return false;
	}

	public DatabaseSchema(SqlConnectionStringBuilder dsn)
		: base(dsn.InitialCatalog)
	{
		m_dsn = dsn;
	}
}
