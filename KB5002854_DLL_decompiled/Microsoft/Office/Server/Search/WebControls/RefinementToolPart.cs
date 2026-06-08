using System;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

public class RefinementToolPart : DisplayToolPart
{
	protected Label _QueryGroupTargetMessage;

	private QueryGroupDropDown _QueryGroupDropDown;

	private DisplayTemplateDropDown _DisplayTemplateDropDown;

	private HiddenField _ConfigurationTextBox;

	protected Label _RefinerConfigMessage;

	private Button _LaunchConfigButton;

	private RadioButton _RadioUseManagedNav;

	private RadioButton _RadioConfigureInWebPart;

	private HyperLink _GoToManagedNavTermset;

	private RefinementScriptWebPart refinementWebPart;

	private JavaScriptSerializer scriptSerializer = new JavaScriptSerializer();

	public override string ToolPartQualifier => "RefinementToolPart";

	public RefinementToolPart()
	{
		((Part)(object)this).Title = WebPartPlatform.Current.GetLocResourceString(LocStringId.Refinement_Heading);
	}

	public override void ApplyChanges()
	{
		((Control)(object)this).EnsureChildControls();
		base.ApplyChanges();
		if (!IsDesignTime())
		{
			string queryGroupName = refinementWebPart.QueryGroupName;
			_QueryGroupTargetMessage.Visible = false;
			if (string.IsNullOrEmpty(_QueryGroupDropDown.SelectedValue))
			{
				ShowError(_QueryGroupDropDown, WebPartPlatform.Current.GetLocResourceString(LocStringId.Refinement_ErrorMessage_InvalidTarget));
			}
			refinementWebPart.QueryGroupName = _QueryGroupDropDown.SelectedValue;
			if (queryGroupName != refinementWebPart.QueryGroupName && base.AppManager != null)
			{
				if (base.AppManager.QueryGroups.ContainsKey(queryGroupName))
				{
					base.AppManager.QueryGroups[queryGroupName].Displays.Remove(refinementWebPart);
				}
				base.AppManager.RegisterScriptWebPart(refinementWebPart);
			}
		}
		else
		{
			refinementWebPart.QueryGroupName = QueryGroup.DefaultName;
		}
		refinementWebPart.RenderTemplateId = _DisplayTemplateDropDown.SelectedValue;
		string text = string.Empty;
		try
		{
			refinementWebPart.SelectedRefinementControlsJson = _ConfigurationTextBox.Value;
			_ConfigurationTextBox.Value = refinementWebPart.SelectedRefinementControlsJson;
		}
		catch (InvalidOperationException ex)
		{
			text = ex.ToString();
		}
		catch (ArgumentException ex2)
		{
			text = ex2.ToString();
		}
		refinementWebPart.UseManagedNavigationRefiners = _RadioUseManagedNav != null && _RadioUseManagedNav.Checked;
		if (!string.IsNullOrEmpty(text))
		{
			AddRefinementConfigErrorMessage(WebPartPlatform.Current.GetLocResourceString(LocStringId.Refinement_ErrorMessage_InvalidRefinementConfig), text);
		}
		else
		{
			AddRefinementConfigErrorMessage(string.Empty, string.Empty);
		}
		SetWebPartAlternateErrorMessage(refinementWebPart);
	}

