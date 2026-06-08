using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

public struct FormulaFieldInfo : IEquatable<FormulaFieldInfo>
{
	public int EntityId { get; set; }

	public Guid NodeUid { get; set; }

	public uint FieldId { get; set; }

	public override int GetHashCode()
	{
		return EntityId.GetHashCode() ^ NodeUid.GetHashCode() ^ FieldId.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (!(obj is FormulaFieldInfo))
		{
			return false;
		}
		return Equals((FormulaFieldInfo)obj);
	}

	public bool Equals(FormulaFieldInfo other)
	{
		if (EntityId == other.EntityId && NodeUid.Equals(other.NodeUid))
		{
			return FieldId == other.FieldId;
		}
		return false;
	}

	public static bool operator ==(FormulaFieldInfo formulaFieldInfo1, FormulaFieldInfo formulaFieldInfo2)
	{
		return formulaFieldInfo1.Equals(formulaFieldInfo2);
	}

	public static bool operator !=(FormulaFieldInfo formulaFieldInfo1, FormulaFieldInfo formulaFieldInfo2)
	{
		return !formulaFieldInfo1.Equals(formulaFieldInfo2);
	}
}
