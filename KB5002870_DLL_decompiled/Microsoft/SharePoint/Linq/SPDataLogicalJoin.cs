namespace Microsoft.SharePoint.Linq;

internal class SPDataLogicalJoin : SPDataWhere
{
	public SPDataLogicalOp LogicalOperator { get; set; }

	public SPDataWhere First { get; set; }

	public SPDataWhere Second { get; set; }

	public SPDataLogicalJoin(SPDataLogicalOp logicalOperator, SPDataWhere first, SPDataWhere second)
	{
		LogicalOperator = logicalOperator;
		First = first;
		Second = second;
	}

	public override SPDataWhere Negate()
	{
		SPDataWhere sPDataWhere = First.Negate();
		SPDataWhere sPDataWhere2 = Second.Negate();
		if (sPDataWhere == null || sPDataWhere2 == null)
		{
			return null;
		}
		return new SPDataLogicalJoin((SPDataLogicalOp.And != LogicalOperator) ? SPDataLogicalOp.And : SPDataLogicalOp.Or, sPDataWhere, sPDataWhere2);
	}
}
