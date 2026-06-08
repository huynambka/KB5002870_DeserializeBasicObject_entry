using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020012EA RID: 4842
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPClaimsOperationContextScope : IDisposable
	{
		// Token: 0x0600BF6B RID: 49003 RVA: 0x004D4F86 File Offset: 0x004D3186
		public SPClaimsOperationContextScope(SPClaimsOperationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.PushContext(context);
		}

		// Token: 0x17003982 RID: 14722
		// (get) Token: 0x0600BF6C RID: 49004 RVA: 0x004D4FA3 File Offset: 0x004D31A3
		// (set) Token: 0x0600BF6D RID: 49005 RVA: 0x004D4FB9 File Offset: 0x004D31B9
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

		// Token: 0x17003983 RID: 14723
		// (get) Token: 0x0600BF6E RID: 49006 RVA: 0x004D4FCB File Offset: 0x004D31CB
		public SPClaimsOperationContext Context
		{
			get
			{
				return this.m_Context;
			}
		}

		// Token: 0x0600BF6F RID: 49007 RVA: 0x004D4FD3 File Offset: 0x004D31D3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			if (this.m_Disposed)
			{
				throw new ObjectDisposedException("SPClaimsOperationContextScope");
			}
			this.PopContext();
			this.m_Disposed = true;
		}

		// Token: 0x0600BF70 RID: 49008 RVA: 0x004D4FF8 File Offset: 0x004D31F8
		private void PushContext(SPClaimsOperationContext context)
		{
			SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446922U), TraceSeverity.Verbose, "Entering claims operation context scope. Context: '{0}'.", new object[] { (context == null) ? "(null)" : context.ToString() });
			this.m_OriginalScope = SPClaimsOperationContextScope.Current;
			this.m_Context = context;
			SPClaimsOperationContextScope.Current = this;
		}

		// Token: 0x0600BF71 RID: 49009 RVA: 0x004D5050 File Offset: 0x004D3250
		private void PopContext()
		{
			SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446924U), TraceSeverity.Verbose, "Leaving claims operation context scope. Context: '{0}'.", new object[] { (this.m_Context == null) ? "'(null)'" : this.m_Context.ToString() });
			if (this != SPClaimsOperationContextScope.Current)
			{
				throw new InvalidOperationException("The authentication context scope is not the current scope for the thread.");
			}
			if (this.m_Context != SPClaimsOperationContext.Current)
			{
				throw new InvalidOperationException("The current authentication context is not owned by this scope.");
			}
			SPClaimsOperationContextScope.Current = this.m_OriginalScope;
		}

		// Token: 0x0600BF72 RID: 49010 RVA: 0x004D50D0 File Offset: 0x004D32D0
		public static SPClaimsOperationContextScope Create(SPClaimsOperationContext newContext)
		{
			return SPClaimsOperationContextScope.Create(newContext, null);
		}

		// Token: 0x0600BF73 RID: 49011 RVA: 0x004D50EC File Offset: 0x004D32EC
		public static SPClaimsOperationContextScope Create(SPClaimsOperationContext newContext, ExpFeatureId? globalflightToCheck)
		{
			if (newContext == null)
			{
				if (SPGlobal.IsSPO)
				{
					SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446925U), TraceSeverity.Unexpected, "The context was null.", new object[0]);
				}
				return null;
			}
			if (globalflightToCheck != null && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(globalflightToCheck.Value))
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446926U), TraceSeverity.Verbose, "The flight was disabled. Flight: '{0}'.", new object[] { globalflightToCheck.Value });
				return null;
			}
			if (SPClaimsOperationContextScope.Current != null && SPClaimsOperationContextScope.Current.Context != null && SPClaimsOperationContextScope.Current.Context.SiteSubscriptionId != null && newContext.SiteSubscriptionId != null && SPClaimsOperationContextScope.Current.Context.SiteSubscriptionId != newContext.SiteSubscriptionId)
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446928U), TraceSeverity.Unexpected, "The current context and the new context both have site subscriptions that do not match! Current: '{0}', New: '{1}'.", new object[]
				{
					SPClaimsOperationContextScope.Current.Context.ToString(),
					newContext.ToString()
				});
				return null;
			}
			SPClaimsOperationContextScope spclaimsOperationContextScope;
			if (SPClaimsOperationContextScope.Current == null || SPClaimsOperationContextScope.Current.Context == null)
			{
				spclaimsOperationContextScope = new SPClaimsOperationContextScope(newContext);
			}
			else
			{
				SPClaimsOperationContext.LogTraceTag(TaggingUtilities.ReserveTag(8446929U), TraceSeverity.Medium, "There already is a current context and we do not allow nesting. Current: '{0}', New: '{1}'.", new object[]
				{
					SPClaimsOperationContextScope.Current.Context.ToString(),
					newContext.ToString()
				});
				spclaimsOperationContextScope = null;
			}
			return spclaimsOperationContextScope;
		}

		// Token: 0x040070BD RID: 28861
		private const string ContextScopeKey = "SPClaimsOperationContextScope";

		// Token: 0x040070BE RID: 28862
		private SPClaimsOperationContextScope m_OriginalScope;

		// Token: 0x040070BF RID: 28863
		private SPClaimsOperationContext m_Context;

		// Token: 0x040070C0 RID: 28864
		private bool m_Disposed;
	}
}
