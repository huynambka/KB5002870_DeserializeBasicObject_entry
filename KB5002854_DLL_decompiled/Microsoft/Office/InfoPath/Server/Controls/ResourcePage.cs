using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.InfoPath.Server.Controls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ResourcePage : ProcessRequestPageBase, IHttpHandler, IRequiresCultureInfo
{
	private enum ResourceErrorType
	{
		None,
		ScriptDataManagerFailure,
		NoCultureOrBrowser,
		BadBrowserId,
		BadCultureId,
		BadViewPosition,
		NonExistentSolution,
		NonExistentResourceFile,
		BlockedResourceFile,
		NoCookieForCanary,
		InvalidCanary
	}

	internal const string BrowserQueryString = "browser";

	internal const string ViewQueryString = "view";

	internal const string ViewFileQueryString = "viewFile";

	internal const string SolutionIdQueryString = "solutionId";

	internal const string SolutionFileQueryString = "solutionFile";

	internal const string TemplateFileQueryString = "templateFile";

	internal const string CultureInfoScript = "culture";

	internal const string IFrameQueryString = "iframe";

	internal const string CssContentType = "text/css";

	internal const string HtmlContentType = "text/html";

	internal const string ScriptContentType = "application/x-javascript";

	private const string DisableWSSCaching = "DisableSettingBrowserCacheHeaders";

	bool IHttpHandler.IsReusable => true;

	public bool RequiresCultureInfo
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	protected internal override void ProcessRequestInternal(HttpContext context)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0034: Expected O, but got Unknown
		bool done = false;
		FirstChanceHandler.ExceptionFilter(false, (TryBlock)delegate
		{
			using (new GlobalStorageSingleContext())
			{
				done = HandleIFrameFile(context);
				if (done)
				{
					return;
				}
				done = HandleViewFile(context);
				if (done)
				{
					return;
				}
				done = HandleSolutionFile(context);
				if (done)
				{
					return;
				}
				done = HandleTemplateFile(context);
				if (done)
				{
					return;
				}
				done = HandleServerFile(context);
				if (done)
				{
					return;
				}
			}
			if (context != null && context.Request != null && context.Request.Url != null)
			{
				ULS.SendTraceTag(1831875435u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "A client requested an invalid resource file. - NoMatch - url: {0}", context.Request.Url.ToString());
			}
		}, (FilterBlock)delegate(Exception exception)
		{
			string text = "";
			if (context != null && context.Request != null)
			{
				text = context.Request.RawUrl;
			}
			ULS.ShipAssertTag(1831875436u, ULSCat.msoulscat_formservices_runtime, false, "Unhandled exception thrown while handling resource page request for {0}: {1}", text, exception.ToString());
			if (UserMessages.ShouldWatson(exception))
			{
				ULS.SendExceptionTag(1831875437u, ULSCat.msoulscat_formservices_runtime, exception, "Resource page failed to render", null);
				return true;
			}
			return false;
		}, (CatchBlock)null, (FinallyBlock)null);
	}

	private static bool HandleServerFile(HttpContext context)
	{
		BrowserType value = BrowserType.None;
		int result = -1;
		bool flag = false;
		string text = context.Request.QueryString["browser"];
		string text2 = context.Request.QueryString["culture"];
		flag = int.TryParse(text2, out result);
		if (string.IsNullOrEmpty(text) || !Browser.BrowserNameMap.TryGetValue(text, out value))
		{
			value = BrowserType.None;
		}
		if (!flag && value == BrowserType.None)
		{
			ULS.SendTraceTag(1831875439u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "A client requested an invalid resource file - ServerFile - invalidCultureId {0} or browser {1}.", text2, text);
			WriteEmptyScriptFile(context, ResourceErrorType.NoCultureOrBrowser);
			return true;
		}
		EnsureRequestIsCached(context);
		ServerScriptDataManager serverScriptDataManager;
		int index;
		try
		{
			if (result <= 0)
			{
				serverScriptDataManager = CultureInvariantDataManager.GetFromCache();
				index = (int)value;
			}
			else
			{
				serverScriptDataManager = CultureDataManager.GetFromCache();
				index = result;
			}
		}
		catch (InfoPathException)
		{
			ULS.ShipAssertTag(1831875440u, ULSCat.msoulscat_formservices_runtime, false, "An exception occurred downloading the culture script file");
			serverScriptDataManager = null;
			index = -1;
		}
		if (serverScriptDataManager == null)
		{
			ULS.SendTraceTag(1831875442u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "ServerScriptDataManager could not be created, the script file request for culture \"{0}\" and browser \"{1}\" will fail.", text2, text);
			WriteEmptyScriptFile(context, ResourceErrorType.ScriptDataManagerFailure);
			return true;
		}
		ServerScriptDataManagerEntry serverScriptDataManagerEntry = serverScriptDataManager.Item(index);
		if (serverScriptDataManagerEntry == null)
		{
			ULS.SendTraceTag(1831875444u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "A client requested an invalid resource file - ServerFile - missed entry for culture: {0} and browser {1}.", text2, text);
			WriteEmptyScriptFile(context, (result <= 0) ? ResourceErrorType.BadBrowserId : ResourceErrorType.BadCultureId);
			return true;
		}
		context.Response.ContentType = "application/x-javascript";
		serverScriptDataManagerEntry.CopyScriptFile(context.Response.OutputStream);
		context.Response.ContentEncoding = serverScriptDataManagerEntry.StreamEncoding;
		return true;
	}

	private static bool HandleIFrameFile(HttpContext context)
	{
		string strA = context.Request.QueryString["iframe"];
		if (string.Compare(strA, "Yes", StringComparison.OrdinalIgnoreCase) == 0)
		{
			context.Response.ContentType = "text/html";
			context.Response.Write("<html><body></body></html>");
			EnsureRequestIsCached(context);
			return true;
		}
		return false;
	}

	private static bool HandleSolutionFile(HttpContext context)
	{
		string text = context.Request.QueryString["solutionId"];
		string text2 = context.Request.QueryString["solutionFile"];
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
		{
			return false;
		}
		SPSite contextSite = SiteAndWebCache.Fetch().EnsureRequestSite();
		ResourceErrorType error = ResourceErrorType.None;
		Solution solutionAndVerifyCanary = GetSolutionAndVerifyCanary(context, text, contextSite, ref error);
		if (solutionAndVerifyCanary == null)
		{
			WriteEmptyScriptFile(context, error);
			return true;
		}
		Files files = solutionAndVerifyCanary.Files;
		if (!files.TryGetValue(text2, out var value))
		{
			ULS.SendTraceTag(1831875447u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "A client requested an non-existing resource file.");
			WriteEmptyScriptFile(context, ResourceErrorType.NonExistentResourceFile);
			return true;
		}
		if (!FormsServiceHelper.AllowedResourceFileExtensions.TryGetValue(value.Extension, out var value2))
		{
			ULS.SendTraceTag(1831875449u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "A client requested a blocked resource file.");
			WriteEmptyScriptFile(context, ResourceErrorType.BlockedResourceFile);
			return true;
		}
		if (solutionAndVerifyCanary.Information.SolutionId.Model == SolutionDeploymentModel.Admin)
		{
			EnsureRequestIsCached(context);
		}
		context.Response.ContentType = value2;
		context.Response.AppendHeader("Content-Disposition", "attachment");
		value.WriteFileTo(context.Response.OutputStream);
		return true;
	}

	private static bool HandleViewFile(HttpContext context)
	{
		string text = context.Request.QueryString["solutionId"];
		string text2 = context.Request.QueryString["browser"];
		string text3 = context.Request.QueryString["view"];
		string fileName = context.Request.QueryString["viewFile"];
		ConverterGeneratedFile converterGeneratedFile = UrlManager.ParseConverterGeneratedFile(fileName);
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3) || converterGeneratedFile == ConverterGeneratedFile.UnknownFile)
		{
			return false;
		}
		BrowserType value = BrowserType.None;
		if (!Browser.BrowserNameMap.TryGetValue(text2, out value))
		{
			ULS.SendTraceTag(1831875632u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "A client requested an invalid resource file - viewfile - unkownbrowser: {0}.", text2);
			WriteEmptyScriptFile(context, ResourceErrorType.BadBrowserId);
			return true;
		}
		SPSite contextSite = SiteAndWebCache.Fetch().EnsureRequestSite();
		ResourceErrorType error = ResourceErrorType.None;
		Solution solutionAndVerifyCanary = GetSolutionAndVerifyCanary(context, text, contextSite, ref error);
		if (solutionAndVerifyCanary == null)
		{
			WriteEmptyScriptFile(context, error);
			return true;
		}
		if (!int.TryParse(text3, out var result) || result < 0 || result >= solutionAndVerifyCanary.Views.Count)
		{
			ULS.SendTraceTag(1831875634u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "A client requested an invalid resource file - ViewFile - usupported viewposition: {0} for solution {1}.", result, text);
			WriteEmptyScriptFile(context, ResourceErrorType.BadViewPosition);
			return true;
		}
		switch (converterGeneratedFile)
		{
		case ConverterGeneratedFile.ViewStyles:
			context.Response.ContentType = "text/css";
			EnsureRequestIsCached(context);
			HandleFile(context, solutionAndVerifyCanary.Views[result].GeneratedFiles[value].CssFile, allowCompression: true);
			return true;
		case ConverterGeneratedFile.ViewScript:
			context.Response.ContentType = "application/x-javascript";
			EnsureRequestIsCached(context);
			HandleFile(context, solutionAndVerifyCanary.Views[result].GeneratedFiles[value].ViewScriptFile, allowCompression: true);
			return true;
		default:
			return false;
		}
	}

	private static Solution GetSolutionAndVerifyCanary(HttpContext context, string solutionId, SPSite contextSite, ref ResourceErrorType error)
	{
		Solution solution = null;
		SolutionIdentity solutionIdentity = null;
		try
		{
			solutionIdentity = new SolutionIdentity(solutionId);
		}
		catch (InfoPathLocalizedException)
		{
		}
		if (solutionIdentity != null)
		{
			solution = SolutionCache.GetSolutionById(contextSite, solutionIdentity);
		}
		if (solution == null)
		{
			ULS.SendTraceTag(1831875637u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "A client requested an invalid resource file. - GetSolutionAndVerifyCanary - for solution: {0}", solutionId);
			error = ResourceErrorType.NonExistentSolution;
			return null;
		}
		try
		{
			if (!Canary.VerifyCanaryFromCookie(context, contextSite, solution))
			{
				error = ResourceErrorType.NoCookieForCanary;
				return null;
			}
			return solution;
		}
		catch (InfoPathLocalizedException)
		{
			ULS.ShipAssertTag(1831875638u, ULSCat.msoulscat_formservices_runtime, false, "WARNING: Invalid Canary for view file.");
			error = ResourceErrorType.InvalidCanary;
			return null;
		}
	}

	private static bool HandleTemplateFile(HttpContext context)
	{
		//IL_0201: Expected O, but got Unknown
		//IL_0344: Expected O, but got Unknown
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Expected O, but got Unknown
		string text = context.Request.QueryString["templateFile"];
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (text.StartsWith("urn:", StringComparison.Ordinal))
		{
			FormsService local = FormsService.GetLocal();
			FormTemplate formTemplate = local.FormTemplates.Item(text);
			if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantFindUrn);
			}
			if (!formTemplate.WorkflowEnabled)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationUrnNotWorkflowEnabled);
			}
			string originalFileName = formTemplate.OriginalFileName;
			string physicalFilePath = formTemplate.GetLatestVersion().PhysicalFilePath;
			context.Response.ContentType = "application/octet-stream";
			FilePathUtils.AddFileDownloadHttpHeader(context, originalFileName);
			context.Response.WriteFile(physicalFilePath);
		}
		else
		{
			try
			{
				Uri absoluteXsnUri = GetAbsoluteXsnUri(text);
				SPSite currentSite = SiteAndWebCache.Fetch().EnsureRequestSite();
				SPWeb val = SiteAndWebCache.Fetch().EnsureRequestWeb();
				if (!((SPSecurableObject)val).DoesUserHavePermissions((SPBasePermissions)65536))
				{
					ULS.SendTraceTag(1831875639u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormResourcePage - file ({0}) requested through FormResource.aspx page by user without permissions on the web:{1}", text, val.Url);
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantAccessXsn, text);
				}
				CheckSameSiteCollection(absoluteXsnUri, currentSite);
				bool flag = false;
				using (new AllowAccessDeniedException(allowAccessDenied: true))
				{
					try
					{
						SPFile file = val.GetFile(absoluteXsnUri.AbsoluteUri);
						SendFile(context, file);
					}
					catch (UnauthorizedAccessException)
					{
						if (!val.IsRootWeb)
						{
							ULS.SendTraceTag(1831875640u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormResourcePage - user does not have permissiosn to stream down file requested through FormResource.aspx page:{0}", text);
							throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantAccessXsn, text);
						}
						flag = true;
					}
					catch (ArgumentException)
					{
						if (val.IsRootWeb)
						{
							ULS.SendTraceTag(1831875641u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormResourcePage - file from different Web requested through FormResource.aspx page:{0}", text);
							throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantAccessXsn, text);
						}
						flag = true;
					}
					catch (SPException ex3)
					{
						SPException ex4 = ex3;
						ULS.SendTraceTag(1831875681u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormResourcePage - accessing file :{0} requested through FormResource.aspx failed with Exception:{1}", text, ((Exception)(object)ex4).Message);
						throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantAccessXsn, text);
					}
				}
				if (flag)
				{
					SPSite val2 = new SPSite(absoluteXsnUri.AbsoluteUri, SPUserToken.SystemAccount);
					try
					{
						SPWeb val3 = val2.OpenWeb();
						try
						{
							if (!val3.IsRootWeb)
							{
								ULS.SendTraceTag(1831875682u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormResourcePage - file from different Web requested through FormResource.aspx page:{0}", text);
								throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantAccessXsn, text);
							}
							SPFile val4 = null;
							try
							{
								val4 = val3.GetFile(absoluteXsnUri.AbsoluteUri);
							}
							catch (ArgumentException)
							{
								ULS.SendTraceTag(1831875683u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormResourcePage - file from different Web requested through FormResource.aspx page:{0}", text);
								throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantAccessXsn, text);
							}
							if (val4.DocumentLibrary == null || !((SPList)val4.ParentFolder.DocumentLibrary).AllowEveryoneViewItems)
							{
								ULS.SendTraceTag(1831875685u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormResourcePage - file :{0} requested through FormResource.aspx is not located in library marked as AllowEveryoneViewItems", text);
								throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantAccessXsn, text);
							}
							try
							{
								SendFile(context, val4);
							}
							catch (SPException ex6)
							{
								SPException ex7 = ex6;
								ULS.SendTraceTag(1831875684u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormResourcePage - accessing file :{0} requested through FormResource.aspx failed with Exception:{1}", text, ((Exception)(object)ex7).Message);
								throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantAccessXsn, text);
							}
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
			}
			finally
			{
				SiteAndWebCache.Clear();
			}
		}
		return true;
	}

	private static Uri GetAbsoluteXsnUri(string templateFileName)
	{
		if (!Uri.TryCreate(templateFileName, UriKind.Absolute, out var result))
		{
			ULS.SendTraceTag(1831875686u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormResourcePage - Template file with Invalid URL requested through FormResource.aspx page:{0}", templateFileName);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantAccessXsn, templateFileName);
		}
		string fileName = Path.GetFileName(result.AbsolutePath);
		string extension = Path.GetExtension(fileName);
		if (!extension.Equals(".xsn", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(1831875687u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormResourcePage - Non-XSN file requested through FormResource.aspx page:{0}", templateFileName);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantAccessXsn, templateFileName);
		}
		return result;
	}

	private static void CheckSameSiteCollection(Uri absoluteXsnUri, SPSite currentSite)
	{
		//IL_007d: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		string absoluteUri = absoluteXsnUri.AbsoluteUri;
		try
		{
			SPSite val = new SPSite(absoluteXsnUri.AbsoluteUri);
			try
			{
				if (currentSite.ID != val.ID)
				{
					ULS.SendTraceTag(1831875688u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormResourcePage - file from different Web requested through FormResource.aspx page:{0}. Expected:{1}", absoluteUri, currentSite.Url);
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantAccessXsn, absoluteUri);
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
			ULS.SendTraceTag(1831875689u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormResourcePage - finding file for XSN requested through FormResource.aspx page:{0} failed with:{1}", absoluteUri, ((Exception)(object)ex2).Message);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantAccessXsn, absoluteUri);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(1831875690u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "FormResourcePage - Template file with URL pointing to non-existing site requested through FormResource.aspx page:{0}", absoluteUri);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCantAccessXsn, absoluteUri);
		}
	}

	private static void SendFile(HttpContext context, SPFile file)
	{
		byte[] array = file.OpenBinary();
		string fileName = Path.GetFileName(file.ServerRelativeUrl);
		context.Response.ContentType = "application/octet-stream";
		FilePathUtils.AddFileDownloadHttpHeader(context, fileName);
		context.Response.AppendHeader("ETag", file.ETag);
		context.Response.OutputStream.Write(array, 0, array.Length);
	}

	private static void WriteEmptyScriptFile(HttpContext context, ResourceErrorType error)
	{
		context.Response.ContentType = "application/x-javascript";
		if (error != ResourceErrorType.None && error != ResourceErrorType.NonExistentSolution)
		{
			context.Response.Write("LoadedScriptFiles.boolServerError = true;\r\n");
		}
		context.Response.Cache.SetExpires(DateTime.Now.AddSeconds(1.0));
	}

	private static void HandleFile(HttpContext context, SolutionFile file, bool allowCompression)
	{
		ContentCodingAgent contentCodingAgent = new ContentCodingAgent(context.Request);
		if (!allowCompression)
		{
			file.WriteFileTo(context.Response.OutputStream);
		}
		else if (contentCodingAgent != null)
		{
			switch (contentCodingAgent.PreferredContentCoding)
			{
			case ContentCoding.GZip:
			case ContentCoding.XGZip:
				contentCodingAgent.AddContentEncodingHeader(context.Response);
				file.WriteCompressedFileTo(context.Response.OutputStream);
				break;
			case ContentCoding.Identity:
				contentCodingAgent.AddContentEncodingHeader(context.Response);
				file.WriteFileTo(context.Response.OutputStream);
				break;
			case ContentCoding.NotSupported:
				context.Response.StatusCode = 406;
				break;
			}
		}
	}

	private static void EnsureRequestIsCached(HttpContext context)
	{
		context.Response.Cache.SetExpires(DateTime.Now.AddYears(1));
	}

	protected override void Render(HtmlTextWriter writer)
	{
	}
}
