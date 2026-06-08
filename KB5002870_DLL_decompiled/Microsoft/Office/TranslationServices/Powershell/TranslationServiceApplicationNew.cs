using System;
using System.Management.Automation;
using System.Net;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.TranslationServices.Powershell;

[Cmdlet(/*Could not decode attribute arguments.*/)]
internal sealed class TranslationServiceApplicationNew : SPNewCmdletBase<TranslationServiceApplication>, IFormattable
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, Position = 0)]
	public string Name { get; set; }

	[Parameter(Mandatory = false)]
	public string DatabaseName { get; set; }

	[Parameter(Mandatory = false)]
	public string DatabaseServer { get; set; }

	[Parameter(Mandatory = false)]
	public PSCredential DatabaseCredential { get; set; }

	[Parameter(Mandatory = false)]
	public string FailoverDatabaseServer { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SPIisWebServiceApplicationPoolPipeBind ApplicationPool { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter PartitionMode { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter Default { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter DeferUpgradeActions { get; set; }

	protected override void InternalValidate()
	{
		Log.TraceTag(1832481910u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Finding the {1}", this, "Service");
		TranslationService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<TranslationService>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new InvalidOperationException(ResourceHelper.FormatString(LocStringId.ServiceNotFound_Farm, SPFarm.Local)), (ErrorCategory)21, (object)this);
		}
		Log.TraceTag(1832481911u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Checking if {1} with name '{2}' already exists", this, "App", Name);
		TranslationServiceApplication value2 = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications).GetValue<TranslationServiceApplication>(Name);
		if ((SPPersistedObject)(object)value2 != (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(ResourceHelper.FormatString(LocStringId.ServiceAppAlreadyExists_Name, Name)), (ErrorCategory)20, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		Log.TraceTag(1832481912u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}:  Checking if the ApplicationPoolPipeBind gives a non-null ApplicationPool", this);
		if ((SPPersistedObject)(object)ApplicationPool.Read() == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(ResourceHelper.GetString(LocStringId.NullApplicationPoolError)), (ErrorCategory)13, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override TranslationServiceApplication CreateDataObject()
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		if (!((Cmdlet)this).ShouldProcess(Name))
		{
			return null;
		}
		Log.TraceTag(1832481913u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Beginning to create the {1}", this, "App");
		TranslationServiceApplication translationServiceApplication = null;
		TranslationServiceApplicationProxy translationServiceApplicationProxy = null;
		try
		{
			TranslationService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<TranslationService>();
			string databaseUsername = null;
			string databasePassword = null;
			if (DatabaseCredential != null)
			{
				NetworkCredential networkCredential = DatabaseCredential.GetNetworkCredential();
				databaseUsername = networkCredential.UserName;
				databasePassword = networkCredential.Password;
			}
			Log.TraceTag(1832481914u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Creating the database params", this);
			SPDatabaseParameters dbParams = Microsoft.Office.ConversionServices.Service.QueueDatabase.CreateDatabaseParams(Name, DatabaseName, DatabaseServer, databaseUsername, databasePassword);
			Log.TraceTag(1832482096u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Creating the {1}", this, "App");
			string name = Name;
			SPIisWebServiceApplicationPool appPool = ApplicationPool.Read();
			SwitchParameter deferUpgradeActions = DeferUpgradeActions;
			translationServiceApplication = ConversionServiceApplication.Create(name, value, dbParams, appPool, ((SwitchParameter)(ref deferUpgradeActions)).ToBool());
			if (FailoverDatabaseServer != null)
			{
				((SPDatabase)translationServiceApplication.Database).AddFailoverServiceInstance(FailoverDatabaseServer);
				((SPPersistedObject)translationServiceApplication.Database).Update();
			}
			SwitchParameter partitionMode = PartitionMode;
			if (((SwitchParameter)(ref partitionMode)).IsPresent)
			{
				SwitchParameter partitionMode2 = PartitionMode;
				if (((SwitchParameter)(ref partitionMode2)).ToBool())
				{
					translationServiceApplication.SetPartitionOptions(SPPartitionOptions.UniquePartitionPerSubscription);
				}
			}
			Log.TraceTag(1832482097u, Log.Category.PowerShell, Log.Level.Info, "{0:T}: Updating {1:T} in config db", this, translationServiceApplication);
			((SPPersistedObject)translationServiceApplication).Update(true);
			Log.TraceTag(1832482098u, Log.Category.PowerShell, Log.Level.Info, "{0:T}: Provisioning {1:T}", this, translationServiceApplication);
			((SPPersistedObject)translationServiceApplication).Provision();
			TranslationServiceProxy value2 = ((SPPersistedObjectCollection<SPServiceProxy>)(object)SPFarm.Local.ServiceProxies).GetValue<TranslationServiceProxy>();
			Log.TraceTag(1832482099u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Creating the {1}", this, "Proxy");
			translationServiceApplicationProxy = ConversionServiceApplicationProxy.Create(Name, value2, ((SPIisWebServiceApplication)translationServiceApplication).Uri);
			Log.TraceTag(5895965u, Log.Category.PowerShell, Log.Level.Info, "TSSCOM: Service app proxy from the farm {0}", ((SPPersistedObject)(object)translationServiceApplicationProxy == (SPPersistedObject)null) ? "is null." : "is not null.");
			if ((SPPersistedObject)(object)translationServiceApplicationProxy != (SPPersistedObject)null)
			{
				Log.TraceTag(5895966u, Log.Category.PowerShell, Log.Level.Info, "TSSCOM: Service app proxy name is {0}, uri is {1}.", ((SPPersistedObject)translationServiceApplicationProxy).Name, ((SPIisWebServiceApplicationProxy)translationServiceApplicationProxy).ServiceEndpointUri);
			}
			SwitchParameter partitionMode3 = PartitionMode;
			if (((SwitchParameter)(ref partitionMode3)).IsPresent)
			{
				SwitchParameter partitionMode4 = PartitionMode;
				if (((SwitchParameter)(ref partitionMode4)).ToBool())
				{
					translationServiceApplicationProxy.SetPartitionOptions(SPPartitionOptions.UniquePartitionPerSubscription);
				}
			}
			Log.TraceTag(1832482100u, Log.Category.PowerShell, Log.Level.Info, "{0:T}: Updating the {1:T} in config db", this, translationServiceApplicationProxy);
			((SPPersistedObject)translationServiceApplicationProxy).Update(true);
			Log.TraceTag(1832482101u, Log.Category.PowerShell, Log.Level.Info, "{0:T}: Provisioning {1:T}", this, translationServiceApplicationProxy);
			((SPPersistedObject)translationServiceApplicationProxy).Provision();
			SwitchParameter val = Default;
			if (((SwitchParameter)(ref val)).IsPresent)
			{
				SwitchParameter val2 = Default;
				if (((SwitchParameter)(ref val2)).ToBool())
				{
					Log.TraceTag(1832482102u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Getting the default proxy group", this);
					SPServiceApplicationProxyGroup val3 = SPServiceApplicationProxyGroup.Default;
					Log.TraceTag(1832482103u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Adding {1:T} to the default proxy group", this, translationServiceApplicationProxy);
					val3.Add((SPServiceApplicationProxy)(object)translationServiceApplicationProxy);
					((SPPersistedObject)val3).Update(true);
				}
			}
		}
		catch (Exception ex)
		{
			Log.TraceTag(2143122u, Log.Category.PowerShell, Log.Level.Error, "{0:T}: Error creating/provisioning service app: {1}", this, ex);
			try
			{
				if ((SPPersistedObject)(object)translationServiceApplication != (SPPersistedObject)null)
				{
					QueueDatabase database = translationServiceApplication.Database;
					QueueJob queueJob = translationServiceApplication.QueueJob;
					((SPPersistedObject)translationServiceApplication).Delete();
					if ((SPPersistedObject)(object)database != (SPPersistedObject)null)
					{
						((SPPersistedObject)database).Delete();
					}
					if ((SPPersistedObject)(object)queueJob != (SPPersistedObject)null)
					{
						((SPPersistedObject)queueJob).Delete();
					}
				}
				if ((SPPersistedObject)(object)translationServiceApplicationProxy != (SPPersistedObject)null)
				{
					((SPPersistedObject)translationServiceApplicationProxy).Delete();
				}
			}
			catch (Exception ex2)
			{
				Log.TraceTag(2209951u, Log.Category.PowerShell, Log.Level.Error, "Error cleaning up after failed service provisioning: {0}", ex2);
			}
			throw;
		}
		Log.TraceTag(1832482105u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Finished creating {1:T}", this, translationServiceApplication);
		return translationServiceApplication;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return this.ToFixedTraceString(format, "New Cmdlet", formatProvider);
	}
}
