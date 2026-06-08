using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.HtmlTrans;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TransformDoneHandler : ISPConversionProcessor
{
	public const string TransformDoneHandlerClassName = "Microsoft.SharePoint.Publishing.Internal.TransformDoneHandler";

	private static Regex headRe = new Regex("<head>(.*)</head>", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

	private static Regex styleRe = new Regex("(<style>.*</style>)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

	private static Regex bodyRe = new Regex("<body[^>]*>(.*)</body>", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

	internal static string PreparePostProcessing(Guid htmlLayoutBodyFieldId, Guid htmlLayoutStylesFieldId, Guid siteId, Guid webId, string pageUrl, bool isUpdate)
	{
		TransformationStateStore o = new TransformationStateStore(htmlLayoutBodyFieldId, htmlLayoutStylesFieldId, siteId, webId, pageUrl, isUpdate);
		StringWriter stringWriter = null;
		XmlWriter xmlWriter = null;
		try
		{
			stringWriter = new StringWriter(new StringBuilder(), CultureInfo.InvariantCulture);
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.OmitXmlDeclaration = true;
			xmlWriter = XmlWriter.Create(stringWriter, xmlWriterSettings);
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(TransformationStateStore));
			xmlSerializer.Serialize(xmlWriter, o);
			return stringWriter.GetStringBuilder().ToString();
		}
		finally
		{
			xmlWriter?.Close();
			stringWriter?.Close();
		}
	}

	private static void InjectTransformedHtmlIntoField(byte[] input, SPListItem pageToUpdate, Guid bodyFieldId, Guid stylesFieldId)
	{
		using MemoryStream stream = new MemoryStream(input);
		using StreamReader streamReader = new StreamReader(stream);
		string text = streamReader.ReadToEnd();
		string text2 = string.Empty;
		Match match = headRe.Match(text);
		if (match.Success)
		{
			string value = match.Groups[1].Value;
			text = headRe.Replace(text, "");
			Match match2 = styleRe.Match(value);
			StringBuilder stringBuilder = new StringBuilder(value.Length);
			while (match2.Success)
			{
				stringBuilder.Append(match2.Groups[1].Value);
				match2 = match2.NextMatch();
			}
			if (stringBuilder.Length > 0)
			{
				text2 = stringBuilder.ToString();
			}
		}
		Match match3 = bodyRe.Match(text);
		if (match3.Success)
		{
			text = match3.Groups[1].Value;
		}
		pageToUpdate[bodyFieldId] = text;
		if (stylesFieldId != Guid.Empty && !string.IsNullOrEmpty(text2))
		{
			try
			{
				pageToUpdate[stylesFieldId] = text2;
				return;
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(913322548u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "exception {0} trying to write the styles extracted from the <head> tag: {1}\n\nto the field {2} of the page", ex.Message, text2, stylesFieldId);
				return;
			}
		}
	}

	byte[] ISPConversionProcessor.PreProcess(SPExecutingConversionRequest etr, byte[] bitsIn)
	{
		return bitsIn;
	}

	private static SPSite GetSite(string accountName, Guid siteId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		SPSite val = new SPSite(siteId);
		try
		{
			SPUser val2 = val.RootWeb.SiteUsers[accountName];
			return new SPSite(val.Url, val2.UserToken);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	void ISPConversionProcessor.PostProcess(SPExecutingConversionRequest etr, CreateDCInfo cdti, out bool runDefaultPostProcessing)
	{
		//IL_0087: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Invalid comparison between Unknown and I4
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Invalid comparison between Unknown and I4
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Invalid comparison between Unknown and I4
		runDefaultPostProcessing = false;
		string text = RcaUtilities.ExtractRcaContextFromConverterSettings(etr.ConfigInfo);
		if (!string.IsNullOrEmpty(text))
		{
			TransformationStateStore transformationStateStore = CommonUtilities.DeserializeObjectFromXml<TransformationStateStore>(text);
			if (transformationStateStore != null)
			{
				SPSite site = GetSite(etr.AccountName, transformationStateStore.PageSiteId);
				try
				{
					SPWeb val = site.OpenWeb(transformationStateStore.PageWebId);
					try
					{
						SPListItem listItem = val.GetListItem(CommonUtilities.ConcatUrls(val.Url, transformationStateStore.PageUrl));
						if ((int)cdti.ce == 0)
						{
							try
							{
								InjectTransformedHtmlIntoField(cdti.rgbMainFile, listItem, transformationStateStore.LayoutBodyFieldId, transformationStateStore.LayoutStylesFieldId);
							}
							catch (SPException ex)
							{
								SPException ex2 = ex;
								ULS.SendTraceTag(929460067u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "exception {0} in the callback handler trying to update the HTML, callstack: {1}", ((Exception)(object)ex2).Message, ((Exception)(object)ex2).StackTrace);
								ULSEvent.eventCmsRcaExceptionWhileInjecting_s.Send(((object)ex2).ToString());
								listItem.Properties["RcaPostProcessError"] = ((Exception)(object)ex2).Message;
								((SPItem)listItem).Update();
								throw;
							}
							RcaUtilities.SetPagificationState(listItem, RcaUtilities.PagificationState.SynchronizedWithSource);
							if (!transformationStateStore.IsUpdate)
							{
								listItem.Properties["RcaContentField"] = transformationStateStore.LayoutBodyFieldId.ToString();
								listItem.Properties["RcaStylesField"] = transformationStateStore.LayoutStylesFieldId.ToString();
								listItem.Properties["RcaTransformerId"] = etr.ConverterId.ToString();
							}
							if (!string.IsNullOrEmpty(cdti.ErrorString))
							{
								listItem.Properties["ConversionLog"] = RcaUtilities.ConvertPlainTextToHtml(cdti.ErrorString);
								ULSEvent.eventCmsRcaConversionWarnings_ss.Send(listItem.Url, cdti.ErrorString);
							}
							if (listItem.Properties["RcaPostProcessError"] != null)
							{
								listItem.Properties.Remove("RcaPostProcessError");
							}
							((SPItem)listItem).Update();
							return;
						}
						string text2 = Resources.GetFormattedString("CreatePageFromDocDlcError", ((object)cdti.ce).ToString());
						ULS.SendTraceTag(943289954u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "error code {0} from the document conversions framework in the callback handler", ((object)cdti.ce).ToString());
						listItem.Properties["RcaPostProcessError"] = text2;
						((SPItem)listItem).Update();
						if ((int)cdti.ce == 9)
						{
							return;
						}
						ULSEvent.eventCmsRcaDlcError_s.Send(((object)cdti.ce).ToString());
						CreationErrorType ce = cdti.ce;
						if ((int)ce != 3)
						{
							if ((int)ce == 10)
							{
								text2 = Resources.GetString("ErrorRcaConversionPending");
							}
						}
						else
						{
							text2 = Resources.GetString("ErrorRcaConversionConverterFailure");
							if (!string.IsNullOrEmpty(cdti.ErrorString))
							{
								ULSEvent.eventCmsRcaConversionWarnings_ss.Send(listItem.Url, cdti.ErrorString);
							}
						}
						throw new DocumentToPublishingPageConversionException(text2);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)site)?.Dispose();
				}
			}
			ULS.SendTraceTag(913322551u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "error restoring the callback context object from XML {0}", text);
		}
		else
		{
			ULS.SendTraceTag(913322552u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "error extracting the callback context XML from converter config {0}", etr.ConfigInfo);
		}
	}
}
