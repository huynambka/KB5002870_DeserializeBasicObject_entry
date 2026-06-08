using System;
using System.Globalization;
using System.Text;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[Serializable]
public struct Pair<T1, T2> where T1 : class where T2 : class
{
	private T1 t1;

	private T2 t2;

	public T1 First => t1;

	public T2 Second => t2;

	public bool IsEmpty
	{
		get
		{
			if (t1 != null)
			{
				return t2 == null;
			}
			return true;
		}
	}

	public bool IsNullOrEmpty
	{
		get
		{
			if (First != null)
			{
				return Second == null;
			}
			return true;
		}
	}

	public Pair(T1 t1, T2 t2)
	{
		this.t1 = t1;
		this.t2 = t2;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append('[');
		if (First != null)
		{
			T1 first = First;
			stringBuilder.Append(first.ToString());
		}
		stringBuilder.Append(", ");
		if (Second != null)
		{
			T2 second = Second;
			stringBuilder.Append(second.ToString());
		}
		stringBuilder.Append(']');
		return stringBuilder.ToString();
	}

	public override bool Equals(object obj)
	{
		throw new NotImplementedException("");
	}

	public override int GetHashCode()
	{
		return ((ValueType)this).GetHashCode();
	}

	public static bool operator ==(Pair<T1, T2> p1, Pair<T1, T2> p2)
	{
		return p1.Equals(p2);
	}

	public static bool operator !=(Pair<T1, T2> p1, Pair<T1, T2> p2)
	{
		return !p1.Equals(p2);
	}

	public string ToString(string format)
	{
		if (format == null)
		{
			throw new ArgumentNullException("format");
		}
		return string.Format(CultureInfo.CurrentCulture, format, new object[2] { First, Second });
	}
}
