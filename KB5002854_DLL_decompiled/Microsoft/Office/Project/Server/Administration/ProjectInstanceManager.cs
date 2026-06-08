using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.Threading;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Administration;

internal static class ProjectInstanceManager
{
	public delegate void ProjectDatabaseAction<TResult>(SPContentDatabase contentDatabase, out TResult result);

	public static IEnumerable<Guid> GetProjectEnabledSiteIds(IPsiServiceApplication psi, bool onlineOnly = true, bool skipReadOnlyDatabases = true, bool inParallelPerDatabaseServer = false)
	{
		if (psi == null)
		{
			throw new ArgumentNullException("psi", "psi should not be null");
		}
		if (inParallelPerDatabaseServer)
		{
			List<Guid> siteIds = null;
			try
			{
				RunForAllInstances(psi, inParallelPerDatabaseServer: true, (Guid siteId) => siteId, out siteIds, skipReadOnlyDatabases, onlineOnly);
			}
			catch (Exception ex)
			{
				GeneralExceptionHandler.SendTraceTag(6874147u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.High, ex, "Exception while getting siteIds : {0}", ex.ToString());
			}
			if (siteIds == null)
			{
				yield break;
			}
			{
				foreach (Guid item in siteIds)
				{
					yield return item;
				}
				yield break;
			}
		}
		foreach (IProjectDataStorage storage in psi.Databases)
		{
			SPDatabase sPDatabase = storage.SPDatabase;
			SPContentDatabase contentDatabase = (SPContentDatabase)(object)((sPDatabase is SPContentDatabase) ? sPDatabase : null);
			if ((SPPersistedObject)(object)contentDatabase == (SPPersistedObject)null || (skipReadOnlyDatabases && ((SPDatabase)contentDatabase).IsReadOnly))
			{
				continue;
			}
			HashSet<Guid> siteIds2 = null;
			try
			{
				siteIds2 = psi.ReadProjectSiteIdsFromDatabase(contentDatabase, null, onlineOnly);
			}
			catch (Exception ex2)
			{
				GeneralExceptionHandler.SendTraceTag(6381709u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.High, ex2, "Exception while getting siteIds from database {0}", ((SPPersistedObject)contentDatabase).DisplayName);
			}
			if (siteIds2 == null)
			{
				continue;
			}
			foreach (Guid item2 in siteIds2)
			{
				yield return item2;
			}
		}
	}

	public static ProjectInstance GetFirstValidInstance(IPsiServiceApplication psi)
	{
		return GetFirstValidInstance(psi, 0, 0);
	}

