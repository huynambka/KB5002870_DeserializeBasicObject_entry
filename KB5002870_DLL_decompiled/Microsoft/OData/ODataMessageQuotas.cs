namespace Microsoft.OData;

public sealed class ODataMessageQuotas
{
	private int maxPartsPerBatch;

	private int maxOperationsPerChangeset;

	private int maxNestingDepth;

	private long maxReceivedMessageSize;

	public int MaxPartsPerBatch
	{
		get
		{
			return maxPartsPerBatch;
		}
		set
		{
			ExceptionUtils.CheckIntegerNotNegative(value, "MaxPartsPerBatch");
			maxPartsPerBatch = value;
		}
	}

	public int MaxOperationsPerChangeset
	{
		get
		{
			return maxOperationsPerChangeset;
		}
		set
		{
			ExceptionUtils.CheckIntegerNotNegative(value, "MaxOperationsPerChangeset");
			maxOperationsPerChangeset = value;
		}
	}

	public int MaxNestingDepth
	{
		get
		{
			return maxNestingDepth;
		}
		set
		{
			ExceptionUtils.CheckIntegerPositive(value, "MaxNestingDepth");
			maxNestingDepth = value;
		}
	}

	public long MaxReceivedMessageSize
	{
		get
		{
			return maxReceivedMessageSize;
		}
		set
		{
			ExceptionUtils.CheckLongPositive(value, "MaxReceivedMessageSize");
			maxReceivedMessageSize = value;
		}
	}

	public ODataMessageQuotas()
	{
		maxPartsPerBatch = 100;
		maxOperationsPerChangeset = 1000;
		maxNestingDepth = 100;
		maxReceivedMessageSize = 1048576L;
	}

	public ODataMessageQuotas(ODataMessageQuotas other)
	{
		ExceptionUtils.CheckArgumentNotNull(other, "other");
		maxPartsPerBatch = other.maxPartsPerBatch;
		maxOperationsPerChangeset = other.maxOperationsPerChangeset;
		maxNestingDepth = other.maxNestingDepth;
		maxReceivedMessageSize = other.maxReceivedMessageSize;
	}
}
