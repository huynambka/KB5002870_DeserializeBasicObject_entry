using System;
using System.Collections;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ServerPage : OperationsPage
{
	protected ServerSelector Selector;

	protected Menu MenuViewSelector;

	protected GridView GvItems;

	protected HtmlInputHidden CurrentRoleName;

	protected Label ServerRole;

	private ServiceInstanceViewType? m_currentView = null;

	protected ServiceInstanceViewType CurrentView
	{
		get
		{
			if (!m_currentView.HasValue)
			{
				ServiceInstanceViewType? value = SPRequestParameterUtility.GetValue<ServiceInstanceViewType?>(base.Request, "View");
				if (value.HasValue)
				{
					m_currentView = value.Value;
				}
				else
				{
					m_currentView = ServiceInstanceViewType.Configurable;
				}
			}
			return m_currentView.Value;
		}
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
		if (!base.IsPostBack)
		{
			string value = SPRequestParameterUtility.GetValue<string>(base.Request, "RoleName");
			if (!string.IsNullOrEmpty(value))
			{
				CurrentRoleName.Value = SPHttpUtility.HtmlEncode(value);
			}
		}
	}

	protected void GvItems_DataBound(object sender, EventArgs e)
	{
		ArrayList arrayList = new ArrayList();
		foreach (GridViewRow row in GvItems.Rows)
		{
			if (row.RowType != DataControlRowType.DataRow)
			{
				continue;
			}
			string text = SPHttpUtility.AddQuote(SPHttpUtility.EcmaScriptStringLiteralEncode(row.ClientID));
			SPPageContentManager.RegisterArrayDeclaration(Page, "ServiceRoleIds_All", text);
			string text2 = GvItems.DataKeys[row.RowIndex].Value as string;
			if (string.IsNullOrEmpty(text2))
			{
				continue;
			}
			string[] array = text2.Split(',');
			foreach (string text3 in array)
			{
				int num = arrayList.IndexOf(text3);
				if (num < 0)
				{
					SPPageContentManager.RegisterArrayDeclaration(Page, "ServiceRoleNames", SPHttpUtility.AddQuote(SPHttpUtility.EcmaScriptStringLiteralEncode(text3)));
					num = arrayList.Add(text3);
				}
				SPPageContentManager.RegisterArrayDeclaration(Page, "ServiceRoleIds_" + num.ToString(CultureInfo.InvariantCulture), text);
			}
		}
		for (int j = 0; j < arrayList.Count; j++)
		{
			SPPageContentManager.RegisterArrayDeclaration(Page, "ServiceRoleArrays", "ServiceRoleIds_" + j.ToString(CultureInfo.InvariantCulture));
		}
	}

	protected void OnObjectModelAction(object sender, ObjectModelActionEventArgs e)
	{
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected O, but got Unknown
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected O, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		string text = SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/Server.aspx", "ServerId", ((ContextSelector<SPServer>)(object)Selector).CurrentId);
		text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "View", CurrentView.ToString());
		text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "RoleName", CurrentRoleName.Value.ToString());
		if (!Enum.TryParse<ServiceInstanceOperation>(e.Operation, out var result))
		{
			throw new ArgumentException("Invalid operation");
		}
		SPPersistedObject persistedObject = e.PersistedObject;
		SPServiceInstance val = (SPServiceInstance)(object)((persistedObject is SPServiceInstance) ? persistedObject : null);
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
			}
			if (((SPPersistedObject)((ContextSelector<SPServer>)(object)Selector).CurrentItem).Id == ((SPPersistedObject)SPServer.Local).Id)
			{
				SPLongOperation val2 = new SPLongOperation((Page)this);
				val2.Begin();
				SPObjectStatus status = ((SPPersistedObject)val).Status;
				try
				{
					switch (result)
					{
					case ServiceInstanceOperation.Provision:
						status = (SPObjectStatus)1;
						((SPPersistedObject)val).Provision();
						break;
					case ServiceInstanceOperation.Unprovision:
						status = (SPObjectStatus)0;
						((SPPersistedObject)val).Unprovision();
						break;
					case ServiceInstanceOperation.Reprovision:
						status = (SPObjectStatus)0;
						((SPPersistedObject)val).Unprovision();
						status = (SPObjectStatus)1;
						((SPPersistedObject)val).Provision();
						break;
					case ServiceInstanceOperation.Fix:
						SPServerRoleManager.LocalOrThrow.ConfigureServiceInstance(val);
						break;
					default:
						throw new ArgumentException("Invalid operation");
					}
				}
				catch (Exception ex)
				{
					ULSEvent.eventWSSServiceProvisionFailed.Send(((SPPersistedObject)val).Name, ((SPPersistedObject)val.Service).TypeName, SPServer.Local.Address, ex.Message);
					((SPPersistedObject)val).Status = status;
					((SPPersistedObject)val).Update();
					throw;
				}
				val2.End(text, (SPRedirectFlags)1, Context, (string)null);
			}
			else
			{
				switch (result)
				{
				case ServiceInstanceOperation.Fix:
					SPServerRoleManager.ConfigureServiceInstanceOnServer(val.Server, val.Service);
					break;
				case ServiceInstanceOperation.Provision:
				case ServiceInstanceOperation.Unprovision:
				case ServiceInstanceOperation.Reprovision:
				{
					SPServiceInstanceJobDefinition val3 = new SPServiceInstanceJobDefinition(val, (SPServiceInstanceJobKind)result);
					((SPJobDefinition)val3).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
					((SPPersistedObject)val3).Update();
					break;
				}
				default:
					throw new ArgumentException("Invalid operation");
				}
			}
		}
		SPUtility.Redirect(text, (SPRedirectFlags)1, Context);
	}

	protected void Selector_ContextChange(object sender, EventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		SPServer currentItem = ((ContextSelector<SPServer>)(object)Selector).CurrentItem;
		if ((SPPersistedObject)(object)currentItem == (SPPersistedObject)null)
		{
			ServerRole.Text = string.Empty;
		}
		else
		{
			ServerRole.Text = SPServerRoleManager.GetServerRoleName(currentItem.Role);
		}
	}
}
