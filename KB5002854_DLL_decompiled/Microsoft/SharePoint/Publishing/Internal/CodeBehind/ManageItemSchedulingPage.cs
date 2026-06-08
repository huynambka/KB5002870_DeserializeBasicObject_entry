using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ManageItemSchedulingPage : BasePublishingPage
{
	private const string ListQueryStringParam = "List";

	protected AssetUrlSelector areaWelcomePageSelector;

	protected CheckBox enableSchedulingCheckbox;

	protected DelegateValidationControl enableSchedulingValidation;

	public static readonly SPBasePermissions RequiredRightsMask = (SPBasePermissions)2048;

	private SPList currentList;

	protected override SPBasePermissions RightsRequired => RequiredRightsMask;

	protected SPList CurrentList
	{
		get
		{
			if (currentList == null)
			{
				string text = SPHttpUtility.UrlKeyValueDecode(((Page)(object)this).Request.QueryString["List"]);
				if (!string.IsNullOrEmpty(text))
				{
					Guid guid = new Guid(text);
					currentList = base.CurrentPublishingWeb.Web.Lists[guid];
				}
			}
			return currentList;
		}
	}

	protected void ButtonOkUpdatePageClick(object sender, EventArgs e)
	{
		if (enableSchedulingCheckbox.Checked)
		{
			ScheduledItem.RegisterSchedulingEventOnList(CurrentList);
		}
		else if (!enableSchedulingCheckbox.Checked)
		{
			ScheduledItem.DisableSchedulingOnList(CurrentList);
		}
		RedirectToFinishUrl((SPRedirectFlags)0);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			enableSchedulingCheckbox.Enabled = ScheduledItem.GetCanListPropertiesSupportScheduling(CurrentList);
			enableSchedulingCheckbox.Checked = ScheduledItem.GetIsSchedulingEventRegisteredOnList(CurrentList);
			enableSchedulingValidation.ValidationCallback = EnableSchedulingValidationCallback;
			enableSchedulingValidation.Validate();
		}
	}

	private void EnableSchedulingValidationCallback(DelegateValidationControl validationControl)
	{
		if (!(validationControl.IsValid = ScheduledItem.GetCanListPropertiesSupportScheduling(CurrentList)))
		{
			validationControl.ErrorMessage = Resources.GetString("ErrorListDoesNotSupportScheduling");
		}
	}
}
