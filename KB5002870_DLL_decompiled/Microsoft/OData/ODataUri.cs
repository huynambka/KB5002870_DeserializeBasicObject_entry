using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.OData.UriParser;
using Microsoft.OData.UriParser.Aggregation;

namespace Microsoft.OData;

public sealed class ODataUri
{
	private static readonly Uri MetadataSegment = new Uri("$metadata", UriKind.Relative);

	private Uri serviceRoot;

	public Uri RequestUri { get; set; }

	public Uri ServiceRoot
	{
		get
		{
			return serviceRoot;
		}
		set
		{
			if (value == null)
			{
				serviceRoot = null;
				MetadataDocumentUri = null;
				return;
			}
			if (!value.IsAbsoluteUri)
			{
				throw new ODataException(Strings.WriterValidationUtils_MessageWriterSettingsServiceDocumentUriMustBeNullOrAbsolute(UriUtils.UriToString(value)));
			}
			serviceRoot = UriUtils.EnsureTaillingSlash(value);
			MetadataDocumentUri = new Uri(serviceRoot, MetadataSegment);
		}
	}

	public IDictionary<string, SingleValueNode> ParameterAliasNodes
	{
		get
		{
			if (ParameterAliasValueAccessor == null)
			{
				return null;
			}
			return ParameterAliasValueAccessor.ParameterAliasValueNodesCached;
		}
	}

	public ODataPath Path { get; set; }

	public IEnumerable<QueryNode> CustomQueryOptions { get; set; }

	public SelectExpandClause SelectAndExpand { get; set; }

	public FilterClause Filter { get; set; }

	public OrderByClause OrderBy { get; set; }

	public SearchClause Search { get; set; }

	public ApplyClause Apply { get; set; }

	public long? Skip { get; set; }

	public long? Top { get; set; }

	public bool? QueryCount { get; set; }

	public string SkipToken { get; set; }

	public string DeltaToken { get; set; }

	internal Uri MetadataDocumentUri { get; private set; }

	internal ParameterAliasValueAccessor ParameterAliasValueAccessor { get; set; }

	public ODataUri()
	{
		IDictionary<string, string> parameterAliasValueExpressions = new Dictionary<string, string>(StringComparer.Ordinal);
		ParameterAliasValueAccessor = new ParameterAliasValueAccessor(parameterAliasValueExpressions);
	}

	internal ODataUri(ParameterAliasValueAccessor parameterAliasValueAccessor, ODataPath path, IEnumerable<QueryNode> customQueryOptions, SelectExpandClause selectAndExpand, FilterClause filter, OrderByClause orderby, SearchClause search, ApplyClause apply, long? skip, long? top, bool? queryCount)
	{
		ParameterAliasValueAccessor = parameterAliasValueAccessor;
		Path = path;
		CustomQueryOptions = new ReadOnlyCollection<QueryNode>(customQueryOptions.ToList());
		SelectAndExpand = selectAndExpand;
		Filter = filter;
		OrderBy = orderby;
		Search = search;
		Apply = apply;
		Skip = skip;
		Top = top;
		QueryCount = queryCount;
	}

	public ODataUri Clone()
	{
		ODataUri oDataUri = new ODataUri();
		oDataUri.RequestUri = RequestUri;
		oDataUri.serviceRoot = ServiceRoot;
		oDataUri.MetadataDocumentUri = MetadataDocumentUri;
		oDataUri.ParameterAliasValueAccessor = ParameterAliasValueAccessor;
		oDataUri.Path = Path;
		oDataUri.CustomQueryOptions = CustomQueryOptions;
		oDataUri.SelectAndExpand = SelectAndExpand;
		oDataUri.Apply = Apply;
		oDataUri.Filter = Filter;
		oDataUri.OrderBy = OrderBy;
		oDataUri.Search = Search;
		oDataUri.Skip = Skip;
		oDataUri.Top = Top;
		oDataUri.QueryCount = QueryCount;
		oDataUri.SkipToken = SkipToken;
		oDataUri.DeltaToken = DeltaToken;
		return oDataUri;
	}
}
