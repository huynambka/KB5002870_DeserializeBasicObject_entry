using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class EditIncomingUrlPage : IncomingUrlPage
{
	protected Button btnDelete;

	protected SPAlternateUrlCollection m_Collection;

	protected override string[] RequiredPageParameters => new string[2] { "CurrentUrl", "CurrentZone" };

	protected override string PageToRedirectOnMissingPageParameter => "/_admin/AlternateUrlCollections.aspx";

	protected override SPAlternateUrlCollection Collection
	{
		get
		{
			if ((SPPersistedObject)(object)m_Collection == (SPPersistedObject)null)
			{
				m_Collection = ((SPPersistedObjectCollection<SPAlternateUrlCollection>)(object)SPFarm.Local.AlternateUrlCollections)[SPRequestParameterUtility.GetValue<Guid?>(base.Request, "CollectionId").Value];
			}
			return m_Collection;
		}
	}

	public override string PageToRedirectOnCancel => IncomingUrlPage.RedirectPage + "?" + SPHttpUtility.NoEncode(base.CollectionIdQueryParameter);

	protected override void OnLoad(EventArgs e)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Invalid comparison between I4 and Unknown
		base.OnLoad(e);
		if (Page.IsPostBack)
		{
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "CurrentUrl");
		Uri uri = new Uri(value);
		txtAlternateUrl.Text = SPHttpUtility.NoEncode((object)uri);
		SPUrlZone value2 = SPRequestParameterUtility.GetValue<SPUrlZone>(base.Request, "CurrentZone");
		foreach (ListItem item in ddlZoneSelector.Items)
		{
			if (int.Parse(item.Value) == (int)value2)
			{
				item.Selected = true;
			}
			else
			{
				item.Selected = false;
			}
		}
		bool flag = SPRequestParameterUtility.TryGetValue<bool>(base.Request, "IsDefaultOutboundUrl");
		btnDelete.Enabled = !flag;
	}

	protected void BtnDelete_Click(object sender, EventArgs e)
	{
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "CurrentUrl");
		if (!string.IsNullOrEmpty(value))
		{
			Collection.Delete(value, true, false);
		}
		SPUtility.Redirect(IncomingUrlPage.RedirectPage, (SPRedirectFlags)1, Context, base.CollectionIdQueryParameter);
	}
}
