using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.ServiceModel;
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

public class ViewBDCLobSystems : BDCSearchableItems, IPostBackEventHandler
{
	protected SPGridView informationGridView;

	protected Label LabelErrorMessage;

	public string Name => base.ServiceApplicationProxyName;

	protected override string EmptyMessage => SPResource.GetString("BDC_NoExternalDataSourceMatchingSearch", new object[0]);

	protected override void OnLoad(EventArgs args)
	{
		//IL_0053: Expected O, but got Unknown
		try
		{
			if (string.IsNullOrEmpty(base.ServiceApplicationId))
			{
				LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("BDC_ServiceAppIdNotFound", new object[0]));
			}
			if (!Page.IsPostBack)
			{
				clearButton.Visible = false;
			}
			base.OnLoad(args);
		}
		catch (MetadataException ex)
		{
			MetadataException ex2 = ex;
			BDCBasePage.LogException((Exception)(object)ex2, "ViewBDCLobSystems.OnLoad");
			RedirectToErrorPage(((Exception)(object)ex2).Message);
		}
		catch (FormatException e)
		{
			BDCBasePage.LogException(e, "ViewBDCLobSystems.OnLoad");
			RedirectToErrorPage(SPResource.GetString("BDC_NullLobSystemId", new object[0]));
		}
		catch (OverflowException e2)
		{
			BDCBasePage.LogException(e2, "ViewBDCLobSystems.OnLoad");
			RedirectToErrorPage(SPResource.GetString("BDC_NullLobSystemId", new object[0]));
		}
		catch (CommunicationException e3)
		{
			BDCBasePage.LogException(e3, "ViewBDCLobSystems.RaisePostBackEvent");
			RedirectToErrorPage(SPResource.GetString("BDC_ServiceInternalError", new object[0]));
		}
		catch (Exception ex3)
		{
			if (!(ex3 is ThreadAbortException))
			{
				BDCBasePage.LogException(ex3, "ViewBDCLobSystems.OnLoad");
				RedirectToErrorPage(ex3.Message);
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		SetInitialViewName(SPResource.GetString("BDC_Ribbon_LOBSystemView", new object[0]));
		base.OnPreRender(e);
		((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.ApplicationManagement.DeleteModel");
		((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.ApplicationManagement.ExportModel");
		((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.ActionManagement");
	}

	protected override void ConfigureRibbon()
	{
		bool value = false;
		if (itemsGridView != null)
		{
			value = ((GridView)(object)itemsGridView).Rows.Count > 0;
		}
		enableRibbonCommands = new Dictionary<string, bool>();
		enableRibbonCommands.Add("BDCAdminTab", base.FoundServiceApp);
		enableRibbonCommands.Add("BDCManageApplicationModels", base.FoundServiceApp);
		enableRibbonCommands.Add("BDCImportModel", value: true);
		enableRibbonCommands.Add("BDCManagePermissions", base.FoundServiceApp);
		enableRibbonCommands.Add("BDCSetPermissons", value);
		enableRibbonCommands.Add("BDCAssignAdmins", value: true);
		enableRibbonCommands.Add("BDCManageViews", base.FoundServiceApp);
		enableRibbonCommands.Add("BDCSelectView", value: true);
		enableRibbonCommands.Add("ViewApplicationModels", value: true);
		enableRibbonCommands.Add("ViewLobSystems", value: true);
		enableRibbonCommands.Add("ViewEntities", value: true);
		enableRibbonCommands.Add("BDCAdminManageTab", value: true);
		enableRibbonCommands.Add("BDCAdminManageTabApplicationManagementGroup", value);
		enableRibbonCommands.Add("BDCAdminManageTabEditSettings", value: true);
		enableRibbonCommands.Add("BDCAdminManageTabDelete", value);
		enableRibbonCommands.Add("BDCAdminManageTabCloseGroup", value: true);
		enableRibbonCommands.Add("BDCAdminManageTabCloseView", value: true);
	}

	protected override void InitializeGridView()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("Name", BDCItems.stringType);
		dataTable.Columns.Add("Id", BDCItems.stringType);
		dataTable.Columns.Add("Url", BDCItems.stringType);
		dataTable.Columns.Add("LobSystemName", BDCItems.stringType);
		dataTable.Columns.Add("AppId", BDCItems.stringType);
		dataTable.Columns.Add("SettingUrl", BDCItems.stringType);
		dataTable.Columns.Add("EntityUrl", BDCItems.stringType);
		dataTable.Columns.Add("LobStatus", BDCItems.stringType);
		string text = ((!ViewBDCApplication.IsValidSearchString(searchTextBox.Text)) ? "*" : ("*" + searchTextBox.Text + "*"));
		FillTableWithLobSystems(dataTable, base.AdminCatalog.GetLobSystems(text));
		using DataView dataView = new DataView(dataTable);
		string text2 = GetSortField(((Control)(object)itemsGridView).ID);
		if (text2 == null)
		{
			text2 = "Name";
			SetSortField(((Control)(object)itemsGridView).ID, text2);
		}
		dataView.Sort = text2 + " " + GetSortDirection(((Control)(object)itemsGridView).ID);
		dataView.ApplyDefaultSort = true;
		((BaseDataBoundControl)(object)itemsGridView).DataSource = dataView;
		((Control)(object)itemsGridView).DataBind();
		itemsGridView.DataBoundHasBeenRaised = true;
		BDCItems.SetSortLinkTitles((GridView)(object)itemsGridView, SPResource.GetString("BDC_LobSystemsGridTitle", new object[0]));
		AddSortArrow((GridView)(object)itemsGridView);
	}

	private bool HasOnlyInactiveEntities(LobSystem lob)
	{
		if (lob == null)
		{
			throw new ArgumentNullException("lob");
		}
		if (lob.GetEntityCount() == 0)
		{
			return false;
		}
		foreach (Entity entity in lob.Entities)
		{
			if (entity.Active)
			{
				return false;
			}
		}
		return true;
	}

	private void FillTableWithLobSystems(DataTable lobSystemsTable, LobSystemCollection lobSystems)
	{
		if (lobSystemsTable == null)
		{
			throw new ArgumentNullException("lobSystemsTable");
		}
		if (lobSystems == null)
		{
			throw new ArgumentNullException("lobSystems");
		}
		foreach (LobSystem lobSystem in lobSystems)
		{
			DataRow dataRow = lobSystemsTable.NewRow();
			dataRow["Name"] = SPHttpUtility.NoEncode(BDCBasePage.GetDisplayName((MetadataObject)(object)lobSystem));
			dataRow["Id"] = ((MetadataObject)lobSystem).Id;
			dataRow["Url"] = string.Format(CultureInfo.InvariantCulture, "ViewBDCLobSystemInstances.aspx?AppId={0}&LobName={1}", new object[2]
			{
				SPHttpUtility.UrlKeyValueEncode(base.ServiceApplicationId),
				SPHttpUtility.UrlKeyValueEncode(((MetadataObject)lobSystem).Name)
			});
			dataRow["SettingUrl"] = string.Format(CultureInfo.InvariantCulture, "BDCLobSettings.aspx?AppId={0}&LobName={1}", new object[2]
			{
				SPHttpUtility.UrlKeyValueEncode(base.ServiceApplicationId),
				SPHttpUtility.UrlKeyValueEncode(((MetadataObject)lobSystem).Name)
			});
			dataRow["EntityUrl"] = string.Format(CultureInfo.InvariantCulture, "ViewBDCApplication.aspx?AppId={0}&LobName={1}", new object[2]
			{
				SPHttpUtility.UrlKeyValueEncode(base.ServiceApplicationId),
				SPHttpUtility.UrlKeyValueEncode(((MetadataObject)lobSystem).Name)
			});
			dataRow["LobSystemName"] = ((MetadataObject)lobSystem).Name;
			dataRow["AppId"] = base.ServiceApplicationId;
			dataRow["LobStatus"] = HasOnlyInactiveEntities(lobSystem);
			lobSystemsTable.Rows.Add(dataRow);
		}
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		//IL_016b: Expected O, but got Unknown
		//IL_018b: Expected O, but got Unknown
		if (string.IsNullOrEmpty(eventArgument))
		{
			throw new ArgumentNullException("eventArgument");
		}
		if (BDCBasePage.ValidateFormDigest())
		{
			if (base.AdminCatalog == null)
			{
				throw new ArgumentException(SPResource.GetString("BDC_AdminCatalogIsNull", new object[0]));
			}
			try
			{
				LobSystem lob = base.AdminCatalog.GetLobSystem(eventArgument);
				if (lob != null)
				{
					if (((AccessControlledMetadataObject)lob).GetAccessControlList().AccessCheck((BdcRights)2))
					{
						bool flag = HasOnlyInactiveEntities(lob);
						if (lob.GetEntityCount() > 0 && !flag)
						{
							LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BDC_UndeletedChildren", new object[0]), new object[1] { BDCBasePage.GetDisplayName((MetadataObject)(object)lob) }));
							InitializeGridView();
							ConfigureRibbon();
						}
						else if (flag)
						{
							DeleteLobSystem(delegate
							{
								foreach (Entity entity in lob.Entities)
								{
									((MetadataObject)entity).Delete();
								}
							});
						}
						else
						{
							DeleteLobSystem(delegate
							{
								((MetadataObject)lob).Delete();
							});
						}
					}
					else
					{
						SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
					}
				}
				else
				{
					ULS.SendTraceTag(962998637u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)15, "Cannot find the selected LobSystem.");
				}
				return;
			}
			catch (InvalidOperationException ex)
			{
				BDCBasePage.LogException(ex, "ViewBDCLobSystems.RaisePostBackEvent");
				RedirectToErrorPage(ex.Message);
				return;
			}
			catch (MetadataException ex2)
			{
				MetadataException ex3 = ex2;
				BDCBasePage.LogException((Exception)(object)ex3, "ViewBDCLobSystems.RaisePostBackEvent");
				RedirectToErrorPage(((Exception)(object)ex3).Message);
				return;
			}
			catch (BdcException ex4)
			{
				BdcException ex5 = ex4;
				BDCBasePage.LogException((Exception)(object)ex5, "ViewBDCLobSystems.RaisePostBackEvent");
				RedirectToErrorPage(((Exception)(object)ex5).Message);
				return;
			}
			catch (ArgumentException ex6)
			{
				BDCBasePage.LogException(ex6, "ViewBDCLobSystems.RaisePostBackEvent");
				RedirectToErrorPage(ex6.Message);
				return;
			}
			catch (FormatException e)
			{
				BDCBasePage.LogException(e, "ViewBDCLobSystems.RaisePostBackEvent");
				RedirectToErrorPage(SPResource.GetString("BDC_LobSystemIDInvalid", new object[0]));
				return;
			}
			catch (OverflowException e2)
			{
				BDCBasePage.LogException(e2, "ViewBDCLobSystems.RaisePostBackEvent");
				RedirectToErrorPage(SPResource.GetString("BDC_LobSystemIDInvalid", new object[0]));
				return;
			}
			catch (CommunicationException e3)
			{
				BDCBasePage.LogException(e3, "ViewBDCLobSystems.RaisePostBackEvent");
				RedirectToErrorPage(SPResource.GetString("BDC_ServiceInternalError", new object[0]));
				return;
			}
		}
		RedirectToErrorPage(SPResource.GetString("BDC_PageDigestInvalid", new object[0]));
	}

	private void DeleteLobSystem(DeleteOperation operation)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPLongOperation val = new SPLongOperation((Page)this);
		try
		{
			val.Begin();
			operation();
			val.End("ViewBDCLobSystems.aspx?AppId=" + base.ServiceAppIdUrlKeyValue);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
