using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class EntityInstanceEnumeratorBase : MarshalByRefObject, IEntityInstanceEnumerator, IEnumerator<IEntityInstance>, IDisposable, IEnumerator, ICloseable
{
	private bool disposed;

	private ISharedEntityState sharedEntityState;

	private IEntityInstance cachedCurrent;

	private IEnumerator enumeratorFromAdapter;

	public ISharedEntityState SharedEntityState => sharedEntityState;

	object IEnumerator.Current => Current;

	public virtual IEntityInstance Current
	{
		get
		{
			if (cachedCurrent == null)
			{
				if (enumeratorFromAdapter == null)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_EntityInstanceEnumerator_EnumeratorIsClosed"));
				}
				IEntityInstance val = null;
				try
				{
					val = (IEntityInstance)(object)new AbstractEntityInstance((SharedEntityState)(object)sharedEntityState, enumeratorFromAdapter.Current);
				}
				catch (TargetInvocationException ex)
				{
					if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating IEntityInstance in EntityInstanceEnumeratorBase: ");
						Exception ex2 = ex;
						int num = 1;
						while (ex2 != null)
						{
							PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
							PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
							ex2 = ex2.InnerException;
							num++;
						}
					}
					throw ex.InnerException;
				}
				cachedCurrent = val;
			}
			return cachedCurrent;
		}
	}

	public EntityInstanceEnumeratorBase(IEnumerator lobAdapterEnumerator, ISharedEntityState sharedEntityState)
	{
		if (lobAdapterEnumerator == null)
		{
			enumeratorFromAdapter = new object[0].GetEnumerator();
		}
		else
		{
			enumeratorFromAdapter = lobAdapterEnumerator;
		}
		this.sharedEntityState = sharedEntityState;
	}

	~EntityInstanceEnumeratorBase()
	{
		Dispose(disposing: false);
	}

	public virtual void Reset()
	{
		throw new NotSupportedException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_EntityInstanceEnumeratorBase_cs0"));
	}

	public virtual bool MoveNext()
	{
		cachedCurrent = null;
		if (enumeratorFromAdapter == null)
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_EntityInstanceEnumerator_EnumeratorIsClosed"));
		}
		bool flag;
		do
		{
			flag = enumeratorFromAdapter.MoveNext();
		}
		while (flag && enumeratorFromAdapter.Current == null);
		return flag;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposed)
		{
			disposed = true;
			if (disposing)
			{
				Close();
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public virtual void Close()
	{
		IEnumerator enumerator = enumeratorFromAdapter;
		ICloseable val = (ICloseable)((enumerator is ICloseable) ? enumerator : null);
		if (val != null)
		{
			val.Close();
		}
		if (enumeratorFromAdapter is IDisposable disposable)
		{
			disposable.Dispose();
		}
		enumeratorFromAdapter = null;
	}
}
