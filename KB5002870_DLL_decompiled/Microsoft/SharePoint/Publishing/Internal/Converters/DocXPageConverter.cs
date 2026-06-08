using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Xsl;

namespace Microsoft.SharePoint.Publishing.Internal.Converters;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class DocXPageConverter : BaseContentConverter
{
	public enum ScriptType
	{
		Latin,
		Complex,
		EastAsian
	}

	public delegate ScriptType GetWordTextClassification(char c);

	private class ListLevel
	{
		private string id;

		private uint startValue;

		private bool hasBeenIncremented;

		private uint counter;

		private string levelText;

		private string font;

		private bool isBullet;

		public string ID => id;

		public uint StartValue => startValue;

		public uint CurrentValue
		{
			get
			{
				if (!hasBeenIncremented)
				{
					IncrementCounter();
				}
				return counter;
			}
		}

		public string LevelText => levelText;

		public string Font => font;

		public bool IsBullet => isBullet;

		public ListLevel(XmlNode levelNode, XmlNamespaceManager nsm)
		{
			id = getAttributeValue(levelNode, "w:ilvl");
			XmlNode xmlNode = levelNode.SelectSingleNode("w:start", nsm);
			if (xmlNode != null)
			{
				string attributeValue = getAttributeValue(xmlNode, "w:val");
				if (!string.IsNullOrEmpty(attributeValue))
				{
					startValue = checked(System.Convert.ToUInt32(attributeValue, CultureInfo.InvariantCulture) - 1);
				}
				counter = startValue;
			}
			XmlNode xmlNode2 = levelNode.SelectSingleNode("w:lvlText", nsm);
			if (xmlNode2 != null)
			{
				levelText = getAttributeValue(xmlNode2, "w:val");
			}
			XmlNode xmlNode3 = levelNode.SelectSingleNode(".//w:rFonts", nsm);
			if (xmlNode3 != null)
			{
				font = getAttributeValue(xmlNode3, "w:hAnsi");
			}
			XmlNode xmlNode4 = levelNode.SelectSingleNode("w:numFmt", nsm);
			if (xmlNode4 != null)
			{
				string attributeValue2 = getAttributeValue(xmlNode4, "w:val");
				isBullet = string.Compare(attributeValue2, "bullet", StringComparison.OrdinalIgnoreCase) == 0;
			}
		}

		public ListLevel(ListLevel masterCopy)
		{
			id = masterCopy.ID;
			levelText = masterCopy.LevelText;
			startValue = masterCopy.StartValue;
			counter = startValue;
			font = masterCopy.Font;
			isBullet = masterCopy.IsBullet;
		}

		public void SetOverrides(XmlNode levelNode, XmlNamespaceManager nsm)
		{
			XmlNode xmlNode = levelNode.SelectSingleNode("w:start", nsm);
			if (xmlNode != null)
			{
				string attributeValue = getAttributeValue(xmlNode, "w:val");
				startValue = checked(System.Convert.ToUInt32(attributeValue, CultureInfo.InvariantCulture) - 1);
			}
			counter = startValue;
			XmlNode xmlNode2 = levelNode.SelectSingleNode("w:lvlText", nsm);
			if (xmlNode2 != null)
			{
				levelText = getAttributeValue(xmlNode2, "w:val");
			}
			XmlNode xmlNode3 = levelNode.SelectSingleNode("//w:rFonts", nsm);
			if (xmlNode3 != null)
			{
				font = getAttributeValue(xmlNode3, "w:hAnsi");
			}
			XmlNode xmlNode4 = levelNode.SelectSingleNode("w:numFmt", nsm);
			if (xmlNode4 != null)
			{
				string attributeValue2 = getAttributeValue(xmlNode4, "w:val");
				isBullet = string.Compare(attributeValue2, "bullet", StringComparison.OrdinalIgnoreCase) == 0;
			}
		}

		public void IncrementCounter()
		{
			hasBeenIncremented = true;
			checked
			{
				counter++;
			}
		}

		public void ResetCounter()
		{
			counter = startValue;
			hasBeenIncremented = false;
		}
	}

	private class AbstractListNumberingDefinition
	{
		private Dictionary<string, ListLevel> listLevels;

		private string linkedStyleId;

		private string abstractNumDefId;

