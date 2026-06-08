using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Local;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Word.Server.Service;

[Guid("45D32CBC-1B8E-41B1-9A3B-FD709324A615")]
[ServiceBehavior(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/service")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[WordServiceApplicationBackup]
public sealed class WordServiceApplication : ConversionServiceApplication
{
	[Persisted]
	private QueueDatabase m_database;

	[Persisted]
	private WordServiceFormats m_enabledFormats;

	[Persisted]
	private bool m_disableEmbeddedFonts;

	[Persisted]
	private bool m_disableBinaryFileScan;

	[Persisted]
	private bool m_useFontEmbeddingSettingsForFixedFormats;

	[Persisted]
	private bool m_disableSandbox;

	public override QueueDatabase Database
	{
		get
		{
			return m_database;
		}
		internal set
		{
			m_database = value;
		}
	}

	public WordServiceFormats WordServiceFormats
	{
		get
		{
			return m_enabledFormats;
		}
		internal set
		{
			m_enabledFormats = value;
		}
	}

	public new int ConversionsPerInstance
	{
		get
		{
			return base.ConversionsPerInstance;
		}
		set
		{
			base.ConversionsPerInstance = value;
		}
	}

	public new TimeSpan ConversionTimeout
	{
		get
		{
			return base.ConversionTimeout;
		}
		set
		{
			base.ConversionTimeout = value;
		}
	}

	public new TimeSpan TimerJobFrequency => base.TimerJobFrequency;

	public new TimeSpan KeepAliveTimeout
	{
		get
		{
			return base.KeepAliveTimeout;
		}
		set
		{
			base.KeepAliveTimeout = value;
		}
	}

	public new TimeSpan MaximumConversionTime
	{
		get
		{
			return base.MaximumConversionTime;
		}
		set
		{
			base.MaximumConversionTime = value;
		}
	}

	public new int MaximumSyncConversionRequests
	{
		get
		{
			return base.MaximumSyncConversionRequests;
		}
		set
		{
			base.MaximumSyncConversionRequests = value;
		}
	}

	public new int MaximumConversionAttempts
	{
		get
		{
			return base.MaximumConversionAttempts;
		}
		set
		{
			base.MaximumConversionAttempts = value;
		}
	}

	public bool DisableEmbeddedFonts
	{
		get
		{
			return m_disableEmbeddedFonts;
		}
		set
		{
			m_disableEmbeddedFonts = value;
		}
	}

	public bool DisableBinaryFileScan
	{
		get
		{
			return m_disableBinaryFileScan;
		}
		set
		{
			m_disableBinaryFileScan = value;
		}
	}

	public new int MaximumMemoryUsage
	{
		get
		{
			return base.MaximumMemoryUsage;
		}
		set
		{
			base.MaximumMemoryUsage = value;
		}
	}

	public new int RecycleProcessThreshold
	{
		get
		{
			return base.RecycleProcessThreshold;
		}
		set
		{
			base.RecycleProcessThreshold = value;
		}
	}

	public new int TotalActiveProcesses
	{
		get
		{
			return base.TotalActiveProcesses;
		}
		set
		{
			base.TotalActiveProcesses = value;
		}
	}

	public new int GoldenRatio
	{
		get
		{
			return base.GoldenRatio;
		}
		set
		{
			base.GoldenRatio = value;
		}
	}

	public new TimeSpan BatchWorkerTimeout
	{
		get
		{
			return base.BatchWorkerTimeout;
		}
		set
		{
			base.BatchWorkerTimeout = value;
		}
	}

	public new int JobExpirationDays
	{
		get
		{
			return base.JobExpirationDays;
		}
		set
		{
			base.JobExpirationDays = value;
		}
	}

	public bool UseFontEmbeddingSettingsForFixedFormats
	{
		get
		{
			return m_useFontEmbeddingSettingsForFixedFormats;
		}
		set
		{
			m_useFontEmbeddingSettingsForFixedFormats = value;
		}
	}

	public bool DisableSandbox
	{
		get
		{
			return m_disableSandbox;
		}
		set
		{
			m_disableSandbox = value;
		}
	}

	public override string TypeName => ResourceHelper.GetString(LocStringId.ServiceAppTypeName);

	public override Guid ApplicationClassId => new Guid("A6F8A2FD-E074-4D54-A5AB-70CD9791B22D");

	public override Version ApplicationVersion => new Version("1.0.0.0");

	public override SPAdministrationLink ManageLink => Helper.GetManageLink(((SPPersistedObject)this).Id);

	public override SPAdministrationLink PropertiesLink => Helper.GetPropertiesLink(((SPPersistedObject)this).Id);

	public override bool Shared
	{
		get
		{
			return false;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public WordServiceApplication()
	{
	}

	internal WordServiceApplication(string name, WordService service, QueueDatabase database, QueueJob queueJob, SPIisWebServiceApplicationPool appPool)
		: base(name, (SPIisWebService)(object)service, queueJob, appPool)
	{
		m_database = database;
		m_enabledFormats = new WordServiceFormats();
		m_disableEmbeddedFonts = false;
		m_disableBinaryFileScan = false;
	}

	public override void Provision()
	{
		ThrowIfNotValid(checkOnline: false);
		Log.TraceTag(1832024175u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Begin provisioning", this);
		base.Provision();
		((WordService)(object)((SPServiceApplication)this).Service).RegisterHealthRules();
		Log.TraceTag(1832024176u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: End pnprovisioning ", this);
	}

	public override void Unprovision(bool deleteData)
	{
		ThrowIfNotValid(checkOnline: false);
		Log.TraceTag(1832024177u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Begin unprovisioning", this);
		base.Unprovision(deleteData);
		((WordService)(object)((SPServiceApplication)this).Service).UnregisterHealthRules();
		Log.TraceTag(1832024178u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: End unprovisioning", this);
	}

	public override void Delete()
	{
		ThrowIfNotValid(checkOnline: false);
		WordServiceApplicationProxy wordServiceApplicationProxy = FindProxy(throwIfNotFound: false);
		if ((SPPersistedObject)(object)wordServiceApplicationProxy != (SPPersistedObject)null)
		{
			Log.TraceTag(1832024179u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Deleting the {1} ", this, "Proxy");
			((SPPersistedObject)wordServiceApplicationProxy).Delete();
		}
		base.Delete();
	}

	internal WordServiceApplicationProxy FindProxy(bool throwIfNotFound)
	{
		ThrowIfNotValid(checkOnline: false);
		Log.TraceTag(1832024180u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Finding the {1}", this, "Proxy");
		WordServiceProxy wordServiceProxy = WordServiceProxy.FindServiceProxy(((SPPersistedObject)this).Farm, throwIfNotFound);
		if ((SPPersistedObject)(object)wordServiceProxy == (SPPersistedObject)null)
		{
			return null;
		}
		return wordServiceProxy.FindProxy(((SPPersistedObject)this).Name, throwIfNotFound);
	}

	internal override void AddWorkerSettings(LocalConversionItem convertRequest)
	{
		convertRequest.AddWorkerSetting("wordEnabledFormats", WordServiceFormats.ToExtensions());
		convertRequest.AddWorkerSetting("wordBlockFilesBeforeVersion", 0);
		convertRequest.AddWorkerSetting("wordDisableEmbeddedFonts", DisableEmbeddedFonts);
		convertRequest.AddWorkerSetting("Dpi", 576);
		convertRequest.AddWorkerSetting("DisableBinaryFileScan", DisableBinaryFileScan);
		convertRequest.AddWorkerSetting("wordFixedFormatUseFontEmbedSettings", UseFontEmbeddingSettingsForFixedFormats);
	}

	internal override void ReportCompletedConversion(LocalConversionItem convertRequest, Result? errorCode)
	{
		Log.SqmDataPointSafely1(SQM.AddTo1WideStream, SQMDP.DATAID_WORDSERVICESRETURNCODES, (uint)(errorCode ?? Result.NotFailed));
	}
}
