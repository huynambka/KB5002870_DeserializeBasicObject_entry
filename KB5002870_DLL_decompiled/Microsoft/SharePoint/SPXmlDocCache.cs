using System;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal static class SPXmlDocCache
{
	private static SPObjectCache<string, XmlDocument> documentCache = Initialize();

	private static SPObjectCache<string, XmlDocument> Initialize()
	{
		long num = 10485760L;
		long num2 = num;
		long num3 = 5242880L;
		long num4 = num3;
		int num5 = 180000;
		int intervalInMilliseconds = num5;
		SPWebService contentService = SPWebService.ContentService;
		if (contentService != null)
		{
			if (0 < contentService.FeatureCacheHighWaterMark)
			{
				num2 = contentService.FeatureCacheHighWaterMark;
			}
			else
			{
				ULS.SendTraceTag(963262064u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "The high water mark read from the config DB is invalid. Using default of {0} bytes", num2.ToString(CultureInfo.InvariantCulture));
			}
			if (0 < contentService.FeatureCacheLowWaterMark)
			{
				num4 = contentService.FeatureCacheLowWaterMark;
			}
			else
			{
				ULS.SendTraceTag(963262065u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "The low water mark read from the config DB is invalid. Using default of {0} bytes", num4.ToString(CultureInfo.InvariantCulture));
			}
			if (num4 >= num2)
			{
				num2 = num;
				num4 = num3;
				ULS.SendTraceTag(963262066u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "The high water mark is less than the low water mark read from the config DB, which is invalid. Using default of {0} and {1} bytes respectively.", num2.ToString(CultureInfo.InvariantCulture), num4.ToString(CultureInfo.InvariantCulture));
			}
			if (0 < contentService.FeatureCacheTrimInterval)
			{
				intervalInMilliseconds = contentService.FeatureCacheTrimInterval;
			}
			else
			{
				ULS.SendTraceTag(963262067u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "The trim thread interval read from the registry is invalid. Using default of {0} milliseconds", intervalInMilliseconds.ToString(CultureInfo.InvariantCulture));
			}
		}
		else
		{
			ULS.SendTraceTag(1651664184u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.High, "The SPXmlDocCache settings are unavailable -- using default values.");
		}
		ULS.SendTraceTag(963262068u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.High, "SPXmlDocCache cache parameters are: high water mark {0} bytes, low water mark {1} bytes, interval {2} ms", num2.ToString(CultureInfo.InvariantCulture), num4.ToString(CultureInfo.InvariantCulture), intervalInMilliseconds.ToString(CultureInfo.InvariantCulture));
		return new SPObjectCache<string, XmlDocument>("XmlDocumentCache", num2, num4, intervalInMilliseconds);
	}

	public static void GetCounters(out long countTotalLiveItems, out long bytesTotalLiveItems, out long countTotalAlwaysLiveItems, out long bytesTotalAlwaysLiveItems, out long countTotalExpiredItems, out long bytesTotalExpiredItems, out long countTotalCacheHit, out long countTotalCacheMiss, out long countTotalGCItems, out long bytesTotalGCItems, out long countTotalResurrected)
	{
		documentCache.GetCounters(out countTotalLiveItems, out bytesTotalLiveItems, out countTotalAlwaysLiveItems, out bytesTotalAlwaysLiveItems, out countTotalExpiredItems, out bytesTotalExpiredItems, out countTotalCacheHit, out countTotalCacheMiss, out countTotalGCItems, out bytesTotalGCItems, out countTotalResurrected);
	}

	public static void Flush()
	{
		ULS.SendTraceTag(963262069u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.High, "Flushing the SPXmlDocCache document cache.");
		documentCache.Clear();
	}

	public static void Add(string key, XmlDocument xmlDocumentToAdd, bool overwriteIfExists, bool doesExpire, int sizeInBytes)
	{
		documentCache.Add(key, xmlDocumentToAdd, overwriteIfExists, doesExpire, sizeInBytes);
	}

	public static bool TryGetValue(string key, out XmlDocument xmlDocumentRetrieved)
	{
		return documentCache.TryGetValue(key, out xmlDocumentRetrieved);
	}

	public static bool Remove(string key)
	{
		return documentCache.Remove(key);
	}

	public static XmlDocument GetGlobalXmlDocument(string pathTemplateRelativeXml, SPFeatureDefinition featdef)
	{
		int compatibilityLevel = ((null != featdef) ? featdef.CompatibilityLevel : 15);
		return GetGlobalXmlDocument(pathTemplateRelativeXml, featdef, compatibilityLevel);
	}

	public static XmlDocument GetGlobalXmlDocument(string pathTemplateRelativeXml, int compatibilityLevel)
	{
		return GetGlobalXmlDocument(pathTemplateRelativeXml, null, compatibilityLevel);
	}

	internal static XmlDocument GetGlobalXmlDocument(string pathTemplateRelativeXml, SPFeatureDefinition featdef, int compatibilityLevel)
	{
		XmlDocument value = null;
		bool flag = false;
		int num = ((null != featdef) ? featdef.CompatibilityLevel : compatibilityLevel);
		string text = BuildKey(num, pathTemplateRelativeXml, CultureInfo.InvariantCulture);
		if (!documentCache.TryGetValue(text, out value))
		{
			int sizeOfInBytesRetrieved = 0;
			string strSubdir = "Template" + Path.DirectorySeparatorChar + pathTemplateRelativeXml;
			string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath(strSubdir, num);
			try
			{
				GetGlobalXmlDocumentFullPath(versionedGenericSetupPath, featdef, num, out value, out sizeOfInBytesRetrieved);
			}
			catch (Exception ex)
			{
				SPException ex2 = null;
				string text2 = null;
				string text3 = SecurityTrimmedSetupPath(pathTemplateRelativeXml);
				if (ex is FileNotFoundException || ex is DirectoryNotFoundException)
				{
					text2 = SPResource.GetString(CultureInfo.InvariantCulture, "XmlDocCacheFailedToFindFile", text3);
					ex2 = new SPException(text2);
				}
				else if (ex is XmlException ex3)
				{
					text2 = SPResource.GetString(CultureInfo.InvariantCulture, "XmlDocCacheFailedToParseXml", text3, ex3.LineNumber, ex3.LinePosition) + ":\n" + ex3.ToString();
					ex2 = new SPException(text2, ex);
				}
				if (ex2 != null)
				{
					ULS.SendTraceTag(946155878u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text2);
					throw ex2;
				}
				ULS.SendTraceTag(946303792u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", ex.ToString());
				throw;
			}
			sizeOfInBytesRetrieved += text.Length * 2;
			documentCache.Add(text, value, overwriteIfExists: true, doesExpire: false, sizeOfInBytesRetrieved);
		}
		return value;
	}

	public static XmlDocument GetLocalizedXmlDocument(string pathTemplateRelativeXml, SPFeatureDefinition featdef, CultureInfo ciDesiredCulture)
	{
		int compatibilityLevel = ((null != featdef) ? featdef.CompatibilityLevel : 15);
		return GetLocalizedXmlDocument(pathTemplateRelativeXml, featdef, compatibilityLevel, ciDesiredCulture);
	}

	public static XmlDocument GetLocalizedXmlDocument(string pathTemplateRelativeXml, int compatibilityLevel, CultureInfo ciDesiredCulture)
	{
		return GetLocalizedXmlDocument(pathTemplateRelativeXml, null, compatibilityLevel, ciDesiredCulture);
	}

	private static XmlDocument GetLocalizedXmlDocument(string pathTemplateRelativeXml, SPFeatureDefinition featdef, int compatibilityLevel, CultureInfo ciDesiredCulture)
	{
		if (ciDesiredCulture == CultureInfo.InvariantCulture)
		{
			return GetGlobalXmlDocument(pathTemplateRelativeXml, featdef, compatibilityLevel);
		}
		XmlDocument value = null;
		bool flag = false;
		string text = BuildKey(compatibilityLevel, pathTemplateRelativeXml, ciDesiredCulture);
		if (!documentCache.TryGetValue(text, out value))
		{
			int sizeOfInBytesRetrieved = 0;
			string absoluteOrRelativePath = TemplateRelativeToAbsolutePath(pathTemplateRelativeXml, compatibilityLevel);
			absoluteOrRelativePath = SPUtility.GetGenericSetupPathWithFallback(absoluteOrRelativePath, compatibilityLevel);
			try
			{
				GetLocalizedXmlDocumentFullPath(absoluteOrRelativePath, featdef, compatibilityLevel, ciDesiredCulture, out value, out sizeOfInBytesRetrieved);
			}
			catch (Exception ex)
			{
				string text2 = ex.ToString();
				if (ex is XmlException ex2)
				{
					string text3 = SecurityTrimmedSetupPath(pathTemplateRelativeXml);
					text2 = SPResource.GetString(CultureInfo.InvariantCulture, "XmlDocCacheFailedToParseXml", text3, ex2.LineNumber, ex2.LinePosition) + ":\n" + ex2.ToString();
				}
				ULS.SendTraceTag(926246753u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", text2);
				throw;
			}
			sizeOfInBytesRetrieved += text.Length * 2;
			documentCache.Add(text, value, overwriteIfExists: true, doesExpire: false, sizeOfInBytesRetrieved);
		}
		return value;
	}

	private static void GetGlobalXmlDocumentFullPath(string pathAbsolute, SPFeatureDefinition featdef, int compatibilityLevel, out XmlDocument xdRetrieved, out int sizeOfInBytesRetrieved)
	{
		XmlDocument xdRetrieved2 = new XmlDocument();
		int sizeOfInBytesRetrieved2 = 0;
		int compatLevel = ((null != featdef) ? featdef.CompatibilityLevel : compatibilityLevel);
		FileStream fstrm = null;
		try
		{
			Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
			{
				bool flag = false;
				new FileIOPermission(FileIOPermissionAccess.Read, pathAbsolute).Assert();
				flag = true;
				try
				{
					fstrm = File.OpenRead(pathAbsolute);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2209441u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Medium, "Failed on try1 to load XML document at path '{0}': {1}", pathAbsolute, ex);
					if (!(ex is FileNotFoundException) && !(ex is DirectoryNotFoundException))
					{
						throw;
					}
					string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath(string.Empty, compatLevel);
					if (!pathAbsolute.StartsWith(versionedGenericSetupPath, StringComparison.OrdinalIgnoreCase))
					{
						throw;
					}
					string text = pathAbsolute.Substring(versionedGenericSetupPath.Length);
					int num = pathAbsolute.Length - text.Length - 3;
					if (num >= 1 && (Path.DirectorySeparatorChar == pathAbsolute[num - 1] || Path.AltDirectorySeparatorChar == pathAbsolute[num - 1]) && char.IsDigit(pathAbsolute[num]) && char.IsDigit(pathAbsolute[num + 1]) && (Path.DirectorySeparatorChar == pathAbsolute[num + 2] || Path.AltDirectorySeparatorChar == pathAbsolute[num + 2]))
					{
						int num2 = Convert.ToInt32(pathAbsolute.Substring(num, 2), CultureInfo.InvariantCulture);
						if (num2 > 12)
						{
							string text2 = pathAbsolute.Substring(0, num);
							string text3 = pathAbsolute.Substring(num + 2);
							string text4 = null;
							while (--num2 >= 12)
							{
								text4 = text2 + num2.ToString(CultureInfo.InvariantCulture) + text3;
								if (flag)
								{
									CodeAccessPermission.RevertAssert();
									flag = false;
								}
								new FileIOPermission(FileIOPermissionAccess.Read, text4).Assert();
								flag = true;
								try
								{
									fstrm = File.OpenRead(text4);
									pathAbsolute = text4;
								}
								catch (Exception ex2)
								{
									ULS.SendTraceTag(2209442u, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Medium, "Failed on try2 to load XML document at path '{0}': {1}", text4, ex2);
									if (!(ex2 is FileNotFoundException) && !(ex2 is DirectoryNotFoundException))
									{
										throw;
									}
								}
								if (fstrm != null)
								{
									break;
								}
							}
						}
					}
					if (fstrm == null)
					{
						throw;
					}
				}
				finally
				{
					if (flag)
					{
						CodeAccessPermission.RevertAssert();
						flag = false;
					}
				}
			});
			if (featdef == null || pathAbsolute.EndsWith("\\feature.xml", StringComparison.OrdinalIgnoreCase))
			{
				xdRetrieved2.Load(fstrm);
				sizeOfInBytesRetrieved2 = (int)fstrm.Length;
			}
			else
			{
				GetLocalizedXmlDocumentFullPath(pathAbsolute, featdef, compatLevel, CultureInfo.InvariantCulture, out xdRetrieved2, out sizeOfInBytesRetrieved2);
			}
		}
		finally
		{
			if (fstrm != null)
			{
				fstrm.Close();
			}
		}
		xdRetrieved = xdRetrieved2;
		sizeOfInBytesRetrieved = sizeOfInBytesRetrieved2;
	}

	private static void GetLocalizedXmlDocumentFullPath(string pathAbsoluteXml, SPFeatureDefinition featdef, int compatibilityLevel, CultureInfo ciDesiredCulture, out XmlDocument xdRetrieved, out int sizeOfInBytesRetrieved)
	{
		xdRetrieved = null;
		sizeOfInBytesRetrieved = 0;
		Guid guid = Guid.Empty;
		string bstrFeatureRoot = null;
		string bstrDefaultResourceFile = null;
		int compatibilityLevel2 = compatibilityLevel;
		if (featdef != null)
		{
			guid = featdef.Id;
			bstrFeatureRoot = featdef.RootDirectory;
			bstrDefaultResourceFile = featdef.DefaultResourceFile;
			compatibilityLevel2 = featdef.CompatibilityLevel;
		}
		uint lcid = ((ciDesiredCulture != CultureInfo.InvariantCulture) ? ((uint)ciDesiredCulture.LCID) : 0u);
		string text;
		using (SPRequest sPRequest = SPFarm.RequestNoAuth)
		{
			text = sPRequest.LocalizeXml(pathAbsoluteXml, guid.ToString(), bstrFeatureRoot, lcid, compatibilityLevel2, bstrDefaultResourceFile, null, null);
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		sizeOfInBytesRetrieved = text.Length * 2;
		xdRetrieved = xmlDocument;
	}

	private static string TemplateRelativeToAbsolutePath(string pathTemplateRelative, int compatibilityLevel)
	{
		return SPUtility.GetVersionedGenericSetupPath("Template" + Path.DirectorySeparatorChar + pathTemplateRelative, compatibilityLevel);
	}

	private static string SecurityTrimmedSetupPath(string pathTemplateRelative)
	{
		string text = 16.ToString(CultureInfo.InvariantCulture);
		return text + Path.DirectorySeparatorChar + "Template" + Path.DirectorySeparatorChar + pathTemplateRelative;
	}

	private static string BuildKey(int compatibilityLevel, string pathTemplateRelative, CultureInfo ci)
	{
		return pathTemplateRelative.ToLowerInvariant() + "|" + compatibilityLevel.ToString(CultureInfo.InvariantCulture) + "|" + ci.Name;
	}
}
