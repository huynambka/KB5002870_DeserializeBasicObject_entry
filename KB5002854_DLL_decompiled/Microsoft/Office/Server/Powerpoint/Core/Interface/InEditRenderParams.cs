using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
[Serializable]
public sealed class InEditRenderParams : InBaseRenderParams
{
	private int m_thumbnailsPerImage = 1;

	private int m_firstSlideIndex;

	private int m_maxNumSlides = 256;

	private EditSlideId[] m_includedSlideIds;

	private EditSlideMasterId[] m_includedSlideMasterIds;

	private int m_firstThumbIndex;

	private int m_maxNumThumbs = 256;

	private bool m_fRenderMasterInfo;

	private bool m_fRenderTaskpaneAddin;

	private ushort m_clientWidth;

	private ushort m_clientHeight;

	private double m_devicePixelRatio = 1.0;

	private EditSlideId[] m_thumbnailIds;

	private bool m_isInHighContrastMode;

	private string m_clientColorSettings;

	private bool m_fRenderDuringBoot;

	private bool m_useWideSuggestionThumbs;

	private EditSlideId[] m_staticSlideImageIds;

	public int ThumbnailsPerImage
	{
		get
		{
			return m_thumbnailsPerImage;
		}
		set
		{
			m_thumbnailsPerImage = value;
		}
	}

	public int FirstSlideIndex
	{
		get
		{
			return m_firstSlideIndex;
		}
		set
		{
			m_firstSlideIndex = value;
		}
	}

	public int MaxNumSlides
	{
		get
		{
			return m_maxNumSlides;
		}
		set
		{
			m_maxNumSlides = value;
		}
	}

	public EditSlideId[] IncludedSlideIds
	{
		get
		{
			return m_includedSlideIds;
		}
		set
		{
			m_includedSlideIds = value;
		}
	}

	public EditSlideId[] ThumbnailIds
	{
		get
		{
			return m_thumbnailIds;
		}
		set
		{
			m_thumbnailIds = value;
		}
	}

	public EditSlideMasterId[] IncludedSlideMasterIds
	{
		get
		{
			return m_includedSlideMasterIds;
		}
		set
		{
			m_includedSlideMasterIds = value;
		}
	}

	public int FirstThumbIndex
	{
		get
		{
			return m_firstThumbIndex;
		}
		set
		{
			m_firstThumbIndex = value;
		}
	}

	public int MaxNumThumbs
	{
		get
		{
			return m_maxNumThumbs;
		}
		set
		{
			m_maxNumThumbs = value;
		}
	}

	public bool FRenderMasterInfo
	{
		get
		{
			return m_fRenderMasterInfo;
		}
		set
		{
			m_fRenderMasterInfo = value;
		}
	}

	public bool FRenderTaskpaneAddin
	{
		get
		{
			return m_fRenderTaskpaneAddin;
		}
		set
		{
			m_fRenderTaskpaneAddin = value;
		}
	}

	public ushort ClientWidth
	{
		get
		{
			return m_clientWidth;
		}
		set
		{
			m_clientWidth = value;
		}
	}

	public ushort ClientHeight
	{
		get
		{
			return m_clientHeight;
		}
		set
		{
			m_clientHeight = value;
		}
	}

	public double DevicePixelRatio
	{
		get
		{
			return m_devicePixelRatio;
		}
		set
		{
			m_devicePixelRatio = value;
		}
	}

	public bool IsInHighContrastMode
	{
		get
		{
			return m_isInHighContrastMode;
		}
		set
		{
			m_isInHighContrastMode = value;
		}
	}

	public string ClientColorSettings
	{
		get
		{
			return m_clientColorSettings;
		}
		set
		{
			m_clientColorSettings = value;
		}
	}

	public bool FRenderDuringBoot
	{
		get
		{
			return m_fRenderDuringBoot;
		}
		set
		{
			m_fRenderDuringBoot = value;
		}
	}

	public bool UseWideSuggestionThumbs
	{
		get
		{
			return m_useWideSuggestionThumbs;
		}
		set
		{
			m_useWideSuggestionThumbs = value;
		}
	}

	public EditSlideId[] StaticSlideImageIds
	{
		get
		{
			return m_staticSlideImageIds;
		}
		set
		{
			m_staticSlideImageIds = value;
		}
	}
}
