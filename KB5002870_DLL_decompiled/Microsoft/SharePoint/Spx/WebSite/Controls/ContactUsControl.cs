using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Spx.WebsiteCore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

[DefaultProperty("EmailTo")]
[ToolboxData("<{0}:ContactUsControl runat=\"server\" />")]
public class ContactUsControl : FloatableControl, INamingContainer
{
	private string emailTo;

	private string defaultEmailTo;

	private string cultureName;

	private TextBox fromAddress;

	private TextBox message;

	private TextBox firstName;

	private TextBox lastName;

	private TextBox phoneNumber;

	private Button submitButton;

	private Label responseMsg;

	private HtmlGenericControl submitContainer;

	private HtmlGenericControl thankYouContainer;

	[Category("Misc")]
	[DefaultValue("")]
	[Description("This attribute is required and must contain either a single email address or a comma seperated list of email addresses that will all recieve the message when the form is submitted. The list of email addresses may also be seperated using semicolons.")]
	[Localizable(false)]
	public string EmailTo
	{
		get
		{
			if (emailTo != null && emailTo.Length != 0)
			{
				return emailTo;
			}
			if (defaultEmailTo == null)
			{
				defaultEmailTo = PublicSite.GetProperty(SPContext.Current.Web, "OwnerEmailID");
				if (defaultEmailTo == null)
				{
					defaultEmailTo = string.Empty;
				}
			}
			return defaultEmailTo;
		}
		set
		{
			if (value != null)
			{
				value = value.Trim();
			}
			emailTo = value;
		}
	}

	[Category("Misc")]
	[DefaultValue("en-US")]
	[Description("A string representing the name for the culture that is used to identify the local and language in which to render results.  The default value for the property is \"en-US\".")]
	[Localizable(false)]
	public string CultureName
	{
		get
		{
			if (cultureName != null && cultureName.Length != 0)
			{
				return cultureName;
			}
			return SPContext.Current.Web.Locale.Name;
		}
		set
		{
			cultureName = value;
			if (cultureName != null)
			{
				cultureName = cultureName.Trim();
			}
		}
	}

	public override ControlCollection Controls
	{
		get
		{
			EnsureChildControls();
			return base.Controls;
		}
	}

	public ContactUsControl()
		: base(HtmlTextWriterTag.Span)
	{
	}

