using System;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001782 RID: 6018
	internal class FieldTemplateObjectHelper : ObjectHelper
	{
		// Token: 0x0600F997 RID: 63895 RVA: 0x00619D13 File Offset: 0x00617F13
		protected FieldTemplateObjectHelper()
		{
		}

		// Token: 0x0600F998 RID: 63896 RVA: 0x00619D1B File Offset: 0x00617F1B
		public FieldTemplateObjectHelper(SPSite site, SqlSession sqlSession)
			: base(site, sqlSession)
		{
		}

		// Token: 0x0600F999 RID: 63897 RVA: 0x00619D25 File Offset: 0x00617F25
		public override void RetrieveData(ExportObject exportObject)
		{
			exportObject.Type = typeof(DeploymentFieldTemplate);
		}

		// Token: 0x0600F99A RID: 63898 RVA: 0x00619D37 File Offset: 0x00617F37
		protected override SqlCommand GetNextBatchQuery()
		{
			return null;
		}
	}
}
