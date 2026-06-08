using System;
using System.Diagnostics;
using System.Threading;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal sealed class SearchTopologyActivationJobDefinition : SPJobDefinition
{
	private const int MaxUpdateRetry = 3;

	[Persisted]
	private Guid applicationId;

	[Persisted]
	private Guid topologyId;

	[Persisted]
	private bool jobExecuted;

	private SearchServiceApplication application;

	private SearchTopology searchTopology;

	private SearchServiceApplication SearchApplication => application ?? (application = ((SPPersistedObject)this).Farm.GetObject(applicationId) as SearchServiceApplication);

	private SearchTopology SearchTopology => searchTopology ?? (searchTopology = (SearchTopology)SearchApplication.GetTopology(topologyId));

	public SearchTopologyActivationJobDefinition()
	{
	}

	public SearchTopologyActivationJobDefinition(SearchServiceApplication application, SPServer server, Guid topologyId, string constellationName)
		: base(GetJobName(application), (SPService)(object)SearchService.Service, server, (SPJobLockType)0)
	{
		jobExecuted = false;
		applicationId = ((SPPersistedObject)application).Id;
		this.topologyId = topologyId;
		((SPJobDefinition)this).Title = GetJobTitle(application, constellationName);
		SearchTopologyActivationExceptionData instance = SearchTopologyActivationExceptionData.GetInstance(SearchApplication, constellationName);
		instance.Clear();
	}

	public override void Execute(Guid contentDbId)
	{
		if (jobExecuted)
		{
			ULS.SendTraceTag(2472072u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search Topology activation job was already marked as exectued. A timerservice crash might have restarted it. Skipping this execution.");
			return;
		}
		MarkJobAsExecuted();
		try
		{
			ClearException();
			SearchTopology searchTopology = SearchTopology;
			searchTopology.RunActivate();
			ULS.SendTraceTag(919627u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Topology activation completed successfully for constellation {0}.", searchTopology.ConstellationName);
		}
		catch (Exception ex)
		{
			ReportException(ex.Message + " (at " + ex.StackTrace + ")");
		}
		try
		{
			RemoveJobDefinition();
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(2478237u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "SearchTopologyActivationJobDefinition deletion within timer job failed. exception : " + ex4);
		}
	}

	public void DeleteJob()
	{
		((SPPersistedObject)this).Delete();
		((SPPersistedObject)this).Unprovision();
		((SPPersistedObject)this).Uncache();
	}

	public void MarkJobAsExecuted()
	{
		SearchServiceApplication.UpdateIgnoreSPUpdatedConcurrencyException("SearchTopologyActivationJobDefinition.Update : Updates jobExectued to true.", delegate
		{
			jobExecuted = true;
			((SPPersistedObject)this).Update();
		}, delegate
		{
			SearchTopologyActivationJobDefinition searchTopologyActivationJobDefinition = ((SPPersistedObject)this).Clone() as SearchTopologyActivationJobDefinition;
			searchTopologyActivationJobDefinition.jobExecuted = true;
			((SPPersistedObject)searchTopologyActivationJobDefinition).Update();
		}, 3);
	}

	private void ClearException()
	{
		SearchServiceApplication.UpdateIgnoreSPUpdatedConcurrencyException("Trying to clear ActivationException before activating topology", delegate
		{
			SearchTopologyActivationExceptionData instance = SearchTopologyActivationExceptionData.GetInstance(SearchApplication, SearchTopology.ConstellationName);
			instance.Clear();
		}, delegate
		{
			SearchServiceApplication searchServiceApplication = ((SPPersistedObject)SearchApplication).Clone() as SearchServiceApplication;
			SearchTopologyActivationExceptionData instance = SearchTopologyActivationExceptionData.GetInstance(searchServiceApplication, SearchTopology.ConstellationName);
			instance.Clear();
			((SPPersistedObject)SearchApplication).Uncache();
		}, 3);
	}

	private void ReportException(string exceptionMessage)
	{
		bool flag = false;
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		while (!flag)
		{
			try
			{
				SearchTopologyActivationExceptionData searchTopologyActivationExceptionData = (SearchTopologyActivationExceptionData)((SPPersistedObject)SearchTopologyActivationExceptionData.GetInstance(SearchApplication, SearchTopology.ConstellationName)).Clone();
				searchTopologyActivationExceptionData.Message += exceptionMessage;
				((SPPersistedObject)searchTopologyActivationExceptionData).Update();
				flag = true;
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(2478238u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "SearchTopologyActivationExceptionData updated failed. retrying. " + ex3);
				if (stopwatch.ElapsedMilliseconds > 1800000)
				{
					ULS.SendTraceTag(2478239u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, $"SearchTopologyActivationExceptionData updated failed. retrying timed-out. topology activation exception message: {exceptionMessage} will not be sent to the caller due to an error: {ex3}");
					break;
				}
				Thread.Sleep(10000);
			}
		}
	}

	public static string GetJobName(SearchServiceApplication application)
	{
		return "SearchTopologyActivationJob-" + ((SPPersistedObject)application).Id;
	}

	public static string GetJobTitle(SearchServiceApplication application, string constellationName)
	{
		return $"Search Topology Activation Timer Job - {((SPPersistedObject)application).Name}/{constellationName}";
	}

	private void RemoveJobDefinition()
	{
		bool flag = false;
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		while (!flag)
		{
			try
			{
				SearchTopologyActivationJobDefinition activationJob = SearchTopologyManager.GetActivationJob(GetJobName(SearchApplication));
				if ((SPPersistedObject)(object)activationJob != (SPPersistedObject)null)
				{
					activationJob.DeleteJob();
				}
				flag = true;
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception arg)
			{
				if (stopwatch.ElapsedMilliseconds > 3600000)
				{
					ULS.SendTraceTag(2478240u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, $" SearchTopologyActivationJobDefinition deletion failed for SSA {SearchApplication.ApplicationName}. If Topology activation hangs, might need to restart the Timer service manually. Exception: {arg}");
					ULS.SendMappedEventTag(4030986u, (ULSEventBase)(object)ULSEvent.eventSearch_TopologyActivationJobDeleteFail, new object[1] { SearchApplication.ApplicationName });
					ReportException($" SearchTopologyActivationJobDefinition deletion failed for SSA {SearchApplication.ApplicationName}. If Topology activation hangs, might need to restart the Timer service manually.");
					break;
				}
				Thread.Sleep(10000);
			}
		}
	}
}
