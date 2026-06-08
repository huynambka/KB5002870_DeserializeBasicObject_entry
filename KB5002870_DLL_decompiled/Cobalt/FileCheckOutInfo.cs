namespace Cobalt;

public class FileCheckOutInfo
{
	public CheckOutType CheckOutType { get; private set; }

	public string CheckedOutByUsername { get; private set; }

	public FileCheckOutInfo()
		: this(CheckOutType.None, string.Empty)
	{
	}

	public FileCheckOutInfo(CheckOutType checkOutType, string checkedOutByUsername)
	{
		CheckOutType = checkOutType;
		CheckedOutByUsername = checkedOutByUsername;
	}
}
