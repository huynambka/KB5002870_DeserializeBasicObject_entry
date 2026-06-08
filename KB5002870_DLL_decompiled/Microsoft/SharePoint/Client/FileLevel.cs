namespace Microsoft.SharePoint.Client;

public enum FileLevel : byte
{
	Published = 1,
	Draft = 2,
	Checkout = byte.MaxValue
}
