using System;

namespace Microsoft.Office.Project.PWA.GridStructs;

[Serializable]
public struct XmlGridDropdownOption
{
	public readonly string value;

	public readonly string text;

	public readonly int index;

	public XmlGridDropdownOption(string v, string t, int i)
	{
		value = v;
		text = t;
		index = i;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (value == ((XmlGridDropdownOption)obj).value && text == ((XmlGridDropdownOption)obj).text)
		{
			return index == ((XmlGridDropdownOption)obj).index;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public static bool operator ==(XmlGridDropdownOption x, XmlGridDropdownOption y)
	{
		return x.Equals(y);
	}

	public static bool operator !=(XmlGridDropdownOption x, XmlGridDropdownOption y)
	{
		return !x.Equals(y);
	}
}
