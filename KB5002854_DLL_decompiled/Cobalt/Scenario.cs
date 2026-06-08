using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base.Collections;

namespace Cobalt;

public abstract class Scenario
{
	private static readonly Type[][] DerivedScenarioArray = new Type[2][]
	{
		new Type[10]
		{
			typeof(DownloadScenario),
			typeof(ContentDownloadScenario),
			typeof(ContentFfdScenario),
			typeof(ContentPfdScenario),
			typeof(SmallFileOpenScenario),
			typeof(FullSmallFileOpenScenario),
			typeof(OneNoteSyncScenario),
			typeof(OneNoteDownloadScenario),
			typeof(MsoSyncScenario),
			typeof(MsoSyncDownloadScenario)
		},
		new Type[10]
		{
			typeof(UploadScenario),
			typeof(ContentUploadScenario),
			typeof(ContentFfuScenario),
			typeof(ContentPfuScenario),
			typeof(SmallFileSaveScenario),
			typeof(FullSmallFileSaveScenario),
			typeof(OneNoteSyncScenario),
			typeof(OneNoteUploadScenario),
			typeof(MsoSyncScenario),
			typeof(MsoSyncUploadScenario)
		}
	};

	public abstract string Name { get; }

	public ScenarioResult Result { get; protected set; }

	public string FailureMessage { get; protected set; }

	public bool LatencyFailure { get; protected set; }

	protected abstract ulong GetLatencyThreshold { get; }

	public static IEnumerable<Scenario> Get(RoundtripDetails roundtripDetails)
	{
		List<Scenario> list = new List<Scenario>();
		AddIfNotNull(list, DownloadScenario.Get(roundtripDetails));
		AddIfNotNull(list, ContentDownloadScenario.Get(roundtripDetails));
		AddIfNotNull(list, ContentFfdScenario.Get(roundtripDetails));
		AddIfNotNull(list, ContentPfdScenario.Get(roundtripDetails));
		AddIfNotNull(list, UploadScenario.Get(roundtripDetails));
		AddIfNotNull(list, ContentUploadScenario.Get(roundtripDetails));
		AddIfNotNull(list, ContentFfuScenario.Get(roundtripDetails));
		AddIfNotNull(list, ContentPfuScenario.Get(roundtripDetails));
		AddIfNotNull(list, SmallFileOpenScenario.Get(roundtripDetails));
		AddIfNotNull(list, FullSmallFileOpenScenario.Get(roundtripDetails));
		AddIfNotNull(list, SmallFileSaveScenario.Get(roundtripDetails));
		AddIfNotNull(list, FullSmallFileSaveScenario.Get(roundtripDetails));
		AddIfNotNull(list, OneNoteSyncScenario.Get(roundtripDetails));
		AddIfNotNull(list, OneNoteDownloadScenario.Get(roundtripDetails));
		AddIfNotNull(list, OneNoteUploadScenario.Get(roundtripDetails));
		AddIfNotNull(list, MsoSyncScenario.Get(roundtripDetails));
		AddIfNotNull(list, MsoSyncDownloadScenario.Get(roundtripDetails));
		AddIfNotNull(list, MsoSyncUploadScenario.Get(roundtripDetails));
		AddIfNotNull(list, FileCloseScenario.Get(roundtripDetails));
		AddIfNotNull(list, BitsUploadScenario.Get(roundtripDetails));
		AddIfNotNull(list, FileRenameScenario.Get(roundtripDetails));
		return list;
	}

	private static int GetRank(Type[] rankedScenarios, Scenario scenario)
	{
		for (int i = 0; i < rankedScenarios.Length; i = checked(i + 1))
		{
			if (rankedScenarios[i] == scenario.GetType())
			{
				return i;
			}
		}
		return -1;
	}

	public static IEnumerable<Scenario> GetMostDetailed(IEnumerable<Scenario> scenarios)
	{
		HashSet<Scenario> hashSet = new HashSet<Scenario>();
		Tuple<Scenario, int>[] array = new Tuple<Scenario, int>[DerivedScenarioArray.Length];
		foreach (Scenario scenario in scenarios)
		{
			bool flag = false;
			for (int i = 0; i < DerivedScenarioArray.Length; i = checked(i + 1))
			{
				int rank = GetRank(DerivedScenarioArray[i], scenario);
				if (rank >= 0 && (array[i] == null || rank > array[i].Item2))
				{
					array[i] = new Tuple<Scenario, int>(scenario, rank);
					flag = true;
				}
			}
			if (!flag)
			{
				hashSet.Add(scenario);
			}
		}
		foreach (Scenario item in from x in array.WhereNotNull()
			select x.Item1)
		{
			hashSet.Add(item);
		}
		return hashSet;
	}

	private static void AddIfNotNull(List<Scenario> list, Scenario scenario)
	{
		if (scenario != null)
		{
			list.Add(scenario);
		}
	}

	protected void SetResultFromSingleRequest(Request request)
	{
		if (request.Error == null)
		{
			Result = ScenarioResult.Success;
			return;
		}
		ErrorInfo errorInfo = request.Error.ErrorValue.GetErrorInfo();
		FailureMessage = request.Error.ToString();
		if (errorInfo.HasFlag(ErrorInfo.ExpectedFailure))
		{
			Result = ScenarioResult.ExpectedFailure;
		}
		else
		{
			Result = ScenarioResult.UnexpectedFailure;
		}
		LatencyFailure = request.RequestBatch.GetMetrics<ResourceConsumptionMetrics>().WallClockTimeInMsec() > GetLatencyThreshold;
	}
}
