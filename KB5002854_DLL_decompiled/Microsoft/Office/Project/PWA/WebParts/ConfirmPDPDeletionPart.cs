using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ConfirmPDPDeletionPart : PWAPart
{
	private const string DeletePdp = "DeletePdp";

	private const string ConfirmPdpDelete = "ConfirmPdpDelete";

	private const string PdpUid = "PDPUid";

	private const string PdpDisplayName = "PDPName";

	private const string pdpDeletionProperty = "PDPCanBeDeleted";

	private const string pdpDeletionValue = "DeletionConfirmedByUser";

	protected virtual NameValueCollection QueryStringOptions => ((Control)(object)this).Page.Request.QueryString;

	private string CurrentUrl => PjContext.GetWebPartPageUrl("ConfirmPDPDeletion.aspx");

	private bool IsOptionPresent(string optionName)
	{
		return !string.IsNullOrEmpty(QueryStringOptions[optionName]);
	}

	private bool IsOptionSet(string optionName)
	{
		try
		{
			if (IsOptionPresent(optionName))
			{
				return Convert.ToBoolean(QueryStringOptions[optionName], CultureInfo.InvariantCulture);
			}
		}
		catch (FormatException)
		{
		}
		catch (ArgumentNullException)
		{
		}
		return false;
	}

	private bool GetPdpUid(ref Guid pdpUid)
	{
		try
		{
			if (IsOptionPresent("PDPUid"))
			{
				pdpUid = new Guid(QueryStringOptions["PDPUid"]);
				return pdpUid != Guid.Empty;
			}
		}
		catch (FormatException)
		{
		}
		catch (ArgumentNullException)
		{
		}
		return false;
	}

	private bool GetPdpDisplayName(ref string pdpName)
	{
		try
		{
			if (IsOptionPresent("PDPName"))
			{
				pdpName = QueryStringOptions["PDPName"];
				return !string.IsNullOrEmpty(pdpName);
			}
		}
		catch (FormatException)
		{
		}
		catch (ArgumentNullException)
		{
		}
		return false;
	}

	protected override void PWA_OnPreRender(EventArgs e)
	{
		base.PWA_OnPreRender(e);
		HideNavigationControls();
	}

	private void HideNavigationControls()
	{
		string[] array = new string[4] { "PlaceHolderTitleBreadcrumb", "PlaceHolderPageDescription", "ContentMap", "PlaceHolderLeftNavBar" };
		string[] array2 = array;
		foreach (string id in array2)
		{
			Control control = ((Control)(object)this).Page.Master.FindControl(id);
			if (control != null)
			{
				control.Visible = false;
			}
		}
	}

	protected override void PWA_OnLoad(EventArgs e)
	{
		base.PWA_OnLoad(e);
		Guid pdpUid = Guid.Empty;
		string pdpName = string.Empty;
		if (((Control)(object)this).Page.IsPostBack && IsOptionSet("DeletePdp") && GetPdpUid(ref pdpUid))
		{
			HandleDeletingPdp(pdpUid);
		}
		else if (IsOptionSet("ConfirmPdpDelete") && GetPdpUid(ref pdpUid) && GetPdpDisplayName(ref pdpName))
		{
			HandleConfirmingPDPDeletion(pdpUid, pdpName);
		}
		else
		{
			RedirectToAllPdpList();
		}
		LogUserEngagement("ConfirmPDPDeletion");
	}

	private void HandleDeletingPdp(Guid pdpUid)
	{
		DeletePdpFromList(pdpUid);
		RedirectToAllPdpList();
	}

	protected virtual void DeletePdpFromList(Guid pdpUid)
	{
		SPList pDPListObject = PJUtility.GetPDPListObject(PjContext);
		SPListItem itemByUniqueId = pDPListObject.GetItemByUniqueId(pdpUid);
		if (itemByUniqueId != null)
		{
			TagPDPForDeletion(itemByUniqueId);
			itemByUniqueId.Recycle();
		}
	}

	private void HandleConfirmingPDPDeletion(Guid pdpUid, string pdpName)
	{
		InitializeCancelButton(GetLocalizedString("WEBPARTS_CONFIRMPDPDELETION_CANCEL_BUTTON"));
		InitializeDeleteButton(GetLocalizedString("WEBPARTS_CONFIRMPDPDELETION_DELETE_BUTTON"), pdpUid);
		InitializeConfirmationText(GetLocalizedString("WEBPARTS_CONFIRMPDPDELETION_CONFIRM_FORMAT"), pdpName);
	}

	protected virtual void InitializeCancelButton(string buttonText)
	{
		Button button = TemplateContainer.FindControl("cancelButton") as Button;
		button.Text = buttonText;
		button.PostBackUrl = CurrentUrl;
	}

	protected virtual void InitializeDeleteButton(string buttonText, Guid pdpUid)
	{
		Button button = TemplateContainer.FindControl("deleteButton") as Button;
		button.Text = buttonText;
		button.PostBackUrl = PJUtility.FormatString("{0}?{1}=true&{2}={3}", CurrentUrl, "DeletePdp", "PDPUid", pdpUid);
	}

	protected virtual void InitializeConfirmationText(string confirmationFormat, string pdpName)
	{
		Literal literal = TemplateContainer.FindControl("confirmationTestLiteral") as Literal;
		literal.Text = PJUtility.FormatString(confirmationFormat, pdpName);
	}

	protected virtual string GetLocalizedString(string resourceId)
	{
		return PJUtility.GetLocalizedString(resourceId);
	}

	protected virtual void RedirectToAllPdpList()
	{
		PjContext.RedirectWebPartPage("Project Detail Pages/Forms/AllItems.aspx");
	}

	internal static void TagPDPForDeletion(SPListItem pdpItem)
	{
		pdpItem.Properties.Add("PDPCanBeDeleted", "DeletionConfirmedByUser");
		pdpItem.SystemUpdate(false);
	}

	internal static bool IsPDPTaggedForDeletion(SPListItem pdpItem)
	{
		if (!pdpItem.Properties.ContainsKey("PDPCanBeDeleted"))
		{
			return false;
		}
		return "DeletionConfirmedByUser" == Convert.ToString(pdpItem.Properties["PDPCanBeDeleted"], CultureInfo.InvariantCulture);
	}
}
