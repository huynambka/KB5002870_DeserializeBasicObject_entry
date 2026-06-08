using System;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ContentsPage : LayoutsPageBase
{
	protected internal CheckBox allParts;

	protected WebPartPageContents contents;

	protected HtmlAnchor switchViewLink;

	protected HtmlGenericControl checkOutWebPartPage;

	protected HtmlTableCell personalizationCell;

	protected HtmlTableCell personalizationOffCell;

	protected HtmlTableRow perUserNoteRow;

	protected HtmlTableRow allUsersCautionRow;

	protected HtmlTableRow noPartsRow;

	protected HtmlTableRow allPartsRow;

	protected HtmlTableRow errorRow;

	protected Label errorLabel;

	protected Label pathAndTitleLabel;

	protected HtmlTableRow tableHeaderRow;

	protected HtmlInputHidden hdnToolbarAction;

	protected HtmlAnchor goBackLink;

	private bool errorTextSet;

	internal bool allPartsSelectedChanged;

	protected HtmlInputHidden hdnCurrentView;

	private void InitializeCustomizationControls()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Invalid comparison between Unknown and I4
		string text = SPHttpUtility.UrlPathEncode(Utility.MakeLayoutsServerRelative("spcontnt.aspx"), true);
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "url");
		if (value == null || value.Length == 0)
		{
			throw new SPException(SPResource.GetString("ContentsPageQueryStringRequired", new object[0]));
		}
		string text2 = value;
		int num = text2.IndexOf("?");
		if (num > -1)
		{
			text2 = text2.Substring(0, num);
		}
		SPFile val = (SPKillSwitch.IsActivated(new Guid("4EE8C539-8561-472A-88A5-130C9DDFC312"), "09/05/2016", "Use SPResourcePath KillSwitch") ? contents.Web.GetFile(text2) : contents.Web.GetFile(SPResourcePath.FromDecodedUrl(text2)));
		bool checkOutWebPartPageVisibility = false;
		if (val.InDocumentLibrary)
		{
			SPListItem item = val.Item;
			if (item != null)
			{
				((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)item;
				SPList parentList = item.ParentList;
				checkOutWebPartPageVisibility = ((parentList.ForceCheckout && (int)val.CheckOutType == 2) ? true : false);
			}
		}
		SetCheckOutWebPartPageVisibility(checkOutWebPartPageVisibility);
		if (contents.InCustomization)
		{
			hdnCurrentView.Value = "Shared";
			switchViewLink.Title = SPHttpUtility.NoEncode(WebPartPageResource.GetString("ContentsSwitchToPersonalTitle"));
			switchViewLink.InnerText = "\n" + SPHttpUtility.NoEncode(WebPartPageResource.GetString("ContentsSwitchToPersonalText")) + "\n";
			switchViewLink.HRef = SPHttpUtility.HtmlUrlAttributeEncode(text + "?pageview=Personal&url=" + SPHttpUtility.UrlKeyValueEncode(value));
		}
		else
		{
			hdnCurrentView.Value = "Personal";
			switchViewLink.Title = SPHttpUtility.NoEncode(WebPartPageResource.GetString("ContentsSwitchToAllUsersTitle"));
			switchViewLink.InnerText = "\n" + SPHttpUtility.NoEncode(WebPartPageResource.GetString("ContentsSwitchToAllUsersText")) + "\n";
			switchViewLink.HRef = SPHttpUtility.HtmlUrlAttributeEncode(text + "?pageview=Shared&url=" + SPHttpUtility.UrlKeyValueEncode(value));
		}
		InitializeTableRows();
	}

	internal void InitializeTableRows()
	{
		personalizationCell.Visible = !contents.InCustomization;
		personalizationOffCell.Visible = contents.InCustomization;
		perUserNoteRow.Visible = !contents.InCustomization;
		allUsersCautionRow.Visible = contents.InCustomization;
		noPartsRow.Visible = !contents.AnyWebParts;
		tableHeaderRow.Visible = contents.AnyWebParts;
		allPartsRow.Visible = contents.AnyWebParts;
	}

	protected void Page_Error(object sender, EventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		throw new SPException(SPResource.GetString("ContentsPageGenericError", new object[0]));
	}

	internal void SetPathLabel(Uri fullUri)
	{
		string text2 = default(string);
		try
		{
			string text = default(string);
			Utility.SplitUrl(fullUri, ref text, ref text2);
		}
		catch
		{
			text2 = string.Empty;
		}
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			int num = text2.LastIndexOf('.');
			if (num >= 0)
			{
				text2 = text2.Substring(0, num);
			}
			text2 = text2.Replace("+", Uri.HexEscape('+'));
			text2 = ((Page)this).Server.UrlDecode(text2);
			pathAndTitleLabel.Text = SPHttpUtility.HtmlEncode(text2);
		}
		string absolutePath = fullUri.AbsolutePath;
		if (fullUri.Query.Length > 0)
		{
			Regex regex = new Regex("[? | &]PAGEVIEW=(SHARED|PERSONAL)", RegexOptions.IgnoreCase);
			string text3 = fullUri.Query;
			Match match = regex.Match(text3);
			while (match.Success)
			{
				text3 = text3.Remove(match.Index, match.Length);
				match = regex.Match(text3);
			}
			if (text3.Length == 0)
			{
				absolutePath += "?";
			}
			else
			{
				if (text3[0] != '?')
				{
					text3 = "?" + text3;
				}
				absolutePath = absolutePath + text3 + "&";
			}
		}
		else
		{
			absolutePath += "?";
		}
		absolutePath = ((!contents.InCustomization) ? (absolutePath + "PageView=Personal") : (absolutePath + "PageView=Shared"));
		goBackLink.HRef = SPHttpUtility.HtmlUrlAttributeEncode(absolutePath);
	}

	internal void SetErrorText(string text)
	{
		if (!errorTextSet)
		{
			errorRow.Visible = true;
			errorLabel.Text = SPHttpUtility.HtmlEncode(text);
			errorTextSet = true;
		}
	}

	internal void ClearErrorText()
	{
		errorRow.Visible = false;
		errorLabel.Text = string.Empty;
	}

	private void OnAllPartsChanged(object sender, EventArgs e)
	{
		allPartsSelectedChanged = true;
		contents.CheckAllParts(allParts.Checked);
	}

	internal void SetCheckOutWebPartPageVisibility(bool visibility)
	{
		checkOutWebPartPage.Visible = visibility;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		allParts.CheckedChanged += OnAllPartsChanged;
		allParts.AutoPostBack = true;
		InitializeCustomizationControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoadComplete(EventArgs e)
	{
		if (!((LayoutsPageBase)this).PageTarget.DoesUserHavePermissions((SPBasePermissions)262144) && !((LayoutsPageBase)this).PageTarget.DoesUserHavePermissions((SPBasePermissions)536870912))
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
	}
}
