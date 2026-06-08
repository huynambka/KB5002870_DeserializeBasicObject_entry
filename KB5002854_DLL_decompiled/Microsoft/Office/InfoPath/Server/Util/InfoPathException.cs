using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Util;

[Serializable]
public class InfoPathException : Exception
{
	private string _logId;

	private bool _saveUserSession;

	private bool _bypassWatson;

	public virtual string UserMessage => InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ServerGenericError);

	public string LogId
	{
		get
		{
			return _logId;
		}
		set
		{
			_logId = value;
		}
	}

	public bool SaveUserSession
	{
		get
		{
			return _saveUserSession;
		}
		set
		{
			_saveUserSession = value;
		}
	}

	public bool BypassWatson
	{
		get
		{
			return _bypassWatson;
		}
		set
		{
			_bypassWatson = value;
		}
	}

	public InfoPathException()
	{
	}

	public InfoPathException(string errorMessage)
		: base(errorMessage)
	{
		LogException(this);
	}

	public InfoPathException(string errorMessage, Exception innerException)
		: base(errorMessage, innerException)
	{
		LogException(this);
	}

	internal InfoPathException(string message, Exception innerException, string logId, bool saveSession)
		: this(message, innerException)
	{
		_logId = logId;
		_saveUserSession = saveSession;
	}

	internal InfoPathException(string message, Exception innerException, ULSEvent eventId, bool saveSession)
		: this(message, innerException)
	{
		SetLogIdFromUlsEvent(eventId);
		_saveUserSession = saveSession;
	}

	internal InfoPathException(string message, string logId, bool saveSession)
		: this(message)
	{
		_logId = logId;
		_saveUserSession = saveSession;
	}

	protected InfoPathException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info != null)
		{
			_logId = info.GetString("_logId");
			_saveUserSession = info.GetBoolean("_saveUserSession");
			_bypassWatson = info.GetBoolean("_bypassWatson");
		}
		LogException(this);
	}

	private static void LogException(Exception e)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium))
		{
			string text = new StackTrace(fNeedFileInfo: true).ToString();
			ULS.SendTraceTag(3249677u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Outer Exception: {0}. Stack trace: {1}.", e.Message, text);
			if (e.InnerException != null)
			{
				ULS.SendTraceTag(3249678u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Inner Exception {0}. Stack trace: {1}.", e.InnerException.Message, e.InnerException.StackTrace);
			}
		}
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info != null)
		{
			info.AddValue("_logId", _logId);
			info.AddValue("_saveUserSession", _saveUserSession);
			info.AddValue("_bypassWatson", _bypassWatson);
		}
		base.GetObjectData(info, context);
	}

	internal void SetLogIdFromUlsEvent(ULSEvent ulsEventId)
	{
		_logId = ULS.GetMappedEventId(ulsEventId).ToString(CultureInfo.InstalledUICulture);
	}

	public override string ToString()
	{
		if (LogId == null)
		{
			return base.ToString();
		}
		return base.ToString() + "\tLogId: " + LogId;
	}
}
