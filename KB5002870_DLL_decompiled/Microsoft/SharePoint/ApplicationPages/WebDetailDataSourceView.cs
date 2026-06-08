using System;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class WebDetailDataSourceView : AdministrationDataSourceView
{
	private string m_SiteId;

	private string m_WebId;

	public WebDetailDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		m_WebId = (string)parameterValues["WebId"];
		m_SiteId = (string)parameterValues["SiteId"];
	}

	protected override IEnumerable Select(DataSourceSelectArguments selectArguments)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		List<SiteDetail> list = new List<SiteDetail>();
		if (string.IsNullOrEmpty(m_SiteId) || string.IsNullOrEmpty(m_WebId))
		{
			return list;
		}
		SPSiteAdministration val = null;
		if (UnattachedDbSelectPage.UseContentDatabase(((AdministrationDataSourceView)this).Context.Request))
		{
			SPContentDatabase unattachedContentDatabase = UnattachedDbSelectPage.UnattachedContentDatabase;
			val = new SPSiteAdministration(unattachedContentDatabase, SPUnattachedDatabaseUtility.LookupServerRelativeUrlContentDatabase(unattachedContentDatabase, new Guid(m_SiteId)));
			unattachedContentDatabase.SetUnattachedDatabase(true);
		}
		else
		{
			val = new SPSiteAdministration(new Guid(m_SiteId));
		}
		try
		{
			if (val.Exists)
			{
				SPWeb val2 = val.Site.AllWebs[new Guid(m_WebId)];
				try
				{
					SiteDetail item = new SiteDetail(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SelectSiteHelper.BreakWords(val2.Url, 60)), SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(val2.Title), SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(val2.Description), string.Empty, string.Empty, string.Empty);
					list.Add(item);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
		}
		finally
		{
			val.Dispose();
		}
		return list;
	}
}
