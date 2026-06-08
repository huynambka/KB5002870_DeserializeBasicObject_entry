using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RecycleBinItemState")]
[SubsetCallableType]
public enum SPRecycleBinItemState
{
	[ClientCallable(Name = "None")]
	InvalidStage,
	FirstStageRecycleBin,
	SecondStageRecycleBin
}
