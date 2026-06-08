using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace Microsoft.Office.Server.Data.Sql
{
	// Token: 0x02001699 RID: 5785
	internal abstract class BulkDataReader : IDataReader, IDisposable, IDataRecord
	{
		// Token: 0x170047E7 RID: 18407
		// (get) Token: 0x0600EB4E RID: 60238 RVA: 0x005C2FA8 File Offset: 0x005C11A8
		public SqlBulkCopyColumnMapping[] ColumnMappings
		{
			get
			{
				if (this.columnMappings.Count == 0)
				{
					this.BuildSchemaTable();
					if (this.columnMappings.Count == 0)
					{
						throw new InvalidOperationException("BuildSchemaTable did not add columnMappings.");
					}
					if (this.columnMappings.Count != this.FieldCount)
					{
						throw new InvalidOperationException("BuildSchemaTable did not set correct columnMappings.");
					}
				}
				return this.columnMappings.ToArray();
			}
		}

		// Token: 0x170047E8 RID: 18408
		// (get) Token: 0x0600EB4F RID: 60239
		protected abstract string SchemaName { get; }

		// Token: 0x170047E9 RID: 18409
		// (get) Token: 0x0600EB50 RID: 60240
		protected abstract string TableName { get; }

		// Token: 0x0600EB51 RID: 60241
		protected abstract void BuildSchemaTable();

		// Token: 0x0600EB52 RID: 60242 RVA: 0x005C3009 File Offset: 0x005C1209
		protected BulkDataReader()
		{
			this.schemaTable.Locale = CultureInfo.InvariantCulture;
		}

		// Token: 0x170047EA RID: 18410
		// (get) Token: 0x0600EB53 RID: 60243 RVA: 0x005C303E File Offset: 0x005C123E
		public int Depth
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170047EB RID: 18411
		// (get) Token: 0x0600EB54 RID: 60244 RVA: 0x005C3041 File Offset: 0x005C1241
		public int FieldCount
		{
			get
			{
				return this.GetSchemaTable().Columns.Count;
			}
		}

		// Token: 0x170047EC RID: 18412
		// (get) Token: 0x0600EB55 RID: 60245 RVA: 0x005C3053 File Offset: 0x005C1253
		public bool IsClosed
		{
			get
			{
				return !this.isOpen;
			}
		}

		// Token: 0x170047ED RID: 18413
		public object this[int i]
		{
			get
			{
				return this.GetValue(i);
			}
		}

		// Token: 0x170047EE RID: 18414
		public object this[string name]
		{
			get
			{
				return this.GetValue(this.GetOrdinal(name));
			}
		}

		// Token: 0x170047EF RID: 18415
		// (get) Token: 0x0600EB58 RID: 60248 RVA: 0x005C3076 File Offset: 0x005C1276
		public int RecordsAffected
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x0600EB59 RID: 60249 RVA: 0x005C3079 File Offset: 0x005C1279
		public void Close()
		{
			this.isOpen = false;
		}

		// Token: 0x0600EB5A RID: 60250 RVA: 0x005C3082 File Offset: 0x005C1282
		public bool GetBoolean(int i)
		{
			return (bool)this.GetValue(i);
		}

		// Token: 0x0600EB5B RID: 60251 RVA: 0x005C3090 File Offset: 0x005C1290
		public byte GetByte(int i)
		{
			return (byte)this.GetValue(i);
		}

		// Token: 0x0600EB5C RID: 60252 RVA: 0x005C30A0 File Offset: 0x005C12A0
		public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
		{
			byte[] array = (byte[])this.GetValue(i);
			if (buffer != null)
			{
				Array.Copy(array, fieldOffset, buffer, (long)bufferoffset, (long)length);
			}
			return array.LongLength;
		}

		// Token: 0x0600EB5D RID: 60253 RVA: 0x005C30D4 File Offset: 0x005C12D4
		public char GetChar(int i)
		{
			object value = this.GetValue(i);
			char? c = value as char?;
			char[] array = value as char[];
			string text = value as string;
			char c2;
			if (c != null)
			{
				c2 = c.Value;
			}
			else if (array != null && array.Length == 1)
			{
				c2 = array[0];
			}
			else
			{
				if (text == null || text.Length != 1)
				{
					throw new InvalidOperationException("GetValue did not return a Char compatible type.");
				}
				c2 = text[0];
			}
			return c2;
		}

		// Token: 0x0600EB5E RID: 60254 RVA: 0x005C314C File Offset: 0x005C134C
		public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
		{
			object value = this.GetValue(i);
			string text = value as string;
			char[] array = value as char[];
			if (text != null)
			{
				array = text.ToCharArray((int)fieldoffset, length);
			}
			else if (array == null)
			{
				throw new InvalidOperationException("GetValue did not return either a Char array or a String.");
			}
			if (buffer != null)
			{
				Array.Copy(array, fieldoffset, buffer, (long)bufferoffset, (long)length);
			}
			return array.LongLength;
		}

		// Token: 0x0600EB5F RID: 60255 RVA: 0x005C31A4 File Offset: 0x005C13A4
		public IDataReader GetData(int i)
		{
			if (i < 0 || i >= this.FieldCount)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			return null;
		}

		// Token: 0x0600EB60 RID: 60256 RVA: 0x005C31BF File Offset: 0x005C13BF
		public string GetDataTypeName(int i)
		{
			return this.GetFieldType(i).Name;
		}

		// Token: 0x0600EB61 RID: 60257 RVA: 0x005C31CD File Offset: 0x005C13CD
		public DateTime GetDateTime(int i)
		{
			return (DateTime)this.GetValue(i);
		}

		// Token: 0x0600EB62 RID: 60258 RVA: 0x005C31DB File Offset: 0x005C13DB
		public DateTimeOffset GetDateTimeOffset(int i)
		{
			return (DateTimeOffset)this.GetValue(i);
		}

		// Token: 0x0600EB63 RID: 60259 RVA: 0x005C31E9 File Offset: 0x005C13E9
		public decimal GetDecimal(int i)
		{
			return (decimal)this.GetValue(i);
		}

		// Token: 0x0600EB64 RID: 60260 RVA: 0x005C31F7 File Offset: 0x005C13F7
		public double GetDouble(int i)
		{
			return (double)this.GetValue(i);
		}

		// Token: 0x0600EB65 RID: 60261 RVA: 0x005C3205 File Offset: 0x005C1405
		public Type GetFieldType(int i)
		{
			return this.GetSchemaTable().Columns[i].DataType;
		}

		// Token: 0x0600EB66 RID: 60262 RVA: 0x005C321D File Offset: 0x005C141D
		public float GetFloat(int i)
		{
			return (float)this[i];
		}

		// Token: 0x0600EB67 RID: 60263 RVA: 0x005C322B File Offset: 0x005C142B
		public Guid GetGuid(int i)
		{
			return (Guid)this.GetValue(i);
		}

		// Token: 0x0600EB68 RID: 60264 RVA: 0x005C3239 File Offset: 0x005C1439
		public short GetInt16(int i)
		{
			return (short)this.GetValue(i);
		}

		// Token: 0x0600EB69 RID: 60265 RVA: 0x005C3247 File Offset: 0x005C1447
		public int GetInt32(int i)
		{
			return (int)this.GetValue(i);
		}

		// Token: 0x0600EB6A RID: 60266 RVA: 0x005C3255 File Offset: 0x005C1455
		public long GetInt64(int i)
		{
			return (long)this.GetValue(i);
		}

		// Token: 0x0600EB6B RID: 60267 RVA: 0x005C3263 File Offset: 0x005C1463
		public string GetName(int i)
		{
			return this.GetSchemaTable().Columns[i].ColumnName;
		}

		// Token: 0x0600EB6C RID: 60268 RVA: 0x005C327C File Offset: 0x005C147C
		public int GetOrdinal(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			DataColumnCollection columns = this.GetSchemaTable().Columns;
			return columns[name].Ordinal;
		}

		// Token: 0x0600EB6D RID: 60269 RVA: 0x005C32B0 File Offset: 0x005C14B0
		public DataTable GetSchemaTable()
		{
			if (this.IsClosed)
			{
				throw new InvalidOperationException("The IDataReader is closed.");
			}
			if (this.schemaTable.Columns.Count == 0)
			{
				this.BuildSchemaTable();
				if (this.schemaTable.Columns.Count == 0)
				{
					throw new InvalidOperationException("BuildSchemaTable did not add columns' schema.");
				}
			}
			return this.schemaTable;
		}

		// Token: 0x0600EB6E RID: 60270 RVA: 0x005C330B File Offset: 0x005C150B
		public string GetString(int i)
		{
			return (string)this.GetValue(i);
		}

		// Token: 0x0600EB6F RID: 60271 RVA: 0x005C3319 File Offset: 0x005C1519
		public TimeSpan GetTimeSpan(int i)
		{
			return (TimeSpan)this.GetValue(i);
		}

		// Token: 0x0600EB70 RID: 60272
		public abstract object GetValue(int i);

		// Token: 0x0600EB71 RID: 60273 RVA: 0x005C3328 File Offset: 0x005C1528
		public int GetValues(object[] values)
		{
			if (values == null)
			{
				throw new ArgumentNullException("values");
			}
			int num = Math.Min(this.FieldCount, values.Length);
			for (int i = 0; i < num; i++)
			{
				values[i] = this.GetValue(i);
			}
			return num;
		}

		// Token: 0x0600EB72 RID: 60274 RVA: 0x005C336C File Offset: 0x005C156C
		public bool IsDBNull(int i)
		{
			object value = this.GetValue(i);
			return value == null || Convert.IsDBNull(value);
		}

		// Token: 0x0600EB73 RID: 60275 RVA: 0x005C338C File Offset: 0x005C158C
		public bool NextResult()
		{
			return false;
		}

		// Token: 0x0600EB74 RID: 60276
		public abstract bool Read();

		// Token: 0x0600EB75 RID: 60277 RVA: 0x005C3390 File Offset: 0x005C1590
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposed)
			{
				this.disposed = true;
				if (disposing)
				{
					if (this.schemaTable != null)
					{
						this.schemaTable.Dispose();
						this.schemaTable = null;
					}
					this.columnMappings = null;
					this.isOpen = false;
					GC.SuppressFinalize(this);
				}
			}
		}

		// Token: 0x0600EB76 RID: 60278 RVA: 0x005C33DD File Offset: 0x005C15DD
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x0600EB77 RID: 60279 RVA: 0x005C33E8 File Offset: 0x005C15E8
		~BulkDataReader()
		{
			this.Dispose(false);
		}

		// Token: 0x040093D5 RID: 37845
		protected DataTable schemaTable = new DataTable();

		// Token: 0x040093D6 RID: 37846
		protected List<SqlBulkCopyColumnMapping> columnMappings = new List<SqlBulkCopyColumnMapping>();

		// Token: 0x040093D7 RID: 37847
		private bool isOpen = true;

		// Token: 0x040093D8 RID: 37848
		private bool disposed;
	}
}
