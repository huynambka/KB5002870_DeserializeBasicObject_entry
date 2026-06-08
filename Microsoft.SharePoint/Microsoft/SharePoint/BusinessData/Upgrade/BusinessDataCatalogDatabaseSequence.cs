using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.BusinessData.Upgrade
{
	// Token: 0x02003337 RID: 13111
	[Guid("E34E3D5B-B8E9-4cde-B1E5-DDFD5645C611")]
	[TargetSchemaVersion("15.0.3.0")]
	[BackwardsCompatibleSchemaVersion("15.0.3.0")]
	[ActionBaseType(typeof(BusinessDataCatalogDatabaseAction))]
	[TargetUpgradableObject(typeof(BdcServiceDatabase))]
	internal class BusinessDataCatalogDatabaseSequence : SPDatabaseWssSequence
	{
		// Token: 0x17009EEB RID: 40683
		// (get) Token: 0x0601EC75 RID: 126069 RVA: 0x00A992BB File Offset: 0x00A974BB
		internal BdcServiceDatabase BdcDatabase
		{
			get
			{
				return base.UpgradableObject as BdcServiceDatabase;
			}
		}

		// Token: 0x17009EEC RID: 40684
		// (get) Token: 0x0601EC76 RID: 126070 RVA: 0x00A992C8 File Offset: 0x00A974C8
		protected override string DatabaseConnectionString
		{
			get
			{
				return this.BdcDatabase.DatabaseConnectionString;
			}
		}
	}
}
