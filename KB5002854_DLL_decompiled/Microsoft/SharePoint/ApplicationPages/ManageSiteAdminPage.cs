using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ManageSiteAdminPage : WebAdminPageBase
{
	private const char PeopleEditorAccountDelimiter = ',';

	protected PeopleEditor PeopleEditorAdmins;

	protected ClientPeoplePicker PeopleEditorAdminsClientPicker;

	protected HtmlInputHidden HdnOldSiteAdmins;

	protected Button BtnSubmit;

	public override string PageToRedirectOnCancel => "settings.aspx";

	protected override bool RequireSiteAdministrator => true;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).RequiresHighReliability = true;
		((LayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected O, but got Unknown
		base.OnLoad(e);
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			PeopleEditorAdmins.ValidateResolvedEntity = false;
		}
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		SPUserCollection siteAdministrators = ((UnsecuredLayoutsPageBase)this).Web.SiteAdministrators;
		BtnSubmit.Enabled = !base.IsReadOnly;
		StringBuilder stringBuilder = new StringBuilder();
		ArrayList arrayList = new ArrayList();
		foreach (SPUser item2 in (SPBaseCollection)siteAdministrators)
		{
			SPUser val = item2;
			SPPrincipalInfo val2 = SPPrincipalInfo.CreateFromAccountName((MatchType)1, (SPPrincipalType)1, ((SPPrincipal)val).LoginName, (SPPrincipal)(object)val);
			PickerEntity val3 = PeopleEditor.ConvertPrincipalInfoToPickerEntity(val2);
			val3.IsResolved = true;
			arrayList.Add(val3);
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(',');
			}
			stringBuilder.Append(((SPPrincipal)val).LoginName);
		}
		HdnOldSiteAdmins.Value = stringBuilder.ToString().ToLowerInvariant();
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
		if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.AppPermissionRequestFlow, (SPWeb)null))
		{
			AppCatalogAddSiteAdminWarning();
		}
	}

	protected void CusValAdminsServerValidate(object sender, ServerValidateEventArgs args)
	{
		SPWebApplication webApplication = ((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication;
		int num = 0;
		num = ((!SPUtility.IsCompatibilityLevel15Up) ? ((EntityEditor)PeopleEditorAdmins).Entities.Count : PeopleEditorAdminsClientPicker.AllEntities.Count);
		if (webApplication.RequireContactForSelfServiceSiteCreation && num < 2)
		{
			args.IsValid = false;
		}
		else
		{
			args.IsValid = true;
		}
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		if (!((Page)(object)this).IsValid)
		{
			return;
		}
		string value = HdnOldSiteAdmins.Value;
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		string[] array = value.Split(',');
		foreach (string key in array)
		{
			dictionary.Add(key, value: false);
		}
		List<SPUserInfo> list = new List<SPUserInfo>();
		ArrayList arrayList = null;
		arrayList = ((!SPUtility.IsCompatibilityLevel15Up) ? ((EntityEditor)PeopleEditorAdmins).ResolvedEntities : PeopleEditorAdminsClientPicker.ResolvedEntities);
		foreach (PickerEntity item in arrayList)
		{
			PickerEntity val = item;
			string key2 = val.Key;
			if (dictionary.ContainsKey(key2.ToLowerInvariant()))
			{
				dictionary[key2.ToLowerInvariant()] = true;
				continue;
			}
			list.Add(new SPUserInfo
			{
				Email = (string)val.EntityData[PeopleInfo.Email],
				LoginName = key2.ToLowerInvariant(),
				Name = val.DisplayText,
				Notes = ""
			});
		}
		((UnsecuredLayoutsPageBase)this).Web.SiteUsers.AddCollection(list.ToArray());
		Exception ex = null;
		foreach (SPUserInfo item2 in list)
		{
			try
			{
				SPUser val2 = ((UnsecuredLayoutsPageBase)this).Web.SiteUsers[item2.LoginName];
				val2.IsSiteAdmin = true;
				val2.Update();
			}
			catch (Exception ex2)
			{
				if (ex == null)
				{
					ex = ex2;
				}
			}
		}
		foreach (string key3 in dictionary.Keys)
		{
			if (dictionary[key3])
			{
				continue;
			}
			try
			{
				SPUser val3 = ((UnsecuredLayoutsPageBase)this).Web.SiteUsers[key3];
				val3.IsSiteAdmin = false;
				val3.Update();
			}
			catch (Exception ex3)
			{
				if (ex == null)
				{
					ex = ex3;
				}
			}
		}
		if (ex != null)
		{
			throw ex;
		}
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			string empty = string.Empty;
			SPUtility.DetermineRedirectUrl("settings.aspx", (SPRedirectFlags)21, ((Control)(object)this).Context, (string)null, ref empty);
			((Control)(object)this).Context.Response.Write("<script type='text/javascript'>window.frameElement.commitPopup('" + empty + "');</script>");
			((Control)(object)this).Context.Response.Flush();
			((Control)(object)this).Context.Response.End();
		}
		else
		{
			SPUtility.Redirect("settings.aspx", (SPRedirectFlags)21, ((Control)(object)this).Context);
		}
	}

	private void AppCatalogAddSiteAdminWarning()
	{
		ULS.SendTraceTag(6140561u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "AppCatalogAddSiteAdminWarning: AppPermissionRequestFlow feature is lighted. {0}", new object[1] { SPContext.Current.Site.Url });
		if (SPCorporateCuratedGallerySettingsFactory.IsSPCorporateCuratedGallery(SPContext.Current.Site))
		{
			ULS.SendTraceTag(6140562u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "AppCatalogAddSiteAdminWarning: Is an app catalog site. {0}", new object[1] { SPContext.Current.Site.Url });
			string text = SPResource.GetString("AppCatalogAddSiteAdminWarningString", new object[0]);
			string text2 = "var statusId = addStatus('', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "', false); setStatusPriColor(statusId, 'yellow');";
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "AppCatalogAddSiteAdminWarningScript", text2);
		}
	}
}
