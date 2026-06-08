namespace Microsoft.SharePoint.Utilities;

internal struct DiffElement
{
	internal DiffAction action;

	internal int location;

	internal string inserted;
}
