using System.Collections.ObjectModel;

namespace Microsoft.OData.UriParser;

public abstract class LambdaNode : SingleValueNode
{
	private readonly Collection<RangeVariable> rangeVariables;

	private readonly RangeVariable currentRangeVariable;

	public Collection<RangeVariable> RangeVariables => rangeVariables;

	public RangeVariable CurrentRangeVariable => currentRangeVariable;

	public SingleValueNode Body { get; set; }

	public CollectionNode Source { get; set; }

	protected LambdaNode(Collection<RangeVariable> rangeVariables)
		: this(rangeVariables, null)
	{
	}

	protected LambdaNode(Collection<RangeVariable> rangeVariables, RangeVariable currentRangeVariable)
	{
		this.rangeVariables = rangeVariables;
		this.currentRangeVariable = currentRangeVariable;
	}
}
