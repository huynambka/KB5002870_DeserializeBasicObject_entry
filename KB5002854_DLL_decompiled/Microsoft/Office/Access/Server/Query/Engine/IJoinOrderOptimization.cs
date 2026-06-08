using System.Collections.Generic;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal interface IJoinOrderOptimization
{
	RestrictionQuality GetRestrictionQuality();

	void OptimizeJoinOrders();

	void UpdateSemiJoinFieldNames(ICollection<SemiJoinListContainer> semiJoinValueLists);
}
