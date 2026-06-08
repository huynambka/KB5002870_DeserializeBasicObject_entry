using System;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal sealed class XliffListItemHeader : XliffHeader
{
	internal const string WebIdNoteName = "webId";

	internal const string ListIdNoteName = "listId";

	internal const string SourceVersionNoteName = "sourceVersion";

	internal const string UrlNoteName = "url";

	internal override XliffHeaderType HeaderType => XliffHeaderType.ListItem;

	internal Guid WebId { get; private set; }

	internal Guid ListId { get; private set; }

	internal int SourceVersion { get; private set; }

	internal string Url { get; private set; }

	internal XliffListItemHeader()
	{
		SourceVersion = -1;
	}

	internal XliffListItemHeader(TranslationType translatorType, Guid packageGroupId, Guid webId, Guid listId, string url, int sourceVersion)
		: base(translatorType, packageGroupId)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(url, "url");
		WebId = webId;
		ListId = listId;
		Url = url;
		SourceVersion = sourceVersion;
	}

	internal sealed override void Deserialize(XmlNode node, XmlNamespaceManager nsmgr)
	{
		CommonUtilities.ConfirmNotNull((object)node, "node");
		CommonUtilities.ConfirmNotNull((object)nsmgr, "nsmgr");
		base.Deserialize(node, nsmgr);
		XmlNodeList xmlNodeList = node.SelectNodes("xliff:note", nsmgr);
		foreach (XmlNode item in xmlNodeList)
		{
			if (string.IsNullOrEmpty(item.InnerText))
			{
				continue;
			}
			char[] separator = new char[1] { '=' };
			string[] array = item.InnerText.Split(separator);
			if (array.Length != 2)
			{
				continue;
			}
			string text = array[0];
			string text2 = array[1];
			switch (text)
			{
			case "webId":
				WebId = XliffReader.ParseGuid(text2);
				break;
			case "listId":
				ListId = XliffReader.ParseGuid(text2);
				break;
			case "packageGroupId":
				base.TranslationPackageGroupId = XliffReader.ParseGuid(text2);
				break;
			case "url":
				Url = text2;
				break;
			case "sourceVersion":
				try
				{
					SourceVersion = Convert.ToInt32(text2, CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
				}
				break;
			}
		}
	}

	internal sealed override void Serialize(XmlWriter writer, XliffFile parent)
	{
		CommonUtilities.ConfirmNotNull((object)writer, "writer");
		CommonUtilities.ConfirmNotNull((object)parent, "parent");
		base.Serialize(writer, parent);
		writer.WriteElementString("note", "webId=" + WebId.ToString());
		writer.WriteElementString("note", "listId=" + ListId.ToString());
		writer.WriteElementString("note", "url=" + Url);
		writer.WriteElementString("note", "sourceVersion=" + Convert.ToString(SourceVersion, CultureInfo.InvariantCulture));
		writer.WriteEndElement();
	}

	internal sealed override void EnsureValidForExport()
	{
		base.EnsureValidForExport();
		if (WebId == Guid.Empty)
		{
			throw new InvalidOperationException();
		}
		if (ListId == Guid.Empty)
		{
			throw new InvalidOperationException();
		}
		if (string.IsNullOrEmpty(Url))
		{
			throw new InvalidOperationException();
		}
	}

	internal sealed override bool IsImportable()
	{
		if (WebId == Guid.Empty)
		{
			return false;
		}
		if (ListId == Guid.Empty)
		{
			return false;
		}
		return true;
	}
}
