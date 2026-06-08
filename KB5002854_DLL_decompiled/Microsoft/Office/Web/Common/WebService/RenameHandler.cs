using System;
using System.IO;
using System.Web;
using Microsoft.Office.ConnectedServices.Identity;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.WebService;

public class RenameHandler : IHttpHandler
{
	public const string HealthParameter = "health";

	public const string BaseDocQuerySignatureParameter = "qs";

	public const string NameParameter = "n";

	public const string UpdateParameter = "u";

	public const string SharedLockParameter = "sl";

	public bool IsReusable => true;

	public virtual void ProcessRequest(HttpContext context)
	{
		ProcessRequest(context, (HttpContextBase _003Cp0_003E, bool _003Cp1_003E) => "");
	}

	public virtual void ProcessRequest(HttpContext context, GetLock getLock)
	{
		RenameRequestType renameRequestType = RenameRequestType.Unknown;
		try
		{
			MsoSpHttpUtility.AddCommonContentHeaders(context.Response);
			BaseUser baseUser = IdentityEnvironment.UserAdapter.GetBaseUser(context);
			renameRequestType = ProcessRequest(new HttpContextWrapper(context), baseUser, getLock);
			Log.TraceTag(3671748u, (LogCategory)431, Log.Level.Info, "RenameHandler: {0} request complete.", renameRequestType);
		}
		catch (Exception ex)
		{
			if (ex.IsFatal())
			{
				throw;
			}
			string traceMessage = $"RenameHandler: Request of type {renameRequestType} failed with exception {ex}.";
			switch (renameRequestType)
			{
			case RenameRequestType.Rename:
				Log.TraceTag(4068898u, (LogCategory)431, Log.Level.Warning, traceMessage);
				break;
			case RenameRequestType.Update:
				Log.TraceTag(4068899u, (LogCategory)431, Log.Level.Warning, traceMessage);
				break;
			case RenameRequestType.FileNamePing:
				Log.TraceTag(37860893u, (LogCategory)431, Log.Level.Warning, traceMessage);
				break;
			default:
				Log.TraceTag(4068928u, (LogCategory)431, Log.Level.Warning, traceMessage);
				break;
			}
			Log.TraceTag(3671749u, (LogCategory)431, Log.Level.Warning, "RenameHandler: Request failed with exception {0}.", ex);
			context.Response.StatusCode = 500;
			context.Response.End();
		}
	}

	private static bool IsCanaryValid(HttpContextBase context, BaseUser user)
	{
		bool result = false;
		try
		{
			Canary.ValidateAndRenew(context.ApplicationInstance.Context, user);
			result = true;
		}
		catch (InvalidCanaryException)
		{
			try
			{
				context.Response.Headers[Canary.NewValueHeaderName] = Canary.Generate();
			}
			catch (BadCanaryConfigurationException)
			{
			}
			Log.TraceTag(3671750u, (LogCategory)431, Log.Level.Info, "Invalid canary: {0}", context.Request.Headers[Canary.HeaderName]);
		}
		return result;
	}

	internal static RenameRequestType ProcessRequest(HttpContextBase context, BaseUser user, GetLock getLock)
	{
		HttpRequestBase request = context.Request;
		string text = request.QueryString["qs"];
		string text2 = HttpUtility.UrlDecode(request.Headers["n"] ?? string.Empty);
		int result = 0;
		if (!string.IsNullOrEmpty(request.QueryString["health"]))
		{
			int.TryParse(request.QueryString["health"], out result);
		}
		int result2 = 0;
		if (!string.IsNullOrEmpty(request.QueryString["u"]))
		{
			int.TryParse(request.QueryString["u"], out result2);
		}
		int result3 = 0;
		if (!string.IsNullOrEmpty(request.QueryString["sl"]))
		{
			int.TryParse(request.QueryString["sl"], out result3);
		}
		RenameRequestType requestType = GetRequestType(result, text, result2, text2);
		if (requestType == RenameRequestType.Health)
		{
			context.Response.StatusCode = 200;
			context.Response.End();
			return requestType;
		}
		if (!Config.GetClusterSpecificValueWithFallback("RenameFileIsEnabled", defaultValue: false))
		{
			Log.TraceTag(3671752u, (LogCategory)431, Log.Level.Verbose, "RenameHandler: Rejecting request because rename is disabled.");
			context.Response.StatusCode = 404;
			context.Response.End();
			return requestType;
		}
		if (!IsCanaryValid(context, user))
		{
			context.Response.StatusCode = 412;
			context.Response.End();
			return requestType;
		}
		switch (requestType)
		{
		case RenameRequestType.Rename:
		{
			BaseDocument doc2 = PrepareBaseDocument(context.Response, HostEnvironment.MainStorage, BaseDocumentCache.Instance, user, text, useCacheLookup: true);
			ProcessRenameRequest(context, doc2, user, text2, result3 == 1, getLock, BaseDocumentCache.Instance);
			break;
		}
		case RenameRequestType.Update:
		case RenameRequestType.FileNamePing:
		{
			bool useCacheLookup = requestType == RenameRequestType.FileNamePing;
			BaseDocument doc = PrepareBaseDocument(context.Response, HostEnvironment.MainStorage, BaseDocumentCache.Instance, user, text, useCacheLookup);
			ProcessUpdateOrPingRequest(requestType, context.Response, doc);
			break;
		}
		case RenameRequestType.Unknown:
			context.Response.StatusCode = 400;
			break;
		default:
			Log.TraceTag(3671753u, (LogCategory)431, Log.Level.Error, "RenameHandler: Unknown request type.");
			context.Response.StatusCode = 500;
			break;
		}
		return requestType;
	}

