using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.Office.Server.Discovery.WebControls;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class SourceGroupPage : LayoutsPageBase
{
	private const string SearchBoxInputIdExtension = "_sbox";

	protected PlaceHolder ListFormWebPartPlaceHolder;

	protected Button btnSave;

	protected Button btnCancel;

	protected DiscoverySourcesWebControl statistics;

	protected DiscoveryProperties discoveryProperties;

	protected TextBox nameTextBox;

	protected DataProviderScriptWebPart SPDataProvider;

	protected DataProviderScriptWebPart EXDataProvider;

	protected RadioButton preservationEnabled;

	protected RadioButton preservationDisabled;

	protected Literal HeaderTitleLiteral;

	protected Literal PageTitleLiteral;

	private Case currentCase;

	protected SourceGroup currentSourceGroup;

	protected virtual bool Preserved
	{
		get
		{
			return preservationEnabled.Checked;
		}
		set
		{
			if (value)
			{
				preservationEnabled.Checked = true;
			}
			else
			{
				preservationDisabled.Checked = true;
			}
		}
	}

	protected virtual int ItemHoldPeriod
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	protected virtual HoldPeriodType ItemHoldPeriodType
	{
		get
		{
			return HoldPeriodType.Day;
		}
		set
		{
		}
	}

	protected virtual HoldPeriodSourceColumn ItemHoldPeriodUseCreated
	{
		get
		{
			return HoldPeriodSourceColumn.Created;
		}
		set
		{
		}
	}

	protected SourceGroup SourceGroupFromRequest
	{
		get
		{
			currentSourceGroup = null;
			string text = ((Page)this).Request.QueryString["ID"];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result) && !currentCase.TryGetSourceGroupById(result, out currentSourceGroup))
			{
				currentSourceGroup = null;
			}
			return currentSourceGroup;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		if (SourceGroupFromRequest == null)
		{
			HeaderTitleLiteral.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoverySourceGroupPageTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		}
		else
		{
			HeaderTitleLiteral.Text = SPHttpUtility.HtmlEncode(SourceGroupFromRequest.Name);
		}
		PageTitleLiteral.Text = SPHttpUtility.HtmlEncode(HeaderTitleLiteral.Text);
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			nameTextBox.Focus();
		}
		btnSave.Click += btnSave_Click;
		btnCancel.Click += btnCancel_Click;
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		CloseFormOnReturn();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		SourceGroup sourceGroup = SourceGroupFromRequest;
		if (sourceGroup == null)
		{
			sourceGroup = currentCase.CreateSourceGroup();
		}
		sourceGroup.Query = discoveryProperties.Discovery_Search_Textarea.Text;
		if (discoveryProperties.Discovery_Start_Date.IsDateEmpty)
		{
			sourceGroup.DateStartFilter = DateTime.MinValue;
		}
		else
		{
			sourceGroup.DateStartFilter = discoveryProperties.Discovery_Start_Date.SelectedDate;
		}
		if (discoveryProperties.Discovery_End_Date.IsDateEmpty)
		{
			sourceGroup.DateEndFilter = DateTime.MinValue;
		}
		else
		{
			sourceGroup.DateEndFilter = discoveryProperties.Discovery_End_Date.SelectedDate;
		}
		sourceGroup.DomainFilter = discoveryProperties.Discovery_Domain_Textarea.Text;
		List<PickerEntity> list = new List<PickerEntity>();
		if (discoveryProperties.Discovery_People_Picker.IsValid && discoveryProperties.Discovery_People_Picker.ResolvedEntities.Count > 0)
		{
			for (int i = 0; i < discoveryProperties.Discovery_People_Picker.ResolvedEntities.Count; i++)
			{
				list.Add((PickerEntity)discoveryProperties.Discovery_People_Picker.ResolvedEntities[i]);
			}
		}
		sourceGroup.AuthorFilter = list;
		sourceGroup.Preserve = Preserved;
		sourceGroup.Name = nameTextBox.Text;
		sourceGroup.Items = statistics.TotalCount;
		sourceGroup.Size = statistics.TotalSize;
		sourceGroup.ItemHoldPeriod = ItemHoldPeriod;
		sourceGroup.ItemHoldPeriodType = ItemHoldPeriodType;
		sourceGroup.ItemHoldPeriodUseCreated = ItemHoldPeriodUseCreated;
		sourceGroup.ClearSources();
		foreach (int selectedSource in statistics.SelectedSources)
		{
			Source source = null;
			if (currentCase.TryGetSourceById(selectedSource, out source))
			{
				sourceGroup.AddSource(source);
				continue;
			}
			throw new DiscoveryException("Cannot fetch the info about selected sources");
		}
		sourceGroup.Update();
		CloseFormOnReturn();
	}

	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "EDiscovery.DiscoverySearchControls.js", false);
		string text = "EDiscoverySourceGroupControlIncludeOnce";
		SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), text, GetJavascriptBlock());
		if (SourceGroupFromRequest != null && !SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), text))
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text, GetJavascriptBlock());
		}
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	private static string GetJavascriptBlock()
	{
		return "function loadDiscovery()\r\n            {\r\n                EnsureScript('EDiscovery.SourcePickerControl.js', typeof(EDiscovery), null);\r\n            }\r\n            _spBodyOnLoadFunctionNames.push('loadDiscovery');";
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected O, but got Unknown
		//IL_01bd: Expected O, but got Unknown
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4096);
		currentCase = Case.Current;
		if (currentCase.CaseClosed)
		{
			DisablePreservation();
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (SourceGroupFromRequest != null)
			{
				statistics.ItemId = SourceGroupFromRequest.ItemId;
				nameTextBox.Text = SourceGroupFromRequest.Name;
				Preserved = SourceGroupFromRequest.Preserve;
				discoveryProperties.Discovery_Search_Textarea.Text = SourceGroupFromRequest.Query;
				if (SourceGroupFromRequest.DateStartFilter != DateTime.MinValue)
				{
					discoveryProperties.Discovery_Start_Date.SelectedDate = SourceGroupFromRequest.DateStartFilter;
				}
				if (SourceGroupFromRequest.DateEndFilter != DateTime.MinValue)
				{
					discoveryProperties.Discovery_End_Date.SelectedDate = SourceGroupFromRequest.DateEndFilter;
				}
				discoveryProperties.Discovery_Domain_Textarea.Text = SourceGroupFromRequest.DomainFilter;
				if (SourceGroupFromRequest.AuthorFilter != null)
				{
					ClientPeoplePicker discovery_People_Picker = discoveryProperties.Discovery_People_Picker;
					discovery_People_Picker.Validate();
					if (discovery_People_Picker.IsValid)
					{
						discovery_People_Picker.AllEntities.Clear();
						discovery_People_Picker.AddEntities(SourceGroupFromRequest.AuthorFilter);
					}
				}
			}
			else
			{
				Preserved = false;
			}
		}
		DiscoveryHelper.ConfigureSearchResultParts((ContentBySearchWebPart)DiscoveryHelper.FindControlRecursive(((Control)(object)this).Page.Controls, "SPResultList"), SPDataProvider, (ContentBySearchWebPart)DiscoveryHelper.FindControlRecursive(((Control)(object)this).Page.Controls, "ExResultList"), EXDataProvider);
	}

	private void CloseFormOnReturn()
	{
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "__closeCurrentDialog", "var closeCurrentDialog = function() \r\n                    { SP.UI.ModalDialog.commonModalDialogClose(1, null); } \r\n                    ExecuteOrDelayUntilScriptLoaded(closeCurrentDialog, 'sp.ui.dialog.js');");
		}
		else
		{
			SPUtility.Redirect(SPContext.Current.Web.Url, (SPRedirectFlags)17, ((Control)(object)this).Context);
		}
	}

	protected virtual void DisablePreservation()
	{
		preservationEnabled.Enabled = false;
		preservationDisabled.Enabled = false;
	}
}
