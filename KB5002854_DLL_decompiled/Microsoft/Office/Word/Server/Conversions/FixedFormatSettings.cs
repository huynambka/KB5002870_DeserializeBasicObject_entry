using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Word.Server.Conversions;

[DataContract(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/conversionJobSettings")]
public sealed class FixedFormatSettings
{
	private FixedFormatQuality? m_outputQuality;

	private FixedFormatBookmark? m_bookmarks;

	private bool? m_includeDocumentProperties;

	private bool? m_includeDocumentStructure;

	private bool? m_usePDFA;

	private bool? m_bitmapEmbeddedFonts;

	private BalloonState? m_balloonState;

	private bool m_locked;

	[DataMember]
	public FixedFormatQuality OutputQuality
	{
		get
		{
			return m_outputQuality ?? FixedFormatQuality.Standard;
		}
		set
		{
			ThrowIfLocked();
			m_outputQuality = value;
		}
	}

	[DataMember]
	public FixedFormatBookmark Bookmarks
	{
		get
		{
			return m_bookmarks ?? FixedFormatBookmark.None;
		}
		set
		{
			ThrowIfLocked();
			m_bookmarks = value;
		}
	}

	[DataMember]
	public bool IncludeDocumentProperties
	{
		get
		{
			return m_includeDocumentProperties ?? true;
		}
		set
		{
			ThrowIfLocked();
			m_includeDocumentProperties = value;
		}
	}

	[DataMember]
	public bool IncludeDocumentStructure
	{
		get
		{
			return m_includeDocumentStructure ?? true;
		}
		set
		{
			ThrowIfLocked();
			m_includeDocumentStructure = value;
		}
	}

	[DataMember]
	public bool UsePDFA
	{
		get
		{
			return m_usePDFA ?? false;
		}
		set
		{
			ThrowIfLocked();
			m_usePDFA = value;
		}
	}

	[DataMember]
	public bool BitmapEmbeddedFonts
	{
		get
		{
			return m_bitmapEmbeddedFonts ?? true;
		}
		set
		{
			ThrowIfLocked();
			m_bitmapEmbeddedFonts = value;
		}
	}

	[DataMember]
	public BalloonState BalloonState
	{
		get
		{
			return m_balloonState ?? BalloonState.OnlyCommentsAndFormatting;
		}
		set
		{
			ThrowIfLocked();
			m_balloonState = value;
		}
	}

	internal bool Locked
	{
		get
		{
			return m_locked;
		}
		set
		{
			m_locked = value;
		}
	}

	private void ThrowIfLocked()
	{
		if (m_locked)
		{
			throw new InvalidOperationException(ResourceHelper.GetString(LocStringId.OmConversionJobLocked));
		}
	}

	internal FixedFormatSettings(bool locked)
	{
		m_locked = locked;
	}
}
