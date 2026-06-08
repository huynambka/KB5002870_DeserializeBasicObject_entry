using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup;

[Guid("B2515D38-3CEB-4FA3-B89F-AFE7F80A42B9")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class SPSiteCollectionBackupJobDefinition : SPUnattachedContentDatabaseJobDefinition
{
	[Persisted]
	private bool m_Overwrite;

	[Persisted]
	private string m_Filename;

	public override string DisplayName => SPResource.GetString("SiteCollectionBackupTimerJobName");

	public string Filename => m_Filename;

	public bool Overwrite => m_Overwrite;

	public override string Description => SPResource.GetString("SiteCollectionJobDefinitionDesctiption");

	public SPSiteCollectionBackupJobDefinition()
	{
	}

	public SPSiteCollectionBackupJobDefinition(SPSite site, string filename, bool overwrite)
		: base("Site Collection Backup", site)
	{
		m_Filename = filename;
		m_Overwrite = overwrite;
	}

	public override void Run()
	{
		string text = base.SiteCollectionUrl.Trim('/');
		validateFileName();
		ULSEvent.eventWSSSiteCollectionBackupRestoreInformation.Send(SPResource.GetString("BackupLowercase"), base.RequestedBy, text, Filename);
		base.Database.Sites.Backup(text, Filename, Overwrite);
	}

	private void validateFileName()
	{
		if (File.Exists(Filename) && !Overwrite)
		{
			throw new SPException(SPResource.GetString("BackupFileAlreadyExists", Filename));
		}
		if (Directory.Exists(Filename))
		{
			throw new SPException(SPResource.GetString("BackupFileIsExistingDirectory", Filename));
		}
		string directoryName = Path.GetDirectoryName(Filename);
		if (string.IsNullOrEmpty(directoryName))
		{
			throw new SPException(SPResource.GetString("BackupDirEmpty"));
		}
		if (!Directory.Exists(directoryName))
		{
			throw new SPException(SPResource.GetString("BackupDirNotFound", directoryName, Environment.UserDomainName, Environment.UserName));
		}
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(directoryName);
				directoryInfo.GetFiles();
			}
		}
		catch (Exception ex)
		{
			throw new SPException(ex.Message);
		}
	}
}
