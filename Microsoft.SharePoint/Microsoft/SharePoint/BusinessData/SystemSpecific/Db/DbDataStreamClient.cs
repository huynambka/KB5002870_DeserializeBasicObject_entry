using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db
{
	// Token: 0x02003762 RID: 14178
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class DbDataStreamClient : IDataStreamClient, IDisposable
	{
		// Token: 0x06020D68 RID: 134504 RVA: 0x00B5F8D8 File Offset: 0x00B5DAD8
		void IDataStreamClient.SetStream(Stream s)
		{
			this.sr = new StreamReader(s);
		}

		// Token: 0x06020D69 RID: 134505 RVA: 0x00B5F8E8 File Offset: 0x00B5DAE8
		object[] IDataStreamClient.GetStreamData(IParameterCollection pc)
		{
			object[] array = new object[pc.Count];
			int num = 0;
			foreach (IParameter parameter in pc)
			{
				if (parameter.Direction != DirectionType.In && typeof(IDataReader).IsAssignableFrom(parameter.TypeReflector.GetDotNetType(parameter.GetRootTypeDescriptor())))
				{
					array[num] = new DbDataStreamClient.StreamDataReader(this.sr);
					break;
				}
				num++;
			}
			return array;
		}

		// Token: 0x06020D6A RID: 134506 RVA: 0x00B5F978 File Offset: 0x00B5DB78
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06020D6B RID: 134507 RVA: 0x00B5F987 File Offset: 0x00B5DB87
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.sr != null)
			{
				this.sr.Dispose();
			}
		}

		// Token: 0x0401AB0B RID: 109323
		private StreamReader sr;

		// Token: 0x02003763 RID: 14179
		internal struct ReaderColumn
		{
			// Token: 0x0401AB0C RID: 109324
			public string Name;

			// Token: 0x0401AB0D RID: 109325
			public int Ordinal;

			// Token: 0x0401AB0E RID: 109326
			public Type Type;
		}

		// Token: 0x02003764 RID: 14180
		private class StreamDataReader : IDataReader, IDisposable, IDataRecord
		{
			// Token: 0x06020D6D RID: 134509 RVA: 0x00B5F9A8 File Offset: 0x00B5DBA8
			internal StreamDataReader(StreamReader sr)
			{
				this.sr = sr;
				this.didRead = false;
				this.didEnd = false;
				this.columns = new DbDataStreamClient.ReaderColumn[int.Parse(sr.ReadLine(), CultureInfo.InvariantCulture)];
				for (int i = 0; i < this.columns.Length; i++)
				{
					this.columns[i].Ordinal = i;
					int num = int.Parse(sr.ReadLine(), CultureInfo.InvariantCulture);
					char[] array = new char[num];
					sr.ReadBlock(array, 0, num);
					this.columns[i].Name = new string(array);
					num = int.Parse(sr.ReadLine(), CultureInfo.InvariantCulture);
					array = new char[num];
					sr.ReadBlock(array, 0, num);
					this.columns[i].Type = Type.GetType(new string(array));
				}
				this.values = new object[this.columns.Length];
			}

			// Token: 0x06020D6E RID: 134510 RVA: 0x00B5FAA0 File Offset: 0x00B5DCA0
			public void Close()
			{
				this.sr.Close();
				this.didEnd = true;
			}

			// Token: 0x1700A724 RID: 42788
			// (get) Token: 0x06020D6F RID: 134511 RVA: 0x00B5FAB4 File Offset: 0x00B5DCB4
			public int Depth
			{
				get
				{
					throw new NotSupportedException();
				}
			}

			// Token: 0x06020D70 RID: 134512 RVA: 0x00B5FABB File Offset: 0x00B5DCBB
			public DataTable GetSchemaTable()
			{
				throw new NotSupportedException();
			}

			// Token: 0x1700A725 RID: 42789
			// (get) Token: 0x06020D71 RID: 134513 RVA: 0x00B5FAC2 File Offset: 0x00B5DCC2
			public bool IsClosed
			{
				get
				{
					return this.didEnd;
				}
			}

			// Token: 0x06020D72 RID: 134514 RVA: 0x00B5FACA File Offset: 0x00B5DCCA
			public bool NextResult()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06020D73 RID: 134515 RVA: 0x00B5FAD4 File Offset: 0x00B5DCD4
			public bool Read()
			{
				if (this.didEnd)
				{
					return false;
				}
				this.didRead = true;
				foreach (DbDataStreamClient.ReaderColumn readerColumn in this.columns)
				{
					string text = this.sr.ReadLine();
					if (text == "eos")
					{
						this.didEnd = true;
						this.sr.Close();
						return false;
					}
					if (text == "null")
					{
						this.values[readerColumn.Ordinal] = null;
					}
					else if (readerColumn.Type == typeof(string))
					{
						int num = int.Parse(text, CultureInfo.InvariantCulture);
						char[] array2 = new char[num];
						this.sr.ReadBlock(array2, 0, num);
						this.values[readerColumn.Ordinal] = new string(array2);
					}
					else if (readerColumn.Type == typeof(byte[]))
					{
						this.values[readerColumn.Ordinal] = Convert.FromBase64String(text);
					}
					else
					{
						this.values[readerColumn.Ordinal] = Convert.ChangeType(text, readerColumn.Type, CultureInfo.InvariantCulture);
					}
				}
				return true;
			}

			// Token: 0x1700A726 RID: 42790
			// (get) Token: 0x06020D74 RID: 134516 RVA: 0x00B5FC18 File Offset: 0x00B5DE18
			public int RecordsAffected
			{
				get
				{
					throw new NotSupportedException();
				}
			}

			// Token: 0x06020D75 RID: 134517 RVA: 0x00B5FC1F File Offset: 0x00B5DE1F
			public void Dispose()
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}

			// Token: 0x1700A727 RID: 42791
			// (get) Token: 0x06020D76 RID: 134518 RVA: 0x00B5FC2E File Offset: 0x00B5DE2E
			public int FieldCount
			{
				get
				{
					return this.columns.Length;
				}
			}

			// Token: 0x06020D77 RID: 134519 RVA: 0x00B5FC38 File Offset: 0x00B5DE38
			public bool GetBoolean(int i)
			{
				if (!this.didRead || this.didEnd)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
				}
				return (bool)this.values[i];
			}

			// Token: 0x06020D78 RID: 134520 RVA: 0x00B5FC6C File Offset: 0x00B5DE6C
			public byte GetByte(int i)
			{
				if (!this.didRead || this.didEnd)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
				}
				return (byte)this.values[i];
			}

			// Token: 0x06020D79 RID: 134521 RVA: 0x00B5FCA0 File Offset: 0x00B5DEA0
			public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06020D7A RID: 134522 RVA: 0x00B5FCA7 File Offset: 0x00B5DEA7
			public char GetChar(int i)
			{
				if (!this.didRead || this.didEnd)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
				}
				return (char)this.values[i];
			}

			// Token: 0x06020D7B RID: 134523 RVA: 0x00B5FCDB File Offset: 0x00B5DEDB
			public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06020D7C RID: 134524 RVA: 0x00B5FCE2 File Offset: 0x00B5DEE2
			public IDataReader GetData(int i)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06020D7D RID: 134525 RVA: 0x00B5FCE9 File Offset: 0x00B5DEE9
			public string GetDataTypeName(int i)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06020D7E RID: 134526 RVA: 0x00B5FCF0 File Offset: 0x00B5DEF0
			public DateTime GetDateTime(int i)
			{
				if (!this.didRead || this.didEnd)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
				}
				return (DateTime)this.values[i];
			}

			// Token: 0x06020D7F RID: 134527 RVA: 0x00B5FD24 File Offset: 0x00B5DF24
			public decimal GetDecimal(int i)
			{
				if (!this.didRead || this.didEnd)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
				}
				return (decimal)this.values[i];
			}

			// Token: 0x06020D80 RID: 134528 RVA: 0x00B5FD58 File Offset: 0x00B5DF58
			public double GetDouble(int i)
			{
				if (!this.didRead || this.didEnd)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
				}
				return (double)this.values[i];
			}

			// Token: 0x06020D81 RID: 134529 RVA: 0x00B5FD8C File Offset: 0x00B5DF8C
			public Type GetFieldType(int i)
			{
				return this.columns[i].Type;
			}

			// Token: 0x06020D82 RID: 134530 RVA: 0x00B5FD9F File Offset: 0x00B5DF9F
			public float GetFloat(int i)
			{
				if (!this.didRead || this.didEnd)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
				}
				return (float)this.values[i];
			}

			// Token: 0x06020D83 RID: 134531 RVA: 0x00B5FDD3 File Offset: 0x00B5DFD3
			public Guid GetGuid(int i)
			{
				if (!this.didRead || this.didEnd)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
				}
				return (Guid)this.values[i];
			}

			// Token: 0x06020D84 RID: 134532 RVA: 0x00B5FE07 File Offset: 0x00B5E007
			public short GetInt16(int i)
			{
				if (!this.didRead || this.didEnd)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
				}
				return (short)this.values[i];
			}

			// Token: 0x06020D85 RID: 134533 RVA: 0x00B5FE3B File Offset: 0x00B5E03B
			public int GetInt32(int i)
			{
				if (!this.didRead || this.didEnd)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
				}
				return (int)this.values[i];
			}

			// Token: 0x06020D86 RID: 134534 RVA: 0x00B5FE6F File Offset: 0x00B5E06F
			public long GetInt64(int i)
			{
				if (!this.didRead || this.didEnd)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
				}
				return (long)this.values[i];
			}

			// Token: 0x06020D87 RID: 134535 RVA: 0x00B5FEA3 File Offset: 0x00B5E0A3
			public string GetName(int i)
			{
				return this.columns[i].Name;
			}

			// Token: 0x06020D88 RID: 134536 RVA: 0x00B5FEB8 File Offset: 0x00B5E0B8
			public int GetOrdinal(string name)
			{
				foreach (DbDataStreamClient.ReaderColumn readerColumn in this.columns)
				{
					if (readerColumn.Name == name)
					{
						return readerColumn.Ordinal;
					}
				}
				return -1;
			}

			// Token: 0x06020D89 RID: 134537 RVA: 0x00B5FF03 File Offset: 0x00B5E103
			public string GetString(int i)
			{
				if (!this.didRead || this.didEnd)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
				}
				return (string)this.values[i];
			}

			// Token: 0x06020D8A RID: 134538 RVA: 0x00B5FF37 File Offset: 0x00B5E137
			public object GetValue(int i)
			{
				if (!this.didRead || this.didEnd)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
				}
				return this.values[i];
			}

			// Token: 0x06020D8B RID: 134539 RVA: 0x00B5FF68 File Offset: 0x00B5E168
			public int GetValues(object[] valuesArray)
			{
				if (!this.didRead || this.didEnd)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
				}
				if (valuesArray == null)
				{
					throw new ArgumentNullException("valuesArray");
				}
				Array.Copy(this.values, valuesArray, this.values.Length);
				return this.values.Length;
			}

			// Token: 0x06020D8C RID: 134540 RVA: 0x00B5FFC4 File Offset: 0x00B5E1C4
			public bool IsDBNull(int i)
			{
				if (!this.didRead || this.didEnd)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
				}
				return this.values[i] == null;
			}

			// Token: 0x1700A728 RID: 42792
			public object this[string name]
			{
				get
				{
					return this.GetValue(this.GetOrdinal(name));
				}
			}

			// Token: 0x1700A729 RID: 42793
			public object this[int i]
			{
				get
				{
					return this.GetValue(i);
				}
			}

			// Token: 0x06020D8F RID: 134543 RVA: 0x00B6000E File Offset: 0x00B5E20E
			protected virtual void Dispose(bool disposing)
			{
				if (disposing)
				{
					this.sr.Dispose();
				}
			}

			// Token: 0x0401AB0F RID: 109327
			private StreamReader sr;

			// Token: 0x0401AB10 RID: 109328
			private DbDataStreamClient.ReaderColumn[] columns;

			// Token: 0x0401AB11 RID: 109329
			private object[] values;

			// Token: 0x0401AB12 RID: 109330
			private bool didRead;

			// Token: 0x0401AB13 RID: 109331
			private bool didEnd;
		}
	}
}
