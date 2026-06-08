using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020F8 RID: 8440
	internal sealed class SPWebPartEventTimeCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, IFlexibleMonitor
	{
		// Token: 0x1700634A RID: 25418
		// (get) Token: 0x06014B69 RID: 84841 RVA: 0x007FF6D9 File Offset: 0x007FD8D9
		public string Name
		{
			get
			{
				return SPWebPartEventTimeCounter.s_Name;
			}
		}

		// Token: 0x1700634B RID: 25419
		// (get) Token: 0x06014B6A RID: 84842 RVA: 0x007FF6E0 File Offset: 0x007FD8E0
		public object Value
		{
			get
			{
				return this.m_Events.Count;
			}
		}

		// Token: 0x1700634C RID: 25420
		// (get) Token: 0x06014B6B RID: 84843 RVA: 0x007FF6F2 File Offset: 0x007FD8F2
		public string ValueFieldName
		{
			get
			{
				return "WebPartEventCount";
			}
		}

		// Token: 0x1700634D RID: 25421
		// (get) Token: 0x06014B6C RID: 84844 RVA: 0x007FF6F9 File Offset: 0x007FD8F9
		public TimeSpan ElapsedTime
		{
			get
			{
				return this.m_Stopwatch.Elapsed;
			}
		}

		// Token: 0x1700634E RID: 25422
		// (get) Token: 0x06014B6D RID: 84845 RVA: 0x007FF706 File Offset: 0x007FD906
		public string Description
		{
			get
			{
				return SPResource.GetString(SPGlobal.ServerCulture, "SPWebPartEventTimeCounterDescription", new object[0]);
			}
		}

		// Token: 0x1700634F RID: 25423
		// (get) Token: 0x06014B6E RID: 84846 RVA: 0x007FF71D File Offset: 0x007FD91D
		public bool ValueIsExcessive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06014B6F RID: 84847 RVA: 0x007FF720 File Offset: 0x007FD920
		public SPWebPartEventTimeCounter()
		{
			this.m_Stopwatch.Start();
		}

		// Token: 0x06014B70 RID: 84848 RVA: 0x007FF749 File Offset: 0x007FD949
		public void Dispose()
		{
			this.m_Stopwatch.Stop();
		}

		// Token: 0x06014B71 RID: 84849 RVA: 0x007FF758 File Offset: 0x007FD958
		public string RenderValueForLog()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPWebPartEventTimeCounter.Event @event in this.m_Events)
			{
				stringBuilder.AppendLine(@event.ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06014B72 RID: 84850 RVA: 0x007FF7C0 File Offset: 0x007FD9C0
		public void RecordEvent(string name)
		{
			this.m_Events.Add(new SPWebPartEventTimeCounter.Event(name, (double)this.m_Stopwatch.ElapsedTicks / SPWebPartEventTimeCounter.s_TicksPerMillisecond));
		}

		// Token: 0x06014B73 RID: 84851 RVA: 0x007FF7E5 File Offset: 0x007FD9E5
		public void Reset()
		{
			this.m_Stopwatch.Reset();
			this.m_Stopwatch.Start();
		}

		// Token: 0x06014B74 RID: 84852 RVA: 0x007FF800 File Offset: 0x007FDA00
		public string RenderValueForWeb()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<table>");
			foreach (SPWebPartEventTimeCounter.Event @event in this.m_Events)
			{
				stringBuilder.Append("<tr><td>");
				stringBuilder.Append(SPEncode.HtmlEncode(@event.Name));
				stringBuilder.Append("</td><td>");
				stringBuilder.Append(SPEncode.HtmlEncode(string.Format(SPGlobal.ServerCulture, "+{0:0.00} ms", new object[] { @event.ElapsedTime })));
				stringBuilder.Append("</td></tr>");
			}
			stringBuilder.Append("</table>");
			return stringBuilder.ToString();
		}

		// Token: 0x06014B75 RID: 84853 RVA: 0x007FF8D8 File Offset: 0x007FDAD8
		public static SPWebPartEventTimeCounter FindWebPartsEventTimeCounter()
		{
			SPWebPartEventTimeCounter spwebPartEventTimeCounter = null;
			for (SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current; spmonitoredScope != null; spmonitoredScope = spmonitoredScope.Parent)
			{
				spwebPartEventTimeCounter = spmonitoredScope.GetMonitor<SPWebPartEventTimeCounter>();
				if (spwebPartEventTimeCounter != null)
				{
					break;
				}
			}
			return spwebPartEventTimeCounter;
		}

		// Token: 0x0400D7C2 RID: 55234
		private Stopwatch m_Stopwatch = new Stopwatch();

		// Token: 0x0400D7C3 RID: 55235
		private List<SPWebPartEventTimeCounter.Event> m_Events = new List<SPWebPartEventTimeCounter.Event>();

		// Token: 0x0400D7C4 RID: 55236
		internal static double s_TicksPerMillisecond = (double)Stopwatch.Frequency / 1000.0;

		// Token: 0x0400D7C5 RID: 55237
		private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPWebPartEventOffsetSectionName", new object[0]);

		// Token: 0x020020F9 RID: 8441
		public class Event
		{
			// Token: 0x17006350 RID: 25424
			// (get) Token: 0x06014B77 RID: 84855 RVA: 0x007FF935 File Offset: 0x007FDB35
			public string Name
			{
				get
				{
					return this.m_Name;
				}
			}

			// Token: 0x17006351 RID: 25425
			// (get) Token: 0x06014B78 RID: 84856 RVA: 0x007FF93D File Offset: 0x007FDB3D
			public double ElapsedTime
			{
				get
				{
					return this.m_ElapsedTime;
				}
			}

			// Token: 0x06014B79 RID: 84857 RVA: 0x007FF945 File Offset: 0x007FDB45
			public Event(string name, double elapsedTime)
			{
				this.m_Name = name;
				this.m_ElapsedTime = elapsedTime;
			}

			// Token: 0x06014B7A RID: 84858 RVA: 0x007FF95C File Offset: 0x007FDB5C
			public override string ToString()
			{
				return string.Format(CultureInfo.InvariantCulture, "{0}\t+{1:0.00} ms", new object[] { this.Name, this.ElapsedTime });
			}

			// Token: 0x0400D7C6 RID: 55238
			private string m_Name;

			// Token: 0x0400D7C7 RID: 55239
			private double m_ElapsedTime;
		}
	}
}
