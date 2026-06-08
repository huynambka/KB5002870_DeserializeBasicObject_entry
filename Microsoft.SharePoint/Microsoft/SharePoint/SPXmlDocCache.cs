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

namespace Microsoft.SharePoint
{
	// Token: 0x02001753 RID: 5971
	internal static class SPXmlDocCache
	{
		// Token: 0x0600F765 RID: 63333 RVA: 0x00608A34 File Offset: 0x00606C34
		private static SPObjectCache<string, XmlDocument> Initialize()
		{
			long num = 10485760L;
			long num2 = num;
			long num3 = 5242880L;
			long num4 = num3;
			int num5 = 180000;
			int num6 = num5;
			SPWebService contentService = SPWebService.ContentService;
			if (contentService != null)
			{
				if (0L < contentService.FeatureCacheHighWaterMark)
				{
					num2 = contentService.FeatureCacheHighWaterMark;
				}
				else
				{
					ULS.SendTraceTag(963262064U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "The high water mark read from the config DB is invalid. Using default of {0} bytes", new object[] { num2.ToString(CultureInfo.InvariantCulture) });
				}
				if (0L < contentService.FeatureCacheLowWaterMark)
				{
					num4 = contentService.FeatureCacheLowWaterMark;
				}
				else
				{
					ULS.SendTraceTag(963262065U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "The low water mark read from the config DB is invalid. Using default of {0} bytes", new object[] { num4.ToString(CultureInfo.InvariantCulture) });
				}
				if (num4 >= num2)
				{
					num2 = num;
					num4 = num3;
					ULS.SendTraceTag(963262066U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "The high water mark is less than the low water mark read from the config DB, which is invalid. Using default of {0} and {1} bytes respectively.", new object[]
					{
						num2.ToString(CultureInfo.InvariantCulture),
						num4.ToString(CultureInfo.InvariantCulture)
					});
				}
				if (0 < contentService.FeatureCacheTrimInterval)
				{
					num6 = contentService.FeatureCacheTrimInterval;
				}
				else
				{
					ULS.SendTraceTag(963262067U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Unexpected, "The trim thread interval read from the registry is invalid. Using default of {0} milliseconds", new object[] { num6.ToString(CultureInfo.InvariantCulture) });
				}
			}
			else
			{
				ULS.SendTraceTag(1651664184U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.High, "The SPXmlDocCache settings are unavailable -- using default values.");
			}
			ULS.SendTraceTag(963262068U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.High, "SPXmlDocCache cache parameters are: high water mark {0} bytes, low water mark {1} bytes, interval {2} ms", new object[]
			{
				num2.ToString(CultureInfo.InvariantCulture),
				num4.ToString(CultureInfo.InvariantCulture),
				num6.ToString(CultureInfo.InvariantCulture)
			});
			return new SPObjectCache<string, XmlDocument>("XmlDocumentCache", num2, num4, num6);
		}

		// Token: 0x0600F766 RID: 63334 RVA: 0x00608C00 File Offset: 0x00606E00
		public static void GetCounters(out long countTotalLiveItems, out long bytesTotalLiveItems, out long countTotalAlwaysLiveItems, out long bytesTotalAlwaysLiveItems, out long countTotalExpiredItems, out long bytesTotalExpiredItems, out long countTotalCacheHit, out long countTotalCacheMiss, out long countTotalGCItems, out long bytesTotalGCItems, out long countTotalResurrected)
		{
			SPXmlDocCache.documentCache.GetCounters(out countTotalLiveItems, out bytesTotalLiveItems, out countTotalAlwaysLiveItems, out bytesTotalAlwaysLiveItems, out countTotalExpiredItems, out bytesTotalExpiredItems, out countTotalCacheHit, out countTotalCacheMiss, out countTotalGCItems, out bytesTotalGCItems, out countTotalResurrected);
		}

		// Token: 0x0600F767 RID: 63335 RVA: 0x00608C29 File Offset: 0x00606E29
		public static void Flush()
		{
			ULS.SendTraceTag(963262069U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.High, "Flushing the SPXmlDocCache document cache.");
			SPXmlDocCache.documentCache.Clear();
		}

