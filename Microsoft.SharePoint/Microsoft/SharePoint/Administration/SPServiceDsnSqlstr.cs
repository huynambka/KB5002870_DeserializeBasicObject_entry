using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009C8 RID: 2504
	internal static class SPServiceDsnSqlstr
	{
		// Token: 0x04003D9B RID: 15771
		internal static readonly string SetSubscriptionMap = "\r\n                IF EXISTS (SELECT * FROM sys.objects AS so JOIN sys.schemas AS ss ON ss.schema_id = so.schema_id WHERE so.name = 'SubscriptionMap' AND ss.name = 'global')\r\n                BEGIN\r\n                    IF EXISTS (SELECT 1 FROM global.SubscriptionMap WHERE SubscriptionId = @SubscriptionId)\r\n                    BEGIN\r\n                        UPDATE \r\n                            global.SubscriptionMap\r\n                        SET\r\n                            {0}\r\n                        WHERE\r\n                            SubscriptionId = @SubscriptionId\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        INSERT INTO\r\n                            global.SubscriptionMap (SubscriptionId, {1})\r\n                        VALUES\r\n                            (@SubscriptionId, @flags)\r\n                    END\r\n                END\r\n                ";

		// Token: 0x04003D9C RID: 15772
		internal static readonly string ResetSubscriptionMap = "\r\n                IF EXISTS (SELECT * FROM sys.objects AS so JOIN sys.schemas AS ss ON ss.schema_id = so.schema_id WHERE so.name = 'SubscriptionMap' AND ss.name = 'global')\r\n                BEGIN\r\n                    IF EXISTS (SELECT 1 FROM global.SubscriptionMap WHERE SubscriptionId = @SubscriptionId)\r\n                    BEGIN\r\n                        UPDATE \r\n                            global.SubscriptionMap\r\n                        SET\r\n                            {0}\r\n                        WHERE\r\n                            SubscriptionId = @SubscriptionId\r\n\r\n                        DELETE FROM \r\n                            [global].[SubscriptionMap] \r\n                        WHERE \r\n                            SubscriptionId = @SubscriptionId\r\n                            AND ISNULL(Project, 0) = 0 \r\n                            AND ISNULL(BDC, 0) = 0 \r\n                            AND ISNULL(SecureStore, 0) = 0 \r\n                            AND ISNULL(AppManagement, 0) = 0 \r\n                            AND ISNULL(UserProfile, 0) = 0 \r\n                            AND ISNULL(Taxonomy, 0) = 0 \r\n                            AND ISNULL(SiteSubscription, 0) = 0\r\n                    END\r\n                END\r\n                ";

		// Token: 0x04003D9D RID: 15773
		internal static readonly string GetExtensionMapFromGlobalSchema = "\r\n                IF EXISTS (SELECT * FROM sys.objects AS so JOIN sys.schemas AS ss ON ss.schema_id = so.schema_id WHERE so.name = 'SubscriptionMap' AND ss.name = 'global')\r\n                BEGIN\r\n                    IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[global].[SubscriptionMap]') AND name = 'SiteSubscription')\r\n                    BEGIN\r\n                        execute sp_executesql N'SELECT SubscriptionId, Project, BDC, SecureStore, AppManagement, UserProfile, Taxonomy, SiteSubscription, NULL FROM global.SubscriptionMap'\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        execute sp_executesql N'SELECT SubscriptionId, Project, BDC, SecureStore, AppManagement, UserProfile, Taxonomy, NULL, NULL FROM global.SubscriptionMap'\r\n                    END\r\n                END";

		// Token: 0x04003D9E RID: 15774
		internal static readonly string GetSubscriptionMap = "\r\n                IF EXISTS (SELECT * FROM sys.objects AS so JOIN sys.schemas AS ss ON ss.schema_id = so.schema_id WHERE so.name = 'SubscriptionMap' AND ss.name = 'global')\r\n                BEGIN\r\n                    SELECT {0} FROM global.SubscriptionMap WHERE SubscriptionId = @SubscriptionId\r\n                END";

		// Token: 0x04003D9F RID: 15775
		internal static readonly string QuerySites = "\r\n                SELECT \r\n                    DISTINCT CAST(SubscriptionId AS uniqueidentifier) \r\n                FROM \r\n                    AllSites WITH (NOLOCK) \r\n                WHERE \r\n                    SubscriptionId IS NOT NULL\r\n\r\n                SELECT COUNT(1) From AllSites WHERE HostHeader like 'fundamental_donotdelete_%'\r\n                ";
	}
}
