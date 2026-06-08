namespace System.Web.OData.Query;

[Flags]
public enum AllowedQueryOptions
{
	None = 0,
	Filter = 1,
	Expand = 2,
	Select = 4,
	OrderBy = 8,
	Top = 0x10,
	Skip = 0x20,
	Count = 0x40,
	Format = 0x80,
	SkipToken = 0x100,
	DeltaToken = 0x200,
	Apply = 0x400,
	Supported = 0x4FF,
	All = 0x7FF
}
