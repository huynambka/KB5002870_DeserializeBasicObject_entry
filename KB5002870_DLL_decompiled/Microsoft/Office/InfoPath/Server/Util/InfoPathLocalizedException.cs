using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Util;

[Serializable]
internal class InfoPathLocalizedException : InfoPathException
{
	private string _detailedMessage;

	private bool _overrideTopLevelMessage;

	private string _safeUserMessage;

	private ULSCat _ulsCat;

	internal string SafeUserMessage
	{
		get
		{
			if (!string.IsNullOrEmpty(_safeUserMessage))
			{
				return _safeUserMessage;
			}
			if (!string.IsNullOrEmpty(DetailedMessage))
			{
				ULS.SendTraceTag(1831957616u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "The safe message was empty using the generic message");
				return DetailedMessage;
			}
			return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.GenericSafeErrorMessage);
		}
		set
		{
			_safeUserMessage = value;
		}
	}

	public override string UserMessage => Message;

	public string DetailedMessage
	{
		get
		{
			if (_detailedMessage != null)
			{
				return _detailedMessage;
			}
			if (base.InnerException != null)
			{
				return base.InnerException.Message;
			}
			return null;
		}
		set
		{
			_detailedMessage = value;
		}
	}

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

	public bool OverrideTopLevelMessage
	{
		get
		{
			return _overrideTopLevelMessage;
		}
		set
		{
			_overrideTopLevelMessage = value;
		}
	}

	public InfoPathLocalizedException(string errorMessage)
		: base(errorMessage)
	{
		base.BypassWatson = true;
	}

	public InfoPathLocalizedException(string errorMessage, Exception innerException)
		: base(errorMessage, innerException)
	{
		base.BypassWatson = true;
	}

	public InfoPathLocalizedException(string errorMessage, Exception innerException, string logId, bool saveSession)
		: base(errorMessage, innerException, logId, saveSession)
	{
		base.BypassWatson = true;
	}

	public InfoPathLocalizedException(string errorMessage, string detailedMessage)
		: base(errorMessage)
	{
		base.BypassWatson = true;
		_detailedMessage = detailedMessage;
		LogDetailedMessage();
	}

	public InfoPathLocalizedException(string errorMessage, string detailedMessage, string logId, bool saveSession)
		: base(errorMessage, logId, saveSession)
	{
		base.BypassWatson = true;
		_detailedMessage = detailedMessage;
		LogDetailedMessage();
	}

	public InfoPathLocalizedException(InfoPathResourceManager.Ids id, params string[] args)
		: base((args.Length == 0) ? InfoPathResourceManager.GetString(id, InfoPathResourceManager.Conversion.None, InfoPathResourceManager.UICulture.AllowSiteFallback) : string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(id, InfoPathResourceManager.Conversion.None, InfoPathResourceManager.UICulture.AllowSiteFallback), args))
	{
		base.BypassWatson = true;
	}

	public InfoPathLocalizedException(InfoPathResourceManager.Ids id, Exception innerException, params string[] args)
		: base((args.Length == 0) ? InfoPathResourceManager.GetString(id, InfoPathResourceManager.Conversion.None, InfoPathResourceManager.UICulture.AllowSiteFallback) : string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(id, InfoPathResourceManager.Conversion.None, InfoPathResourceManager.UICulture.AllowSiteFallback), args), innerException)
	{
		base.BypassWatson = true;
	}

	public InfoPathLocalizedException(InfoPathResourceManager.Ids id, Exception innerException, string logId, bool saveSession, params string[] args)
		: this(id, innerException, args)
	{
		base.BypassWatson = true;
		base.LogId = logId;
		base.SaveUserSession = saveSession;
	}

	internal InfoPathLocalizedException(InfoPathResourceManager.Ids id, Exception innerException, ULSEvent eventId, bool saveSession, params string[] args)
		: this(id, innerException, args)
	{
		base.BypassWatson = true;
		SetLogIdFromUlsEvent(eventId);
		base.SaveUserSession = saveSession;
	}

	internal InfoPathLocalizedException(string message, Exception innerException, ULSEvent eventId, bool saveSession)
		: this(message, innerException)
	{
		base.BypassWatson = true;
		SetLogIdFromUlsEvent(eventId);
		base.SaveUserSession = saveSession;
	}

	protected InfoPathLocalizedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		base.BypassWatson = true;
		if (info != null)
		{
			_detailedMessage = info.GetString("_detailedMessage");
			_overrideTopLevelMessage = info.GetBoolean("_overrideTopLevelMessage");
		}
	}

	private void LogDetailedMessage()
	{
		ULS.SendTraceTag(3249679u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "InfoPathLocalizedException detailed message: {0}.", _detailedMessage);
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info != null)
		{
			info.AddValue("_detailedMessage", _detailedMessage);
			info.AddValue("_overrideTopLevelMessage", _overrideTopLevelMessage);
		}
		base.GetObjectData(info, context);
	}

	public void SetLocalizedDetailedMessage(InfoPathResourceManager.Ids id, params string[] args)
	{
		if (args.Length == 0)
		{
			DetailedMessage = InfoPathResourceManager.GetString(id);
		}
		else
		{
			DetailedMessage = string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(id), args);
		}
	}

	public override string ToString()
	{
		if (DetailedMessage == null)
		{
			return base.ToString();
		}
		return base.ToString() + "\tDetails: " + DetailedMessage;
	}
}
