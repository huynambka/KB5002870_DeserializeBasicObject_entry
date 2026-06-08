using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Db;
using Microsoft.SharePoint.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;
using Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.ApplicationPages.TenantAdministration;

public class BDCLobSettings : BDCItems
{
	protected Label LabelErrorMessage;

	protected Table EditablePropertyTable;

	protected EncodedLiteral BDCSettingPageTitle;

	protected EncodedLiteral BDCSettingPageDescription;

	protected EncodedLiteral NoAdministrablePropertyLiteral;

	protected ButtonSection PageButtonSection;

	protected InputFormSection AdministrablePropertySection;

	protected HtmlInputHidden HdHoursAndMinutes;

	protected Button BtnOK;

	private ArrayList configurablePropertiesArray;

	private ArrayList controlList;

	private Dictionary<string, object> propertyNameValuePairs;

	private List<string> errorProperties;

	private string pageToRedirectOnCancelAndOK;

	private LobSystem currentLobSystem;

	private LobSystemInstance currentLobSystemInstance;

	private string dateTimeControlClientIDs;

	private DateOptions dateParser;

	private SPRegionalSettings regionalSettings;

	protected ArrayList ConfigurablePropertiesArray
	{
		get
		{
			if (configurablePropertiesArray == null)
			{
				configurablePropertiesArray = new ArrayList();
			}
			return configurablePropertiesArray;
		}
	}

	protected ArrayList ControlList
	{
		get
		{
			if (controlList == null)
			{
				controlList = new ArrayList();
			}
			return controlList;
		}
	}

	protected Dictionary<string, object> PropertyNameValuePairs
	{
		get
		{
			if (propertyNameValuePairs == null)
			{
				propertyNameValuePairs = new Dictionary<string, object>();
			}
			return propertyNameValuePairs;
		}
	}

	protected List<string> ErrorProperties
	{
		get
		{
			if (errorProperties == null)
			{
				errorProperties = new List<string>();
			}
			return errorProperties;
		}
	}

	public override string PageToRedirectOnCancel
	{
		get
		{
			if (string.IsNullOrEmpty(pageToRedirectOnCancelAndOK))
			{
				if (IsLobSystemInstanceSetting)
				{
					pageToRedirectOnCancelAndOK = string.Format(CultureInfo.InvariantCulture, "TA_ViewBDCLobSystemInstances.aspx?LobName={0}", new object[1] { base.LobNameUrlKeyValue });
				}
				else
				{
					pageToRedirectOnCancelAndOK = "TA_ViewBDCLobSystems.aspx";
				}
			}
			return pageToRedirectOnCancelAndOK;
		}
	}

	private SPRegionalSettings RegionalSettings
	{
		get
		{
			if (regionalSettings == null)
			{
				regionalSettings = SPContext.Current.Web.RegionalSettings;
			}
			return regionalSettings;
		}
	}