	public static ProjectInstance GetFirstValidInstance(IPsiServiceApplication psi, int backoffTime, int maxBackoffTime)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		if (psi == null)
		{
			throw new ArgumentNullException("psi", "psi should not be null");
		}
		SPMonitoredScope val = new SPMonitoredScope("ProjectInstanceManager:GetFirstValidInstance from PsiServiceApplication");
		try
		{
			return GetFirstValidInstanceFromSiteIds(GetProjectEnabledSiteIds(psi, onlineOnly: true, skipReadOnlyDatabases: false), backoffTime, maxBackoffTime);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static ProjectInstance GetFirstValidInstanceFromSiteIds(IEnumerable<Guid> siteIds)
	{
		if (!SPKillSwitch.IsActivated(new Guid("8b24577d-8e23-4328-ae95-7c0fe92a1803"), "1/18/2018", "ProjectServer_ProgressiveBackoffProjectInstance"))
		{
			return GetFirstValidInstanceFromSiteIds(siteIds, 0, 0);
		}
		foreach (Guid siteId in siteIds)
		{
			try
			{
				ProjectInstance projectInstance = new ProjectInstance(siteId);
				if (projectInstance.ProjectServiceDatabase != null)
				{
					return projectInstance;
				}
			}
			catch (FileNotFoundException)
			{
			}
			catch (Exception ex2)
			{
				GeneralExceptionHandler.SendTraceTag(34994325u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.High, ex2, "Exception while executing GetFirstValidInstance, getting instance for site : {0}, will continue to next site.", siteId);
			}
		}
		return null;
	}

	private static ProjectInstance GetFirstValidInstanceFromSiteIds(IEnumerable<Guid> siteIds, int backoffTime, int maxBackoffTime)
	{
		if (SPKillSwitch.IsActivated(new Guid("8b24577d-8e23-4328-ae95-7c0fe92a1803"), "1/18/2018", "ProjectServer_ProgressiveBackoffProjectInstance"))
		{
			return GetFirstValidInstanceFromSiteIds(siteIds);
		}
		if (backoffTime < 0 || maxBackoffTime < 0)
		{
			throw new ArgumentException("Backoff times must be non-negative");
		}
		foreach (Guid siteId in siteIds)
		{
			try
			{
				ProjectInstance projectInstance = new ProjectInstance(siteId);
				if (projectInstance.ProjectServiceDatabase != null)
				{
					return projectInstance;
				}
			}
			catch (FileNotFoundException)
			{
			}
			catch (ServerTooBusyException ex2)
			{
				GeneralExceptionHandler.SendTraceTag(34994326u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, ex2, "ServerTooBusyException while executing GetFirstValidInstance, getting instance for site : {0}, waiting {1} mins before next attempt", siteId, backoffTime);
				Thread.Sleep(TimeSpan.FromMinutes(backoffTime));
				backoffTime = Math.Min(backoffTime * 2, maxBackoffTime);
			}
			catch (Exception ex3)
			{
				GeneralExceptionHandler.SendTraceTag(6381710u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.High, ex3, "Exception while executing GetFirstValidInstance, getting instance for site : {0}, will continue to next site.", siteId);
			}
		}
		return null;
	}

	public static void RunForAllInstances<TResult>(IPsiServiceApplication psi, bool inParallelPerDatabaseServer, Func<Guid, TResult> func, out List<TResult> results, bool skipReadOnlyDatabases = true, bool onlineOnly = true, WaitHandle stopHandle = null)
	{
		if (psi == null)
		{
			throw new ArgumentNullException("psi", "psi should not be null");
		}
		if (func == null)
		{
			throw new ArgumentNullException("func", "func should not be null");
		}
		results = new List<TResult>();
		if (inParallelPerDatabaseServer)
		{
			RunForAllInstancesInParallelPerDatabaseServer(psi, func, results, skipReadOnlyDatabases, onlineOnly, stopHandle);
			return;
		}
		List<Exception> list = new List<Exception>();
		RunForInstances(GetProjectEnabledSiteIds(psi, onlineOnly, skipReadOnlyDatabases), func, results, list, stopHandle);
		if (!list.Any())
		{
			return;
		}
		throw new AggregateException(list);
	}

	private static void RunForAllInstancesInParallelPerDatabaseServer<TResult>(IPsiServiceApplication psi, Func<Guid, TResult> func, List<TResult> results, bool skipReadOnlyDatabases = true, bool onlineOnly = true, WaitHandle stopHandle = null)
	{
		try
		{
			List<List<TResult>> results2 = null;
			try
			{
				RunForAllDatabasesInParallelPerDatabaseServer(psi, delegate(SPContentDatabase contentDatabase, out List<TResult> databaseResults)
				{
					databaseResults = new List<TResult>();
					List<Exception> list = new List<Exception>();
					HashSet<Guid> hashSet = psi.ReadProjectSiteIdsFromDatabase(contentDatabase, null, onlineOnly);
					if (hashSet != null)
					{
						RunForInstances(hashSet, func, databaseResults, list, stopHandle);
					}
					if (list.Count > 0)
					{
						throw new AggregateException(list);
					}
				}, out results2, skipReadOnlyDatabases, stopHandle);
			}
			finally
			{
				if (results2 != null)
				{
					results.AddRange(results2.SelectMany((List<TResult> list) => list));
				}
			}
		}
		catch (AggregateException ex)
		{
			ex.Flatten();
			throw ex;
		}
	}

	public static void RunForAllDatabasesInParallelPerDatabaseServer<TResult>(IPsiServiceApplication psi, ProjectDatabaseAction<TResult> action, out List<TResult> results, bool skipReadOnlyDatabases = true, WaitHandle stopHandle = null) where TResult : class
	{
		results = null;
		List<TResult> resultsAll = new List<TResult>();
		List<Exception> exceptionsAll = new List<Exception>();
		IGrouping<string, IProjectDataStorage>[] array = (from storage in psi.Databases.OfType<IProjectDataStorage>()
			group storage by ((SPPersistedObject)storage.SPDatabase.Server).Name).ToArray();
		SPDiagnosticsState diagnosticsState = SPDiagnosticsState.Current;
		array.AsParallel().WithDegreeOfParallelism(Math.Min(array.Length, 63)).ForAll(delegate(IGrouping<string, IProjectDataStorage> databases)
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected O, but got Unknown
			if (stopHandle != null && stopHandle.WaitOne(0))
			{
				return;
			}
			SPAsyncThreadDiagnosticsContext val = new SPAsyncThreadDiagnosticsContext(diagnosticsState);
			try
			{
				foreach (IProjectDataStorage database in databases)
				{
					if (stopHandle != null && stopHandle.WaitOne(0))
					{
						break;
					}
					SPDatabase sPDatabase = database.SPDatabase;
					SPContentDatabase val2 = (SPContentDatabase)(object)((sPDatabase is SPContentDatabase) ? sPDatabase : null);
					if ((SPPersistedObject)(object)val2 != (SPPersistedObject)null)
					{
						if (!skipReadOnlyDatabases || !((SPDatabase)val2).IsReadOnly)
						{
							try
							{
								TResult result = null;
								try
								{
									action(val2, out result);
								}
								finally
								{
									if (result != null)
									{
										lock (resultsAll)
										{
											resultsAll.Add(result);
										}
									}
								}
							}
							catch (Exception ex)
							{
								GeneralExceptionHandler.SendTraceTag(6640989u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, ex, "Exception while executing RunForAllDatabasesInParallel for Database:{0},{0}", ((SPPersistedObject)val2).Id, ((SPPersistedObject)val2).DisplayName);
								lock (exceptionsAll)
								{
									exceptionsAll.Add(ex);
								}
							}
						}
					}
					else
					{
						ULS.SendTraceTag(6640990u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Unexpected, "Null content database found while running RunForAllDatabasesInParallelPerDatabaseServer.");
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		results = resultsAll;
		if (exceptionsAll.Any())
		{
			throw new AggregateException(exceptionsAll);
		}
	}

	private static void RunForInstances<TResult>(IEnumerable<Guid> siteIds, Func<Guid, TResult> func, ICollection<TResult> results, ICollection<Exception> exceptions, WaitHandle stopHandle = null)
	{
		foreach (Guid siteId in siteIds)
		{
			try
			{
				if (stopHandle != null && stopHandle.WaitOne(0))
				{
					break;
				}
				TResult val = func(siteId);
				if (val != null)
				{
					results.Add(val);
				}
			}
			catch (ProjectInstanceNotFoundException ex)
			{
				ULS.SendTraceTag(6381712u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, "ProjectInstanceNotFoundException while executing RunForAllInstances for site:{0}. Exception:{1}", siteId, ex);
				exceptions.Add(ex);
			}
			catch (Exception ex2)
			{
				GeneralExceptionHandler.SendTraceTag(6381713u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, ex2, "Exception while executing RunForAllInstances for site:{0}", siteId);
				exceptions.Add(ex2);
			}
		}
	}
}
