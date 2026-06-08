using System;
using System.Collections.Generic;
using System.Data.Services.Client;
using System.Data.Services.Common;
using System.Threading;

namespace Microsoft.Office.Project.Server.DataServices;

public abstract class ProjectServerODataServiceBase : DataServiceContext, IDisposable
{
	private bool _readEntiyEventSubscribed;

	private ReaderWriterLockSlim _readerWriterLock = new ReaderWriterLockSlim();

	private bool _disposed;

	protected ProjectServerODataServiceBase(Uri serviceRoot, DataServiceProtocolVersion protocolVersion)
		: base(serviceRoot, protocolVersion)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((DataServiceContext)this).IgnoreMissingProperties = true;
	}

	protected virtual void ParseEntity(object sender, ReadingWritingEntityEventArgs eventArgs)
	{
		if (eventArgs == null)
		{
			throw new ArgumentNullException("eventArgs", "Event Args cannot be null");
		}
		if (eventArgs.Entity == null)
		{
			throw new InvalidOperationException("Entity not found in the arguments");
		}
		if (!(eventArgs.Entity is ProjectServerClientEntityBase projectServerClientEntityBase))
		{
			throw new InvalidOperationException("Entity does not implement IProjectDataServiceFieldInfo");
		}
		projectServerClientEntityBase.Fields = new Dictionary<string, FieldTypeValue>();
		ProjectServerClientEntityBase.GenerateFields(eventArgs.Data, projectServerClientEntityBase);
	}

	public void AddReadingEntityEvent()
	{
		_readerWriterLock.EnterUpgradeableReadLock();
		try
		{
			if (!_readEntiyEventSubscribed)
			{
				_readerWriterLock.EnterWriteLock();
				try
				{
					((DataServiceContext)this).ReadingEntity += ParseEntity;
					_readEntiyEventSubscribed = true;
					return;
				}
				finally
				{
					_readerWriterLock.ExitWriteLock();
				}
			}
		}
		finally
		{
			_readerWriterLock.ExitUpgradeableReadLock();
		}
	}

	public void RemoveReadingEntityEvent()
	{
		_readerWriterLock.EnterUpgradeableReadLock();
		try
		{
			if (_readEntiyEventSubscribed)
			{
				_readerWriterLock.EnterWriteLock();
				try
				{
					((DataServiceContext)this).ReadingEntity -= ParseEntity;
					_readEntiyEventSubscribed = false;
					return;
				}
				finally
				{
					_readerWriterLock.ExitWriteLock();
				}
			}
		}
		finally
		{
			_readerWriterLock.ExitUpgradeableReadLock();
		}
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			if (disposing)
			{
				_readerWriterLock.Dispose();
				_readerWriterLock = null;
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
