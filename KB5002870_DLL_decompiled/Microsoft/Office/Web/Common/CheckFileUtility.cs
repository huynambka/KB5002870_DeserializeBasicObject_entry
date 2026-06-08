using System;
using System.Web;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public class CheckFileUtility
{
	public const string InvalidHostCanaryRedirectParameter = "wdHCRedir";

	private readonly ApplicationSettingsProvider _applicationSettingsProvider;

	private readonly DocumentSettingsProvider _documentSettingsProvider;

	private readonly HttpContext _context;

	public LicenseCheckStatus LicenseCheckStatus { get; set; }

	public CheckFileUtility(ApplicationSettingsProvider appliactionSettingsProvider, DocumentSettingsProvider documentSettingsProvider, HttpContext context)
	{
		_applicationSettingsProvider = appliactionSettingsProvider;
		_documentSettingsProvider = documentSettingsProvider;
		_context = context;
		if (_applicationSettingsProvider.Get(ApplicationSettings.BooleanSettings.LicenseCheckForEditIsEnabled))
		{
			InitLicenseCheckStatus();
		}
	}

	public CheckFileResult SetupBaseDocument(BaseDocument baseDoc, BaseUser user, OfficeApplicationId applicationId, IFeatureSettings featureSettings, out string urlToRedirect)
	{
		urlToRedirect = string.Empty;
		if (baseDoc == null)
		{
			return CheckFileResult.NotRun;
		}
		CheckFileResult result = CheckFileResult.UnknownError;
		try
		{
			long checkFileInfoStartTime = DateUtil.ToJavaScriptUTCTime(DateTime.UtcNow);
			CheckFile(baseDoc, user, featureSettings, applicationId, _applicationSettingsProvider.BootAppFromMiniCheck);
			long checkFileInfoEndTime = DateUtil.ToJavaScriptUTCTime(DateTime.UtcNow);
			UploadTemplateForCreateNew(baseDoc, user, featureSettings);
			string traceMessage = DataMiningLoggingUtils.FormatSingleValue("WacFlighting", "FlightId", baseDoc.FlightId);
			Log.TraceTag(4216328u, (LogCategory)822, Log.Level.Info, traceMessage);
			if (baseDoc.LimitedEdit)
			{
				baseDoc.DeclareRestrictedUse("LimitedEdit");
			}
			_documentSettingsProvider.AreRoamingAppsEnabled = RoamingUtils.AreRoamingAppsEnabled(_context.Request, baseDoc);
			_documentSettingsProvider.CheckFileInfoStartTime = checkFileInfoStartTime;
			_documentSettingsProvider.CheckFileInfoEndTime = checkFileInfoEndTime;
			result = CheckFileResult.Success;
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			if (!(ex is FileUnknownException))
			{
				if (ex is ConfigErrorException)
				{
					result = CheckFileResult.ConfigError;
					_documentSettingsProvider.HasConfigError = true;
				}
				Log.TraceTag(23210114u, (LogCategory)385, Log.Level.Error, "Exception from CheckBaseDocument: {0}", ex);
			}
			else if (ex.InnerException != null)
			{
				if (ex.InnerException is WopiUserUnauthorizedException)
				{
					result = CheckFileResult.UserUnauthorized;
				}
				else if (ex.InnerException is FileUnknownException)
				{
					result = CheckFileResult.FileUnknown;
				}
				else if (ex.InnerException is UnexpectedErrorException)
				{
					result = CheckFileResult.UnexpectedError;
				}
				Log.TraceTag(25297984u, (LogCategory)385, Log.Level.Error, "FileUnknownException with InnerException from CheckBaseDocument, InnerException: {0}", ex.InnerException);
			}
			if (ex is InvalidHostCanaryException)
			{
				RetryCheckWithoutCanary(baseDoc, user, featureSettings);
			}
			if (ex is HostCheckOperationException ex2)
			{
				_documentSettingsProvider.HostOperationHttpStatusCode = ex2.HttpStatusCode;
			}
			_documentSettingsProvider.FileSourceId = baseDoc.FileSourceId;
			_documentSettingsProvider.ClusterId = baseDoc.ClusterId;
			_documentSettingsProvider.ExtraErrorInfo = baseDoc.InternalExtraErrorInfo ?? string.Empty;
			Log.TraceTag(23210115u, (LogCategory)385, Log.Level.Error, "FileUnknownException while loading the app. [FileSourceId: {0}] [ClusterId: {1}] [ExtraErrorInfo: {2}]", _documentSettingsProvider.FileSourceId, _documentSettingsProvider.ClusterId, baseDoc.InternalExtraErrorInfo);
		}
		UpdateLicenseStatus(baseDoc, applicationId, out urlToRedirect);
		return result;
	}

	public void CheckFile(BaseDocument baseDoc, BaseUser user, IFeatureSettings featureSettings, OfficeApplicationId applicationId, bool isBootAppFromMiniCheck)
	{
		ActivateHostRequestLoggingIfNeeded(baseDoc);
		baseDoc.ApplicationId = applicationId;
		if (!isBootAppFromMiniCheck || !baseDoc.IsMiniChecked)
		{
			if (_applicationSettingsProvider.IsPopout)
			{
				BaseDocumentCache.Instance.CheckBaseDocument(baseDoc, user, featureSettings.BaseDocumentRequiresVersion, string.IsNullOrEmpty(baseDoc.SessionContext));
			}
			else
			{
				CheckBaseDocument(featureSettings.BaseDocumentRequiresVersion, baseDoc, user);
			}
		}
		else
		{
			BaseDocumentCache.Instance.UpdateCheckedBaseDocInCache(baseDoc, user, featureSettings.BaseDocumentRequiresVersion);
		}
	}

	public void CheckBaseDocument(bool baseDocumentRequiresVersion, BaseDocument baseDoc, BaseUser user)
	{
		CheckBaseDocument(baseDocumentRequiresVersion, baseDoc, user, _context);
	}

	public static void CheckBaseDocument(bool baseDocumentRequiresVersion, BaseDocument baseDoc, BaseUser user, HttpContext context)
	{
		string canary = HostEnvironment.MainStorage.GetCanary(context);
		BaseDocumentCache.Instance.CheckBaseDocument(baseDoc, user, baseDocumentRequiresVersion, canary, string.IsNullOrEmpty(baseDoc.SessionContext));
	}

	public void UploadTemplateForCreateNew(BaseDocument baseDoc, BaseUser user, IFeatureSettings featureSettings)
	{
		HttpContextBase httpContextBase = new HttpContextWrapper(_context);
		if (_applicationSettingsProvider.Get(ApplicationSettings.BooleanSettings.UploadTemplateOnBootIsEnabled) && AApplication.IsTemplateUploadNecessary(baseDoc, httpContextBase))
		{
			string templateNameFromContext = TemplateUploader.Instance.GetTemplateNameFromContext(httpContextBase);
			string valueFromContext = TemplateUploader.Instance.GetValueFromContext(httpContextBase, "wdomextemplateclient");
			string valueFromContext2 = TemplateUploader.Instance.GetValueFromContext(httpContextBase, "wdcampaignid");
			string valueFromContext3 = TemplateUploader.Instance.GetValueFromContext(httpContextBase, "wdomexsessionid");
			Log.TraceTag(23210116u, (LogCategory)385, Log.Level.Info, "Template Name in CreatNew web request: {0}, OmexSessionIdPresent: {1}", templateNameFromContext, (!string.IsNullOrWhiteSpace(valueFromContext3)).ToString());
			if (!_documentSettingsProvider.SkipTemplateUploadInCreateNew(baseDoc))
			{
				Log.TraceTag(23210117u, (LogCategory)385, Log.Level.Info, "Template upload not skipped in frame request.");
				int templateLcid = TemplateUploader.Instance.GetTemplateLcid(user, httpContextBase.Request.Url.AbsoluteUri);
				AApplication.UploadTemplate(baseDoc, user, featureSettings.BaseDocumentRequiresVersion, templateNameFromContext, templateLcid, valueFromContext, valueFromContext2, valueFromContext3);
			}
		}
	}

	private void ActivateHostRequestLoggingIfNeeded(BaseDocument baseDoc)
	{
		if (_applicationSettingsProvider.LogHostRequests)
		{
			string sessionIdFromCurrentContextItems = ConfigSettingsUtil.GetSessionIdFromCurrentContextItems();
			if (!string.IsNullOrEmpty(sessionIdFromCurrentContextItems))
			{
				baseDoc.ActivateHostRequestLogging(sessionIdFromCurrentContextItems);
			}
		}
	}

	private void RetryCheckWithoutCanary(BaseDocument baseDoc, BaseUser user, IFeatureSettings featureSettings)
	{
		BaseDocument baseDocument = null;
		try
		{
			if (!_applicationSettingsProvider.Get(ApplicationSettings.BooleanSettings.ReloadHostPageWhenHostCanaryInvalid))
			{
				Log.TraceTag(23210118u, (LogCategory)385, Log.Level.Info, "RetryCheckWithoutCanary: ReloadHostPageWhenHostCanaryInvalid is disabled.  Exiting without retrying check.");
				return;
			}
			if (!string.IsNullOrEmpty(_context.Request.QueryString["wdHCRedir"]))
			{
				Log.TraceTag(23210119u, (LogCategory)385, Log.Level.Info, "RetryCheckWithoutCanary: Already redirected once due to an invalid host canary.  Not doing so again.");
				return;
			}
			Log.TraceTag(23210120u, (LogCategory)385, Log.Level.Info, "RetryCheckWithoutCanary: Retrying check without the canary to determine where to redirect the outer frame.");
			baseDocument = HostEnvironment.MainStorage.CreateBaseDocumentFromContext(_context);
			ActivateHostRequestLoggingIfNeeded(baseDocument);
			BaseDocumentCache.Instance.CheckBaseDocument(baseDocument, user, featureSettings.BaseDocumentRequiresVersion, string.IsNullOrEmpty(baseDoc.SessionContext));
			_documentSettingsProvider.IsHostCanaryInvalid = true;
			_documentSettingsProvider.HostEditUrl = baseDocument.HostEditUrl;
			_documentSettingsProvider.HostViewUrl = baseDocument.HostViewUrl;
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			ExceptionReporting.ReportExceptionTag(23210121u, (LogCategory)385, ex, "RetryCheckWithoutCanary: Caught Exception while trying to call check without a canary to redirect the outer frame.  Eating exception.  App is expected to fail to load.");
		}
	}

	private void UpdateLicenseStatus(BaseDocument baseDoc, OfficeApplicationId applicationId, out string urlToRedirect)
	{
		urlToRedirect = string.Empty;
		if (LicenseCheckStatus == LicenseCheckStatus.NotNeeded)
		{
			return;
		}
		if (baseDoc == null)
		{
			Log.TraceTag(23210122u, (LogCategory)660, Log.Level.Warning, "License check will not be performed because BaseDocument representation is NULL.");
			LicenseCheckStatus = LicenseCheckStatus.NotNeeded;
			return;
		}
		if (LicensedUserHelper.ShouldBypassLicenseCheck(baseDoc))
		{
			LicenseCheckStatus = LicenseCheckStatus.NotNeeded;
			return;
		}
		LicenseInfo licenseInfo = HostEnvironment.MainStorage.CheckLicenseStatus(applicationId, new HttpContextWrapper(_context), baseDoc);
		urlToRedirect = licenseInfo.UrlToRedirect;
		if (!licenseInfo.HasValidLicense)
		{
			LicenseCheckStatus = LicenseCheckStatus.Failed;
		}
		else
		{
			LicenseCheckStatus = LicenseCheckStatus.Succeeded;
		}
	}

	private void InitLicenseCheckStatus()
	{
		if (_context.Request.QueryString[CommonConstants.LicensedUserParamName] == CommonConstants.LicensedUserIsTrueParamValue)
		{
			if (_applicationSettingsProvider.Get(ApplicationSettings.BooleanSettings.LicenseCheckForEditIsEnabled))
			{
				Log.TraceTag(23210123u, (LogCategory)660, Log.Level.Info, "Request is from a licensed user and license check feature is enabled");
				LicenseCheckStatus = LicenseCheckStatus.CheckPending;
			}
			else
			{
				Log.TraceTag(23210124u, (LogCategory)660, Log.Level.Info, "Request is from a licensed user, but license check feature is disabled in BRS");
				LicenseCheckStatus = LicenseCheckStatus.NotNeeded;
			}
		}
		else
		{
			LicenseCheckStatus = LicenseCheckStatus.NotNeeded;
		}
	}
}
