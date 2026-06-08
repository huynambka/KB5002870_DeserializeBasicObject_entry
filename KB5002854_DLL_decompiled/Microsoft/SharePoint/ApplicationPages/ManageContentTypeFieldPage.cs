using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ManageContentTypeFieldPage : ContentTypePageBase
{
	protected InputFormSection RequiredSection;

	protected InputFormSection PushDownSection;

	protected RadioButton radioRequired;

	protected RadioButton radioOptional;

	protected RadioButton radioHidden;

	protected HtmlInputHidden hidCtVersion;

	protected RadioButton RadPushDownYes;

	protected Button btnDelete;

	protected HtmlAnchor LinkManageField;

	private SPField m_field;

	private SPFieldLink m_fieldLink;

	private string FieldUrlFragment
	{
		get
		{
			string text = string.Empty;
			if (base.CurrentList != null)
			{
				text = "List=" + SPHttpUtility.UrlKeyValueEncode(base.CurrentList.ID) + "&";
			}
			if (CurrentField.InternalName.Length < 500)
			{
				return text + "Field=" + SPHttpUtility.UrlKeyValueEncode(CurrentField.InternalName);
			}
			return text + "FieldId=" + SPHttpUtility.UrlKeyValueEncode(CurrentField.Id.ToString("B"));
		}
	}

	protected SPField CurrentField
	{
		get
		{
			if (m_field == null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Fid");
				if (string.IsNullOrEmpty(value))
				{
					value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Field");
					m_field = base.ContentType.Fields.GetField(value);
				}
				else
				{
					m_field = base.ContentType.Fields[new Guid(value)];
				}
			}
			return m_field;
		}
	}

	protected string CurrentFieldDisplayName
	{
		get
		{
			if (CurrentFieldLink != null && CurrentFieldLink.HasDisplayNameOverride)
			{
				return CurrentFieldLink.DisplayName;
			}
			return CurrentField.Title;
		}
	}

	private SPFieldLink CurrentFieldLink
	{
		get
		{
			if (m_fieldLink == null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Fid");
				if (string.IsNullOrEmpty(value))
				{
					value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Field");
					m_fieldLink = base.ContentType.FieldLinks[value];
				}
				else
				{
					m_fieldLink = base.ContentType.FieldLinks[new Guid(value)];
				}
			}
			return m_fieldLink;
		}
	}

	protected static bool HasRequiredSetting(SPField field)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if ((int)field.Type == 17 || (int)field.Type == 8)
		{
			return false;
		}
		return true;
	}

	private string FindFieldSourceWeb()
	{
		SPWeb val = ((UnsecuredLayoutsPageBase)this).Web;
		while (val.Fields.GetFieldById(CurrentField.Id, false) == null)
		{
			val = val.ParentWeb;
			if (val.IsRootWeb)
			{
				break;
			}
		}
		return val.Url;
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Invalid comparison between Unknown and I4
		base.OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			string text = null;
			try
			{
				if (SPRequestParameterUtility.IsNotNull(((Page)(object)this).Request))
				{
					text = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "List", (SPRequestParameterSource)2);
				}
			}
			catch
			{
			}
			string text2;
			if (text != null)
			{
				LinkManageField.InnerText = ((UnsecuredLayoutsPageBase)this).GetResourceString("managecontenttypefield_edit_column", new object[0]);
				text2 = ((UnsecuredLayoutsPageBase)this).Web.Url;
			}
			else
			{
				LinkManageField.InnerText = ((UnsecuredLayoutsPageBase)this).GetResourceString("managecontenttypefield_edit_site_column", new object[0]);
				text2 = FindFieldSourceWeb();
			}
			if (Enum.IsDefined(typeof(SPFieldType), CurrentField.TypeAsString) && (int)CurrentField.Type != 7 && (int)CurrentField.Type != 20)
			{
				LinkManageField.HRef = SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncode(text2, true) + "/" + SPUtility.ContextLayoutsFolder + "/FldEdit.aspx?CloseOnCancel=1&" + FieldUrlFragment + "&Source=" + SPHttpUtility.UrlKeyValueEncode(((Page)(object)this).Request.RawUrl));
			}
			else
			{
				LinkManageField.HRef = SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncode(text2, true) + "/" + SPUtility.ContextLayoutsFolder + "/FldEditEx.aspx?CloseOnCancel=1&" + FieldUrlFragment + "&Source=" + SPHttpUtility.UrlKeyValueEncode(((Page)(object)this).Request.RawUrl));
			}
			HtmlAnchor linkManageField = LinkManageField;
			linkManageField.HRef = linkManageField.HRef + "&ctype=" + ((object)base.ContentType.Id/*cast due to .constrained prefix*/).ToString();
			hidCtVersion.Value = base.ContentType.Version.ToString();
			if (CurrentFieldLink.Hidden)
			{
				radioHidden.Checked = true;
			}
			else if (CurrentFieldLink.Required)
			{
				radioRequired.Checked = true;
			}
			else
			{
				radioOptional.Checked = true;
			}
			radioRequired.Enabled = HasRequiredSetting(CurrentField);
			radioOptional.Enabled = radioRequired.Enabled;
			radioHidden.Enabled = radioRequired.Enabled;
			((Control)(object)PushDownSection).Visible = base.CurrentList == null;
		}
		if (!CurrentField.CanBeDeleted)
		{
			btnDelete.Visible = false;
		}
		else
		{
			btnDelete.Attributes["onclick"] = "javascript:if(!ConfirmDelete()) return false;";
		}
	}

	protected void OnSubmit(object o, EventArgs e)
	{
		UpdateField();
	}

	protected void OnDelete(object o, EventArgs e)
	{
		if (base.CurrentList == null)
		{
			DeleteField(RadPushDownYes.Checked);
		}
		else
		{
			DeleteField();
		}
	}

	private void RedirectToPreviousPage()
	{
		SPUtility.Redirect("ManageContentType.aspx?" + base.UrlFragment, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	private void UpdateField()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		if (radioHidden.Checked)
		{
			CurrentFieldLink.Hidden = true;
			CurrentFieldLink.Required = false;
		}
		else if (radioRequired.Checked)
		{
			CurrentFieldLink.Hidden = false;
			CurrentFieldLink.Required = true;
		}
		else
		{
			CurrentFieldLink.Hidden = false;
			CurrentFieldLink.Required = false;
		}
		if (hidCtVersion.Value != base.ContentType.Version.ToString())
		{
			throw new SPException(SPResource.GetString("UpdatedConcurrencyException", new object[0]));
		}
		bool flag = ((Control)(object)PushDownSection).Visible && RadPushDownYes.Checked;
		SPLongOperation val = null;
		try
		{
			if (!flag)
			{
				base.ContentType.Update(flag);
			}
			else
			{
				val = new SPLongOperation((Page)(object)this);
				val.Begin();
				base.ContentType.Update(flag);
				val.End("ManageContentType.aspx?" + base.UrlFragment, (SPRedirectFlags)5, ((Control)(object)this).Context, string.Empty);
			}
			if (val == null)
			{
				RedirectToPreviousPage();
			}
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
			}
		}
	}

	private void DeleteCore()
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Fid");
		if (string.IsNullOrEmpty(value))
		{
			value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Field");
			base.ContentType.FieldLinks.Delete(value);
		}
		else
		{
			base.ContentType.FieldLinks.Delete(new Guid(value));
		}
	}

	private void DeleteField()
	{
		DeleteCore();
		base.ContentType.Update();
		RedirectToPreviousPage();
	}

	private void DeleteField(bool updateChildren)
	{
		DeleteCore();
		base.ContentType.Update(updateChildren);
		RedirectToPreviousPage();
	}
}