		// Token: 0x0600F768 RID: 63336 RVA: 0x00608C4B File Offset: 0x00606E4B
		public static void Add(string key, XmlDocument xmlDocumentToAdd, bool overwriteIfExists, bool doesExpire, int sizeInBytes)
		{
			SPXmlDocCache.documentCache.Add(key, xmlDocumentToAdd, overwriteIfExists, doesExpire, sizeInBytes);
		}

		// Token: 0x0600F769 RID: 63337 RVA: 0x00608C5D File Offset: 0x00606E5D
		public static bool TryGetValue(string key, out XmlDocument xmlDocumentRetrieved)
		{
			return SPXmlDocCache.documentCache.TryGetValue(key, out xmlDocumentRetrieved);
		}

		// Token: 0x0600F76A RID: 63338 RVA: 0x00608C6B File Offset: 0x00606E6B
		public static bool Remove(string key)
		{
			return SPXmlDocCache.documentCache.Remove(key);
		}

		// Token: 0x0600F76B RID: 63339 RVA: 0x00608C78 File Offset: 0x00606E78
		public static XmlDocument GetGlobalXmlDocument(string pathTemplateRelativeXml, SPFeatureDefinition featdef)
		{
			int num = ((null != featdef) ? featdef.CompatibilityLevel : 15);
			return SPXmlDocCache.GetGlobalXmlDocument(pathTemplateRelativeXml, featdef, num);
		}

		// Token: 0x0600F76C RID: 63340 RVA: 0x00608CA1 File Offset: 0x00606EA1
		public static XmlDocument GetGlobalXmlDocument(string pathTemplateRelativeXml, int compatibilityLevel)
		{
			return SPXmlDocCache.GetGlobalXmlDocument(pathTemplateRelativeXml, null, compatibilityLevel);
		}

		// Token: 0x0600F76D RID: 63341 RVA: 0x00608CAC File Offset: 0x00606EAC
		internal static XmlDocument GetGlobalXmlDocument(string pathTemplateRelativeXml, SPFeatureDefinition featdef, int compatibilityLevel)
		{
			XmlDocument xmlDocument = null;
			int num = ((null != featdef) ? featdef.CompatibilityLevel : compatibilityLevel);
			string text = SPXmlDocCache.BuildKey(num, pathTemplateRelativeXml, CultureInfo.InvariantCulture);
			if (!SPXmlDocCache.documentCache.TryGetValue(text, out xmlDocument))
			{
				int num2 = 0;
				string text2 = "Template" + Path.DirectorySeparatorChar + pathTemplateRelativeXml;
				string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath(text2, num);
				try
				{
					SPXmlDocCache.GetGlobalXmlDocumentFullPath(versionedGenericSetupPath, featdef, num, out xmlDocument, out num2);
				}
				catch (Exception ex)
				{
					SPException ex2 = null;
					string text3 = null;
					string text4 = SPXmlDocCache.SecurityTrimmedSetupPath(pathTemplateRelativeXml);
					if (ex is FileNotFoundException || ex is DirectoryNotFoundException)
					{
						text3 = SPResource.GetString(CultureInfo.InvariantCulture, "XmlDocCacheFailedToFindFile", new object[] { text4 });
						ex2 = new SPException(text3);
					}
					else
					{
						XmlException ex3 = ex as XmlException;
						if (ex3 != null)
						{
							text3 = SPResource.GetString(CultureInfo.InvariantCulture, "XmlDocCacheFailedToParseXml", new object[] { text4, ex3.LineNumber, ex3.LinePosition }) + ":\n" + ex3.ToString();
							ex2 = new SPException(text3, ex);
						}
					}
					if (ex2 != null)
					{
						ULS.SendTraceTag(946155878U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text3);
						throw ex2;
					}
					ULS.SendTraceTag(946303792U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { ex.ToString() });
					throw;
				}
				num2 += text.Length * 2;
				SPXmlDocCache.documentCache.Add(text, xmlDocument, true, false, num2);
			}
			return xmlDocument;
		}