	internal static RenameRequestType GetRequestType(int healthValue, string querySignature, int updateValue, string name)
	{
		if (healthValue == 1)
		{
			Log.TraceTag(4044626u, (LogCategory)431, Log.Level.Info, "RenameHandler [RequestType: {0}]", RenameRequestType.Health);
			return RenameRequestType.Health;
		}
		if (string.IsNullOrEmpty(querySignature))
		{
			Log.TraceTag(3671754u, (LogCategory)431, Log.Level.Warning, "RenameHandler: Rename requested without query signature.");
			return RenameRequestType.Unknown;
		}
		switch (updateValue)
		{
		case 1:
			Log.TraceTag(4044627u, (LogCategory)431, Log.Level.Info, "RenameHandler [RequestType: {0}]", RenameRequestType.Update);
			return RenameRequestType.Update;
		case 2:
			Log.TraceTag(37860894u, (LogCategory)431, Log.Level.Info, "RenameHandler [RequestType: {0}]", RenameRequestType.FileNamePing);
			return RenameRequestType.FileNamePing;
		default:
			if (string.IsNullOrEmpty(name))
			{
				Log.TraceTag(3671755u, (LogCategory)431, Log.Level.Warning, "RenameHandler: Rename requested without a requested name.");
				return RenameRequestType.Unknown;
			}
			Log.TraceTag(4044628u, (LogCategory)431, Log.Level.Info, "RenameHandler [RequestType: {0}]", RenameRequestType.Rename);
			return RenameRequestType.Rename;
		}
	}

	internal static BaseDocument PrepareBaseDocument(HttpResponseBase response, IMainStorage storage, IBaseDocumentCache cache, BaseUser user, string baseDocQuerySignature, bool useCacheLookup)
	{
		BaseDocument baseDocument = storage.CreateBaseDocumentFromQuerySignature(baseDocQuerySignature);
		storage.PinUser(baseDocument, user);
		cache.CheckBaseDocument(baseDocument, user, requiresVersion: false, useCacheLookup);
		return baseDocument;
	}

	internal static void ProcessRenameRequest(HttpContextBase context, BaseDocument doc, BaseUser user, string requestedName, bool hasSharedLock, GetLock getLock, IBaseDocumentCache cache)
	{
		HttpResponseBase response = context.Response;
		try
		{
			string expectedLock;
			if (doc.CanUseGetLock && !doc.SupportsCobalt)
			{
				Log.TraceTag(19711008u, (LogCategory)431, Log.Level.Info, "RenameHandler: Retrieving current lock by calling GetLock on the host.");
				expectedLock = doc.GetLock();
			}
			else
			{
				Log.TraceTag(19711009u, (LogCategory)431, Log.Level.Info, "RenameHandler: GetLock not supported on the document. This is expected for non-WOPI protocols and for Cobalt hosts.");
				expectedLock = getLock(context, hasSharedLock);
			}
			string newName = doc.RenameFile(requestedName, expectedLock);
			cache.CheckBaseDocument(doc, user, requiresVersion: false, useCacheLookup: false);
			RenameFileResponse result = new RenameFileResponse
			{
				NewName = newName,
				DirectInvokeDavUrl = doc.DirectInvokeDAVUrl,
				EditDocInClientUrl = doc.ClientUrl,
				OperationResult = CommonOperationResult.Success
			};
			SerializeAndWriteResponse(response, result);
			response.StatusCode = 200;
			Log.TraceTag(20711388u, (LogCategory)431, Log.Level.Info, $"RenameHandler [RequestType: {RenameRequestType.Rename}] Succeeded");
		}
		catch (InvalidFileNameException)
		{
			Log.TraceTag(3671756u, (LogCategory)431, Log.Level.Info, Pii.Scrub("RenameHandler: Rename request failed with invalid file name. Requested name: {0}", Pii.GenericTag(requestedName)));
			SerializeAndWriteResponse(response, new RenameFileResponse
			{
				OperationResult = CommonOperationResult.RenameInvalidFileName
			});
			response.StatusCode = 200;
		}
		catch (UnauthorizedUserException ex2)
		{
			Log.TraceTag(3671757u, (LogCategory)431, Log.Level.Warning, "RenameHandler: UnauthorizedUserException {0}.", ex2);
			SerializeAndWriteResponse(response, new RenameFileResponse
			{
				OperationResult = CommonOperationResult.PermissionDenied
			});
			response.StatusCode = 403;
		}
	}

	internal static void ProcessUpdateOrPingRequest(RenameRequestType requestType, HttpResponseBase response, BaseDocument doc)
	{
		SerializeAndWriteResponse(response, new RenameFileResponse
		{
			NewName = Path.GetFileNameWithoutExtension(doc.BreadcrumbDocName),
			DirectInvokeDavUrl = doc.DirectInvokeDAVUrl,
			EditDocInClientUrl = doc.ClientUrl
		});
		response.StatusCode = 200;
		Log.TraceTag(20711389u, (LogCategory)431, Log.Level.Info, $"RenameHandler [RequestType: {requestType}] Succeeded");
	}

	internal static void SerializeAndWriteResponse(HttpResponseBase httpResponse, ARenameResponse result)
	{
		httpResponse.ContentType = "application/json; charset=utf-8";
		httpResponse.Write(result.Serialize());
	}
}
