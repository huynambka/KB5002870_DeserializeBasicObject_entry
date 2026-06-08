using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPUsageEntry
{
	private Guid _FarmId;

	private string _User;

	private Guid _SiteSubscriptionId;

	private DateTime _TimestampUtc;

	private Guid _CorrelationId;

	private string _MachineName;

	private string parentInstanceName = string.Empty;

	public static int CommonColumnCount => 5;

	public static string ComputerName { get; set; }

	public virtual Guid FarmId
	{
		get
		{
			return _FarmId;
		}
		set
		{
			_FarmId = value;
		}
	}

	public virtual string User
	{
		get
		{
			return _User;
		}
		set
		{
			_User = value;
		}
	}

	public virtual Guid SiteSubscriptionId
	{
		get
		{
			return _SiteSubscriptionId;
		}
		set
		{
			_SiteSubscriptionId = value;
		}
	}

	public virtual DateTime Timestamp
	{
		get
		{
			return TimestampUtc.ToLocalTime();
		}
		set
		{
			TimestampUtc = value.ToUniversalTime();
		}
	}

	public virtual DateTime TimestampUtc
	{
		get
		{
			return _TimestampUtc;
		}
		set
		{
			_TimestampUtc = value;
		}
	}

	public abstract Type ParentType { get; }

	public virtual Guid ParentTypeGuid
	{
		get
		{
			if (!(ParentType == null))
			{
				return ParentType.GUID;
			}
			return Guid.Empty;
		}
	}

	public virtual Guid CorrelationId
	{
		get
		{
			return _CorrelationId;
		}
		set
		{
			_CorrelationId = value;
		}
	}

	public virtual string MachineName
	{
		get
		{
			return _MachineName;
		}
		set
		{
			_MachineName = value;
		}
	}

	internal bool PersistEmptyCorrelationId { get; set; }

	internal bool PersistEmptySiteSubscriptionId { get; set; }

	public virtual string ParentInstanceName
	{
		get
		{
			return parentInstanceName;
		}
		set
		{
			parentInstanceName = value;
		}
	}

	public SPUsageEntry()
	{
	}

	protected internal SPUsageEntry(SPKeyValuePairSerializationInfo info)
	{
		if (info != null)
		{
			info.TryGetValue<Guid>("FarmId", out _FarmId);
			info.TryGetValue<string>("UserLogin", out _User);
			info.TryGetValue<Guid>("SiteSubscriptionId", out _SiteSubscriptionId);
			info.TryGetValue<DateTime>("LogTime", out _TimestampUtc);
			info.TryGetValue<Guid>("CorrelationId", out _CorrelationId);
			info.TryGetValue<string>("MachineName", out _MachineName);
		}
	}

	public SPUsageEntry(object[] data)
	{
		if (data == null)
		{
			ULS.SendTraceTag(2229218u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "SPUsageEntry: input argument object[] data == NULL");
			return;
		}
		_FarmId = (Guid)data[0];
		_User = (string)data[1];
		_SiteSubscriptionId = (Guid)data[2];
		_TimestampUtc = (DateTime)data[3];
		_CorrelationId = (Guid)data[4];
		if (string.IsNullOrEmpty(ComputerName))
		{
			ComputerName = Environment.MachineName;
		}
		_MachineName = ComputerName;
	}

	protected void GetBaseObjectData(SPKeyValuePairSerializationInfo info)
	{
		if (info != null)
		{
			info.AddValue("FarmId", _FarmId);
			info.AddValue("UserLogin", _User);
			info.AddValue("SiteSubscriptionId", _SiteSubscriptionId);
			info.AddValue("LogTime", _TimestampUtc);
			info.AddValue("CorrelationId", _CorrelationId);
			info.AddValue("MachineName", _MachineName);
		}
	}
}
