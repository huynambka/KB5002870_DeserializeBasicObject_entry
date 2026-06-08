using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

[DataContract]
public class FixedFormatSettings : ConversionSettings
{
	[DataMember]
	private PublishOption m_publishOption;

	[DataMember]
	private uint m_startSlide;

	[DataMember]
	private uint m_endSlide;

	[DataMember]
	public bool OptimizeForMinimumSize { get; set; }

	[DataMember]
	public bool UseVerticalOrder { get; set; }

	[DataMember]
	public bool FrameSlides { get; set; }

	[DataMember]
	public bool IncludeHiddenSlides { get; set; }

	[DataMember]
	public bool IncludeDocumentProperties { get; set; }

	[DataMember]
	public bool IncludeDocumentStructureTags { get; set; }

	[DataMember]
	public bool UsePdfA { get; set; }

	[DataMember]
	public bool BitmapUnembeddableFonts { get; set; }

	public FixedFormatSettings()
		: this(PublishOption.Default)
	{
	}

	public FixedFormatSettings(PublishOption option)
	{
		if (option < PublishOption.Default || option > PublishOption.Handout9)
		{
			throw new ArgumentOutOfRangeException("option");
		}
		m_publishOption = option;
	}

	public FixedFormatSettings(PublishOption option, uint startSlide, uint endSlide)
		: this(option)
	{
		if (startSlide == 0)
		{
			throw new ArgumentOutOfRangeException("startSlide");
		}
		if (endSlide < startSlide)
		{
			throw new ArgumentOutOfRangeException("endSlide");
		}
		m_startSlide = startSlide;
		m_endSlide = endSlide;
	}

	internal override Dictionary<string, string> ToDictionary()
	{
		return new Dictionary<string, string>
		{
			{
				"UseEPaperOptions",
				true.ToString(CultureInfo.InvariantCulture)
			},
			{
				"AutoPrintOnFileOpen",
				false.ToString(CultureInfo.InvariantCulture)
			},
			{
				"OptimizeForMinimumSize",
				OptimizeForMinimumSize.ToString(CultureInfo.InvariantCulture)
			},
			{
				"StartSlide",
				m_startSlide.ToString("D", NumberFormatInfo.InvariantInfo)
			},
			{
				"EndSlide",
				m_endSlide.ToString("D", NumberFormatInfo.InvariantInfo)
			},
			{
				"PublishOption",
				checked((uint)m_publishOption).ToString("D", NumberFormatInfo.InvariantInfo)
			},
			{
				"UseVerticalOrder",
				UseVerticalOrder.ToString(CultureInfo.InvariantCulture)
			},
			{
				"FrameSlides",
				FrameSlides.ToString(CultureInfo.InvariantCulture)
			},
			{
				"IncludeHiddenSlides",
				IncludeHiddenSlides.ToString(CultureInfo.InvariantCulture)
			},
			{
				"IncludeComments",
				false.ToString(CultureInfo.InvariantCulture)
			},
			{
				"IncludeDocumentProperties",
				IncludeDocumentProperties.ToString(CultureInfo.InvariantCulture)
			},
			{
				"IncludeDocumentStructureTags",
				IncludeDocumentStructureTags.ToString(CultureInfo.InvariantCulture)
			},
			{
				"UsePdfA",
				UsePdfA.ToString(CultureInfo.InvariantCulture)
			},
			{
				"BitmapUnembeddableFonts",
				BitmapUnembeddableFonts.ToString(CultureInfo.InvariantCulture)
			}
		};
	}
}
