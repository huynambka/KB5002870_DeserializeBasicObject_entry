using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.Common.Utils.Concurrent.Reactor;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.Ceres.SearchCore.Tango;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal sealed class TangoManager
{
	private sealed class ReferenceCounter
	{
		private int count = 1;

		public void Increment()
		{
			Interlocked.Increment(ref count);
		}

		public int Decrement()
		{
			return Interlocked.Decrement(ref count);
		}
	}

	private static readonly LogContext log;

	private readonly CopyOnWriteWrapper<Tango> tangoHolder = new CopyOnWriteWrapper<Tango>((Tango)null, (Func<Tango, Tango>)((Tango tango) => new Tango()));

	private readonly IReactor<Tango> tangoDisposer = (IReactor<Tango>)(object)new Reactor<Tango>((Action<Tango>)DisposeTango, (Action<Tango, Exception>)DisposeTangoFailed, (IReactorQueue<Tango>)(object)new FifoReactorQueue<Tango>(), (IReactorPolicy<Tango>)(object)new SingleWorkerReactorPolicy<Tango>());

	private readonly ConcurrentDictionary<Tango, ReferenceCounter> referenceCounters = new ConcurrentDictionary<Tango, ReferenceCounter>();

	private static readonly IDictionary<IndexSystemFieldType, string> fieldTypeToTangoType;

	private static void DisposeTango(Tango tango)
	{
		tango.Dispose();
	}

	private static void DisposeTangoFailed(Tango tango, Exception exception)
	{
		ULS.SendTraceTag(2401178u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Tango dispose failed: " + Logs.ExceptionInfo(exception), new object[0]));
	}

	public Tango Get()
	{
		Tango val = tangoHolder.Read();
		IncrementReferenceCount(val);
		return val;
	}

	public void Return(Tango tango)
	{
		DecrementReferenceCount(tango);
	}

	private void IncrementReferenceCount(Tango tango)
	{
		if (referenceCounters.TryGetValue(tango, out var value))
		{
			value.Increment();
			return;
		}
		throw new InvalidOperationException("Cannot increment reference count for unknown tango.");
	}

	private void DecrementReferenceCount(Tango tango)
	{
		if (referenceCounters.TryGetValue(tango, out var value))
		{
			if (value.Decrement() == 0)
			{
				referenceCounters.TryRemove(tango, out value);
				tangoDisposer.RunAsync(tango);
			}
			return;
		}
		throw new InvalidOperationException("Cannot decrement reference count for unknown tango.");
	}

	public void SchemaUpdated(ISchemaCatalog schemaCatalog)
	{
		int schemaId = schemaCatalog.GetSchemaId(Guid.Empty, (string)null);
		string indexSystemName = schemaCatalog.GetIndexSystem(schemaId);
		IEnumerable<IndexSystemField> source = schemaCatalog.GetAllIndexFields(indexSystemName, (string)null) ?? Enumerable.Empty<IndexSystemField>();
		IEnumerable<RefinerListEntry> fields = source.Where((IndexSystemField field) => field != null && field.Refiner != null && (int)field.Refiner.Type == 0).Select((Func<IndexSystemField, RefinerListEntry>)((IndexSystemField field) => new RefinerListEntry
		{
			_name = schemaCatalog.GetFieldName(indexSystemName, field.Pid),
			_type = fieldTypeToTangoType[field.Type],
			_anchoring = AnchorToString(field.Refiner.Anchoring),
			_cutoffMaxBuckets = field.Refiner.CutoffMaxBuckets,
			_divisor = field.Refiner.Divisor,
			_intervals = field.Refiner.Intervals,
			_resolution = field.Refiner.Resolution,
			_precision = field.Decimals
		}));
		Tango val = tangoHolder.Write((Action<Tango>)delegate(Tango tango)
		{
			tango.Initialize(fields.ToList());
			if (!referenceCounters.TryAdd(tango, new ReferenceCounter()))
			{
				throw new InvalidOperationException("Newly created tango allready exists.");
			}
		});
		if (val != null)
		{
			DecrementReferenceCount(val);
		}
	}

	static TangoManager()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		log = new LogContext(typeof(TangoManager));
		fieldTypeToTangoType = new Dictionary<IndexSystemFieldType, string>
		{
			{
				(IndexSystemFieldType)1,
				((object)(IndexSystemFieldType)1).ToString().ToLowerInvariant()
			},
			{
				(IndexSystemFieldType)2,
				((object)(IndexSystemFieldType)2).ToString().ToLowerInvariant()
			},
			{
				(IndexSystemFieldType)3,
				((object)(IndexSystemFieldType)3).ToString().ToLowerInvariant()
			},
			{
				(IndexSystemFieldType)4,
				((object)(IndexSystemFieldType)4).ToString().ToLowerInvariant()
			},
			{
				(IndexSystemFieldType)5,
				((object)(IndexSystemFieldType)5).ToString().ToLowerInvariant()
			},
			{
				(IndexSystemFieldType)6,
				((object)(IndexSystemFieldType)1).ToString().ToLowerInvariant()
			},
			{
				(IndexSystemFieldType)7,
				((object)(IndexSystemFieldType)1).ToString().ToLowerInvariant()
			}
		};
	}

	private static string AnchorToString(IndexSystemRefinerAnchoring anchor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected I4, but got Unknown
		return (anchor - 1) switch
		{
			0 => "none", 
			1 => "complete", 
			2 => "prefix", 
			3 => "suffix", 
			_ => string.Empty, 
		};
	}
}
