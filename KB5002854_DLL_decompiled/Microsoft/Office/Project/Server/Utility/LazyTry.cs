using System.Threading;

namespace Microsoft.Office.Project.Server.Utility;

internal class LazyTry<T> where T : class
{
	public delegate bool TryFactoryMethod<T1>(out T1 value);

	private readonly object _setLock = new object();

	private T _instance;

	public T Value => _instance;

	public bool TryGetValue(out T value, TryFactoryMethod<T> factoryMethod)
	{
		if (_instance != null)
		{
			value = _instance;
			return true;
		}
		lock (_setLock)
		{
			value = _instance;
			if (object.Equals(_instance, null))
			{
				if (!factoryMethod(out value))
				{
					value = null;
					return false;
				}
				Thread.MemoryBarrier();
				Interlocked.Exchange(ref _instance, value);
			}
			return true;
		}
	}

	public void ClearValue()
	{
		Interlocked.Exchange(ref _instance, null);
	}
}
