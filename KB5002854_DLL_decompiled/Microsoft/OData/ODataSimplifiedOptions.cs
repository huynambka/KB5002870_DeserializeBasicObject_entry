using System;

namespace Microsoft.OData;

public sealed class ODataSimplifiedOptions
{
	private static readonly ODataSimplifiedOptions DefaultOptions = new ODataSimplifiedOptions();

	public bool EnableParsingKeyAsSegmentUrl { get; set; }

	public bool EnableReadingKeyAsSegment { get; set; }

	public bool EnableReadingODataAnnotationWithoutPrefix { get; set; }

	public bool EnableWritingKeyAsSegment { get; set; }

	public bool EnableWritingODataAnnotationWithoutPrefix { get; set; }

	public ODataSimplifiedOptions()
	{
		EnableParsingKeyAsSegmentUrl = true;
		EnableReadingKeyAsSegment = false;
		EnableReadingODataAnnotationWithoutPrefix = false;
		EnableWritingKeyAsSegment = false;
		EnableWritingODataAnnotationWithoutPrefix = false;
	}

	public ODataSimplifiedOptions Clone()
	{
		ODataSimplifiedOptions oDataSimplifiedOptions = new ODataSimplifiedOptions();
		oDataSimplifiedOptions.CopyFrom(this);
		return oDataSimplifiedOptions;
	}

	internal static ODataSimplifiedOptions GetODataSimplifiedOptions(IServiceProvider container)
	{
		if (container == null)
		{
			return DefaultOptions;
		}
		return container.GetRequiredService<ODataSimplifiedOptions>();
	}

	private void CopyFrom(ODataSimplifiedOptions other)
	{
		ExceptionUtils.CheckArgumentNotNull(other, "other");
		EnableParsingKeyAsSegmentUrl = other.EnableParsingKeyAsSegmentUrl;
		EnableReadingKeyAsSegment = other.EnableReadingKeyAsSegment;
		EnableReadingODataAnnotationWithoutPrefix = other.EnableReadingODataAnnotationWithoutPrefix;
		EnableWritingKeyAsSegment = other.EnableWritingKeyAsSegment;
		EnableWritingODataAnnotationWithoutPrefix = other.EnableWritingODataAnnotationWithoutPrefix;
	}
}
