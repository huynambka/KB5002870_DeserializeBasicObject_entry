using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.SocialData;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal;

public class RatingsSettingsPage : LayoutsPageBase
{
	private const string ReferrerViewstateKey = "__REFERER__";

	private const string folderContentTypeId = "0x0120";

	private const string documentSetContentTypeId = "0x0120D520";

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2048;

	protected override void OnLoad(EventArgs e)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		SPList list = SPContext.Current.List;
		bool flag = ContainsFieldById(RatingsFeatureConstants.RatingsFieldGuid_AverageRating, list.Fields);
		bool flag2 = ContainsFieldById(RatingsFeatureConstants.RatingsFieldGuid_RatingCount, list.Fields);
		RadioButton radioButton = (RadioButton)FindNestedControl("RadEnableRatingsYes", ((Control)(object)this).Page);
		RadioButton radioButton2 = (RadioButton)FindNestedControl("RadEnableRatingsNo", ((Control)(object)this).Page);
		if (flag && flag2)
		{
			radioButton.Checked = true;
		}
		else
		{
			radioButton2.Checked = true;
		}
		if (list.DataSource != null)
		{
			radioButton.Enabled = false;
			radioButton2.Enabled = false;
			Button button = (Button)FindNestedControl("BtnSave", ((Control)(object)this).Page);
			if (button != null)
			{
				button.Visible = false;
			}
			EncodedLiteral val = (EncodedLiteral)FindNestedControl("EnableRatingsMessage", ((Control)(object)this).Page);
			((Literal)(object)val).Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting((string)HttpContext.GetGlobalResourceObject("sps", "Ratings_DisabledForVirtualListsMessage", CultureInfo.CurrentUICulture));
		}
		((Control)(object)this).ViewState["__REFERER__"] = ResourceFilePath.LayoutsPageUrlWithSubWeb("listedit.aspx") + "?List=" + SPContext.Current.List.ID.ToString("B");
	}

	protected Control FindNestedControl(string id, Control parentControl)
	{
		if (parentControl.ID == id)
		{
			return parentControl;
		}
		foreach (Control control2 in parentControl.Controls)
		{
			Control control = FindNestedControl(id, control2);
			if (control != null)
			{
				return control;
			}
		}
		return null;
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		SPList list = SPContext.Current.List;
		RadioButton radioButton = (RadioButton)FindNestedControl("RadEnableRatingsYes", ((Control)(object)this).Page);
		bool flag = true;
		if (radioButton.Checked)
		{
			string text = (string)((Control)(object)this).ViewState["__REFERER__"];
			SPLongOperation val = new SPLongOperation((Page)(object)this);
			try
			{
				val.Begin();
				try
				{
					flag = EnableRatings(list, repropagate: true);
				}
				catch (UserProfileApplicationNotAvailableException ex)
				{
					SPUtility.TransferToErrorPage(ex.Message);
				}
				finally
				{
					val.End(text, (SPRedirectFlags)64, HttpContext.Current, (string)null);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		else
		{
			DisableRatings(list);
		}
		list.Update();
		if (flag)
		{
			Redirect();
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static bool EnableRatings(SPList list, bool repropagate)
	{
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected O, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		bool flag = ContainsFieldById(RatingsFeatureConstants.RatingsFieldGuid_AverageRating, list.Fields);
		bool flag2 = ContainsFieldById(RatingsFeatureConstants.RatingsFieldGuid_RatingCount, list.Fields);
		bool flag3 = DoAllContentTypesContainField(RatingsFeatureConstants.RatingsFieldGuid_AverageRating, list.ContentTypes, excludeFolderContentTypes: true, dontExcludeDocumentSetContentTypes: true);
		bool flag4 = DoAllContentTypesContainField(RatingsFeatureConstants.RatingsFieldGuid_RatingCount, list.ContentTypes, excludeFolderContentTypes: true, dontExcludeDocumentSetContentTypes: true);
		bool flag5 = DoesViewContainField(RatingsFeatureConstants.RatingsFieldGuid_AverageRating, list.DefaultView, list);
		bool flag6 = DoesViewContainField(RatingsFeatureConstants.RatingsFieldGuid_RatingCount, list.DefaultView, list);
		if (flag3 && flag4 && flag5 && flag6)
		{
			return true;
		}
		if (flag || flag2)
		{
			DisableRatings(list);
		}
		RatingsUtility.EnsureRatingsFieldsForList(list);
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DeprecateSocialRatings) && repropagate)
		{
			SocialRatingManager srm = new SocialRatingManager(SPServiceContext.Current);
			string baseUrl = list.ParentWeb.Url;
			if (baseUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				baseUrl = baseUrl.TrimEnd('/');
			}
			foreach (SPListItem item in (SPBaseCollection)list.Items)
			{
				SPListItem val = item;
				string itemUrl = val.Url;
				if (itemUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					itemUrl = itemUrl.TrimStart('/');
				}
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					srm.PropagateRating(new Uri(baseUrl + "/" + itemUrl));
				});
			}
		}
		return false;
	}

	internal static void DisableRatings(SPList list)
	{
		SPField fieldById = GetFieldById(RatingsFeatureConstants.RatingsFieldGuid_AverageRating, list.Fields);
		if (fieldById != null)
		{
			list.Fields.Delete(fieldById.InternalName);
		}
		SPField fieldById2 = GetFieldById(RatingsFeatureConstants.RatingsFieldGuid_RatingCount, list.Fields);
		if (fieldById2 != null)
		{
			list.Fields.Delete(fieldById2.InternalName);
		}
		list.Update();
	}

	private static bool DoAllContentTypesContainField(Guid id, SPContentTypeCollection contentTypes, bool excludeFolderContentTypes, bool dontExcludeDocumentSetContentTypes)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector("0x0120");
		SPContentTypeId val2 = default(SPContentTypeId);
		((SPContentTypeId)(ref val2))._002Ector("0x0120D520");
		foreach (SPContentType item in (SPBaseCollection)contentTypes)
		{
			SPContentType val3 = item;
			if (excludeFolderContentTypes)
			{
				if (!((object)val3.Id/*cast due to .constrained prefix*/).Equals((object)val))
				{
					SPContentTypeId id2 = val3.Id;
					if (!((SPContentTypeId)(ref id2)).IsChildOf(val))
					{
						goto IL_0096;
					}
				}
				if (!dontExcludeDocumentSetContentTypes)
				{
					continue;
				}
				if (!((object)val3.Id/*cast due to .constrained prefix*/).Equals((object)val2))
				{
					SPContentTypeId id3 = val3.Id;
					if (!((SPContentTypeId)(ref id3)).IsChildOf(val2))
					{
						continue;
					}
				}
			}
			goto IL_0096;
			IL_0096:
			if (!ContainsFieldById(id, val3.Fields))
			{
				return false;
			}
		}
		return true;
	}

	private static bool DoesViewContainField(Guid id, SPView view, SPList list)
	{
		string internalFieldName = GetInternalFieldName(id, list);
		if (internalFieldName == null)
		{
			return false;
		}
		foreach (string item in (SPBaseCollection)view.ViewFields)
		{
			if (item == internalFieldName)
			{
				return true;
			}
		}
		return false;
	}

	private static string GetInternalFieldName(Guid id, SPList list)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		SPField fieldById = GetFieldById(id, list.Fields);
		if (fieldById != null)
		{
			return fieldById.InternalName;
		}
		foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
		{
			SPContentType val = item;
			fieldById = GetFieldById(id, val.Fields);
			if (fieldById != null)
			{
				return fieldById.InternalName;
			}
		}
		return null;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static bool ContainsFieldById(Guid id, SPFieldCollection fieldColl)
	{
		if (GetFieldById(id, fieldColl) == null)
		{
			return false;
		}
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	private static SPField GetFieldById(Guid id, SPFieldCollection fieldColl)
	{
		try
		{
			return fieldColl[id];
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	protected void BtnCancel_Click(object sender, EventArgs e)
	{
		Redirect();
	}

	private void Redirect()
	{
		string text = (string)((Control)(object)this).ViewState["__REFERER__"];
		if (string.IsNullOrEmpty(text))
		{
			text = SPContext.Current.List.DefaultViewUrl;
		}
		SPUtility.Redirect(text, (SPRedirectFlags)64, HttpContext.Current);
	}
}
