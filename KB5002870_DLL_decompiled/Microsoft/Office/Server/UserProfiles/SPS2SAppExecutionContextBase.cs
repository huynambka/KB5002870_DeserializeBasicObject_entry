using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.UserProfiles;

internal abstract class SPS2SAppExecutionContextBase : IDisposable
{
	protected Microsoft.Office.Server.UserProfiles.IClientAppInterface m_app;

	protected ClientContext m_clientContext;

	protected bool m_doNotAutoElevate;

	protected bool m_initialized;

	protected bool m_isLocal;

	protected SPServiceContext m_serviceContext;

	protected Uri m_url;

	public ClientContext ClientContext
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string DisplayValue
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool DoNotAutoElevate
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool IsAppOnly
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool IsLocal
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsRemote
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SPServiceContext ServiceContext
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Uri Url
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool UseAuthorityOnlyRouting
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public SPUserToken UserToken
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public void Impersonate(SPServiceContext context, SPUserToken userToken)
	{
	}

	public bool ForceRemote()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected SPS2SAppExecutionContextBase(bool appOnly = false)
	{
	}

	protected SPS2SAppExecutionContextBase(SPServiceContext serviceContext, SPUserToken userToken, bool appOnly = false)
	{
	}

	public virtual T GetApplication<T>(Microsoft.Office.Server.UserProfiles.SPS2SAppExecutionPolicy policy) where T : Microsoft.Office.Server.UserProfiles.IClientAppInterface, new()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public virtual T GetApplication<T>() where T : Microsoft.Office.Server.UserProfiles.IClientAppInterface, new()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public abstract void EnsureInitialized();

	protected virtual void OnAfterInitialized()
	{
	}

	protected void ThrowIfUninitialized()
	{
	}

	protected void ThrowIfRemoteOrUninitialized()
	{
	}

	public virtual void Dispose()
	{
	}

	public virtual string GetExceptionLogText(Exception e)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public virtual string GetExceptionLogText(Exception e, string errorDescription, params object[] arguments)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
