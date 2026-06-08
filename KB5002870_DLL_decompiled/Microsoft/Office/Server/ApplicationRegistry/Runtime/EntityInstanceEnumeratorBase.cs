using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class EntityInstanceEnumeratorBase : IEntityInstanceEnumerator, IEnumerator<IEntityInstance>, IDisposable, IEnumerator
{
	private bool disposed;

	private SharedEntityState sharedEntityState;

	private IEnumerator enumeratorFromAdapter;

	public SharedEntityState SharedEntityState => sharedEntityState;

	object IEnumerator.Current => Current;

	public virtual IEntityInstance Current
	{
		get
		{
			IEntityInstance entityInstance = null;
			try
			{
				return (IEntityInstance)SharedEntityState.LobSystem.SystemEntityConstructor.Invoke(new object[2] { sharedEntityState, enumeratorFromAdapter.Current });
			}
			catch (TargetInvocationException ex)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925987697u, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating IEntityInstance in EntityInstanceEnumeratorBase: ");
					Exception ex2 = ex;
					int num = 1;
					while (ex2 != null)
					{
						PortalLog.LogStringTag(925987698u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
						PortalLog.LogStringTag(925987699u, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
						ex2 = ex2.InnerException;
						num = checked(num + 1);
					}
				}
				throw ex.InnerException;
			}
		}
	}

	public EntityInstanceEnumeratorBase(IEnumerator lobAdapterEnumerator, SharedEntityState sharedEntityState)
	{
		this.sharedEntityState = sharedEntityState;
		enumeratorFromAdapter = lobAdapterEnumerator;
	}

	~EntityInstanceEnumeratorBase()
	{
		Dispose(disposing: false);
	}

	public virtual void Reset()
	{
		throw new NotSupportedException(StringResourceManager.GetString((LocStringId)8877));
	}

	public virtual bool MoveNext()
	{
		return enumeratorFromAdapter.MoveNext();
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposed)
		{
			disposed = true;
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	public virtual void Close()
	{
	}
}
