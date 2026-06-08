using System;
using System.Data.SqlClient;
using System.IO;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002706 RID: 9990
	internal class SqlPartitionKey
	{
		// Token: 0x1700741F RID: 29727
		// (get) Token: 0x0601811F RID: 98591 RVA: 0x00919DAF File Offset: 0x00917FAF
		// (set) Token: 0x06018120 RID: 98592 RVA: 0x00919DB7 File Offset: 0x00917FB7
		private Type KeyType { get; set; }

		// Token: 0x17007420 RID: 29728
		// (get) Token: 0x06018121 RID: 98593 RVA: 0x00919DC0 File Offset: 0x00917FC0
		// (set) Token: 0x06018122 RID: 98594 RVA: 0x00919DC8 File Offset: 0x00917FC8
		public SqlPartitionType PartitionType
		{
			get
			{
				return this.m_partitionType;
			}
			set
			{
				this.m_partitionType = value;
			}
		}

		// Token: 0x17007421 RID: 29729
		// (get) Token: 0x06018123 RID: 98595 RVA: 0x00919DD4 File Offset: 0x00917FD4
		public bool IsRange
		{
			get
			{
				if (this.KeyType.GUID == typeof(Guid).GUID)
				{
					return this.m_startId != this.m_endId;
				}
				if (!(this.KeyType.GUID == typeof(byte[]).GUID))
				{
					throw new InvalidOperationException();
				}
				if (this.m_startIdBytes.Length != this.m_endIdBytes.Length)
				{
					return true;
				}
				for (int i = 0; i < this.m_startIdBytes.Length; i++)
				{
					if (this.m_startIdBytes[i] != this.m_endIdBytes[i])
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17007422 RID: 29730
		// (get) Token: 0x06018124 RID: 98596 RVA: 0x00919E77 File Offset: 0x00918077
		public Guid StartId
		{
			get
			{
				return this.m_startId;
			}
		}

		// Token: 0x17007423 RID: 29731
		// (get) Token: 0x06018125 RID: 98597 RVA: 0x00919E7F File Offset: 0x0091807F
		public Guid EndId
		{
			get
			{
				return this.m_endId;
			}
		}

		// Token: 0x17007424 RID: 29732
		// (get) Token: 0x06018126 RID: 98598 RVA: 0x00919E87 File Offset: 0x00918087
		public byte[] StartIdBytes
		{
			get
			{
				return this.m_startIdBytes;
			}
		}

		// Token: 0x17007425 RID: 29733
		// (get) Token: 0x06018127 RID: 98599 RVA: 0x00919E8F File Offset: 0x0091808F
		public byte[] EndIdBytes
		{
			get
			{
				return this.m_endIdBytes;
			}
		}

		// Token: 0x06018128 RID: 98600 RVA: 0x00919E98 File Offset: 0x00918098
		public SqlPartitionKey(Guid singleId)
			: this(typeof(Guid))
		{
			this.m_endId = singleId;
			this.m_startId = singleId;
		}

		// Token: 0x06018129 RID: 98601 RVA: 0x00919EC5 File Offset: 0x009180C5
		public SqlPartitionKey(Guid startId, Guid endId)
			: this(typeof(Guid))
		{
			this.m_startId = startId;
			this.m_endId = endId;
		}

		// Token: 0x0601812A RID: 98602 RVA: 0x00919EE8 File Offset: 0x009180E8
		public SqlPartitionKey(byte[] singleId)
			: this(typeof(byte[]))
		{
			this.m_endIdBytes = singleId;
			this.m_startIdBytes = singleId;
		}

		// Token: 0x0601812B RID: 98603 RVA: 0x00919F15 File Offset: 0x00918115
		public SqlPartitionKey(byte[] startId, byte[] endId)
			: this(typeof(byte[]))
		{
			this.m_startIdBytes = startId;
			this.m_endIdBytes = endId;
		}

		// Token: 0x0601812C RID: 98604 RVA: 0x00919F35 File Offset: 0x00918135
		private SqlPartitionKey(Type keyType)
		{
			this.KeyType = keyType;
		}

		// Token: 0x0601812D RID: 98605 RVA: 0x00919F5A File Offset: 0x0091815A
		public string BindToSqlCommand(SqlCommand cmd)
		{
			return this.BindToSqlCommand(cmd, "@PARTITION_KEY_", true);
		}

		// Token: 0x0601812E RID: 98606 RVA: 0x00919F6C File Offset: 0x0091816C
		public string BindRangePointToSqlCommand(SqlCommand cmd, bool isStart)
		{
			string text = (isStart ? "@PARTITION_KEY_START_" : "@PARTITION_KEY_END_");
			return this.BindToSqlCommand(cmd, text, isStart);
		}

		// Token: 0x0601812F RID: 98607 RVA: 0x00919F94 File Offset: 0x00918194
		public void Serialize(BinaryWriter bw)
		{
			if (this.KeyType.GUID == typeof(Guid).GUID)
			{
				if (this.m_startId != this.m_endId)
				{
					bw.Write("GUID_RANGE");
					bw.Write(this.m_startId.ToByteArray());
					bw.Write(this.m_endId.ToByteArray());
					return;
				}
				bw.Write("SINGLE_GUID");
				bw.Write(this.m_startId.ToByteArray());
				return;
			}
			else
			{
				if (!(this.KeyType.GUID == typeof(byte[]).GUID))
				{
					throw new InvalidOperationException();
				}
				bool flag = true;
				for (int i = 0; i < this.m_startIdBytes.Length; i++)
				{
					if (this.m_startIdBytes[i] != this.m_endIdBytes[i])
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					bw.Write("BYTEARR_RANGE");
					bw.Write(this.m_startIdBytes.Length);
					bw.Write(this.m_startIdBytes);
					bw.Write(this.m_endIdBytes.Length);
					bw.Write(this.m_endIdBytes);
					return;
				}
				bw.Write("SINGLE_BYTEARR");
				bw.Write(this.m_startIdBytes.Length);
				bw.Write(this.m_startIdBytes);
				return;
			}
		}

		// Token: 0x06018130 RID: 98608 RVA: 0x0091A0E0 File Offset: 0x009182E0
		public static SqlPartitionKey Deserialize(SeekableBinaryReader br)
		{
			string text = br.ReadString();
			if (text.Equals("SINGLE_GUID", StringComparison.Ordinal))
			{
				return new SqlPartitionKey(new Guid(br.ReadBytes(16)));
			}
			if (text.Equals("GUID_RANGE", StringComparison.Ordinal))
			{
				return new SqlPartitionKey(new Guid(br.ReadBytes(16)), new Guid(br.ReadBytes(16)));
			}
			if (text.Equals("BYTEARR_RANGE", StringComparison.Ordinal))
			{
				int num = br.ReadInt32();
				byte[] array = br.ReadBytes(num);
				num = br.ReadInt32();
				byte[] array2 = br.ReadBytes(num);
				return new SqlPartitionKey(array, array2);
			}
			if (text.Equals("SINGLE_BYTEARR", StringComparison.Ordinal))
			{
				int num2 = br.ReadInt32();
				byte[] array3 = br.ReadBytes(num2);
				return new SqlPartitionKey(array3);
			}
			throw new InvalidOperationException("Cannot deserialize partitionKey with type " + text);
		}

		// Token: 0x06018131 RID: 98609 RVA: 0x0091A1B0 File Offset: 0x009183B0
		public override string ToString()
		{
			if (this.KeyType.GUID == typeof(Guid).GUID)
			{
				if (this.IsRange)
				{
					return this.m_startId.ToString() + "<->" + this.m_endId.ToString();
				}
				return this.m_startId.ToString();
			}
			else
			{
				if (this.IsRange)
				{
					return BitConverter.ToString(this.m_startIdBytes) + "<->" + BitConverter.ToString(this.m_endIdBytes);
				}
				return BitConverter.ToString(this.m_startIdBytes);
			}
		}

		// Token: 0x06018132 RID: 98610 RVA: 0x0091A25C File Offset: 0x0091845C
		private string BindToSqlCommand(SqlCommand cmd, string parameterName, bool isStart)
		{
			if (this.KeyType.GUID == typeof(Guid).GUID)
			{
				SqlParameter sqlParameter = cmd.Parameters.AddWithValue(parameterName + cmd.Parameters.Count, isStart ? this.m_startId : this.m_endId);
				return sqlParameter.ParameterName;
			}
			if (this.KeyType.GUID == typeof(byte[]).GUID)
			{
				SqlParameter sqlParameter2 = cmd.Parameters.AddWithValue(parameterName + cmd.Parameters.Count, isStart ? this.m_startIdBytes : this.m_endIdBytes);
				return sqlParameter2.ParameterName;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0400F50C RID: 62732
		private Guid m_startId = Guid.Empty;

		// Token: 0x0400F50D RID: 62733
		private Guid m_endId = Guid.Empty;

		// Token: 0x0400F50E RID: 62734
		private byte[] m_startIdBytes;

		// Token: 0x0400F50F RID: 62735
		private byte[] m_endIdBytes;

		// Token: 0x0400F510 RID: 62736
		private SqlPartitionType m_partitionType;
	}
}
