using System;

namespace Microsoft.SharePoint;

[Serializable]
public abstract class SPMigrationParameters
{
	public byte[] Key { get; set; }

	public SPMigrationJobEncryptionMethod EncryptionMethod { get; set; }

	public int UserId { get; set; }

	public SPUserToken UserToken { get; set; }

	public bool IsMove { get; set; }

	public bool IsCrossGeoCopy { get; set; }

	public SPMigrationParameters()
	{
		EncryptionMethod = SPMigrationJobEncryptionMethod.None;
	}
}
