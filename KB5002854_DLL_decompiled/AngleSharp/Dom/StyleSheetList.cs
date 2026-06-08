using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace AngleSharp.Dom;

[DebuggerStepThrough]
internal sealed class StyleSheetList : IStyleSheetList, IEnumerable<IStyleSheet>, IEnumerable
{
	private readonly IEnumerable<IStyleSheet> _sheets;

	public IStyleSheet this[int index] => _sheets.Skip(index).FirstOrDefault();

	public int Length => _sheets.Count();

	internal StyleSheetList(IEnumerable<IStyleSheet> sheets)
	{
		_sheets = sheets;
	}

	public IEnumerator<IStyleSheet> GetEnumerator()
	{
		return _sheets.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
