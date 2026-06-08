using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.ConnectedServices.Identity;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.EnvironmentAdapters.FileUpload;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.AnonymousCreation;

[CLSCompliant(true)]
public abstract class AnonymousCreationSaveToHost : HttpTaskAsyncHandler
{
	internal delegate Task<AnonymousCreationSaveToHostStatusCode> SaveToHostFunction(AnonymousCreationSaveToHostState state);

	internal const string HealthParameter = "health";

	internal const string HealthValue = "1";

	internal const string IsBrsGloballyEnabledSettingName = "AnonymousEditingSaveToHostIsEnabled";

	private const string SaveToHostRootOperation = "SaveToHost";

	private const string WdPreviousSession = "wdPreviousSession";

	private static readonly Task<AnonymousCreationSaveToHostStatusCode> SuccessStatusCodeTask = Task.FromResult(AnonymousCreationSaveToHostStatusCode.Success);

	protected abstract FileUploadAppName AppName { get; }

	protected abstract string FileExtension { get; }

	protected abstract string AppSpecificBrsIsEnabledName { get; }

	public override bool IsReusable => true;

	protected abstract MemoryStream GetFileInternal(AnonymousCreationSaveToHostState state);

	protected abstract string FileNameForLcid(int lcid);

	protected abstract AnonymousCreationSaveToHostRequest DeserializeRequest(string serialization);

	public override async Task ProcessRequestAsync(HttpContext context)
	{
		MsoSpHttpUtility.AddCommonContentHeaders(context.Response);
		AnonymousCreationSaveToHostState state = new AnonymousCreationSaveToHostState(new HttpContextWrapper(HttpContext.Current));
		SaveToHostFunction[] saveToHostFunctions = GetSaveToHostFunctions();
		await RunSaveToHostFunctions(saveToHostFunctions, state);
	}

	internal SaveToHostFunction[] GetSaveToHostFunctions()
	{
		return new SaveToHostFunction[9] { CheckHealth, CheckBrs, ValidateCanary, LogUsageKpi, ParseRequest, ParseSessionId, GetBaseDocument, GetFileStream, WriteFileToHost };
	}

