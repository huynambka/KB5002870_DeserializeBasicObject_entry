using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class EditOutboundUrlsPage : GlobalAdminPageBase
{
	protected AlternateUrlCollectionSelector Selector;

	protected Button btnSave;

	protected Button btnDeleteCollection;

	protected TextBox txtDefaultUrl;

	protected TextBox txtIntranetUrl;

	protected TextBox txtExtranetUrl;

	protected TextBox txtInternetUrl;

	protected TextBox txtCustomUrl;

	private TextBox[] TxtFields => new TextBox[5] { txtDefaultUrl, txtIntranetUrl, txtInternetUrl, txtCustomUrl, txtExtranetUrl };

	public override string PageToRedirectOnCancel => "/_admin/AlternateUrlCollections.aspx";

	private bool IsExternalCollection()
	{
		if ((SPPersistedObject)(object)((ContextSelector<SPAlternateUrlCollection>)(object)Selector).CurrentItem == (SPPersistedObject)null)
		{
			return false;
		}
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services)
		{
			SPWebService val = (SPWebService)(object)((item is SPWebService) ? item : null);
			if (!((SPPersistedObject)(object)val != (SPPersistedObject)null))
			{
				continue;
			}
			foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)val.WebApplications)
			{
				if (((SPPersistedObject)item2.AlternateUrls).Id == ((SPPersistedObject)((ContextSelector<SPAlternateUrlCollection>)(object)Selector).CurrentItem).Id)
				{
					return false;
				}
			}
		}
		return true;
	}

	protected void OnContextChange(object sender, EventArgs e)
	{
		btnDeleteCollection.Enabled = IsExternalCollection();
		if ((SPPersistedObject)(object)((ContextSelector<SPAlternateUrlCollection>)(object)Selector).CurrentItem != (SPPersistedObject)null)
		{
			SPAlternateUrlCollection currentItem = ((ContextSelector<SPAlternateUrlCollection>)(object)Selector).CurrentItem;
			foreach (int value in Enum.GetValues(typeof(SPUrlZone)))
			{
				SPAlternateUrl responseUrl = currentItem.GetResponseUrl((SPUrlZone)value, false);
				TxtFields[value].Text = ((responseUrl == null) ? string.Empty : SPHttpUtility.NoEncode(responseUrl.IncomingUrl));
			}
			btnSave.Enabled = true;
		}
		else
		{
			for (int i = 0; i < TxtFields.Length; i++)
			{
				TxtFields[i].Text = string.Empty;
			}
			btnSave.Enabled = false;
		}
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		SPAlternateUrlCollection currentItem = ((ContextSelector<SPAlternateUrlCollection>)(object)Selector).CurrentItem;
		try
		{
			foreach (int value in Enum.GetValues(typeof(SPUrlZone)))
			{
				SPUrlZone val = (SPUrlZone)value;
				string text = TxtFields[value].Text;
				SPAlternateUrl val2 = null;
				if (!string.IsNullOrEmpty(text))
				{
					val2 = new SPAlternateUrl(text, val);
					currentItem.SetResponseUrl(val2);
				}
				else
				{
					currentItem.UnsetResponseUrl(val);
				}
			}
		}
		catch (UriFormatException)
		{
			((SPPersistedObject)currentItem).Farm.AlternateUrlCollections.FlushCaches();
			throw;
		}
		((SPPersistedObject)currentItem).Update();
		SPUtility.Redirect(SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/AlternateUrlCollections.aspx", "CollectionId", ((ContextSelector<SPAlternateUrlCollection>)(object)Selector).CurrentId), (SPRedirectFlags)1, Context);
	}

	protected void BtnDeleteCollection_Click(object sender, EventArgs e)
	{
		SPAlternateUrlCollection currentItem = ((ContextSelector<SPAlternateUrlCollection>)(object)Selector).CurrentItem;
		((ContextSelector<SPAlternateUrlCollection>)(object)Selector).CurrentId = string.Empty;
		((SPPersistedObject)currentItem).Delete();
	}
}
