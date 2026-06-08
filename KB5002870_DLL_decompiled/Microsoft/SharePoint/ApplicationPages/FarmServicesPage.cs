using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class FarmServicesPage : OperationsPage
{
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	private class FarmServicesView : DataTableDataSourceView
	{
		internal const string EnableServiceAutoProvision = "EnableServiceAutoProvision";

		internal const string DisableServiceAutoProvision = "DisableServiceAutoProvision";

		internal const string FixNotCompliant = "FixNotCompliant";

		private const string AutoProvisionColumnName = "AutoProvision";

		private const string ActionColumnName = "Action";

		private const string CompliantColumnName = "Compliant";

		private const string CompliantColumnFlag = "CompliantFlag";

		private ServiceInstanceViewType viewType;

		private bool isCurrentUserMachineAdmin;

		protected override string[] ColumnNames => new string[5] { "Type", "AutoProvision", "Action", "Compliant", "CompliantFlag" };

		protected override string DefaultSortExpression => "Type ASC";

		private ActionLinkDataSourceControl Owner => ((AdministrationDataSourceView)this).Owner as ActionLinkDataSourceControl;

		public FarmServicesView(DataSourceControl owner, string viewName, HttpContext context)
			: base(owner, viewName, context)
		{
			isCurrentUserMachineAdmin = SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin();
		}

		protected override void ParseParameters(IDictionary parameterValues)
		{
			viewType = ServiceInstanceViewType.Configurable;
			string value = (string)parameterValues["View"];
			Enum.TryParse<ServiceInstanceViewType>(value, ignoreCase: true, out viewType);
		}

		protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
			{
				return;
			}
			IEnumerable<SPService> processingServices = SPServerRoleManager.GetProcessingServices();
			HashSet<SPService> hashSet = new HashSet<SPService>(processingServices);
			foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)local.Services)
			{
				if (ShouldShowService(item))
				{
					bool isProcessing = hashSet.Contains(item);
					bool? flag = SPServerRoleManager.IsServiceCompliantWithMinRole(item);
					DataRow dataRow = table.NewRow();
					table.Rows.Add(dataRow);
					dataRow["Type"] = SPHttpUtility.HtmlEncode(((SPPersistedObject)item).TypeName);
					dataRow["AutoProvision"] = GetAutoProvision(item);
					dataRow["Action"] = GetActionLink(item, isProcessing);
					dataRow["CompliantFlag"] = flag;
					dataRow["Compliant"] = GetTextOfCompliantColumn(item, flag, isProcessing);
				}
			}
		}

		private bool ShouldShowService(SPService service)
		{
			if (service.Hidden || !service.HasInstances())
			{
				return false;
			}
			if (viewType == ServiceInstanceViewType.Configurable)
			{
				if (service.SystemService || service.Required)
				{
					return false;
				}
				if (!IsConfigurableInServiceApplicationPage(service))
				{
					return false;
				}
			}
			return true;
		}

		private bool IsConfigurableInServiceApplicationPage(SPService service)
		{
			if (service.HasApplications())
			{
				return true;
			}
			IServiceAdministration serviceAdmin = (IServiceAdministration)(object)((service is IServiceAdministration) ? service : null);
			if (serviceAdmin != null)
			{
				return (from applicationType in serviceAdmin.GetApplicationTypes()
					select serviceAdmin.GetCreateApplicationLink(applicationType)).Any((SPAdministrationLink link) => link != null && !string.IsNullOrEmpty(link.Url));
			}
			return true;
		}

		private string GetAutoProvision(SPService service)
		{
			if (service is SPAdministrationService || service is SPTimerService)
			{
				return null;
			}
			if (service.AutoProvision)
			{
				return AdminUtil.GetResource("FarmServices_ServiceAutoProvisionIsOn");
			}
			return AdminUtil.GetResource("FarmServices_ServiceAutoProvisionIsOff");
		}

		private string GetActionLink(SPService service, bool isProcessing)
		{
			if (!IsUserActionable(service) || !IsConfigurableInServiceApplicationPage(service))
			{
				return null;
			}
			if (isProcessing)
			{
				return AdminUtil.GetResource("FarmServices_ServiceProcessing");
			}
			if (SPServerRoleManager.DoesServiceSupportServiceApplications(service) || ((SPPersistedObjectCollection<SPServiceApplication>)(object)service.Applications).Count > 0)
			{
				string resource = AdminUtil.GetResource("FarmServices_ManageServiceApplication");
				return string.Format(CultureInfo.InvariantCulture, "<a href='{0}'>{1}</a>", new object[2]
				{
					"/_admin/ServiceApplications.aspx",
					SPHttpUtility.HtmlEncode(resource)
				});
			}
			if (service.AutoProvision && isCurrentUserMachineAdmin)
			{
				string resource2 = AdminUtil.GetResource("FarmServices_DisableServiceAutoProvision");
				return Owner.RenderActionLink(service.DisableAutoProvisionLink, "DisableServiceAutoProvision", (SPPersistedObject)(object)service, resource2);
			}
			if (!service.AutoProvision && isCurrentUserMachineAdmin)
			{
				string resource3 = AdminUtil.GetResource("FarmServices_EnableServiceAutoProvision");
				return Owner.RenderActionLink(null, "EnableServiceAutoProvision", (SPPersistedObject)(object)service, resource3);
			}
			return string.Empty;
		}

		private string GetTextOfCompliantColumn(SPService service, bool? compliant, bool isProcessing)
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Expected O, but got Unknown
			if (!compliant.HasValue)
			{
				return null;
			}
			if (compliant == true)
			{
				string resource = AdminUtil.GetResource("ServerRole_CompliantWithAssignedRole");
				return string.Format(CultureInfo.InvariantCulture, "<span>{0}</span>", new object[1] { resource });
			}
			string resource2 = AdminUtil.GetResource("ServerRole_NotCompliantWithAssignedRole");
			string text = string.Format(CultureInfo.InvariantCulture, "<span>{0}</span>", new object[1] { resource2 });
			if (isCurrentUserMachineAdmin)
			{
				string resource3 = AdminUtil.GetResource("ServerRole_FixIncompliantServer");
				string resource4 = AdminUtil.GetResource("FarmServices_FixIncompliantServerConfirmText");
				SPActionLink actionLink = new SPActionLink((SPActionLinkType)2, (string)null, resource4);
				string text2 = Owner.RenderActionLink(actionLink, "FixNotCompliant", (SPPersistedObject)(object)service, resource3);
				string resource5 = AdminUtil.GetResource("FarmServices_ServiceProcessing");
				text = text + " (" + (isProcessing ? resource5 : text2) + ")";
			}
			return text;
		}

		private static bool IsUserActionable(SPService service)
		{
			if (!service.SystemService && !service.Required && !(service is SPAdministrationService))
			{
				return !(service is SPTimerService);
			}
			return false;
		}
	}

	protected Menu MenuViewSelector;

	private ServiceInstanceViewType? m_currentView;

	private SPLongOperation longOperation;

	protected ServiceInstanceViewType CurrentView
	{
		get
		{
			if (!m_currentView.HasValue)
			{
				m_currentView = SPRequestParameterUtility.GetValue<ServiceInstanceViewType?>(base.Request, "View") ?? ServiceInstanceViewType.Configurable;
			}
			return m_currentView.Value;
		}
	}

	public static DataTableDataSourceView GetDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
	{
		return (DataTableDataSourceView)(object)new FarmServicesView(owner, viewName, context);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		switch (CurrentView)
		{
		case ServiceInstanceViewType.Configurable:
			MenuViewSelector.Text = AdminUtil.GetResource("Server_View_Configurable");
			break;
		case ServiceInstanceViewType.Automatic:
			MenuViewSelector.Text = AdminUtil.GetResource("Server_View_Automatic");
			break;
		case ServiceInstanceViewType.All:
			MenuViewSelector.Text = AdminUtil.GetResource("Server_View_All");
			break;
		}
	}

	protected void OnObjectModelAction(object sender, ObjectModelActionEventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		SPPersistedObject persistedObject = e.PersistedObject;
		SPService val = (SPService)(object)((persistedObject is SPService) ? persistedObject : null);
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
			}
			longOperation = new SPLongOperation((Page)this);
			longOperation.Begin();
			if (e.Operation == "EnableServiceAutoProvision" || e.Operation == "DisableServiceAutoProvision")
			{
				ConfigServiceAutoProvision(val, e.Operation == "EnableServiceAutoProvision");
			}
			else if (e.Operation == "FixNotCompliant")
			{
				SPServerRoleManager.ConfigureServiceInstancesOnFarm(val, true);
			}
			RefreshPage();
		}
	}

	private void ConfigServiceAutoProvision(SPService service, bool autoProvision)
	{
		if (service.AutoProvision == autoProvision)
		{
			ULS.SendTraceTag(8209879u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)10, "Service has been auto provisioned, do not need to set auto provision again.");
			return;
		}
		service.AutoProvision = autoProvision;
		((SPPersistedObject)service).Update();
		SPServerRoleManager.ConfigureServiceInstancesOnFarm(service, !service.AutoProvision);
	}

	private void RefreshPage()
	{
		string text = SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/FarmServices.aspx", "View", CurrentView.ToString());
		if (longOperation != null)
		{
			longOperation.End(text, (SPRedirectFlags)1, Context, (string)null);
			longOperation = null;
		}
		SPUtility.Redirect(text, (SPRedirectFlags)1, Context);
	}
}
