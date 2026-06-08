using System;

namespace Microsoft.Office.Project.SvrDataEdit;

[Serializable]
internal struct LookupTableValueData
{
	private Guid ltGuid;

	private object ltValue;

	internal Guid LTGuid
	{
		get
		{
			return ltGuid;
		}
		set
		{
			ltGuid = value;
		}
	}

	internal object LTValue
	{
		get
		{
			return ltValue;
		}
		set
		{
			ltValue = value;
		}
	}

	internal LookupTableValueData(Guid ltGuid, object ltValue)
	{
		this.ltGuid = ltGuid;
		this.ltValue = ltValue;
	}

	public override string ToString()
	{
		if (ltValue == null)
		{
			return "null";
		}
		return ltValue.ToString();
	}

	public override bool Equals(object obj)
	{
		LookupTableValueData? lookupTableValueData = obj as LookupTableValueData?;
		if (!lookupTableValueData.HasValue)
		{
			return false;
		}
		if (LTGuid == lookupTableValueData.Value.LTGuid)
		{
			return object.Equals(LTValue, lookupTableValueData.Value.LTValue);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
