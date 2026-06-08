using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.PeopleNickNames;

internal sealed class NickNamesMemoryContainer
{
	private sealed class NickNamesMemoryContainerPerTenant
	{
		private sealed class ContainerBuildInformation
		{
			public TriState Status { get; set; }

			public string ErrorMessage { get; set; }

			public int StringCount { get; set; }

			public DateTime LastBuildAttemptTime { get; set; }

			public ContainerBuildInformation()
			{
				Status = TriState.Request;
				ErrorMessage = null;
				LastBuildAttemptTime = DateTime.MinValue;
			}
		}

		private Dictionary<int, ContainerBuildInformation> m_containerBuildInfoPerLocale;

		private Dictionary<int, PhraseMappingCollection> m_memoryContainer;

		private ReaderWriterLock m_memoryContainerResourceRWLock;

		private NickNamesLookupService m_lookupService;

		public Guid TenantId { get; private set; }

		public Guid SearchServiceApplicationId { get; private set; }

		public List<int> IndexedLanguages => new List<int>(m_memoryContainer.Keys);

		public NickNamesMemoryContainerPerTenant(Guid tenantId, Guid serviceApplicationId)
		{
			TenantId = tenantId;
			SearchServiceApplicationId = serviceApplicationId;
			m_memoryContainer = new Dictionary<int, PhraseMappingCollection>();
			m_lookupService = new NickNamesLookupService(tenantId, serviceApplicationId);
			m_containerBuildInfoPerLocale = new Dictionary<int, ContainerBuildInformation>();
			m_memoryContainerResourceRWLock = new ReaderWriterLock();
		}

		private void ContainerResourceBuilder(object threadContext)
		{
			int num = (int)threadContext;
			try
			{
				m_memoryContainerResourceRWLock.AcquireWriterLock(-1);
				try
				{
					if (CoreContainerCountPerLocale(num) <= Constants.DefaultContainerCount || !m_containerBuildInfoPerLocale.ContainsKey(num) || m_containerBuildInfoPerLocale[num].Status != TriState.Success)
					{
						PhraseMappingCollection coreIndexContainer = new PhraseMappingCollection();
						ContainerBuildInformation containerBuildInformation = new ContainerBuildInformation();
						int stringCount = -1;
						string errMessage = null;
						containerBuildInformation.Status = m_lookupService.BuildContainerResource(num, ref coreIndexContainer, out stringCount, out errMessage);
						containerBuildInformation.LastBuildAttemptTime = DateTime.UtcNow;
						containerBuildInformation.StringCount = stringCount;
						containerBuildInformation.ErrorMessage = errMessage;
						m_memoryContainer[num] = coreIndexContainer;
						m_containerBuildInfoPerLocale[num] = containerBuildInformation;
					}
				}
				finally
				{
					m_memoryContainerResourceRWLock.ReleaseWriterLock();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1393114u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "ContainerResourceBuilder: Exception: {0} encountered while attempting to build container for nicknames for language:{1} Tenant:{2}. ", new object[3] { ex.Message, num, TenantId }));
			}
		}

		public bool ContainsLanguage(int lcid)
		{
			return m_memoryContainer.ContainsKey(lcid);
		}

		public PhraseMappingCollection GetLocaleSpecificNickNames(int lcid)
		{
			PhraseMappingCollection result = null;
			try
			{
				m_memoryContainerResourceRWLock.AcquireReaderLock(0);
				try
				{
					if (ContainsLanguage(lcid))
					{
						result = m_memoryContainer[lcid];
					}
				}
				finally
				{
					m_memoryContainerResourceRWLock.ReleaseReaderLock();
				}
			}
			catch (ApplicationException)
			{
			}
			return result;
		}

		public int CoreContainerCountPerLocale(int lcid)
		{
			if (!m_memoryContainer.ContainsKey(lcid))
			{
				return Constants.DefaultContainerCount;
			}
			return m_memoryContainer[lcid].Count;
		}

		public bool ContainerBuildState(int lcid)
		{
			bool result = false;
			try
			{
				m_memoryContainerResourceRWLock.AcquireReaderLock(0);
				try
				{
					if (CoreContainerCountPerLocale(lcid) > Constants.DefaultContainerCount && m_containerBuildInfoPerLocale.ContainsKey(lcid) && m_containerBuildInfoPerLocale[lcid].Status == TriState.Success)
					{
						result = true;
					}
				}
				finally
				{
					m_memoryContainerResourceRWLock.ReleaseReaderLock();
				}
			}
			catch (ApplicationException)
			{
			}
			return result;
		}