		// Token: 0x0600F76E RID: 63342 RVA: 0x00608E54 File Offset: 0x00607054
		public static XmlDocument GetLocalizedXmlDocument(string pathTemplateRelativeXml, SPFeatureDefinition featdef, CultureInfo ciDesiredCulture)
		{
			int num = ((null != featdef) ? featdef.CompatibilityLevel : 15);
			return SPXmlDocCache.GetLocalizedXmlDocument(pathTemplateRelativeXml, featdef, num, ciDesiredCulture);
		}

		// Token: 0x0600F76F RID: 63343 RVA: 0x00608E7E File Offset: 0x0060707E
		public static XmlDocument GetLocalizedXmlDocument(string pathTemplateRelativeXml, int compatibilityLevel, CultureInfo ciDesiredCulture)
		{
			return SPXmlDocCache.GetLocalizedXmlDocument(pathTemplateRelativeXml, null, compatibilityLevel, ciDesiredCulture);
		}

		// Token: 0x0600F770 RID: 63344 RVA: 0x00608E8C File Offset: 0x0060708C
		private static XmlDocument GetLocalizedXmlDocument(string pathTemplateRelativeXml, SPFeatureDefinition featdef, int compatibilityLevel, CultureInfo ciDesiredCulture)
		{
			if (ciDesiredCulture == CultureInfo.InvariantCulture)
			{
				return SPXmlDocCache.GetGlobalXmlDocument(pathTemplateRelativeXml, featdef, compatibilityLevel);
			}
			XmlDocument xmlDocument = null;
			string text = SPXmlDocCache.BuildKey(compatibilityLevel, pathTemplateRelativeXml, ciDesiredCulture);
			if (!SPXmlDocCache.documentCache.TryGetValue(text, out xmlDocument))
			{
				int num = 0;
				string text2 = SPXmlDocCache.TemplateRelativeToAbsolutePath(pathTemplateRelativeXml, compatibilityLevel);
				text2 = SPUtility.GetGenericSetupPathWithFallback(text2, compatibilityLevel);
				try
				{
					SPXmlDocCache.GetLocalizedXmlDocumentFullPath(text2, featdef, compatibilityLevel, ciDesiredCulture, out xmlDocument, out num);
				}
				catch (Exception ex)
				{
					string text3 = ex.ToString();
					XmlException ex2 = ex as XmlException;
					if (ex2 != null)
					{
						string text4 = SPXmlDocCache.SecurityTrimmedSetupPath(pathTemplateRelativeXml);
						text3 = SPResource.GetString(CultureInfo.InvariantCulture, "XmlDocCacheFailedToParseXml", new object[] { text4, ex2.LineNumber, ex2.LinePosition }) + ":\n" + ex2.ToString();
					}
					ULS.SendTraceTag(926246753U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { text3 });
					throw;
				}
				num += text.Length * 2;
				SPXmlDocCache.documentCache.Add(text, xmlDocument, true, false, num);
			}
			return xmlDocument;
		}

