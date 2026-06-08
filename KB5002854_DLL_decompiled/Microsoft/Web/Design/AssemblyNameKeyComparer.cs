using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.Web.Design;

internal sealed class AssemblyNameKeyComparer : IEqualityComparer, IEqualityComparer<string>
{
	private static AssemblyNameKeyComparer _theComparer;

	internal static AssemblyNameKeyComparer Comparer
	{
		get
		{
			if (_theComparer == null)
			{
				_theComparer = new AssemblyNameKeyComparer();
			}
			return _theComparer;
		}
	}

	private string GetObjectString(object o)
	{
		if (o is string)
		{
			return NormalizeString((string)o);
		}
		if (o is AssemblyName)
		{
			return ((AssemblyName)o).FullName.ToLowerInvariant();
		}
		throw new NotSupportedException();
	}

	private string NormalizeString(string s)
	{
		return new AssemblyName(s).FullName.ToLowerInvariant();
	}

	bool IEqualityComparer.Equals(object x, object y)
	{
		return GetObjectString(x).Equals(GetObjectString(y));
	}

	int IEqualityComparer.GetHashCode(object obj)
	{
		return GetObjectString(obj).GetHashCode();
	}

	bool IEqualityComparer<string>.Equals(string x, string y)
	{
		return NormalizeString(x).Equals(NormalizeString(y));
	}

	int IEqualityComparer<string>.GetHashCode(string s)
	{
		return NormalizeString(s).GetHashCode();
	}
}
