using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Threading;
using System.Web;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class Monitoring
{
	private enum MessageFormatType
	{
		ClientSolutionException,
		ClientSolutionExceptionUdc,
		ClientSolution,
		ClientException,
		Client
	}

	private sealed class EventData
	{
		private const string POST = "POST";

		private const string GET = "GET";

		private const string FORMRESOURCE = "FORMRESOURCE.ASPX";

		private const string POSTBACK = "POSTBACK.FORMSERVER.ASPX";

		private const string DISPLAYIFS = "DISPLAYIFS.ASPX";

		private const string EDITIFS = "EDITIFS.ASPX";

		private const string NEWIFS = "NEWIFS.ASPX";

		private string _userName;

		private string _requestingUrl;

		private string _formUrn;

		private string _formCaption;

		private bool _formInfoSet;

		private string _exceptionClass;

		private string _exceptionMessage;

		private string _udcFileName;

		private bool _exceptionInfoSet;

		private string[] _parameters;

		internal EventData()
		{
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				if (current.User.Identity != null)
				{
					_userName = current.User.Identity.Name;
				}
				_requestingUrl = current.Request.Url.ToString();
			}
			else
			{
				ULS.SendTraceTag(1831957864u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "IPFS Monitoring was logging mapped event but current HttpContext was null so user name, IP, and requested url could not be logged,");
			}
		}

		internal void GetInfoFromSolution(Solution solution)
		{
			if (solution != null)
			{
				_formUrn = solution.Information.Name.ToString();
				_formCaption = solution.Information.Caption;
			}
			_formInfoSet = true;
		}

		internal void GetInfoFromFormTemplate(FormTemplate formTemplate)
		{
			if ((SPPersistedObject)(object)formTemplate != (SPPersistedObject)null)
			{
				_formUrn = formTemplate.FormId;
				_formCaption = formTemplate.GetProperty("Caption");
			}
			_formInfoSet = true;
		}

		internal void GetInfoFromException(Exception exception)
		{
			if (exception != null)
			{
				_exceptionClass = exception.GetType().Name;
				_exceptionMessage = exception.Message;
				if (exception.InnerException != null)
				{
					_exceptionMessage = _exceptionMessage + "\n" + exception.InnerException.Message;
				}
				if (exception is DataAdapterException ex)
				{
					_udcFileName = ex.UdcLocation;
				}
			}
			_exceptionInfoSet = true;
		}

		internal void GetInfoFromParameters(string[] parameters)
		{
			_parameters = parameters;
		}

		internal string[] ToArray(MessageFormatType messageFormatType)
		{
			List<string> list = new List<string>(12);
			SetRequestingUrl();
			if (_parameters != null)
			{
				string[] parameters = _parameters;
				foreach (string text in parameters)
				{
					list.Add((text != null) ? text : string.Empty);
				}
			}
			switch (messageFormatType)
			{
			case MessageFormatType.ClientSolutionException:
				AddClientExceptionInfo(list);
				break;
			case MessageFormatType.ClientSolutionExceptionUdc:
				AddClientExceptionUdcInfo(list);
				break;
			case MessageFormatType.ClientSolution:
				list.Add((_userName != null) ? _userName : string.Empty);
				list.Add((_formCaption != null) ? _formCaption : string.Empty);
				list.Add(string.Empty);
				list.Add((_requestingUrl != null) ? _requestingUrl : string.Empty);
				list.Add((_formUrn != null) ? _formUrn : string.Empty);
				break;
			case MessageFormatType.ClientException:
				list.Add((_userName != null) ? _userName : string.Empty);
				list.Add(string.Empty);
				list.Add((_requestingUrl != null) ? _requestingUrl : string.Empty);
				list.Add((_exceptionClass != null) ? _exceptionClass : string.Empty);
				list.Add((_exceptionMessage != null) ? _exceptionMessage : string.Empty);
				break;
			case MessageFormatType.Client:
				list.Add((_userName != null) ? _userName : string.Empty);
				list.Add(string.Empty);
				list.Add((_requestingUrl != null) ? _requestingUrl : string.Empty);
				break;
			}
			return list.ToArray();
		}

		private void SetRequestingUrl()
		{
			HttpRequest httpRequest = null;
			if (HttpContext.Current != null)
			{
				httpRequest = HttpContext.Current.Request;
				if (httpRequest.UrlReferrer != null && httpRequest.Url != null && !string.IsNullOrEmpty(httpRequest.Url.AbsolutePath) && !string.IsNullOrEmpty(httpRequest.RequestType) && !string.IsNullOrEmpty(httpRequest.UrlReferrer.AbsolutePath))
				{
					string text = httpRequest.Url.AbsolutePath.ToUpperInvariant();
					string requestingUrl = httpRequest.UrlReferrer.ToString();
					string strB = httpRequest.RequestType.ToUpperInvariant();
					if (string.Compare("POST", strB, StringComparison.OrdinalIgnoreCase) == 0)
					{
						_requestingUrl = requestingUrl;
					}
					else if (string.Compare("GET", strB, StringComparison.OrdinalIgnoreCase) == 0 && (text.Contains("FORMRESOURCE.ASPX") || text.Contains("POSTBACK.FORMSERVER.ASPX") || text.Contains("DISPLAYIFS.ASPX") || text.Contains("EDITIFS.ASPX") || text.Contains("NEWIFS.ASPX")))
					{
						_requestingUrl = requestingUrl;
					}
				}
			}
			else
			{
				ULS.SendTraceTag(1831957868u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "The context was null when trying to set the Requesting URL");
			}
		}

		private void AddClientExceptionUdcInfo(List<string> arguments)
		{
			arguments.Add((_userName != null) ? _userName : string.Empty);
			arguments.Add((_formCaption != null) ? _formCaption : string.Empty);
			arguments.Add(string.Empty);
			arguments.Add((_udcFileName != null) ? _udcFileName : string.Empty);
			arguments.Add((_requestingUrl != null) ? _requestingUrl : string.Empty);
			arguments.Add((_formUrn != null) ? _formUrn : string.Empty);
			arguments.Add((_exceptionClass != null) ? _exceptionClass : string.Empty);
			arguments.Add((_exceptionMessage != null) ? _exceptionMessage : string.Empty);
		}

		private void AddClientExceptionInfo(List<string> arguments)
		{
			arguments.Add((_userName != null) ? _userName : string.Empty);
			arguments.Add((_formCaption != null) ? _formCaption : string.Empty);
			arguments.Add(string.Empty);
			arguments.Add((_requestingUrl != null) ? _requestingUrl : string.Empty);
			arguments.Add((_formUrn != null) ? _formUrn : string.Empty);
			arguments.Add((_exceptionClass != null) ? _exceptionClass : string.Empty);
			arguments.Add((_exceptionMessage != null) ? _exceptionMessage : string.Empty);
		}
	}

	private sealed class EventDescriptor
	{
		private MonitoringEvent _monitoringEvent;

		private ULSEvent _ulsEvent;

		private MessageFormatType _messageFormatType;

		private int _numberOfParameters;

		internal MonitoringEvent MonitoringEvent => _monitoringEvent;

		internal ULSEvent ULSEvent => _ulsEvent;

		internal MessageFormatType MessageFormatType => _messageFormatType;

		internal EventDescriptor(MonitoringEvent monitoringEvent, ULSEvent ulsEvent, MessageFormatType messageFormatType, int numberOfParameters)
		{
			_monitoringEvent = monitoringEvent;
			_ulsEvent = ulsEvent;
			_messageFormatType = messageFormatType;
			_numberOfParameters = numberOfParameters;
		}
	}

	private static readonly EventDescriptor[] Events = new EventDescriptor[36]
	{
		new EventDescriptor(MonitoringEvent.IpfsSolutionLoadFailure, ULSEvent.eventIpfsSolutionLoadFailure, MessageFormatType.ClientSolutionException, 0),
		new EventDescriptor(MonitoringEvent.IpfsPostbackFailure, ULSEvent.eventIpfsPostbackFailure, MessageFormatType.ClientSolutionException, 0),
		new EventDescriptor(MonitoringEvent.IpfsExceptionAsError, ULSEvent.eventIpfsExceptionAsError, MessageFormatType.ClientSolutionException, 0),
		new EventDescriptor(MonitoringEvent.IpfsExceptionAsWarning, ULSEvent.eventIpfsExceptionAsWarning, MessageFormatType.ClientSolutionException, 0),
		new EventDescriptor(MonitoringEvent.IpfsInvalidEventLog, ULSEvent.eventIpfsInvalidEventLog, MessageFormatType.ClientSolution, 0),
		new EventDescriptor(MonitoringEvent.IpfsWebFilesListLoadFailed, ULSEvent.eventIpfsWebFilesListLoadFailed, MessageFormatType.ClientException, 0),
		new EventDescriptor(MonitoringEvent.IpfsUnexpectedSessionStateVersion, ULSEvent.eventIpfsUnexpectedSessionStateVersion, MessageFormatType.Client, 0),
		new EventDescriptor(MonitoringEvent.IpfsSolutionCacheChurning, ULSEvent.eventIpfsSolutionCacheChurning, MessageFormatType.Client, 0),
		new EventDescriptor(MonitoringEvent.IpfsCalculationsExceededStackDepth, ULSEvent.eventIpfsCalculationsExceededStackDepth, MessageFormatType.ClientSolution, 0),
		new EventDescriptor(MonitoringEvent.IpfsRulesExceededStackDepth, ULSEvent.eventIpfsRulesExceededStackDepth, MessageFormatType.ClientSolution, 0),
		new EventDescriptor(MonitoringEvent.IpfsBusinessLogicExceededReentrantCount, ULSEvent.eventIpfsBusinessLogicExceededReentrantCount, MessageFormatType.ClientSolution, 0),
		new EventDescriptor(MonitoringEvent.IpfsBusinessLogicExceededTimeout, ULSEvent.eventIpfsBusinessLogicExceededTimeout, MessageFormatType.ClientSolutionException, 0),
		new EventDescriptor(MonitoringEvent.IpfsBusinessLogicOutOfMemory, ULSEvent.eventIpfsBusinessLogicOutOfMemory, MessageFormatType.ClientSolutionException, 0),
		new EventDescriptor(MonitoringEvent.IpfsBusinessLogicLoadException, ULSEvent.eventIpfsBusinessLogicLoadException, MessageFormatType.ClientSolutionException, 0),
		new EventDescriptor(MonitoringEvent.IpfsNonSerializableBusinessLogic, ULSEvent.eventIpfsNonSerializableBusinessLogic, MessageFormatType.ClientSolution, 1),
		new EventDescriptor(MonitoringEvent.IpfsBusinessLogicFailed, ULSEvent.eventIpfsBusinessLogicFailed, MessageFormatType.ClientSolutionException, 0),
		new EventDescriptor(MonitoringEvent.IpfsDataAdapterQueryFailure, ULSEvent.eventIpfsDataAdapterQueryFailure, MessageFormatType.ClientSolutionExceptionUdc, 1),
		new EventDescriptor(MonitoringEvent.IpfsDataAdapterSubmitFailure, ULSEvent.eventIpfsDataAdapterSubmitFailure, MessageFormatType.ClientSolutionException, 0),
		new EventDescriptor(MonitoringEvent.IpfsDataAdapterSecurityErrorQuery, ULSEvent.eventIpfsDataAdapterSecurityErrorQuery, MessageFormatType.ClientSolutionExceptionUdc, 1),
		new EventDescriptor(MonitoringEvent.IpfsDataAdapterSecurityErrorSubmit, ULSEvent.eventIpfsDataAdapterSecurityErrorSubmit, MessageFormatType.ClientSolutionException, 1),
		new EventDescriptor(MonitoringEvent.IpfsSsoPTAttempted, ULSEvent.eventIpfsSsoPTAttempted, MessageFormatType.Client, 1),
		new EventDescriptor(MonitoringEvent.IpfsSsoLogonAttempted, ULSEvent.eventIpfsSsoLogonAttempted, MessageFormatType.Client, 1),
		new EventDescriptor(MonitoringEvent.IpfsActivationFailed, ULSEvent.eventIpfsActivationFailed, MessageFormatType.ClientSolutionException, 1),
		new EventDescriptor(MonitoringEvent.IpfsDeactivationFailed, ULSEvent.eventIpfsDeactivationFailed, MessageFormatType.ClientSolutionException, 1),
		new EventDescriptor(MonitoringEvent.IpfsRemovalFailed, ULSEvent.eventIpfsRemovalFailed, MessageFormatType.ClientSolutionException, 0),
		new EventDescriptor(MonitoringEvent.IpfsConvertedDataVersionMismatch, ULSEvent.eventIpfsConvertedDataVersionMismatch, MessageFormatType.Client, 3),
		new EventDescriptor(MonitoringEvent.IpfsConflictingAssemblyIdentitiesFound, ULSEvent.eventIpfsConflictingAssemblyIdentitiesFound, MessageFormatType.Client, 3),
		new EventDescriptor(MonitoringEvent.IpfsDoSSessionStateSize, ULSEvent.eventIpfsDoSSessionStateSize, MessageFormatType.ClientSolution, 2),
		new EventDescriptor(MonitoringEvent.IpfsDoSPostbacksPerSession, ULSEvent.eventIpfsDoSPostbacksPerSession, MessageFormatType.ClientSolution, 2),
		new EventDescriptor(MonitoringEvent.IpfsDoSActionsPerPostback, ULSEvent.eventIpfsDoSActionsPerPostback, MessageFormatType.ClientSolution, 2),
		new EventDescriptor(MonitoringEvent.IpfsDataConnectionRoundTrip, ULSEvent.eventIpfsDataConnectionRoundTrip, MessageFormatType.ClientSolution, 1),
		new EventDescriptor(MonitoringEvent.IpfsDataConnectionResponseSize, ULSEvent.eventIpfsDataConnectionResponseSize, MessageFormatType.ClientSolution, 1),
		new EventDescriptor(MonitoringEvent.IpfsFormLoadTimeExceedsMax, ULSEvent.eventIpfsFormLoadTimeExceedsMax, MessageFormatType.ClientSolution, 1),
		new EventDescriptor(MonitoringEvent.IpfsDataConnectionTimeout, ULSEvent.eventIpfsDataConnectionTimeout, MessageFormatType.ClientSolution, 1),
		new EventDescriptor(MonitoringEvent.IpfsStateServiceMisconfigured, ULSEvent.eventIpfsStateServiceMisconfigured, MessageFormatType.Client, 0),
		new EventDescriptor(MonitoringEvent.IpfsMissingAdminForm, ULSEvent.eventIpfsMissingAdminForm, MessageFormatType.Client, 1)
	};

	private static readonly Dictionary<MonitoringEvent, EventDescriptor> EventMap = ConstructEventMap();

	private static Dictionary<string, WebExceptionStatus> WebExceptionStatusAttributesLookup = ConstructWebExceptionStatusAttributesLookup();

	private static Dictionary<WebExceptionStatus, string> WebExceptionStatusAttributesPrintMap = ConstructWebExceptionStatusAttributesPrintMap();

	private static Dictionary<MonitoringEvent, EventDescriptor> ConstructEventMap()
	{
		Dictionary<MonitoringEvent, EventDescriptor> dictionary = new Dictionary<MonitoringEvent, EventDescriptor>(EnumComparer.IntValue(MonitoringEvent.IpfsSolutionLoadFailure));
		EventDescriptor[] events = Events;
		foreach (EventDescriptor eventDescriptor in events)
		{
			dictionary.Add(eventDescriptor.MonitoringEvent, eventDescriptor);
		}
		return dictionary;
	}

	private static Dictionary<string, WebExceptionStatus> ConstructWebExceptionStatusAttributesLookup()
	{
		Dictionary<string, WebExceptionStatus> dictionary = new Dictionary<string, WebExceptionStatus>(StringComparer.Ordinal);
		dictionary.Add("Success", WebExceptionStatus.Success);
		dictionary.Add("NameResolutionFailure", WebExceptionStatus.NameResolutionFailure);
		dictionary.Add("ConnectFailure", WebExceptionStatus.ConnectFailure);
		dictionary.Add("ReceiveFailure", WebExceptionStatus.ReceiveFailure);
		dictionary.Add("SendFailure", WebExceptionStatus.SendFailure);
		dictionary.Add("PipelineFailure", WebExceptionStatus.PipelineFailure);
		dictionary.Add("RequestCanceled", WebExceptionStatus.RequestCanceled);
		dictionary.Add("ProtocolError", WebExceptionStatus.ProtocolError);
		dictionary.Add("ConnectionClosed", WebExceptionStatus.ConnectionClosed);
		dictionary.Add("TrustFailure", WebExceptionStatus.TrustFailure);
		dictionary.Add("SecureChannelFailure", WebExceptionStatus.SecureChannelFailure);
		dictionary.Add("ServerProtocolViolation", WebExceptionStatus.ServerProtocolViolation);
		dictionary.Add("KeepAliveFailure", WebExceptionStatus.KeepAliveFailure);
		dictionary.Add("Pending", WebExceptionStatus.Pending);
		dictionary.Add("Timeout", WebExceptionStatus.Timeout);
		dictionary.Add("ProxyNameResolutionFailure", WebExceptionStatus.ProxyNameResolutionFailure);
		dictionary.Add("UnknownError", WebExceptionStatus.UnknownError);
		dictionary.Add("MessageLengthLimitExceeded", WebExceptionStatus.MessageLengthLimitExceeded);
		dictionary.Add("CacheEntryNotFound", WebExceptionStatus.CacheEntryNotFound);
		dictionary.Add("RequestProhibitedByCachePolicy", WebExceptionStatus.RequestProhibitedByCachePolicy);
		dictionary.Add("RequestProhibitedByProxy", WebExceptionStatus.RequestProhibitedByProxy);
		return dictionary;
	}

	private static Dictionary<WebExceptionStatus, string> ConstructWebExceptionStatusAttributesPrintMap()
	{
		Dictionary<WebExceptionStatus, string> dictionary = new Dictionary<WebExceptionStatus, string>(EnumComparer.IntValue(WebExceptionStatus.Success));
		dictionary.Add(WebExceptionStatus.Success, "Success");
		dictionary.Add(WebExceptionStatus.NameResolutionFailure, "NameResolutionFailure");
		dictionary.Add(WebExceptionStatus.ConnectFailure, "ConnectFailure");
		dictionary.Add(WebExceptionStatus.ReceiveFailure, "ReceiveFailure");
		dictionary.Add(WebExceptionStatus.SendFailure, "SendFailure");
		dictionary.Add(WebExceptionStatus.PipelineFailure, "PipelineFailure");
		dictionary.Add(WebExceptionStatus.RequestCanceled, "RequestCanceled");
		dictionary.Add(WebExceptionStatus.ProtocolError, "ProtocolError");
		dictionary.Add(WebExceptionStatus.ConnectionClosed, "ConnectionClosed");
		dictionary.Add(WebExceptionStatus.TrustFailure, "TrustFailure");
		dictionary.Add(WebExceptionStatus.SecureChannelFailure, "SecureChannelFailure");
		dictionary.Add(WebExceptionStatus.ServerProtocolViolation, "ServerProtocolViolation");
		dictionary.Add(WebExceptionStatus.KeepAliveFailure, "KeepAliveFailure");
		dictionary.Add(WebExceptionStatus.Pending, "Pending");
		dictionary.Add(WebExceptionStatus.Timeout, "Timeout");
		dictionary.Add(WebExceptionStatus.ProxyNameResolutionFailure, "ProxyNameResolutionFailure");
		dictionary.Add(WebExceptionStatus.UnknownError, "UnknownError");
		dictionary.Add(WebExceptionStatus.MessageLengthLimitExceeded, "MessageLengthLimitExceeded");
		dictionary.Add(WebExceptionStatus.CacheEntryNotFound, "CacheEntryNotFound");
		dictionary.Add(WebExceptionStatus.RequestProhibitedByCachePolicy, "RequestProhibitedByCachePolicy");
		dictionary.Add(WebExceptionStatus.RequestProhibitedByProxy, "RequestProhibitedByProxy");
		return dictionary;
	}

	internal static void LogEventTag(uint TagID, MonitoringEvent monitoringEvent, params string[] parameters)
	{
		LogEventTag(TagID, monitoringEvent, null, parameters);
	}

	internal static void LogEventTag(uint TagID, MonitoringEvent monitoringEvent, Solution solution, params string[] parameters)
	{
		EventData eventData = new EventData();
		eventData.GetInfoFromSolution(solution);
		eventData.GetInfoFromParameters(parameters);
		SendMappedEventTag(TagID, monitoringEvent, eventData);
	}

	internal static void LogExceptionTag(uint TagID, MonitoringEvent monitoringEvent, Exception exception, params string[] parameters)
	{
		LogExceptionTag(TagID, monitoringEvent, (Solution)null, exception, parameters);
	}

	internal static void LogExceptionTag(uint TagID, MonitoringEvent monitoringEvent, Solution solution, Exception exception, params string[] parameters)
	{
		if (GlobalStorage.LastExceptionLogged != exception)
		{
			if (exception is ThreadAbortException)
			{
				ULS.SendTraceTag(1831957878u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, exception.Message);
				return;
			}
			if (exception is DataAdapterException { WriteToSystemEventLog: false })
			{
				ULS.SendTraceTag(1831957879u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Suppressed Windows Event Log for the following exception: {0}", exception.Message);
				return;
			}
			EventData eventData = new EventData();
			eventData.GetInfoFromSolution(solution);
			eventData.GetInfoFromException(exception);
			eventData.GetInfoFromParameters(parameters);
			SendMappedEventTag(TagID, monitoringEvent, eventData);
			GlobalStorage.LastExceptionLogged = exception;
		}
	}

	internal static void LogExceptionTag(uint TagID, MonitoringEvent monitoringEvent, FormTemplate formTemplate, Exception exception, params string[] parameters)
	{
		if (GlobalStorage.LastExceptionLogged != exception)
		{
			EventData eventData = new EventData();
			eventData.GetInfoFromFormTemplate(formTemplate);
			eventData.GetInfoFromException(exception);
			eventData.GetInfoFromParameters(parameters);
			SendMappedEventTag(TagID, monitoringEvent, eventData);
			GlobalStorage.LastExceptionLogged = exception;
		}
	}

	private static void SendMappedEventTag(uint TagID, MonitoringEvent monitoringEvent, EventData eventData)
	{
		EventDescriptor eventDescriptor = EventMap[monitoringEvent];
		ULS.SendMappedEventTag(TagID, eventDescriptor.ULSEvent, eventData.ToArray(eventDescriptor.MessageFormatType));
	}

	internal static void WriteLogEvent(string logId, Solution solution, DataAdapterException exception, string parameter)
	{
		string text = ULS.GetMappedEventId(ULSEvent.eventIpfsDataAdapterSecurityErrorSubmit).ToString(CultureInfo.InstalledUICulture);
		string text2 = ULS.GetMappedEventId(ULSEvent.eventIpfsDataAdapterSecurityErrorQuery).ToString(CultureInfo.InstalledUICulture);
		string text3 = ULS.GetMappedEventId(ULSEvent.eventIpfsDataAdapterQueryFailure).ToString(CultureInfo.InstalledUICulture);
		string text4 = ULS.GetMappedEventId(ULSEvent.eventIpfsNonSerializableBusinessLogic).ToString(CultureInfo.InstalledUICulture);
		EventDescriptor[] events = Events;
		foreach (EventDescriptor eventDescriptor in events)
		{
			if (logId == ULS.GetMappedEventId(eventDescriptor.ULSEvent).ToString(CultureInfo.InstalledUICulture))
			{
				if (logId == text || logId == text2 || logId == text3 || logId == text4)
				{
					LogExceptionTag(1831958064u, eventDescriptor.MonitoringEvent, solution, exception, parameter);
				}
				else
				{
					LogExceptionTag(1831958065u, eventDescriptor.MonitoringEvent, solution, exception);
				}
				break;
			}
		}
	}

	internal static void TraceOnLoadException(Exception exception)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High) && exception is FileNotFoundException ex)
		{
			ULS.SendTraceTag(1831958067u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "Form failed to open because the file {0} could not be loaded", ex.FileName);
			if (!string.IsNullOrEmpty(ex.FusionLog))
			{
				ULS.SendTraceTag(1831958068u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Assembly load failure details: {0}", ex.FusionLog);
			}
		}
	}
}
