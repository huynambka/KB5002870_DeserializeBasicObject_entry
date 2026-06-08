using System;
using System.Data.SqlClient;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020018AE RID: 6318
	internal sealed class WebObjectHelper : ObjectHelper
	{
		// Token: 0x0600FFE4 RID: 65508 RVA: 0x0064B5C3 File Offset: 0x006497C3
		public WebObjectHelper(SPSite site, SqlSession sqlSession, ObjectManager objectManager)
			: base(site, sqlSession)
		{
			this.m_objectManager = objectManager;
		}

		// Token: 0x0600FFE5 RID: 65509 RVA: 0x0064B5D4 File Offset: 0x006497D4
		public override void RetrieveData(ExportObject exportObject)
		{
			try
			{
				if (!exportObject.IsDeleted && !exportObject.IsSiteRename)
				{
					exportObject.SPObject = base.Site.OpenWeb(exportObject.Id);
				}
			}
			catch (UnauthorizedAccessException)
			{
				exportObject.IgnoreForExport = true;
				((ExportObjectManager)this.m_objectManager).IgnoredWebsMap[exportObject.Id] = true;
			}
			catch (FileNotFoundException)
			{
				exportObject.IgnoreForExport = true;
				((ExportObjectManager)this.m_objectManager).IgnoredWebsMap[exportObject.Id] = true;
			}
			exportObject.Type = typeof(SPWeb);
		}

		// Token: 0x0600FFE6 RID: 65510 RVA: 0x0064B684 File Offset: 0x00649884
		protected override SqlCommand GetNextBatchQuery()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400A0D7 RID: 41175
		private ObjectManager m_objectManager;
	}
}
