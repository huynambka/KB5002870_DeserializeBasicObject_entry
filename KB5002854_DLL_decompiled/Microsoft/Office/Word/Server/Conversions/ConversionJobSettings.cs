using System;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;
using Microsoft.Office.Word.Server.Service;

namespace Microsoft.Office.Word.Server.Conversions;

[DataContract(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/conversionJobSettings")]
public sealed class ConversionJobSettings
{
	internal delegate void ReceiveSetting(string name, IConvertible value);

	private RevisionState? m_revisionState;

	private MarkupTypes? m_markupView;

	private NumeralFormat? m_numeralFormat;

	private bool? m_updateFields;

	private bool? m_embedFonts;

	private bool? m_subsetEmbeddedFonts;

	private bool? m_doNotEmbedSystemFonts;

	private CompatibilityMode? m_compatMode;

	private bool? m_addThumbnail;

	private FixedFormatSettings m_fixedFormatSettings;

	private SaveFormat? m_outputFormat;

	private SaveBehavior? m_outputSaveBehavior;

	private string m_defaultLanguageId;

	private bool m_locked;

	[DataMember(EmitDefaultValue = false)]
	internal string DefaultLanguageId
	{
		get
		{
			return m_defaultLanguageId;
		}
		set
		{
			ThrowIfLocked();
			CultureInfo defaultLanguage = ((!string.IsNullOrEmpty(value)) ? new CultureInfo(value) : null);
			DefaultLanguage = defaultLanguage;
		}
	}

	[DataMember]
	public RevisionState RevisionState
	{
		get
		{
			return m_revisionState ?? RevisionState.FinalShowingMarkup;
		}
		set
		{
			ThrowIfLocked();
			m_revisionState = value;
		}
	}

	[DataMember]
	public MarkupTypes MarkupView
	{
		get
		{
			return m_markupView ?? (MarkupTypes.Comments | MarkupTypes.Ink | MarkupTypes.Text | MarkupTypes.Formatting);
		}
		set
		{
			ThrowIfLocked();
			m_markupView = value;
		}
	}

	[DataMember]
	public NumeralFormat NumeralFormat
	{
		get
		{
			return m_numeralFormat ?? NumeralFormat.Arabic;
		}
		set
		{
			ThrowIfLocked();
			m_numeralFormat = value;
		}
	}

	[DataMember]
	public bool UpdateFields
	{
		get
		{
			return m_updateFields ?? false;
		}
		set
		{
			ThrowIfLocked();
			m_updateFields = value;
		}
	}

	public CultureInfo DefaultLanguage
	{
		get
		{
			if (string.IsNullOrEmpty(m_defaultLanguageId))
			{
				return null;
			}
			return new CultureInfo(m_defaultLanguageId);
		}
		set
		{
			ThrowIfLocked();
			if (value == null)
			{
				m_defaultLanguageId = null;
			}
			else
			{
				m_defaultLanguageId = value.Name;
			}
		}
	}

	[DataMember]
	public bool EmbedFonts
	{
		get
		{
			return m_embedFonts ?? false;
		}
		set
		{
			ThrowIfLocked();
			m_embedFonts = value;
		}
	}

	[DataMember]
	public bool SubsetEmbeddedFonts
	{
		get
		{
			return m_subsetEmbeddedFonts ?? false;
		}
		set
		{
			ThrowIfLocked();
			m_subsetEmbeddedFonts = value;
		}
	}

	[DataMember]
	public bool DoNotEmbedSystemFonts
	{
		get
		{
			return m_doNotEmbedSystemFonts ?? true;
		}
		set
		{
			ThrowIfLocked();
			m_doNotEmbedSystemFonts = !value;
		}
	}

	[DataMember]
	public CompatibilityMode CompatibilityMode
	{
		get
		{
			return m_compatMode ?? CompatibilityMode.MaintainCurrentSetting;
		}
		set
		{
			ThrowIfLocked();
			m_compatMode = value;
		}
	}

	[DataMember]
	public bool AddThumbnail
	{
		get
		{
			return m_addThumbnail ?? false;
		}
		set
		{
			ThrowIfLocked();
			m_addThumbnail = value;
		}
	}

	[DataMember(EmitDefaultValue = false)]
	public FixedFormatSettings FixedFormatSettings
	{
		get
		{
			if (m_fixedFormatSettings == null)
			{
				m_fixedFormatSettings = new FixedFormatSettings(m_locked);
			}
			return m_fixedFormatSettings;
		}
		private set
		{
			m_fixedFormatSettings = value;
		}
	}

	[DataMember(EmitDefaultValue = false)]
	public SaveFormat OutputFormat
	{
		get
		{
			return m_outputFormat ?? SaveFormat.Automatic;
		}
		set
		{
			ThrowIfLocked();
			m_outputFormat = value;
		}
	}

	[DataMember]
	public SaveBehavior OutputSaveBehavior
	{
		get
		{
			return m_outputSaveBehavior ?? SaveBehavior.AppendIfPossible;
		}
		set
		{
			ThrowIfLocked();
			m_outputSaveBehavior = value;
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
			if (m_fixedFormatSettings != null)
			{
				m_fixedFormatSettings.Locked = value;
			}
		}
	}

	private void ThrowIfLocked()
	{
		if (m_locked)
		{
			throw new InvalidOperationException(ResourceHelper.GetString(LocStringId.OmConversionJobLocked));
		}
	}

	internal void EnumerateSettings(string outputFile, ReceiveSetting receiveSetting)
	{
		receiveSetting("WordServicesConversion", true);
		receiveSetting("outputFile", outputFile);
		receiveSetting("wordRevisionState", (int)RevisionState);
		receiveSetting("wordMarkupView", (int)MarkupView);
		receiveSetting("wordNumeralFormat", (int)NumeralFormat);
		receiveSetting("wordUpdateFields", UpdateFields);
		if (DefaultLanguage != null)
		{
			receiveSetting("wordDefaultLanguage", DefaultLanguage.LCID);
			receiveSetting("lcid", DefaultLanguage.LCID);
		}
		else
		{
			receiveSetting("lcid", CultureInfo.CurrentUICulture.LCID);
		}
		receiveSetting("wordEmbedFonts", EmbedFonts);
		receiveSetting("wordSubsetEmbeddedFonts", SubsetEmbeddedFonts);
		receiveSetting("wordDoNotIncludeSystemFonts", DoNotEmbedSystemFonts);
		receiveSetting("wordCompatibilityMode", (int)CompatibilityMode);
		receiveSetting("wordAddThumbnail", AddThumbnail);
		receiveSetting("wordFixedFormatOutputQuality", (int)FixedFormatSettings.OutputQuality);
		receiveSetting("wordFixedFormatBookmarks", (int)FixedFormatSettings.Bookmarks);
		receiveSetting("wordFixedFormatIncludeDocumentProperties", FixedFormatSettings.IncludeDocumentProperties);
		receiveSetting("wordFixedFormatIncludeDocumentStructure", FixedFormatSettings.IncludeDocumentStructure);
		receiveSetting("wordFixedFormatUsePDFA", FixedFormatSettings.UsePDFA);
		receiveSetting("wordFixedFormatBitmapEmbeddedFonts", FixedFormatSettings.BitmapEmbeddedFonts);
		receiveSetting("wordBalloonState", (int)FixedFormatSettings.BalloonState);
		SaveFormat saveFormat = OutputFormat;
		if (saveFormat == SaveFormat.Automatic)
		{
			receiveSetting("wordSaveFormatAutomatic", true);
			saveFormat = WordServiceFormats.GetSaveFormatFromExtension(Path.GetExtension(outputFile));
		}
		receiveSetting("wordSaveFormat", (int)saveFormat);
		receiveSetting("wordSaveBehavior", (int)OutputSaveBehavior);
	}

	internal static ConversionJobSettings CreateFromXml(string xml)
	{
		using StringReader input = new StringReader(xml);
		using XmlReader reader = XmlReader.Create(input);
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(ConversionJobSettings));
		ConversionJobSettings conversionJobSettings = (ConversionJobSettings)dataContractSerializer.ReadObject(reader);
		conversionJobSettings.Locked = true;
		return conversionJobSettings;
	}

	internal string ToXml()
	{
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Encoding = Encoding.Unicode;
		xmlWriterSettings.OmitXmlDeclaration = true;
		using (XmlWriter writer = XmlWriter.Create(stringWriter, xmlWriterSettings))
		{
			DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(ConversionJobSettings));
			dataContractSerializer.WriteObject(writer, this);
		}
		return stringWriter.ToString();
	}
}
