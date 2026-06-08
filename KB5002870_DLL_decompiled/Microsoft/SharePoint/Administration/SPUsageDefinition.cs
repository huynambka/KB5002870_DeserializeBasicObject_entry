using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("D4747E3A-0347-412f-B6D3-28066AF203A9")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPUsageDefinition : SPPersistedObject
{
	[Persisted]
	private bool _Enabled;

	[Persisted]
	private uint _DaysToKeepDetailedData = 30u;

	[Persisted]
	private uint _DaysToKeepData = 365u;

	[Persisted]
	private uint _DaysToKeepUsageFiles;

	[Persisted]
	private bool _ReceiversEnabled;

	[Persisted]
	private long _MaxTotalSize = 10000000000000L;

	[Persisted]
	private bool _UsageDatabaseEnabled = true;

	[Persisted]
	private bool _CILLoggingEnabled;

	[Persisted]
	private bool _SqlAzureTableAllowed;

	private SPUsageReceiverDefinitionCollection m_UsageReceiverCollection;

	private SPUsageApplication m_UsageApplication;

	internal SPUsageApplication UsageApplication
	{
		get
		{
			if (m_UsageApplication == null)
			{
				m_UsageApplication = SPUsageApplication.DefaultApplication;
			}
			return m_UsageApplication;
		}
		set
		{
			m_UsageApplication = value;
		}
	}

	public bool CILLoggingEnabled
	{
		get
		{
			return _CILLoggingEnabled;
		}
		set
		{
			_CILLoggingEnabled = value;
		}
	}

	internal bool SqlAzureTableAllowed
	{
		get
		{
			return true;
		}
		set
		{
			_SqlAzureTableAllowed = value;
		}
	}

	public virtual Type UsageEntryType => null;

	public virtual string Description => TypeName;

	public virtual bool Enabled
	{
		get
		{
			return _Enabled;
		}
		set
		{
			_Enabled = value;
		}
	}

	public virtual uint DaysToKeepDetailedData
	{
		get
		{
			return _DaysToKeepDetailedData;
		}
		set
		{
			_DaysToKeepDetailedData = value;
		}
	}

	public virtual uint DaysToKeepData
	{
		get
		{
			return _DaysToKeepData;
		}
		set
		{
			_DaysToKeepData = value;
		}
	}

	public virtual uint DaysToKeepUsageFiles
	{
		get
		{
			return _DaysToKeepUsageFiles;
		}
		set
		{
			_DaysToKeepUsageFiles = value;
		}
	}

	public virtual long MaxTotalSizeInBytes
	{
		get
		{
			return _MaxTotalSize;
		}
		set
		{
			_MaxTotalSize = value;
		}
	}

	public virtual bool EnableReceivers
	{
		get
		{
			return _ReceiversEnabled;
		}
		set
		{
			_ReceiversEnabled = value;
		}
	}

	public SPUsageReceiverDefinitionCollection Receivers
	{
		get
		{
			if (m_UsageReceiverCollection == null)
			{
				m_UsageReceiverCollection = new SPUsageReceiverDefinitionCollection(this);
			}
			return m_UsageReceiverCollection;
		}
	}

	public virtual bool Hidden => false;

	public static int TableColumnsMaxSize => 3800;

	public virtual bool UsageDatabaseEnabled
	{
		get
		{
			return _UsageDatabaseEnabled;
		}
		set
		{
			_UsageDatabaseEnabled = value;
		}
	}

	public SPUsageDefinition()
	{
	}

	protected SPUsageDefinition(SPFarm farm)
		: base("", farm)
	{
	}

	protected SPUsageDefinition(SPFarm farm, string instance)
		: base(instance, farm)
	{
	}

	protected override void Validate()
	{
		if (_DaysToKeepData < _DaysToKeepDetailedData)
		{
			ULS.SendTraceTag(943010159u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to update usage definition '{0}' because DaysToKeepData should be greater than DaysToKeepDetailedData.", GetType().Name);
			throw new InvalidOperationException(SPResource.GetString("InvalidUsageDataRetentionPolicyExceptionMessage"));
		}
		if (_DaysToKeepDetailedData < _DaysToKeepUsageFiles)
		{
			ULS.SendTraceTag(1922702u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to update usage definition '{0}' because DaysToKeepDetailedData should be greater than DaysToKeepUsageFiles.", GetType().Name);
			throw new InvalidOperationException(SPResource.GetString("InvalidUsageDataRetentionPolicyExceptionMessage"));
		}
		base.Validate();
	}

	public virtual void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
	{
	}

	public virtual void ProcessData()
	{
	}

	public virtual void TruncateData()
	{
	}

	public static T GetLocal<T>() where T : SPUsageDefinition, new()
	{
		SPFarm local = SPFarm.Local;
		if (local == null)
		{
			return null;
		}
		T val = local.GetChild<T>();
		if (val == null)
		{
			val = (T)Activator.CreateInstance(typeof(T), local);
			val.Update(ensure: true);
		}
		return val;
	}
}
