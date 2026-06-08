using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint;

internal class SPAggregateResourceTally
{
	private class OldThreadState : IDisposable, IClose
	{
		private SPAggregateResourceTally m_artPrior;

		internal OldThreadState(SPAggregateResourceTally art)
		{
			m_artPrior = Current;
			if (art != null)
			{
				Current = art;
			}
		}

		void IDisposable.Dispose()
		{
			Current = m_artPrior;
		}

		void IClose.Close()
		{
			((IDisposable)this).Dispose();
		}
	}

	private const string c_ContextId = "VTI_AGGREGATERESOURCETALLY";

	[ThreadStatic]
	private static SPAggregateResourceTally s_artCurrent;

	private static ConcurrentDictionary<Guid, SPAggregateResourceTally> s_registeredAggregateTallies = new ConcurrentDictionary<Guid, SPAggregateResourceTally>();

	private Guid m_id;

	private int m_registrationCount;

	private List<SPResourceTally>[] m_tallies;

	private string m_throttlingCategory;

	internal static SPAggregateResourceTally Current
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return s_artCurrent;
			}
			return current.Items["VTI_AGGREGATERESOURCETALLY"] as SPAggregateResourceTally;
		}
		private set
		{
			HttpContext current = HttpContext.Current;
			SPAggregateResourceTally sPAggregateResourceTally;
			if (current == null)
			{
				sPAggregateResourceTally = s_artCurrent;
				s_artCurrent = value;
			}
			else
			{
				sPAggregateResourceTally = current.Items["VTI_AGGREGATERESOURCETALLY"] as SPAggregateResourceTally;
				current.Items["VTI_AGGREGATERESOURCETALLY"] = value;
			}
			value?.Register();
			sPAggregateResourceTally?.Unregister();
		}
	}

	internal static IClose EstablishExistingString(string s)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPAggregateResourceTally tally = FromStringReference(s);
		return (IClose)EstablishExisting(tally);
	}

	internal static IDisposable EstablishExisting(SPAggregateResourceTally tally)
	{
		return new OldThreadState(tally);
	}

	internal static IDisposable EstablishNew(HttpContext context)
	{
		SPAggregateResourceTally tally = new SPAggregateResourceTally(context);
		return EstablishExisting(tally);
	}

	internal static void CheckCurrent(SPResourceKind kind, int value)
	{
		SPAggregateResourceTally current = Current;
		if (current != null)
		{
			current.Check(kind, value);
		}
		else
		{
			ULS.SendTraceTag(1394688u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "No SPAggregateResourceTally associated with thread.");
		}
	}

	internal static SPResourceTallySnapshot CheckCurrentButDoNotThrow(SPResourceKind kind, int value)
	{
		SPAggregateResourceTally current = Current;
		if (current != null)
		{
			return current.CheckButDoNotThrow(kind, value);
		}
		ULS.SendTraceTag(34939615u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "No SPAggregateResourceTally associated with thread.");
		return null;
	}

	internal static void ChargeCurrent(SPResourceKind kind, int value)
	{
		SPAggregateResourceTally current = Current;
		if (current != null)
		{
			current.Charge(kind, value);
		}
		else
		{
			ULS.SendTraceTag(1394689u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "No SPAggregateResourceTally associated with thread.");
		}
	}

	internal static void ChargeCurrentWithTruncation(SPResourceKind kind, long value)
	{
		int value2 = (int)((value > int.MaxValue) ? int.MaxValue : value);
		ChargeCurrent(kind, value2);
	}

	private SPAggregateResourceTally(HttpContext context)
	{
		m_id = Guid.NewGuid();
		m_registrationCount = 0;
		m_throttlingCategory = SPResourceThrottlingCategory.GetThrottlingCategory(context);
		m_tallies = new List<SPResourceTally>[18];
		for (int i = 0; i < 18; i++)
		{
			m_tallies[i] = new List<SPResourceTally>();
		}
	}

	internal void Add(SPResourceTally tally)
	{
		m_tallies[(int)tally.ResourceKind].Add(tally);
	}

	internal void Charge(SPResourceKind kind, int value)
	{
		for (int i = 0; i < m_tallies[(int)kind].Count; i++)
		{
			SPResourceTally sPResourceTally = m_tallies[(int)kind][i];
			sPResourceTally.Charge(value);
		}
	}

	private void Check(SPResourceKind kind, int value)
	{
		for (int i = 0; i < m_tallies[(int)kind].Count; i++)
		{
			SPResourceTally sPResourceTally = m_tallies[(int)kind][i];
			sPResourceTally.Check(value, m_throttlingCategory);
		}
	}

	private SPResourceTallySnapshot CheckButDoNotThrow(SPResourceKind kind, int value)
	{
		for (int i = 0; i < m_tallies[(int)kind].Count; i++)
		{
			SPResourceTally sPResourceTally = m_tallies[(int)kind][i];
			SPResourceTallySnapshot sPResourceTallySnapshot = sPResourceTally.CheckButDoNotThrow(value, m_throttlingCategory);
			if (sPResourceTallySnapshot != null)
			{
				return sPResourceTallySnapshot;
			}
		}
		return null;
	}

	internal string ReferenceAsString()
	{
		return m_id.ToString("N");
	}

	internal static SPAggregateResourceTally FromStringReference(string s)
	{
		SPAggregateResourceTally value = null;
		if (!Guid.TryParseExact(s, "N", out var result))
		{
			ULS.SendTraceTag(1394690u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Invalid SPAggregateResourceTally reference name: {0}", s);
		}
		else if (!s_registeredAggregateTallies.TryGetValue(result, out value))
		{
			ULS.SendTraceTag(1394691u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Unregistered SPAggregateResourceTally reference used: {0}", s);
		}
		return value;
	}

	internal void Register()
	{
		int num = Interlocked.Increment(ref m_registrationCount);
		if (num == 1)
		{
			s_registeredAggregateTallies.TryAdd(m_id, this);
		}
	}

	internal void Unregister()
	{
		if (Interlocked.Decrement(ref m_registrationCount) == 0)
		{
			s_registeredAggregateTallies.TryRemove(m_id, out var _);
		}
	}
}
