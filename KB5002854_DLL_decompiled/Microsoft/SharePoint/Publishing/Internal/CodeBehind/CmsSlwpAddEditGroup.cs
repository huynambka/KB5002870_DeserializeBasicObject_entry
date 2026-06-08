using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class CmsSlwpAddEditGroup : UnsecuredLayoutsPageBase
{
	private enum Mode
	{
		Add,
		Edit
	}

	protected TextBox nameTextBox;

	protected CustomValidator nameCustomValidator;

	private string linkId;

	private List<string> availableGroups = new List<string>();

	private Mode mode;

	protected PlaceHolder placeHolderHeaderPageTitle;

	protected override void OnInit(EventArgs e)
	{
		ULS.Initialize();
		ULS.SendTraceTag(913273712u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CmsSlwpAddEditGroup.OnInit");
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		registerForEvents();
	}

	protected override void OnLoad(EventArgs e)
	{
		ULS.SendTraceTag(913273713u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CmsSlwpAddEditGroup.OnLoad");
		string strA = ((Control)(object)this).Page.Request.QueryString["Mode"];
		if (string.Compare(strA, "Edit", StringComparison.OrdinalIgnoreCase) == 0)
		{
			mode = Mode.Edit;
			string text = ((Control)(object)this).Page.Request.QueryString["LinkId"];
			linkId = text;
		}
		if (mode == Mode.Add)
		{
			placeHolderHeaderPageTitle.Controls.Add(new LiteralControl(Resources.GetString("SlwpNewGroupText")));
		}
		else
		{
			placeHolderHeaderPageTitle.Controls.Add(new LiteralControl(Resources.GetString("SlwpEditGroupText")));
		}
		populateAvailableGroups();
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
	}

	protected void ValidateGroupName(object source, ServerValidateEventArgs args)
	{
		string text = args.Value;
		try
		{
			text = SummaryLinkInputValidator.TrimAndValidateGroupName(text);
			if (mode == Mode.Edit)
			{
				string strB = ((Control)(object)this).Page.Request.Form["OriginalName"];
				if (string.Compare(text, strB, StringComparison.OrdinalIgnoreCase) != 0)
				{
					SummaryLinkInputValidator.ValidateGroupNameAgainstAvailableGroups(text, availableGroups);
				}
			}
			else
			{
				SummaryLinkInputValidator.ValidateGroupNameAgainstAvailableGroups(text, availableGroups);
			}
			nameTextBox.Text = text;
		}
		catch (ArgumentException ex)
		{
			nameCustomValidator.ErrorMessage = ex.Message;
			nameTextBox.Text = text;
			args.IsValid = false;
		}
	}

	private void registerForEvents()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(913273714u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CmsSlwpAddEditGroup.registerForEvents");
		((DialogMaster)((Control)(object)this).Page.Master).OkButton.Click += BtnCmsSlwpAddEditGroupOKClick;
	}

	protected void BtnCmsSlwpAddEditGroupOKClick(object sender, EventArgs e)
	{
		if (!((Control)(object)this).Page.IsValid)
		{
			ULS.SendTraceTag(913273715u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CmsSlwpAddEditGroup: Page.IsValid is false");
			return;
		}
		string text = "setModalDialogReturnValue(window,\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(getReturnValue()) + "\"); window.close(); ";
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(CmsSlwpAddEditGroup), "CmsSlwpAddEditGroup", text);
	}

	private string getReturnValue()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SLWP_PARAM");
		if (mode == Mode.Add)
		{
			stringBuilder.Append(";Action=AddGroup");
		}
		else
		{
			stringBuilder.Append(";Action=EditGroup");
			stringBuilder.Append(";LinkId=" + SPHttpUtility.UrlKeyValueEncode(linkId));
		}
		stringBuilder.Append(";Name=" + SPHttpUtility.UrlKeyValueEncode(nameTextBox.Text));
		return stringBuilder.ToString();
	}

	private void populateAvailableGroups()
	{
		string text = ((Control)(object)this).Page.Request.Form["AvailableGroups"];
		if (text != null)
		{
			string[] array = text.Split('&');
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				availableGroups.Add(SPHttpUtility.UrlKeyValueDecode(text2));
			}
		}
	}
}
