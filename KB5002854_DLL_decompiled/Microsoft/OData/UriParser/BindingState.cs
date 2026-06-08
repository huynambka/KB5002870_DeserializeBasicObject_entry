using System.Collections.Generic;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class BindingState
{
	private readonly ODataUriParserConfiguration configuration;

	private readonly Stack<RangeVariable> rangeVariables = new Stack<RangeVariable>();

	private RangeVariable implicitRangeVariable;

	private int BindingRecursionDepth;

	private List<CustomQueryOptionToken> queryOptions;

	private List<ODataPathSegment> parsedSegments = new List<ODataPathSegment>();

	internal IEdmModel Model => configuration.Model;

	internal ODataUriParserConfiguration Configuration => configuration;

	internal RangeVariable ImplicitRangeVariable
	{
		get
		{
			return implicitRangeVariable;
		}
		set
		{
			implicitRangeVariable = value;
		}
	}

	internal Stack<RangeVariable> RangeVariables => rangeVariables;

	internal List<CustomQueryOptionToken> QueryOptions
	{
		get
		{
			return queryOptions;
		}
		set
		{
			queryOptions = value;
		}
	}

	internal List<string> AggregatedPropertyNames { get; set; }

	internal List<ODataPathSegment> ParsedSegments => parsedSegments;

	internal BindingState(ODataUriParserConfiguration configuration)
	{
		ExceptionUtils.CheckArgumentNotNull(configuration, "configuration");
		this.configuration = configuration;
		BindingRecursionDepth = 0;
	}

	internal BindingState(ODataUriParserConfiguration configuration, List<ODataPathSegment> parsedSegments)
	{
		ExceptionUtils.CheckArgumentNotNull(configuration, "configuration");
		this.configuration = configuration;
		BindingRecursionDepth = 0;
		this.parsedSegments = parsedSegments;
	}

	internal void RecurseEnter()
	{
		BindingRecursionDepth++;
		if (BindingRecursionDepth > configuration.Settings.FilterLimit)
		{
			throw new ODataException(Strings.UriQueryExpressionParser_TooDeep);
		}
	}

	internal void RecurseLeave()
	{
		BindingRecursionDepth--;
	}
}
