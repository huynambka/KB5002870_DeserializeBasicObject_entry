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
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.ApplicationPages;

public class BDCApplications : BDCSearchableItems, IPostBackEventHandler
{
	protected Label LabelErrorMessage;

	private string SearchString
	{
		get
		{
			if (ViewBDCApplication.IsValidSearchString(searchTextBox.Text))
			{
				return "*" + searchTextBox.Text + "*";
			}
			return "*";
		}
	}

	private string AppIds => SPRequestParameterUtility.GetValue<string>(base.Request, "AppIds", (SPRequestParameterSource)1);

	protected override string EmptyMessage => SPResource.GetString("BDC_NoAppsMatchingSearch", new object[0]);

	protected override void OnLoad(EventArgs args)
	{
		base.DefaultControlName = searchButton.UniqueID;
		if (!Page.IsPostBack)
		{
			clearButton.Visible = false;
		}
		base.OnLoad(args);
	}

	protected override void OnPreRender(EventArgs e)
	{
		SetInitialViewName(SPResource.GetString("BDC_Ribbon_ApplicationModelView", new object[0]));
		base.OnPreRender(e);
		((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.ApplicationManagement");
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
		enableRibbonCommands.Add("BDCManagePermissions", base.FoundServiceApp);
		enableRibbonCommands.Add("BDCImportModel", value: true);
		enableRibbonCommands.Add("BDCDeleteModel", value);
		enableRibbonCommands.Add("BDCExportModel", value);
		enableRibbonCommands.Add("BDCSetPermissons", value);
		enableRibbonCommands.Add("BDCAssignAdmins", value: true);
		enableRibbonCommands.Add("BDCManageViews", value: true);
		enableRibbonCommands.Add("BDCSelectView", value: true);
		enableRibbonCommands.Add("ViewSelectionMenuOpen", value: true);
		enableRibbonCommands.Add("ViewSelectionMenuClose", value: true);
		enableRibbonCommands.Add("ViewApplicationModels", value: true);
		enableRibbonCommands.Add("ViewLobSystems", value: true);
		enableRibbonCommands.Add("ViewEntities", value: true);
	}

	protected override void InitializeGridView()
	{
		try
		{
			if (base.AdminCatalog == null)
			{
				return;
			}
			ModelCollection models = base.AdminCatalog.GetModels(SearchString);
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Columns.Add("DisplayName", BDCItems.stringType);
			dataTable.Columns.Add("Name", BDCItems.stringType);
			dataTable.Columns.Add("AppId", BDCItems.stringType);
			dataTable.Columns.Add("Id", BDCItems.stringType);
			dataTable.Columns.Add("Url", BDCItems.stringType);
			dataTable.Columns.Add("UrlValue", BDCItems.stringType);
			foreach (Model item in models)
			{
				DataRow dataRow = dataTable.NewRow();
				string displayName = BDCBasePage.GetDisplayName((MetadataObject)(object)item);
				dataRow["Name"] = ((MetadataObject)item).Name;
				dataRow["UrlValue"] = SPHttpUtility.UrlKeyValueEncode(((MetadataObject)item).Name);
				dataRow["DisplayName"] = SPHttpUtility.NoEncode(displayName);
				dataRow["AppId"] = base.ServiceApplicationId;
				dataRow["Id"] = ((MetadataObject)item).Id;
				dataRow["Url"] = string.Format(CultureInfo.InvariantCulture, "ViewBDCApplication.aspx?AppId={0}&ModelName={1}", new object[2]
				{
					SPHttpUtility.UrlKeyValueEncode(base.ServiceApplicationId),
					SPHttpUtility.UrlKeyValueEncode(((MetadataObject)item).Name)
				});
				dataTable.Rows.Add(dataRow);
			}
			using DataView dataView = new DataView(dataTable);
			string text = GetSortField(((Control)(object)itemsGridView).ID);
			if (text == null)
			{
				text = "Name";
				SetSortField(((Control)(object)itemsGridView).ID, text);
			}
			dataView.Sort = text + " " + GetSortDirection(((Control)(object)itemsGridView).ID);
			dataView.ApplyDefaultSort = true;
			((BaseDataBoundControl)(object)itemsGridView).DataSource = dataView;
			((Control)(object)itemsGridView).DataBind();
			itemsGridView.DataBoundHasBeenRaised = true;
			BDCItems.SetSortLinkTitles((GridView)(object)itemsGridView, SPResource.GetString("BDC_ApplicationsGridTitle", new object[0]));
			AddSortArrow((GridView)(object)itemsGridView);
		}
		catch (NullReferenceException)
		{
			LabelErrorMessage.Text = SPResource.GetString("BDC_ServiceNotInstalled", new object[0]);
		}
		catch (CommunicationException e)
		{
			BDCBasePage.LogException(e, "BDCApplications.InitializeGridView");
			LabelErrorMessage.Text = SPResource.GetString("BDC_ServiceInternalError", new object[0]);
		}
		catch (Exception ex2)
		{
			LabelErrorMessage.Text = ex2.Message;
		}
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		//IL_0113: Expected O, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		if (BDCBasePage.ValidateFormDigest())
		{
			try
			{
				if (base.AdminCatalog == null)
				{
					ULS.SendTraceTag(962998380u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)10, "AdministrationMetadataCatalog is null while deleting a model.");
				}
				else if (string.IsNullOrEmpty(AppIds))
				{
					ULS.SendTraceTag(962998382u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)10, "No model name was found in delete operation.");
				}
				else
				{
					try
					{
						Model model = base.AdminCatalog.GetModel(AppIds);
						if (model == null)
						{
							ULS.SendTraceTag(962998384u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)15, string.Format(CultureInfo.InvariantCulture, "Model {0} was not found in delete operation.", new object[1] { AppIds }));
							return;
						}
						if (((AccessControlledMetadataObject)model).GetAccessControlList().AccessCheck((BdcRights)2))
						{
							if (SPUtility.ValidateFormDigest())
							{
								SPLongOperation val = new SPLongOperation((Page)this);
								try
								{
									val.Begin();
									((MetadataObject)model).Delete();
									val.End("BDCApplications.aspx?AppId=" + base.ServiceAppIdUrlKeyValue);
								}
								finally
								{
									((IDisposable)val)?.Dispose();
								}
							}
							else
							{
								RedirectToErrorPage(SPResource.GetString("BDC_PageDigestInvalid", new object[0]));
							}
						}
						else
						{
							SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
						}
					}
					catch (MetadataException ex)
					{
						MetadataException e = ex;
						BDCBasePage.LogException((Exception)(object)e, "BDCApplications.RaisePostBackEvent");
					}
					catch (CommunicationException e2)
					{
						BDCBasePage.LogException(e2, "BDCApplications.RaisePostBackEvent");
						RedirectToErrorPage(SPResource.GetString("BDC_ServiceInternalError", new object[0]));
					}
					InitializeGridView();
				}
				return;
			}
			catch (OverflowException ex2)
			{
				BDCBasePage.LogException(ex2, "BDCApplications.RaisePostBackEvent");
				RedirectToErrorPage(ex2.Message);
				return;
			}
			catch (Exception ex3)
			{
				if (!(ex3 is ThreadAbortException))
				{
					BDCBasePage.LogException(ex3, "BDCApplications.RaisePostBackEvent");
					RedirectToErrorPage(ex3.Message);
				}
				return;
			}
		}
		RedirectToErrorPage(SPResource.GetString("BDC_PageDigestInvalid", new object[0]), showRefreshLink: true);
	}
}
