using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AMSIConfigPage : DialogAdminPageBase
{
	public enum EventAction
	{
		AddEndpoint,
		RemoveEndpoint,
		EditEndpoint,
		ChangeMode
	}

	protected EncodedLiteral body_first_warning;

	protected InputFormSection amsiconfig_bodyscanswitch_section;

	protected InputFormSection amsiconfig_bodyscanswitch_endpoint_section;

	protected RadioButton amsiconfig_bodyscan_mode_full;

	protected RadioButton amsiconfig_bodyscan_mode_balanced;

	protected RadioButton amsiconfig_bodyscan_mode_off;

	protected RadioButton amsiconfig_featureswitch_enable;

	protected RadioButton amsiconfig_featureswitch_disable;

	protected DropDownList DdlEndpoints;

	protected Button BtnSubmit;

	protected Button BtnCancel;

	protected WebApplicationSelector Selector;

	protected Guid AMSIFeatID = Guid.Parse("4CF046F3-38C7-495F-A7DA-A1292D32E8E9");

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ULS.SendTraceTag(506794973u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "AMSIConfigPage_Run_OnLoad");
		_ = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		if (!Page.IsPostBack)
		{
			return;
		}
		string text = base.Request["__EVENTTARGET"];
		string text2 = base.Request["__EVENTARGUMENT"];
		if (Enum.TryParse<EventAction>(text, ignoreCase: true, out var result))
		{
			switch (result)
			{
			case EventAction.AddEndpoint:
				if (ValidateEndpoint(text2))
				{
					DdlEndpoints.Items.Add(new ListItem(HtmlDecodeEncode(text2)));
				}
				break;
			case EventAction.RemoveEndpoint:
				if (ValidateEndpoint(text2))
				{
					ListItem listItem2 = DdlEndpoints.Items.FindByText(text2);
					if (listItem2 != null)
					{
						DdlEndpoints.Items.Remove(listItem2);
					}
				}
				break;
			case EventAction.EditEndpoint:
				if (ValidateEndpoint(text2))
				{
					string text3 = DdlEndpoints.SelectedItem.Text;
					ListItem listItem = DdlEndpoints.Items.FindByText(text3);
					if (listItem != null)
					{
						listItem.Text = HtmlDecodeEncode(text2);
						listItem.Value = HtmlDecodeEncode(text2);
					}
				}
				break;
			case EventAction.ChangeMode:
			{
				int num = 0;
				num = ((text2 == "Full") ? 2 : ((text2 == "Balanced") ? 1 : 0));
				ReloadEndpointsBasedOnMode(num);
				break;
			}
			default:
				ULS.SendTraceTag(506589904u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "Unhandled event target: {0}", new object[1] { text });
				break;
			}
		}
		else
		{
			ULS.SendTraceTag(506589903u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "Invalid event target: {0}", new object[1] { text });
		}
	}

	protected void ReloadEndpointsBasedOnMode(int mode)
	{
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)currentItem)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			switch (mode)
			{
			case 2:
				dictionary = currentItem.AMSIExcludedEndpoints;
				DdlEndpoints.Enabled = true;
				DdlEndpoints.Visible = true;
				((Control)(object)amsiconfig_bodyscanswitch_endpoint_section).Visible = true;
				amsiconfig_bodyscanswitch_endpoint_section.Title = AdminUtil.GetResource("amsiconfig_bodyscan_endpoint_title_excluded");
				amsiconfig_bodyscanswitch_endpoint_section.Description = AdminUtil.GetResource("amsiconfig_bodyscan_endpoint_desc_excluded");
				break;
			case 1:
				dictionary = currentItem.AMSITargetedEndpoints;
				DdlEndpoints.Enabled = true;
				DdlEndpoints.Visible = true;
				((Control)(object)amsiconfig_bodyscanswitch_endpoint_section).Visible = true;
				amsiconfig_bodyscanswitch_endpoint_section.Title = AdminUtil.GetResource("amsiconfig_bodyscan_endpoint_title_targeted");
				amsiconfig_bodyscanswitch_endpoint_section.Description = AdminUtil.GetResource("amsiconfig_bodyscan_endpoint_desc_targeted");
				break;
			default:
				DdlEndpoints.Enabled = false;
				DdlEndpoints.Visible = false;
				((Control)(object)amsiconfig_bodyscanswitch_endpoint_section).Visible = false;
				break;
			}
			DdlEndpoints.Items.Clear();
			{
				foreach (KeyValuePair<string, int> item in dictionary)
				{
					ListItem listItem = new ListItem(HtmlDecodeEncode(item.Key));
					listItem.Selected = false;
					DdlEndpoints.Items.Add(listItem);
				}
				return;
			}
		}
		DdlEndpoints.Enabled = false;
		DdlEndpoints.Visible = false;
		((Control)(object)amsiconfig_bodyscanswitch_endpoint_section).Visible = false;
	}

	protected void OnContextChange(object sender, EventArgs e)
	{
		ULS.SendTraceTag(506794972u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "AMSIConfigPage_Run_OnContextChange");
		bool flag = (SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null;
		((Control)(object)body_first_warning).Visible = false;
		BtnSubmit.Enabled = flag;
		amsiconfig_featureswitch_enable.Enabled = flag;
		amsiconfig_featureswitch_disable.Enabled = flag;
		DdlEndpoints.Enabled = flag;
		amsiconfig_bodyscan_mode_full.Enabled = flag;
		amsiconfig_bodyscan_mode_balanced.Enabled = flag;
		amsiconfig_bodyscan_mode_off.Enabled = flag;
		if (flag)
		{
			InitUIFromProperties();
		}
	}

	protected void InitUIFromProperties()
	{
		ULS.SendTraceTag(506794971u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "AMSIConfigPage_Run_InitUIFromProperties");
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)currentItem)
		{
			bool flag = currentItem.Features[AMSIFeatID] != null;
			amsiconfig_featureswitch_enable.Checked = flag;
			amsiconfig_featureswitch_disable.Checked = !flag;
			int aMSIBodyScanMode = currentItem.AMSIBodyScanMode;
			switch (aMSIBodyScanMode)
			{
			case 2:
				amsiconfig_bodyscan_mode_full.Checked = true;
				break;
			case 1:
				amsiconfig_bodyscan_mode_balanced.Checked = true;
				break;
			default:
				amsiconfig_bodyscan_mode_off.Checked = true;
				break;
			}
			ReloadEndpointsBasedOnMode(aMSIBodyScanMode);
		}
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)currentItem)
		{
			if (amsiconfig_featureswitch_enable.Checked && currentItem.Features[AMSIFeatID] == null)
			{
				currentItem.Features.Add(AMSIFeatID);
			}
			else if (amsiconfig_featureswitch_disable.Checked && currentItem.Features[AMSIFeatID] != null)
			{
				currentItem.Features.Remove(AMSIFeatID);
			}
			if (amsiconfig_bodyscan_mode_full.Checked)
			{
				currentItem.AMSIBodyScanMode = 2;
			}
			else if (amsiconfig_bodyscan_mode_balanced.Checked)
			{
				currentItem.AMSIBodyScanMode = 1;
			}
			else
			{
				currentItem.AMSIBodyScanMode = 0;
			}
			Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			foreach (ListItem item in DdlEndpoints.Items)
			{
				dictionary.Add(HttpUtility.HtmlDecode(item.Text), 1);
			}
			if (amsiconfig_bodyscan_mode_full.Checked)
			{
				currentItem.AMSIExcludedEndpoints = dictionary;
			}
			else if (amsiconfig_bodyscan_mode_balanced.Checked)
			{
				currentItem.AMSITargetedEndpoints = dictionary;
			}
			string text = dictionary.Stringify();
			ULS.SendTraceTag(506794970u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "AMSIConfigPage_Run_DictionaryAsString: {0}", new object[1] { text });
			((SPPersistedObject)currentItem).Update();
		}
		EndOperation(0);
	}

	private string HtmlDecodeEncode(string input)
	{
		return HttpUtility.HtmlEncode(HttpUtility.HtmlDecode(input));
	}

	private bool ValidateEndpoint(string endpoint)
	{
		if (string.IsNullOrWhiteSpace(endpoint))
		{
			return false;
		}
		if (endpoint.Length > 255)
		{
			return false;
		}
		string pattern = "^[A-Za-z0-9\\-._~:/?#\\[\\]@!$&'()*+,;=%]+$";
		if (!Regex.IsMatch(endpoint, pattern))
		{
			return false;
		}
		return true;
	}
}
