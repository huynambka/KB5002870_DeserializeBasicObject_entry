using System.Collections.Generic;
using Microsoft.Ceres.SearchCore.GraphModel;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal class EdgeComparer : EqualityComparer<Edge>
{
	public override bool Equals(Edge x, Edge y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return ((Edge)(ref x)).Equals(y);
	}

	public unsafe override int GetHashCode(Edge obj)
	{
		return ((object)(*(Edge*)(&obj))/*cast due to .constrained prefix*/).GetHashCode();
	}
}
