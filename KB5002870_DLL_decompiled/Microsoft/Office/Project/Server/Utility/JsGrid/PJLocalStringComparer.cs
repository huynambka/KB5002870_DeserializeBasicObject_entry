using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal class PJLocalStringComparer : IComparer<object>, IComparer<string>, IEqualityComparer<string>
{
	private StringComparer _stringComparer;

	private StringComparer _stringComparerCaseInsensitive;

	public PJLocalStringComparer(ITextConvCultureProvider context)
	{
		_stringComparer = StringComparer.Create(context.LocaleCulture, ignoreCase: false);
		_stringComparerCaseInsensitive = StringComparer.Create(context.LocaleCulture, ignoreCase: true);
	}

	public int Compare(string x, string y)
	{
		return _stringComparer.Compare(x ?? string.Empty, y ?? string.Empty);
	}

	public int Compare(object x, object y)
	{
		return _stringComparer.Compare(x ?? string.Empty, y ?? string.Empty);
	}

	public int Compare(object x, object y, bool strict)
	{
		return (strict ? _stringComparer : _stringComparerCaseInsensitive).Compare(x ?? string.Empty, y ?? string.Empty);
	}

	public bool Equals(string x, string y)
	{
		return Compare(x, y) == 0;
	}

	public int GetHashCode(string obj)
	{
		return _stringComparer.GetHashCode(obj);
	}

	public bool Equals(object x, object y, bool strict)
	{
		return Compare(x, y, strict) == 0;
	}
}
