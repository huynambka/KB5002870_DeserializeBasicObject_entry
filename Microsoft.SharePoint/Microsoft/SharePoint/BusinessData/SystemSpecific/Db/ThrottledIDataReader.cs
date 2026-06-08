using System;
using System.Data;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db
{
	// Token: 0x0200376E RID: 14190
	internal class ThrottledIDataReader : IDataReader, IDataRecord, IDisposable
	{
		// Token: 0x06020DC9 RID: 134601 RVA: 0x00B624C4 File Offset: 0x00B606C4
		public ThrottledIDataReader(IDataReader reader, ILoadController loadController)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this.dataReader = reader;
			this.throttle = loadController.IsThrottleRuleEnabled(ThrottleScope.Database, ThrottleType.Items);
			if (this.throttle)
			{
				this.throttleLevel = loadController.GetThrottleRuleDefault(ThrottleScope.Database, ThrottleType.Items);
			}
		}

		// Token: 0x06020DCA RID: 134602 RVA: 0x00B62510 File Offset: 0x00B60710
		~ThrottledIDataReader()
		{
			this.Dispose(false);
		}

		// Token: 0x1700A735 RID: 42805
		// (get) Token: 0x06020DCB RID: 134603 RVA: 0x00B62540 File Offset: 0x00B60740
		public IDataReader UnderlyingDataReader
		{
			get
			{
				return this.dataReader;
			}
		}

		// Token: 0x1700A736 RID: 42806
		// (get) Token: 0x06020DCC RID: 134604 RVA: 0x00B62548 File Offset: 0x00B60748
		public int Depth
		{
			get
			{
				return this.dataReader.Depth;
			}
		}

		// Token: 0x1700A737 RID: 42807
		// (get) Token: 0x06020DCD RID: 134605 RVA: 0x00B62555 File Offset: 0x00B60755
		public bool IsClosed
		{
			get
			{
				return this.dataReader.IsClosed;
			}
		}

		// Token: 0x1700A738 RID: 42808
		// (get) Token: 0x06020DCE RID: 134606 RVA: 0x00B62562 File Offset: 0x00B60762
		public int RecordsAffected
		{
			get
			{
				return this.dataReader.RecordsAffected;
			}
		}

		// Token: 0x06020DCF RID: 134607 RVA: 0x00B6256F File Offset: 0x00B6076F
		public virtual void Close()
		{
			this.dataReader.Close();
		}

		// Token: 0x06020DD0 RID: 134608 RVA: 0x00B6257C File Offset: 0x00B6077C
		public DataTable GetSchemaTable()
		{
			return this.dataReader.GetSchemaTable();
		}

		// Token: 0x06020DD1 RID: 134609 RVA: 0x00B62589 File Offset: 0x00B60789
		public bool NextResult()
		{
			return this.dataReader.NextResult();
		}

		// Token: 0x06020DD2 RID: 134610 RVA: 0x00B62598 File Offset: 0x00B60798
		public bool Read()
		{
			if (this.throttle && this.dataRead > this.throttleLevel)
			{
				ULS.SendTraceTag(1651079221U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Database response throttled. Maximum number of rows that can be read through the database system utility is {0}.", new object[] { this.throttleLevel });
				string text = (SPGlobal.IsSPO ? Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingDbResponseForSPO") : Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingDbResponse"));
				throw new ExceededLimitException(string.Format(CultureInfo.CurrentCulture, text, new object[] { this.throttleLevel }));
			}
			this.dataRead++;
			return this.dataReader.Read();
		}

		// Token: 0x1700A739 RID: 42809
		// (get) Token: 0x06020DD3 RID: 134611 RVA: 0x00B62656 File Offset: 0x00B60856
		public int FieldCount
		{
			get
			{
				return this.dataReader.FieldCount;
			}
		}

		// Token: 0x06020DD4 RID: 134612 RVA: 0x00B62663 File Offset: 0x00B60863
		public bool GetBoolean(int i)
		{
			return this.dataReader.GetBoolean(i);
		}

		// Token: 0x06020DD5 RID: 134613 RVA: 0x00B62671 File Offset: 0x00B60871
		public byte GetByte(int i)
		{
			return this.dataReader.GetByte(i);
		}

		// Token: 0x06020DD6 RID: 134614 RVA: 0x00B6267F File Offset: 0x00B6087F
		public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
		{
			return this.dataReader.GetBytes(i, fieldOffset, buffer, bufferoffset, length);
		}

		// Token: 0x06020DD7 RID: 134615 RVA: 0x00B62693 File Offset: 0x00B60893
		public char GetChar(int i)
		{
			return this.dataReader.GetChar(i);
		}

		// Token: 0x06020DD8 RID: 134616 RVA: 0x00B626A1 File Offset: 0x00B608A1
		public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
		{
			return this.dataReader.GetChars(i, fieldoffset, buffer, bufferoffset, length);
		}

		// Token: 0x06020DD9 RID: 134617 RVA: 0x00B626B5 File Offset: 0x00B608B5
		public IDataReader GetData(int i)
		{
			return this.dataReader.GetData(i);
		}

		// Token: 0x06020DDA RID: 134618 RVA: 0x00B626C3 File Offset: 0x00B608C3
		public string GetDataTypeName(int i)
		{
			return this.dataReader.GetDataTypeName(i);
		}

		// Token: 0x06020DDB RID: 134619 RVA: 0x00B626D1 File Offset: 0x00B608D1
		public DateTime GetDateTime(int i)
		{
			return this.dataReader.GetDateTime(i);
		}

		// Token: 0x06020DDC RID: 134620 RVA: 0x00B626DF File Offset: 0x00B608DF
		public decimal GetDecimal(int i)
		{
			return this.dataReader.GetDecimal(i);
		}

		// Token: 0x06020DDD RID: 134621 RVA: 0x00B626ED File Offset: 0x00B608ED
		public double GetDouble(int i)
		{
			return this.dataReader.GetDouble(i);
		}

		// Token: 0x06020DDE RID: 134622 RVA: 0x00B626FB File Offset: 0x00B608FB
		public Type GetFieldType(int i)
		{
			return this.dataReader.GetFieldType(i);
		}

		// Token: 0x06020DDF RID: 134623 RVA: 0x00B62709 File Offset: 0x00B60909
		public float GetFloat(int i)
		{
			return this.dataReader.GetFloat(i);
		}

		// Token: 0x06020DE0 RID: 134624 RVA: 0x00B62717 File Offset: 0x00B60917
		public Guid GetGuid(int i)
		{
			return this.dataReader.GetGuid(i);
		}

		// Token: 0x06020DE1 RID: 134625 RVA: 0x00B62725 File Offset: 0x00B60925
		public short GetInt16(int i)
		{
			return this.dataReader.GetInt16(i);
		}

		// Token: 0x06020DE2 RID: 134626 RVA: 0x00B62733 File Offset: 0x00B60933
		public int GetInt32(int i)
		{
			return this.dataReader.GetInt32(i);
		}

		// Token: 0x06020DE3 RID: 134627 RVA: 0x00B62741 File Offset: 0x00B60941
		public long GetInt64(int i)
		{
			return this.dataReader.GetInt64(i);
		}

		// Token: 0x06020DE4 RID: 134628 RVA: 0x00B6274F File Offset: 0x00B6094F
		public string GetName(int i)
		{
			return this.dataReader.GetName(i);
		}

		// Token: 0x06020DE5 RID: 134629 RVA: 0x00B6275D File Offset: 0x00B6095D
		public int GetOrdinal(string name)
		{
			return this.dataReader.GetOrdinal(name);
		}

		// Token: 0x06020DE6 RID: 134630 RVA: 0x00B6276B File Offset: 0x00B6096B
		public string GetString(int i)
		{
			return this.dataReader.GetString(i);
		}

		// Token: 0x06020DE7 RID: 134631 RVA: 0x00B62779 File Offset: 0x00B60979
		public object GetValue(int i)
		{
			return this.dataReader.GetValue(i);
		}

		// Token: 0x06020DE8 RID: 134632 RVA: 0x00B62787 File Offset: 0x00B60987
		public int GetValues(object[] values)
		{
			return this.dataReader.GetValues(values);
		}

		// Token: 0x06020DE9 RID: 134633 RVA: 0x00B62795 File Offset: 0x00B60995
		public bool IsDBNull(int i)
		{
			return this.dataReader.IsDBNull(i);
		}

		// Token: 0x1700A73A RID: 42810
		public object this[string name]
		{
			get
			{
				return this.dataReader[name];
			}
		}

		// Token: 0x1700A73B RID: 42811
		public object this[int i]
		{
			get
			{
				return this.dataReader[i];
			}
		}

		// Token: 0x06020DEC RID: 134636 RVA: 0x00B627BF File Offset: 0x00B609BF
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06020DED RID: 134637 RVA: 0x00B627CE File Offset: 0x00B609CE
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposed)
			{
				if (disposing)
				{
					this.dataReader.Dispose();
					this.dataReader.Close();
				}
				this.disposed = true;
			}
		}

		// Token: 0x0401AB2C RID: 109356
		private IDataReader dataReader;

		// Token: 0x0401AB2D RID: 109357
		private int dataRead;

		// Token: 0x0401AB2E RID: 109358
		private int throttleLevel;

		// Token: 0x0401AB2F RID: 109359
		private bool throttle;

		// Token: 0x0401AB30 RID: 109360
		private bool disposed;
	}
}
