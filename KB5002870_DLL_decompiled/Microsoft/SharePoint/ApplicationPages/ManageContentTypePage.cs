using System;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ManageContentTypePage : ContentTypePageBase, IPostBackEventHandler
{
	private const string DeleteAction = "Delete";

	protected HtmlInputHidden hidCtVersion;

	protected FeatureLinks GeneralLinks;

	protected FeatureLinks FieldsLinks;

	private SPFieldCollection m_fields;

	public SPFieldCollection Fields
	{
		get
		{
			if (m_fields == null)
			{
				if (base.CurrentList != null)
				{
					m_fields = base.CurrentList.Fields;
				}
				else
				{
					m_fields = ((UnsecuredLayoutsPageBase)this).Web.AvailableFields;
				}
			}
			return m_fields;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
		((Page)(object)this).EnableViewStateMac = true;
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return LoadViewStateHelper.LoadViewStateOrNull(() => ((Page)(object)this).LoadPageStateFromPersistenceMedium());
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			hidCtVersion.Value = base.ContentType.Version.ToString();
		}
		if (base.CurrentList == null)
		{
			GeneralLinks.Location = "Microsoft.SharePoint.ContentTypeTemplateSettings";
			FieldsLinks.Location = "Microsoft.SharePoint.ContentTypeTemplateSettings";
		}
		else
		{
			GeneralLinks.Location = "Microsoft.SharePoint.ContentTypeSettings";
			FieldsLinks.Location = "Microsoft.SharePoint.ContentTypeSettings";
		}
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "Delete")
		{
			DeleteContentType();
		}
	}

	private void CheckVisibility(AddLinkEventArgs e)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Invalid comparison between Unknown and I4
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Invalid comparison between Unknown and I4
		SPCustomActionElement customActionElement;
		if (base.ContentType.Sealed || base.ContentType.ReadOnly)
		{
			customActionElement = e.CustomActionElement;
			if (customActionElement != null)
			{
				if (base.ContentType.Sealed)
				{
					e.Link.Visible = customActionElement.ShowInSealedContentTypes;
				}
				else
				{
					e.Link.Visible = customActionElement.ShowInReadOnlyContentTypes;
				}
			}
		}
		if (!e.Link.Visible)
		{
			return;
		}
		customActionElement = e.CustomActionElement;
		if (customActionElement == null || !(customActionElement.RegistrationType == "ContentType"))
		{
			return;
		}
		string registrationId = customActionElement.RegistrationId;
		if (!string.IsNullOrEmpty(registrationId))
		{
			SPContentTypeId val = default(SPContentTypeId);
			((SPContentTypeId)(ref val))._002Ector(registrationId);
			SPContentTypeId id = base.ContentType.Id;
			if (!((SPContentTypeId)(ref id)).IsChildOf(val))
			{
				e.Link.Visible = false;
			}
		}
		if (e.Link.Visible && base.CurrentList != null && (int)base.CurrentList.BaseType != 1)
		{
			if (!customActionElement.ShowInLists)
			{
				e.Link.Visible = false;
			}
			else if ((int)base.CurrentList.BaseTemplate == 140 && e.Link.ID == "ChangeWorkflowSettings")
			{
				e.Link.Visible = false;
			}
		}
	}

	public void OnAddGeneralLink(object sender, AddLinkEventArgs e)
	{
		CheckVisibility(e);
		if (e.Link.ID == "RemoveContentType")
		{
			e.Link.Attributes["onclick"] = "javascript:return(confirm(strConfirm));";
			e.Link.NavigateUrl = ((Control)(object)this).Page.ClientScript.GetPostBackClientHyperlink((Control)(object)this, "Delete");
		}
		else
		{
			string navigateUrl = e.Link.NavigateUrl;
			navigateUrl = ((navigateUrl.IndexOf('?') < 0) ? (navigateUrl + "?" + base.UrlFragment) : (navigateUrl + "&" + base.UrlFragment));
			e.Link.NavigateUrl = navigateUrl;
		}
	}

	public void OnAddFieldsLink(object sender, AddLinkEventArgs e)
	{
		CheckVisibility(e);
		string navigateUrl = e.Link.NavigateUrl;
		bool flag = navigateUrl.EndsWith("fldnew.aspx");
		navigateUrl = ((navigateUrl.IndexOf('?') < 0) ? (navigateUrl + "?" + base.UrlFragment) : (navigateUrl + "&" + base.UrlFragment));
		if (flag)
		{
			navigateUrl = navigateUrl + "&Source=" + SPHttpUtility.UrlKeyValueEncode(((Control)(object)this).Page.Request.RawUrl.ToString());
		}
		e.Link.NavigateUrl = navigateUrl;
	}

	private void DeleteContentType()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (hidCtVersion.Value != base.ContentType.Version.ToString())
		{
			throw new SPException(SPResource.GetString("UpdatedConcurrencyException", new object[0]));
		}
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		base.ContentType.Delete();
		RedirectToPreviousPage();
	}

	private void RedirectToPreviousPage()
	{
		if (base.CurrentList == null)
		{
			SPUtility.Redirect("mngctype.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
		else
		{
			SPUtility.Redirect("listedit.aspx?List=" + base.CurrentList.ID.ToString("B"), (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
	}

	public void RenderContentTypeFields(HtmlTextWriter writer)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		SPFieldCollection fields = Fields;
		SPContentTypeCollection availableContentTypes = ((UnsecuredLayoutsPageBase)this).Web.AvailableContentTypes;
		string text = "";
		int num = 0;
		foreach (SPFieldLink item in (SPBaseCollection)base.ContentType.FieldLinks)
		{
			SPFieldLink val = item;
			SPField val2;
			try
			{
				val2 = fields[val.Id];
			}
			catch (ArgumentException)
			{
				continue;
			}
			if (!val2.Reorderable)
			{
				continue;
			}
			num++;
			SPContentType source = ContentTypePageUtil.GetSource(val2, base.ContentType, availableContentTypes);
			text = ((text == "") ? "ms-alternating" : "");
			writer.Write("<tr class='");
			writer.Write(text);
			writer.Write("' id='id");
			writer.Write(val2.Id);
			writer.Write("'><td class=\"ms-vb2\" id='id");
			SPHttpUtility.HtmlEncode(val2.InternalName, (TextWriter)writer);
			writer.Write("'>");
			string text2 = (val.HasDisplayNameOverride ? val.DisplayName : val2.Title);
			if (base.ContentType.Sealed || base.ContentType.ReadOnly || !val2.CanBeDisplayedInEditForm || (val2.ReadOnlyField && !val2.Hidden && val2.XPath != null))
			{
				SPHttpUtility.HtmlEncode(text2, (TextWriter)writer);
			}
			else
			{
				writer.Write("<a id='LinkManageField'");
				writer.Write(num);
				writer.Write("' href=\"ManageContentTypeField.aspx?");
				writer.Write(base.UrlFragment);
				if (val2.InternalName.Length < 500)
				{
					writer.Write("&amp;Field=");
					SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlKeyValueEncode(val2.InternalName), (TextWriter)writer);
				}
				writer.Write("&amp;Fid=");
				SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlKeyValueEncode(val2.Id.ToString("B")), (TextWriter)writer);
				writer.Write("\">");
				SPHttpUtility.HtmlEncode(text2, (TextWriter)writer);
				writer.Write("</a>");
			}
			writer.Write("</td><td class=\"ms-vb2\" >");
			SPHttpUtility.HtmlEncode(val2.TypeDisplayName, (TextWriter)writer);
			writer.Write("</td>");
			writer.Write("<td class=\"ms-vb2\" >");
			if (val.Hidden)
			{
				SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("managecontenttype_fields_hidden", new object[0]), (TextWriter)writer);
			}
			else if (val.Required)
			{
				SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("managecontenttype_fields_required", new object[0]), (TextWriter)writer);
			}
			else
			{
				SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("managecontenttype_fields_optional", new object[0]), (TextWriter)writer);
			}
			writer.Write("</td><td class=\"ms-vb2\" >");
			if (source != base.ContentType)
			{
				writer.Write("<a href=\"");
				SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(source.Scope, false), (TextWriter)writer);
				if (!source.Scope.EndsWith("/"))
				{
					writer.Write("/");
				}
				writer.Write(SPUtility.ContextLayoutsFolder + "/ManageContentType.aspx?ctype=");
				writer.Write(((object)source.Id/*cast due to .constrained prefix*/).ToString());
				writer.Write("\">");
				SPHttpUtility.HtmlEncode(source.Name, (TextWriter)writer);
				writer.Write("</a>");
			}
			writer.Write("</td></tr>");
		}
	}
}
