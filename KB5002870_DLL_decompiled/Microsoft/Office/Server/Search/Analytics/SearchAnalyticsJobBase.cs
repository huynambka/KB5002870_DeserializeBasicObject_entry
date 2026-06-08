using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Ceres.AnalysisEngine.Shared;
using Microsoft.Ceres.AnalysisEngine.Shared.Services;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

public abstract class SearchAnalyticsJobBase : AnalyticsJobBase
{
	protected enum NextAnalysisRunSchedule
	{
		NormalSchedule,
		NextTimerjobPoll,
		Immediately,
		TwoHours,
		ThreeHours,
		SixHours,
		TwelveHours,
		SearchReportsNormalSchedule
	}

	private bool _dbIsAvailable = true;

	[Persisted]
	private string _localUlsLogSourceName;

	[Persisted]
	private DateTime _runSheduleTimeOfDayVal = new DateTime(0L);

	internal bool DbIsAvailable
	{
		get
		{
			return _dbIsAvailable;
		}
		set
		{
			_dbIsAvailable = value;
		}
	}

	protected string LocalUlsLogSourceName
	{
		get
		{
			return _localUlsLogSourceName;
		}
		set
		{
			SetValue(ref _localUlsLogSourceName, value);
		}
	}

	internal DateTime RunSheduleTimeOfDay
	{
		get
		{
			return _runSheduleTimeOfDayVal;
		}
		set
		{
			SetValue(ref _runSheduleTimeOfDayVal, value);
		}
	}

	protected SearchAnalyticsJobBase()
	{
	}

	protected SearchAnalyticsJobBase(Guid ssaId, string name, SPPersistedObject parent)
		: base(ssaId, name, parent)
	{
	}

