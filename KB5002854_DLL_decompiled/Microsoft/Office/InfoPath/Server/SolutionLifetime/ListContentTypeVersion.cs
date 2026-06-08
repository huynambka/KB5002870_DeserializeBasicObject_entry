using System;
using System.Globalization;
using System.Text;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal sealed class ListContentTypeVersion : IBinarySerializable
{
	internal static class SharePointStrings
	{
		internal const string ListNameAttrib = "Name";

		internal const string ListDisplayNameAttrib = "DisplayName";

		internal const string ListTypeAttrib = "Type";

		internal const string WSSMaxLengthAttr = "MaxLength";

		internal const string WSSMinAttr = "Min";

		internal const string WSSMaxAttr = "Max";

		internal const string ListRequiredAttr = "Required";

		internal const string ListRichTextAttrib = "RichText";

		internal const string WSSRichTextModeAttr = "RichTextMode";

		internal const string WSSListAttribute = "List";

		internal const string WSSShowField = "ShowField";

		internal const string WSSUserSelectionScope = "UserSelectionScope";

		internal const string WSSFillinAttr = "FillInChoice";

		internal const string AutoGen_MetaProperty_Attr_Format = "Format";

		internal const string AutoGen_MetaProperty_Attr_Decimals = "Decimals";

		internal const string AutoGen_MetaProperty_Attr_Percentage = "Percentage";

		internal const string AutoGen_MetaProperty_Attr_LCID = "LCID";

		internal const string ListReadOnlyAttr = "ReadOnly";

		internal const string ListFormatAttr = "Format";

		internal const string ListAppendOnlyAttr = "AppendOnly";

		internal const string ChoicesNodeXPath = "./*[local-name()='CHOICES']/*[local-name()='CHOICE']";

		internal const string ChoiceFieldDefaultXPath = "./*[local-name()='Default']";

		internal const string FieldHashStringFormat = "{0}:{1}\r\n";

		internal const string CarriageReturnLineFeed = "\r\n";
	}

	private string _listVersion;

	internal static string[] FieldAttributes = new string[19]
	{
		"Name", "Type", "MaxLength", "Min", "Max", "Required", "RichText", "RichTextMode", "List", "ShowField",
		"UserSelectionScope", "FillInChoice", "Format", "Decimals", "Percentage", "LCID", "ReadOnly", "Format", "AppendOnly"
	};

	internal static string[] FieldNodes = new string[2] { "./*[local-name()='Default']", "./*[local-name()='CHOICES']/*[local-name()='CHOICE']" };

	internal ListContentTypeVersion(SPContentType contentType)
	{
		_listVersion = ComputeHashVersion(contentType);
	}

	internal ListContentTypeVersion(string version)
	{
		_listVersion = version;
	}

	internal ListContentTypeVersion()
	{
	}

	internal ListContentTypeVersion(EnhancedBinaryReader reader)
	{
		Deserialize(reader);
	}

	private static string ComputeHashVersion(SPContentType contentType)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		safeXmlDocument.SafeLoadXml(contentType.Fields.SchemaXml);
		string cTVersionHashForList = GetCTVersionHashForList(safeXmlDocument.CreateNavigator());
		string text = DataAdapterEmail.EncodeID(cTVersionHashForList, makeUpperCase: false);
		ULS.SendTraceTag(1831953274u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Version computed for content type {0} ({1}) = {2}", contentType.Name, contentType.Id, text);
		return text;
	}

	public override bool Equals(object other)
	{
		if (other is ListContentTypeVersion listContentTypeVersion)
		{
			return _listVersion.Equals(listContentTypeVersion._listVersion, StringComparison.Ordinal);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _listVersion.GetHashCode();
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteStringOrNull(_listVersion);
	}

	internal void Deserialize(EnhancedBinaryReader reader)
	{
		_listVersion = reader.ReadStringOrNull();
	}

	internal static string GetCTVersionHashTextForField(XPathNavigator field)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string[] fieldAttributes = FieldAttributes;
		foreach (string text in fieldAttributes)
		{
			string attribute = field.GetAttribute(text, string.Empty);
			if (!string.IsNullOrEmpty(attribute))
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}:{1}\r\n", new object[2] { text, attribute });
			}
		}
		string[] fieldNodes = FieldNodes;
		foreach (string xpath in fieldNodes)
		{
			XPathNodeIterator xPathNodeIterator = field.Select(xpath);
			foreach (XPathNavigator item in xPathNodeIterator)
			{
				stringBuilder.Append(item.Value.Trim());
			}
			stringBuilder.Append("\r\n");
		}
		stringBuilder.Append("\r\n");
		return stringBuilder.ToString();
	}

	internal static string GetCTVersionHashForList(XPathNavigator fields)
	{
		XPathNavigator xPathNavigator = fields.Clone();
		if (!xPathNavigator.MoveToChild(XPathNodeType.Element))
		{
			return string.Empty;
		}
		if (!xPathNavigator.MoveToChild(XPathNodeType.Element))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		do
		{
			stringBuilder.Append(GetCTVersionHashTextForField(xPathNavigator));
		}
		while (xPathNavigator.MoveToNext(XPathNodeType.Element));
		return stringBuilder.ToString();
	}
}
