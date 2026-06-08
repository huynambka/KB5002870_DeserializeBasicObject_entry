using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPWebServerAction : SPAction
{
	public override void Commit()
	{
	}

	public override void Rollback()
	{
	}

	internal void TryCopyDirectory(string srcDir, string destDir, bool recursive, SPProvisioningAssistant.OverwriteSetting over)
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			try
			{
				SPProvisioningAssistant.CopyDirectory(new DirectoryInfo(srcDir), destDir, SPAclGroupAccessLevel.WSSWPG_ReadExecute, recursive, over);
				return;
			}
			catch (IOException ex)
			{
				base.Log.ErrorTag(2458580u, string.Format(CultureInfo.InvariantCulture, "Error upgrading {0} directory to {1}. {2}", new object[3] { srcDir, destDir, ex.Message }));
				return;
			}
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		if (!administrationOperation.DoDirectoryCopy(srcDir, destDir, 1, recursive, (int)over))
		{
			base.Log.ErrorTag(2458581u, string.Format(CultureInfo.InvariantCulture, "Error upgrading {0} directory to {1}", new object[2] { srcDir, destDir }));
		}
	}

	internal void TryDeleteFile(string filePath)
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			try
			{
				File.Delete(filePath);
				return;
			}
			catch (IOException ex)
			{
				base.Log.ErrorTag(2458582u, string.Format(CultureInfo.InvariantCulture, "Error deleting file {0}. {1}", new object[2] { filePath, ex }));
				return;
			}
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		if (!administrationOperation.DoFileDelete(filePath))
		{
			base.Log.ErrorTag(2458583u, string.Format(CultureInfo.InvariantCulture, "Error deleting file {0}.", new object[1] { filePath }));
		}
	}
}
