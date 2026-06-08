using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser.Aggregation;

namespace Microsoft.OData.UriParser;

public sealed class ODataUriParser
{
	private readonly ODataUriParserConfiguration configuration;

	private readonly Uri serviceRoot;

	private readonly Uri uri;

	private readonly List<CustomQueryOptionToken> queryOptions;

	private IDictionary<string, string> queryOptionDic;

	private IList<KeyValuePair<string, string>> customQueryOptions;

	private ODataQueryOptionParser queryOptionParser;

	private ODataPath odataPath;

	private EntityIdSegment entityIdSegment;

	public ODataUriParserSettings Settings => configuration.Settings;

	public IEdmModel Model => configuration.Model;

	public IServiceProvider Container => configuration.Container;

	public Uri ServiceRoot => serviceRoot;

	public ODataUrlKeyDelimiter UrlKeyDelimiter
	{
		get
		{
			return configuration.UrlKeyDelimiter;
		}
		set
		{
			configuration.UrlKeyDelimiter = value;
		}
	}

	public Func<string, BatchReferenceSegment> BatchReferenceCallback
	{
		get
		{
			return configuration.BatchReferenceCallback;
		}
		set
		{
			configuration.BatchReferenceCallback = value;
		}
	}

	public bool EnableNoDollarQueryOptions
	{
		get
		{
			return configuration.EnableNoDollarQueryOptions;
		}
		set
		{
			configuration.EnableNoDollarQueryOptions = value;
		}
	}

	public bool EnableUriTemplateParsing
	{
		get
		{
			return configuration.EnableUriTemplateParsing;
		}
		set
		{
			configuration.EnableUriTemplateParsing = value;
		}
	}

	public ODataUriResolver Resolver
	{
		get
		{
			return configuration.Resolver;
		}
		set
		{
			configuration.Resolver = value;
		}
	}

	public ParseDynamicPathSegment ParseDynamicPathSegmentFunc
	{
		get
		{
			return configuration.ParseDynamicPathSegmentFunc;
		}
		set
		{
			configuration.ParseDynamicPathSegmentFunc = value;
		}
	}

	public IDictionary<string, SingleValueNode> ParameterAliasNodes
	{
		get
		{
			if (ParameterAliasValueAccessor == null)
			{
				Initialize();
			}
			return ParameterAliasValueAccessor.ParameterAliasValueNodesCached;
		}
	}

	public IList<KeyValuePair<string, string>> CustomQueryOptions
	{
		get
		{
			if (customQueryOptions == null)
			{
				InitQueryOptionDic();
			}
			return customQueryOptions;
		}
	}

	internal ParameterAliasValueAccessor ParameterAliasValueAccessor
	{
		get
		{
			return configuration.ParameterAliasValueAccessor;
		}
		set
		{
			configuration.ParameterAliasValueAccessor = value;
		}
	}

	public ODataUriParser(IEdmModel model, Uri serviceRoot, Uri uri)
		: this(model, serviceRoot, uri, null)
	{
	}

	public ODataUriParser(IEdmModel model, Uri serviceRoot, Uri uri, IServiceProvider container)
	{
		ExceptionUtils.CheckArgumentNotNull(uri, "uri");
		if (serviceRoot == null)
		{
			throw new ODataException(Strings.UriParser_NeedServiceRootForThisOverload);
		}
		if (!serviceRoot.IsAbsoluteUri)
		{
			throw new ODataException(Strings.UriParser_UriMustBeAbsolute(serviceRoot));
		}
		configuration = new ODataUriParserConfiguration(model, container);
		this.serviceRoot = UriUtils.EnsureTaillingSlash(serviceRoot);
		this.uri = (uri.IsAbsoluteUri ? uri : UriUtils.UriToAbsoluteUri(ServiceRoot, uri));
		queryOptions = QueryOptionUtils.ParseQueryOptions(this.uri);
	}

	public ODataUriParser(IEdmModel model, Uri relativeUri)
		: this(model, relativeUri, (IServiceProvider)null)
	{
	}

