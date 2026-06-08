using System;
using System.Collections;

namespace Microsoft.Web.Design;

public class RegisterDirectiveCollection : IEnumerable, IDisposable
{
	private ArrayList _directives;

	protected IList Directives
	{
		get
		{
			if (_directives == null)
			{
				_directives = new ArrayList(4);
			}
			return _directives;
		}
	}

	void IDisposable.Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			Clear();
			_directives = null;
		}
	}

	internal int GetDirectiveCount()
	{
		if (_directives != null)
		{
			return _directives.Count;
		}
		return 0;
	}

	internal RegisterDirective GetDirective(int index)
	{
		return Directives[index] as RegisterDirective;
	}

	public IEnumerator GetEnumerator()
	{
		return Directives.GetEnumerator();
	}

	public IEnumerator GetCopiedEnumerator()
	{
		return new ArrayList(Directives).GetEnumerator();
	}

	public virtual void Clear()
	{
		if (_directives != null && _directives.Count > 0)
		{
			_directives.Clear();
		}
	}

	public virtual void Add(RegisterDirective registerDirective)
	{
		Directives.Add(registerDirective);
	}

	public virtual void Remove(RegisterDirective registerDirective)
	{
		Directives.Remove(registerDirective);
	}
}
