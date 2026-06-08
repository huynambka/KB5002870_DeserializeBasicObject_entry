using System;
using System.Collections;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class NoCrawlColumns : BasePublishingPage
{
	protected const string StrValidation = "CollectionValidation";

	protected Label nocrawlColumnMessage;

	protected Button btnSave;

	protected SPWeb contextWeb;

	protected SPFieldCollection fields;

	protected string sourceUrl;

	protected ArrayList orderedFields;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)1073741824;

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		fields = contextWeb.Fields;
		sourceUrl = "settings.aspx";
		orderedFields = UnsecuredLayoutsPageBase.SortFields(fields, contextWeb.Locale);
		if (!((Page)(object)this).IsPostBack)
		{
			RenderValidationField();
		}
	}

	private void RenderValidationField()
	{
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "CollectionValidation", GetFieldCollectValidationCookie());
	}

	protected static bool IsFieldCrawlable(SPField fld)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		if (fld.Hidden)
		{
			return false;
		}
		if (!fld.Reorderable)
		{
			return false;
		}
		SPFieldType type = fld.Type;
		if ((int)type == 12 || (int)type == 18 || (int)type == 1 || (int)type == 21 || (int)type == 22 || (int)type == 29)
		{
			return false;
		}
		return true;
	}

	private string GetFieldCollectValidationCookie()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPField item in (SPBaseCollection)fields)
		{
			SPField val = item;
			stringBuilder.Append(val.Id.ToString("N", CultureInfo.InvariantCulture));
		}
		return ((SPBaseCollection)fields).Count.ToString(CultureInfo.InvariantCulture) + "-" + stringBuilder.ToString().GetHashCode().ToString(CultureInfo.InvariantCulture);
	}

	protected void BtnSaveClick(object sender, EventArgs e)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		string b = ((Control)(object)this).Page.Request.Form["CollectionValidation"];
		if (string.Equals(GetFieldCollectValidationCookie(), b))
		{
			string text = ((Control)(object)this).Page.Request.Form["NoCrawlColumns"];
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split(',');
				for (int i = 0; i < array.Length; i = checked(i + 1))
				{
					bool flag = array[i] == "1";
					SPField val = (SPField)orderedFields[i];
					if (flag != val.NoCrawl && (!flag || IsFieldCrawlable(val)))
					{
						val.NoCrawl = flag;
						val.Update(true);
					}
				}
			}
			SPUtility.Redirect(sourceUrl, (SPRedirectFlags)21, ((Control)(object)this).Context);
		}
		else
		{
			nocrawlColumnMessage.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Resources.GetString("ErrorSettingsPageConflict"));
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "ErrorScript", "ShowError();");
			RenderValidationField();
		}
	}
}
