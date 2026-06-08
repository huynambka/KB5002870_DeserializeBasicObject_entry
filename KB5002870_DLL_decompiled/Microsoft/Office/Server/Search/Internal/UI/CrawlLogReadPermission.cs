using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

public class CrawlLogReadPermission : SearchAdminPageBase
{
	private const string tenantAdminPage = "TA_searchadministration.aspx";

	protected PeopleEditor PeopleEditorAdmins;

	protected ClientPeoplePicker PeopleEditorAdminsClientPicker;

	protected Button BtnSubmit;

	private SearchServiceApplicationProxy proxy;

	private Guid tenantId;

	public override string PageToRedirectOnCancel => "TA_searchadministration.aspx";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).RequiresHighReliability = true;
		((LayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		((LayoutsPageBase)this).OnLoad(e);
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			PeopleEditorAdmins.ValidateResolvedEntity = false;
		}
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		EnsureSSAProxy();
		List<string> crawlLogPrincipal = proxy.GetCrawlLogPrincipal(tenantId);
		ArrayList arrayList = new ArrayList();
		foreach (string item2 in crawlLogPrincipal)
		{
			PickerEntity val = new PickerEntity();
			val.Key = item2;
			val.IsResolved = false;
			arrayList.Add(val);
		}
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			List<PickerEntity> list = new List<PickerEntity>();
			foreach (PickerEntity item3 in arrayList)
			{
				PickerEntity item = item3;
				list.Add(item);
			}
			PeopleEditorAdminsClientPicker.AddEntities(list);
		}
		else
		{
			((EntityEditor)PeopleEditorAdmins).UpdateEntities(arrayList);
		}
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		new Guid("a146a6fd-e250-4cc9-9112-bb678a722ae7");
		EnsureSSAProxy();
		List<string> list = new List<string>();
		ArrayList arrayList = new ArrayList();
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			foreach (PickerEntity allEntity in PeopleEditorAdminsClientPicker.AllEntities)
			{
				arrayList.Add(allEntity);
			}
		}
		else
		{
			arrayList = ((EntityEditor)PeopleEditorAdmins).Entities;
		}
		bool flag = false;
		List<string> list2 = null;
		List<string> list3 = null;
		if (!flag)
		{
			list2 = proxy.GetCrawlLogPrincipal(tenantId);
			list3 = list2;
			foreach (PickerEntity item in arrayList)
			{
				PickerEntity val = item;
				string key = val.Key;
				if (!list2.Contains(key.ToLowerInvariant()))
				{
					list.Add(key.ToLowerInvariant());
				}
				else
				{
					list3.Remove(key.ToLowerInvariant());
				}
			}
		}
		proxy.UpdateCrawlLogPrincipal(tenantId, list, list3);
		SPUtility.Redirect("searchadmin/TA_searchadministration.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	private void EnsureSSAProxy()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		SPContext current = SPContext.Current;
		if (current == null)
		{
			throw new InvalidOperationException();
		}
		if (current.Site == null)
		{
			ULS.SendTraceTag(22095627u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLogReadPermission: SPContext.Current.Site is null");
			throw new SPException(StringResourceManager.GetString(LocStringId.SPContextCurrentSiteNull));
		}
		if (current.Site.SiteSubscription == null || (SPSiteSubscriptionIdentifier)null == current.Site.SiteSubscription.Id)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "TenantAdminNoSiteSubscription", new object[0]));
		}
		SPSite site = current.Site;
		tenantId = current.Site.SiteSubscription.Id.Id;
		SPServiceContext context = SPServiceContext.GetContext(site);
		proxy = context.GetDefaultProxy(typeof(SearchServiceApplicationProxy)) as SearchServiceApplicationProxy;
		if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(2148061u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLogReadPermission: SearchServiceApplicationProxy is null.");
			throw new SPException(StringResourceManager.GetString(LocStringId.Administration_NoSearchServiceProxy));
		}
	}
}
