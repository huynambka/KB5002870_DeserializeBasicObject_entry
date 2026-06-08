using System;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.Office.Server.Search.Query.PeopleNickNames;

internal sealed class NickNamesSearcher : INickNamesSearcher
{
	private object lockObject;

	private NickNamesMemoryContainer m_nickNamesMemoryContainer;

	public int MinedResultsThreshold { get; private set; }

	private object LockObject
	{
		get
		{
			if (lockObject == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref lockObject, value, null);
			}
			return lockObject;
		}
	}

	public NickNamesSearcher()
	{
		m_nickNamesMemoryContainer = new NickNamesMemoryContainer();
	}

	public bool InitializeSearcher(Dictionary<NickNamesExposedProperties, string> exposedProperties, out string initErrMsg)
	{
		bool result = true;
		initErrMsg = null;
		if (exposedProperties != null)
		{
			Dictionary<NickNamesExposedProperties, string>.Enumerator enumerator = exposedProperties.GetEnumerator();
			while (enumerator.MoveNext())
			{
				KeyValuePair<NickNamesExposedProperties, string> current = enumerator.Current;
				if (current.Key == NickNamesExposedProperties.MinedResultsThreshold)
				{
					int result2 = 0;
					if (int.TryParse(current.Value, out result2))
					{
						MinedResultsThreshold = result2;
					}
				}
			}
		}
		return result;
	}

	public bool BootStrapSearcher(Guid searchServiceApplicationId, Guid tenantId, int lcid, out string outMessage)
	{
		TriState triState = TriState.Fail;
		outMessage = null;
		lock (LockObject)
		{
			triState = m_nickNamesMemoryContainer.BuildContainer(NickNamesSearchType.Core, searchServiceApplicationId, Constants.GenericTenantIdGuid, lcid, out outMessage);
			if (triState == TriState.Success)
			{
				m_nickNamesMemoryContainer.BuildContainer(NickNamesSearchType.Custom, searchServiceApplicationId, tenantId, lcid, out var outMessage2);
				outMessage += outMessage2;
			}
		}
		if (triState != TriState.Success)
		{
			return false;
		}
		return true;
	}

	public NickNamesAnalysis ExecuteSearcher(QueryWord query, out List<MinedTerm> resultCollection)
	{
		NickNamesAnalysis result = NickNamesAnalysis.NoAltNames;
		resultCollection = null;
		if (string.IsNullOrEmpty(query.QueryString))
		{
			return NickNamesAnalysis.DirtyQuery;
		}
		for (int num = 2; num > 0; num--)
		{
			Guid tenantId = ((num == 2) ? query.TenantId : Constants.GenericTenantIdGuid);
			double confidence = ((num == 2) ? 1.0 : 0.5);
			List<string> phraseCollection = null;
			if (m_nickNamesMemoryContainer.FetchTenantizedNickNames(tenantId, query.Lcid, query.QueryString, out phraseCollection))
			{
				if (resultCollection == null)
				{
					resultCollection = new List<MinedTerm>();
				}
				foreach (string item in phraseCollection)
				{
					resultCollection.Add(new MinedTerm(item, confidence));
				}
			}
		}
		if (resultCollection != null && resultCollection.Count > 0)
		{
			resultCollection.Sort();
			if (MinedResultsThreshold > 0)
			{
				int num2 = ((resultCollection.Count > MinedResultsThreshold) ? MinedResultsThreshold : resultCollection.Count);
				resultCollection.RemoveRange(num2, resultCollection.Count - num2);
			}
			result = NickNamesAnalysis.AltNames;
		}
		return result;
	}
}
