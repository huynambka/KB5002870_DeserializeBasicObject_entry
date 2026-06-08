using System;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class SPServiceContextScope : IDisposable
{
	[ThreadStatic]
	internal static SPServiceContextScope CurrentScope;

	private SPServiceContext m_CurrentContext;

	private bool m_SetCorrelationId;

	private Thread m_Thread;

	private SPServiceContextScope m_OriginalScope;

	internal SPServiceContext Context => m_CurrentContext;

	public SPServiceContextScope(SPServiceContext context)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		PushContext(context);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		PopContext();
	}

	private void PushContext(SPServiceContext context)
	{
		ULSTraceLevel level = (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SiteSubscriptionContextLogging) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose);
		ULS.SendTraceTag(18412065u, ULSCat.msoulscat_WSS_ClaimsAuthentication, level, "SPServiceContextScope.PushContext: Current Context: SSID: '{0}'. CorrelationId: '{1}'. New context: SSID: '{2}'. CorrelationId: '{3}'.", (m_CurrentContext != null && m_CurrentContext.SiteSubscriptionId != null) ? m_CurrentContext.SiteSubscriptionId.Id.ToString() : "N/A", (m_CurrentContext != null) ? m_CurrentContext.CorrelationId.ToString() : "N/A", (context != null && context.SiteSubscriptionId != null) ? context.SiteSubscriptionId.Id.ToString() : "N/A", (context != null) ? context.CorrelationId.ToString() : "N/A");
		m_OriginalScope = CurrentScope;
		m_Thread = Thread.CurrentThread;
		m_CurrentContext = context;
		CurrentScope = this;
		if (Guid.Empty != m_CurrentContext.CorrelationId && m_CurrentContext.CorrelationId != ULS.CorrelationGet())
		{
			ULS.CorrelationStart(m_CurrentContext.CorrelationId);
			m_SetCorrelationId = true;
		}
	}

	private void PopContext()
	{
		if (Thread.CurrentThread != m_Thread)
		{
			ULS.SendTraceTag(18412066u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPServiceContextScope.PopContext: ServiceContextScopeDisposedOnDifferentThread.");
			throw new InvalidOperationException(SPResource.GetString("ServiceContextScopeDisposedOnDifferentThread"));
		}
		if (this != CurrentScope)
		{
			ULS.SendTraceTag(18412067u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPServiceContextScope.PopContext: ServiceContextScopeDisposedOutOfOrder.");
			throw new InvalidOperationException(SPResource.GetString("ServiceContextScopeDisposedOutOfOrder"));
		}
		if (m_CurrentContext != SPServiceContext.Current)
		{
			ULS.SendTraceTag(18412096u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPServiceContextScope.PopContext: ServiceContextDoesNotMatchScope.");
			throw new InvalidOperationException(SPResource.GetString("ServiceContextDoesNotMatchScope"));
		}
		ULSTraceLevel level = (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SiteSubscriptionContextLogging) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose);
		ULS.SendTraceTag(18412097u, ULSCat.msoulscat_WSS_ClaimsAuthentication, level, "SPServiceContextScope.PopContext: Current Context: SSID: '{0}'. CorrelationId: '{1}'.", (m_CurrentContext != null && m_CurrentContext.SiteSubscriptionId != null) ? m_CurrentContext.SiteSubscriptionId.Id.ToString() : "N/A", (m_CurrentContext != null) ? m_CurrentContext.CorrelationId.ToString() : "N/A");
		if (m_SetCorrelationId)
		{
			ULS.CorrelationEnd();
		}
		CurrentScope = m_OriginalScope;
	}
}
