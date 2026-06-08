using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ContextFilterWebPart : SPSlicerBaseWebPart
{
	private string valueSeparator;

	private FilterMultipleValueHandling multipleValueHandling;

	private bool sendEmptyWhenNoValues;

	[DefaultValue(FilterMultipleValueHandling.SendFirst)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public FilterMultipleValueHandling MultipleValueHandling
	{
		get
		{
			return multipleValueHandling;
		}
		set
		{
			multipleValueHandling = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool SendEmptyWhenNoValues
	{
		get
		{
			return sendEmptyWhenNoValues;
		}
		set
		{
			sendEmptyWhenNoValues = value;
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ValueSeparator
	{
		get
		{
			if (valueSeparator != null)
			{
				return valueSeparator;
			}
			return string.Empty;
		}
		set
		{
			valueSeparator = value;
		}
	}

	public override bool AllowAllValue => !SendEmptyWhenNoValues;

	public override bool AllowEmptyValue => SendEmptyWhenNoValues;

	public override bool AllowMultipleValues => MultipleValueHandling == FilterMultipleValueHandling.SendAll;

	[Browsable(false)]
	public override bool Hidden
	{
		get
		{
			if (base.WebPartManager != null)
			{
				return !((WebPartManager)(object)base.WebPartManager).DisplayMode.AllowPageDesign;
			}
			return ((WebPart)this).Hidden;
		}
		set
		{
			((WebPart)this).Hidden = value;
		}
	}

	protected abstract string DesignTimeHtml { get; }

	protected abstract string[] GetRawFilterValues();

	protected sealed override string[] GetFilterValues()
	{
		string[] rawFilterValues = GetRawFilterValues();
		if (rawFilterValues == null || rawFilterValues.Length == 0)
		{
			if (!SendEmptyWhenNoValues)
			{
				return null;
			}
			return new string[1];
		}
		if (rawFilterValues.Length == 1 || MultipleValueHandling == FilterMultipleValueHandling.SendAll)
		{
			return rawFilterValues;
		}
		if (MultipleValueHandling == FilterMultipleValueHandling.SendFirst)
		{
			return new string[1] { rawFilterValues[0] };
		}
		return new string[1] { string.Join(ValueSeparator, rawFilterValues) };
	}

	protected override void AddCustomEditorControls(ICustomEditorPart customEditorPart)
	{
		base.AddCustomEditorControls(customEditorPart);
		ControlCollection controlCollection = customEditorPart.EnsureGrouping(StringResourceManager.GetString(LocStringId.Filters_AdvancedFilterOptionsCategoryLabel));
		FilterPropertyEditorControl<ContextFilterWebPart> child = new FilterPropertyEditorControl<ContextFilterWebPart>(new BooleanPropertyEditor<ContextFilterWebPart>(LocStringId.Filters_SendEmptyWhenNoValuesLabel, "SendEmptyWhenNoValues", "CTX_sendEmpty"));
		controlCollection.Add(child);
		controlCollection.Add(new MultipleValueHandlingEditor());
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (FilterConfigured)
		{
			string text = WCUtil.Text(LocStringId.Filters_InvisibleAtRuntimeFormat, DesignTimeHtml);
			if (((WebPart)(object)this).Zone != null)
			{
				string modifyWebPartHtml = base.ModifyWebPartHtml;
				text = text + " " + modifyWebPartHtml;
			}
			base.MessagePanel.AddMessage(MessageKind.Informative, htmlEncode: false, WCUtil.Text(LocStringId.Filters_InvisibleAtRuntimeSummary), text);
		}
		base.OnPreRender(e);
	}
}
