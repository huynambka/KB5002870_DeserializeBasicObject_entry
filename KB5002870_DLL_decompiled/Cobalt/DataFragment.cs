using System;
using System.Collections.Generic;
using Cobalt.Base.IO;

namespace Cobalt;

public class DataFragment
{
	private class CompareFragments : IComparer<DataFragment>
	{
		public int Compare(DataFragment fragment1, DataFragment fragment2)
		{
			if (fragment1.FragmentRange.First < fragment2.FragmentRange.First)
			{
				return -1;
			}
			if (fragment1.FragmentRange.First > fragment2.FragmentRange.First)
			{
				return 1;
			}
			return 0;
		}
	}

	public ulong TotalSize { get; private set; }

	public Range FragmentRange { get; private set; }

	public Atom FragmentData { get; private set; }

	public DataFragment(ulong totalSize, Range fragmentRange, Atom fragmentData)
	{
		TotalSize = totalSize;
		FragmentRange = fragmentRange;
		FragmentData = fragmentData;
	}

	public static Atom Combine(List<DataFragment> fragments, Action sizeMismatch, Action invalidFragment)
	{
		if (fragments.Count == 0)
		{
			return null;
		}
		fragments.Sort(new CompareFragments());
		AtomBuilder atomBuilder = new AtomBuilder();
		ulong num = 0uL;
		ulong num2 = 0uL;
		foreach (DataFragment fragment in fragments)
		{
			Range fragmentRange = fragment.FragmentRange;
			if (fragmentRange.IsNil)
			{
				invalidFragment();
			}
			if (num2 == 0)
			{
				num2 = fragment.TotalSize;
			}
			else if (num2 != fragment.TotalSize)
			{
				sizeMismatch();
			}
			if (fragment.FragmentRange.Max > num2)
			{
				invalidFragment();
			}
			if (fragmentRange.Min > num)
			{
				return null;
			}
			if (fragmentRange.Max <= num)
			{
				continue;
			}
			Range subset = Range.CreateFromMinMax(checked(num - fragmentRange.Min), fragmentRange.Length);
			if (!subset.IsNil)
			{
				Atom atom = fragment.FragmentData.MakeAtom(subset);
				atomBuilder.AppendAtom(atom);
				num = fragmentRange.Max;
				if (num > num2)
				{
					invalidFragment();
				}
			}
		}
		if (num < num2)
		{
			return null;
		}
		return atomBuilder.FinishBuild();
	}
}
