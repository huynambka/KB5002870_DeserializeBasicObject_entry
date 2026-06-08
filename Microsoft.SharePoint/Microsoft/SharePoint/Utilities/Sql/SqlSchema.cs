using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x020008F9 RID: 2297
	[Serializable]
	public abstract class SqlSchema
	{
		// Token: 0x17001AAE RID: 6830
		// (get) Token: 0x06005F1A RID: 24346 RVA: 0x002D4480 File Offset: 0x002D2680
		internal virtual bool SynchronizeCopy
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06005F1B RID: 24347 RVA: 0x002D4484 File Offset: 0x002D2684
		internal object Copy()
		{
			object obj2;
			try
			{
				if (this.SynchronizeCopy)
				{
					Monitor.Enter(this.m_copySyncObject);
				}
				using (MemoryStream memoryStream = new MemoryStream())
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					binaryFormatter.Serialize(memoryStream, this);
					memoryStream.Position = 0L;
					object obj = binaryFormatter.Deserialize(memoryStream);
					obj2 = obj;
				}
			}
			finally
			{
				if (this.SynchronizeCopy)
				{
					Monitor.Exit(this.m_copySyncObject);
				}
			}
			return obj2;
		}

		// Token: 0x06005F1C RID: 24348 RVA: 0x002D4508 File Offset: 0x002D2708
		internal bool IsEqualSqlSchema(SqlSchema other)
		{
			if (other == null)
			{
				return false;
			}
			bool flag;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				binaryFormatter.Serialize(memoryStream, this);
				byte[] array = memoryStream.ToArray();
				using (MemoryStream memoryStream2 = new MemoryStream())
				{
					BinaryFormatter binaryFormatter2 = new BinaryFormatter();
					binaryFormatter2.Serialize(memoryStream2, other);
					byte[] array2 = memoryStream2.ToArray();
					flag = array.SequenceEqual<byte>(array2);
				}
			}
			return flag;
		}

		// Token: 0x06005F1D RID: 24349
		public abstract bool SupportsCopyType(SqlPartitionType copyType, string tableName);

		// Token: 0x17001AAF RID: 6831
		// (get) Token: 0x06005F1E RID: 24350 RVA: 0x002D4594 File Offset: 0x002D2794
		internal bool AreForeignKeysEnforced
		{
			get
			{
				return this.m_foreignKeysEnforced;
			}
		}

		// Token: 0x17001AB0 RID: 6832
		// (get) Token: 0x06005F1F RID: 24351 RVA: 0x002D459C File Offset: 0x002D279C
		internal Dictionary<string, Table> Tables
		{
			get
			{
				return this.m_tables;
			}
		}

		// Token: 0x17001AB1 RID: 6833
		// (get) Token: 0x06005F20 RID: 24352 RVA: 0x002D45A4 File Offset: 0x002D27A4
		internal Dictionary<string, Role> Roles
		{
			get
			{
				return this.m_roles;
			}
		}

		// Token: 0x17001AB2 RID: 6834
		// (get) Token: 0x06005F21 RID: 24353 RVA: 0x002D45AC File Offset: 0x002D27AC
		internal Dictionary<string, Index> Indicies
		{
			get
			{
				return this.m_indicies;
			}
		}

		// Token: 0x17001AB3 RID: 6835
		// (get) Token: 0x06005F22 RID: 24354 RVA: 0x002D45B4 File Offset: 0x002D27B4
		internal Dictionary<string, StoredProcedure> StoredProcedures
		{
			get
			{
				return this.m_storedprocedures;
			}
		}

		// Token: 0x17001AB4 RID: 6836
		// (get) Token: 0x06005F23 RID: 24355 RVA: 0x002D45BC File Offset: 0x002D27BC
		internal Dictionary<string, CustomType> CustomTypes
		{
			get
			{
				return this.m_types;
			}
		}

		// Token: 0x17001AB5 RID: 6837
		// (get) Token: 0x06005F24 RID: 24356 RVA: 0x002D45C4 File Offset: 0x002D27C4
		internal Dictionary<string, TableValuedParameter> TVPs
		{
			get
			{
				return this.m_tvps;
			}
		}

		// Token: 0x17001AB6 RID: 6838
		// (get) Token: 0x06005F25 RID: 24357 RVA: 0x002D45CC File Offset: 0x002D27CC
		internal string SchemaName
		{
			get
			{
				return this.m_schemaName;
			}
		}

		// Token: 0x17001AB7 RID: 6839
		// (get) Token: 0x06005F26 RID: 24358 RVA: 0x002D45D4 File Offset: 0x002D27D4
		internal string SourceSchemaName
		{
			get
			{
				return this.m_sourceSchemaName;
			}
		}

		// Token: 0x17001AB8 RID: 6840
		// (get) Token: 0x06005F27 RID: 24359 RVA: 0x002D45DC File Offset: 0x002D27DC
		internal string UniqueSchemaName
		{
			get
			{
				return base.GetType().FullName + "." + this.SchemaName.ToLowerInvariant();
			}
		}

		// Token: 0x06005F28 RID: 24360 RVA: 0x002D45FE File Offset: 0x002D27FE
		protected SqlSchema(string schemaName, bool foreignKeysEnforced)
			: this(new SqlDbType?(SqlDbType.UniqueIdentifier), schemaName, schemaName, foreignKeysEnforced)
		{
			if (schemaName == null)
			{
				throw new ArgumentNullException("schemaName");
			}
		}

		// Token: 0x06005F29 RID: 24361 RVA: 0x002D461E File Offset: 0x002D281E
		protected SqlSchema(string schemaName, string sourceSchemaName, bool foreignKeysEnforced)
			: this(new SqlDbType?(SqlDbType.UniqueIdentifier), schemaName, sourceSchemaName, foreignKeysEnforced)
		{
			if (schemaName == null)
			{
				throw new ArgumentNullException("schemaName");
			}
			if (sourceSchemaName == null)
			{
				throw new ArgumentNullException("sourceSchemaName");
			}
		}

		// Token: 0x06005F2A RID: 24362 RVA: 0x002D464C File Offset: 0x002D284C
		internal SqlSchema(SqlDbType? partitionColType)
			: this(partitionColType, "dbo", "dbo", false)
		{
			this.m_partColType = partitionColType;
		}

		// Token: 0x06005F2B RID: 24363 RVA: 0x002D4667 File Offset: 0x002D2867
		internal SqlSchema(SqlDbType? partitionColType, string schemaName, bool foreignKeysEnforced)
			: this(partitionColType, schemaName, schemaName, foreignKeysEnforced)
		{
		}

		// Token: 0x06005F2C RID: 24364 RVA: 0x002D4674 File Offset: 0x002D2874
		internal SqlSchema(SqlDbType? partitionColType, string schemaName, string sourceSchemaName, bool foreignKeysEnforced)
		{
			this.m_partColType = partitionColType;
			this.m_schemaName = schemaName;
			this.m_sourceSchemaName = sourceSchemaName;
			this.m_foreignKeysEnforced = foreignKeysEnforced;
		}

		// Token: 0x17001AB9 RID: 6841
		// (get) Token: 0x06005F2D RID: 24365 RVA: 0x002D4745 File Offset: 0x002D2945
		internal SqlDbType? PartitionColumnType
		{
			get
			{
				return this.m_partColType;
			}
		}

		// Token: 0x06005F2E RID: 24366 RVA: 0x002D474D File Offset: 0x002D294D
		internal virtual void GenerateSchemaForClean(TextWriter tw)
		{
			this.GenerateServerOptions(tw);
			this.GenerateDatabaseOptions(tw);
		}

		// Token: 0x06005F2F RID: 24367 RVA: 0x002D475D File Offset: 0x002D295D
		internal virtual void GenerateSchemaForUpgrade(TextWriter tw)
		{
			this.GenerateServerOptions(tw);
			this.GenerateDatabaseOptions(tw);
		}

		// Token: 0x17001ABA RID: 6842
		// (get) Token: 0x06005F30 RID: 24368 RVA: 0x002D476D File Offset: 0x002D296D
		internal IEnumerable<ForeignKeyConstraint> ForeignKeys
		{
			get
			{
				return new List<ForeignKeyConstraint>(this.m_ForeignKeyConstraints.Values);
			}
		}

		// Token: 0x06005F31 RID: 24369 RVA: 0x002D4780 File Offset: 0x002D2980
		internal static bool ColumnInCollection(Column c, IEnumerable<Column> cols)
		{
			foreach (Column column in cols)
			{
				if (c.Name == column.Name)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06005F32 RID: 24370 RVA: 0x002D47DC File Offset: 0x002D29DC
		internal IEnumerable<Column> GetSelfReferentialColumnsForTable(Table table)
		{
			IEnumerable<Column> primaryKeyColumns = table.GetPrimaryKeyColumns();
			List<Column> list = new List<Column>();
			foreach (ForeignKeyConstraint foreignKeyConstraint in this.m_ForeignKeyConstraints.Values)
			{
				if (foreignKeyConstraint.LeftTableName == foreignKeyConstraint.RightTableName && foreignKeyConstraint.LeftTableName == table.Name)
				{
					IEnumerable<Column> leftCols = foreignKeyConstraint.LeftCols;
					foreach (Column column in leftCols)
					{
						if (!SqlSchema.ColumnInCollection(column, primaryKeyColumns))
						{
							bool flag = false;
							foreach (Column column2 in list)
							{
								if (column.Name == column2.Name)
								{
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								list.Add(column);
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06005F33 RID: 24371 RVA: 0x002D4918 File Offset: 0x002D2B18
		internal static void ValidateSqlDbType(SqlDbType type, int size, byte precision, byte scale)
		{
			if (type == SqlDbType.Decimal)
			{
				if (precision == 0)
				{
					throw new InvalidOperationException("Bad precision value specified for decimal type, cannot be 0.");
				}
				if (scale > precision)
				{
					throw new InvalidOperationException("Bad scale value specified for decimal type, cannot be bigger than precision.");
				}
			}
			else
			{
				SqlSchema.ValidateSqlDbType(type, size);
			}
		}

		// Token: 0x06005F34 RID: 24372 RVA: 0x002D4950 File Offset: 0x002D2B50
		internal static void ValidateSqlDbType(SqlDbType type, int size)
		{
			switch (type)
			{
			case SqlDbType.Binary:
			case SqlDbType.Char:
				break;
			case SqlDbType.Bit:
				return;
			default:
				switch (type)
				{
				case SqlDbType.Image:
				case SqlDbType.NText:
					break;
				case SqlDbType.Int:
				case SqlDbType.Money:
					return;
				case SqlDbType.NChar:
				case SqlDbType.NVarChar:
					if (size < -1 || size > 4000 || size == 0)
					{
						throw new InvalidOperationException("Bad size specified for type");
					}
					return;
				default:
					switch (type)
					{
					case SqlDbType.Text:
						break;
					case SqlDbType.Timestamp:
					case SqlDbType.TinyInt:
						return;
					case SqlDbType.VarBinary:
					case SqlDbType.VarChar:
						goto IL_006E;
					default:
						return;
					}
					break;
				}
				throw new InvalidOperationException("Do not use obsoleted types");
			}
			IL_006E:
			if (size < -1 || size > 8000 || size == 0)
			{
				throw new InvalidOperationException("Bad size specified for type");
			}
		}

		// Token: 0x06005F35 RID: 24373 RVA: 0x002D49F0 File Offset: 0x002D2BF0
		internal void StringToSqlDbType(string type, out string typeName, out SqlDbType dbType, out int size)
		{
			if (this.CustomTypes.ContainsKey(type))
			{
				CustomType customType = this.CustomTypes[type];
				typeName = customType.Name;
				dbType = customType.Type;
				size = customType.Size;
				return;
			}
			if (this.TVPs.ContainsKey(type))
			{
				TableValuedParameter tableValuedParameter = this.TVPs[type];
				typeName = tableValuedParameter.Name;
				dbType = SqlDbType.Structured;
				size = 0;
				return;
			}
			type = type.ToLowerInvariant();
			string text = type;
			size = 0;
			dbType = SqlDbType.Udt;
			int num = type.IndexOf('(');
			int num2 = type.IndexOf(')');
			if (num > 0 && num2 > 0 && num < num2)
			{
				string text2 = type.Substring(num + 1, num2 - num - 1);
				if (text2.Equals("max", StringComparison.OrdinalIgnoreCase))
				{
					size = -1;
				}
				else
				{
					size = int.Parse(text2, NumberFormatInfo.InvariantInfo);
				}
			}
			if (num > 0)
			{
				type = type.Substring(0, num);
			}
			string text3;
			if ((text3 = type) != null)
			{
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6005e20-1 == null)
				{
					<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6005e20-1 = new Dictionary<string, int>(22)
					{
						{ "timestamp", 0 },
						{ "uniqueidentifier", 1 },
						{ "bigint", 2 },
						{ "bit", 3 },
						{ "datetime", 4 },
						{ "float", 5 },
						{ "int", 6 },
						{ "nchar", 7 },
						{ "nvarchar", 8 },
						{ "smallint", 9 },
						{ "sql_variant", 10 },
						{ "tinyint", 11 },
						{ "variant", 12 },
						{ "binary", 13 },
						{ "varbinary", 14 },
						{ "char", 15 },
						{ "varchar", 16 },
						{ "rowversion", 17 },
						{ "xml", 18 },
						{ "cursor", 19 },
						{ "sysname", 20 },
						{ "smalldatetime", 21 }
					};
				}
				int num3;
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6005e20-1.TryGetValue(text3, out num3))
				{
					switch (num3)
					{
					case 0:
						dbType = SqlDbType.Binary;
						break;
					case 1:
						dbType = SqlDbType.UniqueIdentifier;
						break;
					case 2:
						dbType = SqlDbType.BigInt;
						break;
					case 3:
						dbType = SqlDbType.Bit;
						break;
					case 4:
						dbType = SqlDbType.DateTime;
						break;
					case 5:
						dbType = SqlDbType.Float;
						break;
					case 6:
						dbType = SqlDbType.Int;
						break;
					case 7:
						dbType = SqlDbType.NChar;
						if (size > 4000 || size < -1 || size == 0)
						{
							throw new InvalidOperationException("Cannot parse " + text + " to nchar");
						}
						break;
					case 8:
						dbType = SqlDbType.NVarChar;
						if (size > 4000 || size < -1 || size == 0)
						{
							throw new InvalidOperationException("Cannot parse " + text + " to nvarchar");
						}
						break;
					case 9:
						dbType = SqlDbType.SmallInt;
						break;
					case 10:
						dbType = SqlDbType.Variant;
						break;
					case 11:
						dbType = SqlDbType.TinyInt;
						break;
					case 12:
						dbType = SqlDbType.Variant;
						break;
					case 13:
						dbType = SqlDbType.Binary;
						if (size > 8000 || size < -1 || size == 0)
						{
							throw new InvalidOperationException("Cannot parse " + text + " to binary");
						}
						break;
					case 14:
						dbType = SqlDbType.VarBinary;
						if (size > 8000 || size < -1 || size == 0)
						{
							throw new InvalidOperationException("Cannot parse " + text + " to varbinary");
						}
						break;
					case 15:
						dbType = SqlDbType.Char;
						if (size > 8000 || size < -1 || size == 0)
						{
							throw new InvalidOperationException("Cannot parse " + text + " to varchar");
						}
						break;
					case 16:
						dbType = SqlDbType.VarChar;
						if (size > 8000 || size < -1 || size == 0)
						{
							throw new InvalidOperationException("Cannot parse " + text + " to varchar");
						}
						break;
					case 17:
						dbType = SqlDbType.BigInt;
						size = 8;
						break;
					case 18:
						dbType = SqlDbType.Xml;
						break;
					case 19:
						dbType = SqlDbType.VarBinary;
						break;
					case 20:
						dbType = SqlDbType.NVarChar;
						size = 128;
						break;
					case 21:
						dbType = SqlDbType.DateTime;
						break;
					default:
						goto IL_0434;
					}
					typeName = Enum.GetName(typeof(SqlDbType), dbType);
					return;
				}
			}
			IL_0434:
			throw new ArgumentException("Sql type " + text + " cannot be converted to SqlDbType");
		}

		// Token: 0x06005F36 RID: 24374 RVA: 0x002D4E60 File Offset: 0x002D3060
		internal static SqlDbType SystemTypeToSqlDbType(Type sysType)
		{
			if (sysType == typeof(byte[]))
			{
				return SqlDbType.VarBinary;
			}
			if (sysType == typeof(bool))
			{
				return SqlDbType.Bit;
			}
			if (sysType == typeof(string))
			{
				return SqlDbType.NVarChar;
			}
			if (sysType == typeof(DateTime))
			{
				return SqlDbType.DateTime;
			}
			if (sysType == typeof(double))
			{
				return SqlDbType.Float;
			}
			if (sysType == typeof(long))
			{
				return SqlDbType.BigInt;
			}
			if (sysType == typeof(int))
			{
				return SqlDbType.Int;
			}
			if (sysType == typeof(short))
			{
				return SqlDbType.SmallInt;
			}
			if (sysType == typeof(byte))
			{
				return SqlDbType.TinyInt;
			}
			if (sysType == typeof(Guid))
			{
				return SqlDbType.UniqueIdentifier;
			}
			if (sysType == typeof(decimal))
			{
				return SqlDbType.Decimal;
			}
			throw new InvalidOperationException("SystemType " + sysType.Name + " cannot be converted to SqlDbType");
		}

		// Token: 0x06005F37 RID: 24375 RVA: 0x002D4F68 File Offset: 0x002D3168
		internal static Type SqlDbTypeToSystemType(SqlDbType sqlType)
		{
			switch (sqlType)
			{
			case SqlDbType.BigInt:
				return typeof(long);
			case SqlDbType.Binary:
			case SqlDbType.VarBinary:
				return typeof(byte[]);
			case SqlDbType.Bit:
				return typeof(bool);
			case SqlDbType.DateTime:
				return typeof(DateTime);
			case SqlDbType.Decimal:
				return typeof(decimal);
			case SqlDbType.Float:
				return typeof(double);
			case SqlDbType.Int:
				return typeof(int);
			case SqlDbType.NChar:
			case SqlDbType.NVarChar:
			case SqlDbType.VarChar:
				return typeof(string);
			case SqlDbType.UniqueIdentifier:
				return typeof(Guid);
			case SqlDbType.SmallInt:
				return typeof(short);
			case SqlDbType.TinyInt:
				return typeof(byte);
			case SqlDbType.Variant:
				return typeof(object);
			}
			throw new InvalidOperationException("SqlType " + sqlType.ToString() + " cannot be converted to system type");
		}

		// Token: 0x06005F38 RID: 24376 RVA: 0x002D5088 File Offset: 0x002D3288
		internal static string SqlDbTypeToString(SqlDbType type, int size, byte precision, byte scale)
		{
			string text;
			if (type == SqlDbType.Decimal)
			{
				text = type.ToString().ToLowerInvariant();
				string text2 = text;
				text = string.Concat(new string[]
				{
					text2,
					"(",
					precision.ToString(CultureInfo.InvariantCulture),
					",",
					scale.ToString(CultureInfo.InvariantCulture),
					")"
				});
			}
			else
			{
				text = SqlSchema.SqlDbTypeToString(type, size);
			}
			return text;
		}

		// Token: 0x06005F39 RID: 24377 RVA: 0x002D5104 File Offset: 0x002D3304
		internal static string SqlDbTypeToString(SqlDbType type, int size)
		{
			switch (type)
			{
			case SqlDbType.Binary:
			case SqlDbType.Char:
				break;
			case SqlDbType.Bit:
				goto IL_008C;
			default:
				switch (type)
				{
				case SqlDbType.NChar:
				case SqlDbType.NVarChar:
					break;
				case SqlDbType.NText:
					goto IL_008C;
				default:
					switch (type)
					{
					case SqlDbType.VarBinary:
					case SqlDbType.VarChar:
						break;
					case SqlDbType.Variant:
						return "sql_variant";
					default:
						goto IL_008C;
					}
					break;
				}
				break;
			}
			string text = type.ToString().ToLowerInvariant();
			if (size == -1)
			{
				return text + "(max)";
			}
			return text + "(" + size.ToString(CultureInfo.InvariantCulture) + ")";
			IL_008C:
			return type.ToString().ToLowerInvariant();
		}

		// Token: 0x06005F3A RID: 24378 RVA: 0x002D51B0 File Offset: 0x002D33B0
		internal static string ArrayToDelimitedString(IList<Restriction> array, string delimiter)
		{
			if (array.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(array.Count * 20);
			stringBuilder.Append(array[0].ParamName);
			for (int i = 1; i < array.Count; i++)
			{
				stringBuilder.Append(delimiter);
				stringBuilder.Append(array[i].ParamName);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06005F3B RID: 24379 RVA: 0x002D5220 File Offset: 0x002D3420
		internal static string ArrayToDelimitedString(IList<Column> array, string delimiter)
		{
			if (array.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(array.Count * 20);
			stringBuilder.Append(array[0].Name);
			for (int i = 1; i < array.Count; i++)
			{
				stringBuilder.Append(delimiter);
				stringBuilder.Append(array[i].Name);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06005F3C RID: 24380 RVA: 0x002D5290 File Offset: 0x002D3490
		internal static void ArrayToDelimitedString(Dictionary<string, string> ststrDict, string delimiter, out string keysStr, out string valsStr)
		{
			string text;
			valsStr = (text = "");
			keysStr = text;
			foreach (string text2 in ststrDict.Keys)
			{
				if (keysStr.Length != 0)
				{
					keysStr += delimiter;
					valsStr += delimiter;
				}
				keysStr += text2;
				valsStr += ststrDict[text2];
			}
		}

		// Token: 0x06005F3D RID: 24381 RVA: 0x002D5320 File Offset: 0x002D3520
		internal static string ArrayToDelimitedString(string[] array, string delimiter)
		{
			if (array.Length == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(array.Length * 20);
			stringBuilder.Append(array[0]);
			for (int i = 1; i < array.Length; i++)
			{
				stringBuilder.Append(delimiter);
				stringBuilder.Append(array[i]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06005F3E RID: 24382 RVA: 0x002D5374 File Offset: 0x002D3574
		internal virtual void ValidateSchema(bool strictTVFCheck, bool strictIndexNameCheck = true, bool strictBlobCheck = false)
		{
			if (strictBlobCheck)
			{
				foreach (Table table in this.Tables.Values)
				{
					bool flag = false;
					foreach (Column column in table.GetPhysicalColumns())
					{
						SqlDbType baseType = column.BaseType;
						if (baseType == SqlDbType.NVarChar)
						{
							goto IL_0060;
						}
						switch (baseType)
						{
						case SqlDbType.VarBinary:
						case SqlDbType.VarChar:
							goto IL_0060;
						}
						IL_006B:
						if (!flag)
						{
							continue;
						}
						break;
						IL_0060:
						if (column.Size == -1)
						{
							flag = true;
							goto IL_006B;
						}
						goto IL_006B;
					}
					if (flag)
					{
						bool flag2 = false;
						foreach (Index index in table.Indicies.Values)
						{
							if (Index.IsIndexTypeUnique(index.Type))
							{
								flag2 = true;
								break;
							}
							if (flag2)
							{
								break;
							}
						}
						if (!flag2)
						{
							throw new InvalidOperationException("Table " + table.Name + " has blob column but no unique index.");
						}
					}
				}
			}
			foreach (Table table2 in this.Tables.Values)
			{
				int num = 0;
				foreach (Column column2 in table2.GetPhysicalColumns())
				{
					if (column2 is SparseColumnSet)
					{
						num++;
					}
					if (num > 1)
					{
						throw new InvalidOperationException("Table " + table2.Name + " has more than one SparseColumnSet");
					}
				}
			}
			foreach (Table table3 in this.Tables.Values)
			{
				if (table3.LargeValuesOffRow == LargeValueTypesOffRowOption.NotApplicable)
				{
					using (IEnumerator<Column> enumerator7 = table3.GetLogicalColumns().GetEnumerator())
					{
						while (enumerator7.MoveNext())
						{
							Column column3 = enumerator7.Current;
							SqlDbType baseType2 = column3.BaseType;
							if (baseType2 != SqlDbType.NVarChar)
							{
								switch (baseType2)
								{
								case SqlDbType.VarBinary:
								case SqlDbType.VarChar:
									break;
								default:
									continue;
								}
							}
							if (column3.Size == -1)
							{
								throw new InvalidOperationException("BlobsOffRow setting not specified but table " + table3.Name + " has blob column " + column3.Name);
							}
						}
						continue;
					}
				}
				bool flag3 = false;
				foreach (Column column4 in table3.GetLogicalColumns())
				{
					if (flag3)
					{
						break;
					}
					SqlDbType baseType3 = column4.BaseType;
					if (baseType3 != SqlDbType.NVarChar)
					{
						switch (baseType3)
						{
						case SqlDbType.VarBinary:
						case SqlDbType.VarChar:
							break;
						default:
							continue;
						}
					}
					if (column4.Size == -1)
					{
						flag3 = true;
					}
				}
				if (!flag3)
				{
					throw new InvalidOperationException("BlobsOffRow is set but table " + table3.Name + " has no blob columns");
				}
			}
			foreach (Table table4 in this.Tables.Values)
			{
				if (table4.PartitionColumn != null)
				{
					if (table4.PartitionColumn.BaseType != this.m_partColType)
					{
						throw new InvalidOperationException(string.Concat(new object[]
						{
							"Table ",
							table4.Name,
							" does not have valid partition column.  baseType: ",
							table4.PartitionColumn.BaseType,
							" m_partColType: ",
							this.m_partColType
						}));
					}
					Column partitionColumn = table4.PartitionColumn;
					foreach (Index index2 in table4.Indicies.Values)
					{
						if (Index.IsIndexTypeClustered(index2.Type))
						{
							bool flag4 = false;
							foreach (Column column5 in index2.Columns)
							{
								if (string.Compare(column5.Name, partitionColumn.Name, StringComparison.OrdinalIgnoreCase) == 0)
								{
									flag4 = true;
									break;
								}
							}
							if (!flag4)
							{
								throw new InvalidOperationException("Index " + index2.Name + " does not contain partition column " + partitionColumn.Name);
							}
						}
						else if (Index.IsIndexTypeUnique(index2.Type))
						{
							bool flag5 = false;
							foreach (Column column6 in index2.Columns)
							{
								if (string.Compare(column6.Name, partitionColumn.Name, StringComparison.OrdinalIgnoreCase) == 0)
								{
									flag5 = true;
									break;
								}
							}
							if (!flag5)
							{
								throw new InvalidOperationException("Index " + index2.Name + " does not contain partition column " + partitionColumn.Name);
							}
						}
					}
				}
			}
			foreach (Table table5 in this.Tables.Values)
			{
				if (Table.NeedsPartitionColumn(table5.BackupSetting) && table5.PartitionColumn == null)
				{
					throw new InvalidOperationException("Table " + table5.Name + " cannot backup/restore/delete without a partition column");
				}
			}
			foreach (Table table6 in this.Tables.Values)
			{
				if (Table.NeedsPartitionColumn(table6.BackupSetting))
				{
					if (table6.HasIdentity())
					{
						if ((table6.BackupSetting & PartitionOptions.PreserveIdentity) == PartitionOptions.None && (table6.BackupSetting & PartitionOptions.ReassignIdentity) == PartitionOptions.None)
						{
							throw new InvalidOperationException("Table " + table6.Name + " should specify if Backup/Restore/Delete should be w/wo IDENTITY");
						}
						if ((table6.BackupSetting & PartitionOptions.PreserveIdentity) == PartitionOptions.None)
						{
							continue;
						}
						using (Dictionary<string, Index>.ValueCollection.Enumerator enumerator3 = table6.Indicies.Values.GetEnumerator())
						{
							while (enumerator3.MoveNext())
							{
								Index index3 = enumerator3.Current;
								if (index3.Columns.Count == 1 && index3.Columns[0] is IdentityColumn && Index.IsIndexTypeUnique(index3.Type))
								{
									throw new InvalidOperationException(string.Concat(new string[] { "Table ", table6.Name, " wants to preserve IDENTITY value but has unique index ", index3.Name, " on IDENTITY." }));
								}
							}
							continue;
						}
					}
					if ((table6.BackupSetting & PartitionOptions.PreserveIdentity) != PartitionOptions.None || (table6.BackupSetting & PartitionOptions.ReassignIdentity) != PartitionOptions.None)
					{
						throw new InvalidOperationException("Table " + table6.Name + " should not specify Backup/Restore/Delete setting for IDENTITY.");
					}
				}
			}
			foreach (Table table7 in this.Tables.Values)
			{
				int num2 = 0;
				int num3 = 0;
				foreach (Index index4 in table7.Indicies.Values)
				{
					if (Index.IsIndexTypeClustered(index4.Type))
					{
						num2++;
					}
					if (Index.IsIndexTypePK(index4.Type))
					{
						num3++;
					}
				}
				if (num2 > 1)
				{
					throw new InvalidOperationException("Table " + table7.Name + " has more than one clustered index");
				}
				if (num2 != 1)
				{
					throw new InvalidOperationException("Table " + table7.Name + " does not have a clustered index");
				}
				if (num3 > 1)
				{
					throw new InvalidOperationException("Table " + table7.Name + " has more than one primary key");
				}
			}
			if (strictTVFCheck)
			{
				foreach (Table table8 in this.Tables.Values)
				{
					foreach (Index index5 in table8.Indicies.Values)
					{
						bool flag6 = false;
						foreach (TVF tvf in table8.TVFs.Values)
						{
							if (string.Compare(tvf.Index.Name, index5.Name, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(SqlSchema.ArrayToDelimitedString(tvf.Restrictions, ","), SqlSchema.ArrayToDelimitedString(index5.Columns, ","), StringComparison.OrdinalIgnoreCase) == 0)
							{
								flag6 = true;
								break;
							}
						}
						if (!flag6)
						{
							throw new InvalidOperationException("Index " + index5.Name + " does not have a TVF that uses all columns");
						}
					}
				}
			}
			foreach (Table table9 in this.Tables.Values)
			{
				foreach (Index index6 in table9.Indicies.Values)
				{
					foreach (Column column7 in index6.Columns)
					{
						if (column7.GetType() == typeof(ComputedColumn))
						{
							throw new InvalidOperationException("Index " + index6.Name + " uses computed column " + column7.Name);
						}
					}
				}
			}
			if (strictIndexNameCheck)
			{
				foreach (Table table10 in this.Tables.Values)
				{
					foreach (Index index7 in table10.Indicies.Values)
					{
						string text = SqlSchema.ArrayToDelimitedString(index7.Columns, ",");
						foreach (Index index8 in table10.Indicies.Values)
						{
							string text2 = SqlSchema.ArrayToDelimitedString(index8.Columns, ",") + ",";
							if (text.StartsWith(text2, StringComparison.OrdinalIgnoreCase) && (string.IsNullOrEmpty(index7.WhereClause) || string.IsNullOrEmpty(index8.WhereClause)))
							{
								throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Index {0} is a substring of {1}, Columns: [{2}], [{3}]", new object[] { index7.Name, index8.Name, text, text2 }));
							}
						}
					}
				}
			}
			foreach (Table table11 in this.Tables.Values)
			{
				foreach (Index index9 in table11.Indicies.Values)
				{
					if (index9.FillFactorSetting == FillFactor.Default && (index9.Columns[0] is IdentityColumn || index9.Columns[0].BaseType == SqlDbType.DateTime || index9.Columns[0].BaseType == SqlDbType.DateTime2))
					{
						throw new InvalidOperationException("Index " + index9.Name + " starts with IDENTITY or datetime column but does not a specific FillFactor set. Suggested use is FillFactor.FULL");
					}
				}
			}
			foreach (StoredProcedure storedProcedure in this.StoredProcedures.Values)
			{
				storedProcedure.Verify();
			}
		}

		// Token: 0x06005F3F RID: 24383 RVA: 0x002D62B4 File Offset: 0x002D44B4
		internal void CheckTVFUsage(string pthSqlFile)
		{
			List<string> list = new List<string>();
			foreach (Table table in this.Tables.Values)
			{
				foreach (TVF tvf in table.TVFs.Values)
				{
					foreach (string text in tvf.GetAllNames())
					{
						list.Add(text);
					}
				}
			}
			Regex regex = new Regex(TVF.s_TVFRegex, RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);
			using (TextReader textReader = File.OpenText(pthSqlFile))
			{
				string text2;
				while ((text2 = textReader.ReadLine()) != null)
				{
					MatchCollection matchCollection = regex.Matches(text2);
					for (int i = 0; i < matchCollection.Count; i++)
					{
						string text3 = matchCollection[i].Value.Trim();
						bool flag = false;
						bool flag2 = false;
						foreach (string text4 in list)
						{
							if (string.Compare(text3, text4, StringComparison.OrdinalIgnoreCase) == 0)
							{
								flag = true;
								break;
							}
							if (text3.Contains("Chinese_Simplified_Pinyin_160"))
							{
								flag2 = true;
							}
						}
						if (!flag && !flag2)
						{
							throw new InvalidOperationException(string.Concat(new string[] { "TVFs : ERROR ", text3, " referenced in file ", pthSqlFile, " is not defined." }));
						}
					}
				}
			}
		}

		// Token: 0x06005F40 RID: 24384 RVA: 0x002D64B8 File Offset: 0x002D46B8
		internal void GenerateConstraintScript(TextWriter tw)
		{
			tw.WriteLine("DECLARE @rowc int");
			foreach (Table table in this.Tables.Values)
			{
				foreach (Index index in table.Indicies.Values)
				{
					if (Index.IsIndexTypeUnique(index.Type))
					{
						string text = SqlSchema.ArrayToDelimitedString(index.Columns, ",");
						tw.WriteLine("\r\nSELECT @rowc=COUNT(1) FROM {0} GROUP BY {1} HAVING COUNT(1) > 1\r\nIF @rowc <> 0 SELECT 'UNIQUE CONSTRAINT {2} FAILED'", index.Table.Name, text, index.Name);
						tw.WriteLine();
					}
				}
			}
			for (int i = 0; i < this.m_chkconstraint.Count; i++)
			{
				CheckConstraint checkConstraint = this.m_chkconstraint[i];
				tw.WriteLine("\r\nSELECT @rowc=COUNT(1) FROM {0} WHERE {1}\r\nIF @rowc <> 0 SELECT 'CHECK CONSTRAINT {2} {3} FAILED'", new object[]
				{
					checkConstraint.Table.Name,
					checkConstraint.Condition,
					checkConstraint.Name,
					i
				});
				tw.WriteLine();
			}
			for (int j = 0; j < this.m_multicons.Count; j++)
			{
				ForeignKeyConstraint[] array = this.m_multicons[j];
				ForeignKeyConstraint foreignKeyConstraint = array[0];
				string text2 = "";
				for (int k = 0; k < array.Length; k++)
				{
					ForeignKeyConstraint foreignKeyConstraint2 = array[k];
					if (text2.Length != 0)
					{
						text2 += " UNION ";
					}
					text2 += string.Format(CultureInfo.InvariantCulture, "SELECT 1 FROM {0} AS RIGHTTABLE{1} WHERE {2}", new object[]
					{
						foreignKeyConstraint2.RightTable.Name,
						k,
						foreignKeyConstraint2.GetRightPredAndLeftRightJoin("LEFTTABLE", "RIGHTTABLE" + k.ToString(CultureInfo.InvariantCulture))
					});
				}
				tw.WriteLine("\r\nSELECT @rowc=COUNT(1) FROM {0} AS LEFTTABLE WITH (NOLOCK) WHERE {1}\r\n    AND NOT EXISTS ({2})\r\nIF @rowc <> 0 SELECT 'MULTI FK CONSTRAINT {3} FAILED'", new object[]
				{
					foreignKeyConstraint.LeftTable.Name,
					foreignKeyConstraint.GetLeftPredicate("LEFTTABLE"),
					text2,
					"MULTI CONSTRAINT " + j
				});
				tw.WriteLine();
			}
			foreach (ForeignKeyConstraint foreignKeyConstraint3 in this.m_ForeignKeyConstraints.Values)
			{
				tw.WriteLine("\r\nSELECT @rowc=COUNT(1) FROM {0} AS LEFTTABLE WITH (NOLOCK) WHERE {1}\r\n    AND NOT EXISTS (SELECT * FROM {2} AS RIGHTTABLE WITH (NOLOCK) WHERE {3})\r\nIF @rowc <> 0 SELECT 'FK CONSTRAINT {4} FAILED'", new object[]
				{
					foreignKeyConstraint3.LeftTable.Name,
					foreignKeyConstraint3.GetLeftPredicate("LEFTTABLE"),
					foreignKeyConstraint3.RightTable.Name,
					foreignKeyConstraint3.GetRightPredAndLeftRightJoin("LEFTTABLE", "RIGHTTABLE"),
					foreignKeyConstraint3.Name
				});
				tw.WriteLine();
			}
		}

		// Token: 0x17001ABB RID: 6843
		// (get) Token: 0x06005F41 RID: 24385 RVA: 0x002D67E4 File Offset: 0x002D49E4
		internal virtual bool UseSchemaNameInTypeAndTvpDropScript
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06005F42 RID: 24386 RVA: 0x002D67E7 File Offset: 0x002D49E7
		internal virtual string GetDropTypeOrTVPScript(bool leadingSpaceForDrop)
		{
			if (!this.UseSchemaNameInTypeAndTvpDropScript)
			{
				return "\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.types WHERE name='{0}')\r\n{2}DROP TYPE [dbo].[{0}]\r\nGO";
			}
			return "\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.types as t WHERE SCHEMA_NAME(t.schema_id) = '{1}' AND t.name = '{0}')\r\nDROP TYPE [{1}].[{0}]\r\nGO";
		}

		// Token: 0x06005F43 RID: 24387 RVA: 0x002D67FC File Offset: 0x002D49FC
		internal virtual void GenerateTVP(TableValuedParameter tvp, TextWriter tw, SPDatabaseObjectPermissionManager permMgr, bool dropExisting = true)
		{
			if (dropExisting)
			{
				tw.WriteLine(this.GetDropTypeOrTVPScript(false), tvp.Name, this.SchemaName, "");
			}
			tvp.GenerateCreateScript(tw, this);
			if (permMgr != null)
			{
				string grantPermissionScript = permMgr.GetGrantPermissionScript(tvp.Name, DatabaseObjectType.UserDefinedType, this.SchemaName);
				tw.WriteLine(grantPermissionScript);
			}
			tw.WriteLine("\r\nGO");
		}

		// Token: 0x06005F44 RID: 24388 RVA: 0x002D685C File Offset: 0x002D4A5C
		internal virtual void GenerateCustomTypes(TextWriter tw, bool dropExisting)
		{
			foreach (CustomType customType in this.m_types.Values)
			{
				if (dropExisting)
				{
					tw.WriteLine(this.GetDropTypeOrTVPScript(true), customType.Name, this.SchemaName, "    ");
				}
				tw.WriteLine("\r\nCREATE TYPE [{2}].[{0}] FROM {1}\r\nGO", customType.Name, SqlSchema.SqlDbTypeToString(customType.Type, customType.Size), this.SchemaName);
			}
			foreach (TableValuedParameter tableValuedParameter in this.m_tvps.Values)
			{
				this.GenerateTVP(tableValuedParameter, tw, null, true);
			}
		}

		// Token: 0x06005F45 RID: 24389 RVA: 0x002D6940 File Offset: 0x002D4B40
		internal virtual void GenerateCustomSchema(TextWriter tw, bool dropExisting)
		{
			if (string.Equals(this.SchemaName, "dbo", StringComparison.InvariantCultureIgnoreCase))
			{
				return;
			}
			if (dropExisting)
			{
				tw.WriteLine("\r\nif exists(select * from sys.schemas where name = '{0}')\r\nbegin\r\n\tDROP SCHEMA {0}\r\nEND\r\nGO\r\n", this.SchemaName);
			}
			tw.WriteLine("\r\nif not exists(select * from sys.schemas where name = '{0}')\r\nbegin\r\n\texec('CREATE SCHEMA {0}')\r\nEND\r\nGO\r\n", this.SchemaName);
		}

		// Token: 0x06005F46 RID: 24390 RVA: 0x002D697B File Offset: 0x002D4B7B
		internal virtual void GenerateNewTable(Table t, TextWriter tw, SPDatabaseObjectPermissionManager permMgr, bool upgrade = false)
		{
			this.GenerateTable(t, tw, !upgrade, upgrade, permMgr);
			this.GenerateTableOption(t, tw, true);
			this.GenerateTableIndicies(t, tw, false, true);
			this.GenerateTableIndexOption(t, tw);
			this.GenerateTableTVF(t, tw, true, permMgr);
		}

		// Token: 0x06005F47 RID: 24391 RVA: 0x002D69B4 File Offset: 0x002D4BB4
		internal virtual void GenerateTable(Table t, TextWriter tw, bool dropExisting, bool createIfNotExists, SPDatabaseObjectPermissionManager permMgr)
		{
			StringBuilder stringBuilder = new StringBuilder(t.SchemaColumns.Count * 20);
			foreach (Column column in t.SchemaColumns.Values)
			{
				if (stringBuilder.Length != 0)
				{
					stringBuilder.Append(",\r\n    ");
				}
				else
				{
					stringBuilder.Append("\r\n    ");
				}
				stringBuilder.Append(column.ToString());
			}
			if (dropExisting)
			{
				tw.WriteLine("\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[{1}].[{0}]') AND TYPE_DESC=N'USER_TABLE')\r\nDROP TABLE [{1}].[{0}]\r\nGO", t.Name, this.SchemaName);
			}
			if (createIfNotExists)
			{
				tw.WriteLine("\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[{1}].[{0}]') AND TYPE_DESC=N'USER_TABLE')\r\nBEGIN", t.Name, this.SchemaName);
			}
			tw.WriteLine("\r\nCREATE TABLE [{2}].[{0}]\r\n(\r\n    {1}\r\n)", t.Name, stringBuilder, this.SchemaName);
			if (createIfNotExists)
			{
				tw.WriteLine("\r\nEND");
			}
			tw.WriteLine("GO");
			if (permMgr != null)
			{
				string grantPermissionScript = permMgr.GetGrantPermissionScript(t.Name, DatabaseObjectType.Table, this.SchemaName);
				tw.WriteLine(grantPermissionScript);
				tw.WriteLine("GO");
			}
		}

		// Token: 0x06005F48 RID: 24392 RVA: 0x002D6ADC File Offset: 0x002D4CDC
		internal virtual void GenerateTables(TextWriter tw, bool dropExisting, bool createIfNotExists)
		{
			tw.WriteLine("\r\n\r\n--------------------------------------------------\r\n--SqlSchema GenerateTables\r\n--------------------------------------------------\r\n");
			foreach (Table table in this.Tables.Values)
			{
				this.GenerateTable(table, tw, dropExisting, createIfNotExists, null);
			}
		}

		// Token: 0x06005F49 RID: 24393 RVA: 0x002D6B44 File Offset: 0x002D4D44
		internal virtual void GenerateTableOption(Table t, TextWriter tw, bool emitGo)
		{
			tw.WriteLine("\r\nALTER TABLE [{0}].[{1}] SET(LOCK_ESCALATION = {2})\r\n{3}", new object[]
			{
				this.SchemaName,
				t.Name,
				t.AllowLockEscalation ? "TABLE" : "DISABLE",
				emitGo ? "GO" : ""
			});
			if (t.LargeValuesOffRow != LargeValueTypesOffRowOption.NotApplicable)
			{
				tw.WriteLine("\r\nEXEC sp_tableoption N'[{0}].[{1}]','large value types out of row','{2}'\r\n{3}", new object[]
				{
					this.SchemaName,
					t.Name,
					(t.LargeValuesOffRow == LargeValueTypesOffRowOption.On) ? "ON" : "OFF",
					emitGo ? "GO" : ""
				});
			}
		}

		// Token: 0x06005F4A RID: 24394 RVA: 0x002D6BF8 File Offset: 0x002D4DF8
		internal virtual void GenerateTableOptions(TextWriter tw)
		{
			tw.WriteLine("\r\n\r\n--------------------------------------------------\r\n--SqlSchema GenerateTableOptions\r\n--------------------------------------------------\r\n");
			foreach (Table table in this.Tables.Values)
			{
				this.GenerateTableOption(table, tw, true);
			}
		}

		// Token: 0x06005F4B RID: 24395 RVA: 0x002D6C60 File Offset: 0x002D4E60
		internal void GenerateServerOptions(TextWriter tw)
		{
			tw.WriteLine("\r\n--DELETE_SQL_AZURE_START\r\nIF (SERVERPROPERTY('EngineEdition') != 5)\r\nBegin\r\nDeclare @nonAzureSupportedCommand nvarchar(max)\r\nSet @nonAzureSupportedCommand = 'IF (SELECT value FROM sys.configurations WHERE name = ''max degree of parallelism'') <> 1\r\nBEGIN\r\n    exec sp_configure ''show advanced options'', 1;\r\n    RECONFIGURE WITH OVERRIDE;\r\n    exec sp_configure ''max degree of parallelism'', 1;\r\n    RECONFIGURE WITH OVERRIDE;\r\nEND'\r\nexec (@nonAzureSupportedCommand)\r\nEnd\r\n--DELETE_SQL_AZURE_END\r\n");
		}

		// Token: 0x06005F4C RID: 24396 RVA: 0x002D6C6D File Offset: 0x002D4E6D
		internal virtual void GenerateDatabaseOptions(TextWriter tw)
		{
		}

		// Token: 0x06005F4D RID: 24397 RVA: 0x002D6C70 File Offset: 0x002D4E70
		internal virtual void GenerateConstraints(TextWriter tw, bool dropExisting, bool createIfNotExists)
		{
			foreach (CheckConstraint checkConstraint in this.m_chkconstraint)
			{
				if (dropExisting)
				{
					tw.WriteLine("\r\nIF EXISTS (SELECT * FROM sys.objects WHERE object_id = object_id(N'[{2}].[{0}]') AND OBJECTPROPERTY(object_id, N'IsConstraint') = 1)\r\n    ALTER TABLE [{2}].[{1}] DROP CONSTRAINT [{0}]\r\nGO", checkConstraint.Name, checkConstraint.Table.Name, this.SchemaName);
				}
				if (createIfNotExists)
				{
					tw.WriteLine("\r\nIF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = object_id(N'[{1}].[{0}]') AND OBJECTPROPERTY(object_id, N'IsConstraint') = 1)\r\nBEGIN", checkConstraint.Name, this.SchemaName);
				}
				tw.WriteLine("\r\nALTER TABLE [{3}].[{0}] ADD CONSTRAINT [{1}] CHECK\r\n    ( {2} )", new object[]
				{
					checkConstraint.Table.Name,
					checkConstraint.Name,
					checkConstraint.Condition,
					this.SchemaName
				});
				if (createIfNotExists)
				{
					tw.WriteLine("END");
				}
				tw.WriteLine("GO");
			}
			foreach (Table table in this.Tables.Values)
			{
				foreach (Index index in table.Indicies.Values)
				{
					UniqueConstraint uniqueConstraint = index as UniqueConstraint;
					if (uniqueConstraint != null)
					{
						if (dropExisting)
						{
							tw.WriteLine("\r\nIF EXISTS (SELECT * FROM sys.objects WHERE object_id = object_id(N'[{2}].[{0}]') AND OBJECTPROPERTY(object_id, N'IsConstraint') = 1)\r\n    ALTER TABLE [{2}].[{1}] DROP CONSTRAINT [{0}]\r\nGO", uniqueConstraint.Name, uniqueConstraint.Table.Name, this.SchemaName);
						}
						if (createIfNotExists)
						{
							tw.WriteLine("\r\nIF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = object_id(N'[{1}].[{0}]') AND OBJECTPROPERTY(object_id, N'IsConstraint') = 1)\r\nBEGIN", uniqueConstraint.Name, this.SchemaName);
						}
						tw.WriteLine("\r\nALTER TABLE [{5}].[{0}] ADD CONSTRAINT [{1}] UNIQUE {2}\r\n    ( {3} )\r\n    WITH (FILLFACTOR = {4}) --DELETE_SQL_AZURE", new object[]
						{
							uniqueConstraint.Table.Name,
							uniqueConstraint.Name,
							Index.IsIndexTypeClustered(uniqueConstraint.Type) ? "CLUSTERED" : "NONCLUSTERED",
							SqlSchema.ArrayToDelimitedString(uniqueConstraint.Columns, ","),
							index.FillFactorText,
							this.SchemaName
						});
						if (createIfNotExists)
						{
							tw.WriteLine("END");
						}
						tw.WriteLine("GO");
					}
				}
			}
			foreach (ForeignKeyConstraint foreignKeyConstraint in this.m_ForeignKeyConstraints.Values)
			{
				if (dropExisting)
				{
					tw.WriteLine("\r\nIF EXISTS (SELECT * FROM sys.objects WHERE object_id = object_id(N'[{2}].[{0}]') AND OBJECTPROPERTY(object_id, N'IsConstraint') = 1)\r\n    ALTER TABLE [{2}].[{1}] DROP CONSTRAINT [{0}]\r\nGO", foreignKeyConstraint.Name, foreignKeyConstraint.LeftTable.Name, this.SchemaName);
				}
				if (createIfNotExists)
				{
					tw.WriteLine("\r\nIF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = object_id(N'[{1}].[{0}]') AND OBJECTPROPERTY(object_id, N'IsConstraint') = 1)\r\nBEGIN", foreignKeyConstraint.Name, this.SchemaName);
				}
				tw.WriteLine("\r\nALTER TABLE [{6}].[{0}] ADD CONSTRAINT [{1}] FOREIGN KEY\r\n    ( {2} )\r\nREFERENCES [{6}].[{3}]\r\n    ( {4} )\r\n{5}", new object[]
				{
					foreignKeyConstraint.LeftTable.Name,
					foreignKeyConstraint.Name,
					SqlSchema.ArrayToDelimitedString(foreignKeyConstraint.LeftCols, ","),
					foreignKeyConstraint.RightTable.Name,
					SqlSchema.ArrayToDelimitedString(foreignKeyConstraint.RightCols, ","),
					ForeignKeyConstraint.GetFKOptionsAsString(foreignKeyConstraint.Options),
					this.SchemaName
				});
				if (createIfNotExists)
				{
					tw.WriteLine("END");
				}
				tw.WriteLine("GO");
			}
		}

		// Token: 0x06005F4E RID: 24398 RVA: 0x002D701C File Offset: 0x002D521C
		internal virtual void GenerateTableIndicies(Table t, TextWriter tw, bool dropExisting, bool createIfNotExists)
		{
			foreach (Index index in t.Indicies.Values)
			{
				if (!(index is UniqueConstraint))
				{
					string text = string.Empty;
					for (int i = 0; i < index.Columns.Count; i++)
					{
						if (text.Length != 0)
						{
							text += ", ";
						}
						text = text + "[" + index.Columns[i].Name + "]";
						if (index.SortColumnAsc != null && !index.SortColumnAsc[i])
						{
							text += " DESC";
						}
					}
					if (dropExisting)
					{
						throw new InvalidOperationException("TODO miteshp: nyi");
					}
					if (Index.IsIndexTypePK(index.Type))
					{
						if (createIfNotExists)
						{
							tw.WriteLine("\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[{1}].[{0}]'))\r\nBEGIN", index.Name, this.SchemaName);
						}
						tw.WriteLine("\r\n    ALTER TABLE [{4}].[{0}] ADD CONSTRAINT [{1}] PRIMARY KEY {2} ({3})", new object[]
						{
							t.Name,
							index.Name,
							Index.IsIndexTypeClustered(index.Type) ? "CLUSTERED" : "NONCLUSTERED",
							text,
							this.SchemaName
						});
					}
					else
					{
						if (createIfNotExists)
						{
							tw.WriteLine("\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[{2}].[{0}]') AND name = '{1}')\r\nBEGIN", t.Name, index.Name, this.SchemaName);
						}
						tw.WriteLine("\r\n    CREATE {2}{3} INDEX [{1}] ON [{7}].[{0}] ({4}) {5}{6}", new object[]
						{
							t.Name,
							index.Name,
							Index.IsIndexTypeUnique(index.Type) ? "UNIQUE " : "",
							Index.IsIndexTypeClustered(index.Type) ? "CLUSTERED" : "NONCLUSTERED",
							text,
							(index.IncludeColumns == null) ? "" : ("INCLUDE (" + SqlSchema.ArrayToDelimitedString(index.IncludeColumns, ",") + ")"),
							index.WhereClause,
							this.SchemaName
						});
					}
					if (createIfNotExists)
					{
						tw.WriteLine("\r\nEND");
					}
					tw.WriteLine("GO");
				}
			}
		}

		// Token: 0x06005F4F RID: 24399 RVA: 0x002D7278 File Offset: 0x002D5478
		internal virtual void GenerateIndicies(TextWriter tw, bool dropExisting, bool createIfNotExists)
		{
			foreach (Table table in this.Tables.Values)
			{
				this.GenerateTableIndicies(table, tw, dropExisting, createIfNotExists);
			}
		}

		// Token: 0x06005F50 RID: 24400 RVA: 0x002D72D4 File Offset: 0x002D54D4
		internal virtual void GenerateTableIndexOption(Table t, TextWriter tw)
		{
			foreach (Index index in t.Indicies.Values)
			{
				tw.WriteLine("\r\nIF (EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE fill_factor <> {0} AND name='{1}' AND object_id=object_id(N'[{3}].[{2}]'))\r\nOR EXISTS (SELECT TOP 1 1 FROM sys.stats WHERE no_recompute = 0 AND name='{1}' AND object_id=object_id(N'[{3}].[{2}]')))\r\nBEGIN\r\nALTER INDEX [{1}] ON [{3}].[{2}] REBUILD WITH (ONLINE=OFF,STATISTICS_NORECOMPUTE=ON\r\n    ,FILLFACTOR={0} --DELETE_SQL_AZURE\r\n    )\r\nEND\r\nGO", new object[] { index.FillFactorText, index.Name, t.Name, this.SchemaName });
			}
		}

		// Token: 0x06005F51 RID: 24401 RVA: 0x002D735C File Offset: 0x002D555C
		internal virtual void GenerateIndexOptions(TextWriter tw)
		{
			foreach (Table table in this.Tables.Values)
			{
				this.GenerateTableIndexOption(table, tw);
			}
		}

		// Token: 0x06005F52 RID: 24402 RVA: 0x002D73B8 File Offset: 0x002D55B8
		internal virtual void GenerateTableTVF(Table t, TextWriter tw, bool dropExisting, SPDatabaseObjectPermissionManager permMgr)
		{
			foreach (TVF tvf in t.TVFs.Values)
			{
				tvf.GenerateTVF(tw, true, dropExisting, permMgr, this.SchemaName);
			}
		}

		// Token: 0x06005F53 RID: 24403 RVA: 0x002D741C File Offset: 0x002D561C
		internal virtual void GenerateTVFs(TextWriter tw, bool dropExisting)
		{
			foreach (Table table in this.Tables.Values)
			{
				this.GenerateTableTVF(table, tw, dropExisting, null);
			}
		}

		// Token: 0x06005F54 RID: 24404 RVA: 0x002D7478 File Offset: 0x002D5678
		internal virtual void GenerateDropStoredProceduresWithTVP(TextWriter tw)
		{
			foreach (StoredProcedure storedProcedure in this.StoredProcedures.Values)
			{
				if (storedProcedure.HasTVPParameter)
				{
					storedProcedure.GenerateDropStoredProcedure(tw, this.SchemaName);
				}
			}
		}

		// Token: 0x06005F55 RID: 24405 RVA: 0x002D74E0 File Offset: 0x002D56E0
		internal virtual void GenerateStoredProcedures(TextWriter tw, bool dropExisting)
		{
			this.GenerateStoredProcedures(tw, dropExisting, dropExisting);
		}

		// Token: 0x06005F56 RID: 24406 RVA: 0x002D74EC File Offset: 0x002D56EC
		internal virtual void GenerateStoredProcedures(TextWriter tw, bool dropExistingWithTVP, bool dropExistingWithoutTVP)
		{
			foreach (StoredProcedure storedProcedure in this.StoredProcedures.Values)
			{
				storedProcedure.GenerateStoredProcedure(tw, dropExistingWithTVP, dropExistingWithoutTVP, this.SchemaName);
			}
		}

		// Token: 0x06005F57 RID: 24407 RVA: 0x002D754C File Offset: 0x002D574C
		internal virtual void GenerateRoles(TextWriter tw)
		{
			foreach (Role role in this.Roles.Values)
			{
				role.GenerateSql(tw);
			}
		}

		// Token: 0x06005F58 RID: 24408 RVA: 0x002D75A8 File Offset: 0x002D57A8
		internal UniqueConstraint AddUniqueConstraint(Table tbl, string[] uniqCols)
		{
			return this.AddUniqueConstraint("UNIQCONS_" + tbl.Name + "_" + SqlSchema.ArrayToDelimitedString(uniqCols, "_"), tbl, uniqCols);
		}

		// Token: 0x06005F59 RID: 24409 RVA: 0x002D75D2 File Offset: 0x002D57D2
		internal UniqueConstraint AddUniqueConstraint(string consName, Table tbl, params string[] uniqCols)
		{
			return this.AddUniqueConstraint(consName, tbl, false, uniqCols);
		}

		// Token: 0x06005F5A RID: 24410 RVA: 0x002D75DE File Offset: 0x002D57DE
		internal UniqueConstraint AddUniqueConstraint(string consName, Table tbl, bool clustered, params string[] uniqCols)
		{
			return this.AddUniqueConstraint(consName, tbl, clustered, FillFactor.Default, uniqCols);
		}

		// Token: 0x06005F5B RID: 24411 RVA: 0x002D75EC File Offset: 0x002D57EC
		internal UniqueConstraint AddUniqueConstraint(string consName, Table tbl, bool clustered, FillFactor fillFactor, params string[] uniqCols)
		{
			UniqueConstraint uniqueConstraint = new UniqueConstraint(consName, tbl, clustered, fillFactor, uniqCols);
			tbl.Indicies.Add(uniqueConstraint.Name, uniqueConstraint);
			return uniqueConstraint;
		}

		// Token: 0x06005F5C RID: 24412 RVA: 0x002D761C File Offset: 0x002D581C
		internal void AddMultiFKConstraint(params ForeignKeyConstraint[] cons)
		{
			string name = cons[0].LeftTable.Name;
			string text = SqlSchema.ArrayToDelimitedString(cons[0].LeftCols, ",");
			foreach (ForeignKeyConstraint foreignKeyConstraint in cons)
			{
				if (foreignKeyConstraint.LeftTable.Name != name || SqlSchema.ArrayToDelimitedString(foreignKeyConstraint.LeftCols, ",") != text)
				{
					throw new InvalidOperationException("Multi FK constraint must have the same left table for each constraint");
				}
			}
			this.m_multicons.Add(cons);
		}

		// Token: 0x06005F5D RID: 24413 RVA: 0x002D76A8 File Offset: 0x002D58A8
		internal void AddFKConstraint(string fkConsName, Table tblA, string[] tblACols, string tblBName, string[] tblBCols, ForeignKeyConstraint.FKOptions opts)
		{
			this.AddFKConstraint(fkConsName, tblA, tblACols, null, tblBName, tblBCols, null, opts);
		}

		// Token: 0x06005F5E RID: 24414 RVA: 0x002D76C6 File Offset: 0x002D58C6
		public void AddForeignKeyConstraint(ForeignKeyConstraint constraint)
		{
			if (constraint == null)
			{
				throw new ArgumentNullException("constraint");
			}
			this.m_ForeignKeyConstraints.Add(constraint.Name, constraint);
		}

		// Token: 0x06005F5F RID: 24415 RVA: 0x002D76E8 File Offset: 0x002D58E8
		internal void AddFKConstraint(Table tblA, string[] tblACols, string tblBName, string[] tblBCols)
		{
			this.AddFKConstraint(tblA, tblACols, null, tblBName, tblBCols, null);
		}

		// Token: 0x06005F60 RID: 24416 RVA: 0x002D76F8 File Offset: 0x002D58F8
		internal void AddFKConstraint(Table tblA, string[] tblACols, string[] tblAExps, string tblBName, string[] tblBCols, string[] tblBExps)
		{
			this.AddFKConstraint(string.Concat(new string[]
			{
				"FKCONS_",
				tblA.Name,
				"_",
				tblBName,
				"_",
				SqlSchema.ArrayToDelimitedString(tblACols, ",")
			}), tblA, tblACols, tblAExps, tblBName, tblBCols, tblBExps, ForeignKeyConstraint.FKOptions.None);
		}

		// Token: 0x06005F61 RID: 24417 RVA: 0x002D7758 File Offset: 0x002D5958
		internal void AddFKConstraint(string fkConsName, Table tblA, string[] tblACols, string[] tblAExps, string tblBName, string[] tblBCols, string[] tblBExps, ForeignKeyConstraint.FKOptions opts)
		{
			this.m_ForeignKeyConstraints.Add(fkConsName, new ForeignKeyConstraint(this, fkConsName, tblA, tblACols, tblAExps, tblBName, tblBCols, tblBExps, opts));
		}

		// Token: 0x06005F62 RID: 24418 RVA: 0x002D7784 File Offset: 0x002D5984
		internal void AddRangeConstraint(Table tbl, string colName, Type enumType)
		{
			if (enumType != null)
			{
				Array values = Enum.GetValues(enumType);
				string[] array = new string[values.Length];
				for (int i = 0; i < values.Length; i++)
				{
					if (Enum.GetUnderlyingType(enumType) == typeof(byte))
					{
						array[i] = ((byte)values.GetValue(i)).ToString(CultureInfo.InvariantCulture);
					}
					else
					{
						if (!(Enum.GetUnderlyingType(enumType) == typeof(int)))
						{
							throw new InvalidOperationException("Invalid data type in AddRangeConstraint");
						}
						array[i] = ((int)values.GetValue(i)).ToString(CultureInfo.InvariantCulture);
					}
				}
				this.AddRangeConstraint(tbl, colName, array);
			}
		}

		// Token: 0x06005F63 RID: 24419 RVA: 0x002D7843 File Offset: 0x002D5A43
		internal void AddRangeConstraint(Table tbl, string colName, string[] validValues)
		{
			this.m_chkconstraint.Add(new CheckSetConstraint(tbl, colName, validValues));
		}

		// Token: 0x06005F64 RID: 24420 RVA: 0x002D7858 File Offset: 0x002D5A58
		internal void AddRangeBoundedConstraint(string name, Table tbl, string colName, string lowerBound, string upperBound)
		{
			this.m_chkconstraint.Add(new CheckBoundedRangeConstraint(name, tbl, colName, lowerBound, upperBound));
		}

		// Token: 0x06005F65 RID: 24421 RVA: 0x002D7871 File Offset: 0x002D5A71
		internal void AddExactValueConstraint(string name, Table tbl, string colName, string value)
		{
			this.m_chkconstraint.Add(new CheckExactValueConstraint(name, tbl, colName, value));
		}

		// Token: 0x06005F66 RID: 24422 RVA: 0x002D7888 File Offset: 0x002D5A88
		internal void AddNotEqualConstraint(string name, Table tbl, string colName, string value)
		{
			this.m_chkconstraint.Add(new CheckNotEqualConstraint(name, tbl, colName, value));
		}

		// Token: 0x06005F67 RID: 24423 RVA: 0x002D789F File Offset: 0x002D5A9F
		internal void AddSizeConstraint(Table tblA, string[] tblAFKCols, string tblASizeCol, string tblBName, string[] tblBFKCols, string tblBDataCol)
		{
		}

		// Token: 0x06005F68 RID: 24424 RVA: 0x002D78A1 File Offset: 0x002D5AA1
		internal void AddTVF(string tableNamePrefix, string tvfNameSuffix, Index idx, params Restriction[] args)
		{
			this.AddTVF(tableNamePrefix, tvfNameSuffix, idx, TVF.LockHint.None, ColumnCollection.AllColumns, args);
		}

		// Token: 0x06005F69 RID: 24425 RVA: 0x002D78B4 File Offset: 0x002D5AB4
		internal virtual void AddTVF(string tvfName, Index idx, params Restriction[] args)
		{
			this.AddTVF(tvfName, idx, TVF.LockHint.None, ColumnCollection.AllColumns, args);
		}

		// Token: 0x06005F6A RID: 24426 RVA: 0x002D78C5 File Offset: 0x002D5AC5
		internal virtual void AddTVF(string tvfName, Index idx, TVF.LockHint lockHints, params Restriction[] args)
		{
			this.AddTVF(tvfName, idx, lockHints, ColumnCollection.AllColumns, args);
		}

		// Token: 0x06005F6B RID: 24427 RVA: 0x002D78D7 File Offset: 0x002D5AD7
		internal virtual void AddTVF(string tvfName, Index idx, ColumnCollection cols, params Restriction[] args)
		{
			this.AddTVF(tvfName, idx, TVF.LockHint.None, cols, args);
		}

		// Token: 0x06005F6C RID: 24428 RVA: 0x002D78E5 File Offset: 0x002D5AE5
		internal virtual void AddTVF(string tvfName, Index idx, TVF.LockHint lockHints, ColumnCollection cols, params Restriction[] args)
		{
			this.AddTVF(tvfName, idx, lockHints, ForceSeekOptions.IndexHint, cols, args);
		}

		// Token: 0x06005F6D RID: 24429 RVA: 0x002D78F8 File Offset: 0x002D5AF8
		internal void AddTVF(string tvfName, Index idx, TVF.LockHint lockHints, ForceSeekOptions fsOption, ColumnCollection cols, params Restriction[] args)
		{
			tvfName = tvfName.Substring(4);
			int num = tvfName.IndexOf('_');
			if (tvfName.StartsWith(idx.Table.Name, StringComparison.OrdinalIgnoreCase))
			{
				num = idx.Table.Name.Length;
			}
			string text = tvfName.Substring(0, num);
			string text2 = tvfName.Substring(num + 1, tvfName.Length - (num + 1));
			this.AddTVF(text, text2, idx, lockHints, fsOption, cols, args);
		}

		// Token: 0x06005F6E RID: 24430 RVA: 0x002D7969 File Offset: 0x002D5B69
		internal void AddTVF(string tableNamePrefix, string tvfNameSuffix, Index idx, TVF.LockHint lockhints, ColumnCollection cols, params Restriction[] args)
		{
			this.AddTVF(tableNamePrefix, tvfNameSuffix, idx, lockhints, ForceSeekOptions.IndexHint, cols, args);
		}

		// Token: 0x06005F6F RID: 24431 RVA: 0x002D797C File Offset: 0x002D5B7C
		internal void AddTVF(string tableNamePrefix, string tvfNameSuffix, Index idx, TVF.LockHint lockhints, ForceSeekOptions fsOption, ColumnCollection cols, params Restriction[] args)
		{
			idx.Table.TVFs.Add("TVF_" + tableNamePrefix + "_" + tvfNameSuffix, new TVF(this.SchemaName, tableNamePrefix, tvfNameSuffix, idx, null, false, lockhints, fsOption, cols, args));
		}

		// Token: 0x06005F70 RID: 24432 RVA: 0x002D79C4 File Offset: 0x002D5BC4
		internal void AddTVFWithColsFromTVF(string tvfName, string tvfFromName, Table tbl, ColumnCollection cols)
		{
			TVF tvf = tbl.TVFs[tvfFromName];
			Index index = tvf.Index;
			TVF.LockHint lockHints = tvf.LockHints;
			int count = tvf.Restrictions.Count;
			Restriction[] array = new Restriction[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = tvf.Restrictions[i];
			}
			this.AddTVF(tvfName, index, lockHints, cols, array);
		}

		// Token: 0x06005F71 RID: 24433 RVA: 0x002D7A2F File Offset: 0x002D5C2F
		internal void AddTVFWithUnionAllForLastParam(string tableNamePrefix, string tvfNameSuffix, Index idx, Index ciIndexForUnion, params Restriction[] args)
		{
			this.AddTVFWithUnionAllForLastParam(tableNamePrefix, tvfNameSuffix, idx, ciIndexForUnion, TVF.LockHint.None, args);
		}

		// Token: 0x06005F72 RID: 24434 RVA: 0x002D7A40 File Offset: 0x002D5C40
		internal void AddTVFWithUnionAllForLastParam(string tableNamePrefix, string tvfNameSuffix, Index idx, Index ciIndexForUnion, TVF.LockHint lockhints, params Restriction[] args)
		{
			idx.Table.TVFs.Add("TVF_" + tableNamePrefix + "_" + tvfNameSuffix, new TVF(tableNamePrefix, tvfNameSuffix, idx, ciIndexForUnion, lockhints, ColumnCollection.AllColumns, args));
		}

		// Token: 0x06005F73 RID: 24435 RVA: 0x002D7A84 File Offset: 0x002D5C84
		internal void AddPagedTVF(string tvfName, Index idx, TVF.LockHint lockhints, Restriction[] restrictions)
		{
			string text = tvfName.Substring(4);
			int num = text.IndexOf('_');
			if (text.StartsWith(idx.Table.Name, StringComparison.OrdinalIgnoreCase))
			{
				num = idx.Table.Name.Length;
			}
			string text2 = text.Substring(0, num);
			string text3 = text.Substring(num + 1, text.Length - (num + 1));
			idx.Table.TVFs.Add(tvfName, new TVF(text2, text3, idx, null, true, lockhints, ColumnCollection.AllColumns, restrictions));
		}

		// Token: 0x06005F74 RID: 24436 RVA: 0x002D7B08 File Offset: 0x002D5D08
		internal StoredProcedure AddStoredProcedure(string name, string body, params StoredProcedureParameter[] args)
		{
			StoredProcedure storedProcedure = new StoredProcedure(name, body, args);
			this.m_storedprocedures.Add(name, storedProcedure);
			return storedProcedure;
		}

		// Token: 0x06005F75 RID: 24437 RVA: 0x002D7B2C File Offset: 0x002D5D2C
		internal TableValuedParameter AddTableValuedType(string typeName, params Column[] columns)
		{
			TableValuedParameter tableValuedParameter = new TableValuedParameter(typeName, columns);
			this.m_tvps.Add(typeName, tableValuedParameter);
			return tableValuedParameter;
		}

		// Token: 0x06005F76 RID: 24438 RVA: 0x002D7B4F File Offset: 0x002D5D4F
		internal CustomType AddCustomType(string typeName, SqlDbType type)
		{
			return this.AddCustomType(typeName, type, 0);
		}

		// Token: 0x06005F77 RID: 24439 RVA: 0x002D7B5C File Offset: 0x002D5D5C
		internal CustomType AddCustomType(string typeName, SqlDbType type, int size)
		{
			CustomType customType = new CustomType(typeName, type, size);
			this.m_types.Add(customType.Name, customType);
			return customType;
		}

		// Token: 0x06005F78 RID: 24440 RVA: 0x002D7B85 File Offset: 0x002D5D85
		internal Table AddTable(string name, PartitionOptions partOptions, LargeValueTypesOffRowOption blobValues, string partitionKeyCol, params Column[] columns)
		{
			return this.AddTable(name, partOptions, blobValues, false, partitionKeyCol, columns);
		}

		// Token: 0x06005F79 RID: 24441 RVA: 0x002D7B98 File Offset: 0x002D5D98
		internal Table AddTable(string name, PartitionOptions shouldBackupRestore, LargeValueTypesOffRowOption blobValues, bool allowLockEscalation, string partitionKeyCol, params Column[] columns)
		{
			Table table = new Table(name, shouldBackupRestore, blobValues, allowLockEscalation, partitionKeyCol, columns);
			this.Tables.Add(table.Name, table);
			foreach (Column column in columns)
			{
				if (column.DefaultConstraintName != null)
				{
					this.m_defaultconstraints.Add(column.DefaultConstraintName, column.DefaultConstraintName);
				}
			}
			return table;
		}

		// Token: 0x06005F7A RID: 24442 RVA: 0x002D7BFB File Offset: 0x002D5DFB
		public void AddTable(Table table)
		{
			if (table == null)
			{
				throw new ArgumentNullException("table");
			}
			this.Tables.Add(table.Name, table);
		}

		// Token: 0x06005F7B RID: 24443 RVA: 0x002D7C1D File Offset: 0x002D5E1D
		public void AddIndex(Index index)
		{
			if (index == null)
			{
				throw new ArgumentNullException("index");
			}
			this.Indicies.Add(index.Name, index);
			index.Table.Indicies.Add(index.Name, index);
		}

		// Token: 0x06005F7C RID: 24444 RVA: 0x002D7C58 File Offset: 0x002D5E58
		internal Index AddIndex(string idxName, Table tbl, IndexType type, params string[] cols)
		{
			return this.AddFilteredIndex(idxName, tbl, type, FillFactor.Default, cols, null, null, null);
		}

		// Token: 0x06005F7D RID: 24445 RVA: 0x002D7C74 File Offset: 0x002D5E74
		internal Index AddIndex(string idxName, Table tbl, IndexType type, FillFactor fillfactor, params string[] cols)
		{
			return this.AddFilteredIndex(idxName, tbl, type, fillfactor, cols, null, null, null);
		}

		// Token: 0x06005F7E RID: 24446 RVA: 0x002D7C94 File Offset: 0x002D5E94
		internal Index AddIndex(string name, Table table, IndexType type, FillFactor fillfactor, string[] columns, bool[] sortAsc, string[] includeCols)
		{
			return this.AddFilteredIndex(name, table, type, fillfactor, columns, sortAsc, includeCols, null);
		}

		// Token: 0x06005F7F RID: 24447 RVA: 0x002D7CB4 File Offset: 0x002D5EB4
		internal Index AddFilteredIndex(string name, Table table, IndexType type, FillFactor fillfactor, string[] columns, bool[] sortAsc, string[] includeCols, string whereClause)
		{
			Index index = new Index(name, table, type, fillfactor, columns, sortAsc, includeCols, whereClause);
			this.AddIndex(index);
			return index;
		}

		// Token: 0x06005F80 RID: 24448 RVA: 0x002D7CDC File Offset: 0x002D5EDC
		internal Role AddRole(string name, StringBuilder access)
		{
			Role role = new Role(name, access);
			this.Roles.Add(role.Name, role);
			return role;
		}

		// Token: 0x06005F81 RID: 24449 RVA: 0x002D7D04 File Offset: 0x002D5F04
		internal Role AddRole(string name, SqlSchema.SPRolePerms defaultRole)
		{
			switch (defaultRole)
			{
			case SqlSchema.SPRolePerms.SPReadOnly:
				return this.AddRole(name, new StringBuilder(string.Format(CultureInfo.InvariantCulture, SqlSchema.strSPReadOnly, new object[]
				{
					this.SchemaName,
					this.SchemaName.ToUpper(CultureInfo.InvariantCulture)
				})));
			case SqlSchema.SPRolePerms.SPDataAccess:
				return this.AddRole(name, new StringBuilder(string.Format(CultureInfo.InvariantCulture, SqlSchema.strSPDataAccess, new object[]
				{
					this.SchemaName,
					this.SchemaName.ToUpper(CultureInfo.InvariantCulture)
				})));
			default:
				return null;
			}
		}

		// Token: 0x06005F82 RID: 24450 RVA: 0x002D7DAC File Offset: 0x002D5FAC
		internal void AddDefaultRoles()
		{
			this.AddRole("SPReadOnly", SqlSchema.SPRolePerms.SPReadOnly);
			Role role = this.AddRole("SPDataAccess", SqlSchema.SPRolePerms.SPDataAccess);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Table table in this.Tables.Values)
			{
				foreach (TVF tvf in table.TVFs.Values)
				{
					List<string> allNames = tvf.GetAllNames();
					foreach (string text in allNames)
					{
						stringBuilder.Clear();
						stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\r\nSELECT\r\n    @num = COUNT(1)\r\nFROM\r\n    INFORMATION_SCHEMA.ROUTINES\r\nWHERE\r\n    ROUTINE_SCHEMA = '{1}'\r\nAND ROUTINE_NAME = '", new object[]
						{
							this.SchemaName,
							this.SchemaName.ToUpper(CultureInfo.InvariantCulture)
						}));
						stringBuilder.Append(text);
						stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "'\r\nIF @num = 1\r\nBEGIN\r\n    GRANT UPDATE, DELETE ON [{0}].[", new object[] { this.SchemaName }));
						stringBuilder.Append(text);
						stringBuilder.Append("] TO [SPDataAccess]\r\nEND");
						role.AddPermission(stringBuilder);
					}
				}
			}
		}

		// Token: 0x06005F83 RID: 24451 RVA: 0x002D7F6C File Offset: 0x002D616C
		internal virtual string GetCopyTableSql(Table table, string qualifiedSourceTableName, string qualifiedDestinationTableName, string sqlWhere, string dstCols, string srcCols, bool useBatching)
		{
			return string.Empty;
		}

		// Token: 0x0400394B RID: 14667
		internal const string DboSchema = "dbo";

		// Token: 0x0400394C RID: 14668
		internal const int SqlExtentSize = 64320;

		// Token: 0x0400394D RID: 14669
		internal const int SqlMaxSize = -1;

		// Token: 0x0400394E RID: 14670
		private SqlDbType? m_partColType;

		// Token: 0x0400394F RID: 14671
		private string m_schemaName;

		// Token: 0x04003950 RID: 14672
		private string m_sourceSchemaName;

		// Token: 0x04003951 RID: 14673
		private bool m_foreignKeysEnforced;

		// Token: 0x04003952 RID: 14674
		private Dictionary<string, Table> m_tables = new Dictionary<string, Table>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04003953 RID: 14675
		private Dictionary<string, Role> m_roles = new Dictionary<string, Role>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04003954 RID: 14676
		private Dictionary<string, Index> m_indicies = new Dictionary<string, Index>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04003955 RID: 14677
		private Dictionary<string, StoredProcedure> m_storedprocedures = new Dictionary<string, StoredProcedure>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04003956 RID: 14678
		private Dictionary<string, CustomType> m_types = new Dictionary<string, CustomType>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04003957 RID: 14679
		private Dictionary<string, TableValuedParameter> m_tvps = new Dictionary<string, TableValuedParameter>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04003958 RID: 14680
		private Dictionary<string, string> m_defaultconstraints = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04003959 RID: 14681
		private Dictionary<string, ForeignKeyConstraint> m_ForeignKeyConstraints = new Dictionary<string, ForeignKeyConstraint>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400395A RID: 14682
		private List<ForeignKeyConstraint[]> m_multicons = new List<ForeignKeyConstraint[]>();

		// Token: 0x0400395B RID: 14683
		private List<CheckConstraint> m_chkconstraint = new List<CheckConstraint>();

		// Token: 0x0400395C RID: 14684
		private object m_copySyncObject = new object();

		// Token: 0x0400395D RID: 14685
		internal static string strSPReadOnly = "\r\n\r\n--FixO15:3174405 create role SPReadOnly This line should not be changed or removed, otherwise upgrade would fail.\r\nIF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = N'SPReadOnly' AND type = 'R')\r\nCREATE ROLE [SPReadOnly]\r\n\r\nDECLARE @objname sysname, @objtype NVARCHAR(max), @datatype NVARCHAR(max), @query NVARCHAR(max)\r\n\r\n-- Grant SELECT on all SharePoint stored procedures and functions\r\nDECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT ROUTINE_NAME, ROUTINE_TYPE, DATA_TYPE\r\n    FROM INFORMATION_SCHEMA.ROUTINES\r\n    WHERE ROUTINE_SCHEMA = '{1}'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname, @objtype, @datatype\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        -- Inline table-valued functions\r\n        IF (@objtype = 'FUNCTION' AND @datatype = 'TABLE')\r\n            SET @query = 'GRANT SELECT ON [{0}].' + quotename(@objname) + ' TO [SPReadOnly]'\r\n\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c\r\n\r\n-- Grant SELECT on all SharePoint tables\r\nDECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT TABLE_NAME\r\n    FROM INFORMATION_SCHEMA.TABLES\r\n    WHERE TABLE_SCHEMA = '{1}'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        SET @query = 'GRANT SELECT ON [{0}].' + quotename(@objname) + ' TO [SPReadOnly]'\r\n\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c\r\n\r\n-- Grant EXECUTE on User-defined type where schema is {0}\r\nDECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT NAME\r\n    FROM SYS.TYPES\r\n    WHERE IS_USER_DEFINED = 1\r\n    AND SCHEMA_ID = schema_id(N'{0}')\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        SET @query = 'GRANT EXECUTE ON TYPE::[{0}].' + quotename(@objname) + ' TO [SPReadOnly]'\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c";

		// Token: 0x0400395E RID: 14686
		internal static string strSPDataAccess = "\r\n--FixO15:3174405 create role SPDataAccess This line should not be changed or removed, otherwise upgrade would fail.\r\nIF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = N'SPDataAccess' AND type = 'R')\r\nCREATE ROLE [SPDataAccess]\r\n\r\nDECLARE @objname sysname, @objtype NVARCHAR(max), @datatype NVARCHAR(max), @query NVARCHAR(max)\r\n\r\n-- Grant EXECUTE or SELECT on all SharePoint stored procedures and functions\r\nDECLARE @num int\r\nDECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT ROUTINE_NAME, ROUTINE_TYPE, DATA_TYPE\r\n    FROM INFORMATION_SCHEMA.ROUTINES\r\n    WHERE ROUTINE_SCHEMA = '{1}'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname, @objtype, @datatype\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        -- Stored procedures\r\n        -- BUG: Cannot add a non-existing sproc name in comment \r\n        IF (@objtype = 'PROCEDURE' OR (@objtype = 'FUNCTION' AND @datatype <> 'TABLE'))\r\n            SET @query = 'GRANT EXECUTE ON [{0}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\n\r\n        -- Give SELECT to every table-valued function\r\n        IF (@objtype = 'FUNCTION' AND @datatype = 'TABLE')\r\n            SET @query = 'GRANT SELECT ON [{0}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\n\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c\r\n\r\n-- Grant SELECT on all SharePoint tables\r\nDECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT TABLE_NAME\r\n    FROM INFORMATION_SCHEMA.TABLES\r\n    WHERE TABLE_SCHEMA = '{1}'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        SET @query = 'GRANT SELECT ON [{0}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\n\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c\r\n\r\n-- Grant EXECUTE on User-defined type where schema is {0}\r\nDECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT NAME\r\n    FROM SYS.TYPES\r\n    WHERE IS_USER_DEFINED = 1\r\n    AND SCHEMA_ID = schema_id(N'{0}')\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        SET @query = 'GRANT EXECUTE ON TYPE::[{0}].' + quotename(@objname) + ' TO [SPDataAccess]'\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c";

		// Token: 0x020008FA RID: 2298
		internal enum SPRolePerms
		{
			// Token: 0x04003960 RID: 14688
			SPReadOnly = 1,
			// Token: 0x04003961 RID: 14689
			SPDataAccess
		}
	}
}