		public TriState BuildContainer(int lcid, out string outMessage)
		{
			TriState result = TriState.Request;
			outMessage = null;
			try
			{
				m_memoryContainerResourceRWLock.AcquireReaderLock(0);
				try
				{
					if (CoreContainerCountPerLocale(lcid) > Constants.DefaultContainerCount && m_containerBuildInfoPerLocale.ContainsKey(lcid) && m_containerBuildInfoPerLocale[lcid].Status == TriState.Success)
					{
						result = TriState.Success;
					}
					else
					{
						if (m_containerBuildInfoPerLocale.ContainsKey(lcid))
						{
							DateTime lastBuildAttemptTime = m_containerBuildInfoPerLocale[lcid].LastBuildAttemptTime;
							DateTime utcNow = DateTime.UtcNow;
							if ((utcNow - lastBuildAttemptTime).TotalMinutes < (double)Constants.ResourceBuildRetryInterval)
							{
								outMessage = string.Format(CultureInfo.InvariantCulture, "Retry attempt to build Container resource for (tenant: {0} Lcid:{1}) yet to expire. Search system will attempt building the container after the retry threshold expires. This is expected if there are no user profiles crawled.", new object[2] { TenantId, lcid });
								return TriState.Fail;
							}
							if (m_containerBuildInfoPerLocale[lcid].Status == TriState.Fail)
							{
								result = TriState.Fail;
								outMessage = m_containerBuildInfoPerLocale[lcid].ErrorMessage;
							}
						}
						else
						{
							outMessage = string.Format(CultureInfo.InvariantCulture, "Attempting to build Container resource for (tenant: {0} Lcid:{1}). Nicknames expansion will work for this tenant after the resource has been built successfully.", new object[2] { TenantId, lcid });
						}
						ThreadPool.QueueUserWorkItem(ContainerResourceBuilder, lcid);
					}
				}
				catch (Exception ex)
				{
					outMessage = string.Format(CultureInfo.InvariantCulture, "Exception: {0} encountered while attempting to build  container resource for tenant: {1}.", new object[2] { ex.Message, TenantId });
					result = TriState.Fail;
				}
				finally
				{
					m_memoryContainerResourceRWLock.ReleaseReaderLock();
				}
			}
			catch (ApplicationException)
			{
				outMessage = string.Format(CultureInfo.InvariantCulture, "Construction in progress. Will attempt to build the container for (TenantId:{0} SearchApplicationId:{1} Lcid:{2}) after the previous construction job is complete.", new object[3] { TenantId, SearchServiceApplicationId, lcid });
			}
			return result;
		}
	}

	private Dictionary<Guid, NickNamesMemoryContainerPerTenant> m_memoryContainer;

	private object m_memoryContainerLock;

	private object MemoryContainerLock
	{
		get
		{
			if (m_memoryContainerLock == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref m_memoryContainerLock, value, null);
			}
			return m_memoryContainerLock;
		}
	}

	public NickNamesMemoryContainer()
	{
		m_memoryContainer = new Dictionary<Guid, NickNamesMemoryContainerPerTenant>();
	}

	internal bool FetchTenantizedNickNames(Guid tenantId, int lcid, string query, out List<string> phraseCollection)
	{
		phraseCollection = null;
		if (m_memoryContainer.ContainsKey(tenantId))
		{
			NickNamesMemoryContainerPerTenant nickNamesMemoryContainerPerTenant = m_memoryContainer[tenantId];
			if (nickNamesMemoryContainerPerTenant != null)
			{
				PhraseMappingCollection localeSpecificNickNames = nickNamesMemoryContainerPerTenant.GetLocaleSpecificNickNames(lcid);
				if (localeSpecificNickNames != null && localeSpecificNickNames.Count > 0)
				{
					phraseCollection = localeSpecificNickNames[query];
				}
			}
		}
		if (phraseCollection != null && phraseCollection.Count != 0)
		{
			return true;
		}
		return false;
	}

	internal TriState BuildContainer(NickNamesSearchType searcher, Guid serviceApplicationId, Guid tenantId, int lcid, out string outMessage)
	{
		TriState triState = TriState.Request;
		outMessage = null;
		try
		{
			if (m_memoryContainer.ContainsKey(tenantId) && m_memoryContainer[tenantId].ContainerBuildState(lcid))
			{
				outMessage = string.Format(CultureInfo.InvariantCulture, " Nicknames Repository exists for {0} (TenantId:{1} SearchApplicationId:{2} Lcid:{3}).", (searcher == NickNamesSearchType.Core) ? "OOB NickNames" : "Customized Nicknames", tenantId, serviceApplicationId, lcid);
				return TriState.Success;
			}
			if (!m_memoryContainer.ContainsKey(tenantId))
			{
				m_memoryContainer[tenantId] = new NickNamesMemoryContainerPerTenant(tenantId, serviceApplicationId);
			}
			return m_memoryContainer[tenantId].BuildContainer(lcid, out outMessage);
		}
		catch (Exception ex)
		{
			outMessage = string.Format(CultureInfo.InvariantCulture, "Failed to build the repository for {0} (TenantId:{1} SearchApplicationId:{2} Lcid:{3}). Exception Message:{4} ", (searcher == NickNamesSearchType.Core) ? "OOB NickNames" : "Customized Nicknames", tenantId, serviceApplicationId, lcid, ex.Message);
			return TriState.Fail;
		}
	}
}
