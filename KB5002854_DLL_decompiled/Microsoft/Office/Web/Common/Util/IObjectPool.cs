using System;

namespace Microsoft.Office.Web.Common.Util;

public interface IObjectPool<T> where T : IDisposable, new()
{
	T Rent();

	void Return(T obj);
}
