using System;

namespace Microsoft.OData;

public sealed class ODataUrlKeyDelimiter
{
	private static readonly ODataUrlKeyDelimiter slashDelimiter = new ODataUrlKeyDelimiter(enablekeyAsSegment: true);

	private static readonly ODataUrlKeyDelimiter parenthesesDelimiter = new ODataUrlKeyDelimiter(enablekeyAsSegment: false);

	private readonly bool enableKeyAsSegment;

	public static ODataUrlKeyDelimiter Parentheses => parenthesesDelimiter;

	public static ODataUrlKeyDelimiter Slash => slashDelimiter;

	internal bool EnableKeyAsSegment => enableKeyAsSegment;

	private ODataUrlKeyDelimiter(bool enablekeyAsSegment)
	{
		enableKeyAsSegment = enablekeyAsSegment;
	}

	internal static ODataUrlKeyDelimiter GetODataUrlKeyDelimiter(IServiceProvider container)
	{
		if (!ODataSimplifiedOptions.GetODataSimplifiedOptions(container).EnableParsingKeyAsSegmentUrl)
		{
			return Parentheses;
		}
		return Slash;
	}
}
