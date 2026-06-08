using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace Microsoft.Office.CompliancePolicy;

internal sealed class Breadcrumbs<T> : IEnumerable<T>, IEnumerable
{
	private readonly int mask;

	private int index = -1;

	private T[] trail;

	public int LastFilledIndex => index & mask;

	public T[] BreadCrumb => trail;

	public Breadcrumbs(int size)
	{
		switch (size)
		{
		case 8:
		case 16:
		case 32:
		case 64:
		case 128:
		case 256:
			trail = new T[size];
			mask = size - 1;
			break;
		default:
			throw new ArgumentException("The size of the breadcrumb trail must be either 8, 16, 32, 64, 128, or 256", "size");
		}
	}

	public void Drop(T bc)
	{
		int num = Interlocked.Increment(ref index);
		trail[num & mask] = bc;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder(trail.Length * 32);
		int num = index;
		int num2 = Math.Max(0, num - trail.Length);
		stringBuilder.AppendFormat("LastIndex: {0}{1}", num, Environment.NewLine);
		for (int i = num2; i <= num; i++)
		{
			stringBuilder.AppendFormat("{0}: {1}{2}", i, trail[i & mask], Environment.NewLine);
		}
		return stringBuilder.ToString();
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		int last = index;
		int first = Math.Max(0, last - trail.Length);
		for (int i = first; i <= last; i++)
		{
			yield return trail[i & mask];
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<T>)this).GetEnumerator();
	}
}
