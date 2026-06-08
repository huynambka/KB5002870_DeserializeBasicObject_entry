using System;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

[Flags]
internal enum SharePointPersonProperties
{
	None = 0,
	Self = 1,
	Manager = 2,
	Directs = 4,
	Peers = 8,
	WorkingWith = 0x10,
	BothWorkWith = 0x20,
	RelatedPeople = 0x40
}
