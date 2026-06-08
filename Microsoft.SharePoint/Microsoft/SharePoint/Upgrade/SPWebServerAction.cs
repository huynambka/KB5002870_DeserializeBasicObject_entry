using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003250 RID: 12880
	internal abstract class SPWebServerAction : SPAction
	{
		// Token: 0x0601E90C RID: 125196 RVA: 0x00A86734 File Offset: 0x00A84934
		public override void Commit()
		{
		}

		// Token: 0x0601E90D RID: 125197 RVA: 0x00A86736 File Offset: 0x00A84936
		public override void Rollback()
		{
		}

		// Token: 0x0601E90E RID: 125198 RVA: 0x00A86738 File Offset: 0x00A84938
		internal void TryCopyDirectory(string srcDir, string destDir, bool recursive, Microsoft.SharePoint.Administration.SPProvisioningAssistant.OverwriteSetting over)
		{
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				try
				{
					Microsoft.SharePoint.Administration.SPProvisioningAssistant.CopyDirectory(new DirectoryInfo(srcDir), destDir, Microsoft.SharePoint.Administration.SPAclGroupAccessLevel.WSSWPG_ReadExecute, recursive, over);
					return;
				}
				catch (IOException ex)
				{
					base.Log.ErrorTag(2458580U, string.Format(CultureInfo.InvariantCulture, "Error upgrading {0} directory to {1}. {2}", new object[] { srcDir, destDir, ex.Message }));
					return;
				}
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation.DoDirectoryCopy(srcDir, destDir, 1, recursive, (int)over))
			{
				base.Log.ErrorTag(2458581U, string.Format(CultureInfo.InvariantCulture, "Error upgrading {0} directory to {1}", new object[] { srcDir, destDir }));
			}
		}

		// Token: 0x0601E90F RID: 125199 RVA: 0x00A867EC File Offset: 0x00A849EC
		internal void TryDeleteFile(string filePath)
		{
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				try
				{
					File.Delete(filePath);
					return;
				}
				catch (IOException ex)
				{
					base.Log.ErrorTag(2458582U, string.Format(CultureInfo.InvariantCulture, "Error deleting file {0}. {1}", new object[] { filePath, ex }));
					return;
				}
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation.DoFileDelete(filePath))
			{
				base.Log.ErrorTag(2458583U, string.Format(CultureInfo.InvariantCulture, "Error deleting file {0}.", new object[] { filePath }));
			}
		}
	}
}
