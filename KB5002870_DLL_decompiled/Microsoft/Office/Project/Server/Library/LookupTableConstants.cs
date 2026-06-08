using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

[ClientCallableType(ServerTypeId = "740A69C7-26EC-41EB-84D2-AE1C0587FFCF")]
public enum LookupTableConstants
{
	MaxSeparatorLength = 3,
	AnyLengthSequence = 0,
	MinValueLength = 1,
	MaxValueLength = 255,
	MaxDescriptionLength = 255,
	MinLevel = 1,
	MaxLevel = 255,
	NoSortOrder = 0
}