	protected void UpdateNextScheduledRun(NextAnalysisRunSchedule nextRunTime)
	{
		switch (nextRunTime)
		{
		case NextAnalysisRunSchedule.NextTimerjobPoll:
			NextScheduledRun = DateTime.Now.AddMinutes(1.0);
			ULS.SendTraceTag(1975192u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Schedule next run of analysis: next timerjob poll", new object[1] { base.UlsPrefix });
			break;
		case NextAnalysisRunSchedule.Immediately:
			NextScheduledRun = DateTime.Now;
			ULS.SendTraceTag(1975193u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Schedule next run of analysis: immediately", new object[1] { base.UlsPrefix });
			break;
		case NextAnalysisRunSchedule.NormalSchedule:
		{
			DateTime dateTime = DateTime.Today.AddDays((!SearchAdminUtils.IsSpo()) ? 1 : 2).AddHours(RunSheduleTimeOfDay.Hour).AddMinutes(RunSheduleTimeOfDay.Minute);
			TimeSpan timeSpan = new TimeSpan(0L);
			if (SearchAdminUtils.IsSpo())
			{
				Random random = new Random();
				int num = random.Next(0, 1440);
				timeSpan = TimeSpan.FromMinutes(num);
			}
			NextScheduledRun = dateTime + timeSpan;
			ULS.SendTraceTag(1975194u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Normal analysis scheduling. Next scheduled run @ {1}", new object[2]
			{
				base.UlsPrefix,
				NextScheduledRun.ToString(CultureInfo.InvariantCulture)
			});
			break;
		}
		case NextAnalysisRunSchedule.TwoHours:
			NextScheduledRun = DateTime.Now.AddHours(2.0);
			ULS.SendTraceTag(2220806u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Schedule next run of analysis in two hours. Next scheduled run @ {1}", new object[2]
			{
				base.UlsPrefix,
				NextScheduledRun.ToString(CultureInfo.InvariantCulture)
			});
			break;
		case NextAnalysisRunSchedule.ThreeHours:
			NextScheduledRun = DateTime.Now.AddHours(3.0);
			ULS.SendTraceTag(2220807u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Schedule next run of analysis in three hours. Next scheduled run @ {1}", new object[2]
			{
				base.UlsPrefix,
				NextScheduledRun.ToString(CultureInfo.InvariantCulture)
			});
			break;
		case NextAnalysisRunSchedule.SixHours:
			NextScheduledRun = DateTime.Now.AddHours(6.0);
			ULS.SendTraceTag(2220808u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Schedule next run of analysis in six hours. Next scheduled run @ {1}", new object[2]
			{
				base.UlsPrefix,
				NextScheduledRun.ToString(CultureInfo.InvariantCulture)
			});
			break;
		case NextAnalysisRunSchedule.TwelveHours:
			NextScheduledRun = DateTime.Now.AddHours(12.0);
			ULS.SendTraceTag(2220809u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Schedule next run of analysis in twelve hours. Next scheduled run @ {1}", new object[2]
			{
				base.UlsPrefix,
				NextScheduledRun.ToString(CultureInfo.InvariantCulture)
			});
			break;
		case NextAnalysisRunSchedule.SearchReportsNormalSchedule:
			NextScheduledRun = DateTime.Today.AddDays(1.0).AddHours(RunSheduleTimeOfDay.Hour).AddMinutes(RunSheduleTimeOfDay.Minute);
			ULS.SendTraceTag(8169091u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Normal analysis scheduling. Next scheduled run @ {1}", new object[2]
			{
				base.UlsPrefix,
				NextScheduledRun.ToString(CultureInfo.InvariantCulture)
			});
			break;
		}
	}

	internal void CheckLinkDbConnections()
	{
		DbIsAvailable = IsAllLinkDbPartitionsAvailable();
		if (DbIsAvailable)
		{
			ULS.SendTraceTag(1975195u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)100, "{0} All link DB partitions available", new object[1] { base.UlsPrefix });
		}
		else
		{
			ULS.SendMappedEventTag(2122974u, (ULSEventBase)(object)ULSEvent.eventSearch_SearchAnalyticsLinkDatabaseNotAvailable, new object[1] { LocalUlsLogSourceName });
		}
	}

	protected abstract void ExecuteInternal(IAnalysisEngineAgent analysisEngine, bool startAnalysis);

	internal bool IsAllLinkDbPartitionsAvailable()
	{
		return IsAllLinkDbPartitionsAvailable(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName, UlsCategory, base.UlsPrefix);
	}

	internal static bool IsAllLinkDbPartitionsAvailable(SPFarm farm, Guid ssaId, string ulsLogSourceName, string displayName, ULSCat ulsCategory, string ulsPrefix)
	{
		try
		{
			LinksStoreCollection linksStores = AnalyticsJobUtils.GetSearchServiceApplication(farm, ssaId, ulsLogSourceName, displayName).LinksStores;
			if (linksStores.Count == 0)
			{
				ULS.SendTraceTag(1975197u, (ULSCatBase)(object)ulsCategory, (ULSTraceLevel)20, "{0} No search link stores", new object[1] { ulsPrefix });
				return false;
			}
			foreach (LinksStore item in (IEnumerable<LinksStore>)linksStores)
			{
				using SqlConnection sqlConnection = new SqlConnection(((SPDatabase)item.Database).DatabaseConnectionString);
				sqlConnection.Open();
			}
			return true;
		}
		catch (ServiceNotFoundException)
		{
			return false;
		}
		catch (SqlException)
		{
			return false;
		}
		catch (InvalidOperationException)
		{
			return false;
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	public override void StartAnalysis()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		SystemClient val = AnalyticsJobUtils.AnalyticsSystemClient(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
		try
		{
			IAnalysisEngineAgent analysisEngine = AnalyticsJobUtils.GetAnalysisEngine(val, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
			SearchAnalyticsJobBase searchAnalyticsJobBase = (SearchAnalyticsJobBase)((SPPersistedObject)this).Clone();
			searchAnalyticsJobBase.ExecuteInternal(analysisEngine, startAnalysis: false);
			searchAnalyticsJobBase.SaveStateIfChanged();
			AnalysisInfo analysis = analysisEngine.GetAnalysis(((SPPersistedObject)this).Name);
			if ((int)analysis.State != 0 && (int)analysis.State != 7)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Analysis start requires state to be stopped or failed. Current state: {0}", new object[1] { analysis.State });
				throw new InvalidOperationException(message);
			}
			searchAnalyticsJobBase.UpdateNextScheduledRun(NextAnalysisRunSchedule.Immediately);
			searchAnalyticsJobBase.ExecuteInternal(analysisEngine);
			searchAnalyticsJobBase.SaveStateIfChanged();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
