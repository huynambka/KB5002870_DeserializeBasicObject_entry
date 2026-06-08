using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.OperationScopes;

internal sealed class UserOperationContextScope : IDisposable
{
	private const string ContextScopeKey = "UserOperationContextScope";

	private UserOperationContextScope m_OriginalScope;

	private UserOperationContext m_Context;

	private bool m_Disposed;

	internal static UserOperationContextScope Current
	{
		get
		{
			return SPThreadContext.Items["UserOperationContextScope"] as UserOperationContextScope;
		}
		private set
		{
			SPThreadContext.Items["UserOperationContextScope"] = value;
		}
	}

	internal UserOperationContext Context => m_Context;

	public UserOperationContextScope(UserOperationContext context)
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
			throw new ObjectDisposedException("UserOperationContextScope");
		}
		PopContext();
		m_Disposed = true;
	}

	private void PushContext(UserOperationContext context)
	{
		ULS.SendTraceTag(6045910u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Entering user operation context scope. {0}", (context == null) ? "(null)" : context.ToString());
		m_OriginalScope = Current;
		m_Context = context;
		Current = this;
	}

	private void PopContext()
	{
		ULS.SendTraceTag(6045911u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Leaving user operation context scope. {0}", (m_Context == null) ? "'(null)'" : m_Context.ToString());
		if (this != Current)
		{
			throw new InvalidOperationException("The authentication context scope is not the current scope for the thread.");
		}
		if (m_Context != UserOperationContext.Current)
		{
			throw new InvalidOperationException("The current authentication context is not owned by this scope.");
		}
		Current = m_OriginalScope;
	}
}
