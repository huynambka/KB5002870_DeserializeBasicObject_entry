using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.Office.Server.Internal.Charting.Data;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Internal.Charting.UI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class WizardConnectToDataStep2 : WizardStepControl
{
	private const string PASSWORD_MASK = "**********";

	internal const string c_keyService = "Service";

	internal const string c_keyLobSystemInstance = "LobSystemInstance";

	internal const string c_keyEntityNamespace = "EntityNamespace";

	internal const string c_keyEntity = "Entity";

	internal const string c_keySpecificFinder = "SpecificFinder";

	internal static string SEPARATOR = "::";

	private string[] SEPARATORS = new string[1] { "::" };

	private string webSiteRootString = SPUtility.GetLocalizedString("$Resources:mosschart, wizardConnectToDataStep2_ascx_Root_Text;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));

	protected PlaceHolder pnlWebPart;

	protected DropDownList ddlDataConnectionWebPart;

	protected CustomValidator valcustNoWebParts;

	protected PlaceHolder pnlWebPartDetails;

	protected PlaceHolder pnlWebList;

	protected DropDownList ddlDataWebSite;

	protected DropDownList ddlDataWebList;

	protected CustomValidator valcustNoWebLists;

	protected PlaceHolder pnlWebListDetails;

	protected PlaceHolder pnlBdc;

	protected PlaceHolder pnlBdcDetails;

	protected CustomValidator valcustBdcException;

	protected CustomValidator valcustBdcIsEmpty;

	protected EntityPicker entpick;

	protected PlaceHolder pnlExcelServices;

	protected TextBox txtWebServiceUrl;

	protected TextBox txtWorkbookUrl;

	protected TextBox txtRangeName;

	protected CheckBox chkUseFirstRowAsColumnNames;

	protected CheckBox chkUseExcelFormatting;

	protected CustomValidator valcustExcelServices;

	protected string callBackCommand;

	protected string[] callBackArgs;

	private WizardConnectToDataPage WizardPage => (WizardConnectToDataPage)(object)Page;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		ddlDataWebSite.SelectedIndexChanged += ddlDataWebSite_SelectedIndexChanged;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	private void BindDataConnectionWebPartList()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		string selectedValue = ddlDataConnectionWebPart.SelectedValue;
		ddlDataConnectionWebPart.Items.Clear();
		SPSite val = new SPSite(WizardPage.ChartWebPartUrl);
		try
		{
			SPWeb val2 = val.OpenWeb();
			try
			{
				SPLimitedWebPartManager limitedWebPartManager = val2.GetLimitedWebPartManager(WizardPage.ChartWebPartUrl, PersonalizationScope.Shared);
				try
				{
					foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
					{
						if (item.ID == WizardPage.ChartWebPart.ID)
						{
							continue;
						}
						bool flag = false;
						ProviderConnectionPointCollection providerConnectionPoints = limitedWebPartManager.GetProviderConnectionPoints(item);
						foreach (ProviderConnectionPoint item2 in providerConnectionPoints)
						{
							if (item2.GetEnabled(item) && item2.InterfaceType == typeof(IWebPartTable))
							{
								flag = true;
							}
						}
						if (flag)
						{
							ddlDataConnectionWebPart.Items.Add(new ListItem(string.Format(CultureInfo.InvariantCulture, "{0} - {1}", new object[2]
							{
								item.GetType().Name,
								item.Title
							}), item.ID));
						}
					}
				}
				finally
				{
					((IDisposable)limitedWebPartManager)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		try
		{
			ddlDataConnectionWebPart.SelectedValue = selectedValue;
		}
		catch
		{
		}
		if (ddlDataConnectionWebPart.Items.Count == 0)
		{
			valcustNoWebParts.IsValid = false;
			pnlWebPartDetails.Visible = false;
		}
		else
		{
			pnlWebPartDetails.Visible = true;
		}
	}

	private void BindDataConnectionWebList()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Expected O, but got Unknown
		string selectedValue = ddlDataWebSite.SelectedValue;
		ddlDataWebSite.Items.Clear();
		string selectedValue2 = ddlDataWebList.SelectedValue;
		ddlDataWebList.Items.Clear();
		SPSite val = new SPSite(WizardPage.ChartWebPartUrl);
		try
		{
			foreach (SPWeb item in (SPBaseCollection)val.AllWebs)
			{
				SPWeb val2 = item;
				ddlDataWebSite.Items.Add(new ListItem(GetRootWebSiteText(val2.ServerRelativeUrl.TrimStart('/')), val2.ID.ToString()));
				val2.Dispose();
			}
			try
			{
				SPWeb val3 = null;
				ListItem listItem = ddlDataWebSite.Items.FindByValue(selectedValue);
				if (listItem != null)
				{
					val3 = val.AllWebs[GetRootWebSiteName(listItem.Text.Substring(val.ServerRelativeUrl.Trim('/').Length).Trim('/'))];
					ddlDataWebSite.SelectedValue = selectedValue;
				}
				else
				{
					val3 = val.OpenWeb();
					ListItem listItem2 = ddlDataWebSite.Items.FindByText(GetRootWebSiteText(val3.ServerRelativeUrl.TrimStart('/')));
					ddlDataWebSite.SelectedValue = listItem2.Value;
				}
				SPListCollection lists = val3.Lists;
				foreach (SPList item2 in (SPBaseCollection)lists)
				{
					SPList val4 = item2;
					if (val4.DoesUserHavePermissions(SPContext.Current.Web.CurrentUser, (SPBasePermissions)1))
					{
						ddlDataWebList.Items.Add(new ListItem(val4.Title, val4.DefaultViewUrl));
					}
				}
				try
				{
					ddlDataWebList.SelectedValue = selectedValue2;
				}
				catch
				{
				}
				finally
				{
					val3.Dispose();
				}
			}
			catch
			{
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (ddlDataWebList.Items.Count == 0)
		{
			valcustNoWebLists.IsValid = false;
			pnlWebListDetails.Visible = false;
		}
		else
		{
			pnlWebListDetails.Visible = true;
		}
	}

	private void BindDataConnectionBdcLists()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = null;
		try
		{
			list = DataSourceBdc.GetLobSystemInstanceNames();
		}
		catch (Exception ex)
		{
			valcustBdcException.ErrorMessage = ex.Message;
			valcustBdcException.IsValid = false;
			pnlBdcDetails.Visible = false;
			return;
		}
		if (list == null || list.Count == 0)
		{
			valcustBdcIsEmpty.IsValid = false;
			pnlBdcDetails.Visible = false;
			return;
		}
		DataSourceBdc dataSourceBdc = (DataSourceBdc)WizardPage.ChartDataBinding.DataSource;
		if (!dataSourceBdc.PickedValue().IsNullOrEmpty)
		{
			entpick.PickedValue = dataSourceBdc.PickedValue();
		}
		pnlBdcDetails.Visible = true;
	}

	public override void LoadFromModel()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected O, but got Unknown
		pnlWebPart.Visible = false;
		pnlWebList.Visible = false;
		pnlBdc.Visible = false;
		pnlExcelServices.Visible = false;
		if (WizardPage.ChartDataBinding.DataSource is DataSourceWebPartTable)
		{
			BindDataConnectionWebPartList();
			pnlWebPart.Visible = true;
		}
		if (WizardPage.ChartDataBinding.DataSource is DataSourceWebList)
		{
			CodeToRunElevated val = new CodeToRunElevated(BindDataConnectionWebList);
			SPSecurity.RunWithElevatedPrivileges(val);
			pnlWebList.Visible = true;
		}
		if (WizardPage.ChartDataBinding.DataSource is DataSourceBdc)
		{
			BindDataConnectionBdcLists();
			pnlBdc.Visible = true;
		}
		if (!(WizardPage.ChartDataBinding.DataSource is DataSourceExcelService))
		{
			return;
		}
		DataSourceExcelService dataSourceExcelService = (DataSourceExcelService)WizardPage.ChartDataBinding.DataSource;
		txtWebServiceUrl.Text = dataSourceExcelService.ServiceUrl;
		txtWorkbookUrl.Text = dataSourceExcelService.WorkbookUrl;
		txtRangeName.Text = dataSourceExcelService.RangeName;
		chkUseFirstRowAsColumnNames.Checked = dataSourceExcelService.UseFirstRowAsColumnNames;
		chkUseExcelFormatting.Checked = dataSourceExcelService.UseExcelFormatting;
		if (string.IsNullOrEmpty(txtWebServiceUrl.Text))
		{
			SPSite val2 = new SPSite(WizardPage.ChartWebPartUrl);
			try
			{
				txtWebServiceUrl.Text = val2.Url + "/_vti_bin/excelservice.asmx";
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		pnlExcelServices.Visible = true;
	}

	public override void SaveToModel()
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		if (WizardPage.ChartDataBinding.DataSource is DataSourceWebPartTable)
		{
			if (ddlDataConnectionWebPart.Items.Count == 0)
			{
				valcustNoWebParts.IsValid = false;
			}
			else
			{
				DataSourceWebPartTable dataSourceWebPartTable = (DataSourceWebPartTable)WizardPage.ChartDataBinding.DataSource;
				dataSourceWebPartTable.DataProviderPageUrl = WizardPage.ChartWebPartUrl;
				dataSourceWebPartTable.DataProviderId = ddlDataConnectionWebPart.SelectedValue;
			}
		}
		if (WizardPage.ChartDataBinding.DataSource is DataSourceWebList)
		{
			if (ddlDataWebList.Items.Count == 0)
			{
				valcustNoWebLists.IsValid = false;
			}
			else
			{
				DataSourceWebList dataSourceWebList = (DataSourceWebList)WizardPage.ChartDataBinding.DataSource;
				dataSourceWebList.DataProviderPageUrl = WizardPage.ChartWebPartUrl;
				dataSourceWebList.ListTitle = ddlDataWebList.SelectedItem.Text;
				dataSourceWebList.ListUrl = ddlDataWebList.SelectedItem.Value;
				dataSourceWebList.SiteName = GetRootWebSiteName(ddlDataWebSite.SelectedItem.Text);
				WizardPage.ChartWebPart.ListUrl = dataSourceWebList.ListUrl;
			}
		}
		if (WizardPage.ChartDataBinding.DataSource is DataSourceBdc)
		{
			_ = entpick.PickedValue;
			if (entpick.PickedValue.Second != null && entpick.PickedValue.First != null)
			{
				ILobSystemInstance first = entpick.PickedValue.First;
				IEntity second = entpick.PickedValue.Second;
				DataSourceBdc dataSourceBdc = (DataSourceBdc)WizardPage.ChartDataBinding.DataSource;
				dataSourceBdc.LobInstanceName = ((IMetadataStruct)first).Name;
				dataSourceBdc.EntityNamespace = ((IDataClass)second).Namespace;
				dataSourceBdc.EntityName = ((IMetadataStruct)second).Name;
			}
		}
		if (!(WizardPage.ChartDataBinding.DataSource is DataSourceExcelService))
		{
			return;
		}
		DataSourceExcelService dataSourceExcelService = (DataSourceExcelService)WizardPage.ChartDataBinding.DataSource;
		try
		{
			ExcelWebService excelWebService = new ExcelWebService();
			string sessionId = excelWebService.OpenWorkbook(txtWorkbookUrl.Text, Thread.CurrentThread.CurrentUICulture.Name, Thread.CurrentThread.CurrentUICulture.Name);
			try
			{
				excelWebService.GetRangeA1(sessionId, string.Empty, txtRangeName.Text, chkUseExcelFormatting.Checked);
			}
			finally
			{
				excelWebService.CloseWorkbook(sessionId);
			}
			dataSourceExcelService.ServiceUrl = txtWebServiceUrl.Text;
			dataSourceExcelService.WorkbookUrl = txtWorkbookUrl.Text;
			WizardPage.ChartWebPart.WorkBookUrl = dataSourceExcelService.WorkbookUrl;
			dataSourceExcelService.RangeName = txtRangeName.Text;
			dataSourceExcelService.UseFirstRowAsColumnNames = chkUseFirstRowAsColumnNames.Checked;
			dataSourceExcelService.UseExcelFormatting = chkUseExcelFormatting.Checked;
		}
		catch (Exception ex)
		{
			valcustExcelServices.ErrorMessage = ex.Message;
			valcustExcelServices.IsValid = false;
		}
	}

	private string GetRootWebSiteName(string text)
	{
		if (!(text != webSiteRootString))
		{
			return string.Empty;
		}
		return text;
	}

	private string GetRootWebSiteText(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return webSiteRootString;
		}
		return name;
	}

	private void RebindWebSiteLists()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		SPSite val = new SPSite(WizardPage.ChartWebPartUrl);
		try
		{
			SPWeb val2 = null;
			try
			{
				string rootWebSiteName = GetRootWebSiteName(ddlDataWebSite.SelectedItem.Text);
				val2 = val.AllWebs[rootWebSiteName.Substring(val.ServerRelativeUrl.Trim('/').Length).Trim('/')];
				ddlDataWebList.Items.Clear();
				SPListCollection lists = val2.Lists;
				foreach (SPList item in (SPBaseCollection)lists)
				{
					SPList val3 = item;
					if (val3.DoesUserHavePermissions(SPContext.Current.Web.CurrentUser, (SPBasePermissions)1))
					{
						ddlDataWebList.Items.Add(new ListItem(val3.Title, val3.DefaultViewUrl));
					}
				}
			}
			catch
			{
			}
			finally
			{
				val2.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (ddlDataWebList.Items.Count == 0)
		{
			valcustNoWebLists.IsValid = false;
			pnlWebListDetails.Visible = false;
		}
		else
		{
			pnlWebListDetails.Visible = true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetCallbackResult()
	{
		throw new InvalidOperationException("Callback command is not implemented.");
	}

	private void ddlDataWebSite_SelectedIndexChanged(object sender, EventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		CodeToRunElevated val = new CodeToRunElevated(RebindWebSiteLists);
		SPSecurity.RunWithElevatedPrivileges(val);
	}
}