		public string LinkedStyleId => linkedStyleId;

		public bool HasLinkedStyle => !string.IsNullOrEmpty(linkedStyleId);

		public string ID => abstractNumDefId;

		public Dictionary<string, ListLevel> ListLevels => listLevels;

		public int LevelCount
		{
			get
			{
				if (ListLevels != null)
				{
					return listLevels.Count;
				}
				return 0;
			}
		}

		public AbstractListNumberingDefinition(XmlNode abstractNumNode, XmlNamespaceManager nsm)
		{
			string attributeValue = getAttributeValue(abstractNumNode, "w:abstractNumId");
			if (!string.IsNullOrEmpty(attributeValue))
			{
				abstractNumDefId = attributeValue;
				readListLevelsFromAbsNode(abstractNumNode, nsm);
				XmlNode xmlNode = abstractNumNode.SelectSingleNode("./w:numStyleLink", nsm);
				if (xmlNode != null)
				{
					linkedStyleId = getAttributeValue(xmlNode, "w:val");
				}
			}
		}

		public void UpdateDefinitionFromLinkedStyle(XmlNode linkedNode, XmlNamespaceManager nsm)
		{
			if (HasLinkedStyle)
			{
				readListLevelsFromAbsNode(linkedNode, nsm);
			}
		}

		private void readListLevelsFromAbsNode(XmlNode absNumNode, XmlNamespaceManager nsm)
		{
			XmlNodeList xmlNodeList = absNumNode.SelectNodes("./w:lvl", nsm);
			if (listLevels == null)
			{
				listLevels = new Dictionary<string, ListLevel>(xmlNodeList.Count);
			}
			foreach (XmlNode item in xmlNodeList)
			{
				ListLevel listLevel = new ListLevel(item, nsm);
				listLevels[listLevel.ID] = listLevel;
			}
		}
	}

	private class ListNumberingDefinition
	{
		private AbstractListNumberingDefinition abstractListDefinition;

		private Dictionary<string, ListLevel> levels;

		private string listNumberId;

		public string ListNumberId => listNumberId;

		public ListNumberingDefinition(XmlNode numNode, XmlNamespaceManager nsm, Dictionary<string, AbstractListNumberingDefinition> abstractListDefinitions)
		{
			listNumberId = getAttributeValue(numNode, "w:numId");
			XmlNode xmlNode = numNode.SelectSingleNode("./w:abstractNumId", nsm);
			if (xmlNode == null)
			{
				return;
			}
			abstractListDefinition = abstractListDefinitions[getAttributeValue(xmlNode, "w:val")];
			levels = new Dictionary<string, ListLevel>(abstractListDefinition.LevelCount);
			foreach (KeyValuePair<string, ListLevel> listLevel in abstractListDefinition.ListLevels)
			{
				levels[listLevel.Key] = new ListLevel(listLevel.Value);
			}
			XmlNodeList xmlNodeList = numNode.SelectNodes("./w:lvlOverride", nsm);
			if (xmlNodeList == null)
			{
				return;
			}
			foreach (XmlNode item in xmlNodeList)
			{
				XmlNode xmlNode3 = item.SelectSingleNode("./w:lvl", nsm);
				if (xmlNode3 != null)
				{
					string attributeValue = getAttributeValue(xmlNode3, "w:ilvl");
					if (!string.IsNullOrEmpty(attributeValue))
					{
						levels[attributeValue].SetOverrides(xmlNode3, nsm);
					}
				}
			}
		}

		public void IncrementCounter(string level)
		{
			levels[level].IncrementCounter();
			checked
			{
				uint num = System.Convert.ToUInt32(level, CultureInfo.InvariantCulture) + 1;
				string key = num.ToString(CultureInfo.InvariantCulture);
				while (levels.ContainsKey(key))
				{
					levels[key].ResetCounter();
					num++;
					key = num.ToString(CultureInfo.InvariantCulture);
				}
			}
		}

