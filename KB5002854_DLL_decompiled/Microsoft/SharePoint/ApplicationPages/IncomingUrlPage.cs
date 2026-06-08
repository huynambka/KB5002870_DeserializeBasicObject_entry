using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public abstract class IncomingUrlPage : GlobalAdminPageBase
{
	protected TextBox txtAlternateUrl;

	protected DropDownList ddlZoneSelector;

	protected abstract SPAlternateUrlCollection Collection { get; }

	public override string PageToRedirectOnCancel => RedirectPage;

	protected static string RedirectPage => "/_admin/AlternateUrlCollections.aspx";

	protected string CollectionIdQueryParameter => SPHttpUtility.NoEncode("CollectionId") + "=" + SPHttpUtility.UrlKeyValueEncode(((SPPersistedObject)Collection).Id.ToString());

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!Page.IsPostBack && ddlZoneSelector != null)
		{
			SPUrlZone[] array = (SPUrlZone[])Enum.GetValues(typeof(SPUrlZone));
			for (int i = 0; i < array.Length; i++)
			{
				ListItem listItem = new ListItem(SPHttpUtility.NoEncode(SPAlternateUrl.GetZoneName(array[i])), SPHttpUtility.NoEncode((object)i));
				listItem.Selected = false;
				ddlZoneSelector.Items.Add(listItem);
			}
			ddlZoneSelector.Items[0].Selected = true;
		}
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "CurrentUrl");
		string text = txtAlternateUrl.Text;
		SPUrlZone? val = null;
		SPUrlZone val2 = (SPUrlZone)0;
		SPAlternateUrl val3 = null;
		if (ddlZoneSelector != null)
		{
			val2 = SPAlternateUrl.GetZoneFromName(ddlZoneSelector.SelectedItem.Text);
		}
		try
		{
			val3 = new SPAlternateUrl(text, val2);
		}
		catch (UriFormatException)
		{
			throw new SPException(SPResource.GetString("AlternateUrlInvalidFormat", new object[0]));
		}
		if (!string.IsNullOrEmpty(value))
		{
			SPAlternateUrl val4 = Collection[value];
			if (((object)val4).Equals((object)Collection.GetResponseUrl(val4.UrlZone)))
			{
				val = val4.UrlZone;
				if (val != (SPUrlZone?)val2)
				{
					throw new ArgumentException(SPResource.GetString("CannotModifyOutgoingZoneUrl", new object[2]
					{
						SPAlternateUrl.GetZoneName(val.Value),
						val4.IncomingUrl
					}));
				}
			}
			Collection.Delete(value, false, false);
		}
		if (val.HasValue)
		{
			Collection.SetResponseUrl(val3);
		}
		else
		{
			Collection.Add(val3, false, true);
		}
		((SPPersistedObject)Collection).Update();
		SPUtility.Redirect("/_admin/AlternateUrlCollections.aspx", (SPRedirectFlags)1, Context, CollectionIdQueryParameter);
	}
}
