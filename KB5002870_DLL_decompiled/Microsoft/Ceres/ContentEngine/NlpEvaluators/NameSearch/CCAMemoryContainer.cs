using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.NlpBase.Phonetic;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.NameSearch;

internal sealed class CCAMemoryContainer : IDisposable
{
	public enum CCAContainerType
	{
		Core,
		Auxilliary,
		Size
	}

	private sealed class CCAMemoryContainerPerTenant
	{
		private sealed class ContainerBuildInformation
		{
			public bool Status { get; set; }

			public string ErrorMessage { get; set; }

			public DateTime LastBuildAttemptTime { get; set; }

			public ContainerBuildInformation()
			{
				Status = true;
				ErrorMessage = null;
				LastBuildAttemptTime = DateTime.MinValue;
			}
		}

		private sealed class ContainerUpdateCounters
		{
			public long UpdateCount { get; set; }

			public long StringCount { get; set; }

			public DateTime UpdateTime { get; set; }

			public ContainerUpdateCounters()
			{
				UpdateTime = DateTime.MinValue;
			}
		}

		private ContainerBuildInformation[] m_containerPreviousBuildInfo;

		private ContainerUpdateCounters[] m_containerUpdateCounters;

		private Dictionary<string, Dictionary<long, WordProjectionMapCollection>> m_coreMemoryContainer;

		private List<string> m_fullNameMapping;

		private Dictionary<string, HashSet<int>> m_nameTermToIndexMapping;

		private ReaderWriterLock m_ccaCoreResourcesRWLock;

		private ReaderWriterLock m_ccaAuxResourcesRWLock;

		private CCALookupService m_ccaLookupService;

		private int auxillaryInProgress;

		private int coreContainerInProgress;

		public int CoreContainerCount
		{
			get
			{
				if (m_coreMemoryContainer == null)
				{
					return -1;
				}
				return m_coreMemoryContainer.Count;
			}
		}

		public int FullNameMappingContainerCount
		{
			get
			{
				if (m_fullNameMapping == null)
				{
					return -1;
				}
				return m_fullNameMapping.Count;
			}
		}

		public int NameTermIndexMappingContainerCount
		{
			get
			{
				if (m_nameTermToIndexMapping == null)
				{
					return -1;
				}
				return m_nameTermToIndexMapping.Count;
			}
		}

		public List<string> IndexedLanguages => new List<string>(m_coreMemoryContainer.Keys);

		public Guid TenantId { get; private set; }

		public bool CoreContainerBuildStatus
		{
			get
			{
				bool result = false;
				try
				{
					m_ccaCoreResourcesRWLock.AcquireReaderLock(0);
					try
					{
						if (CoreContainerCount >= 0 && m_containerPreviousBuildInfo[0].Status)
						{
							result = true;
						}
					}
					finally
					{
						m_ccaCoreResourcesRWLock.ReleaseReaderLock();
					}
				}
				catch (ApplicationException)
				{
				}
				return result;
			}
		}

		public bool AuxilliaryContainerBuildStatus
		{
			get
			{
				bool result = false;
				try
				{
					m_ccaAuxResourcesRWLock.AcquireReaderLock(0);
					try
					{
						if (FullNameMappingContainerCount >= 0 && NameTermIndexMappingContainerCount >= 0 && m_containerPreviousBuildInfo[1].Status)
						{
							result = true;
						}
					}
					finally
					{
						m_ccaAuxResourcesRWLock.ReleaseReaderLock();
					}
				}
				catch (ApplicationException)
				{
				}
				return result;
			}
		}

		public List<string> NameMapping => m_fullNameMapping;

		public Dictionary<string, HashSet<int>> TermIndexMapping => m_nameTermToIndexMapping;

		public IEvaluationService QueryService { get; private set; }