		public string GetCurrentNumberString(string level)
		{
			string levelText = levels[level].LevelText;
			StringBuilder stringBuilder = new StringBuilder();
			string empty = string.Empty;
			checked
			{
				for (int i = 0; i < levelText.Length; i++)
				{
					empty = levelText.Substring(i, 1);
					if (string.CompareOrdinal(empty, "%") == 0)
					{
						if (i < levelText.Length - 1)
						{
							string value = levelText.Substring(i + 1, 1);
							uint num = System.Convert.ToUInt32(value, CultureInfo.InvariantCulture) - 1;
							stringBuilder.Append(levels[num.ToString(CultureInfo.InvariantCulture)].CurrentValue.ToString(CultureInfo.InvariantCulture));
							i++;
						}
					}
					else
					{
						stringBuilder.Append(empty);
					}
				}
				return stringBuilder.ToString();
			}
		}

		public string GetFont(string level)
		{
			return levels[level].Font;
		}

		public bool IsBullet(string level)
		{
			return levels[level].IsBullet;
		}

		public bool LevelExists(string level)
		{
			return levels.ContainsKey(level);
		}
	}

	private const string ValAttrName = "w:val";

	private const string AsciiText = "asciiText";

	private const string HAnsiText = "hAnsiText";

	private const string EAText = "eaText";

	private const string CSText = "csText";

	private const string WordMlNamespaceUri = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

	private bool internalErrorLoggedToUser;

	private string srcDocLibPath;

	private int embeddedPicturesDropped;

	private ulong maxFileLen = 16777216uL;

	public string DocXFileName => base.InputFilePath;

	public ulong MaxFileLength => maxFileLen;

	public bool ParseArguments(string[] args)
	{
		bool flag = ParseArgs(args);
		if (flag)
		{
			readConfigurationFile();
		}
		return flag;
	}

