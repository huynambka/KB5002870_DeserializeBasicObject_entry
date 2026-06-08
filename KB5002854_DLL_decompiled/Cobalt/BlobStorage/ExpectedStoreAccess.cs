namespace Cobalt.BlobStorage;

public class ExpectedStoreAccess
{
	public static readonly ExpectedStoreAccess FullAccess = new ExpectedStoreAccess(null, null, null);

	public Error Read { get; private set; }

	public Error Write { get; private set; }

	public Error ReviewWrite { get; private set; }

	public ExpectedStoreAccess(Error read, Error write, Error reviewWrite)
	{
		Read = read;
		Write = write;
		ReviewWrite = reviewWrite;
	}

	public override string ToString()
	{
		return $"Read={Read}, Write={Write}, ReviewWrite={ReviewWrite}";
	}
}
