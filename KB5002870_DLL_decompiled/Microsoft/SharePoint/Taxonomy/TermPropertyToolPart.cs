using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Taxonomy;

public class TermPropertyToolPart : ToolPart
{
	private RadioButton useContextRadioButton;

	private RadioButton newTopicRadioButton;

	private TaxonomyWebTaggingControl topicPickerControl;

	private DelegateValidationControl topicPickerValidator;

	private RadioButton renderNameRadioButton;

	private RadioButton renderDescriptionRadioButton;

	private RadioButton renderPathRadioButton;

	private RadioButton renderIdRadioButton;

	private RadioButton renderCustomPropertyRadioButton;

	private TextBox customPropertyKeyTextBox;

	private TermProperty termPropertyWebPart;

	protected override void OnInit(EventArgs e)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		((Part)(object)this).Title = Resources.GetString("TermPropertyToolPart_Title");
		termPropertyWebPart = ((ToolPart)this).ParentToolPane.SelectedWebPart as TermProperty;
		if (termPropertyWebPart == null)
		{
			throw new SPException(Resources.GetString("TermPropertyToolPartError_WrongWebpart"));
		}
		((ToolPart)this).OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		((Control)this).OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((EditorPart)this).OnPreRender(e);
	}

	public override void ApplyChanges()
	{
		((ToolPart)this).ApplyChanges();
		if (useContextRadioButton.Checked)
		{
			termPropertyWebPart.TermID = Guid.Empty;
			termPropertyWebPart.TermSetID = Guid.Empty;
			termPropertyWebPart.TermStoreID = Guid.Empty;
		}
		else if (newTopicRadioButton.Checked && topicPickerControl != null)
		{
			List<Term> validatedTerms = topicPickerControl.GetValidatedTerms();
			if (validatedTerms != null && validatedTerms.Count > 0)
			{
				Term term = validatedTerms[0];
				termPropertyWebPart.TermID = term.Id;
				termPropertyWebPart.TermSetID = term.TermSet.Id;
				termPropertyWebPart.TermStoreID = term.TermStore.Id;
			}
		}
		TermProperty.SupportedProperty supportedProperty = TermProperty.SupportedProperty.Unknown;
		if (renderNameRadioButton.Checked)
		{
			supportedProperty = TermProperty.SupportedProperty.Name;
		}
		else if (renderDescriptionRadioButton.Checked)
		{
			supportedProperty = TermProperty.SupportedProperty.Description;
		}
		else if (renderPathRadioButton.Checked)
		{
			supportedProperty = TermProperty.SupportedProperty.Path;
		}
		else if (renderIdRadioButton.Checked)
		{
			supportedProperty = TermProperty.SupportedProperty.ID;
		}
		else if (renderCustomPropertyRadioButton.Checked)
		{
			supportedProperty = TermProperty.SupportedProperty.CustomProperty;
		}
		string text = Enum.GetName(typeof(TermProperty.SupportedProperty), supportedProperty);
		if (supportedProperty == TermProperty.SupportedProperty.CustomProperty)
		{
			string text2 = customPropertyKeyTextBox.Text;
			text = text + TermProperty.CustomPropertyDelimiters[0] + text2;
		}
		termPropertyWebPart.ClearConfiguredTerm();
		termPropertyWebPart.Property = text;
		SetControlValues();
	}

	protected override void CreateChildControls()
	{
		Literal literal = new Literal();
		literal.Text = Resources.GetString("TermPropertyToolPart_TermSectionHeading");
		Panel panel = WrapControlInPanel(WrapControlInPanel(literal, "UserSectionHead"), string.Empty);
		((Control)(object)this).Controls.Add(panel);
		Panel panel2 = WrapControlInPanel(null, "UserControlGroup");
		panel.Controls.Add(WrapControlInPanel(panel2, "UserSectionBody"));
		Panel panel3 = WrapControlInPanel(null, "UserDottedLine");
		panel3.Style.Add(HtmlTextWriterStyle.Width, "100%");
		panel.Controls.Add(panel3);
		string groupName = panel2.ClientID + "_Term";
		useContextRadioButton = CreateRadioButton(Resources.GetString("TermPropertyToolPart_UseContext"), groupName);
		newTopicRadioButton = CreateRadioButton(Resources.GetString("TermPropertyToolPart_NewTopic"), groupName);
		topicPickerControl = new TaxonomyWebTaggingControl();
		topicPickerControl.WidthCss = string.Empty;
		Panel panel4 = WrapControlInPanel(topicPickerControl, string.Empty);
		panel4.Style.Add(HtmlTextWriterStyle.PaddingLeft, "19px");
		topicPickerValidator = new DelegateValidationControl();
		topicPickerValidator.ValidationCallback = TopicPickerValidationCallback;
		panel4.Controls.Add(topicPickerValidator);
		panel2.Controls.Add(WrapControlInPanel(useContextRadioButton, string.Empty));
		Panel panel5 = WrapControlInPanel(newTopicRadioButton, string.Empty);
		panel5.Controls.Add(panel4);
		panel2.Controls.Add(panel5);
		Literal literal2 = new Literal();
		literal2.Text = Resources.GetString("TermPropertyToolPart_PropertySelectionHeading");
		Panel panel6 = WrapControlInPanel(WrapControlInPanel(literal2, "UserSectionHead"), string.Empty);
		((Control)(object)this).Controls.Add(panel6);
		Panel panel7 = WrapControlInPanel(null, "UserControlGroup");
		panel6.Controls.Add(WrapControlInPanel(panel7, "UserSectionBody"));
		string groupName2 = panel6.ClientID + "_Property";
		renderNameRadioButton = CreateRadioButton(Resources.GetString("TermPropertyToolPart_Name"), groupName2);
		renderDescriptionRadioButton = CreateRadioButton(Resources.GetString("TermPropertyToolPart_Description"), groupName2);
		renderPathRadioButton = CreateRadioButton(Resources.GetString("TermPropertyToolPart_Path"), groupName2);
		renderIdRadioButton = CreateRadioButton(Resources.GetString("TermPropertyToolPart_Id"), groupName2);
		renderCustomPropertyRadioButton = CreateRadioButton(Resources.GetString("TermPropertyToolPart_CustomProperty"), groupName2);
		customPropertyKeyTextBox = new TextBox();
		customPropertyKeyTextBox.ToolTip = Resources.GetString("TermPropertyToolPart_CustomPropertyToolTip");
		Panel panel8 = WrapControlInPanel(customPropertyKeyTextBox, string.Empty);
		panel8.Style.Add(HtmlTextWriterStyle.PaddingLeft, "19px");
		panel7.Controls.Add(WrapControlInPanel(renderNameRadioButton, string.Empty));
		panel7.Controls.Add(WrapControlInPanel(renderDescriptionRadioButton, string.Empty));
		panel7.Controls.Add(WrapControlInPanel(renderPathRadioButton, string.Empty));
		panel7.Controls.Add(WrapControlInPanel(renderIdRadioButton, string.Empty));
		Panel panel9 = WrapControlInPanel(renderCustomPropertyRadioButton, string.Empty);
		panel9.Controls.Add(panel8);
		panel7.Controls.Add(panel9);
		((Control)this).CreateChildControls();
		customPropertyKeyTextBox.Attributes["onfocus"] = "document.getElementById('" + renderCustomPropertyRadioButton.ClientID + "').checked = true;";
		Guid termStoreId = Guid.Empty;
		Term configuredTerm = termPropertyWebPart.GetConfiguredTerm();
		if (configuredTerm != null)
		{
			termStoreId = configuredTerm.TermStore.Id;
		}
		else if (TermProperty.GetContextTerm() != null)
		{
			termStoreId = TermProperty.GetContextTerm().TermStore.Id;
		}
		else
		{
			TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Web, updateCache: false);
			if (taxonomySession.DefaultKeywordsTermStore != null)
			{
				termStoreId = taxonomySession.DefaultKeywordsTermStore.Id;
			}
		}
		TaxonomyContext.ConfigureContextControl(topicPickerControl, termStoreId, Guid.Empty);
		SetControlValues();
	}

	private static RadioButton CreateRadioButton(string text, string groupName)
	{
		RadioButton radioButton = new RadioButton();
		radioButton.Text = text;
		radioButton.GroupName = groupName;
		return radioButton;
	}

	private static Panel WrapControlInPanel(Control control, string cssClass)
	{
		Panel panel = new Panel();
		if (!string.IsNullOrEmpty(cssClass))
		{
			panel.CssClass = cssClass;
		}
		if (control != null)
		{
			panel.Controls.Add(control);
		}
		return panel;
	}

	private void SetControlValues()
	{
		Term term = termPropertyWebPart.GetConfiguredTerm();
		if (term != null)
		{
			newTopicRadioButton.Checked = true;
		}
		else
		{
			Term contextTerm = TermProperty.GetContextTerm();
			if (contextTerm != null && contextTerm.TermSet != null && contextTerm.TermSet.IsAvailableForTagging && contextTerm.IsAvailableForTagging)
			{
				term = contextTerm;
			}
			useContextRadioButton.Checked = true;
		}
		if (term != null)
		{
			List<Term> list = new List<Term>();
			list.Add(term);
			topicPickerControl.SetValidatedTerms(list, out var _);
		}
		string customPropertyKey = string.Empty;
		switch (TermProperty.ParseSupportedProperty(termPropertyWebPart.Property, out customPropertyKey))
		{
		case TermProperty.SupportedProperty.Description:
			renderDescriptionRadioButton.Checked = true;
			break;
		case TermProperty.SupportedProperty.Path:
			renderPathRadioButton.Checked = true;
			break;
		case TermProperty.SupportedProperty.ID:
			renderIdRadioButton.Checked = true;
			break;
		case TermProperty.SupportedProperty.CustomProperty:
			renderCustomPropertyRadioButton.Checked = true;
			break;
		default:
			renderNameRadioButton.Checked = true;
			break;
		}
		customPropertyKeyTextBox.Text = customPropertyKey;
	}

	private void TopicPickerValidationCallback(DelegateValidationControl validationControl)
	{
		if (newTopicRadioButton.Checked)
		{
			validationControl.IsValid = false;
			if (!string.IsNullOrEmpty(topicPickerControl.Text))
			{
				if (topicPickerControl.Validate(out var reason))
				{
					validationControl.IsValid = true;
				}
				else
				{
					validationControl.ErrorMessage = reason;
				}
			}
			else
			{
				validationControl.ErrorMessage = "A valid term must be selected.";
			}
		}
		else
		{
			validationControl.IsValid = true;
		}
	}
}
