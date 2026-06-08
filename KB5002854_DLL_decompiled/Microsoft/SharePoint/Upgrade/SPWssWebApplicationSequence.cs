using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPWebApplicationAction))]
[Guid("5B4E1EA0-E7C0-4295-B333-85B7FC50281E")]
[TargetSchemaVersion("16.0.43.2")]
[TargetUpgradableObject(typeof(SPWebApplication))]
internal class SPWssWebApplicationSequence : SPPersistedObjectWssSequence
{
	private SPWebApplication m_webApp;

	private SPWebApplication WebApplication
	{
		get
		{
			if (m_webApp == null)
			{
				m_webApp = base.UpgradableObject as SPWebApplication;
			}
			return m_webApp;
		}
	}

	public override void AddNextLevelObjects()
	{
		base.AddNextLevelObjects();
		if (SPManager.Instance.SkipDatabase)
		{
			base.Log.DebugTag(7627681u, string.Format(CultureInfo.InvariantCulture, "Web application [{0}] is skipping adding Content Databases to hierarchy", new object[1] { WebApplication }));
			return;
		}
		if (WebApplication.ContentDatabases != null)
		{
			foreach (SPContentDatabase contentDatabase in WebApplication.ContentDatabases)
			{
				if (contentDatabase == null)
				{
					base.Log.DebugTag(2459811u, string.Format(CultureInfo.InvariantCulture, "Web application [{0}] has a null db in its content db collection", new object[1] { WebApplication }));
				}
				else
				{
					contentDatabase.UpgradeContext[typeof(SPWebApplication)] = WebApplication;
				}
			}
		}
		base.HierarchyManager.AddNextLevelObjects(WebApplication, WebApplication.ContentDatabases);
	}
}