	public ODataUriParser(IEdmModel model, Uri relativeUri, IServiceProvider container)
	{
		ExceptionUtils.CheckArgumentNotNull(relativeUri, "relativeUri");
		if (relativeUri.IsAbsoluteUri)
		{
			throw new ODataException(Strings.UriParser_RelativeUriMustBeRelative);
		}
		configuration = new ODataUriParserConfiguration(model, container);
		uri = relativeUri;
		queryOptions = QueryOptionUtils.ParseQueryOptions(UriUtils.CreateMockAbsoluteUri(uri));
	}

	public ODataPath ParsePath()
	{
		Initialize();
		return odataPath;
	}

	public FilterClause ParseFilter()
	{
		Initialize();
		return queryOptionParser.ParseFilter();
	}

	public OrderByClause ParseOrderBy()
	{
		Initialize();
		return queryOptionParser.ParseOrderBy();
	}

	public SelectExpandClause ParseSelectAndExpand()
	{
		Initialize();
		return queryOptionParser.ParseSelectAndExpand();
	}

	public EntityIdSegment ParseEntityId()
	{
		if (entityIdSegment != null)
		{
			return entityIdSegment;
		}
		InitQueryOptionDic();
		string value = null;
		if (!Resolver.EnableCaseInsensitive)
		{
			if (!queryOptionDic.TryGetValue("$id", out value))
			{
				return null;
			}
		}
		else
		{
			List<KeyValuePair<string, string>> list = queryOptionDic.Where((KeyValuePair<string, string> pair) => string.Equals("$id", pair.Key, StringComparison.OrdinalIgnoreCase)).ToList();
			if (list.Count == 0)
			{
				return null;
			}
			if (list.Count != 1)
			{
				throw new ODataException(Strings.QueryOptionUtils_QueryParameterMustBeSpecifiedOnce("$id"));
			}
			value = list.First().Value;
		}
		Uri uri = new Uri(value, UriKind.RelativeOrAbsolute);
		if (!uri.IsAbsoluteUri)
		{
			if (!this.uri.IsAbsoluteUri)
			{
				Uri uri2 = UriUtils.CreateMockAbsoluteUri();
				Uri uri3 = new Uri(UriUtils.CreateMockAbsoluteUri(this.uri), uri);
				uri = uri2.MakeRelativeUri(uri3);
			}
			else
			{
				uri = new Uri(this.uri, uri);
			}
		}
		entityIdSegment = new EntityIdSegment(uri);
		return entityIdSegment;
	}

	public long? ParseTop()
	{
		Initialize();
		return queryOptionParser.ParseTop();
	}

	public long? ParseSkip()
	{
		Initialize();
		return queryOptionParser.ParseSkip();
	}

	public bool? ParseCount()
	{
		Initialize();
		return queryOptionParser.ParseCount();
	}

	public SearchClause ParseSearch()
	{
		Initialize();
		return queryOptionParser.ParseSearch();
	}

	public ApplyClause ParseApply()
	{
		Initialize();
		return queryOptionParser.ParseApply();
	}

	public string ParseSkipToken()
	{
		Initialize();
		return queryOptionParser.ParseSkipToken();
	}

	public string ParseDeltaToken()
	{
		Initialize();
		return queryOptionParser.ParseDeltaToken();
	}

