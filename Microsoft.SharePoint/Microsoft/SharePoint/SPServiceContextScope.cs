using System;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B77 RID: 2935
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class SPServiceContextScope : IDisposable
	{
		// Token: 0x06007CEE RID: 31982 RVA: 0x00393F16 File Offset: 0x00392116
		public SPServiceContextScope(SPServiceContext context)
		{
			if (null == context)
			{
				throw new ArgumentNullException("context");
			}
			this.PushContext(context);
		}

		// Token: 0x17002454 RID: 9300
		// (get) Token: 0x06007CEF RID: 31983 RVA: 0x00393F39 File Offset: 0x00392139
		internal SPServiceContext Context
		{
			get
			{
				return this.m_CurrentContext;
			}
		}

		// Token: 0x06007CF0 RID: 31984 RVA: 0x00393F41 File Offset: 0x00392141
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			this.PopContext();
		}

		// Token: 0x06007CF1 RID: 31985 RVA: 0x00393F4C File Offset: 0x0039214C
		private void PushContext(SPServiceContext context)
		{
			ULSTraceLevel ulstraceLevel = (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SiteSubscriptionContextLogging) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose);
			ULS.SendTraceTag(18412065U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ulstraceLevel, "SPServiceContextScope.PushContext: Current Context: SSID: '{0}'. CorrelationId: '{1}'. New context: SSID: '{2}'. CorrelationId: '{3}'.", new object[]
			{
				(this.m_CurrentContext != null && this.m_CurrentContext.SiteSubscriptionId != null) ? this.m_CurrentContext.SiteSubscriptionId.Id.ToString() : "N/A",
				(this.m_CurrentContext != null) ? this.m_CurrentContext.CorrelationId.ToString() : "N/A",
				(context != null && context.SiteSubscriptionId != null) ? context.SiteSubscriptionId.Id.ToString() : "N/A",
				(context != null) ? context.CorrelationId.ToString() : "N/A"
			});
			this.m_OriginalScope = SPServiceContextScope.CurrentScope;
			this.m_Thread = Thread.CurrentThread;
			this.m_CurrentContext = context;
			SPServiceContextScope.CurrentScope = this;
			if (Guid.Empty != this.m_CurrentContext.CorrelationId && this.m_CurrentContext.CorrelationId != ULS.CorrelationGet())
			{
				ULS.CorrelationStart(this.m_CurrentContext.CorrelationId);
				this.m_SetCorrelationId = true;
			}
		}

		// Token: 0x06007CF2 RID: 31986 RVA: 0x003940D0 File Offset: 0x003922D0
		private void PopContext()
		{
			if (Thread.CurrentThread != this.m_Thread)
			{
				ULS.SendTraceTag(18412066U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPServiceContextScope.PopContext: ServiceContextScopeDisposedOnDifferentThread.");
				throw new InvalidOperationException(SPResource.GetString("ServiceContextScopeDisposedOnDifferentThread", new object[0]));
			}
			if (this != SPServiceContextScope.CurrentScope)
			{
				ULS.SendTraceTag(18412067U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPServiceContextScope.PopContext: ServiceContextScopeDisposedOutOfOrder.");
				throw new InvalidOperationException(SPResource.GetString("ServiceContextScopeDisposedOutOfOrder", new object[0]));
			}
			if (this.m_CurrentContext != SPServiceContext.Current)
			{
				ULS.SendTraceTag(18412096U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPServiceContextScope.PopContext: ServiceContextDoesNotMatchScope.");
				throw new InvalidOperationException(SPResource.GetString("ServiceContextDoesNotMatchScope", new object[0]));
			}
			ULSTraceLevel ulstraceLevel = (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SiteSubscriptionContextLogging) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose);
			ULS.SendTraceTag(18412097U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ulstraceLevel, "SPServiceContextScope.PopContext: Current Context: SSID: '{0}'. CorrelationId: '{1}'.", new object[]
			{
				(this.m_CurrentContext != null && this.m_CurrentContext.SiteSubscriptionId != null) ? this.m_CurrentContext.SiteSubscriptionId.Id.ToString() : "N/A",
				(this.m_CurrentContext != null) ? this.m_CurrentContext.CorrelationId.ToString() : "N/A"
			});
			if (this.m_SetCorrelationId)
			{
				ULS.CorrelationEnd();
			}
			SPServiceContextScope.CurrentScope = this.m_OriginalScope;
		}

		// Token: 0x0400464B RID: 17995
		[ThreadStatic]
		internal static SPServiceContextScope CurrentScope;

		// Token: 0x0400464C RID: 17996
		private SPServiceContext m_CurrentContext;

		// Token: 0x0400464D RID: 17997
		private bool m_SetCorrelationId;

		// Token: 0x0400464E RID: 17998
		private Thread m_Thread;

		// Token: 0x0400464F RID: 17999
		private SPServiceContextScope m_OriginalScope;
	}
}
