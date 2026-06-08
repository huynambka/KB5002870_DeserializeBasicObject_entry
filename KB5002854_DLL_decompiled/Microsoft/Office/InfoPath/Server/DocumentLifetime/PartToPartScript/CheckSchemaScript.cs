using System;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime.PartToPartScript;

internal sealed class CheckSchemaScript : IPartToPartScriptEntry
{
	internal CheckSchemaScript()
	{
	}

	public void Execute(Document document)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (document.Solution.DataAdapters.MainQueryAdapter is Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterListDataProvider { Name: var name } dataAdapterListDataProvider)
		{
			DataAdapterListDataProvider dataAdapterListDataProvider2 = document.DataAdapters[name] as DataAdapterListDataProvider;
			Guid publicListId = dataAdapterListDataProvider2.GetPublicListId();
			SPContentTypeId contentTypeId = default(SPContentTypeId);
			((SPContentTypeId)(ref contentTypeId))._002Ector(dataAdapterListDataProvider2.GetPublicContentTypeId());
			string publicSiteUrl = dataAdapterListDataProvider2.GetPublicSiteUrl();
			SPWeb val = SiteAndWebCache.Fetch().EnsureWeb(publicSiteUrl);
			SPList list = val.Lists[publicListId];
			dataAdapterListDataProvider.CheckSchema(list, contentTypeId, out var _, out var _);
		}
		else if (!(document.Solution.DataAdapters.MainQueryAdapter is Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterBdcQuery))
		{
			throw new InvalidOperationException();
		}
	}

	public bool TryExecute(Document document, out Exception exception)
	{
		try
		{
			Execute(document);
			exception = null;
			return true;
		}
		catch (Exception ex)
		{
			if (UserMessages.IsFatalException(ex))
			{
				throw;
			}
			exception = ex;
		}
		return false;
	}
}
