using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003152 RID: 12626
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.102.0")]
	internal class AddDefaultValueForAbsLocator : SPContentDatabaseAction
	{
		// Token: 0x17009C5E RID: 40030
		// (get) Token: 0x0601E599 RID: 124313 RVA: 0x00A798FF File Offset: 0x00A77AFF
		public override string Description
		{
			get
			{
				return "Add Default Value for AbsLocator in DocStreams";
			}
		}

		// Token: 0x0601E59A RID: 124314 RVA: 0x00A79908 File Offset: 0x00A77B08
		public override void Upgrade()
		{
			string text = "\r\n            -- IF a default value constraint does not currently exist for this column\r\n            IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE default_object_id != 0 AND OBJECT_NAME(object_id) = 'DocStreams' AND name = 'ABSLocatorId')\r\n            BEGIN\r\n                -- In our other code, we don't name the constraint, so we will do the same behavior.\r\n                ALTER TABLE [dbo].[DocStreams] ADD  DEFAULT ('') FOR [ABSLocatorID]\r\n            END";
			base.ExecuteDataDefinitionMethod(this.SqlSession, text);
		}
	}
}
