using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DocumentPIData : Dictionary<DocumentPIAttribute, string>
{
	private static Dictionary<string, DocumentPIAttribute> DocumentPIAttributesLookup = CreateDocumentPIAttributesLookup();

	private static Dictionary<DocumentPIAttribute, string> DocumentPIAttributesPrintMap = CreateDocumentPIAttributesPrintMap();

	private static Version SupportedFileFormatVersion = new Version(1, 0, 0, 0);

	private static Version SupportedPIVersion = new Version(1, 0, 0, 0);

	private Dictionary<string, string> _unkownAttributes;

	private string _progId;

	private string _versionProgId;

	private bool _isFileAttachmentPresent;

	internal string ProgId => _progId;

	internal bool IsFileAttachmentPresent
	{
		get
		{
			return _isFileAttachmentPresent;
		}
		set
		{
			_isFileAttachmentPresent = value;
		}
	}

	internal string VersionProgId
	{
		get
		{
			return _versionProgId;
		}
		set
		{
			_versionProgId = value;
		}
	}

	private static Dictionary<string, DocumentPIAttribute> CreateDocumentPIAttributesLookup()
	{
		Dictionary<string, DocumentPIAttribute> dictionary = new Dictionary<string, DocumentPIAttribute>(StringComparer.Ordinal);
		dictionary.Add("href", DocumentPIAttribute.Url);
		dictionary.Add("name", DocumentPIAttribute.Urn);
		dictionary.Add("solutionVersion", DocumentPIAttribute.SolutionVersion);
		dictionary.Add("productVersion", DocumentPIAttribute.ProductVersion);
		dictionary.Add("PIVersion", DocumentPIAttribute.PIVersion);
		dictionary.Add("language", DocumentPIAttribute.Language);
		dictionary.Add("initialView", DocumentPIAttribute.InitialView);
		dictionary.Add("fileFormatVersion", DocumentPIAttribute.FileFormatVersion);
		return dictionary;
	}

	private static Dictionary<DocumentPIAttribute, string> CreateDocumentPIAttributesPrintMap()
	{
		Dictionary<DocumentPIAttribute, string> dictionary = new Dictionary<DocumentPIAttribute, string>(EnumComparer.IntValue(DocumentPIAttribute.Url));
		dictionary.Add(DocumentPIAttribute.Url, "href");
		dictionary.Add(DocumentPIAttribute.Urn, "name");
		dictionary.Add(DocumentPIAttribute.SolutionVersion, "solutionVersion");
		dictionary.Add(DocumentPIAttribute.ProductVersion, "productVersion");
		dictionary.Add(DocumentPIAttribute.PIVersion, "PIVersion");
		dictionary.Add(DocumentPIAttribute.Language, "language");
		dictionary.Add(DocumentPIAttribute.InitialView, "initialView");
		dictionary.Add(DocumentPIAttribute.FileFormatVersion, "fileFormatVersion");
		return dictionary;
	}

	private DocumentPIData()
	{
		_unkownAttributes = new Dictionary<string, string>(StringComparer.Ordinal);
	}

	internal static bool TryParse(XmlDocument document, out DocumentPIData piData)
	{
		XmlAttributeCollection xmlAttributeCollection = ParseProcessingInstruction("processing-instruction('mso-infoPathSolution')", document);
		if (xmlAttributeCollection == null)
		{
			piData = null;
			return false;
		}
		piData = new DocumentPIData();
		foreach (XmlAttribute item in xmlAttributeCollection)
		{
			string name = item.Name;
			if (DocumentPIAttributesLookup.TryGetValue(name, out var value))
			{
				piData.Add(value, item.Value);
			}
			else
			{
				piData._unkownAttributes.Add(name, item.Value);
			}
		}
		XmlAttributeCollection xmlAttributeCollection2 = ParseProcessingInstruction("processing-instruction('mso-application')", document);
		if (xmlAttributeCollection2 != null)
		{
			XmlNode namedItem = xmlAttributeCollection2.GetNamedItem("progid");
			if (namedItem != null)
			{
				piData._progId = namedItem.Value;
			}
			XmlNode namedItem2 = xmlAttributeCollection2.GetNamedItem("versionProgid");
			if (namedItem2 != null)
			{
				piData._versionProgId = namedItem2.Value;
			}
		}
		piData._isFileAttachmentPresent = IsFileAttachmentPIPresent(document);
		return true;
	}

	private static XmlAttributeCollection ParseProcessingInstruction(string processingInstructionXPath, XmlDocument document)
	{
		XmlNode xmlNode;
		if (document is InfoPathXmlDocument)
		{
			using (new InfoPathXmlDocument.InternalBehaviorPermitted(document, permitInternalBehavior: true))
			{
				xmlNode = document.SelectSingleNode(processingInstructionXPath);
			}
		}
		else
		{
			xmlNode = document.SelectSingleNode(processingInstructionXPath);
		}
		if (xmlNode == null)
		{
			return null;
		}
		string xml = "<data " + xmlNode.Value + "/>";
		SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		try
		{
			safeXmlDocument.SafeLoadXml(xml);
		}
		catch (XmlException)
		{
			ULS.SendTraceTag(1831889507u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Could not parse processing instruction");
			return null;
		}
		return safeXmlDocument.DocumentElement.Attributes;
	}

	internal static bool IsFileAttachmentPIPresent(XmlDocument document)
	{
		string xpath = "processing-instruction('mso-infoPath-file-attachment-present')";
		XmlNode xmlNode;
		if (document is InfoPathXmlDocument)
		{
			using (new InfoPathXmlDocument.InternalBehaviorPermitted(document, permitInternalBehavior: true))
			{
				xmlNode = document.SelectSingleNode(xpath);
			}
		}
		else
		{
			xmlNode = document.SelectSingleNode(xpath);
		}
		if (xmlNode == null)
		{
			return false;
		}
		return true;
	}

	internal void Write(XmlDocument document)
	{
		SetMsoApplication(EnsureProcessingInstruction(document, "mso-application"));
		SetInfoPathSolution(EnsureProcessingInstruction(document, "mso-infoPathSolution"));
		if (_isFileAttachmentPresent)
		{
			EnsureProcessingInstruction(document, "mso-infoPath-file-attachment-present");
		}
		else
		{
			RemoveProcessingInstruction(document, "mso-infoPath-file-attachment-present");
		}
	}

	internal bool Validate(string xmlLocation, out InfoPathException error)
	{
		if (ContainsKey(DocumentPIAttribute.FileFormatVersion))
		{
			Version version = new Version(base[DocumentPIAttribute.FileFormatVersion]);
			if (version > SupportedFileFormatVersion)
			{
				error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.UnsupportedFileFormatVersion, xmlLocation);
				return false;
			}
		}
		if (ContainsKey(DocumentPIAttribute.PIVersion))
		{
			Version version2 = new Version(base[DocumentPIAttribute.PIVersion]);
			if (version2 > SupportedPIVersion)
			{
				error = new InfoPathLocalizedException(InfoPathResourceManager.Ids.UnsupportedFileFormatVersion, xmlLocation);
				return false;
			}
		}
		error = null;
		return true;
	}

	private static XmlNode EnsureProcessingInstruction(XmlDocument document, string piName)
	{
		XmlNode xmlNode;
		using (new InfoPathXmlDocument.InternalBehaviorPermitted(document, permitInternalBehavior: true))
		{
			xmlNode = document.SelectSingleNode("processing-instruction('" + piName + "')");
		}
		if (xmlNode != null)
		{
			return xmlNode;
		}
		xmlNode = document.CreateProcessingInstruction(piName, "");
		XmlNode documentElement = document.DocumentElement;
		if (documentElement != null)
		{
			document.InsertBefore(xmlNode, documentElement);
		}
		return xmlNode;
	}

	private static void RemoveProcessingInstruction(XmlDocument document, string piName)
	{
		XmlNode xmlNode;
		using (new InfoPathXmlDocument.InternalBehaviorPermitted(document, permitInternalBehavior: true))
		{
			xmlNode = document.SelectSingleNode("processing-instruction('" + piName + "')");
		}
		if (xmlNode != null)
		{
			document.RemoveChild(xmlNode);
		}
	}

	private void SetInfoPathSolution(XmlNode processingInstruction)
	{
		if (processingInstruction == null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool includeSeperator = false;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<DocumentPIAttribute, string> current = enumerator.Current;
				includeSeperator = AppendAttribute(DocumentPIAttributesPrintMap[current.Key], current.Value, includeSeperator, stringBuilder);
			}
		}
		foreach (KeyValuePair<string, string> unkownAttribute in _unkownAttributes)
		{
			includeSeperator = AppendAttribute(unkownAttribute.Key, unkownAttribute.Value, includeSeperator, stringBuilder);
		}
		processingInstruction.Value = stringBuilder.ToString();
	}

	private void SetMsoApplication(XmlNode processingInstruction)
	{
		if (processingInstruction != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string value = (string.IsNullOrEmpty(_progId) ? "InfoPath.Document" : _progId);
			AppendAttribute("progid", value, includeSeperator: false, stringBuilder);
			if (!string.IsNullOrEmpty(_versionProgId))
			{
				AppendAttribute("versionProgid", _versionProgId, includeSeperator: true, stringBuilder);
			}
			processingInstruction.Value = stringBuilder.ToString();
		}
	}

	private static bool AppendAttribute(string key, string value, bool includeSeperator, StringBuilder result)
	{
		if (SPHttpUtility.HtmlEncode(key) != key)
		{
			return includeSeperator;
		}
		if (includeSeperator)
		{
			result.Append(" ");
		}
		result.Append(key);
		result.Append("=\"");
		result.Append(SPHttpUtility.HtmlEncode(value));
		result.Append("\"");
		return true;
	}

	internal void SetValue(DocumentPIAttribute key, string value)
	{
		if (ContainsKey(key))
		{
			base[key] = value;
		}
		else
		{
			Add(key, value);
		}
	}
}
