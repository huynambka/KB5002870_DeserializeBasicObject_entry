namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverStealOption
{
	ColdBuffer = 1,
	DecommitPage = 16,
	ForShortTermUse = 4,
	NoStealOption = 0,
	NoZeroing = 8,
	PartOfReservation = 2
}
