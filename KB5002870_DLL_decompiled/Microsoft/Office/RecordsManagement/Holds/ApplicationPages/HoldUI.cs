using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.Holds.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class HoldUI : LayoutsPageBase
{
	protected Label lbDescription;

	protected Label lbViewHolds;

	protected DropDownList ddHoldSetList;

	protected DropDownList ddHoldRemoveList;

	protected HtmlInputRadioButton RadHoldSet;

	protected HtmlInputRadioButton RadHoldRemove;

	protected Button btnOK;

	protected EncodedLiteral HoldOrTagPageTitle;

	protected EncodedLiteral HoldOrTagPageTitleArea;

	protected InputFormSection inputFormSectionMain;

	protected PlaceHolder ComplianceTagSection;

	protected PlaceHolder HoldSection;

	protected InputFormCheckBox DefaultComplianceTagSyncToListItems;

	protected DropDownList ComplianceTagDropDown;

	protected PlaceHolder AssetIdSection;

	protected TextBox AssetIdTextBox;

	protected InputFormSection inputFormSectionAssetId;

	protected Label assetIdDescription;

	private List<SPComplianceTag> m_ListOfComplianceTags;

	private bool m_bComplianceTagsInited;

	protected TextBox tbxComments;

	protected List<SPComplianceTag> ComplianceTags
	{
		get
		{
			if (!m_bComplianceTagsInited)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
				SPSite site = contextWeb.Site;
				m_ListOfComplianceTags = SPComplianceUtility.GetAvailableSPComplianceTagsForSite(site);
				m_bComplianceTagsInited = true;
			}
			return m_ListOfComplianceTags;
		}
	}

	protected bool fDoTag
	{
		get
		{
			NameValueCollection nameValueCollection = ((Page)this).Request.Params;
			string text = nameValueCollection["Tag"];
			return text == "true";
		}
	}

	protected bool fDoListTag
	{
		get
		{
			NameValueCollection nameValueCollection = ((Page)this).Request.Params;
			string text = nameValueCollection["Tag"];
			string value = nameValueCollection["ID"];
			if (text == "true")
			{
				return string.IsNullOrEmpty(value);
			}
			return false;
		}
	}

	protected string GetTagDescription(SPComplianceTag complianceTag)
	{
		if (complianceTag == null)
		{
			return string.Empty;
		}
		int tagDuration = complianceTag.TagDuration;
		if (tagDuration <= 0)
		{
			if (!complianceTag.BlockDelete)
			{
				return string.Empty;
			}
			return (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_retention_forever");
		}
		string format = ((!complianceTag.AutoDelete || !complianceTag.BlockDelete) ? ((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_retention_retain_for")) : ((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_retention_auto_delete")));
		int num = tagDuration / 365;
		string format2;
		if (num > 0)
		{
			format2 = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_retention_tooltip_years");
			format2 = string.Format(CultureInfo.InvariantCulture, format2, new object[1] { num });
		}
		else
		{
			int num2 = tagDuration / 30;
			if (num2 > 0)
			{
				format2 = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_retention_tooltip_months");
				format2 = string.Format(CultureInfo.InvariantCulture, format2, new object[1] { num2 });
			}
			else
			{
				format2 = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_retention_tooltip_days");
				format2 = string.Format(CultureInfo.InvariantCulture, format2, new object[1] { tagDuration });
			}
		}
		return string.Format(CultureInfo.InvariantCulture, format, new object[1] { format2 });
	}

	protected string GetDisplayName(SPComplianceTag complianceTag)
	{
		if (complianceTag == null)
		{
			return string.Empty;
		}
		if (!string.IsNullOrEmpty(complianceTag.DisplayName))
		{
			return complianceTag.DisplayName;
		}
		return complianceTag.TagName;
	}

	protected string GetTagToolTip(SPComplianceTag complianceTag)
	{
		if (complianceTag == null)
		{
			return string.Empty;
		}
		if (!string.IsNullOrEmpty(complianceTag.Notes))
		{
			return complianceTag.Notes;
		}
		int tagDuration = complianceTag.TagDuration;
		if (tagDuration <= 0)
		{
			if (!complianceTag.BlockDelete)
			{
				return (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_retention_tooltip_no_retention");
			}
			return (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_retention_tooltip_forever");
		}
		string format = ((!string.IsNullOrWhiteSpace(complianceTag.ReviewerEmail)) ? ((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_retention_tooltip_review_based")) : ((!complianceTag.BlockDelete) ? ((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_retention_tooltip_delete_after")) : (complianceTag.AutoDelete ? ((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_retention_tooltip_auto_delete")) : ((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_retention_tooltip_do_not_delete")))));
		int num = tagDuration / 365;
		string format2;
		if (num > 0)
		{
			format2 = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_retention_tooltip_years");
			format2 = string.Format(CultureInfo.InvariantCulture, format2, new object[1] { num });
		}
		else
		{
			int num2 = tagDuration / 30;
			if (num2 > 0)
			{
				format2 = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_retention_tooltip_months");
				format2 = string.Format(CultureInfo.InvariantCulture, format2, new object[1] { num2 });
			}
			else
			{
				format2 = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_retention_tooltip_days");
				format2 = string.Format(CultureInfo.InvariantCulture, format2, new object[1] { tagDuration });
			}
		}
		string text = "";
		if (string.Compare(complianceTag.TagRetentionBasedOn, TagRetentionBasedOn.TaggedAgeInDays.ToString(), ignoreCase: true) == 0)
		{
			text = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_retention_tooltip_labeled");
		}
		else if (string.Compare(complianceTag.TagRetentionBasedOn, TagRetentionBasedOn.CreationAgeInDays.ToString(), ignoreCase: true) == 0)
		{
			text = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_retention_tooltip_created");
		}
		else if (string.Compare(complianceTag.TagRetentionBasedOn, TagRetentionBasedOn.ModificationAgeInDays.ToString(), ignoreCase: true) == 0)
		{
			text = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_retention_tooltip_modified");
		}
		else if (string.Compare(complianceTag.TagRetentionBasedOn, TagRetentionBasedOn.EventAgeInDays.ToString(), ignoreCase: true) == 0)
		{
			text = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_retention_tooltip_event");
		}
		return string.Format(CultureInfo.InvariantCulture, format, new object[2] { format2, text });
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		if (((Page)this).IsPostBack)
		{
			return;
		}
		if (fDoTag)
		{
			ComplianceTagSection.Visible = true;
			HoldSection.Visible = false;
			AssetIdSection.Visible = false;
			((Control)(object)inputFormSectionAssetId).Visible = false;
			if (fDoListTag)
			{
				((Literal)(object)HoldOrTagPageTitle).Text = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_TitleLibrary");
				((Literal)(object)HoldOrTagPageTitleArea).Text = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_TitleLibrary");
				inputFormSectionMain.Title = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_Library");
			}
			else
			{
				((Literal)(object)HoldOrTagPageTitle).Text = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_Title");
				((Literal)(object)HoldOrTagPageTitleArea).Text = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_Title");
				inputFormSectionMain.Title = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_add_or_remove");
			}
			OnInitTag();
		}
		else
		{
			if (ComplianceTagSection != null)
			{
				ComplianceTagSection.Visible = false;
			}
			if (HoldSection != null)
			{
				HoldSection.Visible = true;
			}
			OnInitHold();
		}
	}

	protected void OnInitTag()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		if (!Utility.TenantTagPolicyEnabled(contextWeb))
		{
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.TagFeature_not_supported));
		}
		SPList val = contextWeb.Lists[new Guid(((Page)this).Request.QueryString["List"])];
		SPListItem val2 = null;
		if (!string.IsNullOrEmpty(((Page)this).Request.QueryString["ID"]))
		{
			val2 = val.GetItemById(Convert.ToInt32(((Page)this).Request.QueryString["ID"], NumberFormatInfo.InvariantInfo));
			((SPSecurableObject)val2).CheckPermissions((SPBasePermissions)4);
		}
		int num = 0;
		ListItem item = new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policy_none"), string.Empty);
		ComplianceTagDropDown.Items.Insert(0, item);
		ComplianceTagDropDown.SelectedIndex = 0;
		string defaultComplianceTag = null;
		if (val2 != null)
		{
			SPComplianceInformation complianceInfo = val2.ComplianceInfo;
			defaultComplianceTag = complianceInfo.ComplianceTag;
			((Control)(object)DefaultComplianceTagSyncToListItems).Visible = false;
		}
		else
		{
			int defaultComplianceFlags = 0;
			Utility.GetListDefaultTagSetting(val, out defaultComplianceTag, out defaultComplianceFlags);
			((Control)(object)DefaultComplianceTagSyncToListItems).Visible = true;
		}
		foreach (SPComplianceTag complianceTag in ComplianceTags)
		{
			string value = complianceTag.TagName + ';' + complianceTag.BlockDelete.ToString(CultureInfo.InvariantCulture) + ';' + complianceTag.BlockEdit.ToString(CultureInfo.InvariantCulture) + ';' + complianceTag.IsEventTag.ToString(CultureInfo.InvariantCulture);
			string tagDescription = GetTagDescription(complianceTag);
			string displayName = GetDisplayName(complianceTag);
			item = ((!string.IsNullOrEmpty(tagDescription)) ? new ListItem(displayName + " (" + tagDescription + ')', value) : new ListItem(displayName, value));
			item.Attributes.Add("title", GetTagToolTip(complianceTag));
			ComplianceTagDropDown.Items.Add(item);
			num++;
			if (!string.IsNullOrEmpty(defaultComplianceTag) && string.Compare(complianceTag.TagName, defaultComplianceTag, StringComparison.OrdinalIgnoreCase) == 0)
			{
				ComplianceTagDropDown.SelectedIndex = num;
				initAssetId(val2, complianceTag);
			}
		}
		if (fDoListTag)
		{
			lbDescription.Text = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_DescriptionLibrary");
		}
		else
		{
			lbDescription.Text = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_Description");
		}
	}

	protected void OnInitHold()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Invalid comparison between Unknown and I4
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected O, but got Unknown
		SPWeb web = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPList val = web.Lists[new Guid(((Page)this).Request.QueryString["List"])];
		SPUser currentUser = web.CurrentUser;
		SPListItem itemById = val.GetItemById(Convert.ToInt32(((Page)this).Request.QueryString["ID"], NumberFormatInfo.InvariantInfo));
		((SPSecurableObject)itemById).CheckPermissions((SPBasePermissions)4);
		if ((int)itemById.FileSystemObjectType == 1)
		{
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionNoHoldOnFolder));
		}
		using Hold.HoldsListCache holdsListCache = Hold.GetApplicableHoldsListsInternal(web);
		if (holdsListCache == null || holdsListCache.HoldsLists.Count == 0)
		{
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionNoPermissionsOnHoldsList));
		}
		RadHoldRemove.Disabled = true;
		RadHoldSet.Disabled = true;
		lbViewHolds.Text = SPHttpUtility.NoEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "holdaspx_selectaction"));
		Dictionary<string, SPList>.Enumerator enumerator = holdsListCache.HoldsLists.GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPList value = enumerator.Current.Value;
			if (value.ItemCount <= 0)
			{
				continue;
			}
			ContentIterator contentIterator = new ContentIterator();
			contentIterator.ProcessListItems(value, delegate(SPListItem hold)
			{
				if (((SPItem)hold)[Hold.HoldsListColumn_HoldStatusInternal] == null)
				{
					ListItem item3 = new ListItem(Hold.HoldItemDisplayName(hold, withWeb: true), Hold.GetHoldSpecificUrl(web.Site, hold));
					ddHoldSetList.Items.Add(item3);
				}
			}, (SPListItem listitem, Exception ex3) => false);
		}
		if (Hold.IsHoldExclusion(val))
		{
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionHoldNotSupportedForList));
		}
		SPFieldMultiChoiceValue val2 = new SPFieldMultiChoiceValue(Hold.IsHoldEnabled(val) ? ((string)itemById.Properties[Hold.HoldsPropertyInternalName]) : "");
		StringBuilder stringBuilder = new StringBuilder();
		SPListItem val3 = null;
		if (val2.Count == 0)
		{
			stringBuilder.Append(Utility.GetResourceString(PolicyResourceManager.Ids.ItemNotOnHold));
			stringBuilder.Append("<br>");
			stringBuilder.Append(Utility.GetResourceString(PolicyResourceManager.Ids.ItemNotOnHoldAdditionalText));
		}
		else
		{
			stringBuilder.Append(Utility.GetResourceString(PolicyResourceManager.Ids.ItemOnFollowingHolds));
			stringBuilder.Append("<ul>");
			for (int num = 0; num < val2.Count; num++)
			{
				bool flag = false;
				try
				{
					val3 = Hold.GetHoldFromUrlUsingHoldsListCache(val2[num], holdsListCache);
				}
				catch (ArgumentException)
				{
					flag = true;
				}
				catch (KeyNotFoundException)
				{
					flag = true;
				}
				stringBuilder.Append("<li>");
				if (!flag)
				{
					stringBuilder.Append("<a href='");
					stringBuilder.Append(Hold.GetHoldItemDisplayUrl(val3));
					stringBuilder.Append("'>");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(val3.Title));
					stringBuilder.Append("</a>");
					ListItem item = new ListItem(Hold.HoldItemDisplayName(val3, withWeb: true), Hold.GetHoldSpecificUrl(web.Site, val3));
					if (val3.ParentList.DoesUserHavePermissions(currentUser, (SPBasePermissions)2048))
					{
						ddHoldRemoveList.Items.Add(item);
					}
					if (((SPItem)val3)[Hold.HoldsListColumn_HoldStatusInternal] == null)
					{
						ddHoldSetList.Items.Remove(item);
					}
				}
				else
				{
					stringBuilder.Append(Utility.GetResourceString(PolicyResourceManager.Ids.UnknownHold));
				}
				stringBuilder.Append("</li>");
			}
			stringBuilder.Append("</ul><br>");
			stringBuilder.Append(Utility.GetResourceString(PolicyResourceManager.Ids.CannotDeleteItemOnHold));
		}
		RadHoldRemove.Disabled = ddHoldRemoveList.Items.Count == 0;
		RadHoldSet.Disabled = ddHoldSetList.Items.Count == 0;
		if (RadHoldRemove.Disabled && RadHoldSet.Disabled)
		{
			string format = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "holdaspx_holdlist_link");
			string url = EcmCommonUrls.GetUrl(web, EcmCommonUrls.Id.HoldsList);
			format = string.Format(CultureInfo.InvariantCulture, format, new object[1] { url });
			lbViewHolds.Text = SPHttpUtility.NoEncode(format);
		}
		btnOK.Enabled = ddHoldRemoveList.Items.Count > 0 || ddHoldSetList.Items.Count > 0;
		btnOK.CssClass = "ms-ButtonHeightWidth";
		string text = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "hold_selecthold_in_dd");
		ListItem item2 = new ListItem(text, "0");
		ddHoldRemoveList.Items.Insert(0, item2);
		ddHoldSetList.Items.Insert(0, item2);
		lbDescription.Text = SPHttpUtility.NoEncode(stringBuilder.ToString());
	}

	protected void TagIndexChanged(object sender, EventArgs e)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPList val = contextWeb.Lists[new Guid(((Page)this).Request.QueryString["List"])];
		SPListItem val2 = null;
		if (!string.IsNullOrEmpty(((Page)this).Request.QueryString["ID"]))
		{
			val2 = val.GetItemById(Convert.ToInt32(((Page)this).Request.QueryString["ID"], NumberFormatInfo.InvariantInfo));
			if (val2 == null)
			{
				return;
			}
		}
		ListItem selectedItem = ComplianceTagDropDown.SelectedItem;
		bool result = false;
		if (!string.IsNullOrEmpty(selectedItem.Value))
		{
			string[] array = selectedItem.Value.Split(';');
			if (array.Length == 4)
			{
				_ = array[0];
				string value = array[3];
				if (!bool.TryParse(value, out result))
				{
					result = false;
				}
			}
		}
		if (result)
		{
			ShowAssetIpsection(val2);
		}
		else
		{
			HideAssetIpsection();
		}
	}

	public void OKBtn_ClickTag(object sender, EventArgs e)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPList val = contextWeb.Lists[new Guid(((Page)this).Request.QueryString["List"])];
		SPListItem val2 = null;
		if (!string.IsNullOrEmpty(((Page)this).Request.QueryString["ID"]))
		{
			val2 = val.GetItemById(Convert.ToInt32(((Page)this).Request.QueryString["ID"], NumberFormatInfo.InvariantInfo));
		}
		ListItem selectedItem = ComplianceTagDropDown.SelectedItem;
		string text = null;
		bool result = false;
		bool result2 = false;
		bool result3 = false;
		if (!string.IsNullOrEmpty(selectedItem.Value))
		{
			string[] array = selectedItem.Value.Split(';');
			if (array.Length == 4)
			{
				text = array[0];
				string value = array[1];
				if (!bool.TryParse(value, out result))
				{
					throw new SPException("Please select a valid tag");
				}
				string value2 = array[2];
				if (!bool.TryParse(value2, out result2))
				{
					result2 = false;
				}
				string value3 = array[3];
				if (!bool.TryParse(value3, out result3))
				{
					result3 = false;
				}
			}
		}
		if (val2 == null)
		{
			bool bSyncToItems = ((CheckBox)(object)DefaultComplianceTagSyncToListItems).Checked;
			Utility.SetListDefaultTagSetting(val, text, result, bSyncToItems, result3, result2);
		}
		else
		{
			SPComplianceInformation complianceInfo = val2.ComplianceInfo;
			complianceInfo.ComplianceTag = text;
			complianceInfo.TagPolicyHold = result || result3;
			complianceInfo.TagPolicyRecord = result2;
			complianceInfo.Update();
			if (((Control)(object)inputFormSectionAssetId).Visible)
			{
				((SPItem)val2)["ComplianceAssetId"] = AssetIdTextBox.Text;
				val2.SystemUpdate();
			}
		}
		SPResourcePath redirectUrl = GetRedirectUrl(val, val2);
		RedirectOrClose(redirectUrl);
	}

	public void OKBtn_ClickHold(object sender, EventArgs e)
	{
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		SPSite hubSite = null;
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPWeb web = null;
		SPList val = contextWeb.Lists[new Guid(((Page)this).Request.QueryString["List"])];
		SPListItem itemById = val.GetItemById(Convert.ToInt32(((Page)this).Request.QueryString["ID"], NumberFormatInfo.InvariantInfo));
		if (RadHoldSet.Checked)
		{
			if (!(ddHoldSetList.SelectedValue != "0"))
			{
				throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "hold_noholdselected"));
			}
			SPListItem holdFromUrl = Hold.GetHoldFromUrl(contextWeb.Site, ref hubSite, ddHoldSetList.SelectedValue, out web);
			try
			{
				Hold.SetHoldInternal(itemById, holdFromUrl, tbxComments.Text, validate: false);
			}
			finally
			{
				if (web != null)
				{
					web.Dispose();
					web = null;
				}
				if (hubSite != null)
				{
					hubSite.Dispose();
					hubSite = null;
				}
			}
		}
		else
		{
			if (!RadHoldRemove.Checked)
			{
				throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "hold_noselection"));
			}
			if (!(ddHoldRemoveList.SelectedValue != "0"))
			{
				throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "hold_noholdselected"));
			}
			SPListItem holdFromUrl2 = Hold.GetHoldFromUrl(contextWeb.Site, ref hubSite, ddHoldRemoveList.SelectedValue, out web);
			try
			{
				Hold.RemoveHold(itemById, holdFromUrl2, tbxComments.Text);
			}
			finally
			{
				if (web != null)
				{
					web.Dispose();
					web = null;
				}
				if (hubSite != null)
				{
					hubSite.Dispose();
					hubSite = null;
				}
			}
		}
		SPResourcePath redirectUrl = GetRedirectUrl(val, itemById);
		RedirectOrClose(redirectUrl);
	}

	public void OKBtn_Click(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "ErrorSecurityValidationFailed"));
		}
		if (fDoTag)
		{
			OKBtn_ClickTag(sender, e);
		}
		else
		{
			OKBtn_ClickHold(sender, e);
		}
	}

	public void CancelButton_Click(object sender, EventArgs e)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPList val = contextWeb.Lists[new Guid(((Page)this).Request.QueryString["List"])];
		SPListItem item = null;
		if (!string.IsNullOrEmpty(((Page)this).Request.QueryString["ID"]))
		{
			item = val.GetItemById(Convert.ToInt32(((Page)this).Request.QueryString["ID"], NumberFormatInfo.InvariantInfo));
		}
		SPResourcePath redirectUrl = GetRedirectUrl(val, item);
		RedirectOrClose(redirectUrl);
	}

	private void RedirectOrClose(SPResourcePath redirectUrl)
	{
		if (((Control)(object)this).Context.Request.QueryString["IsDlg"] == "1")
		{
			CloseDialog();
		}
		else
		{
			SPUtility.Redirect(redirectUrl, (SPRedirectFlags)16, ((Control)(object)this).Context);
		}
	}

	private static SPResourcePath GetRedirectUrl(SPList list, SPListItem item)
	{
		SPResourcePath result = SPResourcePath.FromDecodedUrl(list.DefaultViewUrl);
		if (item != null && item.File != null && item.File.ParentFolder != null)
		{
			string strA = ((item.File.ParentFolder.Path != (SPResourcePath)null) ? item.File.ParentFolder.Path.DecodedUrl : null);
			string strB = ((item.ParentList.RootFolder.Path != (SPResourcePath)null) ? item.ParentList.RootFolder.Path.DecodedUrl : null);
			if (string.Compare(strA, strB, StringComparison.OrdinalIgnoreCase) != 0)
			{
				result = SPUrlUtility.CombineUrl(SPResourcePath.FromDecodedUrl(item.Web.Url), item.File.ParentFolder.Path);
			}
		}
		return result;
	}

	private void CloseDialog()
	{
		((Page)this).Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
		((Page)this).Response.Flush();
		((Page)this).Response.End();
	}

	private void initAssetId(SPListItem item, SPComplianceTag tag)
	{
		if (tag.IsEventTag)
		{
			ShowAssetIpsection(item);
		}
	}

	private void ShowAssetIpsection(SPListItem item)
	{
		if (item != null && ((SPItem)item).Fields.ContainsField("ComplianceAssetId"))
		{
			((Control)(object)inputFormSectionAssetId).Visible = true;
			AssetIdSection.Visible = true;
			AssetIdTextBox.Visible = true;
			AssetIdTextBox.Text = ((((SPItem)item)["ComplianceAssetId"] == null) ? "" : ((SPItem)item)["ComplianceAssetId"].ToString());
			assetIdDescription.Text = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "tag_AssetId_Description");
		}
	}

	private void HideAssetIpsection()
	{
		((Control)(object)inputFormSectionAssetId).Visible = false;
		AssetIdSection.Visible = false;
		AssetIdTextBox.Visible = false;
	}
}
