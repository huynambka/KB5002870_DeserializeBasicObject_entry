using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal sealed class ExportExplicitPayload : ExportPayload
{
	private const string ItemsXmlName = "Items";

	private const string ItemXmlName = "Item";

	internal sealed override PayloadSubtype Subtype => PayloadSubtype.ExportExplicit;

	internal List<int> ItemIds { get; private set; }

	internal ExportExplicitPayload()
	{
		ItemIds = new List<int>();
	}

	internal ExportExplicitPayload(List<string> emailContacts, Guid tenantId, byte[] userCredentials, TranslationType translatorType, CultureInfo sourceLanguage, CultureInfo targetLanguage, List<int> itemIds)
		: base(emailContacts, tenantId, userCredentials, translatorType, sourceLanguage, targetLanguage)
	{
		CommonUtilities.ConfirmNotNull((object)itemIds, "itemIds");
		if (itemIds.Count < 1)
		{
			throw new ArgumentOutOfRangeException("itemIds");
		}
		ItemIds = new List<int>(itemIds.Count);
		foreach (int itemId in itemIds)
		{
			if (!ItemIds.Contains(itemId))
			{
				ItemIds.Add(itemId);
			}
		}
		ItemIds.Sort();
	}

	internal sealed override string Serialize()
	{
		base.Serialize();
		XmlDocument xmlDocument = base.Doc;
		XmlNode documentElement = xmlDocument.DocumentElement;
		XmlElement xmlElement = xmlDocument.CreateElement("Items");
		documentElement.AppendChild(xmlElement);
		documentElement = xmlElement;
		ItemIds.Sort();
		foreach (int itemId in ItemIds)
		{
			xmlElement = xmlDocument.CreateElement("Item");
			xmlElement.InnerText = itemId.ToString(CultureInfo.InvariantCulture);
			documentElement.AppendChild(xmlElement);
		}
		return xmlDocument.InnerXml;
	}

	protected sealed override void Deserialize()
	{
		base.Deserialize();
		XmlDocument xmlDocument = base.Doc;
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("TranslationPayload/Items");
		if (xmlNodeList.Count != 1)
		{
			throw new InvalidOperationException();
		}
		XmlNode xmlNode = xmlNodeList[0];
		xmlNodeList = xmlNode.SelectNodes("Item");
		if (xmlNodeList.Count < 1)
		{
			throw new InvalidOperationException();
		}
		try
		{
			foreach (XmlNode item in xmlNodeList)
			{
				int num = int.Parse(item.InnerText, CultureInfo.InvariantCulture);
				if (num > 0 && !ItemIds.Contains(num))
				{
					ItemIds.Add(num);
				}
			}
			ItemIds.Sort();
		}
		catch
		{
			throw new InvalidOperationException();
		}
	}

	protected sealed override void EnsureValid()
	{
		base.EnsureValid();
		if (ItemIds.Count < 1)
		{
			throw new InvalidOperationException();
		}
		foreach (int itemId in ItemIds)
		{
			if (itemId < 1)
			{
				throw new InvalidOperationException();
			}
		}
	}
}
