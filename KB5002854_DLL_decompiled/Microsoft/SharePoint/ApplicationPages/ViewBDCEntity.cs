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
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.ApplicationPages;

public class ViewBDCEntity : BDCItems, IPostBackEventHandler
{
	protected SPGridView associationsGridView;

	protected SPGridView actionsGridView;

	protected SPGridView filtersGridView;

	protected Label LabelErrorMessage;

	private Entity entity;

	public string Name
	{
		get
		{
			if (EntityInstance != null)
			{
				return SPEncode.HtmlEncode(((MetadataObject)EntityInstance).Name);
			}
			return string.Empty;
		}
	}

	public string ApplicationName
	{
		get
		{
			if (EntityInstance != null)
			{
				return SPEncode.HtmlEncode(BDCBasePage.GetDisplayName((MetadataObject)(object)EntityInstance.LobSystem));
			}
			return string.Empty;
		}
	}

	public string IsCrawlable
	{
		get
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Invalid comparison between Unknown and I4
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Invalid comparison between Unknown and I4
			foreach (Method method in EntityInstance.Methods)
			{
				foreach (MethodInstance methodInstance in method.MethodInstances)
				{
					if ((int)methodInstance.MethodInstanceType == 5)
					{
						return SPResource.GetString("BDC_Yes", new object[0]);
					}
					if ((int)methodInstance.MethodInstanceType == 1 && BDCAdminHelper.FindProperty("RootFinder", (MetadataObject)(object)methodInstance) != null)
					{
						return SPResource.GetString("BDC_Yes", new object[0]);
					}
				}
			}
			return SPResource.GetString("BDC_No", new object[0]);
		}
	}

	protected string ActionIds => SPRequestParameterUtility.GetValue<string>(base.Request, "ActionIds", (SPRequestParameterSource)1);

	private Entity EntityInstance
	{
		get
		{
			if (entity == null)
			{
				if (base.AdminCatalog == null)
				{
					return null;
				}
				entity = base.AdminCatalog.GetEntity(base.EntityNamespace, base.EntityName);
			}
			return entity;
		}
	}

	protected Model CurrentModel
	{
		get
		{
			if (string.IsNullOrEmpty(base.ModelName))
			{
				return null;
			}
			if (base.AdminCatalog == null)
			{
				return null;
			}
			return base.AdminCatalog.GetModel(base.ModelName);
		}
	}

	private static string PageQuery => SPAlternateUrl.ContextUri.Query;

	protected string EntityVersion
	{
		get
		{
			if (EntityInstance != null)
			{
				return SPHttpUtility.HtmlEncode(EntityInstance.Version.ToString());
			}
			return string.Empty;
		}
	}

	protected string EntityDisplayName
	{
		get
		{
			if (EntityInstance == null)
			{
				return string.Empty;
			}
			return SPHttpUtility.HtmlEncode(BDCBasePage.GetDisplayName((MetadataObject)(object)EntityInstance));
		}
	}

	protected string EntityNamespaceHTMLEncoded
	{
		get
		{
			if (EntityInstance == null)
			{
				return string.Empty;
			}
			return SPHttpUtility.HtmlEncode(EntityInstance.Namespace);
		}
	}

	protected string EncodedEntityDefaultActionUrl
	{
		get
		{
			if (EntityInstance == null)
			{
				return null;
			}
			string entityDefaultActionUrl = BDCBasePage.GetEntityDefaultActionUrl(EntityInstance);
			if (entityDefaultActionUrl.Length > 0)
			{
				return SPHttpUtility.HtmlEncode(entityDefaultActionUrl);
			}
			return SPHttpUtility.NoEncode(SPResource.GetString("BDC_None", new object[0]));
		}
	}

	protected string ModelNames
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder(200);
			bool flag = true;
			if (EntityInstance != null)
			{
				foreach (Model model in EntityInstance.Models)
				{
					if (!flag)
					{
						stringBuilder.Append(", ");
					}
					else
					{
						flag = false;
					}
					stringBuilder.Append(((MetadataObject)model).Name);
				}
			}
			return SPHttpUtility.HtmlEncode(stringBuilder.ToString());
		}
	}

	protected override void OnLoad(EventArgs args)
	{
		//IL_005f: Expected O, but got Unknown
		try
		{
			if (string.IsNullOrEmpty(base.EntityName))
			{
				throw new ArgumentException(SPResource.GetString("BDC_EntityNameNotFound", new object[0]));
			}
			if (string.IsNullOrEmpty(base.EntityNamespace))
			{
				throw new ArgumentException(SPResource.GetString("BDC_EntityNamespaceNotFound", new object[0]));
			}
			base.OnLoad(args);
			InitializeEntityDetailGridView();
			ConfigureEntityDetailRibbon();
		}
		catch (MetadataException ex)
		{
			MetadataException ex2 = ex;
			BDCBasePage.LogException((Exception)(object)ex2, "ViewBDCEntity.OnLoad");
			RedirectToErrorPage(((Exception)(object)ex2).Message);
		}
		catch (FormatException e)
		{
			BDCBasePage.LogException(e, "ViewBDCEntity.OnLoad");
			RedirectToErrorPage(SPResource.GetString("BDC_EntityIDInvalid", new object[0]));
		}
		catch (OverflowException e2)
		{
			BDCBasePage.LogException(e2, "ViewBDCEntity.OnLoad");
			RedirectToErrorPage(SPResource.GetString("BDC_EntityIDInvalid", new object[0]));
		}
		catch (CommunicationException e3)
		{
			BDCBasePage.LogException(e3, "ViewBDCEntity.OnLoad");
			RedirectToErrorPage(SPResource.GetString("BDC_ServiceInternalError", new object[0]));
		}
		catch (Exception ex3)
		{
			if (!(ex3 is ThreadAbortException))
			{
				BDCBasePage.LogException(ex3, "ViewBDCEntity.OnLoad");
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
			((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.ApplicationManagement");
			((Ribbon)(object)ribbon).TrimById("Ribbon.BDCAdmin.PermissionManagement.AssignAdmins");
		}
		SetInitialViewName(SPResource.GetString("BDC_Ribbon_SelectView", new object[0]));
	}

	protected override void ConfigureRibbon()
	{
	}

	protected void ConfigureEntityDetailRibbon()
	{
		bool value = HasAction();
		enableRibbonCommands = new Dictionary<string, bool>();
		enableRibbonCommands.Add("BDCAdminTab", value: true);
		enableRibbonCommands.Add("BDCManageApplicationModels", base.FoundServiceApp);
		enableRibbonCommands.Add("BDCImportModel", value: true);
		enableRibbonCommands.Add("BDCManagePermissions", base.FoundServiceApp);
		enableRibbonCommands.Add("BDCSetPermissons", value: true);
		enableRibbonCommands.Add("BDCAssignAdmins", value: true);
		enableRibbonCommands.Add("BDCManageViews", base.FoundServiceApp);
		enableRibbonCommands.Add("BDCSelectView", value: true);
		enableRibbonCommands.Add("ViewApplicationModels", value: true);
		enableRibbonCommands.Add("ViewLobSystems", value: true);
		enableRibbonCommands.Add("ViewEntities", value: true);
		enableRibbonCommands.Add("BDCAdminManageTab", value: true);
		enableRibbonCommands.Add("BDCAdminManageTabApplicationManagementGroup", value: true);
		enableRibbonCommands.Add("BDCAdminManageTabDelete", value: true);
		enableRibbonCommands.Add("BDCAdminManageTabActionManagementGroup", value: true);
		enableRibbonCommands.Add("BDCAdminManageTabAddAction", value: true);
		enableRibbonCommands.Add("BDCAdminManageTabEditAction", value);
		enableRibbonCommands.Add("BDCAdminManageTabDeleteAction", value);
		enableRibbonCommands.Add("BDCAdminManageTabCloseGroup", value: true);
		enableRibbonCommands.Add("BDCAdminManageTabCloseView", value: true);
	}

	protected override void InitializeGridView()
	{
	}

	protected void InitializeEntityDetailGridView()
	{
		if (EntityInstance.HasSpecificFinder())
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Columns.Add("Name", BDCItems.stringType);
			dataTable.Columns.Add("Type", BDCItems.stringType);
			dataTable.Columns.Add("DisplayByDefault", BDCItems.stringType);
			dataTable.Columns.Add("Id", BDCItems.stringType);
			FieldTypeDescriptorCollection val = null;
			val = EntityInstance.GetDefaultSpecificFinderView().Fields;
			foreach (TypeDescriptor item in val)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["Name"] = BDCBasePage.GetDisplayName((MetadataObject)(object)item);
				dataRow["Type"] = item.TypeName;
				dataRow["DisplayByDefault"] = ((BDCAdminHelper.GetPropertyValue("DisplayByDefault", (MetadataObject)(object)item) == null) ? SPHttpUtility.NoEncode(SPResource.GetString("BDC_No", new object[0])) : SPHttpUtility.NoEncode(SPResource.GetString("BDC_Yes", new object[0])));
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
			BDCItems.SetSortLinkTitles((GridView)(object)itemsGridView, SPResource.GetString("BDC_FieldsGridTitle", new object[0]));
			AddSortArrow((GridView)(object)itemsGridView);
		}
		else
		{
			((BaseDataBoundControl)(object)itemsGridView).DataSource = null;
			((Control)(object)itemsGridView).DataBind();
		}
		InitializeRelationships();
		InitializeActions();
		InitializeFilters();
	}

	private bool HasAction()
	{
		if (EntityInstance == null)
		{
			return false;
		}
		using (IEnumerator<Action> enumerator = EntityInstance.Actions.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				_ = enumerator.Current;
				return true;
			}
		}
		return false;
	}

	private void InitializeFilters()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("Name", BDCItems.stringType);
		dataTable.Columns.Add("Type", BDCItems.stringType);
		foreach (MethodInstance methodInstance in EntityInstance.MethodInstances)
		{
			if ((int)methodInstance.MethodInstanceType != 1)
			{
				continue;
			}
			foreach (FilterDescriptor filterDescriptor in methodInstance.Method.FilterDescriptors)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["Name"] = BDCBasePage.GetDisplayName((MetadataObject)(object)filterDescriptor);
				dataRow["Type"] = BDCAdminHelper.GetFilterTypeLocalizedName(filterDescriptor.Type);
				dataTable.Rows.Add(dataRow);
			}
		}
		using DataView dataView = new DataView(dataTable);
		string text = GetSortField(((Control)(object)filtersGridView).ID);
		if (text == null)
		{
			text = "Name";
			SetSortField(((Control)(object)filtersGridView).ID, text);
		}
		dataView.Sort = text + " " + GetSortDirection(((Control)(object)filtersGridView).ID);
		dataView.ApplyDefaultSort = true;
		((BaseDataBoundControl)(object)filtersGridView).DataSource = dataView;
		((Control)(object)filtersGridView).DataBind();
		filtersGridView.DataBoundHasBeenRaised = true;
		BDCItems.SetSortLinkTitles((GridView)(object)filtersGridView, SPResource.GetString("BDC_FiltersGridTitle", new object[0]));
		AddSortArrow((GridView)(object)filtersGridView);
	}

	private void InitializeActions()
	{
		//IL_00bc: Expected O, but got Unknown
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("Name", BDCItems.stringType);
		dataTable.Columns.Add("Default", BDCItems.stringType);
		dataTable.Columns.Add("ImageUrl", BDCItems.stringType);
		dataTable.Columns.Add("Url", BDCItems.stringType);
		dataTable.Columns.Add("ActionUrl", BDCItems.stringType);
		dataTable.Columns.Add("Id", BDCItems.stringType);
		string value = string.Empty;
		try
		{
			if (EntityInstance.ContainsDefaultAction())
			{
				value = EntityInstance.DefaultAction.Name;
			}
		}
		catch (MetadataObjectNotFoundException ex)
		{
			MetadataObjectNotFoundException e = ex;
			BDCBasePage.LogException((Exception)(object)e, "ViewBDCEntity::InitializeActions()");
		}
		foreach (Action action in EntityInstance.Actions)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["Name"] = SPHttpUtility.NoEncode(action.Name);
			dataRow["Default"] = (action.Name.Equals(value, StringComparison.Ordinal) ? SPResource.GetString("BDC_Yes", new object[0]) : SPResource.GetString("BDC_No", new object[0]));
			string value2 = "/_layouts/images/blank.gif";
			if (!string.IsNullOrEmpty(action.ImageUrl))
			{
				value2 = BdcClientUtil.GetMappedUrl(action.ImageUrl);
				value2 = BDCBasePage.EncodeUrl(value2);
			}
			dataRow["ImageUrl"] = value2;
			dataRow["ActionUrl"] = BDCBasePage.EncodeUrl(BdcClientUtil.GetMappedUrl(action.Url));
			StringBuilder stringBuilder = new StringBuilder("EditBDCAction.aspx?Name=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(base.EntityName));
			stringBuilder.Append("&Namespace=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(base.EntityNamespace));
			stringBuilder.Append("&AppId=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(base.ServiceApplicationId));
			if (!string.IsNullOrEmpty(base.ModelName))
			{
				stringBuilder.Append("&ModelName=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(base.ModelName));
			}
			else if (!string.IsNullOrEmpty(base.LobName))
			{
				stringBuilder.Append("&LobName=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(base.LobName));
			}
			stringBuilder.Append("&ActionId=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(((MetadataObject)action).Id.ToString(CultureInfo.InvariantCulture)));
			dataRow["Url"] = stringBuilder.ToString();
			dataRow["Id"] = ((MetadataObject)action).Id.ToString(CultureInfo.InvariantCulture);
			dataTable.Rows.Add(dataRow);
		}
		using DataView dataView = new DataView(dataTable);
		string text = GetSortField(((Control)(object)actionsGridView).ID);
		if (text == null)
		{
			text = "Name";
			SetSortField(((Control)(object)actionsGridView).ID, text);
		}
		dataView.Sort = text + " " + GetSortDirection(((Control)(object)actionsGridView).ID);
		dataView.ApplyDefaultSort = true;
		((BaseDataBoundControl)(object)actionsGridView).DataSource = dataView;
		((Control)(object)actionsGridView).DataBind();
		actionsGridView.DataBoundHasBeenRaised = true;
		BDCItems.SetSortLinkTitles((GridView)(object)actionsGridView, SPResource.GetString("BDC_ActionsGridTitle", new object[0]));
		AddSortArrow((GridView)(object)actionsGridView);
	}

	private void InitializeRelationships()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("Name", BDCItems.stringType);
		dataTable.Columns.Add("RelatedTo", BDCItems.stringType);
		dataTable.Columns.Add("RoleInRelationship", BDCItems.stringType);
		AssociationCollection associationsWithEntityAsDestination = EntityInstance.AssociationsWithEntityAsDestination;
		foreach (Association item in associationsWithEntityAsDestination)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["Name"] = BDCBasePage.GetDisplayName((MetadataObject)(object)item);
			dataRow["RoleInRelationship"] = SPResource.GetString("BDC_Destination", new object[0]);
			StringBuilder stringBuilder = new StringBuilder(100);
			foreach (EntityReference sourceEntityReference in item.SourceEntityReferences)
			{
				stringBuilder.Append(sourceEntityReference.Name);
				stringBuilder.Append(",");
			}
			dataRow["RelatedTo"] = stringBuilder.ToString().Substring(0, stringBuilder.Length - 1);
			dataTable.Rows.Add(dataRow);
		}
		associationsWithEntityAsDestination = EntityInstance.AssociationsWithEntityAsSource;
		foreach (Association item2 in associationsWithEntityAsDestination)
		{
			DataRow dataRow2 = dataTable.NewRow();
			dataRow2["Name"] = BDCBasePage.GetDisplayName((MetadataObject)(object)item2);
			dataRow2["RoleInRelationship"] = SPResource.GetString("BDC_Source", new object[0]);
			dataRow2["RelatedTo"] = item2.DestinationEntityReference.Name;
			dataTable.Rows.Add(dataRow2);
		}
		using DataView dataView = new DataView(dataTable);
		string text = GetSortField(((Control)(object)associationsGridView).ID);
		if (text == null)
		{
			text = "Name";
			SetSortField(((Control)(object)associationsGridView).ID, text);
		}
		dataView.Sort = text + " " + GetSortDirection(((Control)(object)associationsGridView).ID);
		dataView.ApplyDefaultSort = true;
		((BaseDataBoundControl)(object)associationsGridView).DataSource = dataView;
		((Control)(object)associationsGridView).DataBind();
		associationsGridView.DataBoundHasBeenRaised = true;
		BDCItems.SetSortLinkTitles((GridView)(object)associationsGridView, SPResource.GetString("BDC_RelationshipsGridTitle", new object[0]));
		AddSortArrow((GridView)(object)associationsGridView);
	}

	public void SortRelationships(object sender, GridViewSortEventArgs args)
	{
		SetSortParameters((Control)(object)associationsGridView, args);
		InitializeGridView();
		ConfigureRibbon();
	}

	public void SortActions(object sender, GridViewSortEventArgs args)
	{
		SetSortParameters((Control)(object)actionsGridView, args);
		InitializeGridView();
		ConfigureRibbon();
	}

	public void SortFilters(object sender, GridViewSortEventArgs args)
	{
		SetSortParameters((Control)(object)filtersGridView, args);
		InitializeGridView();
		ConfigureRibbon();
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		//IL_0158: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		if (BDCBasePage.ValidateFormDigest())
		{
			if (base.AdminCatalog == null)
			{
				throw new ArgumentException(SPResource.GetString("BDC_AdminCatalogIsNull", new object[0]));
			}
			try
			{
				AdminOperations adminOperations = (AdminOperations)Enum.Parse(typeof(AdminOperations), eventArgument, ignoreCase: true);
				if (((AccessControlledMetadataObject)EntityInstance).GetAccessControlList().AccessCheck((BdcRights)2))
				{
					SPLongOperation val = new SPLongOperation((Page)this);
					try
					{
						val.Begin();
						switch (adminOperations)
						{
						case AdminOperations.DeleteAction:
						{
							string[] array = ActionIds.Split(new char[1] { ',' }, StringSplitOptions.None);
							string[] array2 = array;
							foreach (string s in array2)
							{
								uint num = uint.Parse(s, CultureInfo.InvariantCulture);
								Action byId = Action.GetById(num, base.AdminCatalog);
								((MetadataObject)byId).Delete();
							}
							val.End("ViewBDCEntity.aspx" + PageQuery);
							break;
						}
						case AdminOperations.DeleteEntity:
							((MetadataObject)EntityInstance).Delete();
							if (CurrentModel != null)
							{
								val.End(string.Format(CultureInfo.InvariantCulture, "ViewBDCApplication.aspx?AppId={0}&ModelName={1}", new object[2] { base.ServiceAppIdUrlKeyValue, base.ModelName }));
							}
							else
							{
								val.End("ViewBDCApplication.aspx?AppId=" + base.ServiceAppIdUrlKeyValue);
							}
							break;
						}
						return;
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
				return;
			}
			catch (MetadataException ex)
			{
				MetadataException e = ex;
				BDCBasePage.LogException((Exception)(object)e, "BDCApplications.RaisePostBackEvent");
				return;
			}
			catch (FormatException e2)
			{
				BDCBasePage.LogException(e2, "BDCApplications.RaisePostBackEvent");
				RedirectToErrorPage(SPResource.GetString("BDC_LobSystemInstanceIDInvalid", new object[0]));
				return;
			}
			catch (OverflowException e3)
			{
				BDCBasePage.LogException(e3, "BDCApplications.RaisePostBackEvent");
				RedirectToErrorPage(SPResource.GetString("BDC_LobSystemIDInvalid", new object[0]));
				return;
			}
			catch (CommunicationException e4)
			{
				BDCBasePage.LogException(e4, "BDCApplications.RaisePostBackEvent");
				RedirectToErrorPage(SPResource.GetString("BDC_ServiceInternalError", new object[0]));
				return;
			}
			catch (Exception ex2)
			{
				if (!(ex2 is ThreadAbortException))
				{
					BDCBasePage.LogException(ex2, "BDCApplications.RaisePostBackEvent");
					RedirectToErrorPage(ex2.Message);
				}
				return;
			}
		}
		RedirectToErrorPage(SPResource.GetString("BDC_PageDigestInvalid", new object[0]), showRefreshLink: true);
	}
}
