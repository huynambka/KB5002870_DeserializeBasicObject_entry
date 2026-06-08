namespace Microsoft.SharePoint;

internal enum SPFileStreamType : byte
{
	NeedForFullFile = 0,
	LeafData = 1,
	ObjectData = 2,
	PreBeta1Max = 3,
	Unknown = 3,
	LeafOrOdbData = 10,
	NeedForFullFile2 = 11,
	HashedData = 12,
	HashedLeafOrOdbData = 13
}
