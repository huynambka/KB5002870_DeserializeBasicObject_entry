namespace Microsoft.Office.Web.Common.SmartStream;

public interface ISmartStreamSource
{
	ulong GetSize(string streamName);

	byte[] ReadAt(string streamName, ulong offset, uint amountToRead);
}
