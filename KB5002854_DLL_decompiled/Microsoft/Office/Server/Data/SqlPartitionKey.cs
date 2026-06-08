using System;
using System.Data.SqlClient;
using System.IO;
using Microsoft.Office.Server.Data.Sql;

namespace Microsoft.Office.Server.Data;

internal class SqlPartitionKey
{
	private Guid m_startId = Guid.Empty;

	private Guid m_endId = Guid.Empty;

	private byte[] m_startIdBytes;

	private byte[] m_endIdBytes;

	private SqlPartitionType m_partitionType;

	private Type KeyType { get; set; }

	public SqlPartitionType PartitionType
	{
		get
		{
			return m_partitionType;
		}
		set
		{
			m_partitionType = value;
		}
	}

	public bool IsRange
	{
		get
		{
			if (KeyType.GUID == typeof(Guid).GUID)
			{
				return m_startId != m_endId;
			}
			if (KeyType.GUID == typeof(byte[]).GUID)
			{
				if (m_startIdBytes.Length != m_endIdBytes.Length)
				{
					return true;
				}
				for (int i = 0; i < m_startIdBytes.Length; i = checked(i + 1))
				{
					if (m_startIdBytes[i] != m_endIdBytes[i])
					{
						return true;
					}
				}
				return false;
			}
			throw new InvalidOperationException();
		}
	}

	public Guid StartId => m_startId;

	public Guid EndId => m_endId;

	public byte[] StartIdBytes => m_startIdBytes;

	public byte[] EndIdBytes => m_endIdBytes;

	public SqlPartitionKey(Guid singleId)
		: this(typeof(Guid))
	{
		m_startId = (m_endId = singleId);
	}

	public SqlPartitionKey(Guid startId, Guid endId)
		: this(typeof(Guid))
	{
		m_startId = startId;
		m_endId = endId;
	}

	public SqlPartitionKey(byte[] singleId)
		: this(typeof(byte[]))
	{
		m_startIdBytes = (m_endIdBytes = singleId);
	}

	public SqlPartitionKey(byte[] startId, byte[] endId)
		: this(typeof(byte[]))
	{
		m_startIdBytes = startId;
		m_endIdBytes = endId;
	}

	private SqlPartitionKey(Type keyType)
	{
		KeyType = keyType;
	}

	public string BindToSqlCommand(SqlCommand cmd)
	{
		return BindToSqlCommand(cmd, "@PARTITION_KEY_", isStart: true);
	}

	public string BindRangePointToSqlCommand(SqlCommand cmd, bool isStart)
	{
		string parameterName = (isStart ? "@PARTITION_KEY_START_" : "@PARTITION_KEY_END_");
		return BindToSqlCommand(cmd, parameterName, isStart);
	}

	public void Serialize(BinaryWriter bw)
	{
		if (KeyType.GUID == typeof(Guid).GUID)
		{
			if (m_startId != m_endId)
			{
				bw.Write("GUID_RANGE");
				bw.Write(m_startId.ToByteArray());
				bw.Write(m_endId.ToByteArray());
			}
			else
			{
				bw.Write("SINGLE_GUID");
				bw.Write(m_startId.ToByteArray());
			}
			return;
		}
		if (KeyType.GUID == typeof(byte[]).GUID)
		{
			bool flag = true;
			for (int i = 0; i < m_startIdBytes.Length; i = checked(i + 1))
			{
				if (m_startIdBytes[i] != m_endIdBytes[i])
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				bw.Write("BYTEARR_RANGE");
				bw.Write(m_startIdBytes.Length);
				bw.Write(m_startIdBytes);
				bw.Write(m_endIdBytes.Length);
				bw.Write(m_endIdBytes);
			}
			else
			{
				bw.Write("SINGLE_BYTEARR");
				bw.Write(m_startIdBytes.Length);
				bw.Write(m_startIdBytes);
			}
			return;
		}
		throw new InvalidOperationException();
	}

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
			int count = br.ReadInt32();
			byte[] startId = br.ReadBytes(count);
			count = br.ReadInt32();
			byte[] endId = br.ReadBytes(count);
			return new SqlPartitionKey(startId, endId);
		}
		if (text.Equals("SINGLE_BYTEARR", StringComparison.Ordinal))
		{
			int count2 = br.ReadInt32();
			byte[] singleId = br.ReadBytes(count2);
			return new SqlPartitionKey(singleId);
		}
		throw new InvalidOperationException("Cannot deserialize partitionKey with type " + text);
	}

	public override string ToString()
	{
		if (KeyType.GUID == typeof(Guid).GUID)
		{
			if (IsRange)
			{
				return m_startId.ToString() + "<->" + m_endId.ToString();
			}
			return m_startId.ToString();
		}
		if (IsRange)
		{
			return BitConverter.ToString(m_startIdBytes) + "<->" + BitConverter.ToString(m_endIdBytes);
		}
		return BitConverter.ToString(m_startIdBytes);
	}

	private string BindToSqlCommand(SqlCommand cmd, string parameterName, bool isStart)
	{
		if (KeyType.GUID == typeof(Guid).GUID)
		{
			SqlParameter sqlParameter = cmd.Parameters.AddWithValue(parameterName + cmd.Parameters.Count, isStart ? m_startId : m_endId);
			return sqlParameter.ParameterName;
		}
		if (KeyType.GUID == typeof(byte[]).GUID)
		{
			SqlParameter sqlParameter2 = cmd.Parameters.AddWithValue(parameterName + cmd.Parameters.Count, isStart ? m_startIdBytes : m_endIdBytes);
			return sqlParameter2.ParameterName;
		}
		throw new InvalidOperationException();
	}
}
