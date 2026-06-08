using System;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

[Serializable]
public class RefinerSpec
{
	public string NormalizedName { get; set; }

	public string ResultName { get; set; }

	public string NormalizedSpec { get; set; }

	public override string ToString()
	{
		return NormalizedSpec;
	}
}
