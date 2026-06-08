using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileSync;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Vroom.Exceptions;
using WinLive.SkyShared.Infrastructure.Utilities.Threading.Tasks;

namespace Microsoft.SharePoint.ApplicationPages;

public class Download : UnsecuredLayoutsPageBase
{
	private class PreconditionFailedException : Exception
	{
	}

	private SPWeb m_web;

	private static readonly Guid DownloadHeaderSwitch = new Guid("7AE93ADA-B4D0-4575-B9A3-5E727AE7237A");

	private static readonly Guid SupportPoundPercent = new Guid("A83F1489-2246-48EF-9A5A-749E5B8B99D1");

	private static readonly Guid DisableDeltaRedirectKillswitchId = new Guid("FBA0A89F-64A1-4C0D-A1C5-5CD2AE042B05");

	private bool? m_bTranslate;

	private string m_ExceptionHandler;

	private Guid SkySyncThrottlingDownload = new Guid("87b1915c-f918-4c51-881b-1793e4d23738");

	private Guid VroomErrorFormatting = new Guid("C594A671-1168-4461-867F-040A9C47F005");

	private static Guid AuditNGSCSyncChunkSizesKillSwitch = new Guid("31cf7e04-2ea0-4e28-8d64-55af3421e274");

	private static Guid PODSFileAccessKillSwitchId = new Guid("5D28166B-250F-4A83-B23F-49F5DA86B91E");

	private static Guid RemoveFileSyncDownloadPartialEventsKillSwitch = new Guid("1850d54c-d2c1-4d96-92a8-a707217bf354");

	private static Guid downloadPermissiveOverride = new Guid("66bec7f5-ec38-411b-86f9-b6366683cc43");

	protected internal override bool DisableDeltaRedirect
	{
		get
		{
			if (!SPKillSwitch.IsActivated(DisableDeltaRedirectKillswitchId, "4/07/2017", "Fix OfficeMain:3339077"))
			{
				return true;
			}
			return false;
		}
	}

	protected override bool AllowAnonymousAccess => true;

	private bool Translate
	{
		get
		{
			if (!m_bTranslate.HasValue)
			{
				m_bTranslate = true;
				string text = ((Page)this).Request.Headers["Translate"];
				string text2 = ((Page)this).Request.QueryString["Translate"];
				string text3 = text ?? text2;
				if (text3 != null && text3.Length > 0 && (text3[0] == 'F' || text3[0] == 'f'))
				{
					m_bTranslate = false;
				}
			}
			return m_bTranslate.Value;
		}
	}

	private string ApiVersion
	{
		get
		{
			if (string.IsNullOrEmpty(m_ExceptionHandler))
			{
				string text = ((Page)this).Request.QueryString["ApiVersion"];
				if (!string.IsNullOrEmpty(text))
				{
					m_ExceptionHandler = text;
				}
			}
			return m_ExceptionHandler;
		}
	}

	private bool IsLastFileRangeRequested { get; set; }

	protected SPWeb Web
	{
		get
		{
			if (m_web == null)
			{
				SPContext val = ((SPContext.Current != null && SPContext.Current.HasRemoteContext) ? SPContext.Current.GetRemoteContext() : SPContext.Current);
				if (val != null)
				{
					m_web = val.Web;
				}
				if (m_web == null)
				{
					m_web = SPControl.GetContextWeb(((Control)(object)this).Context);
				}
			}
			return m_web;
		}
	}

	private string ResolveIdToFileRef(SPDocumentLibrary list, int id)
	{
		try
		{
			SPListItem itemByIdSelectedFields = ((SPList)list).GetItemByIdSelectedFields(id, new string[1] { "FileRef" });
			return ((SPItem)itemByIdSelectedFields)["FileRef"].ToString();
		}
		catch
		{
		}
		return string.Empty;
	}

	protected override void TryToRedirectMobileAccess()
	{
	}

