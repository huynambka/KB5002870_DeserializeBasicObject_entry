using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal class DataAdapterException : InfoPathLocalizedException
{
	private DataAdapterExceptionType _type;

	private DataAdapterExceptionCause _cause;

	private string _adapterName;

	private DataAdapterKind _kind;

	private string _stringUri;

	private string _udcLocation;

	private string _submitMessage;

	private bool _writeToSystemEventLog = true;

	internal DataAdapterExceptionType Type
	{
		get
		{
			return _type;
		}
		set
		{
			_type = value;
		}
	}

	internal bool WriteToSystemEventLog
	{
		get
		{
			return _writeToSystemEventLog;
		}
		set
		{
			_writeToSystemEventLog = value;
		}
	}

	internal DataAdapterExceptionCause Cause
	{
		get
		{
			return _cause;
		}
		set
		{
			_cause = value;
		}
	}

	internal virtual string AdapterName => _adapterName;

	internal virtual DataAdapterKind Kind => _kind;

	internal string StringUri
	{
		get
		{
			return _stringUri;
		}
		set
		{
			_stringUri = value;
		}
	}

	internal virtual string UdcLocation => _udcLocation;

	internal MonitoringEvent MonitoringEvent { get; set; }

	internal bool UseMonitorEvent { get; set; }

	public override string UserMessage
	{
		get
		{
			string text = null;
			text = ((Kind == DataAdapterKind.Query) ? InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterWebServiceGenericQuery) : ((Kind != DataAdapterKind.Submit) ? InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterWebServiceGenericError) : InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterWebServiceGenericSubmit)));
			switch (_type)
			{
			case DataAdapterExceptionType.UseSubmitErrorMessage:
				text = _submitMessage;
				if (string.IsNullOrEmpty(text.Trim()))
				{
					text = Message;
				}
				break;
			case DataAdapterExceptionType.UserReadable:
				text = Message;
				break;
			}
			return text;
		}
	}

	internal DataAdapterException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	internal DataAdapterException(IDataAdapterInformation adapter, DataAdapterExceptionType type, Exception innerException, InfoPathResourceManager.Ids messageId)
		: base(messageId, innerException)
	{
		if (innerException != null)
		{
			base.DetailedMessage = innerException.Message;
		}
		OverideBaseExceptionProperties();
		_type = type;
		SetFromAdapter(adapter);
		SetLogIdOnException(this, adapter.Kind);
	}

	private void SetFromAdapter(IDataAdapterInformation adapter)
	{
		if (adapter == null)
		{
			return;
		}
		_adapterName = adapter.Name;
		_kind = adapter.Kind;
		if (adapter.IsDcl)
		{
			try
			{
				_udcLocation = adapter.UdcLocation;
			}
			catch (Exception ex)
			{
				if (UserMessages.IsFatalException(ex))
				{
					throw;
				}
				ULS.SendExceptionTag(1831952740u, ULSCat.msoulscat_formservices_runtime_dataconnections, ex, "Exception retriving UDC url for adapter: {0}, form:{1}", adapter.Name, adapter.DisplayValue);
				_udcLocation = string.Empty;
			}
		}
		_submitMessage = adapter.SubmitErrorMessage;
	}

	internal DataAdapterException(IDataAdapterInformation adapter, DataAdapterExceptionType type, Exception innerException, string message)
		: base(message, innerException)
	{
		if (innerException != null)
		{
			base.DetailedMessage = innerException.Message;
		}
		OverideBaseExceptionProperties();
		_type = type;
		SetFromAdapter(adapter);
		SetLogIdOnException(this, adapter.Kind);
	}

	internal DataAdapterException(IDataAdapterInformation adapter, DataAdapterExceptionType type, Exception innerException, InfoPathResourceManager.Ids messageId, string parameter1)
		: this(adapter, type, innerException, string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(messageId, InfoPathResourceManager.Conversion.ConvertToManaged), new object[1] { parameter1 }))
	{
	}

	internal DataAdapterException(IDataAdapterInformation adapter, DataAdapterExceptionType type, Exception innerException, InfoPathResourceManager.Ids messageId, string parameter1, string parameter2)
		: this(adapter, type, innerException, string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(messageId, InfoPathResourceManager.Conversion.ConvertToManaged), new object[2] { parameter1, parameter2 }))
	{
	}

	internal DataAdapterException(IDataAdapterInformation adapter, DataAdapterExceptionType type, Exception innerException, InfoPathResourceManager.Ids messageId, string parameter1, string parameter2, string parameter3)
		: this(adapter, type, innerException, string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(messageId, InfoPathResourceManager.Conversion.ConvertToManaged), new object[3] { parameter1, parameter2, parameter3 }))
	{
	}

	internal DataAdapterException(IDataAdapterInformation adapter, DataAdapterExceptionType type, Exception innerException, InfoPathResourceManager.Ids messageId, ULSEvent ulsEvent)
		: base(messageId, innerException, ulsEvent, false)
	{
		if (innerException != null)
		{
			base.DetailedMessage = innerException.Message;
		}
		OverideBaseExceptionProperties();
		_type = type;
		SetFromAdapter(adapter);
	}

	internal DataAdapterException(IDataAdapterInformation adapter, DataAdapterExceptionType type, Exception innerException, string message, ULSEvent ulsEvent)
		: base(message, innerException, ulsEvent, saveSession: false)
	{
		if (innerException != null)
		{
			base.DetailedMessage = innerException.ToString();
		}
		OverideBaseExceptionProperties();
		_type = type;
		SetFromAdapter(adapter);
	}

	internal DataAdapterException(IDataAdapterInformation adapter, DataAdapterExceptionType type, Exception innerException, InfoPathResourceManager.Ids messageId1, InfoPathResourceManager.Ids messageId2)
		: this(adapter, type, innerException, InfoPathResourceManager.GetString(messageId1) + "\n" + InfoPathResourceManager.GetString(messageId2))
	{
	}

	internal DataAdapterException(IDataAdapterInformation adapter, DataAdapterExceptionType type, Exception innerException, InfoPathResourceManager.Ids messageId1, string parameter1, string messageString, InfoPathResourceManager.Ids messageId2)
		: this(adapter, type, innerException, string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(messageId1, InfoPathResourceManager.Conversion.ConvertToManaged), new object[1] { parameter1 }) + messageString + InfoPathResourceManager.GetString(messageId2))
	{
	}

	internal DataAdapterException(IDataAdapterInformation adapter, DataAdapterExceptionType type, Exception innerException, InfoPathResourceManager.Ids messageId, string[] parameters)
		: this(adapter, type, innerException, string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(messageId, InfoPathResourceManager.Conversion.ConvertToManaged), parameters))
	{
	}

	private static void SetLogIdOnException(DataAdapterException dataAdapterException, DataAdapterKind kind)
	{
		if (kind == DataAdapterKind.Query)
		{
			dataAdapterException.SetLogIdFromUlsEvent(ULSEvent.eventIpfsDataAdapterQueryFailure);
		}
		else
		{
			dataAdapterException.SetLogIdFromUlsEvent(ULSEvent.eventIpfsDataAdapterSubmitFailure);
		}
	}

	private void OverideBaseExceptionProperties()
	{
		base.BypassWatson = true;
		base.OverrideTopLevelMessage = true;
	}
}
