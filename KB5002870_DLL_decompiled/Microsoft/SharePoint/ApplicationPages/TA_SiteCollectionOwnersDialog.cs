using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class TA_SiteCollectionOwnersDialog : TenantAdminPageBase
{
	private const char PeopleEditorAccountDelimiter = ',';

	private const char Delimiter = ';';

	protected PeopleEditor PickerOwner;

	protected PeopleEditor PeopleEditorAdmins;

	protected HtmlInputHidden HdnOldSiteAdmins;

	protected HiddenField HiddenSiteSelections;

	protected string siteUrl;

	protected override void OnLoad(EventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		CodeToRunElevated val = null;
		base.OnLoad(e);
		siteUrl = ParseSiteUrl(HttpUtility.UrlDecode(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "site")));
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		if (val == null)
		{
			val = (CodeToRunElevated)delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				//IL_004c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0052: Expected O, but got Unknown
				SPSite val2 = new SPSite(siteUrl);
				try
				{
					ValidateTargetSite(val2);
					PickerOwner.CommaSeparatedAccounts = ((SPPrincipal)val2.Owner).LoginName;
					SPUserCollection siteAdministrators = val2.RootWeb.SiteAdministrators;
					StringBuilder stringBuilder = new StringBuilder();
					foreach (SPUser item in (SPBaseCollection)siteAdministrators)
					{
						SPUser val3 = item;
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(',');
						}
						stringBuilder.Append(((SPPrincipal)val3).LoginName);
					}
					HdnOldSiteAdmins.Value = stringBuilder.ToString().ToLowerInvariant();
					PeopleEditorAdmins.CommaSeparatedAccounts = stringBuilder.ToString();
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			};
		}
		SPSecurity.RunWithElevatedPrivileges(val);
	}

	protected void CusValAdminsServerValidate(object sender, ServerValidateEventArgs args)
	{
		SPWebApplication webApplication = ((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication;
		if (webApplication.RequireContactForSelfServiceSiteCreation && ((EntityEditor)PeopleEditorAdmins).Entities.Count < 2)
		{
			args.IsValid = false;
		}
		else
		{
			args.IsValid = true;
		}
	}

	protected void UpdateOwner()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (!((Page)(object)this).IsValid)
		{
			return;
		}
		if (((EntityEditor)PickerOwner).ResolvedEntities.Count == 0)
		{
			throw new SPException(SPResource.GetString("TenantAdmin_OwnersDialog_PrimarySCANotResolved", new object[0]));
		}
		if (((EntityEditor)PeopleEditorAdmins).ResolvedEntities.Count == 0)
		{
			throw new SPException(SPResource.GetString("TenantAdmin_OwnersDialog_SCANotResolved", new object[0]));
		}
		SPUtility.ValidateFormDigest();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Expected O, but got Unknown
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			SPSite val = new SPSite(siteUrl);
			try
			{
				ValidateTargetSite(val);
				SPSiteAdministration val2 = new SPSiteAdministration(val.ID);
				string ownerLoginName;
				string value;
				try
				{
					ownerLoginName = val2.OwnerLoginName;
					value = (val2.OwnerLoginName = ((PickerEntity)((EntityEditor)PickerOwner).ResolvedEntities[0]).Key);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
				string value2 = HdnOldSiteAdmins.Value;
				Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
				string[] array = value2.Split(',');
				foreach (string key2 in array)
				{
					dictionary.Add(key2, value: false);
				}
				List<SPUserInfo> list = new List<SPUserInfo>();
				foreach (PickerEntity resolvedEntity in ((EntityEditor)PeopleEditorAdmins).ResolvedEntities)
				{
					PickerEntity val3 = resolvedEntity;
					string key3 = val3.Key;
					if (dictionary.ContainsKey(key3.ToLowerInvariant()))
					{
						dictionary[key3.ToLowerInvariant()] = true;
					}
					else
					{
						list.Add(new SPUserInfo
						{
							Email = (string)val3.EntityData[PeopleInfo.Email],
							LoginName = key3.ToLowerInvariant(),
							Name = val3.DisplayText,
							Notes = ""
						});
					}
				}
				foreach (string key4 in dictionary.Keys)
				{
					if (!key4.Equals(value, StringComparison.InvariantCultureIgnoreCase) && !dictionary[key4])
					{
						SPUser val4 = val.RootWeb.SiteUsers[key4];
						val4.IsSiteAdmin = false;
						val4.Update();
					}
					else if (key4.Equals(ownerLoginName, StringComparison.InvariantCultureIgnoreCase))
					{
						SPUser val5 = val.RootWeb.SiteUsers[key4];
						val5.IsSiteAdmin = true;
						val5.Update();
					}
				}
				foreach (SPUserInfo item in list)
				{
					SPUser val6 = val.RootWeb.SiteUsers.GetByLoginNoThrow(item.LoginName);
					if (val6 == null)
					{
						val.RootWeb.SiteUsers.Add(item.LoginName, item.Email, item.Name, item.Notes);
						val6 = val.RootWeb.SiteUsers[item.LoginName];
					}
					val6.IsSiteAdmin = true;
					val6.Update();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
		UpdateOwner();
		((Page)(object)this).Response.Clear();
		((Page)(object)this).Response.Write("<script type=\"text/javascript\">window.frameElement.commonModalDialogClose(0, null);</script>");
		((Page)(object)this).Response.End();
	}
}
