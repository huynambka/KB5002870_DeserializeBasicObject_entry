using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DEA RID: 7658
	internal class SPAggregateResourceTally
	{
		// Token: 0x17005B41 RID: 23361
		// (get) Token: 0x06012E9A RID: 77466 RVA: 0x007472A8 File Offset: 0x007454A8
		// (set) Token: 0x06012E9B RID: 77467 RVA: 0x007472DC File Offset: 0x007454DC
		internal static SPAggregateResourceTally Current
		{
			get
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext == null)
				{
					return SPAggregateResourceTally.s_artCurrent;
				}
				return httpContext.Items["VTI_AGGREGATERESOURCETALLY"] as SPAggregateResourceTally;
			}
			private set
			{
				HttpContext httpContext = HttpContext.Current;
				SPAggregateResourceTally spaggregateResourceTally;
				if (httpContext == null)
				{
					spaggregateResourceTally = SPAggregateResourceTally.s_artCurrent;
					SPAggregateResourceTally.s_artCurrent = value;
				}
				else
				{
					spaggregateResourceTally = httpContext.Items["VTI_AGGREGATERESOURCETALLY"] as SPAggregateResourceTally;
					httpContext.Items["VTI_AGGREGATERESOURCETALLY"] = value;
				}
				if (value != null)
				{
					value.Register();
				}
				if (spaggregateResourceTally != null)
				{
					spaggregateResourceTally.Unregister();
				}
			}
		}

		// Token: 0x06012E9C RID: 77468 RVA: 0x0074733C File Offset: 0x0074553C
		internal static IClose EstablishExistingString(string s)
		{
			SPAggregateResourceTally spaggregateResourceTally = SPAggregateResourceTally.FromStringReference(s);
			return (IClose)SPAggregateResourceTally.EstablishExisting(spaggregateResourceTally);
		}

		// Token: 0x06012E9D RID: 77469 RVA: 0x0074735C File Offset: 0x0074555C
		internal static IDisposable EstablishExisting(SPAggregateResourceTally tally)
		{
			return new SPAggregateResourceTally.OldThreadState(tally);
		}

		// Token: 0x06012E9E RID: 77470 RVA: 0x00747374 File Offset: 0x00745574
		internal static IDisposable EstablishNew(HttpContext context)
		{
			SPAggregateResourceTally spaggregateResourceTally = new SPAggregateResourceTally(context);
			return SPAggregateResourceTally.EstablishExisting(spaggregateResourceTally);
		}

		// Token: 0x06012E9F RID: 77471 RVA: 0x00747390 File Offset: 0x00745590
		internal static void CheckCurrent(SPResourceKind kind, int value)
		{
			SPAggregateResourceTally spaggregateResourceTally = SPAggregateResourceTally.Current;
			if (spaggregateResourceTally != null)
			{
				spaggregateResourceTally.Check(kind, value);
				return;
			}
			ULS.SendTraceTag(1394688U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "No SPAggregateResourceTally associated with thread.");
		}

		// Token: 0x06012EA0 RID: 77472 RVA: 0x007473C8 File Offset: 0x007455C8
		internal static SPResourceTallySnapshot CheckCurrentButDoNotThrow(SPResourceKind kind, int value)
		{
			SPAggregateResourceTally spaggregateResourceTally = SPAggregateResourceTally.Current;
			if (spaggregateResourceTally != null)
			{
				return spaggregateResourceTally.CheckButDoNotThrow(kind, value);
			}
			ULS.SendTraceTag(34939615U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "No SPAggregateResourceTally associated with thread.");
			return null;
		}

		// Token: 0x06012EA1 RID: 77473 RVA: 0x00747404 File Offset: 0x00745604
		internal static void ChargeCurrent(SPResourceKind kind, int value)
		{
			SPAggregateResourceTally spaggregateResourceTally = SPAggregateResourceTally.Current;
			if (spaggregateResourceTally != null)
			{
				spaggregateResourceTally.Charge(kind, value);
				return;
			}
			ULS.SendTraceTag(1394689U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "No SPAggregateResourceTally associated with thread.");
		}

		// Token: 0x06012EA2 RID: 77474 RVA: 0x0074743C File Offset: 0x0074563C
		internal static void ChargeCurrentWithTruncation(SPResourceKind kind, long value)
		{
			int num = ((value > 2147483647L) ? int.MaxValue : ((int)value));
			SPAggregateResourceTally.ChargeCurrent(kind, num);
		}

		// Token: 0x06012EA3 RID: 77475 RVA: 0x00747464 File Offset: 0x00745664
		private SPAggregateResourceTally(HttpContext context)
		{
			this.m_id = Guid.NewGuid();
			this.m_registrationCount = 0;
			this.m_throttlingCategory = SPResourceThrottlingCategory.GetThrottlingCategory(context);
			this.m_tallies = new List<SPResourceTally>[18];
			for (int i = 0; i < 18; i++)
			{
				this.m_tallies[i] = new List<SPResourceTally>();
			}
		}

		// Token: 0x06012EA4 RID: 77476 RVA: 0x007474BC File Offset: 0x007456BC
		internal void Add(SPResourceTally tally)
		{
			this.m_tallies[(int)tally.ResourceKind].Add(tally);
		}

		// Token: 0x06012EA5 RID: 77477 RVA: 0x007474D4 File Offset: 0x007456D4
		internal void Charge(SPResourceKind kind, int value)
		{
			for (int i = 0; i < this.m_tallies[(int)kind].Count; i++)
			{
				SPResourceTally spresourceTally = this.m_tallies[(int)kind][i];
				spresourceTally.Charge(value);
			}
		}

		// Token: 0x06012EA6 RID: 77478 RVA: 0x00747510 File Offset: 0x00745710
		private void Check(SPResourceKind kind, int value)
		{
			for (int i = 0; i < this.m_tallies[(int)kind].Count; i++)
			{
				SPResourceTally spresourceTally = this.m_tallies[(int)kind][i];
				spresourceTally.Check(value, this.m_throttlingCategory);
			}
		}

		// Token: 0x06012EA7 RID: 77479 RVA: 0x00747554 File Offset: 0x00745754
		private SPResourceTallySnapshot CheckButDoNotThrow(SPResourceKind kind, int value)
		{
			for (int i = 0; i < this.m_tallies[(int)kind].Count; i++)
			{
				SPResourceTally spresourceTally = this.m_tallies[(int)kind][i];
				SPResourceTallySnapshot spresourceTallySnapshot = spresourceTally.CheckButDoNotThrow(value, this.m_throttlingCategory);
				if (spresourceTallySnapshot != null)
				{
					return spresourceTallySnapshot;
				}
			}
			return null;
		}

		// Token: 0x06012EA8 RID: 77480 RVA: 0x0074759C File Offset: 0x0074579C
		internal string ReferenceAsString()
		{
			return this.m_id.ToString("N");
		}

		// Token: 0x06012EA9 RID: 77481 RVA: 0x007475B0 File Offset: 0x007457B0
		internal static SPAggregateResourceTally FromStringReference(string s)
		{
			SPAggregateResourceTally spaggregateResourceTally = null;
			Guid guid;
			if (!Guid.TryParseExact(s, "N", out guid))
			{
				ULS.SendTraceTag(1394690U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Invalid SPAggregateResourceTally reference name: {0}", new object[] { s });
			}
			else if (!SPAggregateResourceTally.s_registeredAggregateTallies.TryGetValue(guid, out spaggregateResourceTally))
			{
				ULS.SendTraceTag(1394691U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Unregistered SPAggregateResourceTally reference used: {0}", new object[] { s });
			}
			return spaggregateResourceTally;
		}

		// Token: 0x06012EAA RID: 77482 RVA: 0x00747624 File Offset: 0x00745824
		internal void Register()
		{
			int num = Interlocked.Increment(ref this.m_registrationCount);
			if (num == 1)
			{
				SPAggregateResourceTally.s_registeredAggregateTallies.TryAdd(this.m_id, this);
			}
		}

		// Token: 0x06012EAB RID: 77483 RVA: 0x00747654 File Offset: 0x00745854
		internal void Unregister()
		{
			if (Interlocked.Decrement(ref this.m_registrationCount) == 0)
			{
				SPAggregateResourceTally spaggregateResourceTally;
				SPAggregateResourceTally.s_registeredAggregateTallies.TryRemove(this.m_id, out spaggregateResourceTally);
			}
		}

		// Token: 0x0400C64D RID: 50765
		private const string c_ContextId = "VTI_AGGREGATERESOURCETALLY";

		// Token: 0x0400C64E RID: 50766
		[ThreadStatic]
		private static SPAggregateResourceTally s_artCurrent;

		// Token: 0x0400C64F RID: 50767
		private static ConcurrentDictionary<Guid, SPAggregateResourceTally> s_registeredAggregateTallies = new ConcurrentDictionary<Guid, SPAggregateResourceTally>();

		// Token: 0x0400C650 RID: 50768
		private Guid m_id;

		// Token: 0x0400C651 RID: 50769
		private int m_registrationCount;

		// Token: 0x0400C652 RID: 50770
		private List<SPResourceTally>[] m_tallies;

		// Token: 0x0400C653 RID: 50771
		private string m_throttlingCategory;

		// Token: 0x02001DEB RID: 7659
		private class OldThreadState : IDisposable, IClose
		{
			// Token: 0x06012EAD RID: 77485 RVA: 0x0074768F File Offset: 0x0074588F
			internal OldThreadState(SPAggregateResourceTally art)
			{
				this.m_artPrior = SPAggregateResourceTally.Current;
				if (art != null)
				{
					SPAggregateResourceTally.Current = art;
				}
			}

			// Token: 0x06012EAE RID: 77486 RVA: 0x007476AB File Offset: 0x007458AB
			void IDisposable.Dispose()
			{
				SPAggregateResourceTally.Current = this.m_artPrior;
			}

			// Token: 0x06012EAF RID: 77487 RVA: 0x007476B8 File Offset: 0x007458B8
			void IClose.Close()
			{
				((IDisposable)this).Dispose();
			}

			// Token: 0x0400C654 RID: 50772
			private SPAggregateResourceTally m_artPrior;
		}
	}
}
