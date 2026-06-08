using System;

namespace Cobalt;

public class ConciseValue
{
	public string Name { get; private set; }

	public object Value { get; private set; }

	public ConciseValue(string name, object value)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentOutOfRangeException("name");
		}
		Name = name;
		Value = value;
	}

	public override string ToString()
	{
		return $"[{Name}:{Value}]";
	}
}
