using System;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWcfServiceSettings : SPAutoSerializingObject
{
	[Persisted]
	private int m_ReaderQuotasMaxArrayLength;

	[Persisted]
	private int m_ReaderQuotasMaxBytesPerRead;

	[Persisted]
	private int m_ReaderQuotasMaxDepth;

	[Persisted]
	private int m_ReaderQuotasMaxNameTableCharCount;

	[Persisted]
	private int m_ReaderQuotasMaxStringContentLength;

	[Persisted]
	private int m_MaxBufferSize;

	[Persisted]
	private int m_MaxReceivedMessageSize;

	[Persisted]
	private TimeSpan m_ReceiveTimeout = TimeSpan.MinValue;

	[Persisted]
	private TimeSpan m_OpenTimeout = TimeSpan.MinValue;

	[Persisted]
	private TimeSpan m_CloseTimeout = TimeSpan.MinValue;

	[Persisted]
	private TransferMode m_TransferMode;

	[Persisted]
	private bool m_TransferModeSet;

	[Persisted]
	private WSMessageEncoding m_MessageEncoding;

	[Persisted]
	private bool m_MessageEncodingSet;

	public int ReaderQuotasMaxArrayLength
	{
		get
		{
			return m_ReaderQuotasMaxArrayLength;
		}
		set
		{
			m_ReaderQuotasMaxArrayLength = value;
		}
	}

	public int ReaderQuotasMaxBytesPerRead
	{
		get
		{
			return m_ReaderQuotasMaxBytesPerRead;
		}
		set
		{
			m_ReaderQuotasMaxBytesPerRead = value;
		}
	}

	public int ReaderQuotasMaxDepth
	{
		get
		{
			return m_ReaderQuotasMaxDepth;
		}
		set
		{
			m_ReaderQuotasMaxDepth = value;
		}
	}

	public int ReaderQuotasMaxNameTableCharCount
	{
		get
		{
			return m_ReaderQuotasMaxNameTableCharCount;
		}
		set
		{
			m_ReaderQuotasMaxNameTableCharCount = value;
		}
	}

	public int ReaderQuotasMaxStringContentLength
	{
		get
		{
			return m_ReaderQuotasMaxStringContentLength;
		}
		set
		{
			m_ReaderQuotasMaxStringContentLength = value;
		}
	}

	public int MaxReceivedMessageSize
	{
		get
		{
			return m_MaxReceivedMessageSize;
		}
		set
		{
			m_MaxReceivedMessageSize = value;
		}
	}

	public int MaxBufferSize
	{
		get
		{
			return m_MaxBufferSize;
		}
		set
		{
			m_MaxBufferSize = value;
		}
	}

	public TimeSpan ReceiveTimeout
	{
		get
		{
			return m_ReceiveTimeout;
		}
		set
		{
			m_ReceiveTimeout = value;
		}
	}

	public TimeSpan OpenTimeout
	{
		get
		{
			return m_OpenTimeout;
		}
		set
		{
			m_OpenTimeout = value;
		}
	}

	public TimeSpan CloseTimeout
	{
		get
		{
			return m_CloseTimeout;
		}
		set
		{
			m_CloseTimeout = value;
		}
	}

	public TransferMode? TransferMode
	{
		get
		{
			if (m_TransferModeSet)
			{
				return m_TransferMode;
			}
			return null;
		}
		set
		{
			if (!value.HasValue)
			{
				m_TransferModeSet = false;
				return;
			}
			m_TransferModeSet = true;
			m_TransferMode = value.Value;
		}
	}

	public WSMessageEncoding? MessageEncoding
	{
		get
		{
			if (m_MessageEncodingSet)
			{
				return m_MessageEncoding;
			}
			return null;
		}
		set
		{
			if (!value.HasValue)
			{
				m_MessageEncodingSet = false;
				return;
			}
			m_MessageEncodingSet = true;
			m_MessageEncoding = value.Value;
		}
	}
}
