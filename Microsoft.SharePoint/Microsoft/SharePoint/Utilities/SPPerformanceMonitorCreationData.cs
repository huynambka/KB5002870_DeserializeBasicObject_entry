using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200204E RID: 8270
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPPerformanceMonitorCreationData : SPAutoSerializingObject
	{
		// Token: 0x170061A4 RID: 24996
		// (get) Token: 0x06014591 RID: 83345 RVA: 0x007DF951 File Offset: 0x007DDB51
		public string Category
		{
			get
			{
				return this.m_Category;
			}
		}

		// Token: 0x170061A5 RID: 24997
		// (get) Token: 0x06014592 RID: 83346 RVA: 0x007DF959 File Offset: 0x007DDB59
		public string Counter
		{
			get
			{
				return this.m_Counter;
			}
		}

		// Token: 0x170061A6 RID: 24998
		// (get) Token: 0x06014593 RID: 83347 RVA: 0x007DF961 File Offset: 0x007DDB61
		public string Instance
		{
			get
			{
				return this.m_Instance;
			}
		}

		// Token: 0x170061A7 RID: 24999
		// (get) Token: 0x06014594 RID: 83348 RVA: 0x007DF969 File Offset: 0x007DDB69
		// (set) Token: 0x06014595 RID: 83349 RVA: 0x007DF971 File Offset: 0x007DDB71
		public SPHealthScoreCalculator AssociatedHealthScoreCalculator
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

		// Token: 0x06014596 RID: 83350 RVA: 0x007DF97A File Offset: 0x007DDB7A
		public SPPerformanceMonitorCreationData()
		{
		}

		// Token: 0x06014597 RID: 83351 RVA: 0x007DF9A4 File Offset: 0x007DDBA4
		public SPPerformanceMonitorCreationData(string category, string counter, string instance, SPHealthScoreCalculator calculator)
		{
			this.m_Category = category;
			this.m_Counter = counter;
			this.m_Instance = instance;
			this.m_HealthScoreCalculator = calculator;
		}

		// Token: 0x06014598 RID: 83352 RVA: 0x007DF9F8 File Offset: 0x007DDBF8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "Category:{0}\tCounter:{1}\tInstance:{2}{3}", new object[]
			{
				this.Category,
				this.Counter,
				this.Instance,
				Environment.NewLine
			});
		}

		// Token: 0x0400D506 RID: 54534
		[Persisted]
		private string m_Category = string.Empty;

		// Token: 0x0400D507 RID: 54535
		[Persisted]
		private string m_Counter = string.Empty;

		// Token: 0x0400D508 RID: 54536
		[Persisted]
		private string m_Instance = string.Empty;

		// Token: 0x0400D509 RID: 54537
		[Persisted]
		private SPHealthScoreCalculator m_HealthScoreCalculator;
	}
}
