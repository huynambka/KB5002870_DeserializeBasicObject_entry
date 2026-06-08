using System;
using System.Security;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class EditTermPropertiesPage : BasePublishingPage
{
	protected TextBox friendlyUrlSegmentTextBox;

	protected EncodedLiteral fullUrlEncodedLiteral;

	protected DelegateValidationControl friendlyUrlSegmentValidator;

	protected TextBox navigationTitleTextBox;

	protected TextBox navigationHoverTextTextBox;

	protected CheckBox showInGlobalNavigationCheckBox;

	protected CheckBox showInCurrentNavigationCheckBox;

	protected DelegateValidationControl generalValidator;

	protected Button okButton;

	protected Button cancelButton;

	protected override bool RequireDefaultLayoutsRights => false;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)4;

	protected override void OnLoad(EventArgs e)
	{
		if (((Page)(object)this).IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		if (SPContext.Current.WebFeatures[FeatureIds.RollupPages] == null)
		{
			throw new InvalidOperationException(Resources.GetString("EditTermPropertiesErrorFeatureNotActive"));
		}
		base.OnLoad(e);
		if (!((Page)(object)this).IsPostBack)
		{
			TaxonomyNavigationContext current = TaxonomyNavigationContext.Current;
			if (current == null || current.NavigationTerm == null)
			{
				throw new ArgumentNullException(Resources.GetString("EditTermPropertiesErrorContextTermNotFound"));
			}
			NavigationTerm navigationTerm = current.NavigationTerm;
			friendlyUrlSegmentTextBox.Text = navigationTerm.FriendlyUrlSegment.Value;
			string text = CommonUtilities.ConcatUrls(SPContext.Current.Web.Url, navigationTerm.GetWebRelativeFriendlyUrl());
			((Literal)(object)fullUrlEncodedLiteral).Text = Resources.GetFormattedString("EditTermPropertiesFullUrl", text);
			navigationTitleTextBox.Text = navigationTerm.Title.Value;
			navigationHoverTextTextBox.Text = navigationTerm.HoverText;
			showInGlobalNavigationCheckBox.Checked = !navigationTerm.ExcludeFromGlobalNavigation;
			showInCurrentNavigationCheckBox.Checked = !navigationTerm.ExcludeFromCurrentNavigation;
		}
		cancelButton.Focus();
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		ULS.SendTraceTag(3539585u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Smooth Page Creation: edit navigation properties #IsValid:{0}", ((Page)(object)this).IsValid);
		bool flag = ((Page)(object)this).IsValid;
		if (!flag)
		{
			return;
		}
		NavigationTerm navigationTerm = TaxonomyNavigationContext.Current.NavigationTerm;
		if (navigationTerm != null)
		{
			string resolvedDisplayUrl = navigationTerm.GetResolvedDisplayUrl();
			TaxonomySession taxonomySession = TaxonomyNavigation.CreateTaxonomySessionForEdit(SPContext.Current.Web);
			using (TaxonomyNavigation.BeginElevationIfAuthorized(taxonomySession))
			{
				Term taxonomyTerm = navigationTerm.GetTaxonomyTerm(taxonomySession);
				NavigationTerm asEditable = navigationTerm.GetAsEditable(taxonomySession);
				try
				{
					try
					{
						string text = friendlyUrlSegmentTextBox.Text.Trim();
						if (asEditable.FriendlyUrlSegment.CustomValue != text)
						{
							asEditable.FriendlyUrlSegment.CustomValue = text;
						}
					}
					catch (FormatException ex)
					{
						friendlyUrlSegmentValidator.IsValid = false;
						friendlyUrlSegmentValidator.ErrorMessage = ex.Message;
						flag = false;
					}
					asEditable.Title.CustomValue = navigationTitleTextBox.Text.Trim();
					asEditable.HoverText = navigationHoverTextTextBox.Text.Trim();
					asEditable.ExcludeFromGlobalNavigation = !showInGlobalNavigationCheckBox.Checked;
					asEditable.ExcludeFromCurrentNavigation = !showInCurrentNavigationCheckBox.Checked;
				}
				catch (UnauthorizedAccessException ex2)
				{
					generalValidator.ErrorMessage = ex2.Message;
					generalValidator.IsValid = false;
					flag = false;
				}
				if (flag)
				{
					taxonomyTerm.TermStore.CommitAll();
					TaxonomyNavigation.FlushTermSetFromCache(SPContext.Current.Web, taxonomyTerm.TermSet);
					string resolvedDisplayUrl2 = asEditable.GetResolvedDisplayUrl();
					if (string.IsNullOrEmpty(FinishUrl) || !resolvedDisplayUrl2.Equals(resolvedDisplayUrl, StringComparison.OrdinalIgnoreCase))
					{
						string text2 = SPContext.Current.Site.MakeFullUrl(resolvedDisplayUrl2);
						SPUtility.Redirect(text2, (SPRedirectFlags)0, ((Control)(object)this).Context);
					}
					else
					{
						RedirectToFinishUrl((SPRedirectFlags)0);
					}
				}
				return;
			}
		}
		throw new ArgumentNullException(Resources.GetString("EditTermPropertiesErrorContextTermNotFound"));
	}
}
