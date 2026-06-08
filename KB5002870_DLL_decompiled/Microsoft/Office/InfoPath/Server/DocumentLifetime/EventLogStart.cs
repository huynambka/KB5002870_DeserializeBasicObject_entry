using System;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventLogStart : Event
{
	private enum Arguments
	{
		EventLogId,
		EditingId,
		SolutionId,
		LoadedFromXmlDocument,
		XmlLocation,
		XsnLocation,
		AbsoluteSolutionLocation,
		SaveLocation,
		WebUrl,
		UrlToNavigateOnClose,
		IsNew,
		IsFormServerHosted,
		DocumentClosed,
		IsV4UI,
		PostbackReason,
		PostbackType,
		TimeOfCreation,
		SessionState,
		FormID,
		OnAfterSubmit,
		WebCultureLcid,
		WebUiCultureLcid,
		OptimizedForFirstRequest,
		TimeZoneId,
		Canary,
		ArgumentCount
	}

	private int _eventLogId;

	private string _editingId;

	private string _solutionId;

	private string _xmlLocation;

	private string _xsnLocation;

	private string _saveLocation;

	private string _formID;

	private string _webLocation;

	private string _absoluteSolutionLocation;

	private string _urlToNavigateOnClose;

	private OnAfterSubmit _onAfterSubmit;

	private bool _loadedFromXmlDocument;

	private bool _isNew;

	private bool _isFormServerHosted;

	private bool _documentClosed;

	private bool _isV4UI;

	private bool _optimizedForFirstRequest;

	private CultureInfo _webCurrentCulture;

	private CultureInfo _webCurrentUICulture;

	private PostbackReason _postbackReason;

	private PostbackType _postbackType;

	private DateTime _timeOfCreation;

	private string _sessionState;

	private ushort _timeZoneId;

	private string _unverifiedCanaryValue;

	internal override int NumberOfArguments => 25;

	internal override EventType Type => EventType.StartEventLog;

	internal string EditingId
	{
		get
		{
			return _editingId;
		}
		set
		{
			_editingId = value;
		}
	}

	internal bool OptimizedForFirstRequest
	{
		get
		{
			return _optimizedForFirstRequest;
		}
		set
		{
			_optimizedForFirstRequest = value;
		}
	}

	internal int EventLogId
	{
		get
		{
			return _eventLogId;
		}
		set
		{
			_eventLogId = value;
		}
	}

	internal bool HasSolutionId => !string.IsNullOrEmpty(_solutionId);

	internal SolutionIdentity SolutionId => new SolutionIdentity(_solutionId);

	internal string XmlLocation => _xmlLocation;

	internal string XsnLocation => _xsnLocation;

	internal string WebLocation => _webLocation;

	internal string AbsoluteSolutionLocation => _absoluteSolutionLocation;

	internal string UrlToNavigateOnClose => _urlToNavigateOnClose;

	internal string SaveLocation => _saveLocation;

	internal OnAfterSubmit OnAfterSubmit => _onAfterSubmit;

	internal CultureInfo WebCurrentCulture => _webCurrentCulture;

	internal CultureInfo WebCurrentUICulture => _webCurrentUICulture;

	internal ushort TimeZoneID => _timeZoneId;

	internal string FormID => _formID;

	internal bool LoadedFromXmlDocument => _loadedFromXmlDocument;

	internal bool IsNew => _isNew;

	internal bool IsFormServerHosted => _isFormServerHosted;

	internal bool IsDocumentClosed => _documentClosed;

	internal bool IsV4UI => _isV4UI;

	internal string UnverifiedCanaryValue => _unverifiedCanaryValue;

	internal override bool ChangesDocument => false;

	internal PostbackReason PostbackReason => _postbackReason;

	internal PostbackType PostbackType => _postbackType;

	internal DateTime TimeOfCreation => _timeOfCreation;

	internal string SessionState
	{
		get
		{
			return _sessionState;
		}
		set
		{
			_sessionState = value;
		}
	}

	internal static string CreateEventLogStart(Document document, string viewState, bool isDocumentClosed)
	{
		string[] value = new string[25]
		{
			document.LastEventLogProcessed.ToString(CultureInfo.InvariantCulture),
			document.EditingSessionId,
			document.Solution.Information.SolutionId.ClientSideId,
			document.HostInformation.LoadedFromXmlDocument ? "1" : "0",
			HttpEncodingUtility.UrlPathEncode(document.HostInformation.XmlLocation),
			HttpEncodingUtility.UrlPathEncode(document.HostInformation.XsnLocation),
			HttpEncodingUtility.UrlPathEncode(document.HostInformation.AbsoluteSolutionLocation),
			HttpEncodingUtility.UrlPathEncode(document.HostInformation.SaveLocation),
			HttpEncodingUtility.UrlPathEncode(document.WebUrl),
			HttpEncodingUtility.UrlPathEncode(document.HostInformation.UrlToNavigateOnClose).Replace(";", "%3b"),
			document.New ? "1" : "0",
			document.HostInformation.IsFormServerHosted ? "1" : "0",
			isDocumentClosed ? "1" : "0",
			(document.Browser.RenderType == RenderType.Strict) ? "1" : "0",
			"0",
			"0",
			document.DateTimeOfCreation.Ticks.ToString(CultureInfo.InvariantCulture),
			viewState,
			HttpEncodingUtility.UrlPathEncode(document.HostInformation.FormID),
			((int)document.OnAfterSubmit).ToString(CultureInfo.InvariantCulture),
			CultureInfo.CurrentCulture.LCID.ToString(CultureInfo.InvariantCulture),
			CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture),
			document.OptimizedForFirstRequest ? "1" : "0",
			"0",
			Canary.CreateCanary(document.Solution, document.ContextSite)
		};
		return 1.ToString(CultureInfo.InvariantCulture) + ' ' + 8.ToString(CultureInfo.InvariantCulture) + ';' + string.Join(';'.ToString(CultureInfo.InvariantCulture), value) + ' ';
	}

	internal EventLogStart()
	{
	}

	internal void InitializeForErrorPage(string xsnLocation, string xmlLocation, string saveLocation, bool isFormServerHosted, string urlToNavigateOnClose, bool loadedFromXmlDocument, string formID)
	{
		_xsnLocation = xsnLocation;
		_xmlLocation = xmlLocation;
		_isFormServerHosted = isFormServerHosted;
		_saveLocation = saveLocation;
		_urlToNavigateOnClose = urlToNavigateOnClose;
		_loadedFromXmlDocument = loadedFromXmlDocument;
		_formID = formID;
	}

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		switch ((Arguments)argumentIndex)
		{
		case Arguments.EventLogId:
			if (!int.TryParse(argument, NumberStyles.Any, CultureInfo.InvariantCulture, out _eventLogId))
			{
				return false;
			}
			break;
		case Arguments.EditingId:
			_editingId = HttpEncodingUtility.UrlPathDecode(argument);
			break;
		case Arguments.SolutionId:
			_solutionId = HttpEncodingUtility.UrlPathDecode(argument);
			break;
		case Arguments.LoadedFromXmlDocument:
			_loadedFromXmlDocument = argument == "1";
			break;
		case Arguments.XmlLocation:
			_xmlLocation = HttpEncodingUtility.UrlPathDecode(argument);
			break;
		case Arguments.XsnLocation:
			_xsnLocation = HttpEncodingUtility.UrlPathDecode(argument);
			break;
		case Arguments.AbsoluteSolutionLocation:
			_absoluteSolutionLocation = HttpEncodingUtility.UrlPathDecode(argument);
			break;
		case Arguments.UrlToNavigateOnClose:
			_urlToNavigateOnClose = HttpEncodingUtility.UrlPathDecode(argument);
			break;
		case Arguments.SaveLocation:
			_saveLocation = HttpEncodingUtility.UrlPathDecode(argument);
			break;
		case Arguments.WebUrl:
		{
			string text = HttpEncodingUtility.UrlPathDecode(argument);
			_webLocation = SPHttpUtility.UrlPathDecode(text, false);
			break;
		}
		case Arguments.IsNew:
			_isNew = argument == "1";
			break;
		case Arguments.IsFormServerHosted:
			_isFormServerHosted = argument == "1";
			break;
		case Arguments.DocumentClosed:
			_documentClosed = argument == "1";
			break;
		case Arguments.IsV4UI:
			_isV4UI = argument == "1";
			break;
		case Arguments.PostbackReason:
		{
			if (!int.TryParse(argument, out var result4))
			{
				return false;
			}
			_postbackReason = (PostbackReason)result4;
			break;
		}
		case Arguments.PostbackType:
		{
			if (!int.TryParse(argument, out var result3))
			{
				return false;
			}
			_postbackType = (PostbackType)result3;
			break;
		}
		case Arguments.TimeOfCreation:
		{
			if (!long.TryParse(argument, out var result2))
			{
				return false;
			}
			_timeOfCreation = new DateTime(result2, DateTimeKind.Utc);
			break;
		}
		case Arguments.SessionState:
			_sessionState = argument;
			break;
		case Arguments.OnAfterSubmit:
		{
			if (!int.TryParse(argument, out var result))
			{
				return false;
			}
			_onAfterSubmit = (OnAfterSubmit)result;
			break;
		}
		case Arguments.WebCultureLcid:
			if (!TryParseLcidArgument(argument, out _webCurrentCulture))
			{
				return false;
			}
			break;
		case Arguments.WebUiCultureLcid:
			if (!TryParseLcidArgument(argument, out _webCurrentUICulture))
			{
				return false;
			}
			break;
		case Arguments.OptimizedForFirstRequest:
			_optimizedForFirstRequest = argument == "1";
			break;
		case Arguments.TimeZoneId:
			if (!ushort.TryParse(argument, out _timeZoneId))
			{
				return false;
			}
			break;
		case Arguments.Canary:
			_unverifiedCanaryValue = argument;
			break;
		case Arguments.FormID:
			_formID = HttpEncodingUtility.UrlPathDecode(argument);
			break;
		}
		return true;
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		document.HostInformation.SaveLocation = SaveLocation;
	}

	private static bool TryParseLcidArgument(string argument, out CultureInfo parsedCulture)
	{
		parsedCulture = null;
		if (!int.TryParse(argument, out var result))
		{
			return false;
		}
		try
		{
			parsedCulture = new CultureInfo(result);
		}
		catch (ArgumentException)
		{
			return false;
		}
		return true;
	}

	internal static EventLogStart ParseStartEventLogEntry(string eventLogText)
	{
		EventLogStart result = null;
		string text = 1.ToString(CultureInfo.InvariantCulture);
		if (eventLogText != null && eventLogText.Length > text.Length + 1)
		{
			eventLogText += ' ';
			int num = eventLogText.IndexOf(' ', text.Length + 1);
			if (num > 0)
			{
				EventLog eventLog = new EventLog();
				eventLog.LoadFromString(eventLogText.Substring(0, num + 1));
				result = eventLog.StartEntry;
			}
		}
		return result;
	}
}
