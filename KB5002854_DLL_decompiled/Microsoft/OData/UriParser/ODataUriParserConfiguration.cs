using System;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class ODataUriParserConfiguration
{
	private ODataUrlKeyDelimiter urlKeyDelimiter;

	private ODataUriResolver uriResolver;

	public ODataUriParserSettings Settings { get; private set; }

	public IEdmModel Model { get; private set; }

	public IServiceProvider Container { get; private set; }

	public ODataUrlKeyDelimiter UrlKeyDelimiter
	{
		get
		{
			return urlKeyDelimiter;
		}
		set
		{
			ExceptionUtils.CheckArgumentNotNull(value, "UrlKeyDelimiter");
			urlKeyDelimiter = value;
		}
	}

	public Func<string, BatchReferenceSegment> BatchReferenceCallback { get; set; }

	public ParseDynamicPathSegment ParseDynamicPathSegmentFunc { get; set; }

	internal bool EnableCaseInsensitiveUriFunctionIdentifier
	{
		get
		{
			return Resolver.EnableCaseInsensitive;
		}
		set
		{
			Resolver.EnableCaseInsensitive = value;
		}
	}

	internal bool EnableNoDollarQueryOptions { get; set; }

	internal bool EnableUriTemplateParsing { get; set; }

	internal ParameterAliasValueAccessor ParameterAliasValueAccessor { get; set; }

	internal ODataUriResolver Resolver
	{
		get
		{
			return uriResolver;
		}
		set
		{
			ExceptionUtils.CheckArgumentNotNull(value, "Resolver");
			uriResolver = value;
		}
	}

	public ODataUriParserConfiguration(IEdmModel model, IServiceProvider container)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
		Model = model;
		Container = container;
		Resolver = ODataUriResolver.GetUriResolver(container);
		urlKeyDelimiter = ODataUrlKeyDelimiter.GetODataUrlKeyDelimiter(container);
		if (Container == null)
		{
			Settings = new ODataUriParserSettings();
		}
		else
		{
			Settings = Container.GetRequiredService<ODataUriParserSettings>();
		}
		EnableUriTemplateParsing = false;
		EnableCaseInsensitiveUriFunctionIdentifier = false;
	}

	internal ODataUriParserConfiguration(IEdmModel model)
		: this(model, null)
	{
	}
}
