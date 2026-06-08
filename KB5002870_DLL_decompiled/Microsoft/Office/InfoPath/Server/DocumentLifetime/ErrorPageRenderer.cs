using System;
using System.Globalization;
using System.IO;
using System.Web;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class ErrorPageRenderer
{
	private Browser _currentBrowser;

	private UserMessages _userMessages;

	private bool _isFormServerHosted;

	private bool _isListItemPage;

	private bool _isListItemDisplayPage;

	private bool _isFullPageForm;

	private string _urlToNavigateOnClose;

	private int _currentBrowserRmj;

	internal UserMessages UserMessages => _userMessages;

	internal Browser Browser => _currentBrowser;

	internal int BrowserRmj => _currentBrowserRmj;

	internal bool IsFormServerHosted
	{
		get
		{
			return _isFormServerHosted;
		}
		set
		{
			_isFormServerHosted = value;
		}
	}

	internal bool IsListItemPage => _isListItemPage;

	internal bool ReadOnlyRendering { get; set; }

	internal string UrlToNavigateOnClose
	{
		get
		{
			return _urlToNavigateOnClose;
		}
		set
		{
			_urlToNavigateOnClose = value;
		}
	}

	private ErrorPageRenderer()
	{
		_userMessages = new UserMessages();
		_isFormServerHosted = true;
	}

	private ErrorPageRenderer(HttpContext context)
		: this()
	{
		if (context != null)
		{
			SPWeb val = SiteAndWebCache.Fetch().EnsureRequestWeb();
			_isFormServerHosted = GetHostedStateFromContext(context);
			Browser.DetectBrowserAndVersion(context, val.UIVersion, out _currentBrowser, out _currentBrowserRmj);
		}
	}

	internal static void RenderForInfoPathResource(HttpContext context, InfoPathResourceManager.Ids resourceID)
	{
		string errorMessage = InfoPathResourceManager.GetString(resourceID, InfoPathResourceManager.Conversion.None, InfoPathResourceManager.UICulture.AllowSiteFallback);
		RenderForErrorMessage(context, errorMessage);
	}

	internal static void RenderForErrorMessage(HttpContext context, string errorMessage)
	{
		RenderForErrorMessage(context, errorMessage, null, null);
	}

	internal static void RenderForErrorMessage(HttpContext context, string errorMessage, Document document, EventLogStart eventLogStart)
	{
		ErrorPageRenderer rendererForErrorMessage = GetRendererForErrorMessage(context, errorMessage, eventLogStart);
		rendererForErrorMessage.RenderResult(context.Response.Output, document, eventLogStart);
	}

	internal static bool RenderForException(HttpContext context, Exception exception)
	{
		return RenderForException(context, exception, null, null);
	}

	internal static bool RenderForException(HttpContext context, Exception exception, Document document, EventLogStart eventLogStart)
	{
		if (!GetRendererForException(context, exception, null, eventLogStart, shouldShowRetryForRollback: true, out var errorRenderer))
		{
			return false;
		}
		errorRenderer.IsFormServerHosted = GetHostedStateFromContext(context);
		errorRenderer.RenderResult(context.Response.Output, document, eventLogStart);
		return true;
	}

	internal static ErrorPageRenderer GetRendererForScriptDisplayedMessage(HttpContext context)
	{
		return new ErrorPageRenderer(context);
	}

	internal static ErrorPageRenderer GetRendererForInfoPathResource(HttpContext context, InfoPathResourceManager.Ids resourceID)
	{
		string errorMessage = InfoPathResourceManager.GetString(resourceID, InfoPathResourceManager.Conversion.None, InfoPathResourceManager.UICulture.AllowSiteFallback);
		return GetRendererForErrorMessage(context, errorMessage);
	}

	internal static ErrorPageRenderer GetRendererForErrorMessage(HttpContext context, string errorMessage)
	{
		ErrorPageRenderer errorPageRenderer = new ErrorPageRenderer(context);
		errorPageRenderer._userMessages.ShowFailureMessage(errorMessage);
		return errorPageRenderer;
	}

	internal static ErrorPageRenderer GetRendererForErrorMessage(HttpContext context, string errorMessage, EventLogStart eventLogStart)
	{
		if (eventLogStart != null && eventLogStart.PostbackReason == PostbackReason.Close)
		{
			ErrorPageRenderer errorPageRenderer = new ErrorPageRenderer(context);
			errorPageRenderer._userMessages.AddCloseDocumentServerMessage(null);
			return errorPageRenderer;
		}
		return GetRendererForErrorMessage(context, errorMessage);
	}

	internal static ErrorPageRenderer GetRendererForWarningErrorMessage(HttpContext context, string errorMessage)
	{
		ErrorPageRenderer errorPageRenderer = new ErrorPageRenderer(context);
		errorPageRenderer._userMessages.AddPreLoadWarningMessage(errorMessage, null, null);
		return errorPageRenderer;
	}

	internal static ErrorPageRenderer RunAndGetErrorRendererOnException(HttpContext context, EventLogStart eventLogStart, TryBlock tryblock, CatchBlock catchblock)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		ErrorPageRenderer errorRenderer = null;
		TryBlock val = (TryBlock)Delegate.CreateDelegate(typeof(TryBlock), tryblock.Target, tryblock.Method);
		FirstChanceHandler.ExceptionFilter(false, val, (FilterBlock)((Exception exception) => GetRendererForException(context, exception, catchblock, eventLogStart, shouldShowRetryForRollback: false, out errorRenderer)), (CatchBlock)null, (FinallyBlock)null);
		return errorRenderer;
	}

	internal static ErrorPageRenderer GetRendererForInfoPathException(HttpContext context, InfoPathException exception)
	{
		ErrorPageRenderer errorRenderer = null;
		GetRendererForException(context, exception, null, out errorRenderer);
		return errorRenderer;
	}

	private static bool GetRendererForException(HttpContext context, Exception exception, CatchBlock loggingDelegate, out ErrorPageRenderer errorRenderer)
	{
		return GetRendererForException(context, exception, loggingDelegate, null, shouldShowRetryForRollback: false, out errorRenderer);
	}

	private static bool GetRendererForException(HttpContext context, Exception exception, CatchBlock loggingDelegate, EventLogStart eventLogStart, bool shouldShowRetryForRollback, out ErrorPageRenderer errorRenderer)
	{
		errorRenderer = new ErrorPageRenderer(context);
		string currentEditingSessionId = Document.GetCurrentEditingSessionId();
		UserMessages.ExceptionContext context2 = ((eventLogStart != null && eventLogStart.PostbackReason == PostbackReason.Close) ? UserMessages.ExceptionContext.Close : UserMessages.ExceptionContext.Load);
		UserMessages.ExceptionHandlerResult exceptionHandlerResult = errorRenderer.UserMessages.HandleException(exception, context2);
		loggingDelegate?.Invoke(exception);
		if (exceptionHandlerResult.ShouldWatson)
		{
			ULS.SendExceptionTag(1831890808u, ULSCat.msoulscat_formservices_runtime, exception, "Unhandled exception when rendering form", null);
		}
		if (exceptionHandlerResult.Rethrow)
		{
			return false;
		}
		if (exceptionHandlerResult.SessionAction != UserMessages.ExceptionHandlerSessionAction.None && !string.IsNullOrEmpty(currentEditingSessionId))
		{
			DocumentSessionStateManager.Abandon(HttpContext.Current, currentEditingSessionId);
		}
		else if (shouldShowRetryForRollback && exceptionHandlerResult.SessionAction == UserMessages.ExceptionHandlerSessionAction.RollbackRequest && currentEditingSessionId == null)
		{
			errorRenderer.UserMessages.ShowRetryMessage(exception);
		}
		return true;
	}

	internal void RenderResult(TextWriter writer, Document document, EventLogStart eventLogStart)
	{
		writer.Write("var g_objCurrentFormData_Error = ");
		using (ScriptWriter scriptWriter = new ScriptWriter(writer))
		{
			scriptWriter.WriteStartArray();
			_userMessages.Render(scriptWriter);
			scriptWriter.WriteStartArray();
			scriptWriter.WriteEndArray();
			scriptWriter.WriteValue(0);
			string value = ((document == null) ? string.Empty : document.EditingSessionId);
			scriptWriter.WriteValue(value);
			string value2 = ((document == null) ? string.Empty : document.Solution.Information.SolutionId.ClientSideId);
			scriptWriter.WriteValue(value2);
			scriptWriter.WriteValue(CultureInfo.CurrentCulture.LCID);
			scriptWriter.WriteValue("");
			scriptWriter.WriteValue("");
			HostInformation hostInformation;
			if (document == null)
			{
				hostInformation = new HostInformation();
				hostInformation.ReadOnlyRendering = ReadOnlyRendering;
				if (eventLogStart != null)
				{
					hostInformation.IsFormServerHosted = eventLogStart.IsFormServerHosted;
					hostInformation.XsnLocation = eventLogStart.XsnLocation;
					hostInformation.XmlLocation = eventLogStart.XmlLocation;
					hostInformation.SaveLocation = eventLogStart.SaveLocation;
					hostInformation.UrlToNavigateOnClose = eventLogStart.UrlToNavigateOnClose;
					hostInformation.LoadedFromXmlDocument = eventLogStart.LoadedFromXmlDocument;
					hostInformation.FormID = eventLogStart.FormID;
				}
				else
				{
					hostInformation.IsFormServerHosted = _isFormServerHosted;
					hostInformation.UrlToNavigateOnClose = _urlToNavigateOnClose;
					if (_isListItemPage)
					{
						hostInformation.SetListItemEditing(_isListItemDisplayPage, _isFullPageForm);
					}
				}
			}
			else
			{
				hostInformation = document.HostInformation;
			}
			hostInformation.Render(scriptWriter);
			scriptWriter.WriteValue("");
			scriptWriter.WriteValue("0");
			scriptWriter.WriteValue(value: false);
			scriptWriter.WriteValue(string.Empty);
			scriptWriter.WriteValue(0);
			scriptWriter.WriteValue((eventLogStart == null) ? string.Empty : eventLogStart.SessionState);
			scriptWriter.WriteValue(SPHttpUtility.UrlPathEncode(SiteAndWebCache.Fetch().EnsureRequestSite().Url, false, true));
			scriptWriter.WriteValue(Document.Direction);
			if (document != null)
			{
				scriptWriter.WriteValue(SPHttpUtility.UrlPathEncode(document.WebUrl, false, true));
			}
			else
			{
				scriptWriter.WriteValue(SPHttpUtility.UrlPathEncode(SiteAndWebCache.Fetch().EnsureRequestWeb().Url, false, true));
			}
			if (document == null)
			{
				scriptWriter.WriteValue(DateTime.UtcNow.Ticks);
			}
			else
			{
				scriptWriter.WriteValue(document.DateTimeOfCreation.Ticks);
			}
			scriptWriter.WriteValue(GenericUtils.GetServerTimeZone());
			scriptWriter.WriteValue(string.Empty);
			if (document != null)
			{
				scriptWriter.WriteValue(document.IsFileAttachmentPresent);
			}
			else
			{
				scriptWriter.WriteValue(value: false);
			}
			scriptWriter.WriteValue(CultureInfo.CurrentUICulture.LCID);
			scriptWriter.WriteValue("");
			scriptWriter.WriteStartArray();
			scriptWriter.WriteEndArray();
			scriptWriter.WriteValue(value: false);
			scriptWriter.WriteValue(_currentBrowser.RenderType == RenderType.Strict);
			scriptWriter.WriteValue("");
			scriptWriter.WriteValue("");
			scriptWriter.WriteValue("0");
			scriptWriter.WriteValue(value: false);
			scriptWriter.WriteValue("");
			scriptWriter.WriteValue(value: false);
			scriptWriter.WriteValue(0);
			scriptWriter.WriteValue("");
			scriptWriter.WriteValue("");
			scriptWriter.WriteValue("");
			scriptWriter.WriteValue("");
			scriptWriter.WriteEndArray();
		}
		writer.Write(";");
	}

	internal void SetListItemEditing(bool isDisplayPage, bool isFullPageForm)
	{
		_isListItemPage = true;
		_isListItemDisplayPage = isDisplayPage;
		_isFullPageForm = isFullPageForm;
	}

	private static bool GetHostedStateFromContext(HttpContext context)
	{
		bool retval = false;
		FormServerPageQueryParameters queryParameters;
		ULS.SendWatsonOnExceptionTag(1831890810u, ULSCat.msoulscat_formservices_runtime, "Failure while trying to render Error Page", fRethrowException: false, delegate
		{
			try
			{
				queryParameters = new FormServerPageQueryParameters(context.Request);
				if (!string.IsNullOrEmpty(queryParameters.XmlLocation) || !string.IsNullOrEmpty(queryParameters.XsnLocation))
				{
					retval = true;
				}
			}
			catch (InfoPathException)
			{
				ULS.SendTraceTag(1831890992u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Found unexpected query parameter when trying to determine if hosted");
				retval = true;
			}
		}, null, null);
		return retval;
	}
}
