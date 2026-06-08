namespace Cobalt;

[AutoRandomEnum]
public enum FilterType : uint
{
	And = 1u,
	Or,
	Not,
	All,
	DataElementType,
	PayloadSize,
	DataElementIds,
	IndexEntryIndexNodeType,
	IndexHierarchy,
	CellHierarchy,
	Custom,
	Unknown,
	StoreSize
}
