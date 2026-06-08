using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class VariationLabelPage15 : VariationLabelPage
{
	[DataContract]
	internal class JsonVariationLocaleLabel
	{
		[DataMember]
		internal string DisplayName;

		[DataMember]
		internal string LabelName;

		[DataMember]
		internal int Id;
	}

	[DataContract]
	internal class JsonVariationLocaleLabels
	{
		[DataMember]
		internal JsonVariationLocaleLabel[] Labels;
	}

	[DataContract]
	internal class JsonMachineTranslationLanguages
	{
		[DataMember]
		internal int[] Languages;
	}

	protected PeopleEditor ownerPicker;

	protected InputFormSection variationsHomeSection;

	protected Button browseButton;

	protected Label parentUrlLabel;

	protected PlaceHolder infoRootWebReadOnly;

	protected PlaceHolder invalidRootWebUrlWarning;

	protected PlaceHolder invalidRootAreaWarning;

	protected TextBox variationRootWeb;

	protected Label pageUrlLabelPrefix;

	protected Label pageUrlLabelSuffix;

	protected InputFormCustomValidator ownerValidator;

	public static string CurrentWebContext => SPContext.GetContext(HttpContext.Current).Web.ServerRelativeUrl;

	protected override void DisableEditing()
	{
		labelTextBox.Enabled = false;
		languageDropDownList.Enabled = false;
		localeDropDownList.Enabled = false;
		sourceVariationSourceHierarchyCheckBox.Enabled = false;
		sourceVariationWarning.Visible = false;
		variationRootWeb.Enabled = false;
		browseButton.Enabled = false;
	}

	protected void BrowseButtonClick(object sender, EventArgs e)
	{
	}

	protected override void PopulateVersioned(SPListItem labelItem, VariationLabel sourceLabel)
	{
		string empty = string.Empty;
		if (labelItem != null && labelItem.Properties.ContainsKey("LabelOwner"))
		{
			empty = labelItem.Properties["LabelOwner"] as string;
			if (!string.IsNullOrEmpty(empty))
			{
				ownerPicker.CommaSeparatedAccounts = empty;
			}
		}
	}

	protected internal override void OnOkVersioned(SPListItem labelItem)
	{
		if (((EntityEditor)ownerPicker).IsValid)
		{
			labelItem.Properties["LabelOwner"] = ownerPicker.CommaSeparatedAccounts;
			((SPItem)labelItem)["NotificationMode"] = true;
			((SPItem)labelItem)["Hierarchy Creation Mode"] = VariationLabel.GetHierarchyCreationStringFromMode(VariationLabel.HierarchyCreation.SitesAndPages);
		}
	}

	protected override void OnInit(EventArgs args)
	{
		base.OnInit(args);
		RegisterClientData(base.Locales, ((Control)(object)this).Page);
	}

	internal static void RegisterClientData(SPLocaleCollection locales, Page page)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		JsonVariationLocaleLabels jsonVariationLocaleLabels = new JsonVariationLocaleLabels();
		List<JsonVariationLocaleLabel> list = new List<JsonVariationLocaleLabel>();
		foreach (SPLocale item in (SPBaseCollection)locales)
		{
			SPLocale val = item;
			CultureInfo cultureInfo = new CultureInfo(val.LCID);
			list.Add(new JsonVariationLocaleLabel
			{
				DisplayName = val.DisplayName,
				LabelName = cultureInfo.Name.ToLower(CultureInfo.CurrentUICulture),
				Id = val.LCID
			});
		}
		jsonVariationLocaleLabels.Labels = list.ToArray();
		jsonVariationLocaleLabels.OutputJson(page, "variationLocaleLabels");
		JsonMachineTranslationLanguages jsonMachineTranslationLanguages = new JsonMachineTranslationLanguages();
		List<int> list2 = new List<int>();
		if (SPContext.Current.SiteFeatures[SmsFeatureIds.Translation] != null)
		{
			IEnumerable<CultureInfo> machineTranslationLanguages = VariationsTranslationFacade.GetMachineTranslationLanguages(SPServiceContext.Current);
			foreach (CultureInfo item2 in machineTranslationLanguages)
			{
				list2.Add(item2.LCID);
			}
		}
		jsonMachineTranslationLanguages.Languages = list2.ToArray();
		jsonMachineTranslationLanguages.OutputJson(page, "machineTranslationLanguages");
	}

	protected override void OnLoad(EventArgs args)
	{
		browseButton.CausesValidation = false;
		browseButton.Attributes.Add("onclick", "return HandleBrowseClick();");
		languageDropDownList.Focus();
		infoRootWebReadOnly.Visible = false;
		invalidRootWebUrlWarning.Visible = false;
		invalidRootAreaWarning.Visible = false;
		base.OnLoad(args);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			parentUrlLabel.Text = SPEncode.HtmlEncode(SPContext.Current.Site.Url);
			pageUrlLabelPrefix.Text = Resources.GetFormattedString("VariationSourceLabelUrlPreviewPrefix", parentUrlLabel.Text + "/");
			if (base.UIMode == PageUIMode.Display || base.UIMode == PageUIMode.Edit)
			{
				CachedVariationSettings cachedVariationSettings = CachedVariationSettings.CreateVariationSettings(((UnsecuredLayoutsPageBase)this).Site);
				string serverRelativeUrlFromFullUrl = CommonUtilities.GetServerRelativeUrlFromFullUrl(cachedVariationSettings.RootPublishingWebUrl);
				variationRootWeb.Text = SPHttpUtility.HtmlEncode(CommonUtilities.GetSiteRelativeUrlForWeb(serverRelativeUrlFromFullUrl));
			}
			if (base.UIMode == PageUIMode.Display)
			{
				flagControlTextBox.Enabled = false;
				((WebControl)(object)ownerPicker).Enabled = false;
				sourceVariationPublishingTemplateDropDownList.Enabled = false;
			}
		}
	}

	protected override bool createNewRootArea(SPSite currentSite)
	{
		return createNewRootArea(currentSite, variationRootWeb, invalidRootWebUrlWarning, invalidRootAreaWarning);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "2BE36DA2-D0DE-4623-B335-3BB7E1F5B9CF" })]
	internal static bool createNewRootArea(SPSite currentSite, TextBox variationRootWeb, PlaceHolder invalidRootWebUrlWarning, PlaceHolder invalidRootAreaWarning)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		SPSite val = null;
		SPWeb val2 = null;
		PublishingWeb publishingWeb = null;
		try
		{
			string empty = string.Empty;
			bool flag = string.IsNullOrEmpty(variationRootWeb.Text);
			if (flag)
			{
				invalidRootWebUrlWarning.Visible = true;
				return false;
			}
			empty = variationRootWeb.Text.Trim().Trim('/');
			string siteCollectionRelativeUrl = empty;
			empty = CommonUtilities.MakeServerRelativeUrl(empty);
			val = new SPSite(SPContext.Current.Site.Url);
			val2 = val.OpenWeb(empty);
			Uri uri = null;
			try
			{
				uri = new Uri(val2.Url);
			}
			catch (FileNotFoundException)
			{
				invalidRootWebUrlWarning.Visible = true;
				return false;
			}
			string strB = uri.PathAndQuery.ToUpperInvariant().TrimEnd('/');
			string uriString = CommonUtilities.ConvertToAbsoluteUrl(siteCollectionRelativeUrl, val);
			Uri uri2 = new Uri(uriString);
			string strA = uri2.PathAndQuery.ToUpperInvariant().TrimEnd('/');
			if (string.Compare(strA, strB, StringComparison.OrdinalIgnoreCase) != 0)
			{
				invalidRootWebUrlWarning.Visible = true;
				return false;
			}
			if (!PublishingWeb.IsPublishingWeb(val2))
			{
				invalidRootAreaWarning.Visible = true;
				return false;
			}
			publishingWeb = PublishingWeb.GetPublishingWeb(val2);
			using VariationSettings variationSettings = VariationSettingsFactory.CreateVariationSettings(currentSite);
			PublishingWeb rootPublishingWeb = variationSettings.RootPublishingWeb;
			if (flag && rootPublishingWeb != null)
			{
				variationSettings.RootPublishingWeb = null;
			}
			else if (publishingWeb != null)
			{
				variationSettings.RootPublishingWeb = publishingWeb;
			}
		}
		finally
		{
			if (val2 != null)
			{
				val2.Close();
			}
			if (val != null)
			{
				val.Close();
			}
		}
		return true;
	}

	protected void ValidateOwner(object sender, ServerValidateEventArgs e)
	{
		ValidateOwner(e, ownerValidator, ownerPicker, ((UnsecuredLayoutsPageBase)this).Site);
	}

	internal static void ValidateOwner(ServerValidateEventArgs e, InputFormCustomValidator ownerValidator, PeopleEditor ownerPicker, SPSite site)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		if (string.IsNullOrEmpty(ownerPicker.CommaSeparatedAccounts))
		{
			return;
		}
		if (e != null)
		{
			e.IsValid = true;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (PickerEntity resolvedEntity in ((EntityEditor)ownerPicker).ResolvedEntities)
		{
			PickerEntity val = resolvedEntity;
			try
			{
				SPUser val2 = site.RootWeb.AllUsers[val.Key];
				if (val2 == null)
				{
					stringBuilder.Append(val.DisplayText);
					stringBuilder.Append(';');
				}
			}
			catch (SPException)
			{
				stringBuilder.Append(val.DisplayText);
				stringBuilder.Append(';');
			}
		}
		if (stringBuilder.Length > 0)
		{
			if (e != null)
			{
				e.IsValid = false;
			}
			stringBuilder.Remove(checked(stringBuilder.Length - 1), 1);
			((BaseValidator)(object)ownerValidator).ErrorMessage = string.Format(CultureInfo.CurrentUICulture, HttpContext.GetGlobalResourceObject("cms", "VariationLabel_OwnerNotInSite", CultureInfo.CurrentCulture).ToString(), new object[1] { stringBuilder.ToString() });
		}
	}
}
