using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200209B RID: 8347
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSystemPerformanceCounterMonitor : SPSystemPerformanceMonitor
	{
		// Token: 0x17006259 RID: 25177
		// (get) Token: 0x0601483D RID: 84029 RVA: 0x007F13AE File Offset: 0x007EF5AE
		internal DateTime UpdateTime
		{
			get
			{
				if (this.m_SystemCounter != null)
				{
					return this.m_SystemCounter.UpdateTime;
				}
				return DateTime.MinValue;
			}
		}

		// Token: 0x1700625A RID: 25178
		// (get) Token: 0x0601483E RID: 84030 RVA: 0x007F13C9 File Offset: 0x007EF5C9
		public override object LastValue
		{
			get
			{
				return this.m_LastValue;
			}
		}

		// Token: 0x1700625B RID: 25179
		// (get) Token: 0x0601483F RID: 84031 RVA: 0x007F13D6 File Offset: 0x007EF5D6
		// (set) Token: 0x06014840 RID: 84032 RVA: 0x007F13DE File Offset: 0x007EF5DE
		internal SPHealthScoreCalculator HealthScoreCalculator
		{
			get
			{
				return this.m_HealthScoreCalculator;
			}
			set
			{
				this.m_HealthScoreCalculator = value;
			}
		}

		// Token: 0x1700625C RID: 25180
		// (get) Token: 0x06014841 RID: 84033 RVA: 0x007F13E8 File Offset: 0x007EF5E8
		internal int HealthScore
		{
			get
			{
				if (this.m_HealthScoreCalculator == null || !string.IsNullOrEmpty(this.m_CounterError))
				{
					return 0;
				}
				float num = (float)this.LastValue;
				return this.m_HealthScoreCalculator.CalculateScore((double)num);
			}
		}

		// Token: 0x1700625D RID: 25181
		// (get) Token: 0x06014842 RID: 84034 RVA: 0x007F1428 File Offset: 0x007EF628
		internal string RelativeInstance
		{
			get
			{
				string text = this.m_Instance;
				if (text != null)
				{
					if (this.m_Instance.Equals("PROCESS_NAME", StringComparison.InvariantCulture))
					{
						text = SPSecurity.ProcessName;
					}
					else if (this.m_Instance.Equals("IISSITE_NAME", StringComparison.InvariantCulture))
					{
						text = SPPerformanceCounterAgent.GetInstanceName();
					}
				}
				return text;
			}
		}

		// Token: 0x1700625E RID: 25182
		// (get) Token: 0x06014843 RID: 84035 RVA: 0x007F1474 File Offset: 0x007EF674
		internal SPPerformanceCounterMonitorInternal InternalCounter
		{
			get
			{
				return this.m_SystemCounter;
			}
		}

		// Token: 0x1700625F RID: 25183
		// (get) Token: 0x06014844 RID: 84036 RVA: 0x007F147C File Offset: 0x007EF67C
		public override string Computer
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_Computer))
				{
					this.m_Computer = Environment.MachineName;
				}
				return this.m_Computer;
			}
		}

		// Token: 0x17006260 RID: 25184
		// (get) Token: 0x06014845 RID: 84037 RVA: 0x007F149C File Offset: 0x007EF69C
		public string Category
		{
			get
			{
				return this.m_Object;
			}
		}

		// Token: 0x17006261 RID: 25185
		// (get) Token: 0x06014846 RID: 84038 RVA: 0x007F14A4 File Offset: 0x007EF6A4
		public string Counter
		{
			get
			{
				return this.m_Counter;
			}
		}

		// Token: 0x17006262 RID: 25186
		// (get) Token: 0x06014847 RID: 84039 RVA: 0x007F14AC File Offset: 0x007EF6AC
		public string CounterError
		{
			get
			{
				return this.m_CounterError;
			}
		}

		// Token: 0x17006263 RID: 25187
		// (get) Token: 0x06014848 RID: 84040 RVA: 0x007F14B4 File Offset: 0x007EF6B4
		public string Instance
		{
			get
			{
				return this.m_Instance;
			}
		}

		// Token: 0x17006264 RID: 25188
		// (get) Token: 0x06014849 RID: 84041 RVA: 0x007F14BC File Offset: 0x007EF6BC
		public override string Name
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_Name))
				{
					this.m_Name = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}\\{2}{3}{4}:", new object[]
					{
						this.m_Computer,
						this.m_Object,
						this.m_Counter,
						string.IsNullOrEmpty(this.RelativeInstance) ? string.Empty : "\\",
						this.RelativeInstance
					});
				}
				return this.m_Name;
			}
		}

		// Token: 0x17006265 RID: 25189
		// (get) Token: 0x0601484A RID: 84042 RVA: 0x007F153C File Offset: 0x007EF73C
		public override object Value
		{
			get
			{
				float num = 0f;
				if (this.m_SystemCounter != null)
				{
					try
					{
						if (this.m_SystemCounter.Instance == "*")
						{
							num = (float)this.m_SystemCounter.GetValueForSpecificInstance(this.RelativeInstance.ToUpperInvariant());
						}
						else
						{
							num = (float)this.m_SystemCounter.NextValue;
						}
						this.m_LastValue = num;
						this.m_CounterError = string.Empty;
						goto IL_00CE;
					}
					catch (Exception ex)
					{
						this.m_CounterError = ex.Message;
						goto IL_00CE;
					}
				}
				try
				{
					this.m_SystemCounter = SPPerformanceCounterMonitorInternal.Create(this.m_Computer, this.m_Object, this.m_Counter, this.RelativeInstance);
					num = (float)this.m_SystemCounter.NextValue;
					this.m_LastValue = num;
					this.m_CounterError = string.Empty;
				}
				catch (Exception ex2)
				{
					this.m_CounterError = ex2.Message;
				}
				IL_00CE:
				return num;
			}
		}

		// Token: 0x17006266 RID: 25190
		// (get) Token: 0x0601484B RID: 84043 RVA: 0x007F163C File Offset: 0x007EF83C
		public override string Description
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x17006267 RID: 25191
		// (get) Token: 0x0601484C RID: 84044 RVA: 0x007F1644 File Offset: 0x007EF844
		public override bool ValueIsExcessive
		{
			get
			{
				return this.HealthScore >= 10;
			}
		}

		// Token: 0x17006268 RID: 25192
		// (get) Token: 0x0601484D RID: 84045 RVA: 0x007F1653 File Offset: 0x007EF853
		public override string DiagnosticData
		{
			get
			{
				return this.ToString();
			}
		}

		// Token: 0x0601484E RID: 84046 RVA: 0x007F165B File Offset: 0x007EF85B
		public override int GetHashCode()
		{
			return this.Name.GetHashCode();
		}

		// Token: 0x0601484F RID: 84047 RVA: 0x007F1668 File Offset: 0x007EF868
		public override bool Equals(object obj)
		{
			bool flag = false;
			SPSystemPerformanceCounterMonitor spsystemPerformanceCounterMonitor = obj as SPSystemPerformanceCounterMonitor;
			if (spsystemPerformanceCounterMonitor != null)
			{
				flag = this.Name.Equals(spsystemPerformanceCounterMonitor.Name, StringComparison.OrdinalIgnoreCase);
			}
			return flag;
		}

		// Token: 0x06014850 RID: 84048 RVA: 0x007F1695 File Offset: 0x007EF895
		public override string RenderValueForWeb()
		{
			return SPEncode.ScriptEncode(SPEncode.HtmlEncode(this.Value.ToString()));
		}

		// Token: 0x06014851 RID: 84049 RVA: 0x007F16AC File Offset: 0x007EF8AC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}: {1} at {2}", new object[]
			{
				this.Name,
				this.LastValue,
				this.UpdateTime.ToLongTimeString()
			});
		}

		// Token: 0x06014852 RID: 84050 RVA: 0x007F16F4 File Offset: 0x007EF8F4
		private SPSystemPerformanceCounterMonitor()
		{
		}

		// Token: 0x06014853 RID: 84051 RVA: 0x007F1749 File Offset: 0x007EF949
		public SPSystemPerformanceCounterMonitor(string category, string counter)
			: this(category, counter, string.Empty)
		{
		}

		// Token: 0x06014854 RID: 84052 RVA: 0x007F1758 File Offset: 0x007EF958
		public SPSystemPerformanceCounterMonitor(string category, string counter, string instance)
			: this(Environment.MachineName, category, counter, instance)
		{
		}

		// Token: 0x06014855 RID: 84053 RVA: 0x007F1768 File Offset: 0x007EF968
		public SPSystemPerformanceCounterMonitor(string computer, string category, string counter, string instance)
		{
			if (category == null || counter == null)
			{
				throw new ArgumentNullException();
			}
			this.m_Computer = ((computer == null) ? Environment.MachineName : computer);
			this.m_Object = category;
			this.m_Counter = counter;
			this.m_Instance = ((instance == null) ? string.Empty : instance);
			try
			{
				this.m_SystemCounter = SPPerformanceCounterMonitorInternal.Create(this.m_Computer, this.m_Object, this.m_Counter, this.RelativeInstance);
			}
			catch (Exception ex)
			{
				this.m_CounterError = ex.Message;
				this.m_SystemCounter = null;
			}
		}

		// Token: 0x06014856 RID: 84054 RVA: 0x007F1848 File Offset: 0x007EFA48
		public SPSystemPerformanceCounterMonitor(string computer, string category, string counter, SPSystemPerformanceCounterRelativeInstance instanceEnum)
		{
			switch (instanceEnum)
			{
			case SPSystemPerformanceCounterRelativeInstance.RelativeProcess:
				this.m_Instance = "PROCESS_NAME";
				break;
			case SPSystemPerformanceCounterRelativeInstance.RelativeWebSite:
				this.m_Instance = "IISSITE_NAME";
				break;
			}
			this.m_SystemCounter = SPPerformanceCounterMonitorInternal.Create(this.m_Computer, this.m_Object, this.m_Counter, this.RelativeInstance);
		}

		// Token: 0x06014857 RID: 84055 RVA: 0x007F18EB File Offset: 0x007EFAEB
		public SPSystemPerformanceCounterMonitor(SPPerformanceMonitorCreationData creationData)
			: this(creationData.Category, creationData.Counter, creationData.Instance)
		{
		}

		// Token: 0x0400D66C RID: 54892
		internal const string s_PROCESS_NAME_KEY = "PROCESS_NAME";

		// Token: 0x0400D66D RID: 54893
		internal const string s_IISSITE_NAME_KEY = "IISSITE_NAME";

		// Token: 0x0400D66E RID: 54894
		private SPPerformanceCounterMonitorInternal m_SystemCounter;

		// Token: 0x0400D66F RID: 54895
		private string m_Instance = string.Empty;

		// Token: 0x0400D670 RID: 54896
		private string m_Object = string.Empty;

		// Token: 0x0400D671 RID: 54897
		private string m_Counter = string.Empty;

		// Token: 0x0400D672 RID: 54898
		private string m_Computer = string.Empty;

		// Token: 0x0400D673 RID: 54899
		private string m_Name = string.Empty;

		// Token: 0x0400D674 RID: 54900
		private float m_LastValue;

		// Token: 0x0400D675 RID: 54901
		private string m_CounterError = string.Empty;

		// Token: 0x0400D676 RID: 54902
		private SPHealthScoreCalculator m_HealthScoreCalculator;
	}
}
