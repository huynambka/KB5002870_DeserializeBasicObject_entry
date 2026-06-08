using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal sealed class ImportPayload : TranslationPayload
{
	private const string TranslatorNameXmlName = "TranslatorName";

	private const string LastItemProcessedXmlName = "LastItem";

	private const string TranslationJobIdXmlName = "TranslationJobId";

	private const string PackagesXmlName = "Packages";

	private const string PackageXmlName = "Package";

	internal sealed override PayloadSubtype Subtype => PayloadSubtype.Import;

	internal string TranslatorName { get; private set; }

	internal string LastFileProcessed { get; set; }

	internal Guid TranslationJobId { get; private set; }

	internal List<int> PackageIds { get; private set; }

	internal ImportPayload()
	{
		PackageIds = new List<int>();
	}

	internal ImportPayload(List<string> emailContacts, Guid tenantId, string translatorName, List<int> packageIds)
		: this(emailContacts, tenantId, translatorName, packageIds, Guid.Empty)
	{
	}

	internal ImportPayload(List<string> emailContacts, Guid tenantId, string translatorName, List<int> packageIds, Guid translationJobId)
		: base(emailContacts, tenantId)
	{
		CommonUtilities.ConfirmNotNull((object)packageIds, "packageIds");
		CommonUtilities.ConfirmNotNull((object)translationJobId, "translationJobId");
		if (packageIds.Count < 1)
		{
			throw new ArgumentOutOfRangeException("packageIds");
		}
		PackageIds = new List<int>(packageIds.Count);
		foreach (int packageId in packageIds)
		{
			if (!PackageIds.Contains(packageId))
			{
				PackageIds.Add(packageId);
			}
		}
		PackageIds.Sort();
		TranslatorName = translatorName;
		TranslationJobId = translationJobId;
		LastFileProcessed = null;
	}

	internal sealed override string Serialize()
	{
		base.Serialize();
		XmlDocument xmlDocument = base.Doc;
		XmlNode documentElement = xmlDocument.DocumentElement;
		XmlElement xmlElement = xmlDocument.CreateElement("TranslatorName");
		if (!string.IsNullOrEmpty(TranslatorName))
		{
			xmlElement.InnerText = TranslatorName;
			documentElement.AppendChild(xmlElement);
		}
		if (!string.IsNullOrWhiteSpace(LastFileProcessed))
		{
			xmlElement = xmlDocument.CreateElement("LastItem");
			xmlElement.InnerText = LastFileProcessed;
			documentElement.AppendChild(xmlElement);
		}
		if (TranslationJobId != Guid.Empty)
		{
			xmlElement = xmlDocument.CreateElement("TranslationJobId");
			xmlElement.InnerText = TranslationJobId.ToString();
			documentElement.AppendChild(xmlElement);
		}
		xmlElement = xmlDocument.CreateElement("Packages");
		documentElement.AppendChild(xmlElement);
		documentElement = xmlElement;
		PackageIds.Sort();
		foreach (int packageId in PackageIds)
		{
			xmlElement = xmlDocument.CreateElement("Package");
			xmlElement.InnerText = packageId.ToString(CultureInfo.InvariantCulture);
			documentElement.AppendChild(xmlElement);
		}
		return xmlDocument.InnerXml;
	}

	protected sealed override void Deserialize()
	{
		base.Deserialize();
		XmlDocument xmlDocument = base.Doc;
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("TranslationPayload/TranslatorName");
		if (xmlNodeList.Count > 1)
		{
			throw new InvalidOperationException();
		}
		if (xmlNodeList.Count == 1)
		{
			XmlNode xmlNode = xmlNodeList[0];
			TranslatorName = xmlNode.InnerText;
		}
		else
		{
			TranslatorName = string.Empty;
		}
		xmlNodeList = xmlDocument.SelectNodes("TranslationPayload/LastItem");
		if (xmlNodeList.Count > 1)
		{
			throw new InvalidOperationException();
		}
		if (xmlNodeList.Count == 1)
		{
			XmlNode xmlNode2 = xmlNodeList[0];
			LastFileProcessed = xmlNode2.InnerText;
		}
		else
		{
			LastFileProcessed = null;
		}
		xmlNodeList = xmlDocument.SelectNodes("TranslationPayload/TranslationJobId");
		if (xmlNodeList.Count > 1)
		{
			throw new InvalidOperationException();
		}
		if (xmlNodeList.Count == 1)
		{
			XmlNode xmlNode3 = xmlNodeList[0];
			TranslationJobId = Guid.Parse(xmlNode3.InnerText);
		}
		else
		{
			TranslationJobId = Guid.Empty;
		}
		xmlNodeList = xmlDocument.SelectNodes("TranslationPayload/Packages");
		if (xmlNodeList.Count != 1)
		{
			throw new InvalidOperationException();
		}
		XmlNode xmlNode4 = xmlNodeList[0];
		xmlNodeList = xmlNode4.SelectNodes("Package");
		if (xmlNodeList.Count < 1)
		{
			throw new InvalidOperationException();
		}
		try
		{
			foreach (XmlNode item in xmlNodeList)
			{
				int num = int.Parse(item.InnerText, CultureInfo.InvariantCulture);
				if (num > 0 && !PackageIds.Contains(num))
				{
					PackageIds.Add(num);
				}
			}
			PackageIds.Sort();
		}
		catch
		{
			throw new InvalidOperationException();
		}
	}

	protected sealed override void EnsureValid()
	{
		base.EnsureValid();
		if (PackageIds.Count < 1)
		{
			throw new InvalidOperationException();
		}
		foreach (int packageId in PackageIds)
		{
			if (packageId < 1)
			{
				throw new InvalidOperationException();
			}
		}
	}
}
