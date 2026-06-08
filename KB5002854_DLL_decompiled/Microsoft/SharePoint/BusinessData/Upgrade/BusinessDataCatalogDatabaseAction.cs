using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Upgrade;

internal abstract class BusinessDataCatalogDatabaseAction : SPDatabaseWssAction
{
	private ISqlSession m_session;

	protected BdcServiceDatabase BdcDatabase
	{
		get
		{
			BusinessDataCatalogDatabaseSequence businessDataCatalogDatabaseSequence = base.SPSequence as BusinessDataCatalogDatabaseSequence;
			return businessDataCatalogDatabaseSequence.BdcDatabase;
		}
	}

	protected internal override ISqlSession SqlSession
	{
		get
		{
			if (m_session == null)
			{
				m_session = TransactionalSqlSession.GetSession(BdcDatabase.DatabaseConnectionString);
			}
			return m_session;
		}
	}
}
