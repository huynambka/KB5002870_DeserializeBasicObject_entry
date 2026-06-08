using System;
using System.Globalization;
using System.Text;

namespace Microsoft.BusinessData.Infrastructure;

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
		bool flag = false;
		if (obj != null && GetType().Equals(obj.GetType()))
		{
			Pair<T1, T2> pair = (Pair<T1, T2>)obj;
			flag = true;
			if (t1 != null)
			{
				int num;
				if (flag)
				{
					ref T1 reference = ref t1;
					T1 obj2 = pair.t1;
					num = (reference.Equals(obj2) ? 1 : 0);
				}
				else
				{
					num = 0;
				}
				flag = (byte)num != 0;
			}
			if (t2 != null)
			{
				int num2;
				if (flag)
				{
					ref T2 reference2 = ref t2;
					T2 obj3 = pair.t2;
					num2 = (reference2.Equals(obj3) ? 1 : 0);
				}
				else
				{
					num2 = 0;
				}
				flag = (byte)num2 != 0;
			}
		}
		return flag;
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