	internal async Task<AnonymousCreationSaveToHostStatusCode> RunSaveToHostFunctions(SaveToHostFunction[] saveToHostFunctions, AnonymousCreationSaveToHostState state)
	{
		bool hitFatalException = false;
		AnonymousCreationSaveToHostStatusCode responseStatusCode = AnonymousCreationSaveToHostStatusCode.UnknownError;
		using PerfMeasurementScoper perfObj = PerfMeasurementFactory.StartNew((PerfMeasurementId)160, isSuccessfulDefault: false);
		try
		{
			AnonymousCreationSaveToHostStatusCode anonymousCreationSaveToHostStatusCode = AnonymousCreationSaveToHostStatusCode.Success;
			for (int iStep = 0; iStep < saveToHostFunctions.Length; iStep = checked(iStep + 1))
			{
				if (anonymousCreationSaveToHostStatusCode != AnonymousCreationSaveToHostStatusCode.Success)
				{
					break;
				}
				anonymousCreationSaveToHostStatusCode = await saveToHostFunctions[iStep](state);
			}
			responseStatusCode = anonymousCreationSaveToHostStatusCode;
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				hitFatalException = true;
				throw;
			}
			Log.TraceTag(6070752u, (LogCategory)852, Log.Level.Warning, "Exception thrown when {0} tried to SaveToHost: {1}", AppName, ex);
		}
		finally
		{
			if (state != null && state.FileStream != null)
			{
				state.FileStream.Dispose();
			}
			if (!hitFatalException)
			{
				if (state != null && !state.WroteResponse)
				{
					AnonymousCreationSaveToHostResponse saveToHostResponse = new AnonymousCreationSaveToHostResponse(responseStatusCode, state.RedirectUrl);
					WriteResponse(state.HttpContext, saveToHostResponse);
				}
				bool isSuccessful = responseStatusCode == AnonymousCreationSaveToHostStatusCode.Success;
				perfObj.SetLogInfo(isSuccessful, string.Format(CultureInfo.InvariantCulture, "[AppName: {0}] [StatusCode: {1}]", new object[2] { AppName, responseStatusCode }));
			}
		}
		return responseStatusCode;
	}

	private void WriteResponse(HttpContextBase context, AnonymousCreationSaveToHostResponse saveToHostResponse)
	{
		saveToHostResponse.LogToUls();
		context.Response.ContentType = "application/json; charset=utf-8";
		context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
		context.Response.StatusCode = 200;
		string s = WireSerializer.Serialize(saveToHostResponse);
		context.Response.Write(s);
	}

	internal Task<AnonymousCreationSaveToHostStatusCode> CheckHealth(AnonymousCreationSaveToHostState state)
	{
		string text = state.HttpContext.Request.QueryString["health"];
		if (!string.IsNullOrEmpty(text) && text.Equals("1"))
		{
			Log.TraceTag(6070753u, (LogCategory)852, Log.Level.Verbose, "Returning early from health check in SaveToHost");
			return Task.FromResult(AnonymousCreationSaveToHostStatusCode.HealthCheck);
		}
		return SuccessStatusCodeTask;
	}

	internal Task<AnonymousCreationSaveToHostStatusCode> CheckBrs(AnonymousCreationSaveToHostState state)
	{
		if (!Config.GetValue("AnonymousEditingSaveToHostIsEnabled", defaultValue: true))
		{
			Log.TraceTag(6070754u, (LogCategory)852, Log.Level.Info, "Global BRS {0} is disabled.  Failing the request.", "AnonymousEditingSaveToHostIsEnabled");
			return Task.FromResult(AnonymousCreationSaveToHostStatusCode.BrsDisabledGlobally);
		}
		if (!Config.GetValue(AppSpecificBrsIsEnabledName, defaultValue: true))
		{
			Log.TraceTag(6070755u, (LogCategory)852, Log.Level.Info, "App specific BRS {0} is disabled.  Failing the request.", AppSpecificBrsIsEnabledName);
			return Task.FromResult(AnonymousCreationSaveToHostStatusCode.BrsDisabledByApp);
		}
		return SuccessStatusCodeTask;
	}

	internal Task<AnonymousCreationSaveToHostStatusCode> ValidateCanary(AnonymousCreationSaveToHostState state)
	{
		HttpContext httpContext = GetHttpContext(state);
		BaseUser baseUser = GetBaseUser(httpContext);
		if (!TryValidateCanary(httpContext, baseUser))
		{
			HttpContextBase httpContext2 = state.HttpContext;
			string text = httpContext2.Request.Headers[Canary.HeaderName] ?? "null canary";
			bool flag = !string.IsNullOrEmpty(baseUser.UserString);
			Log.TraceTag(6070784u, (LogCategory)852, Log.Level.Info, "SaveToHost: Invalid canary [Canary: {0}] [UserAuthenticated: {1}]", text, flag);
			httpContext2.Response.StatusCode = 412;
			httpContext2.Response.Clear();
			state.WroteResponse = true;
			return Task.FromResult(AnonymousCreationSaveToHostStatusCode.InvalidCanary);
		}
		state.BaseUser = baseUser;
		return SuccessStatusCodeTask;
	}

	protected virtual HttpContext GetHttpContext(AnonymousCreationSaveToHostState state)
	{
		return state.HttpContext.ApplicationInstance.Context;
	}

	protected virtual BaseUser GetBaseUser(HttpContext context)
	{
		return IdentityEnvironment.UserAdapter.GetBaseUser(context);
	}

	protected virtual bool TryValidateCanary(HttpContext context, BaseUser user)
	{
		return MsoSpHttpUtility.TryValidateCanary(context, user);
	}

	internal Task<AnonymousCreationSaveToHostStatusCode> LogUsageKpi(AnonymousCreationSaveToHostState state)
	{
		Log.TraceTag(6070785u, (LogCategory)852, Log.Level.Info, "Beginning to process SaveToHostRequest for [appName: {0}].", AppName);
		return SuccessStatusCodeTask;
	}

	internal Task<AnonymousCreationSaveToHostStatusCode> ParseRequest(AnonymousCreationSaveToHostState state)
	{
		try
		{
			using StreamReader streamReader = new StreamReader(state.HttpContext.Request.InputStream);
			string serialization = streamReader.ReadToEnd();
			AnonymousCreationSaveToHostRequest anonymousCreationSaveToHostRequest = DeserializeRequest(serialization);
			anonymousCreationSaveToHostRequest.LogToUls();
			state.Request = anonymousCreationSaveToHostRequest;
			return SuccessStatusCodeTask;
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			Log.TraceTag(6070786u, (LogCategory)852, Log.Level.Warning, "Exception thrown when [appName: {0}] tried to deserialize the JSON request: {1}", AppName, ex);
			return Task.FromResult(AnonymousCreationSaveToHostStatusCode.ParseRequestFailure);
		}
	}

	internal Task<AnonymousCreationSaveToHostStatusCode> ParseSessionId(AnonymousCreationSaveToHostState state)
	{
		string text = state.HttpContext.Items["X-UserSessionId"] as string;
		if (string.IsNullOrEmpty(text) || !Guid.TryParse(text, out var result))
		{
			Log.TraceTag(6070787u, (LogCategory)852, Log.Level.Warning, "ASaveToHostRequestParams.OnDeserialized: Invalid [UserSessionID: {0}]", text?.GetFirstXChars(100));
			result = Guid.Empty;
		}
		state.SessionId = result;
		return SuccessStatusCodeTask;
	}

	internal Task<AnonymousCreationSaveToHostStatusCode> GetBaseDocument(AnonymousCreationSaveToHostState state)
	{
		try
		{
			BaseDocument checkedBaseDocument = GetCheckedBaseDocument(state);
			if (state.SessionId != Guid.Empty && AApplication.GetLogHostRequestsFromContext(state.HttpContext))
			{
				string sessionId = state.SessionId.ToString("D");
				checkedBaseDocument.ActivateHostRequestLogging(sessionId);
			}
			state.BaseDocument = checkedBaseDocument;
			return SuccessStatusCodeTask;
		}
		catch (FileUnknownException ex)
		{
			Log.TraceTag(6070788u, (LogCategory)852, Log.Level.Warning, "ASaveToHostRequestParams.GetBaseDocument: Caught FileUnknownException {0}", ex);
			return Task.FromResult(AnonymousCreationSaveToHostStatusCode.GetBaseDocumentFileUnknown);
		}
		catch (Exception ex2)
		{
			if (ex2.IsFatal())
			{
				throw;
			}
			Log.TraceTag(6070789u, (LogCategory)852, Log.Level.Warning, "ASaveToHostRequestParams.GetBaseDocument: Exception thrown when [AppName: {0}] tried to get the base document: {1}", AppName, ex2);
			return Task.FromResult(AnonymousCreationSaveToHostStatusCode.GetBaseDocumentFailure);
		}
	}

	protected virtual BaseDocument GetCheckedBaseDocument(AnonymousCreationSaveToHostState state)
	{
		PageStatsFlag pageStatsFlags = PageStats.GetPageStatsFlags(state.HttpContext.Request);
		BaseDocument baseDocument = HostEnvironment.MainStorage.CreateBaseDocumentFromQuerySignature(state.Request.FileId);
		BaseDocumentCache.Instance.CheckBaseDocument(baseDocument, state.BaseUser, requiresVersion: false);
		baseDocument.PageStatsFlags = pageStatsFlags;
		return baseDocument;
	}

	internal Task<AnonymousCreationSaveToHostStatusCode> GetFileStream(AnonymousCreationSaveToHostState state)
	{
		using PerfMeasurementScoper perfMeasurementScoper = PerfMeasurementFactory.StartNew((PerfMeasurementId)161, isSuccessfulDefault: false, "SaveToHost");
		BehaviorInjectionUtils.InjectSleep("AnonymousCreationGetFileStreamSleepRate", "AnonymousCreationGetFileStreamSleepInSec", TimeType.Seconds);
		BehaviorInjectionUtils.InjectException("AnonymousCreationGetFileStreamExceptionRate");
		MemoryStream fileInternal = GetFileInternal(state);
		bool flag = fileInternal != null;
		perfMeasurementScoper.SetLogInfo(flag, flag ? fileInternal.Length : (-1), string.Format(CultureInfo.InvariantCulture, "[AppName: {0}]", new object[1] { AppName }));
		state.FileStream = fileInternal;
		return flag ? SuccessStatusCodeTask : Task.FromResult(AnonymousCreationSaveToHostStatusCode.RetrieveFileStreamFailure);
	}

	internal async Task<AnonymousCreationSaveToHostStatusCode> WriteFileToHost(AnonymousCreationSaveToHostState state)
	{
		BehaviorInjectionUtils.InjectSleep("AnonymousCreationWriteFileToHostSleepRate", "AnonymousCreationWriteFileToHostSleepInSec", TimeType.Seconds);
		BehaviorInjectionUtils.InjectException("AnonymousCreationWriteFileToHostExceptionRate");
		FileUploadResult fileUploadResult = await GetFileUploadAdapterForHost().UploadFile(state.HttpContext, state.BaseUser, state.FileStream, FileNameForLcid(state.Request.Lcid) + FileExtension, FileExtension, null, AppName);
		if (fileUploadResult.StatusCode != HttpStatusCode.Created)
		{
			Log.TraceTag(6070790u, (LogCategory)852, Log.Level.Info, "WriteFileToHost: [AppName: {0}] Failed to save the file to the host.  [Expected HttpStatusCode: {1}] [Actual HttpStatusCode: {2}].", AppName, HttpStatusCode.Created, fileUploadResult.StatusCode);
			return AnonymousCreationSaveToHostStatusCode.SavingToHostFailure;
		}
		string text = fileUploadResult.NewDocumentUrl;
		if (string.IsNullOrEmpty(text) || !Uri.TryCreate(text, UriKind.Absolute, out var _))
		{
			Log.TraceTag(6070791u, (LogCategory)852, Log.Level.Info, "WriteFileToHost: [AppName: {0}] Could not parse the URL to redirect to from the result.  [RedirectUrl: {1}].", AppName, text);
			return AnonymousCreationSaveToHostStatusCode.RedirUrlInvalid;
		}
		if (state.SessionId != Guid.Empty)
		{
			text = text + "&wdPreviousSession=" + state.SessionId.ToString("D");
		}
		Log.TraceTag(6070792u, (LogCategory)852, Log.Level.Info, Pii.Scrub("WriteFileToHost: Succeeded with [RedirectUrl: {0}].", Pii.UrlAddressTag(text)));
		state.RedirectUrl = text;
		return AnonymousCreationSaveToHostStatusCode.Success;
	}

	protected virtual IHostFileUploadAdapter GetFileUploadAdapterForHost()
	{
		return HostEnvironment.FileUploadAdapter.GetFileUploadAdapterForHost(FileUploadHost.OneDrive, "AnonymousEditingSaveToHost-" + AppName);
	}
}
