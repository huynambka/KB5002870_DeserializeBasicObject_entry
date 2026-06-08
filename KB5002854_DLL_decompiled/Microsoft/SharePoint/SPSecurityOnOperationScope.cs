using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPSecurityOnOperationScope : IDisposable
{
	private bool m_Disposed;

	private SPSecurityOnOperationScope m_Parent;

	private int m_NestingLevel;

	internal static SPSecurityOnOperationScope Current => SPThreadContext.GetWithoutCreating<SPSecurityOnOperationScope>();

	internal SPSecurityOnOperationScope Parent => m_Parent;

	internal SPSecurityOnOperationScope(SPSecurity.SPOperationCode code, SPSecurableObject obj)
	{
		SPSecurity.ValidateSecurityOnOperation(code, obj);
		PushParent();
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!m_Disposed)
		{
			OnDisposing();
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}
	}

	protected virtual void OnDisposing()
	{
		PopParent();
		m_Disposed = true;
	}

	private void PushParent()
	{
		m_Parent = Current;
		if (m_Parent != null)
		{
			m_NestingLevel = m_Parent.m_NestingLevel + 1;
		}
		SetScopeInContext(this);
	}

	private void PopParent()
	{
		SetScopeInContext(m_Parent);
	}

	private void SetScopeInContext(SPSecurityOnOperationScope scope)
	{
		SPThreadContext.Set(scope);
	}
}
