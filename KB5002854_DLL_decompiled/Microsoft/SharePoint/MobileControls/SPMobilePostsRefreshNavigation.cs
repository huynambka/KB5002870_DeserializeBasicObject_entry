using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobilePostsRefreshNavigation : SPMobileButtonNavigation
{
	private string m_ControlForRefresh;

	private SPMobileCategoryPicker m_CategoryPicker;

	public override string RedirectUrl
	{
		get
		{
			if (string.IsNullOrEmpty(base.RedirectUrl))
			{
				string text = string.Empty;
				if (CategoryPicker != null)
				{
					string pageFileName = "bloghome.aspx";
					text = SPMobileUtility.GetPageUrl(pageFileName, Web);
					text = MoblogUtility.AppendViewType(text, flipViewType: false);
					SPMobileSafeSelectionList categorySelectionListControl = CategoryPicker.CategorySelectionListControl;
					if (categorySelectionListControl.Selection != null)
					{
						string allCategoriesValue = CategoryPicker.AllCategoriesValue;
						if (!allCategoriesValue.Equals(categorySelectionListControl.Selection.Value))
						{
							text = MoblogUtility.AppendCategoryQueryString(text, categorySelectionListControl.Selection.Text);
						}
					}
				}
				base.RedirectUrl = text;
			}
			return base.RedirectUrl;
		}
	}

	public override SPList List => MoblogUtility.GetPostsList(MobileContext);

	protected override bool DisplayNavigation => true;

	public string ControlForRefresh
	{
		get
		{
			return m_ControlForRefresh;
		}
		set
		{
			m_ControlForRefresh = value;
		}
	}

	internal SPMobileCategoryPicker CategoryPicker
	{
		get
		{
			if (m_CategoryPicker == null)
			{
				m_CategoryPicker = FindCategoryPicker(base.MobilePage);
			}
			return m_CategoryPicker;
		}
	}

	internal SPMobileCategoryPicker FindCategoryPicker(Control parent)
	{
		Control control = null;
		foreach (Control control2 in parent.Controls)
		{
			if (control2.ID == ControlForRefresh)
			{
				control = control2;
				break;
			}
			if (control2.Controls.Count > 0)
			{
				control = FindCategoryPicker(control2);
				if (control != null)
				{
					break;
				}
			}
		}
		return control as SPMobileCategoryPicker;
	}
}