		public CCAMemoryContainerPerTenant(Guid tenantId, IEvaluationService service, IOperatorDecorator decorator)
		{
			TenantId = tenantId;
			QueryService = service;
			m_ccaLookupService = new CCALookupService(service, decorator, tenantId);
			m_containerPreviousBuildInfo = new ContainerBuildInformation[2];
			m_containerUpdateCounters = new ContainerUpdateCounters[2];
			for (int i = 0; i < 2; i++)
			{
				m_containerPreviousBuildInfo[i] = new ContainerBuildInformation();
				m_containerUpdateCounters[i] = new ContainerUpdateCounters();
			}
			m_ccaCoreResourcesRWLock = new ReaderWriterLock();
			m_ccaAuxResourcesRWLock = new ReaderWriterLock();
		}

		public bool ContainsLanguage(string language)
		{
			if (string.IsNullOrEmpty(language))
			{
				return false;
			}
			return m_coreMemoryContainer.ContainsKey(language);
		}

		public Dictionary<long, WordProjectionMapCollection> GetHashMapping(string language)
		{
			if (!ContainsLanguage(language))
			{
				return null;
			}
			return m_coreMemoryContainer[language];
		}

		public TriState BuildCoreContainer(out string errMessage)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			TriState result = (TriState)0;
			errMessage = null;
			try
			{
				m_ccaCoreResourcesRWLock.AcquireReaderLock(0);
				try
				{
					if (CoreContainerCount >= 0 && m_containerPreviousBuildInfo[0].Status)
					{
						result = (TriState)1;
					}
					else
					{
						DateTime lastBuildAttemptTime = m_containerPreviousBuildInfo[0].LastBuildAttemptTime;
						DateTime utcNow = DateTime.UtcNow;
						if ((utcNow - lastBuildAttemptTime).TotalMinutes < (double)Constants.CCAResourceBuildRetryInterval)
						{
							errMessage = string.Format(CultureInfo.InvariantCulture, "Retry attempt to build Core-Container resource for tenant: {0} yet to expire. Search system will attempt building the container after the retry threshold expires. This is expected if there are no user profiles crawled.", new object[1] { TenantId });
							return (TriState)2;
						}
						if (!m_containerPreviousBuildInfo[0].Status)
						{
							result = (TriState)2;
							errMessage = m_containerPreviousBuildInfo[0].ErrorMessage;
						}
						if (Interlocked.CompareExchange(ref coreContainerInProgress, 1, 0) == 0)
						{
							ThreadPool.QueueUserWorkItem(CoreContainerResourceBuilder);
						}
					}
				}
				catch (Exception ex)
				{
					errMessage = string.Format(CultureInfo.InvariantCulture, "Exception: {0} encountered while attempting to build Core-Container resource for tenant: {1}.", new object[2] { ex.Message, TenantId });
					result = (TriState)2;
				}
				finally
				{
					m_ccaCoreResourcesRWLock.ReleaseReaderLock();
				}
			}
			catch (ApplicationException)
			{
			}
			return result;
		}

