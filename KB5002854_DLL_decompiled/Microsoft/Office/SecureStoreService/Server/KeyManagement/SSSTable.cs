namespace Microsoft.Office.SecureStoreService.Server.KeyManagement;

internal class SSSTable : EncryptedTable
{
	public SSSTable(string name)
		: base(name)
	{
	}

	public static SSSTable Parse(string name, string encryptedColumns, string getPagedDataProc)
	{
		ArgumentValidator.Validate(name, "name");
		ArgumentValidator.Validate(encryptedColumns, "columns");
		ArgumentValidator.Validate("getPagedDataProc", getPagedDataProc);
		string[] array = encryptedColumns.Split(',');
		SSSTable sSSTable = new SSSTable(name);
		string[] array2 = array;
		foreach (string encryptedColumn in array2)
		{
			sSSTable.AddEncryptedColumn(encryptedColumn);
		}
		sSSTable.GetPagedDataProcedureName = getPagedDataProc;
		return sSSTable;
	}

	public override byte[] ReEncryptBlock(byte[] block, byte[] oldSecureKey, byte[] newSecureKey)
	{
		return base.Application.CredentialsManager.SecureStoreCryptoProvider.Reencrypt(block, oldSecureKey, newSecureKey);
	}
}
