using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class QLSWithLazyBlob<T> where T : class, new()
{
	private readonly Lazy<T> _qlsBlob;

	public T QLSBlob => _qlsBlob.Value;

	protected QLSWithLazyBlob(object blob)
	{
		Func<T> valueFactory = () => (blob as T) ?? new T();
		_qlsBlob = new Lazy<T>(valueFactory);
	}
}
