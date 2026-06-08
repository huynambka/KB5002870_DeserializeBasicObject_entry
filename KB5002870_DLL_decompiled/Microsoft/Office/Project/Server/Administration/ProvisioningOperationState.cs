using System;

namespace Microsoft.Office.Project.Server.Administration;

internal class ProvisioningOperationState : IDisposable
{
	private ProjectInstance _projectWebInstance;

	private readonly ProjectProvisionResultsType _flag;

	private bool _statusPersisted;

	private bool _disposed;

	private bool _success;

	public ProvisioningOperationState(ProjectInstance projectWebInstance, ProjectProvisionResultsType operationFailedFlag)
	{
		_projectWebInstance = projectWebInstance;
		_flag = operationFailedFlag;
	}

	public void RecordSuccess()
	{
		_success = true;
		RecordResults();
	}

	public void RecordResults()
	{
		ThrowIfDisposed();
		SetProvisionOperationStatus(_projectWebInstance);
		_projectWebInstance.Update();
		_statusPersisted = true;
	}

	void IDisposable.Dispose()
	{
		if (!_disposed)
		{
			if (!_statusPersisted)
			{
				RecordResults();
			}
			_disposed = true;
		}
		GC.SuppressFinalize(this);
	}

	private bool SetProvisionOperationStatus(ProjectInstance projectWebInstance)
	{
		if (_success)
		{
			projectWebInstance.ProvisioningResult &= ~_flag;
		}
		else
		{
			projectWebInstance.ProvisioningResult |= _flag;
		}
		return true;
	}

	private void ThrowIfDisposed()
	{
		if (_disposed)
		{
			throw new InvalidOperationException("The ProvisioningOperationState object is disposed and cannot be used anymore");
		}
	}
}
