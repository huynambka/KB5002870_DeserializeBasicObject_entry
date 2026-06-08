using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000755 RID: 1877
	internal static class SPAspSiteMapFile
	{
		// Token: 0x06004922 RID: 18722 RVA: 0x0023DF80 File Offset: 0x0023C180
		internal static void Copy(string strSrcDir, string strSrcDirPrevious, string strSrcLeaf, string strDestDir, bool bMergeMaps, bool bBackupExistingFile)
		{
			string text = null;
			FileInfo fileInfo = new FileInfo(strSrcDir + "\\" + strSrcLeaf);
			FileInfo fileInfo2 = new FileInfo(strDestDir + "\\" + strSrcLeaf);
			if (bBackupExistingFile && fileInfo2.Exists)
			{
				DateTime now = DateTime.Now;
				text = Path.GetFileNameWithoutExtension(strSrcLeaf);
				string text2 = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}.{2}_{3}_{4}_{5}_{6}{7}", new object[] { strDestDir, text, now.Year, now.Month, now.Day, now.Hour, now.Minute, fileInfo2.Extension });
				fileInfo2.CopyTo(text2, true);
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(fileInfo.ToString());
			if (bMergeMaps)
			{
				if (text == null)
				{
					text = Path.GetFileNameWithoutExtension(fileInfo.Name);
				}
				SPAspSiteMapFile.MergeAspSiteMapFiles(xmlDocument, strSrcDir, text + ".sitemap.*.xml");
				if (!string.IsNullOrEmpty(strSrcDirPrevious))
				{
					SPAspSiteMapFile.MergeAspSiteMapFiles(xmlDocument, strSrcDirPrevious, text + ".sitemap");
					SPAspSiteMapFile.MergeAspSiteMapFiles(xmlDocument, strSrcDirPrevious, text + ".sitemap.*.xml");
				}
			}
			xmlDocument.Save(fileInfo2.ToString());
		}

		// Token: 0x06004923 RID: 18723 RVA: 0x0023E0D0 File Offset: 0x0023C2D0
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
			foreach (object obj in elementsByTagName)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlAttribute xmlAttribute = xmlNode.Attributes["url"];
				string text = ((xmlAttribute == null) ? null : xmlAttribute.Value);
				if (!string.IsNullOrEmpty(text))
				{
					hashtable.Add(text, null);
				}
			}
			foreach (FileInfo fileInfo in files)
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(fileInfo.FullName);
				bool flag = false;
				XmlNode xmlNode2 = xmlDocument.DocumentElement;
				bool flag2 = false;
				if (xmlNode2 != null && xmlNode2.FirstChild != null)
				{
					XmlAttribute xmlAttribute2 = xmlNode2.FirstChild.Attributes["url"];
					if (xmlAttribute2 != null && xmlAttribute2.Value == "/")
					{
						xmlNode2 = xmlNode2.FirstChild;
						flag2 = true;
					}
				}
				XmlNodeList elementsByTagName2 = xmlDocument.GetElementsByTagName("siteMapNode");
				foreach (object obj2 in elementsByTagName2)
				{
					XmlNode xmlNode3 = (XmlNode)obj2;
					XmlAttribute xmlAttribute3 = xmlNode3.Attributes["url"];
					string text2 = ((xmlAttribute3 == null) ? null : xmlAttribute3.Value);
					if (!string.IsNullOrEmpty(text2) && (!flag2 || xmlNode3 != xmlNode2))
					{
						if (hashtable.ContainsKey(text2))
						{
							flag = true;
							break;
						}
						hashtable.Add(text2, null);
					}
				}
				if (!flag)
				{
					XmlNode xmlNode4 = SPAspSiteMapFile.FindNodeByAttribute(xmldocSiteMap, "siteMapNode", "url", "/");
					XmlNodeList childNodes = xmlNode2.ChildNodes;
					foreach (object obj3 in childNodes)
					{
						XmlNode xmlNode5 = (XmlNode)obj3;
						if (!(xmlNode5.Name != "siteMapNode"))
						{
							XmlNode xmlNode6 = null;
							XmlAttribute xmlAttribute4 = xmlNode5.Attributes["parentUrl"];
							string text3 = ((xmlAttribute4 == null) ? null : xmlAttribute4.Value);
							if (!string.IsNullOrEmpty(text3))
							{
								xmlNode6 = SPAspSiteMapFile.FindNodeByAttribute(xmldocSiteMap, "siteMapNode", "url", text3);
							}
							if (xmlNode6 == null)
							{
								xmlNode6 = xmlNode4;
							}
							XmlNode xmlNode7 = xmldocSiteMap.ImportNode(xmlNode5, true);
							xmlNode6.AppendChild(xmlNode7);
						}
					}
				}
			}
		}

		// Token: 0x06004924 RID: 18724 RVA: 0x0023E39C File Offset: 0x0023C59C
		private static XmlNode FindNodeByAttribute(XmlDocument xmldoc, string strTagName, string strAttributeName, string strAttributeValue)
		{
			XmlNode xmlNode = null;
			XmlNodeList elementsByTagName = xmldoc.GetElementsByTagName(strTagName);
			foreach (object obj in elementsByTagName)
			{
				XmlNode xmlNode2 = (XmlNode)obj;
				XmlAttribute xmlAttribute = xmlNode2.Attributes[strAttributeName];
				string text = ((xmlAttribute == null) ? null : xmlAttribute.Value);
				if (!string.IsNullOrEmpty(text) && string.Compare(text, strAttributeValue, StringComparison.OrdinalIgnoreCase) == 0)
				{
					xmlNode = xmlNode2;
					break;
				}
			}
			return xmlNode;
		}
	}
}
