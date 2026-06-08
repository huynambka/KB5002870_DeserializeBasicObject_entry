using System.Globalization;

namespace AbsBlobStore.Migration;

public class StorageAccountPair
{
	public MigrationStorageAccountInfo Primary { get; set; }

	public MigrationStorageAccountInfo DR { get; set; }

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "[Primary Account: {0}; DR Account: {1}]", new object[2] { Primary, DR });
	}
}
