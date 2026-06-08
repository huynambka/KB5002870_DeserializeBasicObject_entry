using System;
using System.Globalization;
using System.IO;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

internal class ProjectContentDatabase : IProjectDataStorage
{
	private SPContentDatabase _contentDatabase;

	public SPDatabase SPDatabase => (SPDatabase)(object)_contentDatabase;

	public string Name => ((SPPersistedObject)_contentDatabase).Name;

	public Guid Id => ((SPPersistedObject)_contentDatabase).Id;

	public SPServer Server => ((SPDatabase)_contentDatabase).Server;

	public bool NeedsUpgrade => ((SPPersistedUpgradableObject)_contentDatabase).NeedsUpgrade;

	private ProjectContentDatabase(SPContentDatabase contentDatabase)
	{
		if ((SPPersistedObject)(object)contentDatabase == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("contentDatabase", "SPContentDatabase parameter must be supplied");
		}
		_contentDatabase = contentDatabase;
	}

	internal static ProjectContentDatabase GetInstance(Guid siteId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		try
		{
			SPSite val = new SPSite(siteId);
			try
			{
				if ((SPPersistedObject)(object)val.ContentDatabase == (SPPersistedObject)null)
				{
					ULS.SendTraceTag(4834373u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Unexpected, "ContentDatabase is null for the site with SiteId={0}.", siteId);
					return null;
				}
				ULS.SendTraceTag(4071757u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.VerboseEx, "Getting the Content Database object for Project Site with SiteId={0}", siteId);
				return new ProjectContentDatabase(val.ContentDatabase);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(4071758u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "Cannot find site collection for Project Site with SiteId={0}. Exception was {1}", siteId, ex);
			return null;
		}
	}

	internal static ProjectContentDatabase GetInstance(SPContentDatabase database)
	{
		return new ProjectContentDatabase(database);
	}

	public string GetConnectionString(DatabaseAccessLevel accessLevel)
	{
		if (accessLevel == DatabaseAccessLevel.Admin && !SPFarm.Local.CurrentUserIsAdministrator())
		{
			ULS.SendTraceTag(4736334u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Unexpected, "Failed to get [{0}] access level connection string because current user is not an administrator on the farm (database name=[{1}], Id={2}, server name={3})", accessLevel, Name, Id, ((SPPersistedObject)Server).Name);
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Only Administrator users can obtain the connection string for [{0}] access level", new object[1] { accessLevel }));
		}
		return SPDatabase.DatabaseConnectionString;
	}
}
