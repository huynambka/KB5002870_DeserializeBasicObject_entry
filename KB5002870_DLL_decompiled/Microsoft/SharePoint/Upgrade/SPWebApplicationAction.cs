using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPWebApplicationAction : SPAction
{
	private SPWebApplication m_webApp;

	public SPWebApplication WssWebApplication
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

	public override void Commit()
	{
	}

	public override void Rollback()
	{
	}
}
