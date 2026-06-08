using System;
using System.Collections;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SelectSiteDataSourceView : SitesDataSourceView
{
	private CollectionType m_siteCollectionType;

	private SPWebApplication m_webApplication;

	internal override CollectionType SiteCollectionType => m_siteCollectionType;

	protected override Guid WebApplicationId
	{
		get
		{
			if (!((SPPersistedObject)(object)m_webApplication == (SPPersistedObject)null))
			{
				return ((SPPersistedObject)m_webApplication).Id;
			}
			return Guid.Empty;
		}
	}

	protected override int TotalRowCount
	{
		get
		{
			int num = 0;
			if (UnattachedDbSelectPage.UseContentDatabase(((AdministrationDataSourceView)this).Context.Request))
			{
				SPContentDatabase unattachedContentDatabase = UnattachedDbSelectPage.UnattachedContentDatabase;
				unattachedContentDatabase.UpdateSiteCount(-1);
				num = unattachedContentDatabase.CurrentSiteCount;
			}
			else if ((SPPersistedObject)(object)m_webApplication != (SPPersistedObject)null)
			{
				foreach (SPContentDatabase contentDatabase in m_webApplication.ContentDatabases)
				{
					contentDatabase.UpdateSiteCount(-1);
					num += contentDatabase.CurrentSiteCount;
				}
			}
			return num;
		}
	}

	public SelectSiteDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		m_webApplication = AdministrationDataSourceView.GetFarmObject<SPWebApplication>(parameterValues, "WebApplicationId");
		string value = (string)parameterValues["Mode"];
		if (!string.IsNullOrEmpty(value))
		{
			m_siteCollectionType = (CollectionType)Enum.Parse(typeof(CollectionType), value);
		}
		else
		{
			m_siteCollectionType = (CollectionType)2;
		}
	}
}
