using System;
using System.Collections;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DocTransAdminPage : GlobalAdminPageBase
{
	protected Label LblNoConverters;

	protected RadioButton DocTransOn;

	protected RadioButton DocTransOff;

	protected DocumentConversionsLoadBalancerPicker DDLoadBalancer;

	protected LinksTable DocTransLinks;

	protected WebApplicationSelector Selector;

	protected SchedulePicker DocTransSchedulePicker;

	protected Button BtnApply;

	protected Button BtnSubmit;

	protected InputFormCustomValidator DDLBVal;

	protected override void OnLoad(EventArgs args)
	{
		base.OnLoad(args);
		SetControlsEnabled((SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null);
		AddHyperlinks();
	}

	private void SetControlsEnabled(bool fEnabled)
	{
		((WebControl)(object)DDLoadBalancer).Enabled = fEnabled;
		DocTransOn.Enabled = fEnabled;
		DocTransOff.Enabled = fEnabled;
		DocTransSchedulePicker.Enabled = fEnabled;
		BtnApply.Enabled = fEnabled;
		BtnSubmit.Enabled = fEnabled;
	}

	private void AddHyperlinks()
	{
		if (!((SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null))
		{
			return;
		}
		DocTransLinks.Links.Controls.Clear();
		ArrayList arrayList = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.DocumentConverters.SortedList(false);
		LblNoConverters.Visible = arrayList.Count == 0;
		foreach (object item in arrayList)
		{
			SPDocumentConverter val = (SPDocumentConverter)((item is SPDocumentConverter) ? item : null);
			val.LanguageCulture = base.Web.LanguageCulture;
			HyperLink hyperLink = new HyperLink();
			hyperLink.NavigateUrl = SPHttpUtility.NoEncode(Selector.AppendWebApplicationIdToUrl("/_admin/DocTranCustomizeAdmin.aspx?TID=" + SPHttpUtility.UrlKeyValueEncode(val.ConverterId.ToString())));
			hyperLink.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CustomizeDocTransformerLink", new object[3]
			{
				((SPPersistedObject)val).DisplayName,
				val.ConvertFrom,
				val.ConvertTo
			}));
			DocTransLinks.Links.Controls.Add(hyperLink);
		}
	}

	protected void OnContextChange(object sender, EventArgs e)
	{
		if ((SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null)
		{
			SetControlsEnabled(fEnabled: true);
			if (((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.DocumentConversionsEnabled)
			{
				DocTransOn.Checked = true;
			}
			else
			{
				DocTransOff.Checked = true;
			}
			DDLoadBalancer.SelectCurrentLoadBalancer(((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.DocumentConversionsLoadBalancerServerId);
			DocTransSchedulePicker.Schedule = SPSchedule.FromString(((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.DocumentConversionsSchedule);
			AddHyperlinks();
		}
	}

	protected void BtnApply_Click(object sender, EventArgs args)
	{
		FApplyNewState();
	}

	protected void BtnSubmit_Click(object sender, EventArgs args)
	{
		if (FApplyNewState())
		{
			RedirectOnOK();
		}
	}

	private bool FApplyNewState()
	{
		if (!base.IsValid)
		{
			return false;
		}
		((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.DocumentConversionsSchedule = ((object)DocTransSchedulePicker.Schedule).ToString();
		Guid documentConversionsLoadBalancerServerId = new Guid(((ListControl)(object)DDLoadBalancer).SelectedItem.Value);
		((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.DocumentConversionsLoadBalancerServerId = documentConversionsLoadBalancerServerId;
		((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.DocumentConversionsEnabled = DocTransOn.Checked;
		((SPPersistedObject)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem).Update();
		return true;
	}

	protected void DDLB_Validate(object sender, ServerValidateEventArgs e)
	{
		string value = ((ListControl)(object)DDLoadBalancer).SelectedItem.Value;
		e.IsValid = false;
		try
		{
			Guid guid = new Guid(value);
			if (DocTransOn.Checked && guid == Guid.Empty)
			{
				((BaseValidator)(object)DDLBVal).ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("DocTransformerConversionServerMissing", new object[0]));
				return;
			}
		}
		catch
		{
			((BaseValidator)(object)DDLBVal).ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("DocTransformerInvalidConversionServer", new object[0]));
			return;
		}
		e.IsValid = true;
	}
}
