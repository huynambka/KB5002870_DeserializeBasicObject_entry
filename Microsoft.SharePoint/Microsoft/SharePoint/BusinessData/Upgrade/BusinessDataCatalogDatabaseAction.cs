using System;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Upgrade
{
	// Token: 0x020030DA RID: 12506
	internal abstract class BusinessDataCatalogDatabaseAction : SPDatabaseWssAction
	{
		// Token: 0x17009B89 RID: 39817
		// (get) Token: 0x0601E438 RID: 123960 RVA: 0x00A784E0 File Offset: 0x00A766E0
		protected BdcServiceDatabase BdcDatabase
		{
			get
			{
				BusinessDataCatalogDatabaseSequence businessDataCatalogDatabaseSequence = base.SPSequence as BusinessDataCatalogDatabaseSequence;
				return businessDataCatalogDatabaseSequence.BdcDatabase;
			}
		}

		// Token: 0x17009B8A RID: 39818
		// (get) Token: 0x0601E439 RID: 123961 RVA: 0x00A784FF File Offset: 0x00A766FF
		protected internal override ISqlSession SqlSession
		{
			get
			{
				if (this.m_session == null)
				{
					this.m_session = TransactionalSqlSession.GetSession(this.BdcDatabase.DatabaseConnectionString);
				}
				return this.m_session;
			}
		}

		// Token: 0x040192FA RID: 103162
		private ISqlSession m_session;
	}
}
