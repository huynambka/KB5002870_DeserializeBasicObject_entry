using System;
using System.Management.Automation;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Word.Server.Service;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Word.Server.Powershell;

[Cmdlet(/*Could not decode attribute arguments.*/)]
internal sealed class ServiceAppNew : SPNewCmdletBase<WordServiceApplication>, IFormattable
{
	private string m_name;

	private string m_databaseName;

	private string m_databaseServer;

	private PSCredential m_databaseCredential;

	private SPIisWebServiceApplicationPoolPipeBind m_applicationPool;

	private SwitchParameter m_partitionMode;

	private SwitchParameter m_default;

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, Position = 0)]
	public string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = (string.IsNullOrEmpty(value) ? null : value);
		}
	}

	[Parameter(Mandatory = false)]
	public string DatabaseName
	{
		get
		{
			return m_databaseName;
		}
		set
		{
			m_databaseName = (string.IsNullOrEmpty(value) ? null : value);
		}
	}

	[Parameter(Mandatory = false)]
	public string DatabaseServer
	{
		get
		{
			return m_databaseServer;
		}
		set
		{
			m_databaseServer = (string.IsNullOrEmpty(value) ? null : value);
		}
	}

	[Parameter(Mandatory = false)]
	public PSCredential DatabaseCredential
	{
		get
		{
			return m_databaseCredential;
		}
		set
		{
			m_databaseCredential = value;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SPIisWebServiceApplicationPoolPipeBind ApplicationPool
	{
		get
		{
			return m_applicationPool;
		}
		set
		{
			m_applicationPool = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter PartitionMode
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_partitionMode;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_partitionMode = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter Default
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_default;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_default = value;
		}
	}

	protected override void InternalValidate()
	{
		Log.TraceTag(1832023924u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Finding the {1}", this, "Service");
		string errorString;
		WordService wordService = WordService.FindServiceCore(SPFarm.Local, out errorString);
		if ((SPPersistedObject)(object)wordService == (SPPersistedObject)null)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new InvalidOperationException(errorString), (ErrorCategory)21, (object)this);
		}
		Log.TraceTag(1832023925u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Checking if {1} with name '{2}' already exists", this, "App", Name);
		WordServiceApplication wordServiceApplication = wordService.FindApplication(Name, throwIfNotFound: false);
		if ((SPPersistedObject)(object)wordServiceApplication != (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(ResourceHelper.FormatString(LocStringId.ServiceAppAlreadyExists_Name, Name)), (ErrorCategory)20, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		Log.TraceTag(1832023926u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}:  Checking if the ApplicationPoolPipeBind gives a non-null ApplicationPool", this);
		if ((SPPersistedObject)(object)ApplicationPool.Read() == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(ResourceHelper.GetString(LocStringId.NullApplicationPoolError)), (ErrorCategory)13, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override WordServiceApplication CreateDataObject()
	{
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		Log.TraceTag(1832023927u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Beginning to create the {1}", this, "App");
		if (!((Cmdlet)this).ShouldProcess(Name))
		{
			Log.TraceTag(591383u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Skipped creating {1} because ShouldProcess returned false.", this, "App");
			return null;
		}
		WordServiceApplication wordServiceApplication = null;
		WordServiceApplicationProxy wordServiceApplicationProxy = null;
		try
		{
			WordService service = WordService.FindService(SPFarm.Local, throwIfNotFound: true);
			string databaseUsername = null;
			string databasePassword = null;
			if (m_databaseCredential != null)
			{
				databaseUsername = (m_databaseCredential.UserName.Contains("@") ? m_databaseCredential.UserName : m_databaseCredential.GetNetworkCredential().UserName);
				databasePassword = SPSecureString.ToString(m_databaseCredential.Password);
			}
			Log.TraceTag(1832023928u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Creating the database params", this);
			SPDatabaseParameters dbParams = Microsoft.Office.ConversionServices.Service.QueueDatabase.CreateDatabaseParams(Name, DatabaseName, DatabaseServer, databaseUsername, databasePassword);
			Log.TraceTag(1832023929u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Creating the {1}", this, "App");
			wordServiceApplication = ConversionServiceApplication.Create(Name, service, dbParams, ApplicationPool.Read());
			SwitchParameter partitionMode = PartitionMode;
			if (((SwitchParameter)(ref partitionMode)).IsPresent)
			{
				SwitchParameter partitionMode2 = PartitionMode;
				if (((SwitchParameter)(ref partitionMode2)).ToBool())
				{
					wordServiceApplication.SetPartitionOptions(SPPartitionOptions.UniquePartitionPerSubscription);
				}
			}
			Log.TraceTag(1832023930u, Log.Category.PowerShell, Log.Level.Info, "{0:T}: Updating {1:T} in config db", this, wordServiceApplication);
			((SPPersistedObject)wordServiceApplication).Update(true);
			Log.TraceTag(1832024112u, Log.Category.PowerShell, Log.Level.Info, "{0:T}: Provisioning {1:T}", this, wordServiceApplication);
			((SPPersistedObject)wordServiceApplication).Provision();
			WordServiceProxy serviceProxy = WordServiceProxy.FindServiceProxy(SPFarm.Local, throwIfNotFound: true);
			Log.TraceTag(1832024113u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Creating the {1}", this, "Proxy");
			wordServiceApplicationProxy = ConversionServiceApplicationProxy.Create(Name, serviceProxy, ((SPIisWebServiceApplication)wordServiceApplication).Uri);
			SwitchParameter partitionMode3 = PartitionMode;
			if (((SwitchParameter)(ref partitionMode3)).IsPresent)
			{
				SwitchParameter partitionMode4 = PartitionMode;
				if (((SwitchParameter)(ref partitionMode4)).ToBool())
				{
					wordServiceApplicationProxy.SetPartitionOptions(SPPartitionOptions.UniquePartitionPerSubscription);
				}
			}
			Log.TraceTag(1832024114u, Log.Category.PowerShell, Log.Level.Info, "{0:T}: Updating the {1:T} in config db", this, wordServiceApplicationProxy);
			((SPPersistedObject)wordServiceApplicationProxy).Update(true);
			Log.TraceTag(1832024115u, Log.Category.PowerShell, Log.Level.Info, "{0:T}: Provisioning {1:T}", this, wordServiceApplicationProxy);
			((SPPersistedObject)wordServiceApplicationProxy).Provision();
			SwitchParameter val = Default;
			if (((SwitchParameter)(ref val)).IsPresent)
			{
				SwitchParameter val2 = Default;
				if (((SwitchParameter)(ref val2)).ToBool())
				{
					Log.TraceTag(1832024116u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Getting the default proxy group", this);
					SPServiceApplicationProxyGroup val3 = SPServiceApplicationProxyGroup.Default;
					Log.TraceTag(1832024117u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Adding {1:T} to the default proxy group", this, wordServiceApplicationProxy);
					val3.Add((SPServiceApplicationProxy)(object)wordServiceApplicationProxy);
					((SPPersistedObject)val3).Update(true);
				}
			}
		}
		catch (Exception exc)
		{
			Log.SendExceptionTag(1832024118u, Log.Category.PowerShell, exc, "{0:T}: Error creating/provisioning service app", this);
			if ((SPPersistedObject)(object)wordServiceApplication != (SPPersistedObject)null)
			{
				((SPPersistedObject)wordServiceApplication).Delete();
			}
			if ((SPPersistedObject)(object)wordServiceApplicationProxy != (SPPersistedObject)null)
			{
				((SPPersistedObject)wordServiceApplicationProxy).Delete();
			}
			throw;
		}
		Log.TraceTag(1832024119u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Finished creating {1:T}", this, wordServiceApplication);
		return wordServiceApplication;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return this.ToFixedTraceString(format, "New Cmdlet", formatProvider);
	}
}