	public void ConvertDocXParts(Stream wordMLStream, Stream[] additionalStreams, Hashtable hyperlinkTable, Hashtable imagelinkTable, GetWordTextClassification getScript)
	{
		if (wordMLStream == null || wordMLStream.Length == 0)
		{
			LogInternalError("empty stream for main DocX part", null);
			return;
		}
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlReader reader = XmlReader.Create(wordMLStream);
			xmlDocument.Load(reader);
			XmlNamespaceManager xmlNamespaceManager = createNameSpaceManager(xmlDocument.NameTable);
			XmlNode xmlNode = xmlDocument.SelectSingleNode("./w:document", xmlNamespaceManager);
			XmlNode xmlNode2 = null;
			if (xmlNode != null)
			{
				foreach (Stream stream in additionalStreams)
				{
					if (stream != null && stream.Length > 0)
					{
						XmlDocument xmlDocument2 = new XmlDocument();
						XmlReader reader2 = XmlReader.Create(stream);
						xmlDocument2.Load(reader2);
						XmlNode xmlNode3 = xmlDocument.ImportNode(xmlDocument2.DocumentElement, deep: true);
						if (xmlNode3 != null)
						{
							xmlNode.AppendChild(xmlNode3);
						}
					}
				}
				xmlNode2 = xmlNode.SelectSingleNode("./w:webSettings/w:frameset", xmlNamespaceManager);
			}
			MemoryStream memoryStream = null;
			if (xmlNode2 == null)
			{
				HandleLinks(xmlDocument, xmlNamespaceManager, hyperlinkTable);
				HandleImages(xmlDocument, xmlNamespaceManager, imagelinkTable, hyperlinkTable);
				HandleThemeFonts(xmlDocument, xmlNamespaceManager, getScript);
				HandleNumberedLists(xmlDocument, xmlNamespaceManager);
				Stream transform = LoadTransformXsl();
				memoryStream = applyXslTransform(xmlDocument, transform);
			}
			else
			{
				string s = Resources.GetString("ErrorDocxFramesetContent");
				byte[] bytes = Encoding.Default.GetBytes(s);
				memoryStream = new MemoryStream(bytes);
				LogError(Resources.GetString("ErrorDocFramesetConverterWarning"));
			}
			FileStream fileStream = new FileStream(base.OutputFilePath, FileMode.Create);
			memoryStream.WriteTo(fileStream);
			fileStream.Flush();
		}
		catch (XmlException ex)
		{
			LogInternalError(null, ex);
		}
		catch (XsltException ex2)
		{
			LogInternalError(null, ex2);
		}
	}

	private static void HandleNumberedLists(XmlDocument mainDoc, XmlNamespaceManager nsm)
	{
		XmlNodeList xmlNodeList = mainDoc.SelectNodes("/w:document/w:numbering/w:num", nsm);
		if (xmlNodeList.Count == 0)
		{
			return;
		}
		XmlNodeList xmlNodeList2 = mainDoc.SelectNodes("/w:document/w:numbering/w:abstractNum", nsm);
		Dictionary<string, AbstractListNumberingDefinition> dictionary = new Dictionary<string, AbstractListNumberingDefinition>(xmlNodeList2.Count);
		Dictionary<string, ListNumberingDefinition> dictionary2 = new Dictionary<string, ListNumberingDefinition>(xmlNodeList2.Count);
		foreach (XmlNode item in xmlNodeList2)
		{
			AbstractListNumberingDefinition abstractListNumberingDefinition = new AbstractListNumberingDefinition(item, nsm);
			dictionary[abstractListNumberingDefinition.ID] = abstractListNumberingDefinition;
		}
		foreach (KeyValuePair<string, AbstractListNumberingDefinition> item2 in dictionary)
		{
			if (item2.Value.HasLinkedStyle)
			{
				string xpath = "/w:document/w:numbering/w:abstractNum/w:styleLink[@w:val=\"" + item2.Value.LinkedStyleId + "\"]";
				XmlNode xmlNode = mainDoc.SelectSingleNode(xpath, nsm);
				if (xmlNode != null)
				{
					item2.Value.UpdateDefinitionFromLinkedStyle(xmlNode.ParentNode, nsm);
				}
			}
		}
		foreach (XmlNode item3 in xmlNodeList)
		{
			ListNumberingDefinition listNumberingDefinition = new ListNumberingDefinition(item3, nsm, dictionary);
			dictionary2[listNumberingDefinition.ListNumberId] = listNumberingDefinition;
		}
		XmlNodeList xmlNodeList3 = mainDoc.SelectNodes("//w:numPr/w:ilvl", nsm);
		foreach (XmlNode item4 in xmlNodeList3)
		{
			string attributeValue = getAttributeValue(item4, "w:val");
			XmlNode xmlNode3 = item4.ParentNode.SelectSingleNode("./w:numId", nsm);
			if (string.IsNullOrEmpty(attributeValue) || xmlNode3 == null)
			{
				continue;
			}
			string attributeValue2 = getAttributeValue(xmlNode3, "w:val");
			if (!string.IsNullOrEmpty(attributeValue2) && dictionary2.ContainsKey(attributeValue2) && dictionary2[attributeValue2].LevelExists(attributeValue))
			{
				XmlAttribute xmlAttribute = mainDoc.CreateAttribute("numString");
				dictionary2[attributeValue2].IncrementCounter(attributeValue);
				xmlAttribute.Value = dictionary2[attributeValue2].GetCurrentNumberString(attributeValue);
				item4.Attributes.Append(xmlAttribute);
				string font = dictionary2[attributeValue2].GetFont(attributeValue);
				if (!string.IsNullOrEmpty(font))
				{
					XmlAttribute xmlAttribute2 = mainDoc.CreateAttribute("numFont");
					xmlAttribute2.Value = font;
					item4.Attributes.Append(xmlAttribute2);
				}
				if (dictionary2[attributeValue2].IsBullet(attributeValue))
				{
					XmlAttribute xmlAttribute3 = mainDoc.CreateAttribute("isBullet");
					xmlAttribute3.Value = "true";
					item4.Attributes.Append(xmlAttribute3);
				}
			}
		}
	}

	private static void HandleThemeFonts(XmlDocument mainDoc, XmlNamespaceManager nsm, GetWordTextClassification getScript)
	{
		XmlNodeList xmlNodeList = mainDoc.SelectNodes("/w:document/w:body//w:r", nsm);
		foreach (XmlNode item in xmlNodeList)
		{
			XmlNode xmlNode2 = item.SelectSingleNode("./w:t", nsm);
			if (xmlNode2 != null)
			{
				string innerText = xmlNode2.InnerText;
				if (!string.IsNullOrEmpty(innerText))
				{
					string msWordLanguageClassification = getMsWordLanguageClassification(innerText, getScript);
					XmlAttribute xmlAttribute = mainDoc.CreateAttribute("textClass");
					xmlAttribute.Value = msWordLanguageClassification;
					item.Attributes.Append(xmlAttribute);
				}
			}
		}
	}

	private static string getMsWordLanguageClassification(string textRun, GetWordTextClassification getScript)
	{
		string result = "asciiText";
		switch (getScript(textRun[0]))
		{
		case ScriptType.Latin:
			result = "asciiText";
			break;
		case ScriptType.EastAsian:
			result = "eaText";
			break;
		case ScriptType.Complex:
			result = "csText";
			break;
		}
		return result;
	}

	private void HandleLinks(XmlDocument mainDoc, XmlNamespaceManager nsm, Hashtable hyperlinkTable)
	{
		if (hyperlinkTable == null)
		{
			return;
		}
		XmlNodeList xmlNodeList = mainDoc.SelectNodes("//w:hyperlink", nsm);
		foreach (XmlNode item in xmlNodeList)
		{
			XmlAttribute xmlAttribute = item.Attributes["r:id"];
			if (xmlAttribute == null)
			{
				continue;
			}
			string value = xmlAttribute.Value;
			XmlAttribute xmlAttribute2 = mainDoc.CreateAttribute("w:dest", "http://schemas.openxmlformats.org/wordprocessingml/2006/main");
			xmlAttribute2.Value = hyperlinkTable[value] as string;
			if (xmlAttribute2.Value == null)
			{
				continue;
			}
			xmlAttribute2.Value = getServerRelativePath(srcDocLibPath, xmlAttribute2.Value);
			XmlNode xmlNode2 = mainDoc.CreateNode(XmlNodeType.Element, "w:hlink", "http://schemas.openxmlformats.org/wordprocessingml/2006/main");
			xmlNode2.Attributes.Append(xmlAttribute2);
			foreach (XmlAttribute attribute in item.Attributes)
			{
				xmlNode2.Attributes.Append((XmlAttribute)attribute.Clone());
			}
			xmlNode2.InnerXml = item.InnerXml;
			item.ParentNode.ReplaceChild(xmlNode2, item);
		}
	}

	private void HandleImages(XmlDocument mainDoc, XmlNamespaceManager nsm, Hashtable imagelinkTable, Hashtable hyperlinkTable)
	{
		XmlNodeList xmlNodeList = mainDoc.SelectNodes("//w:drawing/wp:inline|//w:drawing/wp:anchor", nsm);
		string xpath = "./a:graphic/a:graphicData/pic:pic/pic:blipFill";
		checked
		{
			foreach (XmlNode item in xmlNodeList)
			{
				XmlNode xmlNode2 = item.SelectSingleNode(xpath, nsm);
				if (xmlNode2 == null)
				{
					continue;
				}
				WordXmlPicture wordXmlPicture = new WordXmlPicture();
				wordXmlPicture.ReadStandardAttributes(xmlNode2);
				XmlNode xmlNode3 = item.SelectSingleNode("./wp:extent", nsm);
				if (xmlNode3 != null)
				{
					wordXmlPicture.ReadSizeAttributes(xmlNode3);
				}
				XmlNode xmlNode4 = item.SelectSingleNode("./wp:docPr/a:hlinkClick", nsm);
				if (xmlNode4 != null)
				{
					string attributeValue = getAttributeValue(xmlNode4, "r:id");
					if (!string.IsNullOrEmpty(attributeValue) && hyperlinkTable != null)
					{
						wordXmlPicture.HlinkReference = hyperlinkTable[attributeValue] as string;
					}
					wordXmlPicture.ReadLinkAttributes(xmlNode4);
				}
				XmlNode xmlNode5 = xmlNode2.SelectSingleNode("./a:blip", nsm);
				if (xmlNode5 != null)
				{
					string attributeValue2 = getAttributeValue(xmlNode5, "r:link");
					if (!string.IsNullOrEmpty(attributeValue2) && imagelinkTable != null)
					{
						wordXmlPicture.Src = imagelinkTable[attributeValue2] as string;
					}
					if (string.IsNullOrEmpty(wordXmlPicture.Src))
					{
						embeddedPicturesDropped++;
					}
				}
				XmlElement xmlElement = createImageElement(mainDoc, wordXmlPicture, srcDocLibPath);
				if (xmlElement != null)
				{
					item.ParentNode.ParentNode.ReplaceChild(xmlElement, item.ParentNode);
				}
			}
			XmlNodeList xmlNodeList2 = mainDoc.SelectNodes("//w:pict", nsm);
			string xpath2 = "./v:shape";
			foreach (XmlNode item2 in xmlNodeList2)
			{
				XmlNode xmlNode7 = item2.SelectSingleNode(xpath2, nsm);
				if (xmlNode7 == null)
				{
					continue;
				}
				WordXmlPicture wordXmlPicture2 = new WordXmlPicture();
				wordXmlPicture2.ReadStandardAttributes(xmlNode7);
				XmlNode xmlNode8 = xmlNode7.SelectSingleNode("./v:imagedata", nsm);
				if (xmlNode8 != null)
				{
					string attributeValue3 = getAttributeValue(xmlNode8, "r:id");
					if (!string.IsNullOrEmpty(attributeValue3) && imagelinkTable != null)
					{
						wordXmlPicture2.Src = imagelinkTable[attributeValue3] as string;
					}
					if (string.IsNullOrEmpty(wordXmlPicture2.Src))
					{
						embeddedPicturesDropped++;
					}
					wordXmlPicture2.HlinkReference = getAttributeValue(xmlNode8, "href");
				}
				XmlElement xmlElement2 = createImageElement(mainDoc, wordXmlPicture2, srcDocLibPath);
				if (xmlElement2 != null)
				{
					item2.ParentNode.ReplaceChild(xmlElement2, item2);
				}
			}
			if (embeddedPicturesDropped > 0)
			{
				LogEntry logEntry = new LogEntry();
				logEntry.LogEvent = EventLogEntryType.Information;
				logEntry.LogFilePath = base.LogFilePath;
				logEntry.Message = Resources.GetFormattedString("Wml2HtmlConverterLogEntryMessagePictureDropped", embeddedPicturesDropped);
				logEntry.WriteEventToLogFile();
			}
		}
	}

	public void LogInternalError(string ulsLogMsg, Exception ex)
	{
		LogEntry logEntry = new LogEntry();
		StringBuilder stringBuilder = new StringBuilder();
		logEntry.LogEvent = EventLogEntryType.Information;
		logEntry.LogFilePath = base.LogFilePath;
		if (!internalErrorLoggedToUser)
		{
			stringBuilder.Append(Resources.GetString("ConverterInternalError"));
			internalErrorLoggedToUser = true;
		}
		if (!string.IsNullOrEmpty(ulsLogMsg))
		{
			stringBuilder.Append(ulsLogMsg);
		}
		if (ex != null)
		{
			stringBuilder.Append(ex.ToString());
		}
		logEntry.Message = stringBuilder.ToString();
		logEntry.WriteEventToLogFile();
	}

	public void LogError(string msg)
	{
		LogEntry logEntry = new LogEntry();
		logEntry.LogEvent = EventLogEntryType.Information;
		logEntry.LogFilePath = base.LogFilePath;
		logEntry.Message = msg;
		logEntry.WriteEventToLogFile();
	}

	private static Stream LoadTransformXsl()
	{
		string directoryName = Path.GetDirectoryName(Assembly.GetEntryAssembly().GetName().CodeBase);
		directoryName = directoryName.ToUpperInvariant();
		if (directoryName.StartsWith("file:\\", StringComparison.OrdinalIgnoreCase))
		{
			directoryName = directoryName.Remove(0, "file:\\".Length);
		}
		string text = directoryName + "\\DocX2Html.custom.xsl";
		FileInfo fileInfo = new FileInfo(text);
		Stream stream = null;
		if (fileInfo.Exists)
		{
			return new FileStream(text, FileMode.Open, FileAccess.Read);
		}
		text = directoryName + "\\DocX2Html.xsl";
		return new FileStream(text, FileMode.Open, FileAccess.Read);
	}

	private static XmlNamespaceManager createNameSpaceManager(XmlNameTable nameTable)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(nameTable);
		xmlNamespaceManager.AddNamespace("w", "http://schemas.openxmlformats.org/wordprocessingml/2006/main");
		xmlNamespaceManager.AddNamespace("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
		xmlNamespaceManager.AddNamespace("a", "http://schemas.openxmlformats.org/drawingml/2006/main");
		xmlNamespaceManager.AddNamespace("pic", "http://schemas.openxmlformats.org/drawingml/2006/picture");
		xmlNamespaceManager.AddNamespace("wp", "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing");
		xmlNamespaceManager.AddNamespace("v", "urn:schemas-microsoft-com:vml");
		xmlNamespaceManager.AddNamespace("w10", "urn:schemas-microsoft-com:office:word");
		xmlNamespaceManager.AddNamespace("o", "urn:schemas-microsoft-com:office:office");
		return xmlNamespaceManager;
	}

	private static MemoryStream applyXslTransform(XmlDocument document, Stream transform)
	{
		XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
		XmlTextReader xmlTextReader = new XmlTextReader(transform);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xslCompiledTransform.Load(xmlTextReader, null, null);
		MemoryStream memoryStream = new MemoryStream();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.CloseOutput = false;
		using (XmlWriter results = XmlWriter.Create(memoryStream, xmlWriterSettings))
		{
			xslCompiledTransform.Transform(document, null, results, null);
		}
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return memoryStream;
	}

	protected override void Convert()
	{
	}

	private void readConfigurationFile()
	{
		if (string.IsNullOrEmpty(base.ConfigFilePath) || !File.Exists(base.ConfigFilePath))
		{
			return;
		}
		XmlTextReader xmlTextReader = new XmlTextReader(base.ConfigFilePath);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		while (xmlTextReader.Read())
		{
			string name;
			if (xmlTextReader.NodeType == XmlNodeType.Element && (name = xmlTextReader.Name) != null && name == "ConverterSettings")
			{
				srcDocLibPath = xmlTextReader.GetAttribute("SourceDocLibUrl");
				if (!srcDocLibPath.EndsWith("/", StringComparison.Ordinal))
				{
					srcDocLibPath += "/";
				}
				if (ulong.TryParse(xmlTextReader.GetAttribute("AllocationLimitHint"), out var result))
				{
					maxFileLen = result;
				}
			}
		}
	}

	internal static string getAttributeValue(XmlNode node, string name)
	{
		string result = string.Empty;
		XmlAttribute xmlAttribute = node.Attributes[name];
		if (xmlAttribute != null && xmlAttribute.Value != null)
		{
			result = xmlAttribute.Value;
		}
		return result;
	}

	internal static string getServerRelativePath(string docLibPath, string itemUrl)
	{
		if (itemUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase) || itemUrl.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase) || itemUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || itemUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
		{
			return itemUrl;
		}
		return docLibPath + itemUrl;
	}

	internal static XmlElement createImageElement(XmlDocument document, WordXmlPicture picture, string fixupPath)
	{
		XmlElement xmlElement = null;
		XmlElement xmlElement2 = null;
		if (document != null && picture != null)
		{
			xmlElement = document.CreateElement("img");
			if (!string.IsNullOrEmpty(picture.Src))
			{
				xmlElement.SetAttribute("src", getServerRelativePath(fixupPath, picture.Src));
			}
			if (!string.IsNullOrEmpty(picture.ID))
			{
				xmlElement.SetAttribute("id", picture.ID);
			}
			if (!string.IsNullOrEmpty(picture.Alt))
			{
				xmlElement.SetAttribute("alt", picture.Alt);
			}
			if (!string.IsNullOrEmpty(picture.Style))
			{
				xmlElement.SetAttribute("style", picture.Style);
			}
			if (picture.WidthSet)
			{
				xmlElement.SetAttribute("width", picture.Width.ToString(CultureInfo.InvariantCulture));
			}
			if (picture.HeightSet)
			{
				xmlElement.SetAttribute("height", picture.Height.ToString(CultureInfo.InvariantCulture));
			}
			if (!string.IsNullOrEmpty(picture.HlinkReference))
			{
				xmlElement2 = document.CreateElement("a");
				xmlElement2.SetAttribute("href", picture.HlinkReference);
				if (!string.IsNullOrEmpty(picture.TargetFrame))
				{
					xmlElement2.SetAttribute("target", picture.TargetFrame);
				}
				if (!string.IsNullOrEmpty(picture.Tooltip))
				{
					xmlElement2.SetAttribute("title", picture.Tooltip);
				}
				xmlElement2.AppendChild(xmlElement);
				xmlElement = xmlElement2;
			}
		}
		return xmlElement;
	}
}
