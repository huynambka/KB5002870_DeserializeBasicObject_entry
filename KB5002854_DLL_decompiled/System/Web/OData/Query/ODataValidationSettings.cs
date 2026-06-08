using System.Collections.ObjectModel;
using System.Web.Http;

namespace System.Web.OData.Query;

public class ODataValidationSettings
{
	private const int MinMaxSkip = 0;

	private const int MinMaxTop = 0;

	private const int MinMaxExpansionDepth = 0;

	private const int MinMaxNodeCount = 1;

	private const int MinMaxAnyAllExpressionDepth = 1;

	private const int MinMaxOrderByNodeCount = 1;

	internal const int DefaultMaxExpansionDepth = 2;

	private AllowedArithmeticOperators _allowedArithmeticOperators = AllowedArithmeticOperators.All;

	private AllowedFunctions _allowedFunctions = AllowedFunctions.AllFunctions;

	private AllowedLogicalOperators _allowedLogicalOperators = AllowedLogicalOperators.All;

	private AllowedQueryOptions _allowedQueryParameters = AllowedQueryOptions.Supported;

	private Collection<string> _allowedOrderByProperties = new Collection<string>();

	private int? _maxSkip;

	private int? _maxTop;

	private int _maxAnyAllExpressionDepth = 1;

	private int _maxNodeCount = 100;

	private int _maxExpansionDepth = 2;

	private int _maxOrderByNodeCount = 5;

	public AllowedArithmeticOperators AllowedArithmeticOperators
	{
		get
		{
			return _allowedArithmeticOperators;
		}
		set
		{
			if (value > AllowedArithmeticOperators.All || value < AllowedArithmeticOperators.None)
			{
				throw Error.InvalidEnumArgument("value", (int)value, typeof(AllowedArithmeticOperators));
			}
			_allowedArithmeticOperators = value;
		}
	}

	public AllowedFunctions AllowedFunctions
	{
		get
		{
			return _allowedFunctions;
		}
		set
		{
			if (value > AllowedFunctions.AllFunctions || value < AllowedFunctions.None)
			{
				throw Error.InvalidEnumArgument("value", (int)value, typeof(AllowedFunctions));
			}
			_allowedFunctions = value;
		}
	}

	public AllowedLogicalOperators AllowedLogicalOperators
	{
		get
		{
			return _allowedLogicalOperators;
		}
		set
		{
			if (value > AllowedLogicalOperators.All || value < AllowedLogicalOperators.None)
			{
				throw Error.InvalidEnumArgument("value", (int)value, typeof(AllowedLogicalOperators));
			}
			_allowedLogicalOperators = value;
		}
	}

	public Collection<string> AllowedOrderByProperties => _allowedOrderByProperties;

	public AllowedQueryOptions AllowedQueryOptions
	{
		get
		{
			return _allowedQueryParameters;
		}
		set
		{
			if (value > AllowedQueryOptions.All || value < AllowedQueryOptions.None)
			{
				throw Error.InvalidEnumArgument("value", (int)value, typeof(AllowedQueryOptions));
			}
			_allowedQueryParameters = value;
		}
	}

	public int MaxOrderByNodeCount
	{
		get
		{
			return _maxOrderByNodeCount;
		}
		set
		{
			if (value < 1)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 1);
			}
			_maxOrderByNodeCount = value;
		}
	}

	public int MaxAnyAllExpressionDepth
	{
		get
		{
			return _maxAnyAllExpressionDepth;
		}
		set
		{
			if (value < 1)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 1);
			}
			_maxAnyAllExpressionDepth = value;
		}
	}

	public int MaxNodeCount
	{
		get
		{
			return _maxNodeCount;
		}
		set
		{
			if (value < 1)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 1);
			}
			_maxNodeCount = value;
		}
	}

	public int? MaxSkip
	{
		get
		{
			return _maxSkip;
		}
		set
		{
			if (value.HasValue && value < 0)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 0);
			}
			_maxSkip = value;
		}
	}

	public int? MaxTop
	{
		get
		{
			return _maxTop;
		}
		set
		{
			if (value.HasValue && value < 0)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 0);
			}
			_maxTop = value;
		}
	}

	public int MaxExpansionDepth
	{
		get
		{
			return _maxExpansionDepth;
		}
		set
		{
			if (value < 0)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("value", value, 0);
			}
			_maxExpansionDepth = value;
		}
	}
}
