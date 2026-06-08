using System;
using System.Collections;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class ServiceInstanceDataSourceView : DataTableDataSourceView
{
	protected const string ActionLinkColumnName = "ActionLink";

	protected const string RolesColumnName = "Roles";

	protected const string CompliantColumnName = "Compliant";

	protected const string CompliantContentColumnName = "CompliantContent";

	private bool isCurrentUserMachineAdmin;

	private ServiceInstanceViewType m_view;

	private SPServer m_server;

	private static readonly string[] s_columnNames = new string[7] { "Type", "ManageLink", "Status", "Compliant", "CompliantContent", "ActionLink", "Roles" };

	protected ActionLinkDataSourceControl Owner => ((AdministrationDataSourceView)this).Owner as ActionLinkDataSourceControl;

	protected override string DefaultSortExpression => "Type ASC";

	protected override string[] ColumnNames => s_columnNames;

	public ServiceInstanceDataSourceView(ActionLinkDataSourceControl owner, string viewName, HttpContext context)
		: base((DataSourceControl)owner, viewName, context)
	{
		isCurrentUserMachineAdmin = SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin();
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		string value = (string)parameterValues["View"];
		if (!string.IsNullOrEmpty(value))
		{
			m_view = (ServiceInstanceViewType)Enum.Parse(typeof(ServiceInstanceViewType), value);
		}
		else
		{
			m_view = ServiceInstanceViewType.Configurable;
		}
		m_server = AdministrationDataSourceView.GetFarmObject<SPServer>(parameterValues, "ServerId");
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Invalid comparison between Unknown and I4
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected I4, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Invalid comparison between Unknown and I4
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Invalid comparison between Unknown and I4
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Expected O, but got Unknown
		if (!((SPPersistedObject)(object)m_server != (SPPersistedObject)null))
		{
			return;
		}
		foreach (SPServiceInstance item in (SPPersistedObjectCollection<SPServiceInstance>)(object)m_server.ServiceInstances)
		{
			bool flag = !item.SystemService && !item.Service.Required;
			if (((SPPersistedObject)item).Name == SPConstants.AdminObjectName)
			{
				flag = true;
			}
			if (item.Hidden || (m_view == ServiceInstanceViewType.Configurable && !flag) || (m_view == ServiceInstanceViewType.Automatic && flag))
			{
				continue;
			}
			DataRow dataRow = table.NewRow();
			table.Rows.Add(dataRow);
			dataRow["Type"] = SPHttpUtility.HtmlEncode(((SPPersistedObject)item).TypeName);
			dataRow["ManageLink"] = Owner.RenderActionLink(item.ManageLink, "Manage", (SPPersistedObject)(object)item, ((SPPersistedObject)item).TypeName);
			if (!(item is SPAdministrationServiceInstance) && !(item is SPTimerServiceInstance))
			{
				if (item.TimerJobError && (int)((SPPersistedObject)item).Status != 4 && (int)((SPPersistedObject)item).Status != 3)
				{
					if ((int)((SPPersistedObject)item).Status == 0)
					{
						dataRow["Status"] = "<span class='ms-errorcolor'>" + SPHttpUtility.HtmlEncode(SPResource.GetString("ErrorUnprovisioning", new object[0])) + "</span>";
					}
					else
					{
						dataRow["Status"] = "<span class='ms-errorcolor'>" + SPHttpUtility.HtmlEncode(SPResource.GetString("ErrorProvisioning", new object[0])) + "</span>";
					}
				}
				else
				{
					SPObjectStatus status = ((SPPersistedObject)item).Status;
					switch ((int)status)
					{
					case 0:
					case 4:
						dataRow["Status"] = "<span class='ms-successcolor'>" + SPHttpUtility.HtmlEncode(AdminUtil.GetStatusDisplayName(((SPPersistedObject)item).Status)) + "</span>";
						break;
					case 1:
					case 2:
					case 3:
						dataRow["Status"] = "<span class='ms-errorcolor'>" + SPHttpUtility.HtmlEncode(AdminUtil.GetStatusDisplayName(((SPPersistedObject)item).Status)) + "</span>";
						break;
					default:
						dataRow["Status"] = SPHttpUtility.HtmlEncode(AdminUtil.GetStatusDisplayName(((SPPersistedObject)item).Status));
						break;
					}
				}
			}
			if ((int)m_server.Role != 8 && ((SPPersistedObject)item).Name != SPConstants.AdminObjectName)
			{
				bool flag2 = SPServerRoleManager.IsCompliantWithMinRole(item) != false;
				dataRow["Compliant"] = (flag2 ? 1 : 0);
				if (flag2)
				{
					dataRow["CompliantContent"] = string.Format("<span>{0}</span>", SPHttpUtility.HtmlEncode(AdminUtil.GetResource("server_compliant_yes")));
				}
				else
				{
					string text = string.Format("<span>{0}</span>", SPHttpUtility.HtmlEncode(AdminUtil.GetResource("server_compliant_no")));
					if (isCurrentUserMachineAdmin)
					{
						string resource = AdminUtil.GetResource("server_fix_incompliant_confirm_text");
						SPActionLink actionLink = new SPActionLink((SPActionLinkType)2, (string)null, resource);
						string text2 = Owner.RenderActionLink(actionLink, ServiceInstanceOperation.Fix.ToString(), (SPPersistedObject)(object)item, AdminUtil.GetResource("server_compliant_fix"));
						text = text + " (" + text2 + ")";
					}
					dataRow["CompliantContent"] = text;
				}
			}
			if (!item.SystemService && !(item is SPAdministrationServiceInstance) && !(item is SPTimerServiceInstance) && (SPPersistedObject)(object)((SPPersistedObjectCollection<SPServiceInstance>)(object)m_server.ServiceInstances).GetValue<SPTimerServiceInstance>() != (SPPersistedObject)null && isCurrentUserMachineAdmin)
			{
				string actionLink2 = GetActionLink(item);
				if (actionLink2 != null)
				{
					dataRow["ActionLink"] = actionLink2;
				}
			}
			if (item.Roles != null)
			{
				dataRow["Roles"] = string.Join(",", (string[])item.Roles);
			}
		}
	}

	private string GetActionLink(SPServiceInstance serviceInstance)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected I4, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)serviceInstance == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceInstance");
		}
		string text = SPResource.GetString("Unprovision", new object[0]);
		string text2 = SPResource.GetString("Provision", new object[0]);
		string resource = AdminUtil.GetResource("server_restart_service");
		if ((int)m_server.Role == 8 || ((SPPersistedObject)serviceInstance).Name == SPConstants.AdminObjectName || SPServerRoleManager.IsCompliantWithMinRole(serviceInstance) != true)
		{
			SPObjectStatus status = ((SPPersistedObject)serviceInstance).Status;
			switch ((int)status)
			{
			case 1:
			case 2:
				return Owner.RenderActionLink(serviceInstance.ProvisionLink, ServiceInstanceOperation.Provision.ToString(), (SPPersistedObject)(object)serviceInstance, text2);
			case 0:
				return Owner.RenderActionLink(serviceInstance.UnprovisionLink, ServiceInstanceOperation.Unprovision.ToString(), (SPPersistedObject)(object)serviceInstance, text);
			}
		}
		else if ((int)((SPPersistedObject)serviceInstance).Status == 0)
		{
			return Owner.RenderActionLink(serviceInstance.ReprovisionLink, ServiceInstanceOperation.Reprovision.ToString(), (SPPersistedObject)(object)serviceInstance, resource);
		}
		return null;
	}
}
