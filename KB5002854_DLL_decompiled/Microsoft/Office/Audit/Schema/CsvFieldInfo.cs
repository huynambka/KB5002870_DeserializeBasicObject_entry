using System;

namespace Microsoft.Office.Audit.Schema;

public struct CsvFieldInfo
{
	public readonly string Name;

	public readonly Type Type;

	public readonly int Index;

	public CsvFieldInfo(int index, string name, Type type)
	{
		Index = index;
		Type = type;
		Name = name;
	}
}
