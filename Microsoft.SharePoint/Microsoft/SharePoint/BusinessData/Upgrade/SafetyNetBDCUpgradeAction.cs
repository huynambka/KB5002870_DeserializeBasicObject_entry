using System;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.BusinessData.Upgrade
{
	// Token: 0x020030DB RID: 12507
	[TargetSchemaVersion("15.0.1.0")]
	internal class SafetyNetBDCUpgradeAction : BusinessDataCatalogDatabaseAction
	{
		// Token: 0x17009B8B RID: 39819
		// (get) Token: 0x0601E43B RID: 123963 RVA: 0x00A7852D File Offset: 0x00A7672D
		public override string Description
		{
			get
			{
				return "New action to add OData specific throttling values to AR_SafetyNetProperties table.";
			}
		}

		// Token: 0x0601E43C RID: 123964 RVA: 0x00A78534 File Offset: 0x00A76734
		public override void Upgrade()
		{
			base.ExecuteSql("\r\n        IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AR_SafetyNetProperties]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n        BEGIN\r\n\r\n            /* Keep these values in sync with values defined in onet/oim/SystemSpecific/ThrottleScope.cs */\r\n            DECLARE @ThrottleScope_OData int\r\n            SET @ThrottleScope_OData = 5 \r\n\r\n            DECLARE @DefaultProxyId UniqueIdentifier\r\n            SET @DefaultProxyId = '00000000-0000-0000-0000-0000000000000000' /* Guid.Empty */\r\n\r\n            DECLARE @ThrottleType_Size int\r\n            SET @ThrottleType_Size = 2 /* Size */\r\n\r\n            DECLARE @ThrottleType_Timeout int\r\n            SET @ThrottleType_Timeout = 4 /* Timeout */\r\n\r\n            /* Keep these values in sync with values defined in\r\n               onet/oimshared/SharedService/LoadControllerThrottleData.cs ( PersistedLoadControllerThrottleData::Initialize() )\r\n            */\r\n\r\n            IF NOT EXISTS (SELECT * FROM [dbo].[AR_SafetyNetProperties] WHERE ThrottleScope = @ThrottleScope_OData AND ThrottleType = @ThrottleType_Size)\r\n            BEGIN\r\n                INSERT INTO AR_SafetyNetProperties ( ThrottleScope, ThrottleType, MaxValue, DefaultValue, Enabled, ProxyId ) \r\n                    VALUES ( @ThrottleScope_OData, @ThrottleType_Size, 150000000, 3000000, 1, @DefaultProxyId )   \r\n            END\r\n                     \r\n            IF NOT EXISTS (SELECT * FROM [dbo].[AR_SafetyNetProperties] WHERE ThrottleScope = @ThrottleScope_OData AND ThrottleType = @ThrottleType_Timeout)\r\n            BEGIN\r\n                INSERT INTO AR_SafetyNetProperties ( ThrottleScope, ThrottleType, MaxValue, DefaultValue, Enabled, ProxyId ) \r\n                    VALUES ( @ThrottleScope_OData, @ThrottleType_Timeout, 600000, 180000, 1, @DefaultProxyId )\r\n            END\r\n\r\n        END        \r\n        ");
		}

		// Token: 0x040192FB RID: 103163
		private const string sqlUpdateODataSafetyNetValues = "\r\n        IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AR_SafetyNetProperties]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n        BEGIN\r\n\r\n            /* Keep these values in sync with values defined in onet/oim/SystemSpecific/ThrottleScope.cs */\r\n            DECLARE @ThrottleScope_OData int\r\n            SET @ThrottleScope_OData = 5 \r\n\r\n            DECLARE @DefaultProxyId UniqueIdentifier\r\n            SET @DefaultProxyId = '00000000-0000-0000-0000-0000000000000000' /* Guid.Empty */\r\n\r\n            DECLARE @ThrottleType_Size int\r\n            SET @ThrottleType_Size = 2 /* Size */\r\n\r\n            DECLARE @ThrottleType_Timeout int\r\n            SET @ThrottleType_Timeout = 4 /* Timeout */\r\n\r\n            /* Keep these values in sync with values defined in\r\n               onet/oimshared/SharedService/LoadControllerThrottleData.cs ( PersistedLoadControllerThrottleData::Initialize() )\r\n            */\r\n\r\n            IF NOT EXISTS (SELECT * FROM [dbo].[AR_SafetyNetProperties] WHERE ThrottleScope = @ThrottleScope_OData AND ThrottleType = @ThrottleType_Size)\r\n            BEGIN\r\n                INSERT INTO AR_SafetyNetProperties ( ThrottleScope, ThrottleType, MaxValue, DefaultValue, Enabled, ProxyId ) \r\n                    VALUES ( @ThrottleScope_OData, @ThrottleType_Size, 150000000, 3000000, 1, @DefaultProxyId )   \r\n            END\r\n                     \r\n            IF NOT EXISTS (SELECT * FROM [dbo].[AR_SafetyNetProperties] WHERE ThrottleScope = @ThrottleScope_OData AND ThrottleType = @ThrottleType_Timeout)\r\n            BEGIN\r\n                INSERT INTO AR_SafetyNetProperties ( ThrottleScope, ThrottleType, MaxValue, DefaultValue, Enabled, ProxyId ) \r\n                    VALUES ( @ThrottleScope_OData, @ThrottleType_Timeout, 600000, 180000, 1, @DefaultProxyId )\r\n            END\r\n\r\n        END        \r\n        ";
	}
}