	public override void RenderBeginTag(HtmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		base.RenderBeginTag(writer);
		if (!Unit.Empty.Equals(Width) && !base.DesignMode && Page != null && Page.Request.Browser.Browser.Contains("Firefox"))
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, Width.ToString());
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
		}
	}

	public override void RenderEndTag(HtmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (!Unit.Empty.Equals(Width) && !base.DesignMode && Page != null && Page.Request.Browser.Browser.Contains("Firefox"))
		{
			writer.RenderEndTag();
		}
		base.RenderEndTag(writer);
	}

	public override void DataBind()
	{
		OnDataBinding(EventArgs.Empty);
		EnsureChildControls();
		DataBindChildren();
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (!base.DesignMode)
		{
			string text = Context.Request.Form[submitButton.UniqueID];
			if (text == null)
			{
				text = Context.Request.QueryString[submitButton.UniqueID];
			}
			if (text != null && text.Length != 0 && Page.IsValid)
			{
				submitContainer.Visible = false;
				thankYouContainer.Visible = true;
				if (!SendMessages())
				{
					responseMsg.Text = SPHttpUtility.NoEncode(FloatableControl.GetString("ContactUsControl.EmailFailed_Msg"));
				}
			}
		}
		base.OnPreRender(e);
	}

	protected override void CreateChildControls()
	{
		Table table = new Table();
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Style.Add(HtmlTextWriterStyle.Padding, "4px");
		tableRow.Cells.Add(tableCell);
		table.Style.Add(HtmlTextWriterStyle.Width, "100%");
		table.Rows.Add(tableRow);
		Controls.Add(table);
		thankYouContainer = new HtmlGenericControl("div");
		thankYouContainer.Visible = false;
		thankYouContainer.EnableViewState = false;
		tableCell.Controls.Add(thankYouContainer);
		responseMsg = new Label();
		responseMsg.EnableViewState = false;
		responseMsg.Text = SPHttpUtility.NoEncode(FloatableControl.GetString("ContactUsControl.EmailSent_Msg"));
		thankYouContainer.Controls.Add(responseMsg);
		thankYouContainer.Controls.Add(new LiteralControl("<div style=\"" + FloatableControl.GetString("ContactUsControl.BackBtnDiv_Style") + "\">"));
		Button button = new Button();
		button.ID = "Back";
		button.Text = FloatableControl.GetString("ContactUsControl.BackBtn.Text");
		button.Attributes.Add("style", FloatableControl.GetString("ContactUsControl.BackBtn_Style"));
		button.CausesValidation = false;
		button.EnableViewState = false;
		if (!base.DesignMode)
		{
			button.OnClientClick = "var marker = '#ThankYou'; var form = window.document.getElementById('" + Page.Form.UniqueID + "'); if ((form != null) && (form.action.indexOf(marker) != -1)) {form.action = form.action.substring(0, form.action.indexOf(marker)) + form.action.substring(form.action.indexOf(marker)+marker.length); }";
		}
		thankYouContainer.Controls.Add(button);
		thankYouContainer.Controls.Add(new LiteralControl("</div>"));
		submitContainer = new HtmlGenericControl("div");
		submitContainer.EnableViewState = false;
		tableCell.Controls.Add(submitContainer);
		PlaceHolder placeHolder = new PlaceHolder();
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("label");
		Label label = new Label();
		label.EnableViewState = false;
		label.Text = SPHttpUtility.NoEncode(FloatableControl.GetString("ContactUsControl.FirstName_Label"));
		htmlGenericControl.Controls.Add(label);
		placeHolder.Controls.Add(htmlGenericControl);
		if (!base.DesignMode)
		{
			RequiredFieldValidator requiredFieldValidator = new RequiredFieldValidator();
			requiredFieldValidator.ControlToValidate = "firstName";
			requiredFieldValidator.ValidationGroup = UniqueID;
			requiredFieldValidator.Display = ValidatorDisplay.None;
			requiredFieldValidator.ErrorMessage = FloatableControl.GetString("ContactUsControl.ErrorSummary.FirstNameFieldRequired");
			requiredFieldValidator.SetFocusOnError = true;
			requiredFieldValidator.EnableClientScript = true;
			requiredFieldValidator.EnableViewState = false;
			placeHolder.Controls.Add(requiredFieldValidator);
		}
		placeHolder.Controls.Add(new LiteralControl("<br />"));
		firstName = new TextBox();
		firstName.ID = "firstName";
		firstName.MaxLength = 200;
		firstName.Width = new Unit(100.0, UnitType.Percentage);
		firstName.EnableViewState = false;
		placeHolder.Controls.Add(firstName);
		PlaceHolder placeHolder2 = new PlaceHolder();
		HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("label");
		Label label2 = new Label();
		label2.EnableViewState = false;
		label2.Text = SPHttpUtility.NoEncode(FloatableControl.GetString("ContactUsControl.LastName_Label"));
		htmlGenericControl2.Controls.Add(label2);
		placeHolder2.Controls.Add(htmlGenericControl2);
		if (!base.DesignMode)
		{
			RequiredFieldValidator requiredFieldValidator2 = new RequiredFieldValidator();
			requiredFieldValidator2.ControlToValidate = "lastName";
			requiredFieldValidator2.ValidationGroup = UniqueID;
			requiredFieldValidator2.Display = ValidatorDisplay.None;
			requiredFieldValidator2.ErrorMessage = FloatableControl.GetString("ContactUsControl.ErrorSummary.LastNameFieldRequired");
			requiredFieldValidator2.SetFocusOnError = true;
			requiredFieldValidator2.EnableClientScript = true;
			requiredFieldValidator2.EnableViewState = false;
			placeHolder2.Controls.Add(requiredFieldValidator2);
		}
		placeHolder2.Controls.Add(new LiteralControl("<br />"));
		lastName = new TextBox();
		lastName.ID = "lastName";
		lastName.MaxLength = 200;
		lastName.Width = new Unit(100.0, UnitType.Percentage);
		lastName.EnableViewState = false;
		placeHolder2.Controls.Add(lastName);
		if (string.Compare(CultureName, "ja-JP", StringComparison.OrdinalIgnoreCase) == 0)
		{
			submitContainer.Controls.Add(placeHolder2);
			submitContainer.Controls.Add(new LiteralControl("<br />"));
			submitContainer.Controls.Add(placeHolder);
		}
		else
		{
			submitContainer.Controls.Add(placeHolder);
			submitContainer.Controls.Add(new LiteralControl("<br />"));
			submitContainer.Controls.Add(placeHolder2);
		}
		HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl("label");
		Label label3 = new Label();
		label3.EnableViewState = false;
		label3.Text = SPHttpUtility.NoEncode(FloatableControl.GetString("ContactUsControl.Address_Label"));
		htmlGenericControl3.Controls.Add(label3);
		submitContainer.Controls.Add(htmlGenericControl3);
		if (!base.DesignMode)
		{
			RequiredFieldValidator requiredFieldValidator3 = new RequiredFieldValidator();
			requiredFieldValidator3.ControlToValidate = "Address";
			requiredFieldValidator3.ValidationGroup = UniqueID;
			requiredFieldValidator3.Display = ValidatorDisplay.None;
			requiredFieldValidator3.ErrorMessage = FloatableControl.GetString("ContactUsControl.ErrorSummary.FromFieldRequired");
			requiredFieldValidator3.SetFocusOnError = true;
			requiredFieldValidator3.EnableClientScript = true;
			requiredFieldValidator3.EnableViewState = false;
			submitContainer.Controls.Add(requiredFieldValidator3);
			RegularExpressionValidator regularExpressionValidator = new RegularExpressionValidator();
			regularExpressionValidator.ControlToValidate = "Address";
			regularExpressionValidator.ValidationGroup = UniqueID;
			regularExpressionValidator.Display = ValidatorDisplay.None;
			regularExpressionValidator.ValidationExpression = "^([0-9a-zA-Z]+[-._+&])*[0-9a-zA-Z]+@([-0-9a-zA-Z]+[.])+[a-zA-Z]{2,6}$";
			regularExpressionValidator.ErrorMessage = FloatableControl.GetString("ContactUsControl.ErrorSummary.FromFieldInvalid");
			regularExpressionValidator.SetFocusOnError = true;
			regularExpressionValidator.EnableClientScript = true;
			regularExpressionValidator.EnableViewState = false;
			submitContainer.Controls.Add(regularExpressionValidator);
		}
		submitContainer.Controls.Add(new LiteralControl("<br />"));
		fromAddress = new TextBox();
		fromAddress.ID = "Address";
		fromAddress.MaxLength = 200;
		fromAddress.Width = new Unit(100.0, UnitType.Percentage);
		fromAddress.EnableViewState = false;
		submitContainer.Controls.Add(fromAddress);
		submitContainer.Controls.Add(new LiteralControl("<br />"));
		HtmlGenericControl htmlGenericControl4 = new HtmlGenericControl("label");
		Label label4 = new Label();
		label4.EnableViewState = false;
		label4.Text = SPHttpUtility.NoEncode(FloatableControl.GetString("ContactUsControl.PhoneNumber_Label"));
		htmlGenericControl4.Controls.Add(label4);
		submitContainer.Controls.Add(htmlGenericControl4);
		phoneNumber = new TextBox();
		phoneNumber.ID = "PhoneNumber";
		phoneNumber.MaxLength = 200;
		phoneNumber.Width = new Unit(100.0, UnitType.Percentage);
		phoneNumber.EnableViewState = false;
		submitContainer.Controls.Add(phoneNumber);
		submitContainer.Controls.Add(new LiteralControl("<br />"));
		HtmlGenericControl htmlGenericControl5 = new HtmlGenericControl("label");
		Label label5 = new Label();
		label5.EnableViewState = false;
		label5.Text = SPHttpUtility.NoEncode(FloatableControl.GetString("ContactUsControl.Message_Label"));
		htmlGenericControl5.Controls.Add(label5);
		submitContainer.Controls.Add(htmlGenericControl5);
		if (!base.DesignMode)
		{
			RequiredFieldValidator requiredFieldValidator4 = new RequiredFieldValidator();
			requiredFieldValidator4.ControlToValidate = "Msg";
			requiredFieldValidator4.ValidationGroup = UniqueID;
			requiredFieldValidator4.Display = ValidatorDisplay.None;
			requiredFieldValidator4.ErrorMessage = FloatableControl.GetString("ContactUsControl.ErrorSummary.MsgFieldRequired");
			requiredFieldValidator4.SetFocusOnError = true;
			requiredFieldValidator4.EnableClientScript = true;
			requiredFieldValidator4.EnableViewState = false;
			submitContainer.Controls.Add(requiredFieldValidator4);
		}
		submitContainer.Controls.Add(new LiteralControl("<br />"));
		message = new TextBox();
		message.ID = "Msg";
		message.TextMode = TextBoxMode.MultiLine;
		message.MaxLength = 1000;
		message.Height = new Unit(150.0, UnitType.Pixel);
		message.Width = new Unit(100.0, UnitType.Percentage);
		message.EnableViewState = false;
		submitContainer.Controls.Add(message);
		submitContainer.Controls.Add(new LiteralControl("<br />"));
		htmlGenericControl.Attributes.Add("for", firstName.ClientID);
		htmlGenericControl2.Attributes.Add("for", lastName.ClientID);
		htmlGenericControl3.Attributes.Add("for", fromAddress.ClientID);
		htmlGenericControl4.Attributes.Add("for", phoneNumber.ClientID);
		htmlGenericControl5.Attributes.Add("for", message.ClientID);
		submitContainer.Controls.Add(new LiteralControl("<div style=\"" + FloatableControl.GetString("ContactUsControl.SubmitBtnDiv_Style") + "\">"));
		submitButton = new Button();
		submitButton.ID = "Submit";
		submitButton.CausesValidation = true;
		submitButton.ValidationGroup = UniqueID;
		submitButton.EnableViewState = false;
		submitButton.Text = FloatableControl.GetString("ContactUsControl.SubmitBtn_Text");
		submitButton.Attributes.Add("style", FloatableControl.GetString("ContactUsControl.SubmitBtn_Style"));
		submitButton.Attributes.Add("title", FloatableControl.GetString("ContactUsControl.SubmitBtn_Text"));
		submitContainer.Controls.Add(submitButton);
		if (!base.DesignMode)
		{
			submitButton.OnClientClick = "var marker = '#ThankYou'; var form = window.document.getElementById('" + Page.Form.UniqueID + "'); if ((form != null) && (form.action.indexOf(marker) == -1)) {if (form.action.indexOf('?') == -1) {form.action=form.action+marker;} else {form.action=form.action.substring(0, form.action.indexOf('?')) + marker + form.action.substring(form.action.indexOf('?'))}}";
		}
		submitContainer.Controls.Add(new LiteralControl("</div>"));
		if (!base.DesignMode)
		{
			ValidationSummary validationSummary = new ValidationSummary();
			validationSummary.ID = "ErrorSummary";
			validationSummary.ValidationGroup = UniqueID;
			validationSummary.HeaderText = FloatableControl.GetString("ContactUsControl.ErrorSummary.Header");
			validationSummary.ShowMessageBox = true;
			validationSummary.ShowSummary = false;
			validationSummary.EnableViewState = false;
			submitContainer.Controls.Add(validationSummary);
		}
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		base.AddAttributesToRender(writer);
		if (Unit.Empty.Equals(Width))
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "block");
		}
		else if (!base.DesignMode && Page != null && Page.Request.Browser.Browser.Contains("Firefox"))
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "-moz-inline-box");
			writer.AddStyleAttribute(HtmlTextWriterStyle.VerticalAlign, "text-bottom");
		}
		else
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "inline-block");
		}
	}

	protected virtual void RecreateChildControls()
	{
		base.ChildControlsCreated = false;
		EnsureChildControls();
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (base.DesignMode)
		{
			EnsureChildControls();
		}
		base.Render(writer);
	}

	private bool SendMessages()
	{
		//IL_01d0: Expected O, but got Unknown
		SPOutboundMailServiceInstance outboundMailServiceInstance = ((SPWebApplication)SPAdministrationWebApplication.Local).OutboundMailServiceInstance;
		if ((SPPersistedObject)(object)outboundMailServiceInstance == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Unexpected, "ContactUsControl.SendMessages: SPOutboundMailServiceInstance is null");
			return false;
		}
		if (string.IsNullOrEmpty(((SPServiceInstance)outboundMailServiceInstance).Server.Address))
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Unexpected, "ContactUsControl.SendMessages: SMTP Server not specified");
			return false;
		}
		ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Verbose, "ContactUsControl.SendMessages: Current SMTP Server: {0}", ((SPServiceInstance)outboundMailServiceInstance).Server.Address);
		bool flag = true;
		fromAddress.Text = fromAddress.Text.Trim();
		try
		{
			if (EmailTo == null || EmailTo.Length == 0)
			{
				ULS.SendTraceTag(1731737654u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, "ContactUsControl: SendMessages. Error Destination e-mail address is missing.");
				return false;
			}
			string[] array = EmailTo.Split(',', ';');
			for (int i = 0; i < array.Length; i++)
			{
				StringDictionary stringDictionary = new StringDictionary();
				stringDictionary.Add("To", array[i].Trim());
				stringDictionary.Add("From", "ContactUs@email.microsoftonline.com");
				stringDictionary.Add("Reply-To", fromAddress.Text);
				string value = string.Format(CultureInfo.CurrentUICulture, FloatableControl.GetString("ContactUsControl.EmailSubject"), new object[2] { firstName.Text, lastName.Text });
				stringDictionary.Add("Subject", value);
				stringDictionary.Add("Content-Type", "text/html; charset=utf-8");
				flag = SPUtility.SendEmail(SPContext.Current.Web, stringDictionary, GetEmailBody());
				if (!flag)
				{
					ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.High, "ContactUsControl.SendMessages: SPUtility.SendEmail returned FAIL.");
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(1731737655u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, "ContactUsControl: SendMessages. Error Sending message failed. {0}", ex2);
			flag = false;
		}
		return flag;
	}

	private string GetEmailBody()
	{
		string text = FloatableControl.GetString("ContactUsControl.EmailBody.Intro");
		text = text + "<br/><br/><div style=\"border:solid 1px black;padding:2px;\"><blockquote>" + GetEmailBodyMessage() + "</blockquote></div><br/>";
		return text + "<br/><br/>";
	}

	private string GetEmailBodyMessage()
	{
		string text = string.Format(CultureInfo.CurrentUICulture, FloatableControl.GetString("ContactUsControl.From"), new object[2]
		{
			HttpUtility.HtmlEncode(firstName.Text),
			HttpUtility.HtmlEncode(lastName.Text)
		}) + "<br/>";
		if (phoneNumber.Text != null && phoneNumber.Text.Length > 0)
		{
			text = text + string.Format(CultureInfo.CurrentUICulture, FloatableControl.GetString("ContactUsControl.Phone"), new object[1] { HttpUtility.HtmlEncode(phoneNumber.Text) }) + "<br/>";
		}
		text = text + string.Format(CultureInfo.CurrentUICulture, FloatableControl.GetString("ContactUsControl.Email"), new object[1] { HttpUtility.HtmlEncode(fromAddress.Text) }) + "<br/>";
		string text2 = "<br/>" + HttpUtility.HtmlEncode(message.Text).Replace("\r\n", "<br />").Replace("\r", "<br />")
			.Replace("\n", "<br />");
		return text + string.Format(CultureInfo.CurrentUICulture, FloatableControl.GetString("ContactUsControl.Message"), new object[1] { text2 });
	}
}
