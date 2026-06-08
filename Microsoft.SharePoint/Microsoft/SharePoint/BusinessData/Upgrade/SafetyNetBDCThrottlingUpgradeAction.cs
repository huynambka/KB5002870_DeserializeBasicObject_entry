using System;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.BusinessData.Upgrade
{
	// Token: 0x020030DD RID: 12509
	[TargetSchemaVersion("15.0.3.0")]
	internal class SafetyNetBDCThrottlingUpgradeAction : BusinessDataCatalogDatabaseAction
	{
		// Token: 0x17009B8D RID: 39821
		// (get) Token: 0x0601E441 RID: 123969 RVA: 0x00A78565 File Offset: 0x00A76765
		public override string Description
		{
			get
			{
				return "New action to add max number of models and max model size specific throttling values to AR_SafetyNetProperties table.";
			}
		}

		// Token: 0x0601E442 RID: 123970 RVA: 0x00A7856C File Offset: 0x00A7676C
		public override void Upgrade()
		{
			base.ExecuteSql("\r\n        IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AR_SafetyNetProperties]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n        BEGIN\r\n\r\n            /* Keep these values in sync with values defined in onet/oim/SystemSpecific/ThrottleScope.cs */\r\n            DECLARE @ThrottleScope_Global int\r\n            SET @ThrottleScope_Global = 0 \r\n\r\n            DECLARE @DefaultProxyId UniqueIdentifier\r\n            SET @DefaultProxyId = '00000000-0000-0000-0000-0000000000000000' /* Guid.Empty */\r\n\r\n            DECLARE @ThrottleType_ModelSize int\r\n            SET @ThrottleType_ModelSize = 6 \r\n\r\n            DECLARE @ThrottleType_MaxNumberOfModels int\r\n            SET @ThrottleType_MaxNumberOfModels = 7 /* Max number of models in a tenant */\r\n\r\n            /* Keep these values in sync with values defined in\r\n               onet/oimshared/SharedService/LoadControllerThrottleData.cs ( PersistedLoadControllerThrottleData::Initialize() )\r\n            */\r\n\r\n            IF NOT EXISTS (SELECT * FROM [dbo].[AR_SafetyNetProperties] WHERE ThrottleScope = @ThrottleScope_Global AND ThrottleType = @ThrottleType_ModelSize)\r\n            BEGIN\r\n                INSERT INTO AR_SafetyNetProperties ( ThrottleScope, ThrottleType, MaxValue, DefaultValue, Enabled, ProxyId ) \r\n                    VALUES ( @ThrottleScope_Global, @ThrottleType_ModelSize, 50000000, 10000000, 0, @DefaultProxyId )   \r\n            END\r\n                     \r\n            IF NOT EXISTS (SELECT * FROM [dbo].[AR_SafetyNetProperties] WHERE ThrottleScope = @ThrottleScope_Global AND ThrottleType = @ThrottleType_MaxNumberOfModels)\r\n            BEGIN\r\n                INSERT INTO AR_SafetyNetProperties ( ThrottleScope, ThrottleType, MaxValue, DefaultValue, Enabled, ProxyId ) \r\n                    VALUES ( @ThrottleScope_Global, @ThrottleType_MaxNumberOfModels, 2000, 1000, 0, @DefaultProxyId )\r\n            END\r\n\r\n        END        \r\n        ");
		}

		// Token: 0x040192FD RID: 103165
		private const string sqlUpdateODataSafetyNetValues = "\r\n        IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AR_SafetyNetProperties]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n        BEGIN\r\n\r\n            /* Keep these values in sync with values defined in onet/oim/SystemSpecific/ThrottleScope.cs */\r\n            DECLARE @ThrottleScope_Global int\r\n            SET @ThrottleScope_Global = 0 \r\n\r\n            DECLARE @DefaultProxyId UniqueIdentifier\r\n            SET @DefaultProxyId = '00000000-0000-0000-0000-0000000000000000' /* Guid.Empty */\r\n\r\n            DECLARE @ThrottleType_ModelSize int\r\n            SET @ThrottleType_ModelSize = 6 \r\n\r\n            DECLARE @ThrottleType_MaxNumberOfModels int\r\n            SET @ThrottleType_MaxNumberOfModels = 7 /* Max number of models in a tenant */\r\n\r\n            /* Keep these values in sync with values defined in\r\n               onet/oimshared/SharedService/LoadControllerThrottleData.cs ( PersistedLoadControllerThrottleData::Initialize() )\r\n            */\r\n\r\n            IF NOT EXISTS (SELECT * FROM [dbo].[AR_SafetyNetProperties] WHERE ThrottleScope = @ThrottleScope_Global AND ThrottleType = @ThrottleType_ModelSize)\r\n            BEGIN\r\n                INSERT INTO AR_SafetyNetProperties ( ThrottleScope, ThrottleType, MaxValue, DefaultValue, Enabled, ProxyId ) \r\n                    VALUES ( @ThrottleScope_Global, @ThrottleType_ModelSize, 50000000, 10000000, 0, @DefaultProxyId )   \r\n            END\r\n                     \r\n            IF NOT EXISTS (SELECT * FROM [dbo].[AR_SafetyNetProperties] WHERE ThrottleScope = @ThrottleScope_Global AND ThrottleType = @ThrottleType_MaxNumberOfModels)\r\n            BEGIN\r\n                INSERT INTO AR_SafetyNetProperties ( ThrottleScope, ThrottleType, MaxValue, DefaultValue, Enabled, ProxyId ) \r\n                    VALUES ( @ThrottleScope_Global, @ThrottleType_MaxNumberOfModels, 2000, 1000, 0, @DefaultProxyId )\r\n            END\r\n\r\n        END        \r\n        ";
	}
}
