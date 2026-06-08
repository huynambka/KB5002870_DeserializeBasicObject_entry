using System;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.DocumentManagement.VideoSets;

internal class VideoSetTemplate
{
	internal const string nsVideoSetTemplate = "http://schemas.microsoft.com/office/videosets/videosettemplate";

	internal const string DefaultXPath = "//vst:VideoSetTemplate/";

	internal const string DefaultXML = "<vst:VideoSetTemplate xmlns:vst='http://schemas.microsoft.com/office/videosets/videosettemplate' />";

	internal const string DefaultPrefix = "vst";

	internal const string LastModifiedAttribute = "LastModified";

	private const string AllowExternalVideoXmlName = "AllowExternalVideo";

	private const string AllowExtractPreviewXmlName = "AllowExtractPreview";

	internal SPContentType ct;

	private string strXml = string.Empty;

	private DateTime lastModified = DateTime.MinValue;

	private bool allowExternalVideo;

	private bool allowExtractPreview;

	public bool AllowExternalVideo
	{
		get
		{
			return allowExternalVideo;
		}
		set
		{
			allowExternalVideo = value;
		}
	}

	public bool AllowExtractPreview
	{
		get
		{
			return allowExtractPreview;
		}
		set
		{
			allowExtractPreview = value;
		}
	}

	public VideoSetTemplate(SPContentType contentType)
	{
		ct = contentType;
		if (ct != null)
		{
			strXml = ct.XmlDocuments["http://schemas.microsoft.com/office/videosets/videosettemplate"];
		}
		else
		{
			strXml = string.Empty;
		}
		Initialize();
	}

	private void Initialize()
	{
		if (!string.IsNullOrEmpty(strXml))
		{
			XmlDocument xmlDocument = new XmlDocument();
			CommonUtility.LoadXmlString(xmlDocument, strXml);
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("vst", "http://schemas.microsoft.com/office/videosets/videosettemplate");
			allowExternalVideo = GetBooleanXmlElement(xmlDocument, xmlNamespaceManager, "AllowExternalVideo", defaultValue: true);
			allowExtractPreview = GetBooleanXmlElement(xmlDocument, xmlNamespaceManager, "AllowExtractPreview", defaultValue: true);
		}
		else
		{
			allowExternalVideo = true;
			allowExtractPreview = true;
		}
	}

	internal void Save()
	{
		XmlDocument xmlDocument = new XmlDocument();
		CommonUtility.LoadXmlString(xmlDocument, "<vst:VideoSetTemplate xmlns:vst='http://schemas.microsoft.com/office/videosets/videosettemplate' />");
		XmlElement documentElement = xmlDocument.DocumentElement;
		XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("LastModified");
		documentElement.Attributes.Append(xmlAttribute);
		lastModified = DateTime.UtcNow;
		xmlAttribute.Value = lastModified.ToString(CultureInfo.InvariantCulture);
		AddBooleanXmlElement(xmlDocument, documentElement, "AllowExternalVideo", allowExternalVideo);
		AddBooleanXmlElement(xmlDocument, documentElement, "AllowExtractPreview", allowExtractPreview);
		ct.XmlDocuments.Delete("http://schemas.microsoft.com/office/videosets/videosettemplate");
		ct.XmlDocuments.Add(xmlDocument);
	}

	internal void Update(bool bPushDown)
	{
		ct.Update(bPushDown, false);
	}

	internal static bool GetBooleanXmlElement(XmlDocument doc, XmlNamespaceManager nsmgr, string name, bool defaultValue)
	{
		CommonUtilities.ConfirmNotNull((object)doc, "XmlDocument");
		CommonUtilities.ConfirmNotNullOrEmptyString(name, "name");
		XmlNode xmlNode = doc.SelectSingleNode("//vst:VideoSetTemplate/" + name, nsmgr);
		if (xmlNode == null)
		{
			return defaultValue;
		}
		return bool.TrueString.Equals(xmlNode.InnerText, StringComparison.Ordinal);
	}

	internal static void AddBooleanXmlElement(XmlDocument doc, XmlElement element, string name, bool value)
	{
		CommonUtilities.ConfirmNotNull((object)doc, "XmlDocument");
		CommonUtilities.ConfirmNotNullOrEmptyString(name, "name");
		XmlNode xmlNode = doc.CreateNode(XmlNodeType.Element, name, null);
		xmlNode.InnerText = (value ? bool.TrueString : bool.FalseString);
		element.AppendChild(xmlNode);
	}
}
