using System;
using System.Threading;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal abstract class AbstractConnectionManager : IConnectionManager
{
	public static int ConnectionPoolTimeout = 20000;

	protected int PoolSize = -1;

	protected Semaphore Pool;

	private int Count;

	protected bool IsThrottled;

	public virtual void Initialize(NamedPropertyDictionary properties)
	{
		PortalLog.EnterFunctionTag(925986413u, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:Initialize");
		if (properties.ContainsKey("NumberOfConnections"))
		{
			try
			{
				PoolSize = (int)properties["NumberOfConnections"];
			}
			catch (InvalidCastException inner)
			{
				throw new InvalidMetadataPropertyException(StringResourceManager.GetString((LocStringId)8992), inner);
			}
		}
		else
		{
			PoolSize = -1;
		}
		if (PoolSize < 1 && PoolSize != -1)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8993));
		}
		IsThrottled = PoolSize > -1;
		if (IsThrottled)
		{
			Pool = new Semaphore(PoolSize, PoolSize);
		}
		PortalLog.LeaveFunctionTag(925986414u, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:Initialize");
	}

	public abstract object GetConnection();

	public abstract void CloseConnection(object connection);

	public virtual void FlushConnections()
	{
	}

	protected void IncrementPool()
	{
		PortalLog.EnterFunctionTag(925986415u, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:IncrementPool");
		if (IsThrottled)
		{
			if (!Pool.WaitOne(ConnectionPoolTimeout, exitContext: true))
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925986416u, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:IncrementPool - Out of connections");
				}
				throw new ConnectionPoolFullException(PoolSize);
			}
			Interlocked.Increment(ref Count);
			if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925986417u, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:IncrementPool - Count=" + Count);
			}
		}
		PortalLog.LeaveFunctionTag(925986418u, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:IncrementPool");
	}

	protected void DecrementPool()
	{
		PortalLog.EnterFunctionTag(925986419u, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:DecrementPool");
		if (IsThrottled)
		{
			int num = Pool.Release();
			Interlocked.Decrement(ref Count);
			if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925986420u, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:DecrementPool - Count=" + Count + " previous free=" + num);
			}
		}
		PortalLog.LeaveFunctionTag(925986421u, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:DecrementPool");
	}
}
