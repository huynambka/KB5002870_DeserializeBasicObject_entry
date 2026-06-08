using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[Serializable]
public sealed class InPrintParams
{
	private string m_filePath;

	private long m_startSlide;

	private long m_endSlide;

	private int m_publishOption;

	private bool m_fUseEPaperOptions;

	private bool m_fPdf;

	private bool m_fMinimumSizeQuality;

	private bool m_fVerticalHandoutOrder;

	private bool m_fFrameSlides;

	private bool m_fIncludeComments;

	private bool m_fIncludeHiddenSlides;

	private bool m_fIncludeDocumentProperties;

	private bool m_fFlattenUnembeddableFonts;

	private bool m_fSavePdfA;

	private bool m_fIncludeTagging;

	private bool m_fAutoPrintOnFileOpen;

	private bool m_fUseNamedActionForAutoPrint;

	public string FilePath
	{
		get
		{
			return m_filePath;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				m_filePath = value;
				return;
			}
			throw new ArgumentNullException("value");
		}
	}

	public long StartSlide
	{
		get
		{
			return m_startSlide;
		}
		set
		{
			m_startSlide = value;
		}
	}

	public long EndSlide
	{
		get
		{
			return m_endSlide;
		}
		set
		{
			m_endSlide = value;
		}
	}

	public int PublishOption
	{
		get
		{
			return m_publishOption;
		}
		set
		{
			m_publishOption = value;
		}
	}

	public bool FUseEPaperOptions
	{
		get
		{
			return m_fUseEPaperOptions;
		}
		set
		{
			m_fUseEPaperOptions = value;
		}
	}

	public bool FPdf
	{
		get
		{
			return m_fPdf;
		}
		set
		{
			m_fPdf = value;
		}
	}

	public bool FMinimumSizeQuality
	{
		get
		{
			return m_fMinimumSizeQuality;
		}
		set
		{
			m_fMinimumSizeQuality = value;
		}
	}

	public bool FVerticalHandoutOrder
	{
		get
		{
			return m_fVerticalHandoutOrder;
		}
		set
		{
			m_fVerticalHandoutOrder = value;
		}
	}

	public bool FFrameSlides
	{
		get
		{
			return m_fFrameSlides;
		}
		set
		{
			m_fFrameSlides = value;
		}
	}

	public bool FIncludeComments
	{
		get
		{
			return m_fIncludeComments;
		}
		set
		{
			m_fIncludeComments = value;
		}
	}

	public bool FIncludeHiddenSlides
	{
		get
		{
			return m_fIncludeHiddenSlides;
		}
		set
		{
			m_fIncludeHiddenSlides = value;
		}
	}

	public bool FIncludeDocumentProperties
	{
		get
		{
			return m_fIncludeDocumentProperties;
		}
		set
		{
			m_fIncludeDocumentProperties = value;
		}
	}

	public bool FFlattenUnembeddableFonts
	{
		get
		{
			return m_fFlattenUnembeddableFonts;
		}
		set
		{
			m_fFlattenUnembeddableFonts = value;
		}
	}

	public bool FSavePdfA
	{
		get
		{
			return m_fSavePdfA;
		}
		set
		{
			m_fSavePdfA = value;
		}
	}

	public bool FIncludeTagging
	{
		get
		{
			return m_fIncludeTagging;
		}
		set
		{
			m_fIncludeTagging = value;
		}
	}

	public bool FAutoPrintOnFileOpen
	{
		get
		{
			return m_fAutoPrintOnFileOpen;
		}
		set
		{
			m_fAutoPrintOnFileOpen = value;
		}
	}

	public bool FUseNamedActionForAutoPrint
	{
		get
		{
			return m_fUseNamedActionForAutoPrint;
		}
		set
		{
			m_fUseNamedActionForAutoPrint = value;
		}
	}
}
