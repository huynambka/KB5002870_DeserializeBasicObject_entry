using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class SPClaimsOperationContextScope : IDisposable
{
	private const string ContextScopeKey = "SPClaimsOperationContextScope";

	private SPClaimsOperationContextScope m_OriginalScope;

	private SPClaimsOperationContext m_Context;

	private bool m_Disposed;

	public static SPClaimsOperationContextScope Current
	{
		get
		{
			return SPThreadContext.Items["SPClaimsOperationContextScope"] as SPClaimsOperationContextScope;
		}
		private set
		{
			SPThreadContext.Items["SPClaimsOperationContextScope"] = value;
		}
	}

	public SPClaimsOperationContext Context => m_Context;

	public SPClaimsOperationContextScope(SPClaimsOperationContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		PushContext(context);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		if (m_Disposed)
		{
			throw new ObjectDisposedException("SPClaimsOperationContextScope");
		}
		PopContext();
		m_Disposed = true;
	}

	private void PushContext(SPClaimsOperationContext context)
	{
		SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446922u), TraceSeverity.Verbose, "Entering claims operation context scope. Context: '{0}'.", (context == null) ? "(null)" : context.ToString());
		m_OriginalScope = Current;
		m_Context = context;
		Current = this;
	}

	private void PopContext()
	{
		SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446924u), TraceSeverity.Verbose, "Leaving claims operation context scope. Context: '{0}'.", (m_Context == null) ? "'(null)'" : m_Context.ToString());
		if (this != Current)
		{
			throw new InvalidOperationException("The authentication context scope is not the current scope for the thread.");
		}
		if (m_Context != SPClaimsOperationContext.Current)
		{
			throw new InvalidOperationException("The current authentication context is not owned by this scope.");
		}
		Current = m_OriginalScope;
	}

	public static SPClaimsOperationContextScope Create(SPClaimsOperationContext newContext)
	{
		return Create(newContext, null);
	}

	public static SPClaimsOperationContextScope Create(SPClaimsOperationContext newContext, ExpFeatureId? globalflightToCheck)
	{
		if (newContext == null)
		{
			if (SPGlobal.IsSPO)
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446925u), TraceSeverity.Unexpected, "The context was null.");
			}
			return null;
		}
		if (globalflightToCheck.HasValue && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(globalflightToCheck.Value))
		{
			SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446926u), TraceSeverity.Verbose, "The flight was disabled. Flight: '{0}'.", globalflightToCheck.Value);
			return null;
		}
		if (Current != null && Current.Context != null && Current.Context.SiteSubscriptionId.HasValue && newContext.SiteSubscriptionId.HasValue && Current.Context.SiteSubscriptionId != newContext.SiteSubscriptionId)
		{
			SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446928u), TraceSeverity.Unexpected, "The current context and the new context both have site subscriptions that do not match! Current: '{0}', New: '{1}'.", Current.Context.ToString(), newContext.ToString());
			return null;
		}
		SPClaimsOperationContextScope sPClaimsOperationContextScope = null;
		if (Current == null || Current.Context == null)
		{
			return new SPClaimsOperationContextScope(newContext);
		}
		SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446929u), TraceSeverity.Medium, "There already is a current context and we do not allow nesting. Current: '{0}', New: '{1}'.", Current.Context.ToString(), newContext.ToString());
		return null;
	}
}
