using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.Administration;

internal static class SPAspSiteMapFile
{
	internal static void Copy(string strSrcDir, string strSrcDirPrevious, string strSrcLeaf, string strDestDir, bool bMergeMaps, bool bBackupExistingFile)
	{
		string text = null;
		FileInfo fileInfo = new FileInfo(strSrcDir + "\\" + strSrcLeaf);
		FileInfo fileInfo2 = new FileInfo(strDestDir + "\\" + strSrcLeaf);
		if (bBackupExistingFile && fileInfo2.Exists)
		{
			DateTime now = DateTime.Now;
			text = Path.GetFileNameWithoutExtension(strSrcLeaf);
			string destFileName = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}.{2}_{3}_{4}_{5}_{6}{7}", strDestDir, text, now.Year, now.Month, now.Day, now.Hour, now.Minute, fileInfo2.Extension);
			fileInfo2.CopyTo(destFileName, overwrite: true);
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(fileInfo.ToString());
		if (bMergeMaps)
		{
			if (text == null)
			{
				text = Path.GetFileNameWithoutExtension(fileInfo.Name);
			}
			MergeAspSiteMapFiles(xmlDocument, strSrcDir, text + ".sitemap.*.xml");
			if (!string.IsNullOrEmpty(strSrcDirPrevious))
			{
				MergeAspSiteMapFiles(xmlDocument, strSrcDirPrevious, text + ".sitemap");
				MergeAspSiteMapFiles(xmlDocument, strSrcDirPrevious, text + ".sitemap.*.xml");
			}
		}
		xmlDocument.Save(fileInfo2.ToString());
	}

	private static void MergeAspSiteMapFiles(XmlDocument xmldocSiteMap, string strSrcFilePath, string strMergeFilePattern)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(strSrcFilePath);
		FileInfo[] files = directoryInfo.GetFiles(strMergeFilePattern);
		if (files.Length == 0)
		{
			return;
		}
		Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
		XmlNodeList elementsByTagName = xmldocSiteMap.GetElementsByTagName("siteMapNode");
		foreach (XmlNode item in elementsByTagName)
		{
			string text = item.Attributes["url"]?.Value;
			if (!string.IsNullOrEmpty(text))
			{
				hashtable.Add(text, null);
			}
		}
		FileInfo[] array = files;
		foreach (FileInfo fileInfo in array)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(fileInfo.FullName);
			bool flag = false;
			XmlNode xmlNode2 = xmlDocument.DocumentElement;
			bool flag2 = false;
			if (xmlNode2 != null && xmlNode2.FirstChild != null)
			{
				XmlAttribute xmlAttribute = xmlNode2.FirstChild.Attributes["url"];
				if (xmlAttribute != null && xmlAttribute.Value == "/")
				{
					xmlNode2 = xmlNode2.FirstChild;
					flag2 = true;
				}
			}
			XmlNodeList elementsByTagName2 = xmlDocument.GetElementsByTagName("siteMapNode");
			foreach (XmlNode item2 in elementsByTagName2)
			{
				string text2 = item2.Attributes["url"]?.Value;
				if (!string.IsNullOrEmpty(text2) && (!flag2 || item2 != xmlNode2))
				{
					if (hashtable.ContainsKey(text2))
					{
						flag = true;
						break;
					}
					hashtable.Add(text2, null);
				}
			}
			if (flag)
			{
				continue;
			}
			XmlNode xmlNode4 = FindNodeByAttribute(xmldocSiteMap, "siteMapNode", "url", "/");
			XmlNodeList childNodes = xmlNode2.ChildNodes;
			foreach (XmlNode item3 in childNodes)
			{
				if (!(item3.Name != "siteMapNode"))
				{
					XmlNode xmlNode6 = null;
					string text3 = item3.Attributes["parentUrl"]?.Value;
					if (!string.IsNullOrEmpty(text3))
					{
						xmlNode6 = FindNodeByAttribute(xmldocSiteMap, "siteMapNode", "url", text3);
					}
					if (xmlNode6 == null)
					{
						xmlNode6 = xmlNode4;
					}
					XmlNode newChild = xmldocSiteMap.ImportNode(item3, deep: true);
					xmlNode6.AppendChild(newChild);
				}
			}
		}
	}

	private static XmlNode FindNodeByAttribute(XmlDocument xmldoc, string strTagName, string strAttributeName, string strAttributeValue)
	{
		XmlNode result = null;
		XmlNodeList elementsByTagName = xmldoc.GetElementsByTagName(strTagName);
		foreach (XmlNode item in elementsByTagName)
		{
			string text = item.Attributes[strAttributeName]?.Value;
			if (!string.IsNullOrEmpty(text) && string.Compare(text, strAttributeValue, StringComparison.OrdinalIgnoreCase) == 0)
			{
				result = item;
				break;
			}
		}
		return result;
	}
}
