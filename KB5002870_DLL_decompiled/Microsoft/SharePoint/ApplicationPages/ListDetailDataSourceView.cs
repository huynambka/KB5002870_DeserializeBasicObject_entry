using System;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ListDetailDataSourceView : AdministrationDataSourceView
{
	private string m_SiteId;

	private string m_WebId;

	private string m_ListId;

	public ListDetailDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		m_ListId = (string)parameterValues["ListId"];
		m_WebId = (string)parameterValues["WebId"];
		m_SiteId = (string)parameterValues["SiteId"];
	}

	protected override IEnumerable Select(DataSourceSelectArguments selectArguments)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		List<ListDetail> list = new List<ListDetail>();
		if (!string.IsNullOrEmpty(m_SiteId) && !string.IsNullOrEmpty(m_WebId) && !string.IsNullOrEmpty(m_ListId))
		{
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
						SPList val3 = val2.Lists[new Guid(m_ListId)];
						ListDetail item = null;
						ThreadCultureScope val4 = new ThreadCultureScope(val2);
						try
						{
							item = new ListDetail(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SelectSiteHelper.BreakWords(val3.RootFolder.ServerRelativeUrl, 60)), SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(val3.Title), SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(val3.Description));
						}
						finally
						{
							((IDisposable)val4)?.Dispose();
						}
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
		}
		return list;
	}
}
