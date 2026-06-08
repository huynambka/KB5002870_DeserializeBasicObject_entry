namespace Microsoft.Office.Server.Search.Connector;

public interface IText
{
	string Extension { get; }

	string ContentType { get; }

	byte[] Contents { get; }
}
