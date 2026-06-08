namespace Microsoft.SharePoint.Linq;

internal class SPDataComparison : SPDataWhere
{
	public FieldRef Field { get; set; }

	public object Value { get; set; }

	public SPDataCompOp ComparisonOperator { get; set; }

	public SPDataComparison(SPDataCompOp comparisonOperator, FieldRef field, object value)
	{
		ComparisonOperator = comparisonOperator;
		Field = field;
		Value = value;
	}

	public override SPDataWhere Negate()
	{
		return ComparisonOperator switch
		{
			SPDataCompOp.Eq => new SPDataComparison(SPDataCompOp.Neq, Field, Value), 
			SPDataCompOp.Neq => new SPDataComparison(SPDataCompOp.Eq, Field, Value), 
			SPDataCompOp.Geq => new SPDataComparison(SPDataCompOp.Lt, Field, Value), 
			SPDataCompOp.Gt => new SPDataComparison(SPDataCompOp.Leq, Field, Value), 
			SPDataCompOp.Leq => new SPDataComparison(SPDataCompOp.Gt, Field, Value), 
			SPDataCompOp.Lt => new SPDataComparison(SPDataCompOp.Geq, Field, Value), 
			SPDataCompOp.IsNotNull => new SPDataComparison(SPDataCompOp.IsNull, Field, Value), 
			SPDataCompOp.IsNull => new SPDataComparison(SPDataCompOp.IsNotNull, Field, Value), 
			_ => null, 
		};
	}
}
