using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("8427380C-755D-40c1-973E-4EBB6AD14F02")]
public sealed class OlapDataSource : DataSource
{
	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new OlapDataSource();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	public OlapDataSource()
	{
	}

	public OlapDataSource(string name, string id)
		: base(name, id)
	{
	}

	public OlapDataSource CopyTo(OlapDataSource obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public override DataSource Clone()
	{
		return CopyTo(new OlapDataSource());
	}

	internal override bool IsSyntacticallyValidID(string newValue, Type type, out string error)
	{
		return Utils.IsSyntacticallyValidID(newValue, type, out error);
	}

	internal override bool IsValidName(string newValue, Type type, ModelType modelType, int compatibilityLevel, NamedComponentCollection namedComponentCollection, out string error)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsValidName(newValue, type, modelType, compatibilityLevel, namedComponentCollection, out error);
	}
}
