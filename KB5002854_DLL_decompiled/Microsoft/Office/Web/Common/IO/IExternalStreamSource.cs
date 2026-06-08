namespace Microsoft.Office.Web.Common.IO;

public interface IExternalStreamSource
{
	ulong GetSize();

	byte[] ReadAt(ulong offset, uint amountToRead);
}
