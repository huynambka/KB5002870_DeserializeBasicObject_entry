using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FileLevel", ServerTypeId = "0d15651c-56c0-4c6a-8c86-555d0187e6f9")]
[SubsetCallableType]
public enum SPFileLevel : byte
{
	Published = 1,
	Draft = 2,
	Checkout = byte.MaxValue
}
