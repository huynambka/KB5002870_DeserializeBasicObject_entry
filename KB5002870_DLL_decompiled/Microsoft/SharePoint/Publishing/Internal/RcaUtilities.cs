using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal static class RcaUtilities
{
	internal enum PagificationState
	{
		NotAnRcaPage,
		SynchronizedWithSource,
		HandEdited
	}

	private enum ConverterType
	{
		Custom,
		DocX,
		DocM,
		Xml,
		Infopath
	}

	private enum SqmFlags
	{
		StripStyles = 4,
		IsUpdate = 8,
		DoesInherit = 0x10
	}

	private struct ConverterMapEntry
	{
		public Guid tid;

		public ConverterType type;

		public ConverterMapEntry(string id, ConverterType t)
		{
			tid = new Guid(id);
			type = t;
		}
	}

	internal const string SrcDocLibAttributeName = "SourceDocLibUrl";

	internal const string AllocLimitHintAttributeName = "AllocationLimitHint";

	internal const string RcaConfigInformationRootElementName = "RcaTransformation";

	internal const string ConverterSettingsElementName = "ConverterSettings";

	internal const string TransformationContextElementName = "TransformationContext";

	internal const string FilePlaceHolderElementName = "FilePlaceHolder";

	internal const string FileReferenceUrlElementName = "Url";

	internal const string PropertyNameRcaConverterLog = "ConversionLog";

	internal const string PropertyNameRcaPostProcessError = "RcaPostProcessError";

	internal const int ConversionStatePollingInterval = 5000;

	private static readonly ConverterMapEntry[] converterMap = new ConverterMapEntry[4]
	{
		new ConverterMapEntry("6dfdc5b4-2a28-4a06-b0c6-ad3901e3a807", ConverterType.DocX),
		new ConverterMapEntry("888d770d-d3e9-4d60-8267-3c05ab059ef5", ConverterType.DocM),
		new ConverterMapEntry("853d58f5-13c3-46f8-8b81-3ca4abcad7b3", ConverterType.Infopath),
		new ConverterMapEntry("2798ee32-2961-4232-97dd-1a76b9aa6c6f", ConverterType.Xml)
	};

	internal static string ResolveFileReferences(string converterSpecificSettings)
	{
		//IL_0128: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		if (string.IsNullOrEmpty(converterSpecificSettings))
		{
			return string.Empty;
		}
		string result = converterSpecificSettings;
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(converterSpecificSettings)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			string text = "FilePlaceHolder";
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("//" + text);
			foreach (XmlNode item in xmlNodeList)
			{
				XmlAttribute xmlAttribute = item.Attributes["Url"];
				string text2 = string.Empty;
				if (xmlAttribute != null && xmlAttribute.Value != null)
				{
					text2 = xmlAttribute.Value;
				}
				if (string.IsNullOrEmpty(text2))
				{
					continue;
				}
				try
				{
					SPSite val = new SPSite(text2);
					try
					{
						SPWeb val2 = val.OpenWeb();
						try
						{
							SPFile file = val2.GetFile(text2);
							if (file == null)
							{
								throw new DocumentToPublishingPageConversionException(Resources.GetFormattedString("ErrorResolvingFilePlaceHolderReference", text2));
							}
							byte[] inArray = file.OpenBinary();
							item.InnerXml = Convert.ToBase64String(inArray);
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					ULS.SendTraceTag(913322553u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "exception {0} trying to resolve the converters file references from XML: {1}", ((Exception)(object)ex2).Message, converterSpecificSettings);
				}
				catch (UriFormatException)
				{
					ULS.SendTraceTag(926248811u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "URI format exception trying to resolve the converters file reference: {0}", text2);
					throw new DocumentToPublishingPageConversionException(Resources.GetFormattedString("ErrorResolvingFilePlaceHolderReference", text2));
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(926248812u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "file not found trying to resolve the converters file reference: {0}", text2);
					throw new DocumentToPublishingPageConversionException(Resources.GetFormattedString("ErrorResolvingFilePlaceHolderReference", text2));
				}
			}
			result = xmlDocument.OuterXml;
		}
		catch (XmlException ex5)
		{
			ULS.SendTraceTag(913322593u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "exception {0} trying to resolve the converters file references from XML: {1}", ex5.Message, converterSpecificSettings);
		}
		return result;
	}

	internal static ulong GetMaxFileByteLen(SPSite site, Guid transformerId)
	{
		SPDocumentConverter converter = site.WebApplication.DocumentConverters.GetConverter(transformerId);
		int maxFileSize = converter.MaxFileSize;
		if (maxFileSize == SPDocumentConverter.NoFileSizeLimit || maxFileSize < 0)
		{
			return 0uL;
		}
		return checked((ulong)maxFileSize * 1024);
	}

	internal static string GetFullConverterSettingsXmlString(string srcDocLibUrl, string converterSpecificSettings, string transformationContext, SPSite site, Guid transformerId)
	{
		ulong maxFileByteLen = GetMaxFileByteLen(site, transformerId);
		StringWriter stringWriter = new StringWriter(new StringBuilder(), CultureInfo.InvariantCulture);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		xmlTextWriter.WriteStartElement("RcaTransformation");
		xmlTextWriter.WriteStartElement("ConverterSettings");
		xmlTextWriter.WriteAttributeString("SourceDocLibUrl", srcDocLibUrl);
		if (maxFileByteLen != 0)
		{
			xmlTextWriter.WriteAttributeString("AllocationLimitHint", maxFileByteLen.ToString(CultureInfo.InvariantCulture));
		}
		xmlTextWriter.WriteRaw(ResolveFileReferences(converterSpecificSettings));
		xmlTextWriter.WriteFullEndElement();
		xmlTextWriter.WriteStartElement("TransformationContext");
		xmlTextWriter.WriteRaw(transformationContext);
		xmlTextWriter.WriteFullEndElement();
		xmlTextWriter.WriteFullEndElement();
		return stringWriter.GetStringBuilder().ToString();
	}

	internal static string ExtractRcaContextFromConverterSettings(string settings)
	{
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(settings)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("//TransformationContext");
		string result = string.Empty;
		if (xmlNodeList.Count == 1)
		{
			result = xmlNodeList[0].InnerXml;
		}
		return result;
	}

	public static PageLayout GetLayoutFromWeb(SPWeb web, uint layoutId)
	{
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(web);
		PageLayout[] availablePageLayouts = publishingWeb.GetAvailablePageLayouts();
		PageLayout[] array = availablePageLayouts;
		foreach (PageLayout pageLayout in array)
		{
			if (((SPItem)pageLayout.baseListItem).ID == layoutId)
			{
				return pageLayout;
			}
		}
		return null;
	}

	public static SPContentType GetContentTypeTemplateFromFile(SPFile file, SPWeb web)
	{
		SPListItem item = file.Item;
		string text = item[SPBuiltInFieldId.ContentType] as string;
		SPContentType val = web.AvailableContentTypes[text];
		if (val == null)
		{
			val = item.ContentType.Parent;
		}
		return val;
	}

	public static bool IsTransformerInstalled(SPSite site, Guid transformerId)
	{
		SPWebApplication webApplication = site.WebApplication;
		return (SPPersistedObject)(object)webApplication.DocumentConverters.GetConverter(transformerId) != (SPPersistedObject)null;
	}

	public static SPContentType FindContentTypeFromWeb(SPWeb web, string ctid)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(ctid);
		SPWeb val2 = web;
		SPContentType val3 = null;
		while (val2 != null && val3 == null)
		{
			val3 = val2.ContentTypes[val];
			val2 = val2.ParentWeb;
		}
		return val3;
	}

	internal static void WriteLinkDataToSourceFile(SPFile srcFile, CrossSiteIdentifier pageId, bool versioningEnabled, string pageUrl)
	{
		//IL_006b: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		try
		{
			bool flag = false;
			if (srcFile.Item.Properties != null)
			{
				if (versioningEnabled && (int)srcFile.CheckOutType == 2)
				{
					srcFile.CheckOut();
					flag = true;
				}
				srcFile.Item.Properties["RcaPageId"] = pageId.ToString();
				((SPItem)srcFile.Item).Update();
				if (flag)
				{
					srcFile.CheckIn(Resources.GetFormattedString("CreatePageFromDocSourceFileCheckinComment", pageUrl));
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(913322594u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "error setting RCA properties on source document {0}, exception {1}", srcFile.Item.Url, ((Exception)(object)ex2).Message);
			ULSEvent.eventCmsRcaCannotSetRcaPropertiesOnSourceDocument_ss.Send(srcFile.Item.Url, ((object)ex2).ToString());
		}
	}

	internal static PublishingPage GetPreviousRcaPageFromFile(SPFile file, SPUserToken currentUserToken, SPUrlZone zone, out SPSite pageSite, out SPWeb pageWeb)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		PublishingPage publishingPage = null;
		CrossSiteIdentifier crossSiteIdentifier = new CrossSiteIdentifier();
		pageSite = null;
		pageWeb = null;
		try
		{
			if (crossSiteIdentifier.InitializeFromPropertiesOfItem(file.Item, "RcaPageId"))
			{
				if (currentUserToken != null)
				{
					pageSite = new SPSite(crossSiteIdentifier.SiteId, zone, currentUserToken);
				}
				else
				{
					pageSite = new SPSite(crossSiteIdentifier.SiteId, zone);
				}
				if (pageSite != null)
				{
					pageWeb = pageSite.OpenWeb(crossSiteIdentifier.WebId);
					if (pageWeb != null)
					{
						PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(pageWeb);
						publishingPage = publishingWeb.GetPublishingPage(crossSiteIdentifier.ItemId);
					}
				}
			}
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(913322595u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "can't find previously converted page with page ID {0}, exception {1} - might be that this document has stale custom properties", crossSiteIdentifier.ToString(), ex.Message);
		}
		catch (ArgumentException)
		{
		}
		finally
		{
			if (publishingPage == null)
			{
				if (pageWeb != null)
				{
					pageWeb.Close();
					pageWeb = null;
				}
				if (pageSite != null)
				{
					pageSite.Close();
					pageWeb = null;
				}
			}
		}
		return publishingPage;
	}

	internal static PagificationState GetPagificationState(SPListItem page)
	{
		int num = 0;
		object obj = page.Properties["RcaPageState"];
		if (obj != null)
		{
			return (PagificationState)checked((int)Convert.ToUInt32(obj, CultureInfo.InvariantCulture));
		}
		return PagificationState.NotAnRcaPage;
	}

	internal static void SetPagificationState(SPListItem page, PagificationState state)
	{
		page.Properties["RcaPageState"] = (int)state;
	}

	internal static string ConvertPlainTextToHtml(string plaintext)
	{
		StringBuilder stringBuilder = new StringBuilder(checked(plaintext.Length * 2));
		StringReader stringReader = new StringReader(plaintext);
		string text = null;
		do
		{
			text = stringReader.ReadLine();
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.Append(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text));
				stringBuilder.Append("<br>");
			}
		}
		while (!string.IsNullOrEmpty(text));
		return stringBuilder.ToString();
	}

	internal static SPFileConversionResult DoSyncConversionWithAsyncRetry(SPFile fileToConvert, Guid transformerId, string converterConfig, PageConversionPriority priority)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		SPFileConversionResult val = (SPFileConversionResult)7;
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		Guid empty = Guid.Empty;
		if (priority == PageConversionPriority.Immediately)
		{
			val = fileToConvert.Convert(transformerId, string.Empty, converterConfig, executingAssembly.FullName, "Microsoft.SharePoint.Publishing.Internal.TransformDoneHandler", (byte)1, string.Empty, false, true, ref empty);
			if ((int)val == 6)
			{
				ULSEvent.eventCmsRcaSyncConversionFailedForLackOfLaunchers.Send();
				if (priority == PageConversionPriority.Immediately)
				{
					priority = PageConversionPriority.High;
				}
				val = DoAsyncConversion(fileToConvert, transformerId, converterConfig, priority);
			}
		}
		else
		{
			val = DoAsyncConversion(fileToConvert, transformerId, converterConfig, priority);
		}
		return val;
	}

	internal static SPFileConversionResult DoAsyncConversion(SPFile fileToConvert, Guid transformerId, string converterConfig, PageConversionPriority priority)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		SPFileConversionResult val = (SPFileConversionResult)7;
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		Guid empty = Guid.Empty;
		val = fileToConvert.Convert(transformerId, string.Empty, converterConfig, executingAssembly.FullName, "Microsoft.SharePoint.Publishing.Internal.TransformDoneHandler", checked((byte)priority), string.Empty, false, false, ref empty);
		if ((int)val == 0)
		{
			int num = 0;
			int conversionStatePollingInterval = GetConversionStatePollingInterval(priority);
			SPFileConversionState conversionState = fileToConvert.GetConversionState(transformerId, empty);
			while ((int)conversionState == 2)
			{
				Thread.Sleep(conversionStatePollingInterval);
				num = checked(num + conversionStatePollingInterval);
				conversionState = fileToConvert.GetConversionState(transformerId, empty);
			}
			if ((int)conversionState != 1)
			{
				val = (SPFileConversionResult)7;
				ULS.SendTraceTag(913322597u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "async conversion ended with state {0}", ((object)conversionState).ToString());
			}
		}
		return val;
	}

	internal static int GetConversionStatePollingInterval(PageConversionPriority priority)
	{
		int result = 5000;
		if (priority != PageConversionPriority.Immediately)
		{
			result = 20000;
		}
		return result;
	}

	internal static string GetAbsoluteUrlOfFile(SPFile file)
	{
		return CommonUtilities.ConcatUrls(file.ParentFolder.ParentWeb.Url, file.Url);
	}

	internal static RcaContentTypeProperties GetEffectiveRcaProperties(SPContentType ct, Guid tid)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		string converterGuid = tid.ToString();
		RcaContentTypeProperties rcaContentTypeProperties = new RcaContentTypeProperties(ct, converterGuid);
		if (rcaContentTypeProperties.InheritSettingsFromParent)
		{
			for (SPContentType val = ct.Parent; val != null; val = ((!(val.Parent.Id != val.Id)) ? null : val.Parent))
			{
				rcaContentTypeProperties = new RcaContentTypeProperties(val, converterGuid);
				if (!rcaContentTypeProperties.InheritSettingsFromParent)
				{
					break;
				}
			}
		}
		return rcaContentTypeProperties;
	}

	internal static void CheckAndThrowConversionFailureException(SPFileConversionResult result, string errorString, string resultString, PublishingPage page)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected I4, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		switch (result - 2)
		{
		case 2:
			ULS.SendTraceTag(947288432u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "conversion failed because document conversion is disabled");
			throw new DocumentToPublishingPageConversionException(Resources.GetString("ErrorRcaConversionDisabled"));
		case 0:
			ULS.SendTraceTag(946235757u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "conversion failed because the document is currently being converted");
			throw new DocumentToPublishingPageConversionException(Resources.GetString("ErrorRcaConversionPending"));
		case 3:
			ULS.SendTraceTag(946235758u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "conversion failed because the document conversion is blocked");
			throw new DocumentToPublishingPageConversionException(Resources.GetString("ErrorRcaConversionBlocked"));
		}
		if (!string.IsNullOrEmpty(errorString))
		{
			ULS.SendTraceTag(946235759u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "UpdateContentFromSourceDocument: encountered conversion error: {0}", errorString);
			throw new DocumentToPublishingPageConversionException(Resources.GetFormattedString("ErrorPagificationFailedWithErrorDescription", errorString));
		}
		if (!string.IsNullOrEmpty(resultString))
		{
			ULS.SendTraceTag(946235760u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "UpdateContentFromSourceDocument: encountered conversion warnings: {0}", resultString);
			throw new DocumentToPublishingPageConversionException(Resources.GetString("ErrorPagificationMitigatedSuccess"), resultString, page);
		}
		if ((int)result != 0)
		{
			ULS.SendTraceTag(946235761u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "conversion failed with result code {0}", result);
			throw new DocumentToPublishingPageConversionException(Resources.GetString("ErrorPagificationFailed"));
		}
	}

	internal static void LogToSqm(Guid tid, PageConversionPriority priority, RcaContentTypeProperties prop, bool isUpdate)
	{
		ConverterType converterType = ConverterType.Custom;
		ConverterMapEntry[] array = converterMap;
		for (int i = 0; i < array.Length; i++)
		{
			ConverterMapEntry converterMapEntry = array[i];
			Guid tid2 = converterMapEntry.tid;
			if (tid2.Equals(tid))
			{
				converterType = converterMapEntry.type;
				break;
			}
		}
		checked
		{
			uint num = (uint)priority;
			if (string.IsNullOrEmpty(prop.SelectedStylesField) || string.CompareOrdinal(prop.SelectedStylesField, Guid.Empty.ToString()) == 0)
			{
				num |= 4;
			}
			if (isUpdate)
			{
				num |= 8;
			}
			if (prop.InheritSettingsFromParent)
			{
				num |= 0x10;
			}
			SQM.AddTo3WideStream(SQMDP.DATAID_CMSDOCCONVERSIONSSTREAM, (uint)converterType, num, 0u);
		}
	}
}
