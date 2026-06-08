using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.ApplicationPages;

public class ViewBDCLobSystemInstances : BDCItems, IPostBackEventHandler
{
	private LobSystem currentSystem;

	protected SPGridView informationGridView;

	protected Label LabelErrorMessage;

	public string Name => SPEncode.HtmlEncode(BDCBasePage.GetDisplayName((MetadataObject)(object)CurrentLobSystem));

	public string Type => SPEncode.HtmlEncode(((object)CurrentLobSystem.SystemType).ToString());

	private LobSystem CurrentLobSystem
	{
		get
		{
			if (currentSystem == null)
			{
				if (base.AdminCatalog == null)
				{
					throw new ArgumentNullException("AdminCatalog");
				}
				currentSystem = base.AdminCatalog.GetLobSystem(base.LobName);
			}
			return currentSystem;
		}
	}

	protected override void OnLoad(EventArgs args)
	{
		//IL_0069: Expected O, but got Unknown
		try
		{
			if (string.IsNullOrEmpty(base.ServiceApplicationId))
			{
				LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("BDC_ServiceAppIdNotFound", new object[0]));
			}
			else if (string.IsNullOrEmpty(base.LobName))
			{
				LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("BDC_LobSystemNameNotFound", new object[0]));
			}
			base.OnLoad(args);
		}
		catch (MetadataException ex)
		{
			MetadataException ex2 = ex;
			BDCBasePage.LogException((Exception)(object)ex2, "ViewBDCLobSystemInstances.OnLoad");
			RedirectToErrorPage(((Exception)(object)ex2).Message);
		}
		catch (FormatException e)
		{
			BDCBasePage.LogException(e, "ViewBDCLobSystemInstances.OnLoad");
			RedirectToErrorPage(SPResource.GetString("BDC_NullLobSystemId", new object[0]));
		}
		catch (OverflowException e2)
		{
			BDCBasePage.LogException(e2, "ViewBDCLobSystemInstances.OnLoad");
			RedirectToErrorPage(SPResource.GetString("BDC_NullLobSystemId", new object[0]));
		}
		catch (CommunicationException e3)
		{
			BDCBasePage.LogException(e3, "ViewBDCLobSystemInstances.OnLoad");
			RedirectToErrorPage(SPResource.GetString("BDC_ServiceInternalError", new object[0]));
		}
		catch (Exception ex3)
		{
			if (!(ex3 is ThreadAbortException))
			{
				BDCBasePage.LogException(ex3, "ViewBDCLobSystemInstances.OnLoad");
				RedirectToErrorPage(ex3.Message);
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (ribbon != null)
		{
			((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.ApplicationManagement.DeleteModel");
			((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.ApplicationManagement.ExportModel");
			((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.PermissionManagement.SetPermissions");
			((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.ActionManagement");
			((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.PermissionManagement.AssignAdmins");
		}
		SetInitialViewName(SPResource.GetString("BDC_Ribbon_SelectView", new object[0]));
	}

	protected override void ConfigureRibbon()
	{
		bool value = ((GridView)(object)itemsGridView).Rows.Count > 0;
		enableRibbonCommands = new Dictionary<string, bool>();
		enableRibbonCommands.Add("BDCAdminTab", base.FoundServiceApp);
		enableRibbonCommands.Add("BDCManageApplicationModels", base.FoundServiceApp);
		enableRibbonCommands.Add("BDCImportModel", value: true);
		enableRibbonCommands.Add("BDCManagePermissions", base.FoundServiceApp);
		enableRibbonCommands.Add("BDCSetPermissons", value: false);
		enableRibbonCommands.Add("BDCAssignAdmins", value: true);
		enableRibbonCommands.Add("BDCManageViews", base.FoundServiceApp);
		enableRibbonCommands.Add("BDCSelectView", value: true);
		enableRibbonCommands.Add("ViewApplicationModels", value: true);
		enableRibbonCommands.Add("ViewLobSystems", value: true);
		enableRibbonCommands.Add("ViewEntities", value: true);
		enableRibbonCommands.Add("BDCAdminManageTab", value: true);
		enableRibbonCommands.Add("BDCAdminManageTabApplicationManagementGroup", value);
		enableRibbonCommands.Add("BDCAdminManageTabEditSettings", value);
		enableRibbonCommands.Add("BDCAdminManageTabDelete", value);
		enableRibbonCommands.Add("BDCAdminManageTabCloseGroup", value: true);
		enableRibbonCommands.Add("BDCAdminManageTabCloseView", value: true);
	}

	protected override void InitializeGridView()
	{
		if (string.IsNullOrEmpty(base.LobName))
		{
			throw new ArgumentException(SPResource.GetString("BDC_LobSystemNotFound", new object[0]));
		}
		if (base.AdminCatalog == null)
		{
			throw new ArgumentException(SPResource.GetString("BDC_AdminCatalogIsNull", new object[0]));
		}
		if (CurrentLobSystem == null)
		{
			LabelErrorMessage.Text = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BDC_LobSystemCannotBeFound", new object[0]), new object[1] { base.LobName });
			return;
		}
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("Name", BDCItems.stringType);
		dataTable.Columns.Add("InstanceName", BDCItems.stringType);
		dataTable.Columns.Add("MaxConn", BDCItems.stringType);
		dataTable.Columns.Add("Id", BDCItems.stringType);
		dataTable.Columns.Add("Url", BDCItems.stringType);
		dataTable.Columns.Add("AppId", BDCItems.stringType);
		dataTable.Columns.Add("LobSystemName", BDCItems.stringType);
		dataTable.Columns.Add("LobSystemInstanceName", BDCItems.stringType);
		dataTable.Columns.Add("UrlValue", BDCItems.stringType);
		string displayName = BDCBasePage.GetDisplayName((MetadataObject)(object)CurrentLobSystem);
		foreach (LobSystemInstance lobSystemInstance in CurrentLobSystem.LobSystemInstances)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["Name"] = SPHttpUtility.NoEncode(displayName);
			dataRow["InstanceName"] = SPHttpUtility.NoEncode(BDCBasePage.GetDisplayName((MetadataObject)(object)lobSystemInstance));
			if (lobSystemInstance.IsThrottlingEnabled)
			{
				dataRow["MaxConn"] = lobSystemInstance.MaximumConnections.ToString(CultureInfo.CurrentUICulture);
			}
			else
			{
				dataRow["MaxConn"] = SPResource.GetString("BDC_UnlimitedMaxConnection", new object[0]);
			}
			dataRow["Id"] = ((MetadataObject)lobSystemInstance).Id;
			dataRow["AppId"] = base.ServiceApplicationId;
			string value = SPHttpUtility.UrlKeyValueEncode(((MetadataObject)CurrentLobSystem).Name);
			dataRow["LobSystemName"] = value;
			dataRow["LobSystemInstanceName"] = ((MetadataObject)lobSystemInstance).Name;
			string value2 = SPHttpUtility.UrlKeyValueEncode(((MetadataObject)lobSystemInstance).Name);
			dataRow["UrlValue"] = value2;
			StringBuilder stringBuilder = new StringBuilder("BDCLobSettings.aspx?LobName=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(((MetadataObject)CurrentLobSystem).Name));
			stringBuilder.Append("&InstanceName=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(((MetadataObject)lobSystemInstance).Name));
			stringBuilder.Append("&AppId=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(base.ServiceApplicationId));
			dataRow["Url"] = stringBuilder.ToString();
			dataTable.Rows.Add(dataRow);
		}
		using DataView dataView = new DataView(dataTable);
		string text = GetSortField(((Control)(object)itemsGridView).ID);
		if (text == null)
		{
			text = "InstanceName";
			SetSortField(((Control)(object)itemsGridView).ID, text);
		}
		dataView.Sort = text + " " + GetSortDirection(((Control)(object)itemsGridView).ID);
		dataView.ApplyDefaultSort = true;
		((BaseDataBoundControl)(object)itemsGridView).DataSource = dataView;
		((Control)(object)itemsGridView).DataBind();
		itemsGridView.DataBoundHasBeenRaised = true;
		BDCItems.SetSortLinkTitles((GridView)(object)itemsGridView, SPResource.GetString("BDC_LobSystemInstancesGridTitle", new object[0]));
		AddSortArrow((GridView)(object)itemsGridView);
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		//IL_019d: Expected O, but got Unknown
		//IL_01bd: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		if (string.IsNullOrEmpty(eventArgument))
		{
			throw new ArgumentNullException("eventArgument");
		}
		if (base.AdminCatalog == null)
		{
			throw new ArgumentNullException("AdminCatalog");
		}
		if (CurrentLobSystem == null)
		{
			throw new ArgumentNullException("CurrentLobSystem");
		}
		if (BDCBasePage.ValidateFormDigest())
		{
			try
			{
				if (((AccessControlledMetadataObject)CurrentLobSystem).GetAccessControlList().AccessCheck((BdcRights)2))
				{
					LobSystemInstance val = null;
					foreach (LobSystemInstance lobSystemInstance in CurrentLobSystem.LobSystemInstances)
					{
						if (((MetadataObject)lobSystemInstance).Name.Equals(eventArgument, StringComparison.Ordinal))
						{
							val = lobSystemInstance;
							break;
						}
					}
					if (val != null)
					{
						SPLongOperation val2 = new SPLongOperation((Page)this);
						try
						{
							val2.Begin();
							((MetadataObject)val).Delete();
							string text = string.Format(CultureInfo.InvariantCulture, "ViewBDCLobSystemInstances.aspx?AppId={0}&LobName={1}", new object[2]
							{
								base.ServiceAppIdUrlKeyValue,
								SPHttpUtility.UrlKeyValueEncode(base.LobName)
							});
							BDCAdminHelper.SetLastModifiedTime((MetadataObject)(object)CurrentLobSystem);
							val2.End(text);
							return;
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
					ULS.SendTraceTag(962998634u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)20, string.Format(CultureInfo.InvariantCulture, "LobSystemInstance {0} cannot be found in LobSystem {1}", new object[2] { eventArgument, base.LobName }));
					LabelErrorMessage.Text = SPResource.GetString("BDC_LobSystemInstanceNotFound", new object[0]);
				}
				else
				{
					SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
				}
				return;
			}
			catch (InvalidOperationException ex)
			{
				BDCBasePage.LogException(ex, "ViewBDCApplication.RaisePostBackEvent");
				LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(ex.Message);
				return;
			}
			catch (MetadataException ex2)
			{
				MetadataException ex3 = ex2;
				BDCBasePage.LogException((Exception)(object)ex3, "ViewBDCApplication.RaisePostBackEvent");
				RedirectToErrorPage(((Exception)(object)ex3).Message);
				return;
			}
			catch (BdcException ex4)
			{
				BdcException ex5 = ex4;
				BDCBasePage.LogException((Exception)(object)ex5, "ViewBDCApplication.RaisePostBackEvent");
				RedirectToErrorPage(((Exception)(object)ex5).Message);
				return;
			}
			catch (ArgumentException ex6)
			{
				BDCBasePage.LogException(ex6, "ViewBDCApplication.RaisePostBackEvent");
				RedirectToErrorPage(ex6.Message);
				return;
			}
			catch (FormatException e)
			{
				BDCBasePage.LogException(e, "ViewBDCApplication.RaisePostBackEvent");
				RedirectToErrorPage(SPResource.GetString("BDC_LobSystemIDInvalid", new object[0]));
				return;
			}
			catch (OverflowException e2)
			{
				BDCBasePage.LogException(e2, "ViewBDCApplication.RaisePostBackEvent");
				RedirectToErrorPage(SPResource.GetString("BDC_LobSystemIDInvalid", new object[0]));
				return;
			}
			catch (CommunicationException e3)
			{
				BDCBasePage.LogException(e3, "ViewBDCApplication.RaisePostBackEvent");
				RedirectToErrorPage(SPResource.GetString("BDC_ServiceInternalError", new object[0]));
				return;
			}
		}
		RedirectToErrorPage(SPResource.GetString("BDC_PageDigestInvalid", new object[0]));
	}
}
