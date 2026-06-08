namespace Microsoft.Office.Access.Server;

internal class MSysASOMissingException : AccessServerMessageIdException
{
	internal MSysASOMissingException()
		: base("Cannot find the MSysASO list.")
	{
	}
}
