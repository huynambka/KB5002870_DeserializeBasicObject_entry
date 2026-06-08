namespace Microsoft.SharePoint.Administration.Backup;

internal abstract class SPBackupDevice
{
	public abstract string Location { get; set; }

	public virtual int BlockSize => -1;
}
