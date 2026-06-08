using System;

namespace Microsoft.Office.Project.PWA;

public struct SRSection : IComparable
{
	public int Index;

	public string Name;

	public string Desc;

	public string Text;

	public SRSection(int index, string name, string desc, string text)
	{
		Index = index;
		Name = name;
		Desc = desc;
		Text = text;
	}

	public int CompareTo(object obj)
	{
		if (!(obj is SRSection sRSection))
		{
			throw new ArgumentException("object is not a SRSection");
		}
		return Index.CompareTo(sRSection.Index);
	}
}
