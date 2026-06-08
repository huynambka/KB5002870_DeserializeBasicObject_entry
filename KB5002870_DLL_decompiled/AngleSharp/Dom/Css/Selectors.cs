using System.Collections;
using System.Collections.Generic;
using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal abstract class Selectors : CssNode, IEnumerable<ISelector>, IEnumerable
{
	protected readonly List<ISelector> _selectors;

	public Priority Specifity
	{
		get
		{
			Priority result = default(Priority);
			for (int i = 0; i < _selectors.Count; i++)
			{
				result += _selectors[i].Specifity;
			}
			return result;
		}
	}

	public string Text => this.ToCss();

	public int Length => _selectors.Count;

	public ISelector this[int index]
	{
		get
		{
			return _selectors[index];
		}
		set
		{
			_selectors[index] = value;
		}
	}

	public Selectors()
	{
		_selectors = new List<ISelector>();
	}

	public void Add(ISelector selector)
	{
		_selectors.Add(selector);
	}

	public void Remove(ISelector selector)
	{
		_selectors.Remove(selector);
	}

	public IEnumerator<ISelector> GetEnumerator()
	{
		return _selectors.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
