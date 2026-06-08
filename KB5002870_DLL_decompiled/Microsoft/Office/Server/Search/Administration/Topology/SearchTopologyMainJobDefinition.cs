using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal abstract class SearchTopologyMainJobDefinition : SPJobDefinition
{
	[Persisted]
	protected Guid applicationId;

	[Persisted]
	protected Guid topologyId;

	[Persisted]
	protected Guid operationId;

	[Persisted]
	protected JobOperationType operationType;

	[Persisted]
	protected string constellationName;

	protected SearchServiceApplication application;

	protected SearchTopology searchTopology;

	protected SearchTopologyMainJobData jobData;

	protected SearchTopologyMainJobData JobData => jobData ?? (jobData = SearchTopologyMainJobData.GetInstance(SearchApplication, operationType, constellationName));

	protected SearchServiceApplication SearchApplication => application ?? (application = ((SPPersistedObject)this).Farm.GetObject(applicationId) as SearchServiceApplication);

	protected SearchTopology SearchTopology => searchTopology ?? (searchTopology = (SearchTopology)SearchApplication.GetTopology(topologyId));

	public SearchTopologyMainJobDefinition()
	{
	}

	protected SearchTopologyMainJobDefinition(SearchServiceApplication application, SPServer server, SearchTopology topology, SearchTopologyOperation operation)
		: base(GetJobName(application, topology.ConstellationName), (SPService)(object)SearchService.Service, server, (SPJobLockType)0)
	{
		applicationId = ((SPPersistedObject)application).Id;
		topologyId = topology.TopologyId;
		operationId = operation.OperationId;
		operationType = operation.OperationType;
		constellationName = topology.ConstellationName;
		ClearJobData();
	}

	private static T Create<T>(SearchServiceApplication application, SPServer server, SearchTopology topology, SearchTopologyOperation operation) where T : SearchTopologyMainJobDefinition
	{
		if ((SPPersistedObject)(object)GetExistingJob<T>(application, topology.ConstellationName) == (SPPersistedObject)null)
		{
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.NonPublic;
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			object[] args = new object[4] { application, server, topology, operation };
			T result = (T)Activator.CreateInstance(typeof(T), bindingAttr, null, args, invariantCulture);
			((SPPersistedObject)result/*cast due to .constrained prefix*/).Update();
			ULS.SendTraceTag(20739141u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "{0} was succesfuly created and saved in the ConfigDb", ((SPJobDefinition)result).Title);
			return result;
		}
		string message = $"Skipping creating new TopologyMainJob {operation.OperationType} for Constellation {topology.ConstellationName} because there is TimerJob ({((SPJobDefinition)GetExistingJob(application, topology.ConstellationName)).Title}) which is currently running.";
		throw new SearchTopologyMainJobCreatingException(message);
	}

	public static bool TryCreate<T>(SearchServiceApplication application, SPServer server, SearchTopology topology, SearchTopologyOperation operation, out SearchTopologyMainJobDefinition job) where T : SearchTopologyMainJobDefinition
	{
		bool flag = false;
		try
		{
			job = Create<T>(application, server, topology, operation);
			flag = true;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			flag = false;
			job = null;
			if (ex2 is SPDuplicateObjectException || ex2 is SearchTopologyMainJobCreatingException)
			{
				ULS.SendTraceTag(20739142u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, ex2.Message);
			}
			else
			{
				ULS.SendExceptionTag(20739143u, ULSCat.msoulscat_SEARCH_Admin, ex2, "Got exception from TryCreate SearchTopologyMainJob({0}) for constellation {1} from Operation {2}.", typeof(T), topology.ConstellationName, operation.OperationId);
			}
		}
		return flag;
	}

	public override void Execute(Guid contentDbId)
	{
		throw new NotImplementedException($"Execution for timerjob {((SPJobDefinition)this).Title} was not implemented");
	}

	public void DeleteJob()
	{
		ISearchTopologyOperationsQueue instance = SearchTopologyOperationsQueue.GetInstance(SearchApplication, constellationName);
		ULS.SendTraceTag(20739144u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Dequeue operationId {0} because we are killing current [{1}] job.", operationId, ((SPJobDefinition)this).Title);
		instance.RemoveOperation(operationId);
		((SPPersistedObject)this).Delete();
		((SPPersistedObject)this).Unprovision();
		((SPPersistedObject)this).Uncache();
	}

	public static string GetJobName(SearchServiceApplication application, string constellationName)
	{
		return $"SearchTopologyMainJob-{((SPPersistedObject)application).Id}-{constellationName}";
	}

	public static SearchTopologyMainJobDefinition GetExistingJob(SearchServiceApplication application, string constellationName)
	{
		string jobName = GetJobName(application, constellationName);
		SearchTopologyMainJobDefinition searchTopologyMainJobDefinition = ((IEnumerable<SPJobDefinition>)((SPService)SearchService.Service).JobDefinitions).FirstOrDefault((SPJobDefinition job) => ((SPPersistedObject)job).Name.Equals(jobName)) as SearchTopologyMainJobDefinition;
		if ((SPPersistedObject)(object)searchTopologyMainJobDefinition != (SPPersistedObject)null)
		{
			searchTopologyMainJobDefinition = ((SPPersistedObject)searchTopologyMainJobDefinition).Clone() as SearchTopologyMainJobDefinition;
		}
		return searchTopologyMainJobDefinition;
	}

	protected static SearchTopologyMainJobDefinition GetExistingJob<T>(SearchServiceApplication application, string constellationName) where T : SearchTopologyMainJobDefinition
	{
		string jobName = GetJobName(application, constellationName);
		T val = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)SearchService.Service).JobDefinitions).GetValue<T>(jobName);
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			val = ((SPPersistedObject)val/*cast due to .constrained prefix*/).Clone() as T;
		}
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			SPRunningJob val2 = null;
			SPRunningJobCollection runningJobs = ((SPService)SearchService.Service).RunningJobs;
			for (int i = 0; i < ((SPBaseCollection)runningJobs).Count; i++)
			{
				if (runningJobs[i].JobDefinitionId == ((SPPersistedObject)val).Id)
				{
					val2 = runningJobs[i];
					break;
				}
			}
			bool isRepartitioningOngoing = SearchSynchronizationProxy.GetInstance(application, constellationName).IsRepartitioningOngoing;
			if (val2 == null && !isRepartitioningOngoing)
			{
				ULS.SendTraceTag(25261907u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "No running timerjob exists for mainjob [{0}],[{1}][{2}]", ((SPJobDefinition)val).Title, ((SPPersistedObject)val).Id, ((SPJobDefinition)val).Server.Address);
				((SPPersistedObject)val/*cast due to .constrained prefix*/).Delete();
				return null;
			}
		}
		return val;
	}

	protected void ClearJobData()
	{
		JobData.Clear();
	}

	protected virtual void ReportException(string exceptionMessage)
	{
		bool flag = false;
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		while (!flag)
		{
			try
			{
				(((SPPersistedObject)JobData).Clone() as SearchTopologyMainJobData).InternalException += exceptionMessage;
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
				ULS.SendTraceTag(20739145u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "SearchTopologyMainJob. SearchTopologyOperationExceptionData updated failed. retrying. " + ex3);
				if (stopwatch.ElapsedMilliseconds > 300000)
				{
					ULS.SendTraceTag(20739146u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, $"SearchTopologyMainJob. SearchTopologyOperationExceptionData updated failed. retrying timed-out. topology activation exception message: {exceptionMessage} will not be sent to the caller due to an error: {ex3}");
					break;
				}
				Thread.Sleep(10000);
			}
		}
	}

	public string GenerateJobTitle(string hostname)
	{
		return $"{operationType}-{hostname}-{constellationName}";
	}
}
