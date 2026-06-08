using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ChangeFieldOrderPage : ContentTypePageBase
{
	protected Repeater FieldRepeater;

	protected HtmlInputHidden hidCtVersion;

	protected InputFormSection PushDownSection;

	protected RadioButton RadPushDownYes;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		base.OnLoad(e);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		TrackVersion();
		hidCtVersion.Value = base.ContentType.Version.ToString();
		ArrayList arrayList = new ArrayList();
		SPFieldLinkCollection fieldLinks = base.ContentType.FieldLinks;
		foreach (SPField item in (SPBaseCollection)base.ContentType.Fields)
		{
			SPField val = item;
			if (val.Reorderable && !fieldLinks[val.Id].Hidden)
			{
				arrayList.Add(val);
			}
		}
		FieldRepeater.DataSource = arrayList;
		FieldRepeater.DataBind();
	}

	protected void Update(object o, EventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (!base.HasSameVersion)
		{
			ContentTypePageUtil.RedirectOnSaveConflict();
		}
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		bool flag = false;
		string[] array = new string[FieldRepeater.Items.Count];
		foreach (RepeaterItem item in FieldRepeater.Items)
		{
			string value = ((HtmlInputHidden)item.FindControl("FieldInternalName")).Value;
			int order = ((ItemReorderer)item.FindControl("Position")).Order;
			array[order - 1] = value;
			if (order - 1 != item.ItemIndex)
			{
				flag = true;
			}
		}
		if (flag)
		{
			if (hidCtVersion.Value != base.ContentType.Version.ToString())
			{
				throw new SPException(SPResource.GetString("UpdatedConcurrencyException", new object[0]));
			}
			base.ContentType.FieldLinks.Reorder(array);
			base.ContentType.Update(RadPushDownYes.Checked && base.ContentType.List == null);
		}
		SPUtility.Redirect("ManageContentType.aspx?" + base.UrlFragment, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
