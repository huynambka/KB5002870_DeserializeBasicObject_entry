using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200207C RID: 8316
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPSystemPerformanceMonitor : ISPPerformanceMonitor
	{
		// Token: 0x17006207 RID: 25095
		// (get) Token: 0x06014725 RID: 83749
		public abstract string Computer { get; }

		// Token: 0x17006208 RID: 25096
		// (get) Token: 0x06014726 RID: 83750
		public abstract string DiagnosticData { get; }

		// Token: 0x17006209 RID: 25097
		// (get) Token: 0x06014727 RID: 83751
		public abstract string Name { get; }

		// Token: 0x1700620A RID: 25098
		// (get) Token: 0x06014728 RID: 83752
		public abstract string Description { get; }

		// Token: 0x1700620B RID: 25099
		// (get) Token: 0x06014729 RID: 83753
		public abstract object Value { get; }

		// Token: 0x1700620C RID: 25100
		// (get) Token: 0x0601472A RID: 83754
		public abstract object LastValue { get; }

		// Token: 0x1700620D RID: 25101
		// (get) Token: 0x0601472B RID: 83755
		public abstract bool ValueIsExcessive { get; }

		// Token: 0x0601472C RID: 83756
		public abstract string RenderValueForWeb();

		// Token: 0x0601472D RID: 83757 RVA: 0x007EB2A8 File Offset: 0x007E94A8
		internal T GetDiagnosticDataProvider<T>() where T : SPDiagnosticDataProvider
		{
			return this.m_DiagnosticDataProviders[typeof(T)] as T;
		}

		// Token: 0x0601472E RID: 83758 RVA: 0x007EB2C9 File Offset: 0x007E94C9
		internal void AddDiagnosticDataProvider(SPDiagnosticDataProvider provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider is null");
			}
			this.m_DiagnosticDataProviders[provider.GetType()] = provider;
		}

		// Token: 0x0400D5CA RID: 54730
		private Dictionary<Type, SPDiagnosticDataProvider> m_DiagnosticDataProviders = new Dictionary<Type, SPDiagnosticDataProvider>();
	}
}
