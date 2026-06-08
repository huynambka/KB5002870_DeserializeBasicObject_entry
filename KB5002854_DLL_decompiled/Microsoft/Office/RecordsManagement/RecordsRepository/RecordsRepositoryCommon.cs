using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

public static class RecordsRepositoryCommon
{
	public const int RecordsRepositoryWebTemplateID = 14483;

	public static bool IsRecordCenterWeb(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return web.WebTemplateId == 14483;
	}
}
