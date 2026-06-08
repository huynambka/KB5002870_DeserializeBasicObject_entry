using System;
using System.Data.SqlClient;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal sealed class WebObjectHelper : ObjectHelper
{
	private ObjectManager m_objectManager;

	public WebObjectHelper(SPSite site, SqlSession sqlSession, ObjectManager objectManager)
		: base(site, sqlSession)
	{
		m_objectManager = objectManager;
	}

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
			((ExportObjectManager)m_objectManager).IgnoredWebsMap[exportObject.Id] = true;
		}
		catch (FileNotFoundException)
		{
			exportObject.IgnoreForExport = true;
			((ExportObjectManager)m_objectManager).IgnoredWebsMap[exportObject.Id] = true;
		}
		exportObject.Type = typeof(SPWeb);
	}

	protected override SqlCommand GetNextBatchQuery()
	{
		throw new NotImplementedException();
	}
}
