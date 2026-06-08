using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CEE RID: 11502
	internal class AddTableValuedTypeUpgradeAction : ISchemaUpgradeAction
	{
		// Token: 0x17009132 RID: 37170
		// (get) Token: 0x0601BD60 RID: 114016 RVA: 0x00975FB1 File Offset: 0x009741B1
		// (set) Token: 0x0601BD61 RID: 114017 RVA: 0x00975FB9 File Offset: 0x009741B9
		private TableValuedParameter TableValuedParameter { get; set; }

		// Token: 0x17009133 RID: 37171
		// (get) Token: 0x0601BD62 RID: 114018 RVA: 0x00975FC2 File Offset: 0x009741C2
		// (set) Token: 0x0601BD63 RID: 114019 RVA: 0x00975FCA File Offset: 0x009741CA
		public bool UpdateIfExisting { get; set; }

		// Token: 0x0601BD64 RID: 114020 RVA: 0x00975FD3 File Offset: 0x009741D3
		public AddTableValuedTypeUpgradeAction(TableValuedParameter tvp)
		{
			this.TableValuedParameter = tvp;
			this.UpdateIfExisting = false;
		}

		// Token: 0x0601BD65 RID: 114021 RVA: 0x00975FEC File Offset: 0x009741EC
		private void GenerateUpgradeScript(SqlSchema schema, TextWriter tw)
		{
			SPDataAccessPermissionManager spdataAccessPermissionManager = new SPDataAccessPermissionManager(schema.SchemaName);
			schema.GenerateTVP(this.TableValuedParameter, tw, spdataAccessPermissionManager, true);
		}

		// Token: 0x0601BD66 RID: 114022 RVA: 0x00976014 File Offset: 0x00974214
		public void UpdateSchema(SqlSchema schema, TextWriter tw)
		{
			if (this.UpdateIfExisting)
			{
				schema.TVPs.Remove(this.TableValuedParameter.Name);
			}
			schema.TVPs.Add(this.TableValuedParameter.Name, this.TableValuedParameter);
			if (tw != null)
			{
				this.GenerateUpgradeScript(schema, tw);
			}
		}
	}
}
