using System;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SiteDetailDataSourceView : AdministrationDataSourceView
{
	private string m_siteId;

	public SiteDetailDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		m_siteId = (string)parameterValues["SiteId"];
	}

	protected override IEnumerable Select(DataSourceSelectArguments selectArguments)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		List<SiteDetail> list = new List<SiteDetail>();
		if (!string.IsNullOrEmpty(m_siteId))
		{
			SPSiteAdministration val = null;
			if (UnattachedDbSelectPage.UseContentDatabase(((AdministrationDataSourceView)this).Context.Request))
			{
				SPContentDatabase unattachedContentDatabase = UnattachedDbSelectPage.UnattachedContentDatabase;
				val = new SPSiteAdministration(unattachedContentDatabase, SPUnattachedDatabaseUtility.LookupServerRelativeUrlContentDatabase(unattachedContentDatabase, new Guid(m_siteId)));
				unattachedContentDatabase.SetUnattachedDatabase(true);
			}
			else
			{
				val = new SPSiteAdministration(new Guid(m_siteId));
			}
			try
			{
				if (val.Exists)
				{
					SiteDetail item = new SiteDetail(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SelectSiteHelper.BreakWords(val.Url, 60)), SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SelectSiteHelper.BreakWords(val.Title, 60)), SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SelectSiteHelper.BreakWords(val.Description, 60)), val.OwnerDisplayName, val.OwnerEmail, ((SPPersistedObject)val.ContentDatabase).DisplayName);
					list.Add(item);
				}
			}
			finally
			{
				val.Dispose();
			}
		}
		return list;
	}
}