		// Token: 0x0600F771 RID: 63345 RVA: 0x0060926C File Offset: 0x0060746C
		private static void GetGlobalXmlDocumentFullPath(string pathAbsolute, SPFeatureDefinition featdef, int compatibilityLevel, out XmlDocument xdRetrieved, out int sizeOfInBytesRetrieved)
		{
			XmlDocument xmlDocument = new XmlDocument();
			int num = 0;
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
						ULS.SendTraceTag(2209441U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Medium, "Failed on try1 to load XML document at path '{0}': {1}", new object[] { pathAbsolute, ex });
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
						int num2 = pathAbsolute.Length - text.Length - 3;
						if (num2 >= 1 && (Path.DirectorySeparatorChar == pathAbsolute[num2 - 1] || Path.AltDirectorySeparatorChar == pathAbsolute[num2 - 1]) && char.IsDigit(pathAbsolute[num2]) && char.IsDigit(pathAbsolute[num2 + 1]) && (Path.DirectorySeparatorChar == pathAbsolute[num2 + 2] || Path.AltDirectorySeparatorChar == pathAbsolute[num2 + 2]))
						{
							int num3 = Convert.ToInt32(pathAbsolute.Substring(num2, 2), CultureInfo.InvariantCulture);
							if (num3 > 12)
							{
								string text2 = pathAbsolute.Substring(0, num2);
								string text3 = pathAbsolute.Substring(num2 + 2);
								string text4 = null;
								while (--num3 >= 12)
								{
									text4 = text2 + num3.ToString(CultureInfo.InvariantCulture) + text3;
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
										ULS.SendTraceTag(2209442U, ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.Medium, "Failed on try2 to load XML document at path '{0}': {1}", new object[] { text4, ex2 });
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
					xmlDocument.Load(fstrm);
					num = (int)fstrm.Length;
				}
				else
				{
					SPXmlDocCache.GetLocalizedXmlDocumentFullPath(pathAbsolute, featdef, compatLevel, CultureInfo.InvariantCulture, out xmlDocument, out num);
				}
			}
			finally
			{
				if (fstrm != null)
				{
					fstrm.Close();
				}
			}
			xdRetrieved = xmlDocument;
			sizeOfInBytesRetrieved = num;
		}

		// Token: 0x0600F772 RID: 63346 RVA: 0x00609344 File Offset: 0x00607544
		private static void GetLocalizedXmlDocumentFullPath(string pathAbsoluteXml, SPFeatureDefinition featdef, int compatibilityLevel, CultureInfo ciDesiredCulture, out XmlDocument xdRetrieved, out int sizeOfInBytesRetrieved)
		{
			xdRetrieved = null;
			sizeOfInBytesRetrieved = 0;
			Guid guid = Guid.Empty;
			string text = null;
			string text2 = null;
			int num = compatibilityLevel;
			if (featdef != null)
			{
				guid = featdef.Id;
				text = featdef.RootDirectory;
				text2 = featdef.DefaultResourceFile;
				num = featdef.CompatibilityLevel;
			}
			uint num2 = (uint)((ciDesiredCulture == CultureInfo.InvariantCulture) ? 0 : ciDesiredCulture.LCID);
			string text3;
			using (SPRequest requestNoAuth = SPFarm.RequestNoAuth)
			{
				text3 = requestNoAuth.LocalizeXml(pathAbsoluteXml, guid.ToString(), text, num2, num, text2, null, null);
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text3)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			sizeOfInBytesRetrieved = text3.Length * 2;
			xdRetrieved = xmlDocument;
		}

		// Token: 0x0600F773 RID: 63347 RVA: 0x00609434 File Offset: 0x00607634
		private static string TemplateRelativeToAbsolutePath(string pathTemplateRelative, int compatibilityLevel)
		{
			return SPUtility.GetVersionedGenericSetupPath("Template" + Path.DirectorySeparatorChar + pathTemplateRelative, compatibilityLevel);
		}

		// Token: 0x0600F774 RID: 63348 RVA: 0x00609454 File Offset: 0x00607654
		private static string SecurityTrimmedSetupPath(string pathTemplateRelative)
		{
			string text = 16.ToString(CultureInfo.InvariantCulture);
			return string.Concat(new object[]
			{
				text,
				Path.DirectorySeparatorChar,
				"Template",
				Path.DirectorySeparatorChar,
				pathTemplateRelative
			});
		}

		// Token: 0x0600F775 RID: 63349 RVA: 0x006094AC File Offset: 0x006076AC
		private static string BuildKey(int compatibilityLevel, string pathTemplateRelative, CultureInfo ci)
		{
			return string.Concat(new string[]
			{
				pathTemplateRelative.ToLowerInvariant(),
				"|",
				compatibilityLevel.ToString(CultureInfo.InvariantCulture),
				"|",
				ci.Name
			});
		}

		// Token: 0x040099CD RID: 39373
		private static SPObjectCache<string, XmlDocument> documentCache = SPXmlDocCache.Initialize();
	}
}
