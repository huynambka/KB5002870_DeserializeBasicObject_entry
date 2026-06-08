using System;

namespace Microsoft.Office.Server.UserProfiles;

internal abstract class ScopedRequestSingleton : IDisposable
{
	protected bool m_isRoot;

	protected string m_scopeName;

	protected string m_singletonKeyName;

	public ScopedRequestSingleton(string keyName, string name, params string[] args)
	{
	}

	public ScopedRequestSingleton(string keyName, string name)
	{
	}

	public T GetSingleton<T>() where T : class
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static T GetSingleton<T>(string keyName) where T : class
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool isDisposing)
	{
	}
}
