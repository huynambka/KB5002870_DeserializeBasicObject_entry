using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class OdcFileNameEditor : FilterPropertyEditorControl<ScorecardFilterWebPart>
{
	private const string OdcSelectionTypeGroup = "OdcPickGroup";

	private RadioButton useWebPartForOdcRadioButton;

	private Panel odcFromWebPartPanel;

	private RadioButton enterOdcDirectlyRadioButton;

	private Panel odcFromPickerPanel;

	private DropDownList scorecardsDropDown;

	private DropDownList odcsDropDown;

	private AssetUrlSelector odcPicker;

	private CubeDef selectedCube;

	private bool triedToLoadCube;

	private KPIListWebPart selectedScorecard;

	private RequiredFieldValidator scorecardDropDownValidator;

	private RequiredFieldValidator odcDropDownValidator;

	private CustomValidator odcPickerValidator;

	public CubeDef SelectedCube
	{
		get
		{
			if (!triedToLoadCube && !string.IsNullOrEmpty(GetEffectiveSelectedOdcPath()))
			{
				triedToLoadCube = true;
				EnsureChildControls();
				if (PersistableSharePointUri.TryCreate(GetEffectiveSelectedOdcPath(), out var persistableUri))
				{
					KPIConsts.ODCData oDCData = null;
					try
					{
						try
						{
							oDCData = KPIHelper.GetODCData(persistableUri.AlternateAccessUrl.ToString());
							KPIHelper.OpenConnectionAndCube(oDCData, out var _, out selectedCube, remapSsoCredsExceptions: false);
						}
						catch (ArgumentException ex)
						{
							if (ex.InnerException != null && ex.InnerException is SecureStoreCredentialsNotFoundException)
							{
								throw ex.InnerException;
							}
							throw;
						}
					}
					catch (NullReferenceException)
					{
						selectedCube = null;
						throw;
					}
					catch (SEHException)
					{
						selectedCube = null;
						throw;
					}
					catch (Exception ex4)
					{
						ClearInfoMessages();
						AddInfoMessage(ex4.Message);
						Uri uri = null;
						SecureStoreCredentialsNotFoundException ex5 = (SecureStoreCredentialsNotFoundException)(object)((ex4 is SecureStoreCredentialsNotFoundException) ? ex4 : null);
						if (ex5 != null)
						{
							uri = ex5.CredentialManagementUrl;
						}
						else if (oDCData != null && oDCData.CredentialsMethod.Equals("Stored", StringComparison.OrdinalIgnoreCase))
						{
							try
							{
								ISecureStoreProvider obj = SecureStoreProviderFactory.Create();
								ISecureStoreProviderExtended val = (ISecureStoreProviderExtended)(object)((obj is ISecureStoreProviderExtended) ? obj : null);
								if (val != null)
								{
									ITargetApplicationDefinition targetApplication = val.GetTargetApplication(oDCData.SSOID);
									if (targetApplication != null)
									{
										uri = targetApplication.CredentialManagementUrl;
									}
								}
							}
							catch
							{
								uri = null;
							}
						}
						if (uri != null)
						{
							string message = SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2410), new object[1] { uri }));
							AddInfoMessage(message, encode: false);
						}
						selectedCube = null;
					}
				}
			}
			return selectedCube;
		}
	}

	public KPIListWebPart SelectedScorecard
	{
		get
		{
			if (selectedScorecard == null && useWebPartForOdcRadioButton.Checked)
			{
				EnsureChildControls();
				string selectedValue = scorecardsDropDown.SelectedValue;
				if (!string.IsNullOrEmpty(selectedValue))
				{
					Control control = base.WebPartManager.FindControl(selectedValue);
					selectedScorecard = control as KPIListWebPart;
				}
			}
			return selectedScorecard;
		}
	}

	public event EventHandler CubeChanged;

	public OdcFileNameEditor()
		: base(WCUtil.Text(htmlEncode: false, (LocStringId)2171))
	{
		base.DisableWhenConnected = true;
	}

	private string GetEffectiveSelectedOdcPath()
	{
		string result = string.Empty;
		if (useWebPartForOdcRadioButton.Checked)
		{
			if (odcsDropDown.SelectedIndex != -1)
			{
				result = odcsDropDown.SelectedValue;
			}
		}
		else
		{
			result = odcPicker.AssetUrl;
		}
		return result;
	}

	private void ResetSelectedCube()
	{
		triedToLoadCube = false;
		selectedCube = null;
	}

	protected void OnCubeChanged()
	{
		if (this.CubeChanged != null)
		{
			this.CubeChanged(this, null);
		}
	}

	public override void ApplyChanges()
	{
		EnsureChildControls();
		if (SelectedCube != (CubeDef)null)
		{
			base.AssociatedWebPart.OdcFileName = GetEffectiveSelectedOdcPath();
		}
	}

	public override void SyncChanges()
	{
		EnsureChildControls();
		string odcFileName = base.AssociatedWebPart.OdcFileName;
		if (!string.IsNullOrEmpty(odcFileName))
		{
			odcPicker.AssetUrl = odcFileName;
			enterOdcDirectlyRadioButton.Checked = true;
			useWebPartForOdcRadioButton.Checked = false;
		}
	}

	protected override void CreateChildControls()
	{
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Expected O, but got Unknown
		useWebPartForOdcRadioButton = new RadioButton();
		useWebPartForOdcRadioButton.ID = "scrb";
		useWebPartForOdcRadioButton.Text = SPHttpUtility.NoEncode(WCUtil.Text((LocStringId)2173));
		useWebPartForOdcRadioButton.GroupName = "OdcPickGroup";
		useWebPartForOdcRadioButton.Checked = true;
		useWebPartForOdcRadioButton.AutoPostBack = true;
		useWebPartForOdcRadioButton.CheckedChanged += delegate
		{
			ResetSelectedCube();
			OnCubeChanged();
		};
		Controls.Add(useWebPartForOdcRadioButton);
		odcFromWebPartPanel = new Panel();
		odcFromWebPartPanel.CssClass = "UserSectionBody";
		odcFromWebPartPanel.ID = "odcfromwp";
		Controls.Add(odcFromWebPartPanel);
		Label label = new Label();
		label.Text = SPHttpUtility.NoEncode(WCUtil.Text((LocStringId)2175));
		scorecardsDropDown = new DropDownList();
		scorecardsDropDown.ID = "ProvWebParts";
		scorecardsDropDown.AutoPostBack = true;
		scorecardsDropDown.SelectedIndexChanged += delegate
		{
			OnScorecardChanged();
		};
		scorecardsDropDown.Width = Unit.Pixel(176);
		scorecardsDropDown.Attributes.Add("ms-TlPnWiden", "true");
		odcFromWebPartPanel.Controls.Add(label);
		Panel panel = new Panel();
		panel.CssClass = "UserSectionBody";
		odcFromWebPartPanel.Controls.Add(panel);
		Panel panel2 = new Panel();
		odcFromWebPartPanel.Controls.Add(panel2);
		scorecardDropDownValidator = CustomPropertyEditorControlBase.CreateRequiredFieldValidator(scorecardsDropDown);
		panel2.Controls.Add(scorecardDropDownValidator);
		panel.Controls.Add(scorecardsDropDown);
		panel.Controls.Add(CustomPropertyEditorControlBase.CreateRequiredValueMarkerLabel());
		Label label2 = new Label();
		label2.Text = SPHttpUtility.NoEncode(WCUtil.Text((LocStringId)2172));
		odcFromWebPartPanel.Controls.Add(label2);
		Panel panel3 = new Panel();
		panel3.CssClass = "UserSectionBody";
		odcFromWebPartPanel.Controls.Add(panel3);
		odcsDropDown = new DropDownList();
		odcsDropDown.ID = "Odcs";
		odcsDropDown.AutoPostBack = true;
		odcsDropDown.Width = Unit.Pixel(176);
		odcsDropDown.Attributes.Add("ms-TlPnWiden", "true");
		odcsDropDown.SelectedIndexChanged += delegate
		{
			ResetSelectedCube();
			OnCubeChanged();
		};
		panel3.Controls.Add(odcsDropDown);
		panel3.Controls.Add(CustomPropertyEditorControlBase.CreateRequiredValueMarkerLabel());
		Panel panel4 = new Panel();
		odcFromWebPartPanel.Controls.Add(panel3);
		odcDropDownValidator = CustomPropertyEditorControlBase.CreateRequiredFieldValidator(odcsDropDown);
		panel4.Controls.Add(odcDropDownValidator);
		enterOdcDirectlyRadioButton = new RadioButton();
		enterOdcDirectlyRadioButton.ID = "lrb";
		enterOdcDirectlyRadioButton.Text = SPHttpUtility.NoEncode(WCUtil.Text((LocStringId)2174));
		enterOdcDirectlyRadioButton.GroupName = "OdcPickGroup";
		enterOdcDirectlyRadioButton.AutoPostBack = true;
		enterOdcDirectlyRadioButton.CheckedChanged += delegate
		{
			ResetSelectedCube();
			OnCubeChanged();
		};
		Controls.Add(enterOdcDirectlyRadioButton);
		odcFromPickerPanel = new Panel();
		odcFromPickerPanel.ID = "odcfrompicker";
		odcFromPickerPanel.CssClass = "UserSectionBody";
		Controls.Add(odcFromPickerPanel);
		Label label3 = new Label();
		label3.Text = SPHttpUtility.NoEncode(WCUtil.Text((LocStringId)2172));
		odcFromPickerPanel.Controls.Add(label3);
		Panel panel5 = new Panel();
		panel5.Attributes.Add("NOWRAP", string.Empty);
		panel5.CssClass = "UserSectionBody";
		odcFromPickerPanel.Controls.Add(panel5);
		odcPicker = new AssetUrlSelector();
		((Control)(object)odcPicker).ID = "odcPicker";
		odcPicker.ButtonType = ButtonType.Image;
		odcPicker.PickerButtonImage = "/_layouts/images/OdcPicker.gif";
		odcPicker.AutoPostBack = true;
		odcPicker.ValidateUrl = true;
		odcPicker.AllowExternalUrls = false;
		odcPicker.PickerTextBoxWidth = Unit.Pixel(176);
		((WebControl)(object)odcPicker).Attributes.Add("ms-TlPnWiden", "true");
		odcPicker.AssetUrlChanged += delegate
		{
			ResetSelectedCube();
			OnCubeChanged();
		};
		panel5.Controls.Add((Control)(object)odcPicker);
		panel5.Controls.Add(CustomPropertyEditorControlBase.CreateRequiredValueMarkerLabel());
		Panel panel6 = new Panel();
		odcFromPickerPanel.Controls.Add(panel6);
		odcPickerValidator = new CustomValidator();
		CustomPropertyEditorControlBase.ConfigureRequiredFieldValidator(odcPickerValidator);
		odcPickerValidator.ID = "odcVal";
		odcPickerValidator.ServerValidate += delegate(object source, ServerValidateEventArgs args)
		{
			args.IsValid = !string.IsNullOrEmpty(odcPicker.AssetUrl);
		};
		panel6.Controls.Add(odcPickerValidator);
		base.CreateChildControls();
	}

	private void OnScorecardChanged()
	{
		selectedScorecard = null;
		EnsureChildControls();
		odcsDropDown.Items.Clear();
		EnsureWebPartOdcFilesDropDownPopulated();
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (Enabled)
		{
			EnsureWebPartsDropDownPopulated();
			EnsureWebPartOdcFilesDropDownPopulated();
			scorecardsDropDown.Enabled = scorecardsDropDown.Items.Count > 1;
			odcsDropDown.Enabled = scorecardsDropDown.SelectedIndex > 0;
			RegisterOdcPanelScripts();
			string text = DashboardHelper.FindDataConnectionLibrary();
			if (!string.IsNullOrEmpty(text))
			{
				odcPicker.DefaultOpenLocationUrl = text;
				odcPicker.DefaultToLastUsedLocation = false;
			}
			bool flag = useWebPartForOdcRadioButton.Checked;
			odcDropDownValidator.Enabled = flag;
			scorecardDropDownValidator.Enabled = flag;
			odcPickerValidator.Enabled = !flag;
		}
		else
		{
			odcDropDownValidator.Enabled = false;
			scorecardDropDownValidator.Enabled = false;
			odcPickerValidator.Enabled = false;
		}
	}

	private void RegisterOdcPanelScripts()
	{
		EnsureChildControls();
		string text = ClientID + "tps";
		string text2 = "function " + ClientID + "_setDisabled(control, disabled)\r\n{\r\n    if(control.disabled!=null) control.disabled=disabled\r\n    for(var i=0;i<control.childNodes.length;i++)\r\n    {\r\n        var child=control.childNodes.item(i)\r\n        if(child.readOnly!=null) child.readOnly=disabled\r\n        " + ClientID + "_setDisabled(child,disabled)\r\n    }\r\n}          \r\n\r\nfunction " + text + "()\r\n{\r\n    var wprb = document.getElementById('" + useWebPartForOdcRadioButton.ClientID + "');\r\n    if (wprb != null)\r\n    {\r\n        var useWp = wprb.checked;\r\n\r\n        var ddPanel = document.getElementById('" + odcFromWebPartPanel.ClientID + "')\r\n        var pickerPanel = document.getElementById('" + odcFromPickerPanel.ClientID + "')\r\n        \r\n        if (ddPanel != null && pickerPanel != null)\r\n        {        \r\n            " + ClientID + "_setDisabled(ddPanel, !useWp)\r\n            " + ClientID + "_setDisabled(pickerPanel, useWp)\r\n        }\r\n    }\r\n}";
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "panelscripts", text2);
		useWebPartForOdcRadioButton.Attributes.Add("onclick", text + "();");
		enterOdcDirectlyRadioButton.Attributes.Add("onclick", text + "();");
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "panescriptsstartup", text + "();");
	}

	private void EnsureWebPartsDropDownPopulated()
	{
		DropDownList dropDownList = scorecardsDropDown;
		if (dropDownList.Items.Count != 0)
		{
			return;
		}
		dropDownList.Items.Clear();
		dropDownList.Items.Add(new ListItem(string.Empty));
		foreach (WebPart webPart in base.WebPartManager.WebParts)
		{
			if (webPart is KPIListWebPart kPIListWebPart)
			{
				dropDownList.Items.Add(new ListItem(((WebPart)(object)kPIListWebPart).DisplayTitle, ((Control)(object)kPIListWebPart).ID));
			}
		}
		bool flag = string.IsNullOrEmpty(odcPicker.AssetUrl) && scorecardsDropDown.Items.Count > 1;
		if (flag)
		{
			scorecardsDropDown.SelectedIndex = 1;
			OnScorecardChanged();
			if (odcsDropDown.Items.Count > 1)
			{
				odcsDropDown.SelectedIndex = 1;
			}
			else
			{
				flag = false;
			}
		}
		useWebPartForOdcRadioButton.Checked = flag;
		enterOdcDirectlyRadioButton.Checked = !flag;
	}

	private void EnsureWebPartOdcFilesDropDownPopulated()
	{
		EnsureChildControls();
		if (odcsDropDown.Items.Count != 0)
		{
			return;
		}
		KPIListWebPart kPIListWebPart = SelectedScorecard;
		if (kPIListWebPart == null)
		{
			return;
		}
		ICollection<string> allKpiOdcFiles = kPIListWebPart.GetAllKpiOdcFiles();
		if (allKpiOdcFiles == null)
		{
			return;
		}
		odcsDropDown.Items.Add(new ListItem(string.Empty));
		foreach (string item in allKpiOdcFiles)
		{
			string[] array = item.Split('\\', '/');
			string text = item;
			if (array.Length > 0)
			{
				text = array[checked(array.Length - 1)];
				int num = text.LastIndexOf('.');
				if (num > 0)
				{
					text = text.Substring(0, num);
				}
			}
			if (PersistableSharePointUri.TryCreate(text, out var persistableUri))
			{
				odcsDropDown.Items.Add(new ListItem(persistableUri.PersistableUrl.ToString(), item));
			}
		}
	}
}
