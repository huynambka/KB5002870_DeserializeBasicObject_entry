using System;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001761 RID: 5985
	internal sealed class AlertObjectHelper : ObjectHelper
	{
		// Token: 0x0600F7FE RID: 63486 RVA: 0x0060CAE0 File Offset: 0x0060ACE0
		public AlertObjectHelper(SPSite site, SqlSession sqlSession, SPDeploymentSettings settings)
			: base(site, sqlSession, settings)
		{
		}

		// Token: 0x0600F7FF RID: 63487 RVA: 0x0060CAEB File Offset: 0x0060ACEB
		public override void RetrieveData(ExportObject exportObject)
		{
			if (!exportObject.IsDeleted)
			{
				this.RetrieveDataFromDatabase(exportObject);
			}
			exportObject.Type = typeof(SPAlert);
		}

		// Token: 0x0600F800 RID: 63488 RVA: 0x0060CB10 File Offset: 0x0060AD10
		protected override SqlCommand GetNextBatchQuery()
		{
			return SPStoredProceduresContent.proc_DeplGetAlertData(new Guid?(base.Site.ID), new int?(this.m_lastObjectOrdinal));
		}
	}
}