		public TriState BuildAuxilliaryContainer(out string errMessage)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			TriState result = (TriState)0;
			errMessage = null;
			try
			{
				m_ccaAuxResourcesRWLock.AcquireReaderLock(0);
				try
				{
					if (FullNameMappingContainerCount >= 0 && NameTermIndexMappingContainerCount >= 0 && m_containerPreviousBuildInfo[1].Status)
					{
						result = (TriState)1;
					}
					else
					{
						DateTime lastBuildAttemptTime = m_containerPreviousBuildInfo[1].LastBuildAttemptTime;
						DateTime utcNow = DateTime.UtcNow;
						if ((utcNow - lastBuildAttemptTime).TotalMinutes < (double)Constants.CCAResourceBuildRetryInterval)
						{
							errMessage = string.Format(CultureInfo.InvariantCulture, "Retry attempt to build Auxilliary-Container resource for tenant: {0} yet to expire. Search system will attempt building the container after the retry threshold expires. This is expected if there are no user profiles crawled.", new object[1] { TenantId });
							return (TriState)2;
						}
						if (!m_containerPreviousBuildInfo[1].Status)
						{
							result = (TriState)2;
							errMessage = m_containerPreviousBuildInfo[0].ErrorMessage;
						}
						if (Interlocked.CompareExchange(ref auxillaryInProgress, 1, 0) == 0)
						{
							ThreadPool.QueueUserWorkItem(AuxilliaryContainerResourceBuilder);
						}
					}
				}
				catch (Exception ex)
				{
					errMessage = string.Format(CultureInfo.InvariantCulture, "Exception: {0} encountered while attempting to build  auxilliary-container resource for tenant: {1}.", new object[2] { ex.Message, TenantId });
					result = (TriState)2;
				}
				finally
				{
					m_ccaAuxResourcesRWLock.ReleaseReaderLock();
				}
			}
			catch (ApplicationException)
			{
			}
			return result;
		}

		private static void PopulateNameTermIndexMap(ref List<string> fullNameMappingList, ref Dictionary<string, HashSet<int>> nameTermToIndexMapping)
		{
			if (fullNameMappingList == null || nameTermToIndexMapping == null)
			{
				return;
			}
			for (int i = 0; i < fullNameMappingList.Count; i++)
			{
				string text = fullNameMappingList[i];
				string[] array = Utilities.Tokenize(text);
				if (array == null || array.Length == 0)
				{
					continue;
				}
				string[] array2 = array;
				foreach (string key in array2)
				{
					if (nameTermToIndexMapping.ContainsKey(key))
					{
						nameTermToIndexMapping[key].Add(i);
						continue;
					}
					nameTermToIndexMapping.Add(key, new HashSet<int>());
					nameTermToIndexMapping[key].Add(i);
				}
			}
		}

		private void CoreContainerResourceBuilder(object threadContext)
		{
			try
			{
				m_ccaCoreResourcesRWLock.AcquireWriterLock(-1);
				try
				{
					if (CoreContainerCount >= 0 && m_containerPreviousBuildInfo[0].Status)
					{
						ULS.SendTraceTag(2457939u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100, componentName + " : Worker:CoreContainerResourceBuilder Core Container resource for tenant: {0} has already been successfully built. Returning.", new object[1] { TenantId.ToString() });
						return;
					}
					ULS.SendTraceTag(2457940u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100, componentName + " : Worker:CoreContainerResourceBuilder Attempting to build the Core container resource for tenant: {0}.", new object[1] { TenantId.ToString() });
					string errMessage = null;
					m_coreMemoryContainer = new Dictionary<string, Dictionary<long, WordProjectionMapCollection>>();
					m_containerPreviousBuildInfo[0].Status = m_ccaLookupService.BuildCoreContainerResource(ref m_coreMemoryContainer, out var updateCount, out var stringCount, out errMessage);
					DateTime utcNow = DateTime.UtcNow;
					if (m_containerPreviousBuildInfo[0].Status)
					{
						m_containerUpdateCounters[0].UpdateCount = updateCount;
						m_containerUpdateCounters[0].StringCount = stringCount;
						m_containerUpdateCounters[0].UpdateTime = utcNow;
					}
					else
					{
						m_containerPreviousBuildInfo[0].ErrorMessage = string.Format(CultureInfo.InvariantCulture, "Error: {0} encountered while attempting to Build the Core Container Resource.", new object[1] { errMessage });
					}
					m_containerPreviousBuildInfo[0].LastBuildAttemptTime = utcNow;
				}
				finally
				{
					m_ccaCoreResourcesRWLock.ReleaseWriterLock();
				}
			}
			catch (Exception ex)
			{
				m_containerPreviousBuildInfo[0].ErrorMessage = string.Format(CultureInfo.InvariantCulture, "Exception: {0} encountered while attempting to Build the Core Container Resource.", new object[1] { ex.Message });
				m_containerPreviousBuildInfo[0].Status = false;
			}
			if (m_containerPreviousBuildInfo[0].Status)
			{
				ULS.SendTraceTag(2457941u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100, componentName + " : Worker:CoreContainerResourceBuilder Successfully built the Core container resource for tenant: {0}. UpdateCount: {1} StringCount: {2} UpdateTime: {3}.", new object[4]
				{
					TenantId.ToString(),
					m_containerUpdateCounters[0].UpdateCount,
					m_containerUpdateCounters[0].StringCount,
					TimeZone.CurrentTimeZone.ToLocalTime(m_containerUpdateCounters[0].UpdateTime)
				});
			}
			else
			{
				ULS.SendTraceTag(2457942u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)15, componentName + " : Worker:CoreContainerResourceBuilder Failed to build the Core container resource for tenant: {0}. Error: {1}.", new object[2]
				{
					TenantId.ToString(),
					m_containerPreviousBuildInfo[0].ErrorMessage
				});
			}
			Interlocked.Exchange(ref coreContainerInProgress, 0);
		}

		private void AuxilliaryContainerResourceBuilder(object threadContext)
		{
			try
			{
				m_ccaAuxResourcesRWLock.AcquireWriterLock(-1);
				try
				{
					if (FullNameMappingContainerCount >= 0 && NameTermIndexMappingContainerCount >= 0 && m_containerPreviousBuildInfo[1].Status)
					{
						ULS.SendTraceTag(2457943u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100, componentName + " : Worker:AuxilliaryContainerResourceBuilder Auxilliary container resource for tenant: {0} has already been successfully built. Returning.", new object[1] { TenantId.ToString() });
						return;
					}
					ULS.SendTraceTag(2457944u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100, componentName + " : Worker:AuxilliaryContainerResourceBuilder Attempting to build the Auxilliary container resource for tenant: {0}.", new object[1] { TenantId.ToString() });
					string errMessage = null;
					HashSet<string> nameMapping = new HashSet<string>();
					m_containerPreviousBuildInfo[1].Status = m_ccaLookupService.BuildAuxilliaryContainerResources(ref nameMapping, out var updateCount, out var stringCount, out errMessage);
					m_fullNameMapping = nameMapping.ToList();
					m_fullNameMapping.Sort();
					m_nameTermToIndexMapping = new Dictionary<string, HashSet<int>>();
					PopulateNameTermIndexMap(ref m_fullNameMapping, ref m_nameTermToIndexMapping);
					DateTime utcNow = DateTime.UtcNow;
					if (m_containerPreviousBuildInfo[1].Status)
					{
						m_containerUpdateCounters[1].UpdateCount = updateCount;
						m_containerUpdateCounters[1].StringCount = stringCount;
						m_containerUpdateCounters[1].UpdateTime = utcNow;
					}
					else
					{
						m_containerPreviousBuildInfo[1].ErrorMessage = string.Format(CultureInfo.InvariantCulture, "Error: {0} encountered while attempting to Build the Auxilliary Container Resource.", new object[1] { errMessage });
					}
					m_containerPreviousBuildInfo[1].LastBuildAttemptTime = utcNow;
					nameMapping.Clear();
					nameMapping = null;
				}
				finally
				{
					m_ccaAuxResourcesRWLock.ReleaseWriterLock();
				}
			}
			catch (Exception ex)
			{
				m_containerPreviousBuildInfo[1].ErrorMessage = string.Format(CultureInfo.InvariantCulture, "Exception: {0} encountered while attempting to Build the Auxilliary Container Resource.", new object[1] { ex.Message });
				m_containerPreviousBuildInfo[1].Status = false;
			}
			if (m_containerPreviousBuildInfo[1].Status)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2457945u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100, componentName + " : Worker:AuxilliaryContainerResourceBuilder Successfully built the Auxilliary container resource for tenant: {0}. UpdateCount: {1} StringCount: {2} UpdateTime: {3}.", new object[4]
					{
						TenantId.ToString(),
						m_containerUpdateCounters[1].UpdateCount,
						m_containerUpdateCounters[1].StringCount,
						TimeZone.CurrentTimeZone.ToLocalTime(m_containerUpdateCounters[0].UpdateTime)
					});
				}
			}
			else
			{
				ULS.SendTraceTag(2457946u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)15, componentName + " : Worker:AuxilliaryContainerResourceBuilder Failed to build the Auxilliary container resource for tenant: {0}. Error: {1}.", new object[2]
				{
					TenantId,
					m_containerPreviousBuildInfo[1].ErrorMessage
				});
			}
			Interlocked.Exchange(ref auxillaryInProgress, 0);
		}

		private void CoreContainerUpdateRunner(object threadContext)
		{
			try
			{
				m_ccaCoreResourcesRWLock.AcquireReaderLock(0);
				try
				{
					ULS.SendTraceTag(2457947u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100, componentName + " : Worker:CoreContainerUpdateRunner will begin updating the container resource  for tenant {0}.", new object[1] { TenantId.ToString() });
					Dictionary<string, Dictionary<long, WordProjectionMapCollection>> coreIndexContainer = new Dictionary<string, Dictionary<long, WordProjectionMapCollection>>();
					if (m_ccaLookupService.BuildCoreContainerResource(ref coreIndexContainer, out var updateCount, out var stringCount, out var errMessage))
					{
						try
						{
							LockCookie lockCookie = m_ccaCoreResourcesRWLock.UpgradeToWriterLock(-1);
							try
							{
								Interlocked.Exchange(ref m_coreMemoryContainer, coreIndexContainer);
								m_containerUpdateCounters[0].UpdateCount = updateCount;
								m_containerUpdateCounters[0].StringCount = stringCount;
								m_containerUpdateCounters[0].UpdateTime = DateTime.UtcNow;
							}
							finally
							{
								m_ccaCoreResourcesRWLock.DowngradeFromWriterLock(ref lockCookie);
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(2457948u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)10, componentName + " : Worker:CoreContainerUpdateRunner Exception: {0} encountered when attempting to update the core container resource for tenant: {1}. The container is in a stale state.", new object[2]
							{
								ex.Message,
								TenantId.ToString()
							});
						}
					}
					else
					{
						ULS.SendTraceTag(2457949u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)15, componentName + " : Worker:CoreContainerUpdateRunner Exception: {0} encountered when attempting to update the core container resource for tenant: {1}. The container is in a stale state.", new object[2]
						{
							errMessage,
							TenantId.ToString()
						});
						coreIndexContainer = null;
					}
				}
				finally
				{
					m_ccaCoreResourcesRWLock.ReleaseReaderLock();
				}
			}
			catch (ApplicationException)
			{
			}
			GC.Collect();
		}

		private void AuxilliaryContainerUpdateRunner(object threadContext)
		{
			try
			{
				m_ccaAuxResourcesRWLock.AcquireReaderLock(0);
				try
				{
					ULS.SendTraceTag(2457950u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100, componentName + " : Worker:AuxilliaryContainerUpdateRunner will begin updating the container resource  for tenant {0}.", new object[1] { TenantId.ToString() });
					HashSet<string> nameMapping = new HashSet<string>();
					long updateCount;
					long stringCount;
					string errMessage;
					bool flag = m_ccaLookupService.BuildAuxilliaryContainerResources(ref nameMapping, out updateCount, out stringCount, out errMessage);
					List<string> fullNameMappingList = nameMapping.ToList();
					fullNameMappingList.Sort();
					Dictionary<string, HashSet<int>> nameTermToIndexMapping = new Dictionary<string, HashSet<int>>();
					PopulateNameTermIndexMap(ref fullNameMappingList, ref nameTermToIndexMapping);
					if (flag)
					{
						try
						{
							LockCookie lockCookie = m_ccaAuxResourcesRWLock.UpgradeToWriterLock(-1);
							try
							{
								Interlocked.Exchange(ref m_fullNameMapping, fullNameMappingList);
								Interlocked.Exchange(ref m_nameTermToIndexMapping, nameTermToIndexMapping);
								m_containerUpdateCounters[1].UpdateCount = updateCount;
								m_containerUpdateCounters[1].StringCount = stringCount;
								m_containerUpdateCounters[1].UpdateTime = DateTime.UtcNow;
							}
							finally
							{
								m_ccaAuxResourcesRWLock.DowngradeFromWriterLock(ref lockCookie);
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(2457951u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)10, componentName + " : Worker:AuxilliaryContainerUpdateRunner Exception: {0} encountered when attempting to update the auxilliary container resource for tenant: {1}. The container is in a stale state.", new object[2]
							{
								ex.Message,
								TenantId.ToString()
							});
						}
					}
					else
					{
						ULS.SendTraceTag(2457952u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)15, componentName + " : Worker:AuxilliaryContainerUpdateRunner Exception: {0} encountered when attempting to update the auxilliary container resource for tenant: {1}. The container is in a stale state.", new object[2]
						{
							errMessage,
							TenantId.ToString()
						});
						nameMapping = null;
						fullNameMappingList = null;
						nameTermToIndexMapping = null;
					}
					nameMapping.Clear();
					nameMapping = null;
				}
				finally
				{
					m_ccaAuxResourcesRWLock.ReleaseReaderLock();
				}
			}
			catch (ApplicationException)
			{
			}
			GC.Collect();
		}
	}

	private Dictionary<Guid, CCAMemoryContainerPerTenant> m_ccaMemoryContainer;

	private ReaderWriterLock m_ccaMemoryContainerRWLock;

	private static string componentName = typeof(CCAMemoryContainer).Name;

	public IEvaluationService QueryService { get; private set; }

	public IOperatorDecorator OperatorDecorator { get; private set; }

	public CCAMemoryContainer(IEvaluationService service, IOperatorDecorator decorator)
	{
		m_ccaMemoryContainer = new Dictionary<Guid, CCAMemoryContainerPerTenant>();
		QueryService = service;
		OperatorDecorator = decorator;
		m_ccaMemoryContainerRWLock = new ReaderWriterLock();
	}

	internal Dictionary<string, HashSet<int>> TermIndicesMapping(Guid tenantId)
	{
		Dictionary<string, HashSet<int>> result = null;
		if (m_ccaMemoryContainer.ContainsKey(tenantId))
		{
			CCAMemoryContainerPerTenant cCAMemoryContainerPerTenant = m_ccaMemoryContainer[tenantId];
			if (cCAMemoryContainerPerTenant == null || cCAMemoryContainerPerTenant.NameTermIndexMappingContainerCount < 0)
			{
				ULS.SendTraceTag(2457953u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)10, componentName + " : Exception: Index mapping is 'null' for tenant: {0}.", new object[1] { tenantId.ToString() });
				return null;
			}
			result = cCAMemoryContainerPerTenant.TermIndexMapping;
		}
		return result;
	}

	internal List<string> NameMapping(Guid tenantId)
	{
		List<string> result = null;
		if (m_ccaMemoryContainer.ContainsKey(tenantId))
		{
			CCAMemoryContainerPerTenant cCAMemoryContainerPerTenant = m_ccaMemoryContainer[tenantId];
			if (cCAMemoryContainerPerTenant == null || cCAMemoryContainerPerTenant.FullNameMappingContainerCount < 0)
			{
				ULS.SendTraceTag(2457954u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)15, componentName + " : Name mapping is 'null' for tenant: {0}", new object[1] { tenantId.ToString() });
				return null;
			}
			result = cCAMemoryContainerPerTenant.NameMapping;
		}
		return result;
	}

	internal Dictionary<Guid, List<string>> FetchAllNameContainers()
	{
		Dictionary<Guid, List<string>> dictionary = null;
		foreach (Guid key in m_ccaMemoryContainer.Keys)
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<Guid, List<string>>();
			}
			dictionary.Add(key, NameMapping(key));
		}
		return dictionary;
	}

	internal List<string> GetAllIndexedLanguages(Guid tenantId)
	{
		List<string> result = null;
		if (m_ccaMemoryContainer.ContainsKey(tenantId))
		{
			CCAMemoryContainerPerTenant cCAMemoryContainerPerTenant = m_ccaMemoryContainer[tenantId];
			if (cCAMemoryContainerPerTenant == null)
			{
				ULS.SendTraceTag(2457955u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)10, componentName + " : Exception: Hash mapping is 'null' for tenant: {0}. Fuzzy name search will fail.", new object[1] { tenantId.ToString() });
				return null;
			}
			result = cCAMemoryContainerPerTenant.IndexedLanguages;
		}
		return result;
	}

	internal Dictionary<long, WordProjectionMapCollection> HashMapping(Guid tenantId, string queryLocale)
	{
		Dictionary<long, WordProjectionMapCollection> result = null;
		if (m_ccaMemoryContainer.ContainsKey(tenantId))
		{
			CCAMemoryContainerPerTenant cCAMemoryContainerPerTenant = m_ccaMemoryContainer[tenantId];
			if (cCAMemoryContainerPerTenant == null || cCAMemoryContainerPerTenant.CoreContainerCount < 0)
			{
				ULS.SendTraceTag(2457984u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)10, componentName + " : Exception: Hash mapping is 'null' for tenant: {0}. Fuzzy name search will fail.", new object[1] { tenantId.ToString() });
				return null;
			}
			result = cCAMemoryContainerPerTenant.GetHashMapping(queryLocale);
		}
		return result;
	}

	internal TriState BuildContainer(CCANameSearchType searcherType, Guid tenantId, out string errorMessage)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected I4, but got Unknown
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		TriState result = (TriState)0;
		errorMessage = null;
		try
		{
			m_ccaMemoryContainerRWLock.AcquireWriterLock(0);
			try
			{
				switch (searcherType - 1)
				{
				case 0:
					if (m_ccaMemoryContainer.ContainsKey(tenantId) && m_ccaMemoryContainer[tenantId].CoreContainerBuildStatus)
					{
						return (TriState)1;
					}
					if (!m_ccaMemoryContainer.ContainsKey(tenantId))
					{
						CCAMemoryContainerPerTenant value2 = new CCAMemoryContainerPerTenant(tenantId, QueryService, OperatorDecorator);
						m_ccaMemoryContainer[tenantId] = value2;
					}
					result = m_ccaMemoryContainer[tenantId].BuildCoreContainer(out errorMessage);
					break;
				case 1:
					if (m_ccaMemoryContainer.ContainsKey(tenantId) && m_ccaMemoryContainer[tenantId].AuxilliaryContainerBuildStatus)
					{
						return (TriState)1;
					}
					if (!m_ccaMemoryContainer.ContainsKey(tenantId))
					{
						CCAMemoryContainerPerTenant value = new CCAMemoryContainerPerTenant(tenantId, QueryService, OperatorDecorator);
						m_ccaMemoryContainer[tenantId] = value;
					}
					result = m_ccaMemoryContainer[tenantId].BuildAuxilliaryContainer(out errorMessage);
					break;
				case 2:
					if (m_ccaMemoryContainer.ContainsKey(tenantId) && m_ccaMemoryContainer[tenantId].AuxilliaryContainerBuildStatus)
					{
						return (TriState)1;
					}
					return (TriState)2;
				}
			}
			finally
			{
				m_ccaMemoryContainerRWLock.ReleaseWriterLock();
			}
		}
		catch (Exception ex)
		{
			if (ex is ApplicationException)
			{
				errorMessage = string.Format(CultureInfo.InvariantCulture, "BuildContainer: Unable to acquire lock to access the Container Resource for SearcherType: {0} and Tenant: {1}. Exception Details: {2}.", new object[3] { searcherType, tenantId, ex.Message });
			}
			else
			{
				errorMessage = string.Format(CultureInfo.InvariantCulture, "BuildContainer Exception: {0} encountered while attempting to Build the Container Resource for SearcherType: {1} and Tenant: {2} ", new object[3] { ex.Message, searcherType, tenantId });
			}
			result = (TriState)2;
		}
		return result;
	}

	public void Dispose()
	{
		GC.SuppressFinalize(this);
	}
}
