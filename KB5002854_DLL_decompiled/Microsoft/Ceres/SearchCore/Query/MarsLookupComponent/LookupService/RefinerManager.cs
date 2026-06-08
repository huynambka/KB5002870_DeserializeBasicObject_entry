using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Tango;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal class RefinerManager : IRefinerManager, IDisposable
{
	private static readonly LogContext log = new LogContext(typeof(RefinerManager));

	private readonly TangoManager manager;

	private readonly Tango tango;

	private string aggrSpec;

	private IntPtr resultHandle = IntPtr.Zero;

	private List<RefinerResult> result;

	public RefinerManager(TangoManager manager)
	{
		this.manager = manager;
		tango = manager.Get();
	}

	public void Dispose()
	{
		if (resultHandle != IntPtr.Zero)
		{
			tango.FreeResultHandle(resultHandle);
		}
		manager.Return(tango);
	}

	public bool SetRefinerSpecs(IEnumerable<string> refinerSpecs)
	{
		if (refinerSpecs != null && refinerSpecs.Any())
		{
			string text = string.Join(",", refinerSpecs.ToArray());
			if (!tango.GetAggrSpec(text, ref aggrSpec, ref resultHandle))
			{
				ULS.SendTraceTag(2401177u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Error in query refiner specification.", new object[0]));
				return false;
			}
		}
		return true;
	}

	public string GetAggregationSpec()
	{
		return aggrSpec;
	}

	public bool SetAggregationData(IEnumerable<byte[]> data)
	{
		string text = aggrSpec;
		List<ProcessResult> source = default(List<ProcessResult>);
		if (!tango.ProcessAggrData(data.ToList(), ref text, ref source, resultHandle))
		{
			aggrSpec += text;
			return false;
		}
		IEnumerable<RefinerResult> source2 = source.Cast<ProcessResult>().Select(delegate(ProcessResult refiner)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			RefinerResult val = new RefinerResult();
			val.DisplayName = refiner.DisplayName;
			val.Entropy = refiner.Entropy;
			val.HitCount = refiner.HitCount;
			val.Max = refiner.Max;
			val.Min = refiner.Min;
			val.Mean = refiner.Mean;
			val.Modifier = refiner.Modifier;
			val.Name = refiner.Name;
			val.NonZeroCount = refiner.NonZeroCount;
			val.Ratio = refiner.Ratio;
			val.Score = refiner.Score;
			val.Sum = refiner.Sum;
			val.Type = refiner.Type;
			val.Entries = (IEnumerable<IRefinerEntry>)refiner.Entries.Cast<ProcessResultEntry>().Select(delegate(ProcessResultEntry entry)
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Expected O, but got Unknown
				RefinerEntry val2 = new RefinerEntry();
				val2.Name = entry.Name;
				val2.Modifier = entry.Modifier;
				val2.Count = entry.Count;
				return val2;
			});
			return val;
		});
		result = source2.ToList();
		return true;
	}

	public IList<RefinerResult> GetResults()
	{
		return result;
	}
}
