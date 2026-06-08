using System;
using AngleSharp.Css;

namespace AngleSharp.Dom.Css;

internal sealed class UrlPrefixFunction : DocumentFunction
{
	public UrlPrefixFunction(string url)
		: base(FunctionNames.UrlPrefix, url)
	{
	}

	public override bool Matches(Url url)
	{
		return url.Href.StartsWith(base.Data, StringComparison.OrdinalIgnoreCase);
	}
}
