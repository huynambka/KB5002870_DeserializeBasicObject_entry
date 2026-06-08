using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RecycleBinOrderBy")]
[SubsetCallableType]
public enum SPRecycleBinOrderBy
{
	Min = 0,
	[ClientCallable(Name = "DefaultOrderBy")]
	Default = 0,
	Title = 0,
	DirName = 1,
	Author = 2,
	DeletedDate = 3,
	Size = 4,
	DeletedBy = 5,
	None = 6,
	Max = 6
}