	public ODataUri ParseUri()
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmModel>(configuration.Model, "model");
		ExceptionUtils.CheckArgumentNotNull(uri, "uri");
		ODataPath path = ParsePath();
		SelectExpandClause selectAndExpand = ParseSelectAndExpand();
		FilterClause filter = ParseFilter();
		OrderByClause orderByClause = ParseOrderBy();
		SearchClause search = ParseSearch();
		ApplyClause apply = ParseApply();
		long? top = ParseTop();
		long? skip = ParseSkip();
		bool? queryCount = ParseCount();
		string skipToken = ParseSkipToken();
		string deltaToken = ParseDeltaToken();
		List<QueryNode> list = new List<QueryNode>();
		ODataUri oDataUri = new ODataUri(ParameterAliasValueAccessor, path, list, selectAndExpand, filter, orderByClause, search, apply, skip, top, queryCount);
		oDataUri.ServiceRoot = serviceRoot;
		oDataUri.SkipToken = skipToken;
		oDataUri.DeltaToken = deltaToken;
		return oDataUri;
	}

	private ODataPath ParsePathImplementation()
	{
		Uri uri = this.uri;
		ExceptionUtils.CheckArgumentNotNull(uri, "pathUri");
		UriPathParser uriPathParser = null;
		uriPathParser = ((Container != null) ? Container.GetService<UriPathParser>() : new UriPathParser(Settings));
		ICollection<string> segments = uriPathParser.ParsePathIntoSegments(uri, ServiceRoot);
		return ODataPathFactory.BindPath(segments, configuration);
	}

	private void Initialize()
	{
		if (odataPath == null)
		{
			if (ParameterAliasValueAccessor == null)
			{
				ParameterAliasValueAccessor = new ParameterAliasValueAccessor(queryOptions.GetParameterAliases());
			}
			odataPath = ParsePathImplementation();
			InitQueryOptionDic();
			queryOptionParser = new ODataQueryOptionParser(Model, odataPath, queryOptionDic)
			{
				Configuration = configuration
			};
		}
	}

	private void InitQueryOptionDic()
	{
		if (queryOptionDic != null)
		{
			return;
		}
		queryOptionDic = new Dictionary<string, string>(StringComparer.Ordinal);
		customQueryOptions = new List<KeyValuePair<string, string>>();
		if (queryOptions == null)
		{
			return;
		}
		foreach (CustomQueryOptionToken queryOption in queryOptions)
		{
			string name = queryOption.Name;
			if (name == null)
			{
				continue;
			}
			string text = ((EnableNoDollarQueryOptions && !queryOption.Name.StartsWith("$", StringComparison.Ordinal)) ? ("$" + name) : name);
			if (IsODataQueryOption(text))
			{
				if (queryOptionDic.ContainsKey(text))
				{
					throw new ODataException(Strings.QueryOptionUtils_QueryParameterMustBeSpecifiedOnce(EnableNoDollarQueryOptions ? string.Format(CultureInfo.InvariantCulture, "${0}/{0}", new object[1] { text.TrimStart('$') }) : text));
				}
				queryOptionDic.Add(text, queryOption.Value);
			}
			else
			{
				customQueryOptions.Add(new KeyValuePair<string, string>(name, queryOption.Value));
			}
		}
	}

	private bool IsODataQueryOption(string optionName)
	{
		string key;
		if ((key = (Resolver.EnableCaseInsensitive ? optionName.ToLowerInvariant() : optionName)) != null)
		{
			if (_003CPrivateImplementationDetails_003E_007BBADE09B3_002D0956_002D4582_002DB57E_002DC6A244CDE27F_007D._0024_0024method0x600117e_002D1 == null)
			{
				_003CPrivateImplementationDetails_003E_007BBADE09B3_002D0956_002D4582_002DB57E_002DC6A244CDE27F_007D._0024_0024method0x600117e_002D1 = new Dictionary<string, int>(13)
				{
					{ "$filter", 0 },
					{ "$apply", 1 },
					{ "$orderby", 2 },
					{ "$select", 3 },
					{ "$expand", 4 },
					{ "$skip", 5 },
					{ "$skiptoken", 6 },
					{ "$deltatoken", 7 },
					{ "$id", 8 },
					{ "$top", 9 },
					{ "$count", 10 },
					{ "$format", 11 },
					{ "$search", 12 }
				};
			}
			if (_003CPrivateImplementationDetails_003E_007BBADE09B3_002D0956_002D4582_002DB57E_002DC6A244CDE27F_007D._0024_0024method0x600117e_002D1.TryGetValue(key, out var value))
			{
				switch (value)
				{
				case 0:
				case 1:
				case 2:
				case 3:
				case 4:
				case 5:
				case 6:
				case 7:
				case 8:
				case 9:
				case 10:
				case 11:
				case 12:
					return true;
				}
			}
		}
		return false;
	}
}
