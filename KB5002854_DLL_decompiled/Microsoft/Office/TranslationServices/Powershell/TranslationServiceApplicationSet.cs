using System;
using System.Management.Automation;
using System.Net;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.TranslationServices.Powershell;

[Cmdlet(/*Could not decode attribute arguments.*/)]
internal sealed class TranslationServiceApplicationSet : SPSetCmdletBase<TranslationServiceApplication>, IFormattable
{
	private string machineTranslationAddress;

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, Position = 0)]
	public TranslationServiceApplicationPipeBind Identity { get; set; }

	[Parameter(Mandatory = false)]
	public string DatabaseName { get; set; }

	[Parameter(Mandatory = false)]
	public PSCredential DatabaseCredential { get; set; }

	[Parameter(Mandatory = false)]
	public string DatabaseServer { get; set; }

	[Parameter(Mandatory = false)]
	public string FailoverDatabaseServer { get; set; }

	[Parameter(Mandatory = false)]
	public int? TimerJobFrequency { get; set; }

	[Parameter(Mandatory = false)]
	public int? MaximumTranslationAttempts { get; set; }

	[Parameter(Mandatory = false)]
	public int? KeepAliveTimeout { get; set; }

	[Parameter(Mandatory = false)]
	public int? MaximumTranslationTime { get; set; }

	[Parameter(Mandatory = false)]
	public int? TranslationsPerInstance { get; set; }

	[Parameter(Mandatory = false)]
	public int? MaximumSyncTranslationRequests { get; set; }

	[Parameter(Mandatory = false)]
	public int? RecycleProcessThreshold { get; set; }

	[Parameter(Mandatory = false)]
	public int? TotalActiveProcesses { get; set; }

	[Parameter(Mandatory = false)]
	public string MachineTranslationClientId { get; set; }

	[Parameter(Mandatory = false)]
	public string MachineTranslationCategory { get; set; }

	[Parameter]
	public SwitchParameter UseDefaultInternetSettings { get; set; }

	[Parameter(Mandatory = false)]
	public string WebProxyAddress { get; set; }

	[Parameter(Mandatory = false)]
	public string MachineTranslationAddress
	{
		get
		{
			return machineTranslationAddress;
		}
		set
		{
			if (Uri.TryCreate(value, UriKind.Absolute, out var result) && string.CompareOrdinal(result.Scheme, "https") != 0)
			{
				((Cmdlet)this).WriteWarning(ResourceHelper.FormatString(LocStringId.InsecureMachineTranslationAddress));
			}
			machineTranslationAddress = value;
		}
	}

	[Parameter(Mandatory = false)]
	public int? JobExpirationDays { get; set; }

	[Parameter(Mandatory = false)]
	public int? MaximumItemsPerDay { get; set; }

	[Parameter(Mandatory = false)]
	public int? MaximumItemsPerPartitionPerDay { get; set; }

	[Parameter(Mandatory = false)]
	public int? MaximumBinaryFileSize { get; set; }

	[Parameter(Mandatory = false)]
	public int? MaximumTextFileSize { get; set; }

	[Parameter(Mandatory = false)]
	public int? MaximumWordCharacterCount { get; set; }

	[Parameter(Mandatory = false)]
	public bool? DisableBinaryFileScan { get; set; }

	[Parameter(Mandatory = false, ValueFromPipeline = true)]
	public SPIisWebServiceApplicationPoolPipeBind ApplicationPool { get; set; }

	[Parameter(Mandatory = false)]
	public string[] AddEnabledFileExtensions { get; set; }

	[Parameter(Mandatory = false)]
	public string[] RemoveEnabledFileExtensions { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter ClearEnabledFileExtensions { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter EnableAllFileExtensions { get; set; }

	protected override void InternalValidate()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		Log.TraceTag(1832482145u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Reading the {1}", this, "App");
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<TranslationServiceApplication>)Identity).Read();
		}
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(ResourceHelper.GetString(LocStringId.CmdletServiceAppIdentityInvalid)), (ErrorCategory)5, (object)null);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		SwitchParameter useDefaultInternetSettings = UseDefaultInternetSettings;
		if (((SwitchParameter)(ref useDefaultInternetSettings)).IsPresent && WebProxyAddress != null)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(ResourceHelper.GetString(LocStringId.CmdletBadProxyParameters)), (ErrorCategory)5, (object)null);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		string error = null;
		Log.TraceTag(1832482146u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Validating properties for {1:T}", this, base.DataObject);
		if (!ValidateOtherProperties(out error))
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(error), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void UpdateDataObject()
	{
		for (int i = 0; i < 3; i++)
		{
			try
			{
				UpdateTranslationServiceApplication();
				break;
			}
			catch (SPUpdatedConcurrencyException)
			{
				base.DataObject = ((SPCmdletPipeBind<TranslationServiceApplication>)new TranslationServiceApplicationPipeBind(((SPPersistedObject)base.DataObject).Id)).Read();
			}
		}
	}

	private void UpdateTranslationServiceApplication()
	{
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		TranslationServiceApplication dataObject = base.DataObject;
		Log.TraceTag(1832482147u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Updating {1:T}", this, dataObject);
		dataObject.DemandAdministrationAccess();
		if (!((Cmdlet)this).ShouldProcess(((SPPersistedObject)dataObject).Name))
		{
			return;
		}
		if (TimerJobFrequency.HasValue)
		{
			dataObject.UpdateTimerJobFrequency(TimeSpan.FromMinutes(TimerJobFrequency.Value));
		}
		if (KeepAliveTimeout.HasValue)
		{
			dataObject.KeepAliveTimeout = TimeSpan.FromSeconds(KeepAliveTimeout.Value);
		}
		if (MaximumTranslationTime.HasValue)
		{
			dataObject.MaximumTranslationTime = TimeSpan.FromSeconds(MaximumTranslationTime.Value);
		}
		if (MaximumTranslationAttempts.HasValue)
		{
			dataObject.MaximumTranslationAttempts = MaximumTranslationAttempts.Value;
		}
		if (TranslationsPerInstance.HasValue)
		{
			dataObject.TranslationsPerInstance = TranslationsPerInstance.Value;
		}
		if (MaximumSyncTranslationRequests.HasValue)
		{
			dataObject.MaximumSyncTranslationRequests = MaximumSyncTranslationRequests.Value;
		}
		if (RecycleProcessThreshold.HasValue)
		{
			dataObject.RecycleProcessThreshold = RecycleProcessThreshold.Value;
		}
		if (TotalActiveProcesses.HasValue)
		{
			dataObject.TotalActiveProcesses = TotalActiveProcesses.Value;
		}
		if (DisableBinaryFileScan.HasValue)
		{
			dataObject.DisableBinaryFileScan = DisableBinaryFileScan.Value;
		}
		if (MachineTranslationClientId != null)
		{
			dataObject.MachineTranslationClientId = MachineTranslationClientId;
		}
		if (MachineTranslationCategory != null)
		{
			dataObject.MachineTranslationCategory = ((MachineTranslationCategory.Length == 0) ? null : MachineTranslationCategory);
		}
		SwitchParameter useDefaultInternetSettings = UseDefaultInternetSettings;
		if (((SwitchParameter)(ref useDefaultInternetSettings)).IsPresent)
		{
			dataObject.MachineTranslationWebProxyAddress = null;
		}
		if (WebProxyAddress != null)
		{
			dataObject.MachineTranslationWebProxyAddress = WebProxyAddress;
		}
		if (MachineTranslationAddress != null)
		{
			dataObject.MachineTranslationAddress = MachineTranslationAddress;
		}
		if (JobExpirationDays.HasValue)
		{
			dataObject.JobExpirationDays = JobExpirationDays.Value;
		}
		if (MaximumItemsPerDay.HasValue)
		{
			dataObject.MaximumItemsPerDay = MaximumItemsPerDay.Value;
		}
		if (MaximumItemsPerPartitionPerDay.HasValue)
		{
			dataObject.MaximumItemsPerPartitionPerDay = MaximumItemsPerPartitionPerDay.Value;
		}
		if (MaximumBinaryFileSize.HasValue)
		{
			dataObject.MaximumBinaryFileSize = MaximumBinaryFileSize.Value;
		}
		if (MaximumTextFileSize.HasValue)
		{
			dataObject.MaximumTextFileSize = MaximumTextFileSize.Value;
		}
		if (MaximumWordCharacterCount.HasValue)
		{
			dataObject.MaximumWordCharacterCount = MaximumWordCharacterCount.Value;
		}
		if (ApplicationPool != null)
		{
			((SPIisWebServiceApplication)dataObject).ApplicationPool = ApplicationPool.Read();
		}
		SwitchParameter enableAllFileExtensions = EnableAllFileExtensions;
		if (((SwitchParameter)(ref enableAllFileExtensions)).IsPresent)
		{
			foreach (string item in TranslationService.EnumerateFileExtensions())
			{
				dataObject.EnableFileExtension(item);
			}
		}
		else
		{
			SwitchParameter clearEnabledFileExtensions = ClearEnabledFileExtensions;
			if (((SwitchParameter)(ref clearEnabledFileExtensions)).IsPresent)
			{
				dataObject.SetEnabledFileExtensions(AddEnabledFileExtensions);
			}
			else if (AddEnabledFileExtensions != null)
			{
				string[] addEnabledFileExtensions = AddEnabledFileExtensions;
				foreach (string fileExtension in addEnabledFileExtensions)
				{
					dataObject.EnableFileExtension(fileExtension);
				}
			}
		}
		if (RemoveEnabledFileExtensions != null)
		{
			string[] removeEnabledFileExtensions = RemoveEnabledFileExtensions;
			foreach (string fileExtension2 in removeEnabledFileExtensions)
			{
				dataObject.DisableFileExtension(fileExtension2);
			}
		}
		if (DatabaseName != null || DatabaseServer != null)
		{
			string databaseName = DatabaseName;
			string databaseServer = DatabaseServer;
			string databaseUsername = null;
			string databasePassword = null;
			if (DatabaseCredential != null)
			{
				NetworkCredential networkCredential = DatabaseCredential.GetNetworkCredential();
				databaseUsername = networkCredential.UserName;
				databasePassword = networkCredential.Password;
			}
			SPDatabaseParameters dbParams = Microsoft.Office.ConversionServices.Service.QueueDatabase.CreateDatabaseParams(((SPPersistedObject)dataObject).Name, databaseName, databaseServer, databaseUsername, databasePassword);
			Log.TraceTag(1832482148u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Updating database for {1:T}", this, dataObject);
			dataObject.UpdateDatabase(dbParams);
		}
		else if (DatabaseCredential != null)
		{
			NetworkCredential networkCredential2 = DatabaseCredential.GetNetworkCredential();
			if (DatabaseCredential.UserName != null)
			{
				((SPDatabase)dataObject.Database).Username = networkCredential2.UserName;
			}
			if (DatabaseCredential.Password != null)
			{
				((SPDatabase)dataObject.Database).Password = networkCredential2.Password;
			}
			((SPPersistedObject)dataObject.Database).Update();
		}
		if (FailoverDatabaseServer != null)
		{
			((SPDatabase)dataObject.Database).AddFailoverServiceInstance(FailoverDatabaseServer);
			((SPPersistedObject)dataObject.Database).Update();
		}
		Log.TraceTag(1832482149u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Updating config db for {1:T}", this, dataObject);
		((SPPersistedObject)dataObject).Update();
		if (!KeepAliveTimeout.HasValue && !MaximumTranslationTime.HasValue && !RecycleProcessThreshold.HasValue && !TotalActiveProcesses.HasValue && MachineTranslationAddress == null && WebProxyAddress == null)
		{
			SwitchParameter useDefaultInternetSettings2 = UseDefaultInternetSettings;
			if (!((SwitchParameter)(ref useDefaultInternetSettings2)).IsPresent)
			{
				goto IL_05ad;
			}
		}
		((Cmdlet)this).WriteWarning(ResourceHelper.GetString(LocStringId.CmdletRestartMessage));
		goto IL_05ad;
		IL_05ad:
		Log.TraceTag(1832482150u, Log.Category.PowerShell, Log.Level.Verbose, "{0:T}: Finished changing {1:T}", this, dataObject);
	}

	private bool ValidateOtherProperties(out string error)
	{
		if (!Check(TimerJobFrequency, (int)Constants.TimerJobFrequencyMin.TotalMinutes, (int)Constants.TimerJobFrequencyMax.TotalMinutes, LocStringId.CmdletInvalidJobStartFrequency, out error))
		{
			return false;
		}
		if (!Check(MaximumTranslationAttempts, 1, 10, LocStringId.CmdletInvalidMaximumRestartCount, out error))
		{
			return false;
		}
		if (!Check(MaximumTranslationTime, (int)Constants.MaxConversionTimeMin.TotalSeconds, (int)Constants.MaxConversionTimeMax.TotalSeconds, LocStringId.CmdletInvalidMaxConversionTime, out error))
		{
			return false;
		}
		if (!Check(KeepAliveTimeout, (int)Constants.KeepAliveTimeoutMin.TotalSeconds, (int)Constants.KeepAliveTimeoutMax.TotalSeconds, LocStringId.CmdletInvalidKeepAliveTimeout, out error))
		{
			return false;
		}
		if (!Check(TranslationsPerInstance, 1, 1000, LocStringId.CmdletInvalidConversionsPerInstance, out error))
		{
			return false;
		}
		if (!Check(MaximumSyncTranslationRequests, 0, 300, LocStringId.CmdletInvalidMaximumSyncTranslationRequests, out error))
		{
			return false;
		}
		if (!Check(RecycleProcessThreshold, 1, 1000, LocStringId.CmdletInvalidRecycleThreshold, out error))
		{
			return false;
		}
		if (!Check(TotalActiveProcesses, 1, 5, LocStringId.CmdletActiveProcesses, out error))
		{
			return false;
		}
		if (JobExpirationDays.HasValue && !Check(JobExpirationDays, 0, 1000, LocStringId.CmdletInvalidJobExpirationDays, out error))
		{
			return false;
		}
		if (MaximumItemsPerDay.HasValue && MaximumItemsPerDay.Value != 0 && !Check(MaximumItemsPerDay, 100, 1000000, LocStringId.CmdletInvalidMaxItemsPerDay, out error))
		{
			return false;
		}
		if (MaximumItemsPerPartitionPerDay.HasValue && MaximumItemsPerPartitionPerDay.Value != 0 && !Check(MaximumItemsPerPartitionPerDay, 100, 1000000, LocStringId.CmdletInvalidMaxItemsPerPartitionPerDay, out error))
		{
			return false;
		}
		if (MaximumBinaryFileSize.HasValue && !Check(MaximumBinaryFileSize, 100, 524288, LocStringId.CmdletInvalidMaxBinaryFileSize, out error))
		{
			return false;
		}
		if (MaximumTextFileSize.HasValue && !Check(MaximumTextFileSize, 100, 15360, LocStringId.CmdletInvalidMaxTextFileSize, out error))
		{
			return false;
		}
		if (MaximumWordCharacterCount.HasValue && !Check(MaximumWordCharacterCount, 10000, 10000000, LocStringId.CmdletInvalidMaxWordCharacterCount, out error))
		{
			return false;
		}
		if (AddEnabledFileExtensions != null)
		{
			string[] addEnabledFileExtensions = AddEnabledFileExtensions;
			foreach (string text in addEnabledFileExtensions)
			{
				if (TranslationService.GetParserForFileExtension(text.ToLowerInvariant()) == null)
				{
					error = ResourceHelper.FormatString(LocStringId.FileExtensionNotSupported, text);
					return false;
				}
			}
		}
		if (RemoveEnabledFileExtensions != null)
		{
			string[] removeEnabledFileExtensions = RemoveEnabledFileExtensions;
			foreach (string text2 in removeEnabledFileExtensions)
			{
				if (TranslationService.GetParserForFileExtension(text2.ToLowerInvariant()) == null)
				{
					error = ResourceHelper.FormatString(LocStringId.FileExtensionNotSupported, text2);
					return false;
				}
			}
		}
		return true;
	}

	internal static bool Check(int? value, int min, int max, LocStringId errorStringId, out string error)
	{
		error = ((value.HasValue && (value < min || value > max)) ? ResourceHelper.FormatString(errorStringId, min, max) : null);
		return error == null;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return this.ToFixedTraceString(format, "Set Cmdlet", formatProvider);
	}
}
