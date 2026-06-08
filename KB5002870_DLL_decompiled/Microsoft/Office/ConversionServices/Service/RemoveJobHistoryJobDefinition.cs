using System;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.ConversionServices.Service;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class RemoveJobHistoryJobDefinition : SPFirstAvailableServiceJobDefinition
{
	public RemoveJobHistoryJobDefinition()
	{
	}

	internal RemoveJobHistoryJobDefinition(string name, SPIisWebService service)
		: base(name, (SPService)(object)service)
	{
		Log.TraceTag(1079309u, Log.Category.ServiceInit, Log.Level.Info, "Creating new remove job history timer job definition");
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
	}

	public override void Execute(SPJobState jobState)
	{
		Log.TraceTag(1079310u, Log.Category.TimerJob, Log.Level.Info, "RemoveJobHistoryJobDefinition: Begin Execute");
		try
		{
			foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPJobDefinition)this).Service.Applications)
			{
				ConversionServiceApplication conversionServiceApplication = (ConversionServiceApplication)(object)item;
				int jobExpirationDays = conversionServiceApplication.JobExpirationDays;
				if (jobExpirationDays == 0)
				{
					Log.TraceTag(1079311u, Log.Category.TimerJob, Log.Level.Info, "RemoveJobHistoryJobDefinition: Skipping {0:T} since it is configured to not expire jobs", conversionServiceApplication);
					continue;
				}
				DateTime dateTime = DateTime.Now.Subtract(TimeSpan.FromDays(jobExpirationDays));
				Log.TraceTag(1079312u, Log.Category.TimerJob, Log.Level.Info, "RemoveJobHistoryJobDefinition: Removing completed jobs for {0:T} created before {1}", conversionServiceApplication, dateTime);
				conversionServiceApplication.Database.ExpireConversionItems(null, null, allPartitions: true, dateTime, includeActiveJobs: false);
				Log.TraceTag(1079313u, Log.Category.TimerJob, Log.Level.Info, "RemoveJobHistoryJobDefinition: Finished processing jobs for {0:T}", conversionServiceApplication);
			}
		}
		catch (FaultException<ReadOnlyFault>)
		{
			Log.TraceTag(1859660u, Log.Category.TimerJob, Log.Level.Info, "RemoveJobHistoryJobDefinition: Failed to due read-only database");
		}
		catch (SqlException ex2)
		{
			Log.TraceTag(1859661u, Log.Category.TimerJob, Log.Level.Error, "RemoveJobHistoryJobDefinition: Failed due to SqlException {0}", ex2);
		}
		catch (Exception exc)
		{
			Log.SendExceptionTag(1079314u, Log.Category.TimerJob, exc, "RemoveJobHistoryJobDefinition: Failed due to unexpected exception");
			throw;
		}
		Log.TraceTag(1079315u, Log.Category.TimerJob, Log.Level.Info, "RemoveJobHistoryJobDefinition: End Execute");
	}
}