	protected override void OnPreInit(EventArgs e)
	{
		if (!SPKillSwitch.IsActivated(DisableDeltaRedirectKillswitchId, "4/07/2017", "Fix OfficeMain:3339077"))
		{
			((DeltaPage)this).SuppressDelta = true;
		}
		((UnsecuredLayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		try
		{
			OnLoadInternal();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20256545u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)10, "Exception caught (Translate: {0}): {1}", new object[2] { Translate, ex });
			if (Translate || ex is ThreadAbortException)
			{
				throw;
			}
			SPException ex2 = null;
			if (ex is PreconditionFailedException)
			{
				((Page)this).Response.StatusCode = 412;
			}
			else
			{
				if (!SPKillSwitch.IsActivated(VroomErrorFormatting, "7/25/2017", "VroomErrorFormatting") && !string.IsNullOrEmpty(ApiVersion) && ApiVersion.Equals("2.0", StringComparison.Ordinal))
				{
					HttpResponseMessage errorResponseFromException = VroomExceptionConverter.GetErrorResponseFromException(ex);
					((Page)this).Response.StatusCode = (int)errorResponseFromException.StatusCode;
					((Page)this).Response.Clear();
					TaskExtensions.RunToCompletion(errorResponseFromException.Content.CopyToAsync(((Page)this).Response.OutputStream), -1, default(CancellationToken));
					((Page)this).Response.Flush();
					((Page)this).Response.End();
					return;
				}
				if (ex is FileNotFoundException)
				{
					((Page)this).Response.StatusCode = 404;
				}
				else if ((ex2 = (SPException)(object)((ex is SPException) ? ex : null)) != null && (ex2.ErrorCode == -2147217328 || ex2.ErrorCode == -2147217327 || ex2.ErrorCode == -2147217326 || ex2.ErrorCode == -2147217325 || ex2.ErrorCode == -2147217324 || ex2.ErrorCode == -2147217323))
				{
					((Page)this).Response.StatusCode = 400;
					((Page)this).Response.Headers.Add("X-Virus-Infected", "true");
				}
				else
				{
					((Page)this).Response.StatusCode = 500;
					ULS.SendTraceTag(20256546u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)10, "Returning Http 500 for exception type {0}", new object[1] { ex.GetType() });
				}
			}
			((Page)this).Response.Clear();
			((Page)this).Response.Flush();
			((Page)this).Response.End();
		}
	}

	private void OnLoadInternal()
	{
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Invalid comparison between Unknown and I4
		HttpContext current = HttpContext.Current;
		if (IsNGSCDownloadRequest() && !SPKillSwitch.IsActivated(SkySyncThrottlingDownload, "9/8/2016", "ContextStore_SkySyncThrottling"))
		{
			SPSiteNGSCResourceTallyCache.ApplyToThread(Web.Site);
			CheckThrottlingState(current);
		}
		int statusCode = current.Response.StatusCode;
		string statusDescription = current.Response.StatusDescription;
		if (CrossOriginResourceSharingUtil.ProcessCrossOriginRequest((HttpContextBase)new HttpContextWrapper(current), false))
		{
			if (statusCode == 403 || current.Response.StatusCode != 403)
			{
				return;
			}
			current.Response.StatusCode = statusCode;
			current.Response.StatusDescription = statusDescription;
		}
		Stream prefetchStream = (Stream)current.Items["prefetchStream"];
		SPSharingLinkHandler val = SPSharingLinkHandler.Create(current);
		try
		{
			if (val.IsShareByLinkRequest)
			{
				ULS.SendTraceTag(2163457u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)50, "Download.OnLoad : This is a valid ShareByLink request");
				if (val.ValidateForOpen(false) && val.IsDownloadSupported)
				{
					object fileOrFolderObjectAsUser = val.FileOrFolderObjectAsUser;
					SPFile val2 = (SPFile)((fileOrFolderObjectAsUser is SPFile) ? fileOrFolderObjectAsUser : null);
					if (val2 != null && val2.Item != null)
					{
						m_web = val.WebAsUser;
						WriteFileInternal(val2.ServerRelativePath, val2, prefetchStream);
						return;
					}
				}
				else if ((int)val.Error == 31)
				{
					SPShareByLinkHelper.HandlePasswordRequiredResponse(current);
					return;
				}
				bool isPreAuthUrl = val.IsPreAuthUrl;
				SPUtility.TransferToErrorPageInternal(val.ErrorTitle, val.ErrorMessage, (string)null, (string)null, isPreAuthUrl ? 404 : 200);
				return;
			}
			ULS.SendTraceTag(2163458u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)50, "Download.OnLoad : This is not a ShareByLink request.");
			string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "SourceUrl");
			if (!string.IsNullOrEmpty(value))
			{
				WriteFile(value, prefetchStream);
				return;
			}
			string value2 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "UniqueId");
			if (!string.IsNullOrEmpty(value2))
			{
				Guid uniqueId = new Guid(value2);
				WriteFile(uniqueId, prefetchStream);
				return;
			}
			string value3 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "ResourceLcid");
			if (!string.IsNullOrEmpty(value3))
			{
				WriteResourceFile(value3);
			}
			else
			{
				WriteImageFile();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void WriteFile(Guid uniqueId, Stream prefetchStream = null)
	{
		SPFile file = Web.GetFile(uniqueId);
		WriteFileInternal(file.ServerRelativePath, file, prefetchStream);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "7d5fd35b-7c0d-4121-9d09-2cd1edf40089" })]
	private void WriteFile(string sourceUrl, Stream prefetchStream = null)
	{
		SPFile file = ((SPKillSwitch.IsActivated(new Guid("B865B370-BA83-4A8E-B011-C65F638B43F2"), "10/25/2016", "Use SPResourcePath KillSwitch") || SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportPoundHash)) ? Web.GetFile(sourceUrl) : Web.GetFile(SPResourcePath.FromDecodedUrl(sourceUrl)));
		if (SPKillSwitch.IsActivated(new Guid("48D647B2-02C2-49E4-ACFE-2335462F77EE"), "10/25/2016", "Don't canonicalize Download sourceUrl KillSwitch"))
		{
			sourceUrl = Utility.CanonicalizeFullOrRelativeUrl(sourceUrl, false);
		}
		WriteFileInternal(SPResourcePath.FromDecodedUrl(sourceUrl), file, prefetchStream);
	}

	private bool IsNGSCDownloadRequest()
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "UserAgent");
		return string.Equals("SkySync", value, StringComparison.CurrentCultureIgnoreCase);
	}

	private void WriteFileInternal(SPResourcePath sourceUrl, SPFile file, Stream prefetchStream = null)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		SPResourcePath val = default(SPResourcePath);
		SPResourcePath val2 = default(SPResourcePath);
		Utility.SplitUrl(sourceUrl, ref val, ref val2);
		try
		{
			_ = file.Name;
		}
		catch (ArgumentException)
		{
			((Page)this).Response.StatusCode = 404;
			((Page)this).Response.Clear();
			((Page)this).Response.Flush();
			((Page)this).Response.End();
			return;
		}
		SuppressActivityLoggingScope val3 = SuppressActivityLoggingScope.CreateTargetedSuppression(file.FullUrl);
		long length;
		try
		{
			SPFileOpenBinaryParameters val4 = new SPFileOpenBinaryParameters();
			val4.ThrowOnVirusFound = true;
			SPFileOpenBinaryParameters val5 = val4;
			using Stream stream = prefetchStream ?? file.OpenBinaryStream(val5);
			length = stream.Length;
			if (val2.DecodedUrl.EndsWith("XML", StringComparison.InvariantCultureIgnoreCase))
			{
				((Page)this).Response.ContentType = "text/xml";
			}
			else
			{
				((Page)this).Response.ContentType = MimeMapping.GetMimeMapping(file.Name);
			}
			AddContentDispositionHeader(val2);
			if (file.IsIRMed && val5.FileInfo.fileEncrypted != 0 && !Translate)
			{
				AddEncryptedFileHash(stream);
			}
			if (!SPFarm.CheckFlag((ServerDebugFlags)3101) && !file.IsIRMed)
			{
				if (!WriteByteRangeRequests(stream, file, ((Page)this).Response.ContentType))
				{
					((Page)this).Response.StatusCode = 416;
					((Page)this).Response.Clear();
					((Page)this).Response.Flush();
					((Page)this).Response.End();
					return;
				}
			}
			else
			{
				((Page)this).Response.AppendHeader("Content-Length", stream.Length.ToString("G", CultureInfo.InvariantCulture));
				if ((VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseQueryStringParametersForDownload) && ((Page)this).Request.QueryString["_wm"] == "parallelreads") || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseParallelReadsFromDownloadAspx))
				{
					SPHttpIOUtility.WriteFileToResponse(file, ((Control)(object)this).Context, 0L, stream.Length);
				}
				else
				{
					SPUtility.WriteStreamToResponse(stream, ((Control)(object)this).Context, 0L, stream.Length);
				}
				((Page)this).Response.Flush();
				IsLastFileRangeRequested = true;
			}
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		SPAnalyticsUsageEntry.LogAnalyticsEvent(1, SPUrlUtility.CombineUrl(file.Web.Url, file.Url));
		WriteFileDownloadActivity(file, length);
	}

	private void AddEncryptedFileHash(Stream strmFile)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		byte[] inArray = null;
		SPMonitoredScope val = new SPMonitoredScope("AddEncryptedFileHash");
		try
		{
			inArray = SPUtility.ComputeQuickXorHash(strmFile);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		string value = Convert.ToBase64String(inArray);
		((Page)this).Response.AppendHeader("X-IrmHash", value);
		strmFile.Position = 0L;
	}

	private void CheckThrottlingState(HttpContext currentContext)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		SPWebApplication webApplication = Web.Site.WebApplication;
		HealthScoreThrottingState throttingState = webApplication.SyncClientThrottlingSettings.GetThrottingState(webApplication);
		ThrottlingOverrideState throttleOverrideState = SkySyncThrottlingHelper.GetThrottleOverrideState(currentContext);
		ThrottlingState xThrottlingState = SkySyncThrottlingHelper.GetXThrottlingState(currentContext);
		int retryInterval = webApplication.SyncClientThrottlingSettings.GetRetryInterval(xThrottlingState.RetriedTimes);
		if (SkySyncThrottlingHelper.ShouldBudgetedThrottle(Web.Site, throttingState, throttleOverrideState))
		{
			AppendResponseHeader("Retry-After", retryInterval.ToString(CultureInfo.InvariantCulture));
			AppendResponseHeader("X-ThrottlingState", xThrottlingState.NextThrottlingState().Serialize());
		}
		else if (SkySyncThrottlingHelper.ShouldFullThrottle(throttingState, throttleOverrideState, (RequestType)0))
		{
			ULS.SendTraceTag(20709467u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SkySync, (ULSTraceLevel)50, "SkySyncThrottling|Download|ServiceUnAvailable:SiteID={0}, X-ThrottlingState={1}, Retry-After={2}, Next-X-ThrottlingState={3}, ThrottlingOverrideState={4}", new object[5]
			{
				Web.Site.ID,
				xThrottlingState.Serialize(),
				retryInterval,
				xThrottlingState.NextThrottlingState().Serialize(),
				throttleOverrideState
			});
			((Page)this).Response.StatusCode = 503;
			AppendResponseHeader("Retry-After", retryInterval.ToString(CultureInfo.InvariantCulture));
			AppendResponseHeader("X-ThrottlingState", xThrottlingState.NextThrottlingState().Serialize());
			((Page)this).Response.Clear();
			((Page)this).Response.Flush();
			((Page)this).Response.End();
		}
		else
		{
			if (SkySyncThrottlingHelper.IsPreviousThrottled(currentContext))
			{
				ULS.SendTraceTag(20709468u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SkySync, (ULSTraceLevel)50, "SkySyncThrottling|Download|SendEmptyXThrottingState: Site={0}", new object[1] { Web.Site.ID });
				AppendResponseHeader("X-ThrottlingState", string.Empty);
			}
			ULS.SendTraceTag(20709469u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SkySync, (ULSTraceLevel)100, "SkySyncThrottling|Download|HealthyRequest: Site={0}", new object[1] { Web.Site.ID });
		}
	}

	private Guid TryParseGuidFromRequestHeaders(string key)
	{
		Guid result = Guid.Empty;
		if (HttpContext.Current != null && HttpContext.Current.Request.Headers[key] != null)
		{
			Guid.TryParse(HttpContext.Current.Request.Headers[key].ToString(), out result);
		}
		return result;
	}

	private void AppendResponseHeader(string headerKey, string headerValue)
	{
		if (headerKey != null && headerValue != null)
		{
			((Page)this).Response.AppendHeader(headerKey, headerValue);
		}
	}

	private void WriteFileDownloadActivity(SPFile file, long cbFile)
	{
		if (HttpContext.Current != null && SPUtility.IsNgscClient(HttpContext.Current.Request))
		{
			if (!SPKillSwitch.IsActivated(RemoveFileSyncDownloadPartialEventsKillSwitch, "6/21/2017", "SNAP_ContentStore_RemoveFileSyncDownloadedPartialEventKillSwitch"))
			{
				if (IsLastFileRangeRequested)
				{
					SPFile.WriteSyncAuditLog(file, (SharePointAuditOperation)86, TryParseGuidFromRequestHeaders("X-MachineId"), TryParseGuidFromRequestHeaders("X-MachineDomainInfo"), cbFile);
				}
			}
			else
			{
				long result = 0L;
				long.TryParse(HttpContext.Current.Response.Headers["Content-Length"], out result);
				SPFile.WriteSyncAuditLog(file, (SharePointAuditOperation)(IsLastFileRangeRequested ? 86 : 88), TryParseGuidFromRequestHeaders("X-MachineId"), TryParseGuidFromRequestHeaders("X-MachineDomainInfo"), result);
			}
		}
		else if (!SPKillSwitch.IsActivated(PODSFileAccessKillSwitchId, "6/20/2017", "MI6_PODSFileAccess") && HttpContext.Current != null && SPUtility.IsPODSRequest(HttpContext.Current.Request) && SPUtilityInternal.IsUserAuthenticated && SPApplicationRequestHelper.IsOAuthRequest(HttpContext.Current))
		{
			SPFile.WriteFileActivityLog(file, (SharePointAuditOperation)107, (SPResourcePath)null, (string)null, (string)null, default(Guid), default(Guid), false, 0L);
		}
		else
		{
			SPFile.WriteFileActivityLog(file, (SharePointAuditOperation)33, (SPResourcePath)null, (string)null, (string)null, default(Guid), default(Guid), true, 0L);
		}
	}

	private void WriteImageFile()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		string text = "";
		string text2 = "";
		try
		{
			int value = SPRequestParameterUtility.GetValue<int?>(((Control)(object)this).Page.Request, "Version").Value;
			if (value > 3 || value < 0)
			{
				throw new ArgumentException();
			}
			Guid value2 = SPRequestParameterUtility.GetValue<Guid?>(((Control)(object)this).Page.Request, "List").Value;
			SPDocumentLibrary list = (SPDocumentLibrary)Web.Lists[value2];
			string text3 = ResolveIdToFileRef(list, SPRequestParameterUtility.GetValue<int?>(((Control)(object)this).Page.Request, "ItemId").Value);
			if (text3 == string.Empty)
			{
				throw new ArgumentException();
			}
			int num = text3.LastIndexOf('/');
			int num2 = text3.LastIndexOf('.');
			string text4 = "";
			string text5 = "";
			if (num2 >= 0 && num >= 0 && num2 > num)
			{
				text4 = text3.Substring(num2 + 1, text3.Length - num2 - 1);
				text5 = text3.Substring(num + 1, num2 - num - 1);
				string text6 = text3.Substring(0, num);
				switch (value)
				{
				case 1:
					text = text6 + "/_t/" + text5 + "_" + text4 + ".jpg";
					break;
				case 2:
					text = text6 + "/_w/" + text5 + "_" + text4 + ".jpg";
					break;
				case 0:
					text = text3;
					break;
				}
			}
			text2 = text5;
			if (text4 != "")
			{
				text2 = text2 + "." + text4;
			}
		}
		catch
		{
			SPUtility.Redirect(Web.Site.Url, (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
		((Page)this).Response.Clear();
		((Page)this).Response.ContentType = "application/x-image";
		AddContentDispositionHeader(SPResourcePath.FromDecodedUrlUnsafe(text2, false));
		((Page)this).Response.AppendHeader("Content-Description", "PictureLibrary image file");
		SPFile val = (SPKillSwitch.IsActivated(new Guid("E0537DBA-F372-463D-AB5D-35A0519CC98C"), "09/05/2016", "Use SPResourcePath KillSwitch") ? Web.GetFile(text) : Web.GetFile(SPResourcePath.FromDecodedUrl(text)));
		using Stream stream = val.OpenBinaryStream();
		if (!SPFarm.CheckFlag((ServerDebugFlags)3101) && !val.IsIRMed)
		{
			if (!WriteByteRangeRequests(stream, val, ((Page)this).Response.ContentType))
			{
				((Page)this).Response.StatusCode = 416;
				((Page)this).Response.Clear();
				((Page)this).Response.Flush();
				((Page)this).Response.End();
			}
		}
		else
		{
			((Page)this).Response.AppendHeader("Content-Length", stream.Length.ToString("G", CultureInfo.InvariantCulture));
			SPUtility.WriteStreamToResponse(stream, ((Control)(object)this).Context, 0L, stream.Length);
			((Page)this).Response.Flush();
		}
	}

	private void WriteResourceFile(string resourceLcid)
	{
		int num = int.Parse(resourceLcid, CultureInfo.InvariantCulture);
		CultureInfo cultureInfo = new CultureInfo(num);
		bool flag = SPRequestParameterUtility.GetValue<bool?>(((Control)(object)this).Page.Request, "OnlyUnTranslated") ?? false;
		string text = Web.Title + "." + cultureInfo.Name + ".resx";
		((Page)this).Response.Clear();
		((Page)this).Response.ContentType = "application/octet-stream";
		AddContentDispositionHeader(SPResourcePath.FromDecodedUrlUnsafe(text, false));
		SPChunkedStream val = Web.ExportUserResources(num, flag);
		try
		{
			byte[] array = new byte[val.ChunkSize];
			int num2 = 0;
			do
			{
				num2 = ((Stream)(object)val).Read(array, 0, val.ChunkSize);
				if (num2 > 0)
				{
					if (num2 < val.ChunkSize)
					{
						byte[] array2 = new byte[num2];
						Array.Copy(array, array2, num2);
						((Page)this).Response.BinaryWrite(array2);
					}
					else
					{
						((Page)this).Response.BinaryWrite(array);
					}
				}
			}
			while (num2 > 0);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		((Page)this).Response.Flush();
	}

	private void AddContentDispositionHeader(SPResourcePath fileNamePath)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		bool flag = false;
		flag = Web != null && (int)Web.Site.WebApplication.BrowserFileHandling == 1;
		if (!SPKillSwitch.IsActivated(downloadPermissiveOverride, "09/25/2016", "downloadPermissiveOverride"))
		{
			flag &= !Web.SiteSubscriptionSettingsCache.PermissiveBrowserFileHandlingOverride;
		}
		if (flag)
		{
			((Page)this).Response.AppendHeader("X-Download-Options", "noopen");
		}
		string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(fileNamePath);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("attachment;");
		if (Utility.BrowserIsFF20OrAbove(((Control)(object)this).Page.Request.Browser) || SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(SupportPoundPercent, "12/30/2016", "Support PoundPercent for Theming"))
		{
			stringBuilder.Append("filename*=utf-8''");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(decodedUrlOrDefault));
			stringBuilder.Append(";");
		}
		stringBuilder.Append("filename=\"");
		stringBuilder.Append(SPHttpUtility.UrlEncodeFilenameForHttpHeader(decodedUrlOrDefault));
		stringBuilder.Append("\"");
		((Page)this).Response.AppendHeader("Content-Disposition", stringBuilder.ToString());
	}

	private bool CheckIfHeaders(SPFile file)
	{
		string text = ((Page)this).Request.Headers["If-Match"];
		if (text != null && text != "*" && file.ETag != text)
		{
			ULS.SendTraceTag(6317203u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)10, "CheckIfHeaders : [{0}] does not contain a valid ETag match.", new object[1] { text });
			if (!Translate)
			{
				throw new PreconditionFailedException();
			}
			return false;
		}
		if (((Page)this).Request.Headers["If-Range"] != null && file.ETag != ((Page)this).Request.Headers["If-Range"])
		{
			if (!DateTime.TryParse(((Page)this).Request.Headers["If-Range"], out var result))
			{
				ULS.SendTraceTag(6317204u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)10, "CheckIfHeaders : [{0}] is not a valid ETag match or DateTime format, returning full file", new object[1] { ((Page)this).Request.Headers["If-Range"] });
				return false;
			}
			if (result > DateTime.UtcNow)
			{
				ULS.SendTraceTag(6317205u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)10, "CheckIfHeaders : [{0}] was recently modified, returning full file", new object[1] { ((Page)this).Request.Headers["If-Range"] });
				return false;
			}
		}
		if (((Page)this).Request.Headers["If-Unmodified-Since"] != null)
		{
			if (!DateTime.TryParse(((Page)this).Request.Headers["If-Unmodified-Since"], out var result2))
			{
				ULS.SendTraceTag(6317206u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)10, "CheckIfHeaders : [{0}] is not a valid DateTime format, returning full file", new object[1] { ((Page)this).Request.Headers["If-Unmodified-Since"] });
				return false;
			}
			if (result2 > DateTime.UtcNow)
			{
				ULS.SendTraceTag(6317207u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)10, "CheckIfHeaders : [{0}] was recently modified, returning full file", new object[1] { ((Page)this).Request.Headers["If-Unmodified-Since"] });
				return false;
			}
		}
		return true;
	}

	private bool WriteByteRangeRequests(Stream strmFile, SPFile file, string contentType)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		((Page)this).Response.AppendHeader("Accept-Ranges", "bytes");
		((Page)this).Response.AppendHeader("ETag", file.ETag);
		HttpStreamByteRangeSet val = new HttpStreamByteRangeSet();
		string text = ((Page)this).Request.ServerVariables["HTTP_RANGE"];
		long cbFile = strmFile.Length;
		if (!string.IsNullOrEmpty(text))
		{
			if (!val.Parse(text))
			{
				ULS.SendTraceTag(6317208u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)10, "WriteByteRangeRequests : [{0}] is not a valid format for an http range header", new object[1] { text });
				return false;
			}
			((Page)this).Response.StatusCode = 206;
		}
		if (!val.ApplyStreamLength(cbFile))
		{
			ULS.SendTraceTag(6317209u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)10, "WriteByteRangeRequests : ranges requested in header [{0}] are not valid for file length [{1}]", new object[2] { text, cbFile });
			return false;
		}
		if (val.Count == 0 || !CheckIfHeaders(file))
		{
			((Page)this).Response.StatusCode = 200;
			((Page)this).Response.AppendHeader("Content-Length", cbFile.ToString("G", CultureInfo.InvariantCulture));
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseQueryStringParametersForDownload) && ((Page)this).Request.QueryString["_wm"] == "parallelreads")
			{
				SPHttpIOUtility.WriteFileToResponse(file, ((Control)(object)this).Context, 0L, cbFile);
			}
			else
			{
				SPUtility.WriteStreamToResponse(strmFile, ((Control)(object)this).Context, 0L, cbFile);
			}
		}
		else if (val.Count == 1)
		{
			HttpStreamByteRange first = val.GetFirst();
			((Page)this).Response.AppendHeader("Content-Range", $"bytes {first.Min}-{first.Max}/{cbFile}");
			((Page)this).Response.AppendHeader("Content-Length", first.Length().ToString("G", CultureInfo.InvariantCulture));
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseQueryStringParametersForDownload) && ((Page)this).Request.QueryString["_wm"] == "parallelreads")
			{
				SPHttpIOUtility.WriteFileToResponse(file, ((Control)(object)this).Context, first.Min, first.Length());
			}
			else
			{
				SPUtility.WriteStreamToResponse(strmFile, ((Control)(object)this).Context, first.Min, first.Length());
			}
			((Page)this).Response.Flush();
			((Page)this).Response.Clear();
		}
		else
		{
			Guid guid = Guid.NewGuid();
			((Page)this).Response.ContentType = $"multipart/byteranges; boundary={guid}";
			((Page)this).Response.AppendHeader("Content-Length", CalculateContentLength(val, guid, contentType, cbFile).ToString());
			foreach (HttpStreamByteRange item in val)
			{
				((Page)this).Response.Write($"\r\n--{guid}\r\nContent-Type: {contentType}\r\nContent-Range: bytes {item.Min}-{item.Max}/{cbFile}\r\n\r\n");
				SPUtility.WriteStreamToResponse(strmFile, ((Control)(object)this).Context, item.Min, item.Length());
				strmFile.Position = 0L;
			}
			((Page)this).Response.Write($"\r\n--{guid}--\r\n");
			((Page)this).Response.Flush();
			((Page)this).Response.Clear();
		}
		IsLastFileRangeRequested = val.Count == 0 || ((IEnumerable<HttpStreamByteRange>)val).Where((HttpStreamByteRange r) => r.Max == cbFile - 1).Any();
		return true;
	}

	private long CalculateContentLength(HttpStreamByteRangeSet ranges, Guid boundary, string contentType, long fileLength)
	{
		long num = ranges.Length();
		foreach (HttpStreamByteRange range in ranges)
		{
			num += $"\r\n--{boundary}\r\nContent-Type: {contentType}\r\nContent-Range: bytes {range.Min}-{range.Max}/{fileLength}\r\n\r\n".Length;
		}
		return num + $"\r\n--{boundary}--\r\n".Length;
	}
}
