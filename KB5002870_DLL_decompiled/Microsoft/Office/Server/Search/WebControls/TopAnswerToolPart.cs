using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class TopAnswerToolPart : SearchResultsBaseToolPart
{
	private TopFederatedResultsWebPart _SelectedWebpart;

	protected string _LocationSectionId;

	protected HtmlGenericControl _LocationSection;

	protected PrioritizedLocationPicker _LocationPicker;

	private string _InvalidTopAnswerWebpartError = StringResourceManager.GetString(LocStringId.TopAnswerToolPart_InvalidWebpart_Error);

	private string _LocationSectionLabel = StringResourceManager.GetString(LocStringId.SummaryResultsToolPart_LocationSection_Label);

	private string _LocationPickerLabel = StringResourceManager.GetString(LocStringId.SummaryResultsToolPart_Location_Label);

	private string _ToolPartTitle = StringResourceManager.GetString(LocStringId.TopAnswerToolPart_Title_Label);

	protected override string ToolPartTitle => _ToolPartTitle;

	protected override string ToolPartQualifier => "TopAnswerResults";

	protected override void OnInit(EventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		_SelectedWebpart = ((ToolPart)this).ParentToolPane.SelectedWebPart as TopFederatedResultsWebPart;
		if (_SelectedWebpart == null)
		{
			throw new WebPartPageUserException(_InvalidTopAnswerWebpartError);
		}
		base.OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		ApplyStateField(_LocationSection, _LocationSectionId, isExpandedByDefault: true);
		base.OnPreRender(e);
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public override void ApplyChanges()
	{
		ApplyLocationSectionChanges();
		base.ApplyChanges();
	}

	protected override void CreateChildControls()
	{
		CreateLocationSection();
		PopulateLocationSection();
		base.CreateChildControls();
	}

	protected virtual void CreateLocationSection()
	{
		Table table = SearchResultsBaseToolPart.CreateSectionTable();
		AddLocationSectionControls(table);
		_LocationSectionId = ToolPartQualifier + "_LocationSection";
		_LocationSection = SearchResultsBaseToolPart.CreateToolPartToggleSwitch((Control)(object)this, string.Format(_ExpandToggleSwitchTooltip, _LocationSectionLabel), string.Format(_CollapseToggleSwitchTooltip, _LocationSectionLabel), _LocationSectionLabel, _LocationSectionId, null);
		_LocationSection.Controls.Add(table);
	}

	protected virtual void AddLocationSectionControls(Table SectionTable)
	{
		_LocationPicker = new PrioritizedLocationPicker();
		AddToolPaneControl(SectionTable, _LocationPickerLabel, _LocationPicker, ShowDottedLine: false);
	}

	protected virtual void PopulateLocationSection()
	{
		if (_LocationPicker == null)
		{
			ULS.SendTraceTag(1684944494u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "_LocationPicker is null. Not populating the location section.");
		}
		else
		{
			_LocationPicker.LocationPriorityList = _SelectedWebpart.LocationPriorityList;
		}
	}

	protected virtual void ApplyLocationSectionChanges()
	{
		if (_LocationPicker != null)
		{
			_SelectedWebpart.LocationPriorityList = _LocationPicker.LocationPriorityList;
		}
	}
}
