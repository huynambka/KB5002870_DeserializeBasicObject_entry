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

public class ViewBDCApplication : BDCSearchableItems, IPostBackEventHandler
{
	private const string ProfileRedirectorFileName = "CreateProfileRedirector.aspx";

	private const string BdcAdminPath = "template\\admin\\bdc";

	protected Label LabelErrorMessage;

	protected EncodedLiteral InfoPaneTitle;

	private Model currentModel;

	private LobSystem currentLobSystem;

	public string Name
	{
		get
		{
			if (CurrentModel == null)
			{
				if (CurrentLobSystem == null)
				{
					return base.ServiceApplicationProxyName;
				}
				return SPEncode.HtmlEncode(BDCBasePage.GetDisplayName((MetadataObject)(object)CurrentLobSystem));
			}
			return SPEncode.HtmlEncode(BDCBasePage.GetDisplayName((MetadataObject)(object)CurrentModel));
		}
	}

	protected string SelectAllTooltip => SPHttpUtility.NoEncode(SPResource.GetString("BDC_SelectAllTooltip", new object[0]));

	private bool HasModelNameQueryString => !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(Page.Request, "ModelName"));

	private bool HasLobNameQueryString => !string.IsNullOrEmpty(base.LobName);

	public bool HasModel => CurrentModel != null;

	private Model CurrentModel
	{
		get
		{
			if (currentModel == null && HasModelNameQueryString)
			{
				if (base.AdminCatalog == null)
				{
					ULS.SendTraceTag(962998628u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)10, "AdminCatalog is null.");
					throw new ArgumentException(SPResource.GetString("BDC_AdminCatalogIsNull", new object[0]));
				}
				currentModel = base.AdminCatalog.GetModel(base.ModelName);
			}
			return currentModel;
		}
	}

	private LobSystem CurrentLobSystem
	{
		get
		{
			if (currentLobSystem == null && HasLobNameQueryString)
			{
				if (base.AdminCatalog == null)
				{
					ULS.SendTraceTag(962998629u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)10, "AdminCatalog is null.");
					throw new ArgumentException(SPResource.GetString("BDC_AdminCatalogIsNull", new object[0]));
				}
				try
				{
					currentLobSystem = base.AdminCatalog.GetLobSystem(base.LobName);
				}
				catch (MetadataObjectNotFoundException)
				{
					ULS.SendTraceTag(1715039605u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)50, "LobSystem {0} cannot be found.", new object[1] { base.LobName });
				}
			}
			return currentLobSystem;
		}
	}

	protected override string EmptyMessage => SPResource.GetString("BDC_NoEntitiesMatchingSearch", new object[0]);

	protected override void OnPreInit(EventArgs e)
	{
		base.OnPreInit(e);
	}

	protected override void OnLoad(EventArgs args)
	{
		//IL_00a6: Expected O, but got Unknown
		try
		{
			if (string.IsNullOrEmpty(base.ServiceApplicationId))
			{
				LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("BDC_ServiceAppIdNotFound", new object[0]));
			}
			if (HasModelNameQueryString || HasLobNameQueryString)
			{
				searchTextBox.Visible = false;
				searchButton.Visible = false;
				clearButton.Visible = false;
				string text = "document.getElementById('searchPanel').style.display = 'none';";
				SPPageContentManager.RegisterStartupScript(Page, GetType(), "ClientSearchPanelCompressor", text);
			}
			else if (!Page.IsPostBack)
			{
				clearButton.Visible = false;
			}
			base.OnLoad(args);
		}
		catch (MetadataException ex)
		{
			MetadataException ex2 = ex;
			BDCBasePage.LogException((Exception)(object)ex2, "ViewBDCApplication.OnLoad");
			RedirectToErrorPage(((Exception)(object)ex2).Message);
		}
		catch (FormatException e)
		{
			BDCBasePage.LogException(e, "ViewBDCApplication.OnLoad");
			RedirectToErrorPage(SPResource.GetString("BDC_NullLobSystemId", new object[0]));
		}
		catch (OverflowException e2)
		{
			BDCBasePage.LogException(e2, "ViewBDCApplication.OnLoad");
			RedirectToErrorPage(SPResource.GetString("BDC_NullLobSystemId", new object[0]));
		}
		catch (CommunicationException e3)
		{
			BDCBasePage.LogException(e3, "ViewBDCApplication.OnLoad");
			RedirectToErrorPage(SPResource.GetString("BDC_ServiceInternalError", new object[0]));
		}
		catch (Exception ex3)
		{
			if (!(ex3 is ThreadAbortException))
			{
				BDCBasePage.LogException(ex3, "ViewBDCApplication.OnLoad");
				RedirectToErrorPage(ex3.Message);
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		InitializeEntityView();
		ConfigureEntityViewRibbon();
		SetInitialViewName(SPResource.GetString("BDC_Ribbon_EntityView", new object[0]));
		base.OnPreRender(e);
		((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.ApplicationManagement.DeleteModel");
		((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.ApplicationManagement.ExportModel");
		((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.ApplicationManagement.LobSystemSettings");
		((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.ActionManagement");
	}

	protected void ConfigureEntityViewRibbon()
	{
		bool value = ((GridView)(object)itemsGridView).Rows.Count > 0;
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
		enableRibbonCommands.Add("BDCAdminManageTab", base.FoundServiceApp);
		enableRibbonCommands.Add("BDCAdminManageTabApplicationManagementGroup", value: true);
		enableRibbonCommands.Add("BDCAdminManageTabDelete", value);
		enableRibbonCommands.Add("BDCAdminManageTabActionManagementGroup", value: false);
		enableRibbonCommands.Add("BDCAdminManageTabAddAction", value: false);
		enableRibbonCommands.Add("BDCAdminManageTabCloseView", value: true);
		enableRibbonCommands.Add("BDCAdminManageTabCloseGroup", value: true);
	}

	protected override void InitializeGridView()
	{
	}

	protected override void ConfigureRibbon()
	{
	}

	private void InitializeEntityView()
	{
		try
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Columns.Add("Name", BDCItems.stringType);
			dataTable.Columns.Add("Application", BDCItems.stringType);
			dataTable.Columns.Add("Id", BDCItems.stringType);
			dataTable.Columns.Add("Url", BDCItems.stringType);
			dataTable.Columns.Add("LobSystem", BDCItems.stringType);
			dataTable.Columns.Add("AppId", BDCItems.stringType);
			dataTable.Columns.Add("EntityName", BDCItems.stringType);
			dataTable.Columns.Add("EntityNameUrlKey", BDCItems.stringType);
			dataTable.Columns.Add("Namespace", BDCItems.stringType);
			dataTable.Columns.Add("NamespaceUrlKey", BDCItems.stringType);
			dataTable.Columns.Add("Version", BDCItems.stringType);
			dataTable.Columns.Add("DefaultAction", BDCItems.stringType);
			dataTable.Columns.Add("DefaultActionEncodedUrl", BDCItems.stringType);
			dataTable.Columns.Add("DisplayName", BDCItems.stringType);
			if (HasModelNameQueryString && CurrentModel != null)
			{
				FillTableWithEntities(dataTable, RetrieveOnlyActiveEntities(CurrentModel.AllEntities));
			}
			else if (HasLobNameQueryString && CurrentLobSystem != null)
			{
				FillTableWithEntities(dataTable, RetrieveOnlyActiveEntities(CurrentLobSystem.Entities));
				((Literal)(object)InfoPaneTitle).Text = SPHttpUtility.NoEncode(SPResource.GetString("BDC_LobSystemInformation", new object[0]));
			}
			else
			{
				string text = ((!IsValidSearchString(searchTextBox.Text)) ? "*" : ("*" + searchTextBox.Text + "*"));
				FillTableWithEntities(dataTable, (IEnumerable<Entity>)base.AdminCatalog.GetEntities("*", text, true));
				((Literal)(object)InfoPaneTitle).Text = SPHttpUtility.NoEncode(SPResource.GetString("BDC_ServiceApplicationInformation", new object[0]));
			}
			using DataView dataView = new DataView(dataTable);
			string text2 = GetSortField(((Control)(object)itemsGridView).ID);
			if (text2 == null)
			{
				text2 = "EntityName";
				SetSortField(((Control)(object)itemsGridView).ID, text2);
			}
			dataView.Sort = text2 + " " + GetSortDirection(((Control)(object)itemsGridView).ID);
			dataView.ApplyDefaultSort = true;
			((BaseDataBoundControl)(object)itemsGridView).DataSource = dataView;
			((Control)(object)itemsGridView).DataBind();
			itemsGridView.DataBoundHasBeenRaised = true;
			BDCItems.SetSortLinkTitles((GridView)(object)itemsGridView, SPResource.GetString("BDC_EntitiesGridTitle", new object[0]));
			AddSortArrow((GridView)(object)itemsGridView);
		}
		catch (CommunicationException e)
		{
			BDCBasePage.LogException(e, "ViewBDCApplication.InitializeEntityView");
			RedirectToErrorPage(SPResource.GetString("BDC_ServiceInternalError", new object[0]));
		}
	}

	private IEnumerable<Entity> RetrieveOnlyActiveEntities(EntityCollection allEntities)
	{
		List<Entity> list = new List<Entity>();
		foreach (Entity allEntity in allEntities)
		{
			if (allEntity.Active)
			{
				list.Add(allEntity);
			}
		}
		return list;
	}

	private DataTable FillTableWithEntities(DataTable entitiesTable, IEnumerable<Entity> entities)
	{
		if (entitiesTable == null)
		{
			throw new ArgumentNullException("entitiesTable");
		}
		if (entities == null)
		{
			throw new ArgumentNullException("entities");
		}
		foreach (Entity entity in entities)
		{
			DataRow dataRow = entitiesTable.NewRow();
			dataRow["Name"] = BDCBasePage.GetDisplayName((MetadataObject)(object)entity);
			dataRow["Application"] = BDCBasePage.GetDisplayName((MetadataObject)(object)entity.LobSystem);
			dataRow["Id"] = ((MetadataObject)entity).Id;
			if (HasModelNameQueryString)
			{
				dataRow["Url"] = string.Format(CultureInfo.InvariantCulture, "ViewBDCEntity.aspx?AppId={0}&Name={1}&Namespace={2}&ModelName={3}", base.ServiceAppIdUrlKeyValue, SPHttpUtility.UrlKeyValueEncode(((MetadataObject)entity).Name), SPHttpUtility.UrlKeyValueEncode(entity.Namespace), SPHttpUtility.UrlKeyValueEncode(base.ModelName));
			}
			else if (HasLobNameQueryString)
			{
				dataRow["Url"] = string.Format(CultureInfo.InvariantCulture, "ViewBDCEntity.aspx?AppId={0}&Name={1}&Namespace={2}&LobName={3}", base.ServiceAppIdUrlKeyValue, SPHttpUtility.UrlKeyValueEncode(((MetadataObject)entity).Name), SPHttpUtility.UrlKeyValueEncode(entity.Namespace), SPHttpUtility.UrlKeyValueEncode(base.LobName));
			}
			else
			{
				dataRow["Url"] = string.Format(CultureInfo.InvariantCulture, "ViewBDCEntity.aspx?AppId={0}&Name={1}&Namespace={2}", new object[3]
				{
					base.ServiceAppIdUrlKeyValue,
					SPHttpUtility.UrlKeyValueEncode(((MetadataObject)entity).Name),
					SPHttpUtility.UrlKeyValueEncode(entity.Namespace)
				});
			}
			dataRow["LobSystem"] = BDCBasePage.GetDisplayName((MetadataObject)(object)entity.LobSystem);
			dataRow["AppId"] = base.ServiceAppIdUrlKeyValue;
			dataRow["EntityName"] = ((MetadataObject)entity).Name;
			dataRow["EntityNameUrlKey"] = SPHttpUtility.UrlKeyValueEncode(((MetadataObject)entity).Name);
			dataRow["DisplayName"] = BDCBasePage.GetDisplayName((MetadataObject)(object)entity);
			dataRow["Namespace"] = entity.Namespace;
			dataRow["NamespaceUrlKey"] = SPHttpUtility.UrlKeyValueEncode(entity.Namespace);
			dataRow["Version"] = entity.Version.ToString();
			string entityDefaultActionUrl = BDCBasePage.GetEntityDefaultActionUrl(entity);
			dataRow["DefaultAction"] = SPHttpUtility.HtmlEncode(entityDefaultActionUrl);
			entityDefaultActionUrl = SPEncode.UrlDecodeAsUrl(entityDefaultActionUrl);
			dataRow["DefaultActionEncodedUrl"] = SPEncode.UrlEncodeAsUrl(entityDefaultActionUrl);
			entitiesTable.Rows.Add(dataRow);
		}
		return entitiesTable;
	}

	internal static bool IsValidSearchString(string searchString)
	{
		bool result = false;
		if (searchString != null && string.Compare(searchString.Trim(), SPResource.GetString("BDC_SearchApplications", new object[0]), ignoreCase: false, CultureInfo.CurrentUICulture) != 0)
		{
			result = true;
		}
		return result;
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		//IL_0243: Expected O, but got Unknown
		//IL_0263: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		if (string.IsNullOrEmpty(eventArgument))
		{
			throw new ArgumentNullException("eventArgument");
		}
		if (BDCBasePage.ValidateFormDigest())
		{
			try
			{
				if (base.AdminCatalog == null)
				{
					ULS.SendTraceTag(962998630u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)10, "AdminCatalog is null.");
				}
				else
				{
					string[] array = eventArgument.Split(',');
					if (array != null && array.Length != 0)
					{
						SPLongOperation val = new SPLongOperation((Page)this);
						try
						{
							val.Begin();
							Entity[] array2 = (Entity[])(object)new Entity[array.Length];
							for (int i = 0; i < array.Length; i++)
							{
								array2[i] = Entity.GetById(uint.Parse(array[i], CultureInfo.InvariantCulture), base.AdminCatalog);
							}
							if (CurrentModel != null)
							{
								if (((AccessControlledMetadataObject)CurrentModel).GetAccessControlList().AccessCheck((BdcRights)2))
								{
									Entity[] array3 = array2;
									foreach (Entity val2 in array3)
									{
										CurrentModel.RemoveEntity(val2);
									}
								}
								else
								{
									SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
								}
								val.End(string.Format(CultureInfo.InvariantCulture, "ViewBDCApplication.aspx?AppId={0}&ModelName={1}", new object[2]
								{
									base.ServiceAppIdUrlKeyValue,
									SPHttpUtility.UrlKeyValueEncode(base.ModelName)
								}));
							}
							else
							{
								Entity[] array4 = array2;
								foreach (Entity val3 in array4)
								{
									if (((AccessControlledMetadataObject)val3).GetAccessControlList().AccessCheck((BdcRights)2))
									{
										Entity.DeleteAllVersions(val3.Namespace, ((MetadataObject)val3).Name, base.AdminCatalog);
									}
									else
									{
										SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
									}
								}
								if (CurrentLobSystem != null)
								{
									val.End(string.Format(CultureInfo.InvariantCulture, "ViewBDCApplication.aspx?AppId={0}&LobName={1}", new object[2] { base.ServiceAppIdUrlKeyValue, base.LobNameUrlKeyValue }));
								}
								else if (HasLobNameQueryString)
								{
									val.End("ViewBDCLobSystems.aspx?AppId=" + base.ServiceAppIdUrlKeyValue);
								}
								else
								{
									val.End("ViewBDCApplication.aspx?AppId=" + base.ServiceAppIdUrlKeyValue);
								}
							}
							return;
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
					}
					ULS.SendTraceTag(962998632u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)10, "No selected entity found while deleting entities.");
					LabelErrorMessage.Text = SPHttpUtility.NoEncode(SPResource.GetString("BDC_EntityNotFound", new object[0]));
				}
				return;
			}
			catch (MetadataException ex)
			{
				MetadataException ex2 = ex;
				BDCBasePage.LogException((Exception)(object)ex2, "ViewBDCApplication.RaisePostBackEvent");
				RedirectToErrorPage(((Exception)(object)ex2).Message);
				return;
			}
			catch (BdcException ex3)
			{
				BdcException ex4 = ex3;
				BDCBasePage.LogException((Exception)(object)ex4, "ViewBDCApplication.RaisePostBackEvent");
				RedirectToErrorPage(((Exception)(object)ex4).Message);
				return;
			}
			catch (ArgumentException ex5)
			{
				BDCBasePage.LogException(ex5, "ViewBDCApplication.RaisePostBackEvent");
				RedirectToErrorPage(ex5.Message);
				return;
			}
			catch (FormatException e)
			{
				BDCBasePage.LogException(e, "ViewBDCApplication.RaisePostBackEvent");
				RedirectToErrorPage(SPResource.GetString("BDC_EntityIDInvalid", new object[0]));
				return;
			}
			catch (OverflowException e2)
			{
				BDCBasePage.LogException(e2, "ViewBDCApplication.RaisePostBackEvent");
				RedirectToErrorPage(SPResource.GetString("BDC_EntityIDInvalid", new object[0]));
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
