using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Translation;

internal sealed class ExportInferPayload : ExportPayload
{
	private const string LastItemProcessedXmlName = "LastItem";

	internal sealed override PayloadSubtype Subtype => PayloadSubtype.ExportInfer;

	internal int LastItemProcessed { get; set; }

	internal ExportInferPayload()
	{
	}

	internal ExportInferPayload(List<string> emailContacts, Guid tenantId, byte[] userCredentials, TranslationType translatorType, CultureInfo sourceLanguage, CultureInfo targetLanguage)
		: base(emailContacts, tenantId, userCredentials, translatorType, sourceLanguage, targetLanguage)
	{
		LastItemProcessed = 0;
	}

	internal sealed override string Serialize()
	{
		base.Serialize();
		XmlDocument xmlDocument = base.Doc;
		if (LastItemProcessed > 0)
		{
			XmlNode documentElement = xmlDocument.DocumentElement;
			XmlElement xmlElement = xmlDocument.CreateElement("LastItem");
			xmlElement.InnerText = LastItemProcessed.ToString(CultureInfo.InvariantCulture);
			documentElement.AppendChild(xmlElement);
		}
		return xmlDocument.InnerXml;
	}

	protected sealed override void Deserialize()
	{
		base.Deserialize();
		XmlDocument xmlDocument = base.Doc;
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("TranslationPayload/LastItem");
		if (xmlNodeList.Count == 1)
		{
			XmlNode xmlNode = xmlNodeList[0];
			int num = int.Parse(xmlNode.InnerText, CultureInfo.InvariantCulture);
			if (num > 0)
			{
				LastItemProcessed = num;
			}
		}
	}

	protected sealed override void EnsureValid()
	{
		base.EnsureValid();
	}
}
