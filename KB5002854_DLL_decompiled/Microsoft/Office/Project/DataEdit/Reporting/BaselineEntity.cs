using System;

namespace Microsoft.Office.Project.DataEdit.Reporting;

internal class BaselineEntity
{
	private Guid m_entityUid;

	private int m_baselineNumber;

	internal Guid EntityUid => m_entityUid;

	internal int BaselineNumber => m_baselineNumber;

	public BaselineEntity(Guid entityUid, int baselineNumber)
	{
		m_entityUid = entityUid;
		m_baselineNumber = baselineNumber;
	}

	public static bool operator ==(BaselineEntity be1, BaselineEntity be2)
	{
		if (object.ReferenceEquals(be1, be2))
		{
			return true;
		}
		if ((object)be1 == null || (object)be2 == null)
		{
			return false;
		}
		if (be1.BaselineNumber == be2.BaselineNumber)
		{
			return be1.EntityUid == be2.EntityUid;
		}
		return false;
	}

	public static bool operator !=(BaselineEntity be1, BaselineEntity be2)
	{
		return !(be1 == be2);
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!(obj is BaselineEntity baselineEntity))
		{
			return false;
		}
		if (m_baselineNumber == baselineEntity.m_baselineNumber)
		{
			return m_entityUid == baselineEntity.m_entityUid;
		}
		return false;
	}

	public bool Equals(BaselineEntity be)
	{
		if ((object)be == null)
		{
			return false;
		}
		if (m_baselineNumber == be.m_baselineNumber)
		{
			return m_entityUid == be.m_entityUid;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (m_entityUid.GetHashCode() << 4) | m_baselineNumber;
	}
}
