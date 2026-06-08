using System;
using System.ComponentModel;

namespace Microsoft.Office.Project.Server.Services;

internal abstract class WindowObject : Component
{
	protected SafeWindowObjectHandle _safeHandle;

	public SafeWindowObjectHandle Handle => _safeHandle;

	public void SetAccessControl(WindowObjectSecurity security)
	{
		if (security == null)
		{
			throw new ArgumentNullException("security");
		}
		if (_safeHandle == null || _safeHandle.IsClosed || _safeHandle.IsInvalid)
		{
			throw new InvalidOperationException("Object not attached.");
		}
		security.Persist(_safeHandle);
	}

	public void Close()
	{
		_safeHandle.Close();
		_safeHandle = null;
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (_safeHandle != null)
			{
				_safeHandle.Dispose();
				_safeHandle = null;
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}
}
