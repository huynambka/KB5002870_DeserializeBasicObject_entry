using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CreateWorkbook : LayoutsPageBase
{
	protected InputFormTextBox TextBoxName;

	protected InputFormTextBox TextBoxTitle;

	protected InputFormTextBox TextBoxDescription;

	protected InputFormCustomValidator PageLevelError;

	protected DropDownList CategoryDropDown;

	protected DropDownList StatusDropDown;

	protected PeopleEditor ReportOwner;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "Source");
			string value2 = ((!string.IsNullOrEmpty(value) && SPUtility.RedirectValidate(value, ((Control)(object)this).Context)) ? value : ((!(((Control)(object)this).Page.Request.UrlReferrer != null) || !SPUtility.RedirectValidate(((Control)(object)this).Page.Request.UrlReferrer.AbsoluteUri, ((Control)(object)this).Context)) ? SPContext.Current.Web.Url : ((Control)(object)this).Page.Request.UrlReferrer.AbsoluteUri));
			((Control)(object)this).ViewState["Referrer"] = value2;
		}
		SPContext current = SPContext.Current;
		HttpContext current2 = HttpContext.Current;
		current.Web.AllowUnsafeUpdates = true;
		SPFolder folder = current.Web.GetFolder(SPRequestParameterUtility.GetValue<string>(current2.Request, "RootFolder"));
		string uniqueFilenameForDisplay = GetUniqueFilenameForDisplay(folder);
		((TextBox)(object)TextBoxName).Text = uniqueFilenameForDisplay;
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	private static string GetUniqueFilenameForDisplay(SPFolder folder)
	{
		string text = StringResourceManager.GetString((LocStringId)7185);
		int num = 1;
		string fileUrl = folder.Url + "/" + text + num.ToString(CultureInfo.InvariantCulture) + ".xlsx";
		while (FileExists(folder, fileUrl))
		{
			num = checked(num + 1);
			fileUrl = folder.Url + "/" + text + num.ToString(CultureInfo.InvariantCulture) + ".xlsx";
		}
		return text + num.ToString(CultureInfo.InvariantCulture);
	}

	private static bool FileExists(SPFolder folder, string fileUrl)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		bool result = false;
		foreach (SPFile item in (SPBaseCollection)folder.Files)
		{
			SPFile val = item;
			if (string.Compare(val.Url, fileUrl, StringComparison.OrdinalIgnoreCase) == 0)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	protected unsafe void ButtonOk_Click(object sender, EventArgs e)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected O, but got Unknown
		try
		{
			SPContext current = SPContext.Current;
			HttpContext current2 = HttpContext.Current;
			current.Web.AllowUnsafeUpdates = true;
			string path = SPUtility.GetVersionedGenericSetupPath("Template", current.Web.Site.CompatibilityLevel) + "\\Features\\BizAppsCTypes\\Template.xlsx";
			FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read);
			BinaryReader binaryReader = new BinaryReader(fileStream);
			byte[] array = binaryReader.ReadBytes(checked((int)fileStream.Length));
			SPContentTypeId val = default(SPContentTypeId);
			((SPContentTypeId)(ref val))._002Ector("0x01010058DDEB47312E4967BFC1576B96E8C3D4");
			SPContentTypeId val2 = current.List.ContentTypes.BestMatch(val);
			string name = current.List.ContentTypes[val2].Name;
			string text = ((object)(*(SPContentTypeId*)(&val2))/*cast due to .constrained prefix*/).ToString();
			SPFolder folder = current.Web.GetFolder(SPRequestParameterUtility.GetValue<string>(current2.Request, "RootFolder"));
			string text2 = folder.Url + "/" + ((TextBox)(object)TextBoxName).Text + ".xlsx";
			SPFile val3 = folder.Files.Add(text2, array);
			((SPItem)val3.Item)["ContentType"] = name;
			((SPItem)val3.Item)["ContentTypeId"] = text;
			((SPItem)val3.Item)["Title"] = ((TextBox)(object)TextBoxTitle).Text;
			((SPItem)val3.Item)["ReportDescription"] = ((TextBox)(object)TextBoxDescription).Text;
			((SPItem)val3.Item)["ReportCategory"] = CategoryDropDown.SelectedValue;
			((SPItem)val3.Item)["ReportStatus"] = StatusDropDown.SelectedValue;
			((EntityEditor)ReportOwner).Validate();
			if (((EntityEditor)ReportOwner).IsValid && ((EntityEditor)ReportOwner).ResolvedEntities.Count > 0)
			{
				PickerEntity val4 = (PickerEntity)((EntityEditor)ReportOwner).ResolvedEntities[0];
				if (val4.EntityData.Contains("SPUserID"))
				{
					((SPItem)val3.Item)["ReportOwner"] = val4.EntityData["SPUserID"];
				}
			}
			((SPItem)val3.Item).Update();
			Redirect();
		}
		catch (ArgumentException ex)
		{
			((BaseValidator)(object)PageLevelError).ErrorMessage = ex.Message;
			((BaseValidator)(object)PageLevelError).IsValid = false;
		}
	}

	protected void ButtonCancel_Click(object sender, EventArgs e)
	{
		Redirect();
	}

	private void Redirect()
	{
		if (!SPUtility.Redirect(((Control)(object)this).ViewState["Referrer"].ToString(), (SPRedirectFlags)64, ((Control)(object)this).Context))
		{
			ULS.SendTraceTag(947348344u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "why does redirect fail!, url: {0}", ((Control)(object)this).ViewState["Referrer"].ToString());
		}
	}
}