	private DateOptions DateParser
	{
		get
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected O, but got Unknown
			if (dateParser == null)
			{
				SPRegionalSettings val = SPContext.Current.Web.RegionalSettings;
				dateParser = new DateOptions(CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture), (SPCalendarType)1, val.WorkDays.ToString(CultureInfo.InvariantCulture), val.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture), val.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), GetTimeSpanFromTimeZone(val.TimeZone).ToString(), (string)null);
			}
			return dateParser;
		}
	}

	private LobSystem CurrentLobSystem
	{
		get
		{
			if (currentLobSystem == null)
			{
				if (base.AdminCatalog == null)
				{
					throw new ArgumentException(SPResource.GetString("BDC_AdminCatalogIsNull", new object[0]));
				}
				currentLobSystem = base.AdminCatalog.GetLobSystem(base.LobName);
			}
			return currentLobSystem;
		}
	}

	private LobSystemInstance CurrentLobSystemInstance
	{
		get
		{
			if (currentLobSystemInstance == null)
			{
				if (CurrentLobSystem == null)
				{
					throw new InvalidOperationException();
				}
				foreach (LobSystemInstance lobSystemInstance in CurrentLobSystem.LobSystemInstances)
				{
					if (((MetadataObject)lobSystemInstance).Name.Equals(base.LobInstanceName, StringComparison.Ordinal))
					{
						currentLobSystemInstance = lobSystemInstance;
						break;
					}
				}
			}
			return currentLobSystemInstance;
		}
	}

	private bool IsLobSystemInstanceSetting => !string.IsNullOrEmpty(base.LobInstanceName);

	private MetadataObject CurrentMetadataObject
	{
		get
		{
			if (IsLobSystemInstanceSetting)
			{
				return (MetadataObject)(object)CurrentLobSystemInstance;
			}
			return (MetadataObject)(object)CurrentLobSystem;
		}
	}

	protected ArrayList ConfigurableProperties
	{
		get
		{
			return ((Control)(object)this).ViewState["ConfigurableProperties"] as ArrayList;
		}
		set
		{
			((Control)(object)this).ViewState["ConfigurableProperties"] = value;
		}
	}

	protected bool IsODBC
	{
		get
		{
			if (((Control)(object)this).ViewState["IsODBC"] == null)
			{
				return false;
			}
			return (bool)((Control)(object)this).ViewState["IsODBC"];
		}
		set
		{
			((Control)(object)this).ViewState["IsODBC"] = value;
		}
	}

	protected string CurrentMetadataObjectName => SPEncode.HtmlEncode(BDCBasePage.GetDisplayName(CurrentMetadataObject));

	protected string DateTimeControlClientIDs => dateTimeControlClientIDs;

	protected override void OnLoad(EventArgs args)
	{
		try
		{
			if (!((Control)(object)this).Page.IsPostBack)
			{
				if (CurrentLobSystem == null)
				{
					ULS.SendTraceTag(1667659825u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)10, "LOB system " + base.LobName + " was not found.");
					throw new ArgumentException(SPResource.GetString("BDC_LobSystemNotFound", new object[0]));
				}
				if (!((AccessControlledMetadataObject)CurrentLobSystem).GetAccessControlList().AccessCheck((BdcRights)2))
				{
					SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
				}
			}
			if (!IsLobSystemInstanceSetting)
			{
				((Literal)(object)BDCSettingPageTitle).Text = SPHttpUtility.NoEncode(SPResource.GetString("BDC_LobSystemSettingPageTitle", new object[0]));
				((Literal)(object)BDCSettingPageDescription).Text = SPHttpUtility.NoEncode(SPResource.GetString("BDC_LobSystemSettingPageDescription", new object[0]));
			}
			base.OnLoad(args);
			if (((Control)(object)this).Page.IsPostBack)
			{
				ConfigureRibbon();
			}
		}
		catch (CommunicationException e)
		{
			BDCBasePage.LogException(e, "BDCLobSystemSettings.OnLoad");
			RedirectToErrorPage(SPResource.GetString("BDC_ServiceInternalError", new object[0]));
		}
		catch (Exception ex)
		{
			if (!(ex is ThreadAbortException))
			{
				BDCBasePage.LogException(ex, "BDCLobSystemIntanceSettings.OnLoad");
				RedirectToErrorPage(ex.Message);
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		base.OnPreRender(e);
		if (ribbon != null)
		{
			((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.ApplicationManagement.DeleteModel");
			((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.ApplicationManagement.ExportModel");
			((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.PermissionManagement.SetPermissions");
			((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.ApplicationManagement");
			((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.ActionManagement");
			((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.PermissionManagement.AssignAdmins");
		}
		SetInitialViewName(SPResource.GetString("BDC_Ribbon_SelectView", new object[0]));
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder(200);
		for (int i = 0; i < ControlList.Count; i++)
		{
			if (ControlList[i] is WebControl)
			{
				((SerializableAdministrableProperty)ConfigurablePropertiesArray[i]).UniqueID = ((WebControl)ControlList[i]).UniqueID;
			}
			else if (ControlList[i] is DateTimeControl)
			{
				DateTimeControl val = (DateTimeControl)ControlList[i];
				((SerializableAdministrableProperty)ConfigurablePropertiesArray[i]).UniqueID = ((Control)(object)val).UniqueID;
				((SerializableAdministrableProperty)ConfigurablePropertiesArray[i]).ControlID = ((Control)(object)val).ID;
				if (!flag)
				{
					stringBuilder.Append(",");
				}
				else
				{
					flag = false;
				}
				stringBuilder.Append(((Control)(object)val).ClientID);
				stringBuilder.Append("_");
				stringBuilder.Append(((Control)(object)val).ID);
			}
		}
		dateTimeControlClientIDs = stringBuilder.ToString();
		ConfigurableProperties = ConfigurablePropertiesArray;
	}

	protected override void ConfigureRibbon()
	{
		enableRibbonCommands.Add("BDCAdminTab", base.FoundServiceApp);
		enableRibbonCommands.Add("BDCManageApplicationModels", base.FoundServiceApp);
		enableRibbonCommands.Add("BDCManagePermissions", base.FoundServiceApp);
		enableRibbonCommands.Add("BDCImportModel", value: true);
		enableRibbonCommands.Add("BDCDeleteModel", value: false);
		enableRibbonCommands.Add("BDCExportModel", value: false);
		enableRibbonCommands.Add("BDCSetPermissons", value: false);
		enableRibbonCommands.Add("BDCAssignAdmins", value: true);
		enableRibbonCommands.Add("BDCManageViews", base.FoundServiceApp);
		enableRibbonCommands.Add("BDCSelectView", base.FoundServiceApp);
		enableRibbonCommands.Add("ViewSelectionMenuOpen", base.FoundServiceApp);
		enableRibbonCommands.Add("ViewSelectionMenuClose", base.FoundServiceApp);
		enableRibbonCommands.Add("ViewApplicationModels", base.FoundServiceApp);
		enableRibbonCommands.Add("ViewLobSystems", base.FoundServiceApp);
		enableRibbonCommands.Add("ViewEntities", base.FoundServiceApp);
	}

	protected override void InitializeGridView()
	{
		//IL_08a9: Expected O, but got Unknown
		//IL_0a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a39: Expected O, but got Unknown
		//IL_0739: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Expected O, but got Unknown
		IList<AdministrableProperty> list = null;
		list = ((!IsLobSystemInstanceSetting) ? CurrentLobSystem.GetConfigurableProperties : CurrentLobSystemInstance.GetConfigurableProperties);
		if (list.Count == 0)
		{
			((Control)(object)AdministrablePropertySection).Visible = false;
			PageButtonSection.ShowStandardCancelButton = false;
			((Control)(object)NoAdministrablePropertyLiteral).Visible = true;
			return;
		}
		((Control)(object)NoAdministrablePropertyLiteral).Visible = false;
		int num = 0;
		object obj = null;
		Type type = null;
		foreach (AdministrableProperty item in list)
		{
			WebControl webControl = null;
			DateTimeControl val = null;
			Type displayType = item.DisplayType;
			try
			{
				Property val2 = BDCAdminHelper.FindProperty(item.PropertyName, CurrentMetadataObject);
				if (displayType == typeof(string))
				{
					TextBox textBox = new TextBox();
					webControl = textBox;
					textBox.MaxLength = 8000;
					if (!((Page)(object)this).IsPostBack)
					{
						if (val2 != null && item.PropertyType == val2.Value.GetType())
						{
							if (item.PropertyType == typeof(string))
							{
								textBox.Text = val2.Value as string;
							}
							else
							{
								textBox.Text = Convert.ChangeType(val2.Value, typeof(string), CultureInfo.CurrentUICulture) as string;
							}
						}
					}
					else if (PropertyNameValuePairs.ContainsKey(item.PropertyName))
					{
						obj = PropertyNameValuePairs[item.PropertyName];
						if (obj != null)
						{
							type = obj.GetType();
							if (type == typeof(string))
							{
								textBox.Text = obj as string;
							}
							else
							{
								textBox.Text = Convert.ChangeType(obj, typeof(string), CultureInfo.CurrentUICulture) as string;
							}
						}
					}
				}
				else if (displayType == typeof(bool))
				{
					CheckBox checkBox = new CheckBox();
					webControl = checkBox;
					if (!((Page)(object)this).IsPostBack)
					{
						if (val2 != null && item.PropertyType == val2.Value.GetType())
						{
							if (item.PropertyType == typeof(string))
							{
								if (val2.Value is string value)
								{
									checkBox.Checked = bool.Parse(value);
								}
							}
							else if (item.PropertyType == typeof(bool))
							{
								checkBox.Checked = (bool)val2.Value;
							}
						}
					}
					else if (PropertyNameValuePairs.ContainsKey(item.PropertyName))
					{
						obj = PropertyNameValuePairs[item.PropertyName];
						if (obj != null)
						{
							type = obj.GetType();
							if (type == typeof(string))
							{
								checkBox.Checked = bool.Parse(obj as string);
							}
							else if (type == typeof(bool))
							{
								checkBox.Checked = (bool)obj;
							}
						}
					}
				}
				else if (IsNumberOrUriType(displayType))
				{
					TextBox textBox2 = new TextBox();
					webControl = textBox2;
					if (!((Page)(object)this).IsPostBack)
					{
						if (val2 != null && item.PropertyType == val2.Value.GetType())
						{
							if (displayType == typeof(Uri))
							{
								if (item.PropertyType == typeof(string))
								{
									textBox2.Text = val2.Value as string;
								}
								else if (item.PropertyType == typeof(Uri))
								{
									textBox2.Text = ((Uri)val2.Value).ToString();
								}
								else
								{
									textBox2.Text = Convert.ChangeType(val2.Value, displayType, CultureInfo.CurrentUICulture).ToString();
								}
							}
							else
							{
								textBox2.Text = Convert.ChangeType(val2.Value, displayType, CultureInfo.CurrentUICulture).ToString();
							}
						}
					}
					else if (PropertyNameValuePairs.ContainsKey(item.PropertyName))
					{
						obj = PropertyNameValuePairs[item.PropertyName];
						if (obj != null)
						{
							textBox2.Text = obj.ToString();
						}
					}
				}
				else if (displayType.IsEnum)
				{
					webControl = new DropDownList();
					DropDownList dropDownList = (DropDownList)webControl;
					string[] names = Enum.GetNames(item.DisplayType);
					ListItem listItem = null;
					if (IsSupportedAuthenticationModeType(displayType))
					{
						string[] array = names;
						foreach (string text in array)
						{
							if (text.Equals("PassThrough", StringComparison.OrdinalIgnoreCase))
							{
								listItem = new ListItem(SPResource.GetString("BDC_AuthModePassThrough", new object[0]), text);
								dropDownList.Items.Add(listItem);
							}
							else if (text.Equals("RdbCredentials", StringComparison.OrdinalIgnoreCase) || text.Equals("Credentials", StringComparison.OrdinalIgnoreCase))
							{
								listItem = new ListItem(SPResource.GetString("BDC_AuthModeRdbCredentials", new object[0]), text);
								dropDownList.Items.Add(listItem);
							}
							else if (text.Equals("DigestCredentials", StringComparison.OrdinalIgnoreCase))
							{
								listItem = new ListItem(SPResource.GetString("BDC_AuthModeDigestCredentials", new object[0]), text);
								dropDownList.Items.Add(listItem);
							}
							else if (text.Equals("WindowsCredentials", StringComparison.OrdinalIgnoreCase))
							{
								listItem = new ListItem(SPResource.GetString("BDC_AuthModeWindowsCredentials", new object[0]), text);
								dropDownList.Items.Add(listItem);
							}
						}
					}
					else
					{
						string[] array2 = names;
						foreach (string text2 in array2)
						{
							listItem = new ListItem(text2, text2);
							dropDownList.Items.Add(listItem);
						}
						if (displayType == typeof(DbAccessProvider))
						{
							string text3 = val2.Value as string;
							IsODBC = text3.Equals("Odbc", StringComparison.OrdinalIgnoreCase);
							webControl.Enabled = false;
						}
					}
					if (!((Page)(object)this).IsPostBack)
					{
						if (val2 != null && item.PropertyType == val2.Value.GetType())
						{
							dropDownList.SelectedValue = GetSelectedValue(val2.Value as string, names);
						}
					}
					else if (PropertyNameValuePairs.ContainsKey(item.PropertyName))
					{
						obj = PropertyNameValuePairs[item.PropertyName];
						if (obj != null && obj.GetType() == typeof(string))
						{
							dropDownList.SelectedValue = obj as string;
						}
					}
					else if (displayType == typeof(DbAccessProvider) && val2 != null && item.PropertyType == val2.Value.GetType())
					{
						dropDownList.SelectedValue = val2.Value as string;
					}
				}
				else if (displayType == typeof(DateTime))
				{
					val = new DateTimeControl();
					val.LocaleId = CultureInfo.CurrentUICulture.LCID;
					val.UseTimeZoneAdjustment = true;
					if (!((Page)(object)this).IsPostBack)
					{
						if (val2 != null && item.PropertyType == val2.Value.GetType())
						{
							if (item.PropertyType == typeof(string))
							{
								val.SelectedDate = DateTime.Parse((string)val2.Value, CultureInfo.InvariantCulture);
							}
							else if (item.PropertyType == typeof(DateTime))
							{
								val.SelectedDate = (DateTime)val2.Value;
							}
							else if (item.PropertyType == typeof(long))
							{
								val.SelectedDate = new DateTime((long)val2.Value);
							}
						}
					}
					else if (PropertyNameValuePairs.ContainsKey(item.PropertyName))
					{
						obj = PropertyNameValuePairs[item.PropertyName];
						if (obj != null)
						{
							type = obj.GetType();
							if (type == typeof(string))
							{
								val.SelectedDate = DateTime.Parse(obj as string, CultureInfo.CurrentUICulture);
							}
							else if (type == typeof(DateTime))
							{
								val.SelectedDate = (DateTime)obj;
							}
						}
					}
				}
			}
			catch (BdcException ex)
			{
				BdcException ex2 = ex;
				ULS.SendTraceTag(1667659826u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)20, "Error occured while retrieving LOB settings: {0}", new object[1] { ((Exception)(object)ex2).Message });
			}
			catch (UriFormatException ex3)
			{
				ULS.SendTraceTag(1667659827u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)20, "Invalid Uri found while retrieving LOB settings. {0}", new object[1] { ex3.Message });
			}
			catch (InvalidCastException ex4)
			{
				ULS.SendTraceTag(1667659828u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)20, "Invalid cast occured while retrieving LOB settings. {0}", new object[1] { ex4.Message });
			}
			catch (FormatException ex5)
			{
				ULS.SendTraceTag(1667659829u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)20, "Property value is not in valid format. {0}", new object[1] { ex5.Message });
			}
			catch (OverflowException ex6)
			{
				ULS.SendTraceTag(1667659830u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)20, "Property value is overflowed. {0}", new object[1] { ex6.Message });
			}
			if (webControl != null || val != null)
			{
				string toolTip = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BDC_PropertySettingControlToolTip", new object[0]), new object[1] { item.DisplayName });
				string iD = num++.ToString(CultureInfo.InvariantCulture);
				if (webControl != null)
				{
					webControl.ID = iD;
					webControl.ToolTip = toolTip;
					webControl.CssClass = "ms-input";
				}
				else
				{
					((Control)(object)val).ID = iD;
					val.ToolTip = toolTip;
					val.CssClassTextBox = "ms-input";
				}
				TableCell tableCell = new TableCell();
				EncodedLiteral val3 = new EncodedLiteral();
				val3.EncodeMethod = (SPEncodeMethod)1;
				((Literal)(object)val3).Text = item.DisplayName;
				tableCell.Controls.Add((Control)(object)val3);
				TableCell tableCell2 = new TableCell();
				if (webControl != null)
				{
					tableCell2.Controls.Add(webControl);
					ConfigurablePropertiesArray.Add(new SerializableAdministrableProperty(item.DisplayType, item.PropertyType, item.PropertyName, item.IsRequired));
					ControlList.Add(webControl);
				}
				else
				{
					tableCell2.Controls.Add((Control)(object)val);
					ConfigurablePropertiesArray.Add(new SerializableAdministrableProperty(item.DisplayType, item.PropertyType, item.PropertyName, item.IsRequired));
					ControlList.Add(val);
				}
				if (((Page)(object)this).IsPostBack && ErrorProperties.Count > 0 && ErrorProperties.Contains(item.PropertyName))
				{
					Label label = new Label();
					label.Text = SPResource.GetString("BDC_InvalidPropertyValue", new object[0]);
					label.ForeColor = Color.Red;
					tableCell2.Controls.Add(new LiteralControl("<br />"));
					tableCell2.Controls.Add(label);
					tableCell.Controls.Add(new LiteralControl("<br />"));
				}
				TableRow tableRow = new TableRow();
				tableRow.Cells.Add(tableCell);
				tableRow.Cells.Add(tableCell2);
				EditablePropertyTable.Rows.Add(tableRow);
			}
		}
	}

	private string GetSelectedValue(string value, string[] enumNames)
	{
		if (enumNames == null || string.IsNullOrEmpty(value))
		{
			return value;
		}
		foreach (string text in enumNames)
		{
			if (text.Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				return text;
			}
		}
		return value;
	}

	public virtual void BtnOK_Click(object sender, EventArgs args)
	{
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		if (((AccessControlledMetadataObject)CurrentLobSystem).GetAccessControlList().AccessCheck((BdcRights)2))
		{
			if (BDCBasePage.ValidateFormDigest())
			{
				((Control)(object)this).Page.Validate();
				if (!((Control)(object)this).Page.IsValid)
				{
					return;
				}
				DateTime dateTime = DateTime.UtcNow;
				string text = null;
				if (ConfigurableProperties.Count == 0)
				{
					RedirectToListPage();
					return;
				}
				ArrayList configurableProperties = ConfigurableProperties;
				string[] array = (string.IsNullOrEmpty(HdHoursAndMinutes.Value) ? new string[0] : HdHoursAndMinutes.Value.Split(','));
				int num = 0;
				bool flag = true;
				bool flag2 = false;
				MustEnforceIntegratedSecurity mustEnforceIntegratedSecurity = MustEnforceIntegratedSecurity.Ignore;
				bool flag3 = false;
				SimpleDate val = default(SimpleDate);
				for (int i = 0; i < configurableProperties.Count; i++)
				{
					SerializableAdministrableProperty serializableAdministrableProperty = (SerializableAdministrableProperty)configurableProperties[i];
					try
					{
						if (serializableAdministrableProperty.DisplayType == typeof(DbAccessProvider))
						{
							continue;
						}
						if (serializableAdministrableProperty.DisplayType != typeof(DateTime))
						{
							text = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, serializableAdministrableProperty.UniqueID, (SPRequestParameterSource)1);
							goto IL_024d;
						}
						string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, serializableAdministrableProperty.UniqueID + string.Format(CultureInfo.InvariantCulture, "${0}Date", new object[1] { serializableAdministrableProperty.ControlID }), (SPRequestParameterSource)1);
						if (!DateParser.ParseShortDate(value, ref val) || !SPIntlCal.IsLocalDateValid(DateParser.CalendarType, ref val, (int)RegionalSettings.AdjustHijriDays))
						{
							ErrorProperties.Add(serializableAdministrableProperty.PropertyName);
							continue;
						}
						int result = 0;
						if (!int.TryParse(array[num++], out result))
						{
							ErrorProperties.Add(serializableAdministrableProperty.PropertyName);
							continue;
						}
						int result2 = 0;
						if (!int.TryParse(array[num++], out result2))
						{
							ErrorProperties.Add(serializableAdministrableProperty.PropertyName);
							continue;
						}
						dateTime = new DateTime(((SimpleDate)(ref val)).Year, ((SimpleDate)(ref val)).Month, ((SimpleDate)(ref val)).Day, result, result2, 0, 0, new GregorianCalendar());
						dateTime = RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
						text = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
						{
							dateTime.ToShortDateString(),
							dateTime.ToLongTimeString()
						});
						goto IL_024d;
						IL_024d:
						if (serializableAdministrableProperty.DisplayType != typeof(bool))
						{
							if (!string.IsNullOrEmpty(text))
							{
								text = text.Trim();
							}
						}
						else if (string.IsNullOrEmpty(text))
						{
							text = "off";
						}
						if (string.IsNullOrEmpty(text) && serializableAdministrableProperty.IsRequired)
						{
							throw new InvalidOperationException();
						}
						if (serializableAdministrableProperty.PropertyType == typeof(string))
						{
							if (serializableAdministrableProperty.DisplayType != typeof(bool))
							{
								PropertyNameValuePairs.Add(serializableAdministrableProperty.PropertyName, text);
								if (serializableAdministrableProperty.DisplayType != typeof(Uri))
								{
									if (serializableAdministrableProperty.DisplayType.IsEnum && IsSupportedAuthenticationModeType(serializableAdministrableProperty.DisplayType))
									{
										flag = !text.Equals("PassThrough", StringComparison.OrdinalIgnoreCase);
										if (serializableAdministrableProperty.DisplayType == typeof(DbAuthenticationMode))
										{
											if (text.Equals("RdbCredentials", StringComparison.OrdinalIgnoreCase))
											{
												mustEnforceIntegratedSecurity = MustEnforceIntegratedSecurity.No;
											}
											else if (text.Equals("PassThrough", StringComparison.OrdinalIgnoreCase) || text.Equals("RevertToSelf", StringComparison.OrdinalIgnoreCase))
											{
												mustEnforceIntegratedSecurity = MustEnforceIntegratedSecurity.Yes;
											}
										}
									}
									else if (IsSecureStoreRelatedProperty(serializableAdministrableProperty.PropertyName))
									{
										flag2 = true;
									}
									else if (IsIntegratedSecurityProperty(serializableAdministrableProperty.PropertyName))
									{
										flag3 = true;
									}
								}
								else if (!string.IsNullOrEmpty(text))
								{
									BDCAdminHelper.ValidateUrl(text);
								}
							}
							else
							{
								string value2 = IsChecked(text).ToString(CultureInfo.InvariantCulture);
								PropertyNameValuePairs.Add(serializableAdministrableProperty.PropertyName, value2);
							}
						}
						else if (serializableAdministrableProperty.PropertyType == typeof(bool))
						{
							bool flag4 = IsChecked(text);
							PropertyNameValuePairs.Add(serializableAdministrableProperty.PropertyName, flag4);
						}
						else if (IsNumberOrUriType(serializableAdministrableProperty.PropertyType))
						{
							object value3 = null;
							try
							{
								if (!string.IsNullOrEmpty(text))
								{
									value3 = Convert.ChangeType(text, serializableAdministrableProperty.PropertyType, CultureInfo.CurrentUICulture);
								}
								PropertyNameValuePairs.Add(serializableAdministrableProperty.PropertyName, value3);
							}
							catch (FormatException)
							{
								PropertyNameValuePairs.Add(serializableAdministrableProperty.PropertyName, text);
								throw;
							}
						}
						else
						{
							if (!(serializableAdministrableProperty.PropertyType == typeof(DateTime)))
							{
								throw new InvalidOperationException();
							}
							PropertyNameValuePairs.Add(serializableAdministrableProperty.PropertyName, dateTime);
						}
						TrySaveProperty(CurrentMetadataObject, serializableAdministrableProperty.PropertyName, PropertyNameValuePairs[serializableAdministrableProperty.PropertyName]);
					}
					catch (BdcException)
					{
						ErrorProperties.Add(serializableAdministrableProperty.PropertyName);
					}
					catch (UriFormatException)
					{
						ErrorProperties.Add(serializableAdministrableProperty.PropertyName);
					}
					catch (FormatException)
					{
						ErrorProperties.Add(serializableAdministrableProperty.PropertyName);
					}
					catch (InvalidOperationException)
					{
						ErrorProperties.Add(serializableAdministrableProperty.PropertyName);
					}
					catch (Exception)
					{
						ErrorProperties.Add(serializableAdministrableProperty.PropertyName);
					}
				}
				if (ErrorProperties.Count == 0)
				{
					if ((!flag && flag2) || flag)
					{
						for (int j = 0; j < configurableProperties.Count; j++)
						{
							SerializableAdministrableProperty serializableAdministrableProperty = (SerializableAdministrableProperty)configurableProperties[j];
							if (IsSecureStoreRelatedProperty(serializableAdministrableProperty.PropertyName))
							{
								bool flag5 = HasPropertyValue(serializableAdministrableProperty);
								if (!flag && IsSecureStoreTargetApplicationIdProperty(serializableAdministrableProperty.PropertyName) && flag5)
								{
									ErrorProperties.Add(serializableAdministrableProperty.PropertyName);
								}
								else if (flag && !flag5)
								{
									ErrorProperties.Add(serializableAdministrableProperty.PropertyName);
								}
							}
						}
						if (ErrorProperties.Count > 0)
						{
							InitializeGridView();
							return;
						}
					}
					if ((mustEnforceIntegratedSecurity == MustEnforceIntegratedSecurity.No && flag3) || (mustEnforceIntegratedSecurity == MustEnforceIntegratedSecurity.Yes && !IsODBC))
					{
						for (int k = 0; k < configurableProperties.Count; k++)
						{
							SerializableAdministrableProperty serializableAdministrableProperty = (SerializableAdministrableProperty)configurableProperties[k];
							if (IsIntegratedSecurityProperty(serializableAdministrableProperty.PropertyName))
							{
								bool flag6 = HasPropertyValue(serializableAdministrableProperty);
								if ((mustEnforceIntegratedSecurity == MustEnforceIntegratedSecurity.No && flag6) || (mustEnforceIntegratedSecurity == MustEnforceIntegratedSecurity.Yes && !flag6))
								{
									ErrorProperties.Add(serializableAdministrableProperty.PropertyName);
								}
							}
						}
						if (ErrorProperties.Count > 0)
						{
							InitializeGridView();
							return;
						}
					}
					BDCAdminHelper.SetLastModifiedTime((MetadataObject)(object)CurrentLobSystem);
					foreach (string key in propertyNameValuePairs.Keys)
					{
						BDCAdminHelper.FindAndRemoveProperty(key, CurrentMetadataObject);
						object obj = propertyNameValuePairs[key];
						if (obj != null && (!(obj.GetType() == typeof(string)) || !string.IsNullOrEmpty(obj as string)))
						{
							CurrentMetadataObject.Properties.Add(key, obj);
						}
					}
					RedirectToListPage();
				}
				else
				{
					InitializeGridView();
				}
			}
			else
			{
				RedirectToErrorPage(SPResource.GetString("BDC_PageDigestInvalid", new object[0]), showRefreshLink: true);
			}
		}
		else
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
	}

	private static void TrySaveProperty(MetadataObject currentObject, string propertyName, object propertyValue)
	{
		Property val = null;
		try
		{
			val = BDCAdminHelper.FindProperty(propertyName, currentObject);
			if (val != null)
			{
				BDCAdminHelper.FindAndRemoveProperty(propertyName, currentObject);
			}
			currentObject.Properties.Add(propertyName, propertyValue);
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			BDCAdminHelper.FindAndRemoveProperty(propertyName, currentObject);
			if (val != null)
			{
				currentObject.Properties.Add(propertyName, val.Value);
			}
		}
	}

	private bool HasPropertyValue(SerializableAdministrableProperty adminProperty)
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, adminProperty.UniqueID, (SPRequestParameterSource)1);
		return !string.IsNullOrEmpty(value.Trim());
	}

	private static bool IsIntegratedSecurityProperty(string propertyName)
	{
		return propertyName.Equals("RdbConnection Integrated Security", StringComparison.Ordinal);
	}

	private static bool IsSecureStoreRelatedProperty(string propertyName)
	{
		if (!propertyName.Equals("SsoApplicationId", StringComparison.Ordinal) && !propertyName.Equals("SsoProviderImplementation", StringComparison.Ordinal) && !propertyName.Equals("WebServiceSsoApplicationId", StringComparison.Ordinal) && !propertyName.Equals("WsdlFetchSsoApplicationId", StringComparison.Ordinal))
		{
			return propertyName.Equals("WsdlFetchSsoProviderImplementation", StringComparison.Ordinal);
		}
		return true;
	}

	private static bool IsSecureStoreTargetApplicationIdProperty(string propertyName)
	{
		if (!propertyName.Equals("SsoApplicationId", StringComparison.Ordinal) && !propertyName.Equals("WebServiceSsoApplicationId", StringComparison.Ordinal))
		{
			return propertyName.Equals("WsdlFetchSsoApplicationId", StringComparison.Ordinal);
		}
		return true;
	}

	private static bool IsSupportedAuthenticationModeType(Type enumType)
	{
		if (!(enumType == typeof(DbAuthenticationMode)) && !(enumType == typeof(HttpAuthenticationMode)) && !(enumType == typeof(WcfAuthenticationMode)))
		{
			return enumType == typeof(ODataAuthenticationMode);
		}
		return true;
	}

	private void RedirectToListPage()
	{
		SPUtility.Redirect("bdc/" + ((UnsecuredLayoutsPageBase)this).PageToRedirectOnCancel, (SPRedirectFlags)21, ((Control)(object)this).Context);
	}

	private static bool IsNumberOrUriType(Type propertyType)
	{
		if (!(propertyType == typeof(int)) && !(propertyType == typeof(long)) && !(propertyType == typeof(int)) && !(propertyType == typeof(short)) && !(propertyType == typeof(sbyte)) && !(propertyType == typeof(float)) && !(propertyType == typeof(double)) && !(propertyType == typeof(decimal)))
		{
			return propertyType == typeof(Uri);
		}
		return true;
	}

	private static bool IsChecked(string propertyValue)
	{
		if (!string.IsNullOrEmpty(propertyValue))
		{
			return propertyValue.Equals("on", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private TimeSpan GetTimeSpanFromTimeZone(SPTimeZone timeZone)
	{
		DateTime utcNow = DateTime.UtcNow;
		return timeZone.UTCToLocalTime(utcNow).Subtract(utcNow);
	}
}