	protected override void CreateChildControls()
	{
		refinementWebPart = (RefinementScriptWebPart)(object)((ToolPart)this).ParentToolPane.SelectedWebPart;
		base.CreateChildControls();
		bool flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SearchPublicSitesFeatures);
		CreateRefinementControls(flag);
		PopulateRefinementData(flag);
	}

	protected override void OnLoad(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "Search.RefinementConfiguration.js", false);
		base.OnLoad(e);
	}

	private void CreateRefinementControls(bool facNavAvailable)
	{
		HtmlContainerControl htmlContainerControl = new HtmlGenericControl("div");
		htmlContainerControl.Attributes.Add("class", "ms-alignRight");
		HyperLink hyperLink = new HyperLink();
		hyperLink.NavigateUrl = "javascript:HelpWindowKey(\"WSSEndUser_ConfigureRefinementWP\")";
		hyperLink.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_Help_Text));
		htmlContainerControl.Controls.Add(hyperLink);
		((Control)(object)this).Controls.Add(htmlContainerControl);
		_QueryGroupDropDown = new QueryGroupDropDown();
		_QueryGroupDropDown.ID = ToolPartQualifier + "QueryGroupDropDown";
		Panel panel = ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.Refinement_RefinementTargetLabel), WebPartPlatform.Current.GetLocResourceString(LocStringId.Refinement_RefinementTargetLabel_Tooltip), _QueryGroupDropDown);
		panel.Attributes.Add("class", "ms-hideinsnippetgallery");
		((Control)(object)this).Controls.Add(panel);
		_QueryGroupTargetMessage = new Label();
		_QueryGroupTargetMessage.Text = string.Empty;
		_QueryGroupTargetMessage.ToolTip = string.Empty;
		_QueryGroupTargetMessage.Visible = false;
		panel.Controls.Add(_QueryGroupTargetMessage);
		_RefinerConfigMessage = new Label();
		_RefinerConfigMessage.Text = string.Empty;
		_RefinerConfigMessage.ToolTip = string.Empty;
		Panel panel2 = ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.Refinement_RefinersConfigLabel), WebPartPlatform.Current.GetLocResourceString(LocStringId.Refinement_RefinersConfigLabel_Tooltip), _RefinerConfigMessage, !facNavAvailable);
		((Control)(object)this).Controls.Add(panel2);
		if (facNavAvailable)
		{
			_RadioUseManagedNav = new RadioButton();
			_RadioUseManagedNav.GroupName = "RefinersConfigSource";
			string locResourceString = WebPartPlatform.Current.GetLocResourceString(LocStringId.Refinement_RefinersConfigRadioButton_UseManagedNav);
			_RadioUseManagedNav.Text = SPHttpUtility.HtmlEncode(locResourceString);
			panel2.Controls.Add(_RadioUseManagedNav);
			string text = string.Format(CultureInfo.InvariantCulture, "?TermStoreID={0}&TermSetID={1}", new object[2]
			{
				RefinementToolPartUtilities.GetTermStoreId(),
				RefinementToolPartUtilities.GetTermSetId()
			});
			string navigateUrl = "/_layouts/15/termstoremanager.aspx";
			if (SPContext.Current != null)
			{
				SPWeb web = SPContext.Current.Web;
				if (web != null && string.CompareOrdinal("/", web.ServerRelativeUrl) != 0)
				{
					navigateUrl = web.ServerRelativeUrl + "/_layouts/15/termstoremanager.aspx" + text;
				}
			}
			_GoToManagedNavTermset = new HyperLink();
			_GoToManagedNavTermset.ID = ToolPartQualifier + "_GoToManagedNavTermset";
			_GoToManagedNavTermset.NavigateUrl = navigateUrl;
			_GoToManagedNavTermset.Target = "_blank";
			_GoToManagedNavTermset.Text = SPHttpUtility.NoEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.Refinement_RefinersConfigRadioButton_GoToManagedNavLinkText));
			panel2.Controls.Add(new LiteralControl("<br/>"));
			panel2.Controls.Add(_GoToManagedNavTermset);
			_RadioConfigureInWebPart = new RadioButton();
			_RadioConfigureInWebPart.GroupName = "RefinersConfigSource";
			locResourceString = WebPartPlatform.Current.GetLocResourceString(LocStringId.Refinement_RefinersConfigRadioButton_ChooseInWebPart);
			_RadioConfigureInWebPart.Text = SPHttpUtility.HtmlEncode(locResourceString);
			panel2.Controls.Add(new LiteralControl("<br/>"));
			panel2.Controls.Add(new LiteralControl("<br/>"));
			panel2.Controls.Add(_RadioConfigureInWebPart);
		}
		_LaunchConfigButton = new Button();
		_LaunchConfigButton.ID = ToolPartQualifier + "_LaunchRefinerConfigButton";
		_LaunchConfigButton.Text = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.Refinement_LaunchConfig_ButtonText));
		_LaunchConfigButton.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.Refinement_LaunchConfig_Tooltip);
		((Control)(object)this).Controls.Add(_LaunchConfigButton);
		((Control)(object)this).Controls.Add(new LiteralControl("<br/>"));
		_ConfigurationTextBox = new HiddenField();
		_ConfigurationTextBox.Value = "";
		((Control)(object)this).Controls.Add(_ConfigurationTextBox);
		string text2 = null;
		if (base.AppManager.QueryGroups.ContainsKey(refinementWebPart.QueryGroupName))
		{
			QueryGroup queryGroup = base.AppManager.QueryGroups[refinementWebPart.QueryGroupName];
			DataProviderScriptWebPart dataProvider = queryGroup.DataProvider;
			if (dataProvider != null)
			{
				ContextDataProviderState contextDataProviderState = new ContextDataProviderState();
				contextDataProviderState.ClientType = dataProvider.ClientType;
				contextDataProviderState.CollapseSpecification = dataProvider.CollapseSpecification;
				contextDataProviderState.EnableQueryRules = dataProvider.EnableQueryRules;
				contextDataProviderState.Properties = dataProvider.Properties;
				contextDataProviderState.QueryTemplate = dataProvider.QueryTemplate;
				contextDataProviderState.RankModelId = dataProvider.FallbackRankingModelID;
				contextDataProviderState.RankRules = dataProvider.RankRules;
				contextDataProviderState.Sorts = dataProvider.FallbackSort;
				contextDataProviderState.SourceId = dataProvider.SourceID;
				contextDataProviderState.SelectedProperties = dataProvider.SelectedProperties;
				contextDataProviderState.HitHighlightedProperties = dataProvider.HitHighlightedProperties;
				contextDataProviderState.BypassResultTypes = dataProvider.BypassResultTypes;
				contextDataProviderState.EnableInterleaving = dataProvider.EnableInterleaving;
				contextDataProviderState.TrimDuplicates = dataProvider.TrimDuplicates;
				contextDataProviderState.AvailableSorts = dataProvider.AvailableSorts;
				contextDataProviderState.FallbackSort = dataProvider.FallbackSort;
				ContextDataProviderState obj = contextDataProviderState;
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				try
				{
					text2 = javaScriptSerializer.Serialize(obj);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(2146563u, ULSCat.msoulscat_SEARCH_Admin, ex);
				}
			}
		}
		_LaunchConfigButton.OnClientClick = $"Search.Configuration.Refinement.launchConfigDialog('{SPHttpUtility.EcmaScriptStringLiteralEncode(refinementWebPart.QueryGroupName)}','{SPHttpUtility.EcmaScriptStringLiteralEncode(((Part)(object)refinementWebPart).Title)}','{SPHttpUtility.EcmaScriptStringLiteralEncode(_ConfigurationTextBox.ClientID)}', '{SPHttpUtility.EcmaScriptStringLiteralEncode(text2)}'); return false;";
		if (facNavAvailable)
		{
			_RadioUseManagedNav.Attributes.Add("onclick", "$get('" + _GoToManagedNavTermset.ClientID + "').disabled = !this.checked; $get('" + _LaunchConfigButton.ClientID + "').disabled = this.checked;");
			_RadioConfigureInWebPart.Attributes.Add("onclick", "$get('" + _LaunchConfigButton.ClientID + "').disabled = !this.checked;$get('" + _GoToManagedNavTermset.ClientID + "').disabled = this.checked;");
		}
		_DisplayTemplateDropDown = new DisplayTemplateDropDown("Refinement", "Control");
		_DisplayTemplateDropDown.ID = ToolPartQualifier + "DisplayTemplateDropDown";
		_DisplayTemplateDropDown.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.Refinement_DisplayTemplate_Tooltip);
		CreateDisplayStyleDropDown();
		((Control)(object)this).Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_DisplayTemplate), WebPartPlatform.Current.GetLocResourceString(LocStringId.Refinement_DisplayTemplate_Tooltip), _DisplayTemplateDropDown));
		CreateToolpaneAlternateErrorSection(((Control)(object)this).Controls);
	}

	private void CreateDisplayStyleDropDown()
	{
		string text = string.Empty;
		if (refinementWebPart != null && !string.IsNullOrEmpty(refinementWebPart.RenderTemplateId))
		{
			text = refinementWebPart.RenderTemplateId;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "Control_Refinement";
		}
		_DisplayTemplateDropDown.FillTemplateDropDown(text);
		if (_DisplayTemplateDropDown.Items.Count == 0)
		{
			_DisplayTemplateDropDown.Items.Insert(0, new ListItem(WebPartPlatform.Current.GetLocResourceString(LocStringId.Refinement_DisplayTemplate_Default), "Control_Refinement"));
			_DisplayTemplateDropDown.SelectedValue = "Control_Refinement";
		}
	}

	private void PopulateRefinementData(bool showRadioButtons)
	{
		if (!IsDesignTime())
		{
			_QueryGroupTargetMessage.Visible = false;
			if (!_QueryGroupDropDown.FillPageQueryGroups(refinementWebPart.QueryGroupName))
			{
				_QueryGroupTargetMessage.Text = SPHttpUtility.NoEncode("<span class=\"ms-ToolPaneError ms-ToolPaneBorder\">" + WebPartPlatform.Current.GetLocResourceString(LocStringId.Refinement_ErrorMessage_InvalidTarget) + "</span>");
				_QueryGroupTargetMessage.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.Refinement_ErrorMessage_InvalidTarget);
				_QueryGroupTargetMessage.Visible = true;
			}
		}
		if (!string.IsNullOrEmpty(refinementWebPart.RenderTemplateId) && _DisplayTemplateDropDown.Items.FindByValue(refinementWebPart.RenderTemplateId) != null)
		{
			_DisplayTemplateDropDown.SelectedValue = refinementWebPart.RenderTemplateId;
		}
		string text = string.Empty;
		try
		{
			_ConfigurationTextBox.Value = refinementWebPart.SelectedRefinementControlsJson;
		}
		catch (InvalidOperationException ex)
		{
			text = ex.ToString();
		}
		catch (ArgumentException ex2)
		{
			text = ex2.ToString();
		}
		if (!string.IsNullOrEmpty(text))
		{
			AddRefinementConfigErrorMessage(WebPartPlatform.Current.GetLocResourceString(LocStringId.Refinement_ErrorMessage_InvalidRefinementConfig), text);
		}
		else
		{
			AddRefinementConfigErrorMessage(string.Empty, string.Empty);
		}
		if (!showRadioButtons)
		{
			return;
		}
		if (refinementWebPart.HasChosenRefinerConfigSource)
		{
			if (refinementWebPart.UseManagedNavigationRefiners)
			{
				_RadioUseManagedNav.Checked = true;
				_RadioConfigureInWebPart.Checked = false;
				_LaunchConfigButton.Attributes.Add("disabled", "disabled");
			}
			else
			{
				_RadioConfigureInWebPart.Checked = true;
				_LaunchConfigButton.Enabled = true;
				_RadioUseManagedNav.Checked = false;
				_GoToManagedNavTermset.Attributes.Add("disabled", "disabled");
			}
		}
		else
		{
			_RadioUseManagedNav.Checked = false;
			_GoToManagedNavTermset.Attributes.Add("disabled", "disabled");
			_RadioConfigureInWebPart.Checked = true;
			_LaunchConfigButton.Enabled = true;
			if (!RefinementToolPartUtilities.IsManagedNavigationEnabledOnSPWeb())
			{
				_RadioUseManagedNav.Attributes.Add("disabled", "disabled");
			}
		}
		LoadWebPartAlternateErrorMessage(refinementWebPart);
	}

	private void AddRefinementConfigErrorMessage(string message, string debugMessage)
	{
		if (!string.IsNullOrEmpty(message))
		{
			_RefinerConfigMessage.Text = SPHttpUtility.NoEncode("<span class=\"ms-ToolPaneError ms-ToolPaneBorder\">" + message + "</span><br/>");
			return;
		}
		_RefinerConfigMessage.Text = string.Empty;
		_RefinerConfigMessage.ToolTip = string.Empty;
	}
}
