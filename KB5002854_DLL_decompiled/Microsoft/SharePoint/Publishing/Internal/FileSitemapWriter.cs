using System;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class FileSitemapWriter : SitemapWriter, IDisposable
{
	private SPSite site;

	private Stream sitemapIndexFileStream;

	private Stream sitemapFileStream;

	private Stream sitemapMobileFileStream;

	private XmlWriter sitemapIndexXmlWriter;

	private XmlWriter sitemapXmlWriter;

	private XmlWriter sitemapMobileXmlWriter;

	private string mobileNSPrefix;

	private int sitemapFileIndex;

	private int sitemapMobileFileIndex;

	private int sitemapNumEntries;

	private int sitemapMobileNumEntries;

	public FileSitemapWriter(SPSite site)
	{
		this.site = site;
		Initialize();
	}

	private void Initialize()
	{
		InitializeSitemapFileStream();
		InitializeSitemapMobileFileStream();
		InitializeSitemapIndexFileStream();
	}

	private void InitializeSitemapIndexFileStream()
	{
		sitemapIndexFileStream = CreateMemStream();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		sitemapIndexXmlWriter = XmlWriter.Create(sitemapIndexFileStream, xmlWriterSettings);
		sitemapIndexXmlWriter.WriteStartDocument(standalone: true);
		sitemapIndexXmlWriter.WriteComment(SeoSettings.GeneratedDateTimeString(site));
		sitemapIndexXmlWriter.WriteStartElement("sitemapindex", "http://www.sitemaps.org/schemas/sitemap/0.9");
	}

	private void InitializeSitemapFileStream()
	{
		sitemapNumEntries = 0;
		sitemapFileStream = CreateMemStream();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		sitemapXmlWriter = XmlWriter.Create(sitemapFileStream, xmlWriterSettings);
		sitemapXmlWriter.WriteStartDocument(standalone: true);
		sitemapXmlWriter.WriteComment(SeoSettings.GeneratedDateTimeString(site));
		sitemapXmlWriter.WriteStartElement("urlset", "http://www.sitemaps.org/schemas/sitemap/0.9");
	}

	private void InitializeSitemapMobileFileStream()
	{
		sitemapMobileNumEntries = 0;
		sitemapMobileFileStream = CreateMemStream();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		sitemapMobileXmlWriter = XmlWriter.Create(sitemapMobileFileStream, xmlWriterSettings);
		sitemapMobileXmlWriter.WriteStartDocument(standalone: true);
		sitemapMobileXmlWriter.WriteComment(SeoSettings.GeneratedDateTimeString(site));
		sitemapMobileXmlWriter.WriteStartElement("urlset", "http://www.sitemaps.org/schemas/sitemap/0.9");
		sitemapMobileXmlWriter.WriteAttributeString("xmlns", "mobile", null, "http://www.google.com/schemas/sitemap-mobile/1.0");
		mobileNSPrefix = sitemapMobileXmlWriter.LookupPrefix("http://www.google.com/schemas/sitemap-mobile/1.0");
	}

	internal static Stream CreateMemStream()
	{
		return new MemoryStream();
	}

	private void CloseSitemapFile(SPFolder rootFolder)
	{
		sitemapXmlWriter.WriteEndElement();
		sitemapXmlWriter.WriteEndDocument();
		sitemapXmlWriter.Flush();
		rootFolder.Files.Add(GetSitemapFileName(tempFile: true), sitemapFileStream, true);
		sitemapXmlWriter.Close();
	}

	private void CloseSitemapMobileFile(SPFolder rootFolder)
	{
		sitemapMobileXmlWriter.WriteEndElement();
		sitemapMobileXmlWriter.WriteEndDocument();
		sitemapMobileXmlWriter.Flush();
		rootFolder.Files.Add(GetMobileSitemapFileName(tempFile: true), sitemapMobileFileStream, true);
		sitemapMobileXmlWriter.Close();
	}

	private void CloseSitemapIndexFile(SPFolder rootFolder)
	{
		sitemapIndexXmlWriter.WriteEndElement();
		sitemapIndexXmlWriter.WriteEndDocument();
		sitemapIndexXmlWriter.Flush();
		rootFolder.Files.Add(GetIndexSitemapFilename(tempFile: true), sitemapIndexFileStream, true);
		sitemapIndexXmlWriter.Close();
	}

	private string GetIndexSitemapFilename(bool tempFile)
	{
		return site.Url + "/sitemap" + (tempFile ? "_tmp" : "") + ".xml";
	}

	private string GetSitemapFileName(bool tempFile)
	{
		return GetSitemapFileName(sitemapFileIndex, tempFile);
	}

	private string GetSitemapFileName(int index, bool tempFile, bool includeHostname)
	{
		return (includeHostname ? (site.Url + "/") : "") + "sitemap" + index + (tempFile ? "_tmp" : "") + ".xml";
	}

	private string GetSitemapFileName(int index, bool tempFile)
	{
		return GetSitemapFileName(index, tempFile, includeHostname: true);
	}

	private string GetMobileSitemapFileName(bool tempFile)
	{
		return GetMobileSitemapFileName(sitemapMobileFileIndex, tempFile);
	}

	private string GetMobileSitemapFileName(int index, bool tempFile, bool includeHostname)
	{
		return (includeHostname ? (site.Url + "/") : "") + "sitemap_mobile" + index + (tempFile ? "_tmp" : "") + ".xml";
	}

	private string GetMobileSitemapFileName(int index, bool tempFile)
	{
		return GetMobileSitemapFileName(index, tempFile, includeHostname: true);
	}

	private void IncrementMobileSitemapFile()
	{
		CommonUtilities.RunWithElevatedSite(site, allowUnsafeUpdates: true, checked(delegate(SPSite spSite)
		{
			SPFolder rootFolder = spSite.RootWeb.RootFolder;
			CloseSitemapMobileFile(rootFolder);
			sitemapMobileFileIndex++;
			InitializeSitemapMobileFileStream();
		}));
	}

	private void IncrementSitemapFile()
	{
		CommonUtilities.RunWithElevatedSite(site, allowUnsafeUpdates: true, checked(delegate(SPSite spSite)
		{
			SPFolder rootFolder = spSite.RootWeb.RootFolder;
			CloseSitemapFile(rootFolder);
			sitemapFileIndex++;
			InitializeSitemapFileStream();
		}));
	}

	private void UpdateSitemapIndexFile()
	{
		checked
		{
			for (int i = 0; i <= sitemapFileIndex; i++)
			{
				WriteSitemapIndexElement(GetSitemapFileName(i, tempFile: false, includeHostname: false));
			}
			for (int j = 0; j <= sitemapMobileFileIndex; j++)
			{
				WriteSitemapIndexElement(GetMobileSitemapFileName(j, tempFile: false, includeHostname: false));
			}
		}
	}

	private void WriteSitemapIndexElement(string path)
	{
		string url = CommonUtilities.ConcatUrls(SeoSettings.GetPublicSiteUrl(site), path);
		if (!Sitemap.TryEncodeUrl(ref url))
		{
			ULS.SendTraceTag(2426754u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Failed to encode sitemap url in sitemap index: '{0}'", "<PII url>");
			return;
		}
		sitemapIndexXmlWriter.WriteStartElement("sitemap");
		sitemapIndexXmlWriter.WriteStartElement("loc");
		sitemapIndexXmlWriter.WriteString(url);
		sitemapIndexXmlWriter.WriteEndElement();
		sitemapIndexXmlWriter.WriteEndElement();
	}

	public override void Close()
	{
		CommonUtilities.RunWithElevatedSite(site, allowUnsafeUpdates: true, checked(delegate(SPSite spSite)
		{
			SPFolder rootFolder = spSite.RootWeb.RootFolder;
			bool flag = false;
			CloseSitemapFile(rootFolder);
			CloseSitemapMobileFile(rootFolder);
			UpdateSitemapIndexFile();
			CloseSitemapIndexFile(rootFolder);
			SPFile val;
			for (int i = 0; i < 1000; i++)
			{
				try
				{
					val = rootFolder.Files[GetSitemapFileName(i, tempFile: true)];
					if (val != null)
					{
						val.CopyTo(GetSitemapFileName(i, tempFile: false), true);
						val.Delete();
					}
					else
					{
						flag = true;
					}
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceWithCallStackTag(1594780u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SiteSitemapWriter.Close(): Argument exception while deleting old temporary sitemap files:'{0}'", ex.GetType());
					flag = true;
				}
				if (flag)
				{
					try
					{
						if (rootFolder.Files[GetSitemapFileName(i, tempFile: false)] != null)
						{
							rootFolder.Files[GetSitemapFileName(i, tempFile: false)].Delete();
							flag = false;
						}
					}
					catch (ArgumentException ex2)
					{
						ULS.SendTraceWithCallStackTag(1594781u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SiteSitemapWriter.Close(): Argument exception while deleting sitemap files:'{0}'", ex2.GetType());
						flag = true;
					}
				}
				if (flag)
				{
					break;
				}
			}
			flag = false;
			for (int j = 0; j < 1000; j++)
			{
				try
				{
					val = rootFolder.Files[GetMobileSitemapFileName(j, tempFile: true)];
					if (val != null)
					{
						val.CopyTo(GetMobileSitemapFileName(j, tempFile: false), true);
						val.Delete();
					}
					else
					{
						flag = true;
					}
				}
				catch (ArgumentException ex3)
				{
					ULS.SendTraceWithCallStackTag(1594782u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SiteSitemapWriter.Close(): Argument exception while deleting old temporary mobile sitemap files:'{0}'", ex3.GetType());
					flag = true;
				}
				if (flag)
				{
					try
					{
						if (rootFolder.Files[GetMobileSitemapFileName(j, tempFile: false)] != null)
						{
							rootFolder.Files[GetMobileSitemapFileName(j, tempFile: false)].Delete();
							flag = false;
						}
					}
					catch (ArgumentException ex4)
					{
						ULS.SendTraceWithCallStackTag(1594783u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SiteSitemapWriter.Close(): Argument exception while deleting old mobile sitemap files:'{0}'", ex4.GetType());
						flag = true;
					}
				}
				if (flag)
				{
					break;
				}
			}
			val = rootFolder.Files[GetIndexSitemapFilename(tempFile: true)];
			if (val != null)
			{
				val.CopyTo(GetIndexSitemapFilename(tempFile: false), true);
				val.Delete();
			}
		}));
	}

	private static long GetStreamLength(Stream stream)
	{
		if (stream is GZipStream gZipStream)
		{
			return gZipStream.BaseStream.Length;
		}
		return stream.Length;
	}

	public override void WriteEntry(SitemapEntry entry)
	{
		checked
		{
			sitemapNumEntries++;
			sitemapMobileNumEntries++;
			sitemapXmlWriter.Flush();
			if (sitemapNumEntries > 49500 || GetStreamLength(sitemapFileStream) > 10483712)
			{
				IncrementSitemapFile();
			}
			sitemapMobileXmlWriter.Flush();
			if (sitemapMobileNumEntries > 49500 || GetStreamLength(sitemapMobileFileStream) > 10483712)
			{
				IncrementMobileSitemapFile();
			}
			bool flag = false;
			string url = entry.Url;
			if (!Sitemap.TryEncodeUrl(ref url))
			{
				ULS.SendTraceTag(2426755u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Failed to encode sitemap entry url: '{0}'", "<PII url>");
				return;
			}
			XmlWriter[] array = new XmlWriter[2] { sitemapXmlWriter, sitemapMobileXmlWriter };
			foreach (XmlWriter xmlWriter in array)
			{
				xmlWriter.WriteStartElement("url");
				xmlWriter.WriteStartElement("loc");
				xmlWriter.WriteValue(url);
				xmlWriter.WriteEndElement();
				xmlWriter.WriteStartElement("lastmod");
				xmlWriter.WriteValue(entry.LastModified.ToString("s", DateTimeFormatInfo.InvariantInfo) + "Z");
				xmlWriter.WriteEndElement();
				if (flag)
				{
					xmlWriter.WriteStartElement(mobileNSPrefix, "mobile", "http://www.google.com/schemas/sitemap-mobile/1.0");
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
				flag = true;
			}
		}
	}

	public void Dispose()
	{
		try
		{
			sitemapXmlWriter.Close();
			sitemapFileStream.Close();
			sitemapIndexXmlWriter.Close();
			sitemapIndexFileStream.Close();
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(1594784u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "SiteSitemapWriter.Dispose(): Failed disposing resources: '{0}'", ex.GetType());
		}
	}
}
