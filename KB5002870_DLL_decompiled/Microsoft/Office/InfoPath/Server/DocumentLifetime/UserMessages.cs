using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Security;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using System.Xml.Schema;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Controls.Mobile;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Dialogs;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

[Serializable]
internal sealed class UserMessages
{
	private delegate ExceptionHandlerResult FeatureExceptionHandler(Document document, UserMessages userMessages, Exception ex);

	private struct FeatureExceptionHandlerData
	{
		private FeatureExceptionHandler _handler;

		private bool _requiresDocument;

		internal FeatureExceptionHandler Handler => _handler;

		internal bool RequiresDocument => _requiresDocument;

		internal FeatureExceptionHandlerData(FeatureExceptionHandler handler, bool requiresDocument)
		{
			_handler = handler;
			_requiresDocument = requiresDocument;
		}
	}

	internal enum DisplayAs
	{
		Alert,
		Inline,
		SubmitForm,
		Refresh,
		Warning,
		Fatal,
		CloseDocument,
		SubmitToHost,
		Dialog,
		PreLoadWarning,
		Print,
		FormOpenError,
		OfflineError,
		FailureNoRetry
	}

	internal enum ServerMessageType
	{
		CloseDocument,
		SubmitToHost,
		ShowDialog
	}

	[Serializable]
	internal abstract class UserMessage
	{
		internal abstract string MessageText { get; }

		internal abstract DisplayAs DisplayAs { get; }
	}

	[Serializable]
	internal abstract class ServerMessage
	{
		internal abstract ServerMessageType MessageType { get; }
	}

	[Serializable]
	private sealed class ValidationErrorMessage : UserMessage
	{
		[NonSerialized]
		private ValidationEventArgs _validationEventArgs;

		internal override string MessageText => _validationEventArgs.Exception.Message;

		internal override DisplayAs DisplayAs => DisplayAs.Alert;

		internal ValidationErrorMessage(ValidationEventArgs validationEventArgs)
		{
			_validationEventArgs = validationEventArgs;
		}
	}

	[Serializable]
	internal class UserMessageString : UserMessage
	{
		private string _message;

		private DisplayAs _displayAs;

		internal override string MessageText => _message;

		internal override DisplayAs DisplayAs => _displayAs;

		internal UserMessageString(string message, DisplayAs displayAs)
		{
			_message = message;
			_displayAs = displayAs;
		}
	}

	[Serializable]
	internal sealed class CloseDocumentUserMessage : UserMessageString
	{
		[Flags]
		internal enum State
		{
			None = 0,
			NeedPostback = 1,
			WasSavedOrSubmitted = 2
		}

		internal CloseDocumentUserMessage(State state)
			: base(StateToString(state), DisplayAs.CloseDocument)
		{
		}

		private static string StateToString(State state)
		{
			int num = (int)state;
			return num.ToString(CultureInfo.InvariantCulture);
		}
	}

	[Serializable]
	internal sealed class DetailedUserMessage : UserMessageString
	{
		private string _detailedMessage;

		private string _logId;

		internal string DetailedMessage => _detailedMessage;

		internal string LogId => _logId;

		internal DetailedUserMessage(string message, DisplayAs displayAs, string detailedMessage, string logId)
			: base(message, displayAs)
		{
			_detailedMessage = detailedMessage;
			_logId = logId;
		}
	}

	[Serializable]
	internal sealed class ShowDialogServerMessage : ServerMessage
	{
		private BaseDialog _dialog;

		private bool _sendData;

		internal override ServerMessageType MessageType => ServerMessageType.ShowDialog;

		internal ShowDialogServerMessage(BaseDialog dialog, bool sendData)
		{
			_dialog = dialog;
			_sendData = sendData;
		}

