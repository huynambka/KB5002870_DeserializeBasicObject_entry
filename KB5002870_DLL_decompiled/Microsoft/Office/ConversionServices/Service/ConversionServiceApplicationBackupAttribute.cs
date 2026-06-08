using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.ConversionServices.Service;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public abstract class ConversionServiceApplicationBackupAttribute : IisWebServiceApplicationBackupBehaviorAttribute
{
	internal ConversionServiceApplicationBackupAttribute()
	{
	}

	public override bool OnPrepareBackup(object sender, SPBackupInformation args)
	{
		if (sender == null)
		{
			throw new ArgumentNullException("sender");
		}
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		ConversionServiceApplication conversionServiceApplication = (ConversionServiceApplication)(object)((IisWebServiceApplicationBackupBehaviorAttribute)this).ServiceApplication;
		if ((SPPersistedObject)(object)conversionServiceApplication.QueueJob != (SPPersistedObject)null)
		{
			((SPBackupRestoreInformation)args).SetParameter("TimerJobFrequency", (object)conversionServiceApplication.QueueJob.Frequency.Ticks.ToString(CultureInfo.InvariantCulture));
		}
		return ((IisWebServiceBackupBehaviorAttribute)this).OnPrepareBackup(sender, args);
	}

	public override bool OnPostRestore(object sender, SPRestoreInformation args)
	{
		if (sender == null)
		{
			throw new ArgumentNullException("sender");
		}
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		ConversionServiceApplication conversionServiceApplication = (ConversionServiceApplication)(object)((IisWebServiceApplicationBackupBehaviorAttribute)this).ServiceApplication;
		((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, string.Format(CultureInfo.InvariantCulture, "{0:T}: OnPostRestore begin core", new object[1] { conversionServiceApplication }));
		conversionServiceApplication.Database.DoUpgrade();
		conversionServiceApplication.QueueJob = QueueJob.Create(((SPPersistedObject)conversionServiceApplication).Name, ((SPServiceApplication)conversionServiceApplication).Service);
		long result = Constants.TimerJobFrequencyDefault.Ticks;
		if (!long.TryParse(((SPBackupRestoreInformation)args).GetParameter("TimerJobFrequency"), out result))
		{
			((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)3, string.Format(CultureInfo.InvariantCulture, "{0:T}: Ignoring invalid timer job frequency value", new object[1] { conversionServiceApplication }));
		}
		conversionServiceApplication.UpdateTimerJobFrequency(TimeSpan.FromTicks(result));
		((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, string.Format(CultureInfo.InvariantCulture, "{0:T}: OnPostRestore end core", new object[1] { conversionServiceApplication }));
		return ((IisWebServiceBackupBehaviorAttribute)this).OnPostRestore(sender, args);
	}
}
