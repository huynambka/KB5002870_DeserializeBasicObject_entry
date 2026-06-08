using System;
using System.Runtime.Serialization;
using Microsoft.Office.ConversionServices.Service;

namespace Microsoft.Office.ConversionServices;

[DataContract]
internal struct Ucid : IFormattable, IComparable, IComparable<Guid>, IComparable<Ucid>, IEquatable<Guid>, IEquatable<Ucid>
{
	internal const ulong MinJobId = 0uL;

	internal const ulong MaxJobId = ulong.MaxValue;

	internal const short NilGroupId = 0;

	internal const short MinGroupId = 1;

	internal const short MaxGroupId = short.MaxValue;

	internal const int NilItemId = 0;

	internal const int MinItemId = 1;

	internal const int MaxItemId = 16777215;

	private ulong m_jobId;

	private short m_groupId;

	private int m_itemId;

	[DataMember]
	internal ulong JobId
	{
		get
		{
			return m_jobId;
		}
		set
		{
			m_jobId = value;
		}
	}

	[DataMember]
	internal short GroupId
	{
		get
		{
			return m_groupId;
		}
		set
		{
			if (value < 0 || value > short.MaxValue)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_groupId = value;
		}
	}

	[DataMember]
	internal int ItemId
	{
		get
		{
			return m_itemId;
		}
		set
		{
			if (value < 0 || value > 16777215)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_itemId = value;
		}
	}

	private static ulong NewJobId()
	{
		byte[] source = Helper.GenerateRandomBytes(8);
		return source.ReadUIntLE(0, 8);
	}

	internal static Ucid Create()
	{
		ulong jobId = NewJobId();
		return new Ucid(jobId);
	}

	internal Ucid(ulong jobId)
		: this(jobId, 0, 0)
	{
		m_jobId = jobId;
		m_groupId = 0;
		m_itemId = 0;
	}

	internal Ucid(ulong jobId, short groupId)
		: this(jobId, groupId, 0)
	{
	}

	internal Ucid(ulong jobId, short groupId, int itemId)
	{
		m_jobId = jobId;
		m_groupId = groupId;
		m_itemId = itemId;
	}

	public override string ToString()
	{
		return ((Guid)this).ToString();
	}

	public static explicit operator Ucid(Guid guid)
	{
		byte[] array = guid.ToByteArray();
		Ucid result = new Ucid
		{
			m_jobId = array[6]
		};
		result.m_jobId <<= 56;
		result.m_jobId |= array.ReadUIntBE(9, 7);
		result.m_groupId = (short)(array.ReadUIntLE(4, 2) & 0x7FFF);
		result.m_itemId = (int)(array.ReadUIntLE(0, 4) & 0xFFFFFF);
		return result;
	}

	public static explicit operator Guid(Ucid ucid)
	{
		return new Guid(ucid.m_itemId, ucid.m_groupId, (short)(0x1000 | (ucid.m_jobId >> 56)), 128, (byte)((ucid.m_jobId >> 48) & 0xFF), (byte)((ucid.m_jobId >> 40) & 0xFF), (byte)((ucid.m_jobId >> 32) & 0xFF), (byte)((ucid.m_jobId >> 24) & 0xFF), (byte)((ucid.m_jobId >> 16) & 0xFF), (byte)((ucid.m_jobId >> 8) & 0xFF), (byte)(ucid.m_jobId & 0xFF));
	}

	string IFormattable.ToString(string format, IFormatProvider formatProvider)
	{
		if (string.Equals(format, "T", StringComparison.Ordinal))
		{
			return ToString();
		}
		return ((Guid)this).ToString(format, formatProvider);
	}

	int IComparable.CompareTo(object obj)
	{
		if (obj == null)
		{
			return 1;
		}
		if (!(obj is Ucid) && !(obj is Guid))
		{
			throw new ArgumentException(string.Empty, "obj");
		}
		Ucid other = (Ucid)obj;
		return ((IComparable<Ucid>)this).CompareTo(other);
	}

	int IComparable<Guid>.CompareTo(Guid otherGuid)
	{
		Ucid other = (Ucid)otherGuid;
		return ((IComparable<Ucid>)this).CompareTo(other);
	}

	int IComparable<Ucid>.CompareTo(Ucid other)
	{
		if (m_jobId != other.m_jobId)
		{
			return m_jobId.CompareTo(other.m_jobId);
		}
		if (m_groupId != other.m_groupId)
		{
			return m_groupId.CompareTo(other.m_groupId);
		}
		return m_itemId.CompareTo(other.m_itemId);
	}

	bool IEquatable<Guid>.Equals(Guid otherGuid)
	{
		Ucid other = (Ucid)otherGuid;
		return ((IEquatable<Ucid>)this).Equals(other);
	}

	bool IEquatable<Ucid>.Equals(Ucid other)
	{
		return Equals(other);
	}

	public override bool Equals(object obj)
	{
		if (!(obj is Ucid) && !(obj is Guid))
		{
			return false;
		}
		Ucid other = (Ucid)obj;
		return ((IEquatable<Ucid>)this).Equals(other);
	}

	public static bool operator ==(Ucid ucid1, Ucid ucid2)
	{
		return ucid1.Equals(ucid2);
	}

	public static bool operator !=(Ucid ucid1, Ucid ucid2)
	{
		return !ucid1.Equals(ucid2);
	}

	public bool Equals(Ucid other)
	{
		if (m_jobId == other.m_jobId && m_groupId == other.m_groupId)
		{
			return m_itemId == other.m_itemId;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((Guid)this).GetHashCode();
	}
}