		internal void Execute(TextWriter textWriter, BrowserType browser, Document document, bool onDemandRendering)
		{
			using (HtmlTextWriter htmlTextWriter = new HtmlTextWriter(textWriter))
			{
				if (!onDemandRendering)
				{
					htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Script);
				}
				using (ScriptWriter scriptWriter = new ScriptWriter(htmlTextWriter))
				{
					if (_dialog.DialogManifest.Template == DialogManifest.TemplateType.Complex)
					{
						BaseDialog.RenderDialogTemplateScript(scriptWriter, _dialog, browser, onDemandRendering);
					}
					if (_sendData)
					{
						BaseDialog.RenderGetDialogDataFunctionScript(scriptWriter, _dialog, onDemandRendering);
					}
				}
				if (!onDemandRendering)
				{
					htmlTextWriter.RenderEndTag();
				}
			}
			document.UserMessages.AddShowDialogMessage(_dialog.DialogManifest.DialogName);
		}
	}

	[Serializable]
	internal sealed class GenericServerMessage : ServerMessage
	{
		private ServerMessageType _messageType;

		internal override ServerMessageType MessageType => _messageType;

		internal GenericServerMessage(ServerMessageType messageType)
		{
			_messageType = messageType;
		}
	}

	[Serializable]
	internal sealed class SubmitToHostServerMessage : ServerMessage
	{
		private ServerMessageType _messageType;

		private string _adapterName;

		internal string AdapterName => _adapterName;

		internal override ServerMessageType MessageType => _messageType;

		internal SubmitToHostServerMessage(string adapterName)
		{
			_messageType = ServerMessageType.SubmitToHost;
			_adapterName = adapterName;
		}
	}

	internal enum ExceptionSeverity
	{
		Recoverable,
		SessionFatal,
		FailFast
	}

	internal enum ExceptionHandlerSessionAction
	{
		None,
		RollbackRequest,
		AbortSession
	}

	internal struct ExceptionHandlerResult
	{
		internal static readonly ExceptionHandlerResult Succeeded = default(ExceptionHandlerResult);

		internal ExceptionHandlerSessionAction SessionAction;

		internal bool Rethrow;

		internal bool ShouldWatson;

		internal ExceptionHandlerResult(ExceptionHandlerSessionAction sessionAction, bool rethrow, bool watson)
		{
			SessionAction = sessionAction;
			Rethrow = rethrow;
			ShouldWatson = watson;
		}
	}

	internal enum ExceptionContext
	{
		Load,
		Postback,
		Close
	}

	private const string CategoryName = "InfoPath Forms Services";

	private List<UserMessage> _messages;

	private List<ServerMessage> _serverMessages;

	private bool _fatalMessageLogged;

	private bool _initialLoad;

	[NonSerialized]
	private ULSCat _ulsCat;

	private static readonly Dictionary<Type, FeatureExceptionHandlerData> _featureExceptionMap = new Dictionary<Type, FeatureExceptionHandlerData>
	{
		{
			typeof(SchemaValidationException),
			new FeatureExceptionHandlerData(SchemaValidationExceptionHandler, requiresDocument: true)
		},
		{
			typeof(CustomValidationException),
			new FeatureExceptionHandlerData(CustomValidationExceptionHandler, requiresDocument: true)
		},
		{
			typeof(DataAdapterException),
			new FeatureExceptionHandlerData(DataAdapterExceptionHandler, requiresDocument: true)
		},
		{
			typeof(DataAdapterExceptionNoInfo),
			new FeatureExceptionHandlerData(DataAdapterExceptionHandler, requiresDocument: true)
		},
		{
			typeof(DataAdapterResponseSizeException),
			new FeatureExceptionHandlerData(DataAdapterExceptionHandler, requiresDocument: true)
		},
		{
			typeof(RulesException),
			new FeatureExceptionHandlerData(RulesExceptionHandler, requiresDocument: true)
		},
		{
			typeof(SignatureException),
			new FeatureExceptionHandlerData(SignatureExceptionHandler, requiresDocument: true)
		},
		{
			typeof(UserCodeExecutionException),
			new FeatureExceptionHandlerData(UserCodeExecutionExceptionHandler, requiresDocument: true)
		},
		{
			typeof(InfoPathControlNotFoundException),
			new FeatureExceptionHandlerData(InfoPathControlNotFoundExceptionHandler, requiresDocument: true)
		},
		{
			typeof(InfoPathFailureNoRetryException),
			new FeatureExceptionHandlerData(InfoPathFailureNoRetryExceptionHandler, requiresDocument: false)
		}
	};

	private static readonly Dictionary<string, ULSEventSeverity> _ulsEventSeverityMap = new Dictionary<string, ULSEventSeverity>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"5332",
			ULSEventSeverity.Warning
		},
		{
			"5333",
			ULSEventSeverity.Warning
		},
		{
			"5337",
			ULSEventSeverity.Warning
		},
		{
			"5338",
			ULSEventSeverity.Error
		},
		{
			"5339",
			ULSEventSeverity.Error
		},
		{
			"5340",
			ULSEventSeverity.Error
		},
		{
			"5341",
			ULSEventSeverity.Error
		},
		{
			"5342",
			ULSEventSeverity.Error
		},
		{
			"5343",
			ULSEventSeverity.Error
		},
		{
			"5365",
			ULSEventSeverity.Informational
		},
		{
			"5366",
			ULSEventSeverity.Informational
		},
		{
			"5367",
			ULSEventSeverity.Error
		},
		{
			"5368",
			ULSEventSeverity.Warning
		},
		{
			"5369",
			ULSEventSeverity.Critical
		},
		{
			"5373",
			ULSEventSeverity.Informational
		},
		{
			"5374",
			ULSEventSeverity.Error
		},
		{
			"5566",
			ULSEventSeverity.Warning
		},
		{
			"5567",
			ULSEventSeverity.Warning
		},
		{
			"5731",
			ULSEventSeverity.Warning
		},
		{
			"5732",
			ULSEventSeverity.Warning
		},
		{
			"5733",
			ULSEventSeverity.Error
		},
		{
			"5734",
			ULSEventSeverity.Error
		},
		{
			"5736",
			ULSEventSeverity.Error
		},
		{
			"5737",
			ULSEventSeverity.Error
		},
		{
			"5757",
			ULSEventSeverity.Error
		},
		{
			"5758",
			ULSEventSeverity.Warning
		},
		{
			"5759",
			ULSEventSeverity.Warning
		},
		{
			"6932",
			ULSEventSeverity.Warning
		},
		{
			"7056",
			ULSEventSeverity.Error
		},
		{
			"7083",
			ULSEventSeverity.Error
		},
		{
			"7889",
			ULSEventSeverity.Warning
		},
		{
			"7891",
			ULSEventSeverity.Warning
		},
		{
			"7893",
			ULSEventSeverity.Warning
		},
		{
			"7894",
			ULSEventSeverity.Warning
		},
		{
			"7896",
			ULSEventSeverity.Warning
		},
		{
			"7897",
			ULSEventSeverity.Warning
		},
		{
			"7898",
			ULSEventSeverity.Error
		},
		{
			"7899",
			ULSEventSeverity.Error
		}
	};

	internal ULSCat ULSCat
	{
		get
		{
			return _ulsCat;
		}
		set
		{
			_ulsCat = value;
		}
	}

	internal bool OverrideErrorOnSubmit { get; set; }

	internal static string GenericFailureMessage => InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ServerGenericError);

	internal static string GenericInvocationFailureMessage => InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ServerGenericInvocationError);

	internal static string GenericWarningMessage => InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ServerGenericWarning);

	internal List<ServerMessage> ServerMessages => _serverMessages;

	internal List<UserMessage> Messages => _messages;

	internal bool HasDisplayMessages
	{
		get
		{
			foreach (UserMessage message in _messages)
			{
				if (IsMobileDisplayMessages(message.DisplayAs))
				{
					return true;
				}
			}
			return false;
		}
	}

	internal bool InitialLoad
	{
		get
		{
			return _initialLoad;
		}
		set
		{
			_initialLoad = value;
		}
	}

	internal UserMessages()
	{
		_messages = new List<UserMessage>();
		_serverMessages = new List<ServerMessage>();
	}

	private void Add(UserMessage message)
	{
		_messages.Add(message);
	}

	internal ExceptionHandlerResult HandleException(Exception exception, ExceptionContext context)
	{
		return HandleException(exception, context, null);
	}

	internal ExceptionHandlerResult HandleException(Exception exception, ExceptionContext context, Document document)
	{
		if (_featureExceptionMap.TryGetValue(exception.GetType(), out var value) && (document != null || !value.RequiresDocument))
		{
			return value.Handler(document, this, exception);
		}
		InfoPathException ex = exception as InfoPathException;
		if (ex != null)
		{
			ULS.ShipAssertTag(1831891818u, ULSCat.msoulscat_formservices_runtime, ex.BypassWatson, ex.ToString());
			if (!ex.SaveUserSession)
			{
				ShowFailureMessage(ex, context);
				return new ExceptionHandlerResult(ExceptionHandlerSessionAction.AbortSession, rethrow: false, watson: false);
			}
			ShowFailureMessage(ex, context);
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSESSIONSTERMINATEWITHCRITICALEXCEPTION);
			return ExceptionHandlerResult.Succeeded;
		}
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSESSIONSTERMINATEWITHCRITICALEXCEPTION);
		ULS.ShipAssertTag(1831891819u, ULSCat.msoulscat_formservices_runtime, ex == null, "All InfoPath defined exception classes should have been handled by now");
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831891820u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Unhandled exception in FormServer: {0}. Type: {1}. StackTrace: {2}", exception.Message, exception.GetType().FullName, exception.StackTrace);
		}
		if (IsFatalException(exception) && !(exception is ThreadAbortException))
		{
			if (GetExceptionSeverity(exception) != ExceptionSeverity.FailFast)
			{
				ShowFailureMessage(exception, context);
			}
			return new ExceptionHandlerResult(ExceptionHandlerSessionAction.AbortSession, GetExceptionSeverity(exception) == ExceptionSeverity.FailFast, ShouldWatson(exception));
		}
		if (exception is OutOfMemoryException)
		{
			return new ExceptionHandlerResult(ExceptionHandlerSessionAction.RollbackRequest, rethrow: true, watson: true);
		}
		ShowFailureMessage(exception, context);
		return new ExceptionHandlerResult(ExceptionHandlerSessionAction.RollbackRequest, rethrow: false, ShouldWatson(exception));
	}

	internal void AddAlert(ValidationEventArgs e)
	{
		if (!_fatalMessageLogged)
		{
			Add(new ValidationErrorMessage(e));
		}
	}

	internal void AddAlert(string message)
	{
		if (!_fatalMessageLogged)
		{
			_messages.Add(new UserMessageString(message, DisplayAs.Alert));
		}
	}

	internal void AddFormSubmitEvent()
	{
		if (!_fatalMessageLogged)
		{
			_messages.Add(new UserMessageString(string.Empty, DisplayAs.SubmitForm));
		}
	}

	internal void AddShowDialogMessage(string dialogName)
	{
		_messages.Add(new UserMessageString(dialogName, DisplayAs.Dialog));
	}

	internal void AddRefreshMessage()
	{
		_messages.Add(new UserMessageString(string.Empty, DisplayAs.Refresh));
		_fatalMessageLogged = true;
	}

	internal void AddPrintMessage()
	{
		_messages.Add(new UserMessageString(string.Empty, DisplayAs.Print));
	}

	internal void AddInlineMessage(string message)
	{
		if (!_fatalMessageLogged)
		{
			_messages.Add(new UserMessageString(message, DisplayAs.Inline));
		}
	}

	internal void AddWarningMessage(string message)
	{
		AddWarningMessage(message, null, null);
	}

	internal void AddWarningMessage(string message, string detailedMessage)
	{
		AddWarningMessage(message, detailedMessage, null);
	}

	internal void AddWarningMessage(string message, string detailedMessage, string logId)
	{
		if (!_fatalMessageLogged)
		{
			_messages.Add(new DetailedUserMessage(message, DisplayAs.Warning, detailedMessage, logId));
		}
	}

	internal void AddPreLoadWarningMessage(string message, string detailedMessage, string logId)
	{
		if (!_fatalMessageLogged)
		{
			_messages.Add(new DetailedUserMessage(message, DisplayAs.PreLoadWarning, detailedMessage, logId));
		}
	}

	private void SetULSCategory(Exception exception)
	{
		if (exception is InfoPathLocalizedException ex)
		{
			if (ex is DataAdapterException)
			{
				_ulsCat = ULSCat.msoulscat_formservices_runtime_dataconnections;
			}
			else if (ex is RulesException || ex is ViewInfoCollectionHost.ViewException || ex is ViewInfoCollectionHost.ViewInvalidNameException || ex is ViewInfoCollectionHost.ViewNotReadyException)
			{
				_ulsCat = ULSCat.msoulscat_formservices_runtime;
			}
			else if (ex is InfoPathControlNotFoundException || ex is InfoPathConvertedDataMismatchException || ex is InfoPathEffectiveXmlSchemaTypeException)
			{
				_ulsCat = ULSCat.msoulscat_formservices_deployment;
			}
			else if (ex is InfoPathFailureNoRetryException)
			{
				_ulsCat = ULSCat.msoulscat_formservices_maintenance;
			}
		}
	}

	internal void AddWarningMessage(Exception e)
	{
		InfoPathException ex = e as InfoPathException;
		string logId = null;
		if (ex != null)
		{
			logId = ex.LogId;
			SetULSCategory(ex);
		}
		AddWarningMessage(e, logId);
	}

	internal void AddWarningMessage(Exception e, string logId)
	{
		if (e is InfoPathLocalizedException { OverrideTopLevelMessage: not false } ex)
		{
			AddWarningMessage(ex.UserMessage, ex.SafeUserMessage, logId);
		}
		else
		{
			AddWarningMessage(GenericWarningMessage, GetDetailsForException(e), logId);
		}
	}

	internal void AddShowDialogServerMessage(BaseDialog dialog, bool sendData)
	{
		_serverMessages.Add(new ShowDialogServerMessage(dialog, sendData));
	}

	internal void AddCloseDocumentServerMessage(Document document)
	{
		bool flag = document?.HostInformation.NeedPostback ?? false;
		if (document != null && document.UserMessages != null && document.UserMessages.OverrideErrorOnSubmit)
		{
			_messages.Clear();
		}
		CloseDocumentUserMessage.State state = CloseDocumentUserMessage.State.None;
		if (flag)
		{
			state |= CloseDocumentUserMessage.State.NeedPostback;
		}
		if (document != null && document.WasSavedOrSubmitted)
		{
			state |= CloseDocumentUserMessage.State.WasSavedOrSubmitted;
		}
		_messages.Add(new CloseDocumentUserMessage(state));
		_serverMessages.Add(new GenericServerMessage(ServerMessageType.CloseDocument));
	}

	internal void AddStartBlankFormMessage(Document document)
	{
		string text = null;
		document.AbandonCurrentSession(shouldCloseimmediately: false);
		if (document.XmlLocation != null)
		{
			text = FormInvocation.CreateOpenNewFormUrl(document);
		}
		if (text == null)
		{
			AddFormSubmitEvent();
			return;
		}
		document.HostInformation.UrlToNavigateOnClose = null;
		document.SetUrlToNavigateOnClose(document.ContextSite, HttpContext.Current, text, failInsteadOfIgnoreCrossSiteCall: false);
		AddCloseDocumentServerMessage(document);
	}

	internal void ShowFailureMessage(Exception e)
	{
		ShowFailureMessage(e, ExceptionContext.Postback);
	}

	internal void ShowFailureMessage(Exception e, ExceptionContext context)
	{
		if (context == ExceptionContext.Close)
		{
			AddCloseDocumentServerMessage(null);
			return;
		}
		InfoPathException ex = e as InfoPathException;
		string logId = null;
		if (ex != null)
		{
			logId = ex.LogId;
		}
		if (e is InfoPathLocalizedException { OverrideTopLevelMessage: not false } ex2)
		{
			ShowFailureMessage(ex2.UserMessage, ex2.DetailedMessage, logId);
		}
		else
		{
			ShowFailureMessage((context == ExceptionContext.Load) ? GenericInvocationFailureMessage : GenericFailureMessage, GetDetailsForException(e), logId);
		}
	}

	internal void ShowFailureMessage(string message)
	{
		ShowFailureMessage(message, null, null);
	}

	internal void ShowFailureMessage(string message, string detailedMessage, string logId)
	{
		_messages.Clear();
		_messages.Add(new DetailedUserMessage(message, DisplayAs.Fatal, detailedMessage, logId));
		_fatalMessageLogged = true;
	}

	internal void ShowFailureNoRetryMessage(string message, string detailedMessage, string logId)
	{
		_messages.Clear();
		_messages.Add(new DetailedUserMessage(message, DisplayAs.FailureNoRetry, detailedMessage, logId));
		_fatalMessageLogged = true;
	}

	internal void ShowRetryMessage(Exception exception)
	{
		_messages.Clear();
		SetULSCategory(exception);
		_messages.Add(new DetailedUserMessage(GenericWarningMessage, DisplayAs.OfflineError, GetDetailsForException(exception), null));
		_fatalMessageLogged = true;
	}

	internal static bool IsFatalException(Exception exception)
	{
		ExceptionSeverity exceptionSeverity = GetExceptionSeverity(exception);
		if (exceptionSeverity != ExceptionSeverity.SessionFatal)
		{
			return exceptionSeverity == ExceptionSeverity.FailFast;
		}
		return true;
	}

	internal static bool ShouldWatson(Exception exception)
	{
		if (!(exception is ThreadAbortException) && !(exception is InfoPathException))
		{
			return !(exception is SecurityException);
		}
		return false;
	}

	internal static ExceptionSeverity GetExceptionSeverity(Exception exception)
	{
		if (exception is ThreadAbortException || exception is StackOverflowException || exception is AccessViolationException || exception is AppDomainUnloadedException || exception is BadImageFormatException || exception is TypeInitializationException || exception is MissingMethodException || exception is ExecutionEngineException)
		{
			return ExceptionSeverity.FailFast;
		}
		if (exception is SecurityException || exception is InfoPathFailureNoRetryException || exception is InfoPathFatalException)
		{
			return ExceptionSeverity.SessionFatal;
		}
		return ExceptionSeverity.Recoverable;
	}

	private static string GetDetailsForException(Exception e)
	{
		_ = e.Message;
		if (e is InfoPathLocalizedException ex)
		{
			if (!string.IsNullOrEmpty(ex.DetailedMessage))
			{
				return ex.DetailedMessage;
			}
			if (!string.IsNullOrEmpty(ex.UserMessage))
			{
				return ex.UserMessage;
			}
		}
		return string.Empty;
	}

	internal void RenderMobile(MobileXmlFormView mobileFormControl, bool renderButton)
	{
		List<UserMessage> list = new List<UserMessage>();
		List<UserMessage> list2 = new List<UserMessage>();
		List<UserMessage> list3 = new List<UserMessage>();
		foreach (UserMessage message in _messages)
		{
			switch (message.DisplayAs)
			{
			case DisplayAs.Alert:
				list3.Add(message);
				break;
			case DisplayAs.Inline:
				list3.Add(message);
				break;
			case DisplayAs.Fatal:
				list.Add(message);
				break;
			case DisplayAs.Warning:
				list2.Add(message);
				break;
			case DisplayAs.PreLoadWarning:
				list.Add(message);
				break;
			case DisplayAs.FormOpenError:
				list.Add(message);
				break;
			}
		}
		int num = list.Count + list2.Count + list3.Count;
		if (num == 1)
		{
			RenderSingleUserMessage(mobileFormControl, list, list2, list3, renderButton);
		}
		else
		{
			RenderAllUserMessage(mobileFormControl, list, list2, list3, renderButton);
		}
	}

	private static void RenderSingleUserMessage(MobileXmlFormView mobileFormControl, List<UserMessage> fatalUserMessages, List<UserMessage> warningUserMessages, List<UserMessage> alertUserMessages, bool renderButton)
	{
		if (fatalUserMessages.Count > 0)
		{
			RenderUserMessage(mobileFormControl, fatalUserMessages[0], InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.MobileErrorTextLabel), renderButton, isFatal: true);
		}
		else if (warningUserMessages.Count > 0)
		{
			RenderUserMessage(mobileFormControl, warningUserMessages[0], InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.MobileWarningTextLabel), renderButton, isFatal: false);
		}
		else if (alertUserMessages.Count > 0)
		{
			RenderUserMessage(mobileFormControl, alertUserMessages[0], InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.MobileAlertTextLabel), renderButton, isFatal: false);
		}
	}

	private static void RenderAllUserMessage(MobileXmlFormView mobileFormControl, List<UserMessage> fatalUserMessages, List<UserMessage> warningUserMessages, List<UserMessage> alertlUserMessages, bool renderButton)
	{
		bool flag = false;
		foreach (UserMessage fatalUserMessage in fatalUserMessages)
		{
			flag = true;
			RenderUserMessage(mobileFormControl, fatalUserMessage, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.MobileErrorTextLabel), renderButton: false, isFatal: true);
		}
		foreach (UserMessage warningUserMessage in warningUserMessages)
		{
			RenderUserMessage(mobileFormControl, warningUserMessage, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.MobileWarningTextLabel), renderButton: false, isFatal: false);
		}
		foreach (UserMessage alertlUserMessage in alertlUserMessages)
		{
			RenderUserMessage(mobileFormControl, alertlUserMessage, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.MobileAlertTextLabel), renderButton: false, isFatal: false);
		}
		if (renderButton)
		{
			HorizontalLine horizontalLine = new HorizontalLine();
			horizontalLine.BreakAfter = false;
			mobileFormControl.Controls.Add(horizontalLine);
			if (flag)
			{
				AddMobileFatalMessageButton(mobileFormControl);
			}
			else
			{
				AddMobileWarningMessageButton(mobileFormControl);
			}
		}
	}

	private static void RenderUserMessage(MobileXmlFormView mobileFormControl, UserMessage message, string prefix, bool renderButton, bool isFatal)
	{
		AddMobileUserMessage(mobileFormControl, prefix, renderButton, message, Color.Red);
		if (renderButton)
		{
			if (isFatal)
			{
				AddMobileFatalMessageButton(mobileFormControl);
			}
			else
			{
				AddMobileWarningMessageButton(mobileFormControl);
			}
		}
		AddMobileUserMessageDetail(mobileFormControl, message);
	}

	private static bool IsMobileDisplayMessages(DisplayAs displayAs)
	{
		switch (displayAs)
		{
		case DisplayAs.Alert:
		case DisplayAs.Inline:
		case DisplayAs.Warning:
		case DisplayAs.Fatal:
		case DisplayAs.PreLoadWarning:
		case DisplayAs.FormOpenError:
			return true;
		default:
			return false;
		}
	}

	private static void AddMobileUserMessage(MobileXmlFormView mobileFormControl, string prefix, bool prefixNeedBreakAfter, UserMessage userMessage, Color color)
	{
		Label label = new Label();
		label.Text = prefix;
		label.ForeColor = Color.Red;
		label.BreakAfter = prefixNeedBreakAfter;
		mobileFormControl.Controls.Add(label);
		TextView textView = new TextView();
		textView.Text = SPHttpUtility.HtmlEncode(userMessage.MessageText);
		textView.ForeColor = color;
		mobileFormControl.Controls.Add(textView);
	}

	private static void AddMobileFatalMessageButton(MobileXmlFormView mobileFormControl)
	{
		Command command = new Command();
		command.Text = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ContinueEditing);
		command.ID = "StartOver";
		command.Click += mobileFormControl.OnStartOver;
		mobileFormControl.Controls.Add(command);
	}

	private static void AddMobileWarningMessageButton(MobileXmlFormView mobileFormControl)
	{
		Command command = new Command();
		command.Text = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ContinueEditing);
		command.ID = "Update";
		command.Click += mobileFormControl.OnUpdate;
		mobileFormControl.Controls.Add(command);
	}

	private static void AddMobileUserMessageDetail(MobileXmlFormView mobileFormControl, UserMessage userMessage)
	{
		if (userMessage is DetailedUserMessage detailedUserMessage && !string.IsNullOrEmpty(detailedUserMessage.DetailedMessage))
		{
			HorizontalLine horizontalLine = new HorizontalLine();
			horizontalLine.BreakAfter = false;
			mobileFormControl.Controls.Add(horizontalLine);
			Label label = new Label();
			label.Text = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.MobileDetailTextLabel);
			label.BreakAfter = true;
			label.ForeColor = Color.Red;
			mobileFormControl.Controls.Add(label);
			TextView textView = new TextView();
			textView.Text = SPHttpUtility.HtmlEncode(detailedUserMessage.DetailedMessage);
			textView.BreakAfter = true;
			mobileFormControl.Controls.Add(textView);
		}
	}

	private static bool RequiresHtmlEncoding(DisplayAs displayType)
	{
		if (displayType != DisplayAs.Fatal && displayType != DisplayAs.FailureNoRetry && displayType != DisplayAs.FormOpenError && displayType != DisplayAs.OfflineError && displayType != DisplayAs.PreLoadWarning)
		{
			return displayType == DisplayAs.Warning;
		}
		return true;
	}

	internal void Render(ScriptWriter writer)
	{
		writer.WriteStartArray();
		foreach (UserMessage message in _messages)
		{
			DetailedUserMessage detailedUserMessage = message as DetailedUserMessage;
			DisplayAs value = ((!InitialLoad || message.DisplayAs != DisplayAs.Fatal) ? message.DisplayAs : DisplayAs.FormOpenError);
			writer.WriteStartArray();
			writer.WriteValue((int)value);
			if (RequiresHtmlEncoding(message.DisplayAs))
			{
				writer.WriteValue(SPHttpUtility.HtmlEncode(message.MessageText));
			}
			else
			{
				writer.WriteValue(message.MessageText);
			}
			if (detailedUserMessage != null)
			{
				writer.WriteValue(SPHttpUtility.HtmlEncode(detailedUserMessage.DetailedMessage));
				if (ShouldEvent(detailedUserMessage))
				{
					writer.WriteValue(SPHttpUtility.HtmlEncode(detailedUserMessage.LogId));
				}
				else
				{
					writer.WriteValue(string.Empty);
				}
			}
			Guid guid = ULS.CorrelationGetVisibleID();
			if (guid != Guid.Empty)
			{
				writer.WriteValue(SPHttpUtility.HtmlEncode(guid.ToString()));
			}
			writer.WriteEndArray();
		}
		writer.WriteEndArray();
	}

	private bool ShouldEvent(DetailedUserMessage message)
	{
		string logId = message.LogId;
		ULSEventSeverity value = ULSEventSeverity.Verbose;
		if (!string.IsNullOrEmpty(logId))
		{
			_ulsEventSeverityMap.TryGetValue(logId, out value);
		}
		bool result = false;
		if (_ulsCat != null)
		{
			SPDiagnosticsArea val = ((SPDiagnosticsServiceBase)DiagnosticsService.Local).Areas["InfoPath Forms Services"];
			IEnumerator<SPDiagnosticsCategory> enumerator = val.Categories.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (((SPDiagnosticsItem)enumerator.Current).Id == _ulsCat.Id && ULS.ShouldEvent(_ulsCat, value))
				{
					result = true;
					break;
				}
			}
		}
		else
		{
			result = true;
		}
		return result;
	}

	private static ExceptionHandlerResult SchemaValidationExceptionHandler(Document document, UserMessages userMessages, Exception exception)
	{
		SchemaValidationException ex = exception as SchemaValidationException;
		if (document.Solution.DataAdapters.ShowFailureDialogAfterSubmit)
		{
			userMessages.AddAlert(document.Solution.DataAdapters.SubmitErrorMessage);
		}
		else
		{
			foreach (ValidationEventArgs error in ex.Errors)
			{
				userMessages.AddAlert(error);
			}
		}
		return ExceptionHandlerResult.Succeeded;
	}

	private static ExceptionHandlerResult CustomValidationExceptionHandler(Document document, UserMessages userMessages, Exception exception)
	{
		CustomValidationException ex = exception as CustomValidationException;
		if (document.Solution.DataAdapters.ShowFailureDialogAfterSubmit && ex.FromSubmit)
		{
			userMessages.AddAlert(document.Solution.DataAdapters.SubmitErrorMessage);
		}
		else
		{
			userMessages.AddAlert(exception.Message);
		}
		return ExceptionHandlerResult.Succeeded;
	}

	private static ExceptionHandlerResult DataAdapterExceptionHandler(Document document, UserMessages userMessages, Exception exception)
	{
		DataAdapterException ex = exception as DataAdapterException;
		ULS.ShipAssertTag(1831891833u, ULSCat.msoulscat_formservices_runtime, ex.BypassWatson);
		if (ex.Type == DataAdapterExceptionType.UseSubmitErrorMessage)
		{
			if (document == null || document.Solution.DataAdapters.ShowFailureDialogAfterSubmit)
			{
				if (ex.WriteToSystemEventLog)
				{
					userMessages.AddWarningMessage(ex.UserMessage, ex.SafeUserMessage, ex.LogId);
				}
				else
				{
					userMessages.AddWarningMessage(ex.UserMessage, ex.SafeUserMessage);
				}
			}
		}
		else if (ex.Cause == DataAdapterExceptionCause.QueryValidationErrorsExist || ex.Cause == DataAdapterExceptionCause.ValidationErrorsExist)
		{
			userMessages.AddWarningMessage(ex.UserMessage, ex.SafeUserMessage, ex.LogId);
		}
		else
		{
			userMessages.AddWarningMessage(ex.UserMessage, ex.SafeUserMessage, ex.LogId);
		}
		return ExceptionHandlerResult.Succeeded;
	}

	private static ExceptionHandlerResult RulesExceptionHandler(Document document, UserMessages userMessages, Exception exception)
	{
		RulesException ex = exception as RulesException;
		userMessages.AddWarningMessage(ex.UserMessage, ex.SafeUserMessage, ex.LogId);
		return ExceptionHandlerResult.Succeeded;
	}

	private static ExceptionHandlerResult SignatureExceptionHandler(Document document, UserMessages userMessages, Exception exception)
	{
		userMessages.AddWarningMessage(exception.Message);
		return ExceptionHandlerResult.Succeeded;
	}

	private static ExceptionHandlerResult UserCodeExecutionExceptionHandler(Document document, UserMessages userMessages, Exception exception)
	{
		userMessages.AddWarningMessage(exception.Message);
		return ExceptionHandlerResult.Succeeded;
	}

	private static ExceptionHandlerResult InfoPathControlNotFoundExceptionHandler(Document document, UserMessages userMessages, Exception exception)
	{
		InfoPathControlNotFoundException ex = exception as InfoPathControlNotFoundException;
		userMessages.AddWarningMessage(exception.Message, ex.DetailedMessage);
		return ExceptionHandlerResult.Succeeded;
	}

	private static ExceptionHandlerResult InfoPathFailureNoRetryExceptionHandler(Document document, UserMessages userMessages, Exception exception)
	{
		InfoPathFailureNoRetryException ex = exception as InfoPathFailureNoRetryException;
		userMessages.ShowFailureNoRetryMessage(exception.Message, ex.DetailedMessage, ex.LogId);
		if (!ex.SaveUserSession)
		{
			return new ExceptionHandlerResult(ExceptionHandlerSessionAction.AbortSession, rethrow: false, watson: false);
		}
		return ExceptionHandlerResult.Succeeded;
	}

	[Conditional("DEBUG")]
	private static void EnsureSealedFeatureExceptionsInMap()
	{
		foreach (Type key in _featureExceptionMap.Keys)
		{
			_ = key != typeof(DataAdapterException);
		}
	}
}
