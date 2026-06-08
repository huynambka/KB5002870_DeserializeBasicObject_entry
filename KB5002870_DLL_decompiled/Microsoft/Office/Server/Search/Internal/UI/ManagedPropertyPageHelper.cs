using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal sealed class ManagedPropertyPageHelper
{
	public enum PageAction
	{
		Create,
		Edit,
		Promote
	}

	internal class ProvisionValues
	{
		public string Name { get; set; }

		public ManagedDataType Type { get; set; }

		public string Description { get; set; }

		public bool IsImplicit { get; set; }

		public string[] Aliases { get; set; }

		public string FullTextIndex { get; set; }

		public string WeightGroup { get; set; }

		public bool RespectPriority { get; set; }

		public bool Searchable { get; set; }

		public bool Sortable { get; set; }

		public SortableType SortableType { get; set; }

		public bool Retrievable { get; set; }

		public bool Queryable { get; set; }

		public bool SafeForAnonymous { get; set; }

		public bool ExpandSegments { get; set; }

		public bool LanguageNeutralWordBreaker { get; set; }

		public bool Refinable { get; set; }

		public bool TokenNormalization { get; set; }

		public bool CompleteMatching { get; set; }

		public bool HasMultipleValues { get; set; }

		public RefinerConfiguration RefinerConfiguration { get; set; }

		public IList<CrawledPropertyInfo> MappedProperties { get; set; }

		public bool CompanyExtraction { get; set; }

		public bool WordPartExactExtractionCustom { get; set; }

		public bool WordPartExtractionCustom1 { get; set; }

		public bool WordPartExtractionCustom2 { get; set; }

		public bool WordPartExtractionCustom3 { get; set; }

		public bool WordPartExtractionCustom4 { get; set; }

		public bool WordPartExtractionCustom5 { get; set; }

		public bool WordExactExtractionCustom { get; set; }

		public bool WordExtractionCustom1 { get; set; }

		public bool WordExtractionCustom2 { get; set; }

		public bool WordExtractionCustom3 { get; set; }

		public bool WordExtractionCustom4 { get; set; }

		public bool WordExtractionCustom5 { get; set; }

		public ProvisionValues()
		{
			TokenNormalization = true;
			CompleteMatching = false;
		}

		public ProvisionValues(ManagedPropertyInfo property, SchemaManager schema)
		{
			Name = property.Name;
			Type = property.ManagedType;
			Description = property.Description;
			IsImplicit = property.IsImplicit;
			Aliases = ((property.Aliases != null) ? property.Aliases.ToArray() : schema.GetManagedPropertyAliases(property));
			FullTextIndex = property.FullTextIndex;
			WeightGroup = property.Context.ToString("D");
			RespectPriority = property.RespectPriority;
			Sortable = property.Sortable;
			SortableType = property.SortableType;
			Searchable = property.Searchable;
			Retrievable = property.Retrievable;
			Queryable = property.Queryable;
			SafeForAnonymous = property.SafeForAnonymous;
			ExpandSegments = property.ExpandSegments;
			LanguageNeutralWordBreaker = property.LanguageNeutralWordBreaker;
			Refinable = property.Refinable;
			TokenNormalization = property.TokenNormalization;
			CompleteMatching = property.CompleteMatching;
			HasMultipleValues = property.HasMultipleValues;
			MappedProperties = property.MappedCrawledProperties ?? schema.GetMappedCrawledProperties(property);
			RefinerConfiguration = property.RefinerConfiguration;
			CompanyExtraction = property.CompanyExtraction;
			WordPartExactExtractionCustom = property.WordPartExactExtractionCustom;
			WordPartExtractionCustom1 = property.WordPartExtractionCustom1;
			WordPartExtractionCustom2 = property.WordPartExtractionCustom2;
			WordPartExtractionCustom3 = property.WordPartExtractionCustom3;
			WordPartExtractionCustom4 = property.WordPartExtractionCustom4;
			WordPartExtractionCustom5 = property.WordPartExtractionCustom5;
			WordExactExtractionCustom = property.WordExactExtractionCustom;
			WordExtractionCustom1 = property.WordExtractionCustom1;
			WordExtractionCustom2 = property.WordExtractionCustom2;
			WordExtractionCustom3 = property.WordExtractionCustom3;
			WordExtractionCustom4 = property.WordExtractionCustom4;
			WordExtractionCustom5 = property.WordExtractionCustom5;
		}
	}

	private static readonly Guid DefaultValuesWhenPromotingImplicitManagedPropertiesKillSwitch = new Guid("3a86eb53-7f15-4548-8985-eff6b2b0b950");

	private readonly IManagedPropertyPage page;

	private readonly Func<string, string> formatUrlDelegate;

	private readonly bool useSimpleSchemaUi;

	public ManagedPropertyPageHelper(IManagedPropertyPage page, Func<string, string> formatUrlDelegate, bool useSimpleSchemaUi)
	{
		this.page = page;
		this.formatUrlDelegate = formatUrlDelegate;
		this.useSimpleSchemaUi = useSimpleSchemaUi;
	}

	public bool OnLoad(EventArgs e)
	{
		page.SetActiveToolbar(SchemaUtilities.SchemaPageType.ManagedProperties);
		string text = HttpContext.Current.Request.QueryString["property"];
		if (text == null)
		{
			page.Action = PageAction.Create;
		}
		else
		{
			try
			{
				page.Property = page.SchemaMgr.GetManagedProperty(text);
				page.Action = ((!page.Property.IsImplicit) ? PageAction.Edit : PageAction.Promote);
			}
			catch (ObjectNotFoundException)
			{
				DisplayError(SchemaUtilities.FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManagedProperty_Error_PropertyNotFound_FormatText, text), canRetry: false);
				return false;
			}
		}
		if (!page.Page.IsPostBack)
		{
			Uri urlReferrer = HttpContext.Current.Request.UrlReferrer;
			if (null != urlReferrer && SPUtility.RedirectValidate(urlReferrer.ToString(), HttpContext.Current))
			{
				page.ParentUrl = urlReferrer.ToString();
			}
			else
			{
				page.ParentUrl = formatUrlDelegate("listmanagedproperties.aspx");
			}
			page.ParentUrlHiddenTextBox.Text = page.ParentUrl;
			page.NameTextBox.MaxLength = Schema.MaxCharactersInName;
			((TextBox)(object)page.DescriptionTextBox).MaxLength = Schema.MaxCharactersInDescription;
			FillRefinerDropDown();
			FillSortableDropDown();
			if (page.Action == PageAction.Edit || page.Action == PageAction.Promote)
			{
				if (!SPKillSwitch.IsActivated(DefaultValuesWhenPromotingImplicitManagedPropertiesKillSwitch, "8/8/2016", "DefaultValuesWhenPromotingImplicitManagedPropertiesKillSwitch"))
				{
					ProvisionValues provisionValues = new ProvisionValues(page.Property, page.SchemaMgr);
					if (page.Action == PageAction.Promote && page.Property.IsImplicit)
					{
						provisionValues.TokenNormalization = true;
						provisionValues.Queryable = true;
						provisionValues.Retrievable = true;
					}
					PreFillProvisionValues(provisionValues);
				}
				else
				{
					PreFillProvisionValues(new ProvisionValues(page.Property, page.SchemaMgr));
				}
				if (page.Property.MappingDisallowed)
				{
					DisableMappingRadioButtions();
					page.MappedPropertiesListBox.Enabled = false;
					page.AddMappingButton.Enabled = false;
				}
			}
			else
			{
				((CheckBox)(object)page.TextRadioButton).Checked = true;
				((CheckBox)(object)page.IncludeAllRadioButton).Checked = true;
				ProvisionValues fillProperty = new ProvisionValues();
				ParseUrlParameters(fillProperty, page.Page.Request);
				PreFillProvisionValues(fillProperty);
			}
			page.NameTextBox.Focus();
		}
		else if (SPUtility.RedirectValidate(page.ParentUrlHiddenTextBox.Text, HttpContext.Current))
		{
			page.ParentUrl = page.ParentUrlHiddenTextBox.Text;
		}
		else
		{
			page.ParentUrl = formatUrlDelegate("listmanagedproperties.aspx");
		}
		CreateClientScript(page.Action, page.Page);
		AttachClientScriptToControls();
		ApplyInputRestrictionPolicy();
		if (page.Action == PageAction.Promote)
		{
			DisableAllTypes();
			page.PageStatus.AddStatus(StringResourceManager.GetString(LocStringId.ManagedProperty_ImplicitPropertyStatus_Title), SPHttpUtility.HtmlEncode(SchemaUtilities.FormatString(LocStringId.ManagedProperty_ImplicitPropertyStatus_Text, page.Property.Name)));
		}
		page.OkButton.Click += OkButtonClicked;
		((Control)(object)page.ExpandSegmentsSection).Visible = true;
		((Control)(object)page.LanguageNeutralWordBreakerSection).Visible = true;
		return true;
	}

	public void FillRefinerDropDown()
	{
		page.RefinerTypeDropDownList.Items.Insert(0, StringResourceManager.GetString(LocStringId.ManagedProperty_Refinable_None_Label));
		page.RefinerTypeDropDownList.Items.Insert(1, StringResourceManager.GetString(LocStringId.ManagedProperty_Refinable_Enabled_Label));
		page.RefinerTypeDropDownList.Items.Insert(2, StringResourceManager.GetString(LocStringId.ManagedProperty_Refinable_Latent_Label));
	}

	public void FillSortableDropDown()
	{
		page.SortableTypeDropDownList.Items.Insert(0, StringResourceManager.GetString(LocStringId.ManagedProperty_Sortable_None_Label));
		page.SortableTypeDropDownList.Items.Insert(1, StringResourceManager.GetString(LocStringId.ManagedProperty_Sortable_Enabled_Label));
		page.SortableTypeDropDownList.Items.Insert(2, StringResourceManager.GetString(LocStringId.ManagedProperty_Sortable_Latent_Label));
	}

	public void ParseUrlParameters(ProvisionValues fillProperty, HttpRequest request)
	{
		fillProperty.Type = ManagedDataType.Text;
		string strA = request.QueryString["addtype"];
		if (string.Compare(strA, ManagedDataType.Integer.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
		{
			fillProperty.Type = ManagedDataType.Integer;
			((CheckBox)(object)page.TextRadioButton).Checked = false;
			((CheckBox)(object)page.IntegerRadioButton).Checked = true;
		}
		else if (string.Compare(strA, ManagedDataType.Decimal.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
		{
			fillProperty.Type = ManagedDataType.Decimal;
			((CheckBox)(object)page.TextRadioButton).Checked = false;
			((CheckBox)(object)page.DecimalRadioButton).Checked = true;
		}
		else if (string.Compare(strA, ManagedDataType.DateTime.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
		{
			fillProperty.Type = ManagedDataType.DateTime;
			((CheckBox)(object)page.TextRadioButton).Checked = false;
			((CheckBox)(object)page.DateTimeRadioButton).Checked = true;
		}
		else if (string.Compare(strA, ManagedDataType.YesNo.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
		{
			fillProperty.Type = ManagedDataType.YesNo;
			((CheckBox)(object)page.TextRadioButton).Checked = false;
			((CheckBox)(object)page.YesNoRadioButton).Checked = true;
		}
		fillProperty.RespectPriority = false;
		fillProperty.RespectPriority = bool.TryParse(request.QueryString["addrespri"], out var result) && result;
		fillProperty.MappedProperties = new List<CrawledPropertyInfo>();
		string[] values = request.QueryString.GetValues("addmapping");
		if (values == null || values.Length <= 0)
		{
			return;
		}
		string[] array = values;
		foreach (string text in array)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			string[] array2 = text.Split(';');
			if (array2.Length != 3)
			{
				continue;
			}
			Guid guid = StringUtility.ParseGuid(array2[0]);
			string text2 = array2[1];
			if (int.TryParse(array2[2], out var result2) && !(guid == Guid.Empty) && !string.IsNullOrEmpty(text2))
			{
				CrawledPropertyInfo crawledProperty;
				try
				{
					crawledProperty = page.SchemaMgr.GetCrawledProperty(guid, text2, result2);
				}
				catch (SchemaException ex)
				{
					DisplayError(ex.Message, canRetry: false);
					break;
				}
				catch (Exception)
				{
					DisplayError(StringResourceManager.GetString(LocStringId.Schema_UnknownError), canRetry: false);
					break;
				}
				fillProperty.MappedProperties.Add(crawledProperty);
			}
		}
	}

	public void PreFillProvisionValues(ProvisionValues fillProperty)
	{
		page.NameTextBox.Text = SPHttpUtility.HtmlEncode(fillProperty.Name);
		if (!string.IsNullOrEmpty(fillProperty.Description))
		{
			((TextBox)(object)page.DescriptionTextBox).Text = SPHttpUtility.HtmlEncode(fillProperty.Description);
		}
		page.Type = fillProperty.Type;
		switch (page.Type)
		{
		case ManagedDataType.Text:
			((CheckBox)(object)page.TextRadioButton).Checked = true;
			break;
		case ManagedDataType.Integer:
			((CheckBox)(object)page.IntegerRadioButton).Checked = true;
			break;
		case ManagedDataType.Decimal:
			((CheckBox)(object)page.DecimalRadioButton).Checked = true;
			break;
		case ManagedDataType.DateTime:
			((CheckBox)(object)page.DateTimeRadioButton).Checked = true;
			break;
		case ManagedDataType.YesNo:
			((CheckBox)(object)page.YesNoRadioButton).Checked = true;
			break;
		case ManagedDataType.Binary:
			((CheckBox)(object)page.BinaryRadioButton).Checked = true;
			break;
		case ManagedDataType.Double:
			((CheckBox)(object)page.DoubleRadioButton).Checked = true;
			break;
		}
		if (ShouldAllowMappingRadioButtons())
		{
			((CheckBox)(object)page.IncludeAllRadioButton).Checked = !fillProperty.RespectPriority;
			((CheckBox)(object)page.IncludeSingleRadioButton).Checked = fillProperty.RespectPriority;
		}
		else
		{
			((CheckBox)(object)page.IncludeAllRadioButton).Checked = false;
			((CheckBox)(object)page.IncludeSingleRadioButton).Checked = true;
		}
		if (fillProperty.Sortable)
		{
			page.SortableTypeDropDownList.SelectedIndex = (int)(fillProperty.SortableType + 1);
		}
		else
		{
			page.SortableTypeDropDownList.SelectedIndex = 0;
		}
		((CheckBox)(object)page.SearchableCheckBox).Checked = fillProperty.Searchable;
		((CheckBox)(object)page.RetrievableCheckBox).Checked = fillProperty.Retrievable;
		((CheckBox)(object)page.QueryableCheckBox).Checked = fillProperty.Queryable;
		((CheckBox)(object)page.SafeForAnonymousCheckBox).Checked = fillProperty.SafeForAnonymous;
		((CheckBox)(object)page.ExpandSegmentsCheckBox).Checked = fillProperty.ExpandSegments;
		((CheckBox)(object)page.LanguageNeutralWordBreakerCheckBox).Checked = fillProperty.LanguageNeutralWordBreaker;
		((CheckBox)(object)page.TokenNormalizationCheckBox).Checked = fillProperty.TokenNormalization;
		((CheckBox)(object)page.CompleteMatchingCheckBox).Checked = fillProperty.CompleteMatching;
		string text = ((fillProperty.Aliases == null || fillProperty.Aliases.Length == 0) ? string.Empty : string.Join(";", fillProperty.Aliases));
		((TextBox)(object)page.AliasTextBox).Text = SPHttpUtility.HtmlEncode(text);
		if (!fillProperty.Refinable)
		{
			page.RefinerTypeDropDownList.SelectedIndex = 0;
		}
		else
		{
			RefinerConfiguration refinerConfiguration = fillProperty.RefinerConfiguration ?? new RefinerConfiguration();
			page.RefinerTypeDropDownList.SelectedIndex = (int)(refinerConfiguration.Type + 1);
		}
		((CheckBox)(object)page.MultivalueCheckBox).Checked = fillProperty.HasMultipleValues;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (CrawledPropertyInfo mappedProperty in fillProperty.MappedProperties)
		{
			string asFriendlyName = SchemaUtilities.GetAsFriendlyName(mappedProperty, displayFullName: false);
			string asString = SchemaUtilities.GetAsString(mappedProperty);
			page.MappedPropertiesListBox.Items.Add(new ListItem(asFriendlyName, asString));
			stringBuilder.Append("\"");
			stringBuilder.Append(asFriendlyName);
			stringBuilder.Append("\", \"");
			stringBuilder.Append(asString);
			stringBuilder.Append("\" ");
		}
		page.MappingsHiddenTextBox.Text = stringBuilder.ToString();
		page.FullTextIndexHiddenTextBox.Text = fillProperty.FullTextIndex;
		page.WeightGroupHiddenTextBox.Text = fillProperty.WeightGroup;
		((CheckBox)(object)page.CompanyExtractionCheckBox).Checked = fillProperty.CompanyExtraction;
		((CheckBox)(object)page.WordPartExactExtractionCustomCheckBox).Checked = fillProperty.WordPartExactExtractionCustom;
		((CheckBox)(object)page.WordPartExtractionCustom1CheckBox).Checked = fillProperty.WordPartExtractionCustom1;
		((CheckBox)(object)page.WordPartExtractionCustom2CheckBox).Checked = fillProperty.WordPartExtractionCustom2;
		((CheckBox)(object)page.WordPartExtractionCustom3CheckBox).Checked = fillProperty.WordPartExtractionCustom3;
		((CheckBox)(object)page.WordPartExtractionCustom4CheckBox).Checked = fillProperty.WordPartExtractionCustom4;
		((CheckBox)(object)page.WordPartExtractionCustom5CheckBox).Checked = fillProperty.WordPartExtractionCustom5;
		((CheckBox)(object)page.WordExactExtractionCustomCheckBox).Checked = fillProperty.WordExactExtractionCustom;
		((CheckBox)(object)page.WordExtractionCustom1CheckBox).Checked = fillProperty.WordExtractionCustom1;
		((CheckBox)(object)page.WordExtractionCustom2CheckBox).Checked = fillProperty.WordExtractionCustom2;
		((CheckBox)(object)page.WordExtractionCustom3CheckBox).Checked = fillProperty.WordExtractionCustom3;
		((CheckBox)(object)page.WordExtractionCustom4CheckBox).Checked = fillProperty.WordExtractionCustom4;
		((CheckBox)(object)page.WordExtractionCustom5CheckBox).Checked = fillProperty.WordExtractionCustom5;
	}

	public void SyncListBoxWithClient()
	{
		page.MappedPropertiesListBox.Items.Clear();
		string text = page.MappingsHiddenTextBox.Text;
		int num = text.IndexOf('"');
		while (num != -1)
		{
			num++;
			int num2 = text.IndexOf('"', num);
			string text2 = text.Substring(num, num2 - num);
			num = text.IndexOf('"', num2 + 1) + 1;
			num2 = text.IndexOf('"', num);
			string value = text.Substring(num, num2 - num);
			page.MappedPropertiesListBox.Items.Add(new ListItem(text2, value));
			num = text.IndexOf('"', num2 + 1);
		}
	}

	private void FigureOutTypeFromRadioButtons()
	{
		if (((CheckBox)(object)page.TextRadioButton).Checked)
		{
			page.Type = ManagedDataType.Text;
		}
		else if (((CheckBox)(object)page.IntegerRadioButton).Checked)
		{
			page.Type = ManagedDataType.Integer;
		}
		else if (((CheckBox)(object)page.DecimalRadioButton).Checked)
		{
			page.Type = ManagedDataType.Decimal;
		}
		else if (((CheckBox)(object)page.DateTimeRadioButton).Checked)
		{
			page.Type = ManagedDataType.DateTime;
		}
		else if (((CheckBox)(object)page.DoubleRadioButton).Checked)
		{
			page.Type = ManagedDataType.Double;
		}
		else if (((CheckBox)(object)page.BinaryRadioButton).Checked)
		{
			page.Type = ManagedDataType.Binary;
		}
		else
		{
			page.Type = ManagedDataType.YesNo;
		}
	}

	public void OkButtonClicked(object sender, EventArgs e)
	{
		if (!page.Page.IsValid)
		{
			DisplayError(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ServerAdminValidator_Input_Page_Level_Error), canRetry: true);
			return;
		}
		try
		{
			if (page.Action == PageAction.Create)
			{
				FigureOutTypeFromRadioButtons();
			}
			SyncListBoxWithClient();
			if (page.Action == PageAction.Promote && !ShouldPromoteImplicitProperty())
			{
				return;
			}
			if (page.Action == PageAction.Create || page.Action == PageAction.Promote)
			{
				page.Property = page.SchemaMgr.CreateManagedProperty(page.NameTextBox.Text, page.Type);
			}
			else
			{
				page.Property.Name = page.NameTextBox.Text;
			}
			page.Property.Description = ((TextBox)(object)page.DescriptionTextBox).Text;
			page.Property.RespectPriority = ((CheckBox)(object)page.IncludeSingleRadioButton).Checked;
			List<MappingInfo> list = new List<MappingInfo>();
			foreach (ListItem item in page.MappedPropertiesListBox.Items)
			{
				MappingInfo mappingInfo = SchemaUtilities.CreateMappingInfoFromString(item.Value);
				mappingInfo.ManagedPid = page.Property.Pid;
				list.Add(mappingInfo);
			}
			if (!page.Property.MappingDisallowed)
			{
				page.SchemaMgr.SetManagedPropertyMappings(page.Property, list);
			}
			page.Property.HasMultipleValues = ((CheckBox)(object)page.MultivalueCheckBox).Checked;
			page.Property.Searchable = ((CheckBox)(object)page.SearchableCheckBox).Checked;
			page.Property.Queryable = ((CheckBox)(object)page.QueryableCheckBox).Checked;
			page.Property.SafeForAnonymous = ((CheckBox)(object)page.SafeForAnonymousCheckBox).Checked;
			page.Property.ExpandSegments = ((CheckBox)(object)page.ExpandSegmentsCheckBox).Checked;
			page.Property.LanguageNeutralWordBreaker = ((CheckBox)(object)page.LanguageNeutralWordBreakerCheckBox).Checked;
			if (((WebControl)(object)page.TokenNormalizationCheckBox).Enabled)
			{
				page.Property.TokenNormalization = ((CheckBox)(object)page.TokenNormalizationCheckBox).Checked;
			}
			if (((WebControl)(object)page.CompleteMatchingCheckBox).Enabled)
			{
				page.Property.CompleteMatching = ((CheckBox)(object)page.CompleteMatchingCheckBox).Checked;
			}
			if (((CheckBox)(object)page.SearchableCheckBox).Checked)
			{
				page.Property.FullTextIndex = page.SchemaMgr.GetAllFullTextIndexes().FirstOrDefault((string fti) => fti.Equals(page.FullTextIndexHiddenTextBox.Text, StringComparison.InvariantCulture));
				page.Property.Context = (short)(short.TryParse(page.WeightGroupHiddenTextBox.Text, out var result) ? result : 0);
			}
			else
			{
				page.Property.FullTextIndex = null;
				page.Property.Context = 0;
			}
			page.Property.Retrievable = ((CheckBox)(object)page.RetrievableCheckBox).Checked;
			page.Property.Refinable = page.RefinerTypeDropDownList.SelectedIndex > 0;
			if (page.Property.Refinable)
			{
				page.Property.RefinerConfiguration.Type = (RefinerType)(page.RefinerTypeDropDownList.SelectedIndex - 1);
			}
			page.Property.Sortable = page.SortableTypeDropDownList.SelectedIndex > 0;
			if (page.Property.Sortable)
			{
				page.Property.SortableType = (SortableType)(page.SortableTypeDropDownList.SelectedIndex - 1);
			}
			string[] aliases = (from p in ((TextBox)(object)page.AliasTextBox).Text.Split(';')
				select p.Trim() into p
				where !string.IsNullOrEmpty(p)
				select p).ToArray();
			page.SchemaMgr.SetManagedPropertyAliases(page.Property, aliases);
			page.Property.CompanyExtraction = ((CheckBox)(object)page.CompanyExtractionCheckBox).Checked;
			page.Property.WordPartExactExtractionCustom = ((CheckBox)(object)page.WordPartExactExtractionCustomCheckBox).Checked;
			page.Property.WordPartExtractionCustom1 = ((CheckBox)(object)page.WordPartExtractionCustom1CheckBox).Checked;
			page.Property.WordPartExtractionCustom2 = ((CheckBox)(object)page.WordPartExtractionCustom2CheckBox).Checked;
			page.Property.WordPartExtractionCustom3 = ((CheckBox)(object)page.WordPartExtractionCustom3CheckBox).Checked;
			page.Property.WordPartExtractionCustom4 = ((CheckBox)(object)page.WordPartExtractionCustom4CheckBox).Checked;
			page.Property.WordPartExtractionCustom5 = ((CheckBox)(object)page.WordPartExtractionCustom5CheckBox).Checked;
			page.Property.WordExactExtractionCustom = ((CheckBox)(object)page.WordExactExtractionCustomCheckBox).Checked;
			page.Property.WordExtractionCustom1 = ((CheckBox)(object)page.WordExtractionCustom1CheckBox).Checked;
			page.Property.WordExtractionCustom2 = ((CheckBox)(object)page.WordExtractionCustom2CheckBox).Checked;
			page.Property.WordExtractionCustom3 = ((CheckBox)(object)page.WordExtractionCustom3CheckBox).Checked;
			page.Property.WordExtractionCustom4 = ((CheckBox)(object)page.WordExtractionCustom4CheckBox).Checked;
			page.Property.WordExtractionCustom5 = ((CheckBox)(object)page.WordExtractionCustom5CheckBox).Checked;
			page.SchemaMgr.UpdateManagedProperty(page.Property);
			SPUtility.Redirect(page.ParentUrl, (SPRedirectFlags)96, HttpContext.Current);
		}
		catch (SchemaException ex)
		{
			DisplayErrorOkButtonClicked(ex.Message, canRetry: true);
		}
		catch (Exception ex2)
		{
			DisplayErrorOkButtonClicked(SchemaUtilities.FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Schema_Error_CouldNotSave_FormatText, ex2.Message), canRetry: true);
		}
	}

	public void DisplayError(string message, bool canRetry)
	{
		page.PageLevelErrorLabel.Text = SPHttpUtility.HtmlEncode(message);
		if (!canRetry)
		{
			((WebControl)(object)page.DescriptionTextBox).Enabled = false;
			page.NameTextBox.Enabled = false;
			DisableAllTypes();
			DisableAllMainCharacteristics();
			DisableAllMappings();
			DisableMappingRadioButtions();
			OotbEntityExtractionControl(enable: false);
			CustomEntityExtractionControl(enable: false);
			page.OkButton.Enabled = false;
			page.CancelButton.OnClientClick = "history.back(); return false;";
		}
	}

	public void DisplayErrorOkButtonClicked(string message, bool canRetry)
	{
		page.PageLevelErrorLabel.Text = SPHttpUtility.HtmlEncode(message);
		page.OkButtonClickedErrorLabel.Text = SPHttpUtility.HtmlEncode(message);
		if (!canRetry)
		{
			((WebControl)(object)page.DescriptionTextBox).Enabled = false;
			page.NameTextBox.Enabled = false;
			DisableAllTypes();
			DisableAllMainCharacteristics();
			DisableAllMappings();
			DisableMappingRadioButtions();
			OotbEntityExtractionControl(enable: false);
			CustomEntityExtractionControl(enable: false);
			page.OkButton.Enabled = false;
			page.CancelButton.OnClientClick = "history.back(); return false;";
		}
	}

	public void CreateClientScript(PageAction action, Page webUipage)
	{
		string value = SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)page.SearchableCheckBox).ClientID);
		string value2 = SPHttpUtility.EcmaScriptStringLiteralEncode(page.AdvancedSettingsButton.ClientID);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                        function EnableAdvancedSetting()\r\n                        {\r\n                           var searchableCheckBox = document.getElementById('");
		stringBuilder.Append(value);
		stringBuilder.Append("');\r\n                           var checked = searchableCheckBox.checked;\r\n                           var advancedSettingsButton = document.getElementById('");
		stringBuilder.Append(value2);
		stringBuilder.Append("');\r\n                           if (checked)\r\n                           {\r\n                                 advancedSettingsButton.disabled = false;\r\n                           }\r\n                           else\r\n                           {\r\n                                 advancedSettingsButton.disabled = true;\r\n                           }\r\n                        }");
		SPPageContentManager.RegisterClientScriptBlock(webUipage, GetType(), "__EnableAdvancedSetting__", stringBuilder.ToString());
		string value3 = SPHttpUtility.EcmaScriptStringLiteralEncode(page.MappedPropertiesListBox.ClientID);
		string value4 = SPHttpUtility.EcmaScriptStringLiteralEncode(page.FullTextIndexHiddenTextBox.ClientID);
		string value5 = SPHttpUtility.EcmaScriptStringLiteralEncode(page.WeightGroupHiddenTextBox.ClientID);
		stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                        function MoveUp()\r\n                        {\r\n                            var listBox = document.getElementById('");
		stringBuilder.Append(value3);
		stringBuilder.Append("');\r\n                            var i = listBox.selectedIndex;\r\n                            if (i > 0)\r\n                            {\r\n                                var li = listBox.options[i];\r\n //                               listBox.options.remove(i);\r\n                                listBox.options[i] = null;\r\n                                listBox.options.add(li, i - 1);\r\n                                listBox.selectedIndex = i - 1;\r\n                                AdjustEnablementOfButtons();\r\n                                RecordListBoxItems();\r\n                            }\r\n                        }");
		SPPageContentManager.RegisterClientScriptBlock(webUipage, GetType(), "__MoveUp__", stringBuilder.ToString());
		stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                        function MoveDown()\r\n                        {\r\n                            var listBox = document.getElementById('");
		stringBuilder.Append(value3);
		stringBuilder.Append("');\r\n                            var i = listBox.selectedIndex;\r\n                            if (i != -1 && i < listBox.options.length - 1)\r\n                            {\r\n                                var li = listBox.options[i];\r\n//                                listBox.options.remove(i);\r\n                                listBox.options[i] = null;\r\n                                listBox.options.add(li, i + 1);\r\n                                listBox.selectedIndex = i + 1;\r\n                                AdjustEnablementOfButtons();\r\n                                RecordListBoxItems();\r\n                            }\r\n                        }");
		SPPageContentManager.RegisterClientScriptBlock(webUipage, GetType(), "__MoveDown__", stringBuilder.ToString());
		stringBuilder = new StringBuilder();
		stringBuilder.Append(formatUrlDelegate("selectcrawledproperty.aspx"));
		if (PageAction.Edit == action)
		{
			stringBuilder.Append("&property=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(page.Property.Name));
		}
		stringBuilder.Append("&type=");
		string text = stringBuilder.ToString();
		stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                    function AddMappingCallback(returnValue)\r\n                    {\r\n                        if (returnValue != null) {\r\n                            document.getElementById('");
		stringBuilder.Append(value3);
		stringBuilder.Append("').options.add(new Option(returnValue[0], returnValue[1]));\r\n                            AdjustEnablementOfButtons();\r\n                            RecordListBoxItems();\r\n                        }\r\n                    }\r\n\r\n                    function pdialog(pagename)\r\n                    {\r\n                        var options = { width:550 };\r\n                        SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() { SP.UI.ModalDialog.commonModalDialogOpen(pagename, options, pdialogCallback, null); });\r\n                    }\r\n\r\n                    function pdialogCallback(dialogResult, returnValue)\r\n                    {\r\n                        if (dialogResult == 1)\r\n                        {\r\n                            AddMappingCallback(returnValue);\r\n                        }\r\n                    }\r\n\r\n                    function AddMapping()\r\n                    {\r\n                    ");
		if (action == PageAction.Create)
		{
			stringBuilder.Append("var type;\r\n                            if (document.getElementById('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)page.TextRadioButton).ClientID));
			stringBuilder.Append("').checked) {\r\n                type = 1;\r\n            } else if (document.getElementById('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)page.IntegerRadioButton).ClientID));
			stringBuilder.Append("').checked) {\r\n                type = 2;\r\n            } else if (document.getElementById('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)page.DecimalRadioButton).ClientID));
			stringBuilder.Append("').checked) {\r\n                type = 3;\r\n            } else if (document.getElementById('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)page.DateTimeRadioButton).ClientID));
			stringBuilder.Append("').checked) {\r\n                type = 4;\r\n            } else if (document.getElementById('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)page.YesNoRadioButton).ClientID));
			stringBuilder.Append("').checked) {\r\n                type = 5;\r\n            } else if (document.getElementById('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)page.BinaryRadioButton).ClientID));
			stringBuilder.Append("').checked) {\r\n                type = 6;\r\n            } else {\r\n                type = 7;\r\n            }");
		}
		else
		{
			stringBuilder.Append("var type=");
			stringBuilder.Append(((int)page.Type).ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(";\r\n                ");
		}
		stringBuilder.Append("pdialog('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
		stringBuilder.Append("' + type);\r\n                        }");
		SPPageContentManager.RegisterClientScriptBlock(webUipage, GetType(), "__AddMapping__", stringBuilder.ToString());
		stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                        function RemoveMapping()\r\n                        {\r\n                            var listBox = document.getElementById('");
		stringBuilder.Append(value3);
		stringBuilder.Append("');\r\n                            var i = listBox.selectedIndex;\r\n                            if (i != -1)\r\n                            {\r\n//                                listBox.options.remove(i);\r\n                                listBox.options[i] = null;\r\n                                AdjustEnablementOfButtons();\r\n                                RecordListBoxItems();\r\n                            }\r\n                        }");
		SPPageContentManager.RegisterClientScriptBlock(webUipage, GetType(), "__RemoveMapping__", stringBuilder.ToString());
		stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                        function RecordListBoxItems()\r\n                        {\r\n                            var listBox = document.getElementById('");
		stringBuilder.Append(value3);
		stringBuilder.Append("');\r\n                            var mappingsTextBox = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(page.MappingsHiddenTextBox.ClientID));
		stringBuilder.Append("');\r\n                            mappingsTextBox.value = '';\r\n                            for (var i = 0; i < listBox.options.length; ++i)\r\n                            {\r\n                                mappingsTextBox.value = mappingsTextBox.value + '\"' + listBox.options[i].text + '\" \"' + listBox.options[i].value + '\" ';\r\n                            }\r\n                        }");
		SPPageContentManager.RegisterClientScriptBlock(webUipage, GetType(), "__RecordListBoxItems__", stringBuilder.ToString());
		stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                        function AdjustEnablementOfButtons()\r\n                        {\r\n                            var orderMatters = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)page.IncludeSingleRadioButton).ClientID));
		stringBuilder.Append("').checked;\r\n                            var listBox = document.getElementById('");
		stringBuilder.Append(value3);
		stringBuilder.Append("');\r\n                            var i = listBox.selectedIndex;\r\n                            document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(page.MoveUpButton.ClientID));
		stringBuilder.Append("').disabled = !orderMatters || (i < 1);\r\n                            document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(page.MoveDownButton.ClientID));
		stringBuilder.Append("').disabled = !orderMatters || (i == -1) || (i >= listBox.options.length - 1);\r\n                    ");
		if (ManagedDataType.Binary != page.Type)
		{
			stringBuilder.Append("document.getElementById('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(page.RemoveMappingButton.ClientID));
			stringBuilder.Append("').disabled = (i == -1);\r\n                        ");
		}
		else
		{
			stringBuilder.Append("document.getElementById('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(page.AddMappingButton.ClientID));
			stringBuilder.Append("').disabled = true;");
		}
		stringBuilder.Append("}");
		SPPageContentManager.RegisterClientScriptBlock(webUipage, GetType(), "__AdjustEnablementOfButtons__", stringBuilder.ToString());
		stringBuilder = new StringBuilder();
		stringBuilder.Append(formatUrlDelegate("ManagedPropertySearchableSettings.aspx"));
		if (PageAction.Edit == action)
		{
			stringBuilder.Append("&property=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(page.Property.Name));
		}
		stringBuilder.Append("&type=");
		string text2 = stringBuilder.ToString();
		stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                    function AdvancedSettingsCallback(returnValue)\r\n                    {\r\n                        if (returnValue != null)\r\n                        {\r\n                            document.getElementById('");
		stringBuilder.Append(value4);
		stringBuilder.Append("').value = returnValue[0];\r\n                            document.getElementById('");
		stringBuilder.Append(value5);
		stringBuilder.Append("').value = returnValue[1];\r\n                        }\r\n                    }\r\n\r\n                    function AdvancedSettingsDialog(pagename)\r\n                    {\r\n                        var args = new Array();\r\n                        args[0] = document.getElementById('");
		stringBuilder.Append(value4);
		stringBuilder.Append("').value;\r\n                        args[1] = document.getElementById('");
		stringBuilder.Append(value5);
		stringBuilder.Append("').value;\r\n                        var action = 'edit';\r\n                        var searchableCheckBox = document.getElementById('");
		stringBuilder.Append(value);
		stringBuilder.Append("');\r\n                        var disabled = searchableCheckBox.disabled;\r\n                        if (disabled)\r\n                        {\r\n                            action = 'view';\r\n                        }\r\n                        args[2] = action;\r\n                        var options = {width:520, height:350};\r\n                        SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', function() { SP.UI.ModalDialog.commonModalDialogOpen(pagename, options, AdvancedSettingsDialogCallback, args); });\r\n                    }\r\n\r\n                    function AdvancedSettingsDialogCallback(dialogResult, returnValue)\r\n                    {\r\n                        if (dialogResult == 1)\r\n                        {\r\n                            AdvancedSettingsCallback(returnValue);\r\n                        }\r\n                    }\r\n\r\n                    function AdvancedSettings()\r\n                    {\r\n                    ");
		if (action == PageAction.Create)
		{
			stringBuilder.Append("var type;\r\n                                        if (document.getElementById('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)page.TextRadioButton).ClientID));
			stringBuilder.Append("').checked) {\r\n                            type = 1;\r\n                        } else if (document.getElementById('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)page.IntegerRadioButton).ClientID));
			stringBuilder.Append("').checked) {\r\n                            type = 2;\r\n                        } else if (document.getElementById('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)page.DecimalRadioButton).ClientID));
			stringBuilder.Append("').checked) {\r\n                            type = 3;\r\n                        } else if (document.getElementById('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)page.DateTimeRadioButton).ClientID));
			stringBuilder.Append("').checked) {\r\n                            type = 4;\r\n                        } else if (document.getElementById('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)page.YesNoRadioButton).ClientID));
			stringBuilder.Append("').checked) {\r\n                            type = 5;\r\n                        } else if (document.getElementById('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)page.BinaryRadioButton).ClientID));
			stringBuilder.Append("').checked) {\r\n                            type = 6;\r\n                        } else {\r\n                            type = 7;\r\n                        }");
		}
		else
		{
			stringBuilder.Append("var type=");
			stringBuilder.Append(((int)page.Type).ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(";\r\n                            ");
		}
		stringBuilder.Append("AdvancedSettingsDialog('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text2));
		stringBuilder.Append("' + type);\r\n                        }");
		SPPageContentManager.RegisterClientScriptBlock(webUipage, GetType(), "__AdvancedSettings__", stringBuilder.ToString());
		stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                        function Cancel()\r\n                        {\r\n                            window.location = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(page.ParentUrlHiddenTextBox.ClientID));
		stringBuilder.Append("').value;\r\n                        }");
		SPPageContentManager.RegisterClientScriptBlock(webUipage, GetType(), "__Cancel__", stringBuilder.ToString());
		stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                        function RemoveSelection()\r\n                        {\r\n                            document.getElementById('");
		stringBuilder.Append(value3);
		stringBuilder.Append("').selectedIndex = -1;\r\n            }");
		SPPageContentManager.RegisterClientScriptBlock(webUipage, GetType(), "__RemoveSelection__", stringBuilder.ToString());
	}

	public void AttachClientScriptToControls()
	{
		((WebControl)(object)page.SearchableCheckBox).Attributes.Add("onclick", "EnableAdvancedSetting();");
		page.MoveUpButton.OnClientClick = "MoveUp(); return false;";
		page.MoveDownButton.OnClientClick = "MoveDown(); return false;";
		page.AddMappingButton.OnClientClick = "AddMapping(); return false";
		page.RemoveMappingButton.OnClientClick = "RemoveMapping(); return false";
		page.AdvancedSettingsButton.OnClientClick = "AdvancedSettings(); return false";
		page.CancelButton.OnClientClick = "Cancel(); return false";
		page.OkButton.OnClientClick = "RemoveSelection();";
	}

	private void DisableAllTypes()
	{
		page.NameTextBox.Enabled = false;
		((WebControl)(object)page.DescriptionTextBox).Enabled = false;
		((WebControl)(object)page.TextRadioButton).Enabled = false;
		((WebControl)(object)page.IntegerRadioButton).Enabled = false;
		((WebControl)(object)page.DecimalRadioButton).Enabled = false;
		((WebControl)(object)page.DateTimeRadioButton).Enabled = false;
		((WebControl)(object)page.YesNoRadioButton).Enabled = false;
		((WebControl)(object)page.DoubleRadioButton).Enabled = false;
		((WebControl)(object)page.BinaryRadioButton).Enabled = false;
		((WebControl)(object)page.MultivalueCheckBox).Enabled = false;
	}

	private void EnableTypesForSiteCollectionAndTenantAdmin()
	{
		((WebControl)(object)page.TextRadioButton).Enabled = true;
		((WebControl)(object)page.YesNoRadioButton).Enabled = true;
	}

	private void DisableAllMainCharacteristics()
	{
		((WebControl)(object)page.SearchableCheckBox).Enabled = false;
		((WebControl)(object)page.QueryableCheckBox).Enabled = false;
		((WebControl)(object)page.SafeForAnonymousCheckBox).Enabled = false;
		((WebControl)(object)page.ExpandSegmentsCheckBox).Enabled = false;
		((WebControl)(object)page.LanguageNeutralWordBreakerCheckBox).Enabled = false;
		((WebControl)(object)page.RetrievableCheckBox).Enabled = false;
		page.RefinerTypeDropDownList.Enabled = false;
		page.SortableTypeDropDownList.Enabled = false;
		((WebControl)(object)page.AliasTextBox).Enabled = false;
		((WebControl)(object)page.TokenNormalizationCheckBox).Enabled = false;
		((WebControl)(object)page.CompleteMatchingCheckBox).Enabled = false;
	}

	private void DisableAllMappings()
	{
		page.MappedPropertiesListBox.Enabled = false;
		page.MappedPropertiesListBox.Attributes.Add("disabled", "disabled");
		page.MoveUpButton.Enabled = false;
		page.MoveDownButton.Enabled = false;
		page.AddMappingButton.Enabled = false;
		page.RemoveMappingButton.Enabled = false;
	}

	private void EnableAllMappings()
	{
		page.MappedPropertiesListBox.Enabled = true;
		page.MappedPropertiesListBox.Attributes.Remove("disabled");
		page.MoveUpButton.Enabled = true;
		page.MoveDownButton.Enabled = true;
		page.AddMappingButton.Enabled = true;
		page.RemoveMappingButton.Enabled = true;
	}

	private void DisableMappingRadioButtions()
	{
		((WebControl)(object)page.IncludeAllRadioButton).Enabled = false;
		((WebControl)(object)page.IncludeSingleRadioButton).Enabled = false;
	}

	private void EnableMappingRadioButtons()
	{
		((WebControl)(object)page.IncludeAllRadioButton).Enabled = true;
		((WebControl)(object)page.IncludeSingleRadioButton).Enabled = true;
	}

	private void OotbEntityExtractionControl(bool enable)
	{
		((WebControl)(object)page.CompanyExtractionCheckBox).Enabled = enable;
	}

	private void HideOotbEntityExtractionControl()
	{
		((Control)(object)page.OOTBEntityExtractionSection).Visible = false;
	}

	private void CustomEntityExtractionControl(bool enable)
	{
		((WebControl)(object)page.WordPartExactExtractionCustomCheckBox).Enabled = enable;
		((WebControl)(object)page.WordPartExtractionCustom1CheckBox).Enabled = enable;
		((WebControl)(object)page.WordPartExtractionCustom2CheckBox).Enabled = enable;
		((WebControl)(object)page.WordPartExtractionCustom3CheckBox).Enabled = enable;
		((WebControl)(object)page.WordPartExtractionCustom4CheckBox).Enabled = enable;
		((WebControl)(object)page.WordPartExtractionCustom5CheckBox).Enabled = enable;
		((WebControl)(object)page.WordExactExtractionCustomCheckBox).Enabled = enable;
		((WebControl)(object)page.WordExtractionCustom1CheckBox).Enabled = enable;
		((WebControl)(object)page.WordExtractionCustom2CheckBox).Enabled = enable;
		((WebControl)(object)page.WordExtractionCustom3CheckBox).Enabled = enable;
		((WebControl)(object)page.WordExtractionCustom4CheckBox).Enabled = enable;
		((WebControl)(object)page.WordExtractionCustom5CheckBox).Enabled = enable;
	}

	private void HideCustomEntityExtractionControl()
	{
		((Control)(object)page.CustomEntityExtractionSection).Visible = false;
	}

	private void SetDefaultValuesForSiteCollectionAndTenantAdmin()
	{
		page.SortableTypeDropDownList.SelectedIndex = page.SortableTypeDropDownList.Items.IndexOf(page.SortableTypeDropDownList.Items.FindByText(StringResourceManager.GetString(LocStringId.ManagedProperty_Sortable_None_Label)));
		page.RefinerTypeDropDownList.SelectedIndex = page.RefinerTypeDropDownList.Items.IndexOf(page.RefinerTypeDropDownList.Items.FindByText(StringResourceManager.GetString(LocStringId.ManagedProperty_Refinable_None_Label)));
	}

	private bool ShouldPromoteImplicitProperty()
	{
		if (page.Action == PageAction.Promote && page.Property.IsImplicit)
		{
			ULS.SendTraceTag(6563543u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Implicit managed property {0} is about to be promoted.", page.Property.Pid);
			return true;
		}
		return false;
	}

	private bool ShouldAllowMappingRadioButtons()
	{
		if (page.Property != null && page.Property.ManagedType != ManagedDataType.Text)
		{
			return page.Property.HasMultipleValues;
		}
		return true;
	}

	public void ApplyInputRestrictionPolicy()
	{
		if (((CheckBox)(object)page.BinaryRadioButton).Checked)
		{
			DisableAllMappings();
		}
		if (SearchAdminUtils.IsSPFSKU())
		{
			HideOotbEntityExtractionControl();
			HideCustomEntityExtractionControl();
		}
		if (page.Level == SearchObjectLevel.Ssa)
		{
			if (page.Action == PageAction.Edit)
			{
				DisableAllTypes();
				page.NameTextBox.Enabled = true;
				((WebControl)(object)page.DescriptionTextBox).Enabled = true;
				((WebControl)(object)page.MultivalueCheckBox).Enabled = true;
			}
			return;
		}
		if (useSimpleSchemaUi)
		{
			HideCustomEntityExtractionControl();
		}
		DisableAllTypes();
		DisableAllMainCharacteristics();
		DisableMappingRadioButtions();
		DisableAllMappings();
		OotbEntityExtractionControl(enable: false);
		CustomEntityExtractionControl(enable: false);
		SearchObjectLevel? level = page.Level;
		if (level.GetValueOrDefault() == SearchObjectLevel.SPWeb && level.HasValue)
		{
			page.OkButton.Enabled = false;
			return;
		}
		EnableAllMappings();
		((WebControl)(object)page.AliasTextBox).Enabled = true;
		if (page.Action == PageAction.Create || page.Action == PageAction.Promote)
		{
			page.NameTextBox.Enabled = true;
			((WebControl)(object)page.DescriptionTextBox).Enabled = true;
			((WebControl)(object)page.SearchableCheckBox).Enabled = true;
			((WebControl)(object)page.QueryableCheckBox).Enabled = true;
			((WebControl)(object)page.SafeForAnonymousCheckBox).Enabled = true;
			((WebControl)(object)page.ExpandSegmentsCheckBox).Enabled = true;
			((WebControl)(object)page.LanguageNeutralWordBreakerCheckBox).Enabled = true;
			((WebControl)(object)page.RetrievableCheckBox).Enabled = true;
			((WebControl)(object)page.TokenNormalizationCheckBox).Enabled = true;
			((WebControl)(object)page.CompleteMatchingCheckBox).Enabled = true;
			((WebControl)(object)page.MultivalueCheckBox).Enabled = true;
			SetDefaultValuesForSiteCollectionAndTenantAdmin();
			EnableTypesForSiteCollectionAndTenantAdmin();
			EnableMappingRadioButtons();
		}
		if (page.Action == PageAction.Edit && !page.Property.DeleteDisallowed)
		{
			page.NameTextBox.Enabled = true;
			((WebControl)(object)page.DescriptionTextBox).Enabled = true;
			((WebControl)(object)page.SearchableCheckBox).Enabled = true;
			((WebControl)(object)page.QueryableCheckBox).Enabled = true;
			((WebControl)(object)page.SafeForAnonymousCheckBox).Enabled = true;
			((WebControl)(object)page.ExpandSegmentsCheckBox).Enabled = true;
			((WebControl)(object)page.LanguageNeutralWordBreakerCheckBox).Enabled = true;
			((WebControl)(object)page.RetrievableCheckBox).Enabled = true;
			((WebControl)(object)page.TokenNormalizationCheckBox).Enabled = true;
			((WebControl)(object)page.CompleteMatchingCheckBox).Enabled = true;
			((WebControl)(object)page.MultivalueCheckBox).Enabled = true;
			EnableMappingRadioButtons();
		}
		if (!ShouldAllowMappingRadioButtons())
		{
			DisableMappingRadioButtions();
		}
		OotbEntityExtractionControl(enable: true);
		CustomEntityExtractionControl(enable: true);
		if (useSimpleSchemaUi && page.NameTextBox.Text != "body" && page.NameTextBox.Text != "Title" && page.NameTextBox.Text != "Notes")
		{
			OotbEntityExtractionControl(enable: false);
		}
	}
}
