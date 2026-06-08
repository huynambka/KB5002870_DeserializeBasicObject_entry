using System;

namespace Microsoft.Office.Server;

internal abstract class WebServiceDirectProxy : IDisposable
{
	public WebServiceDirectProxy(string typeName, string assemblyName, Uri uri)
	{
	}

	~WebServiceDirectProxy()
	{
	}

	protected void Dispose(bool disposing)
	{
	}

	public void Dispose()
	{
	}

	protected object Invoke(string methodName, params object[] args)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
