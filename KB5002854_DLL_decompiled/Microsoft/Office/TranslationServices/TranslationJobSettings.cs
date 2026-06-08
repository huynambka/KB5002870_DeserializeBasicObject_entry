using System;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;

namespace Microsoft.Office.TranslationServices;

[DataContract(Namespace = "http://schemas.microsoft.com/office/server/translation/2010/11/translationJobSettings")]
internal sealed class TranslationJobSettings
{
	internal delegate bool IsExtensionSupportedDelegate(string extension);

	internal delegate int GetMaxFileSizeDelegate(string extension);

	internal delegate void ReceiveSetting(string name, IConvertible value);

	private SaveBehavior? m_outputSaveBehavior;

	private bool m_locked;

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

	[DataMember]
	public string TargetLanguage { get; set; }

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

	internal IsExtensionSupportedDelegate IsExtensionSupportedCallback { get; set; }

	internal GetMaxFileSizeDelegate GetMaxFileSizeCallback { get; set; }

	private void ThrowIfLocked()
	{
		if (m_locked)
		{
			throw new InvalidOperationException(ResourceHelper.GetString(LocStringId.OmConversionJobLocked));
		}
	}

	internal void EnumerateSettings(string outputFile, ReceiveSetting receiveSetting)
	{
		receiveSetting("outputFile", outputFile);
		receiveSetting("lcid", CultureInfo.CurrentUICulture.LCID);
		receiveSetting("transLanguage", TargetLanguage);
	}

	internal bool IsExtensionSupported(string extension)
	{
		return IsExtensionSupportedCallback(extension);
	}

	internal int GetMaxFileSize(string extension)
	{
		return GetMaxFileSizeCallback(extension);
	}

	internal static TranslationJobSettings CreateFromXml(string xml)
	{
		using StringReader input = new StringReader(xml);
		using XmlReader reader = XmlReader.Create(input);
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(TranslationJobSettings));
		TranslationJobSettings translationJobSettings = (TranslationJobSettings)dataContractSerializer.ReadObject(reader);
		translationJobSettings.Locked = true;
		return translationJobSettings;
	}

	internal string ToXml()
	{
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Encoding = Encoding.Unicode;
		xmlWriterSettings.OmitXmlDeclaration = true;
		using (XmlWriter writer = XmlWriter.Create(stringWriter, xmlWriterSettings))
		{
			DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(TranslationJobSettings));
			dataContractSerializer.WriteObject(writer, this);
		}
		return stringWriter.ToString();
	}
}
