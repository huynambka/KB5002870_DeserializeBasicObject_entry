using System;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI.CentralAdmin;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class NotesServiceInstanceSettings : Base
{
	protected Literal pageTitle;

	protected Literal pageTitleArea;

	protected Button cmdOK;

	protected Label lotusNotesInstallationSteps;

	protected IisWebServiceApplicationPoolSection ApplicationPoolSection;

	protected ButtonSection buttonSection;

	private SPServer m_Server;

	private NotesWebServiceInstance m_notesWebServiceInstance;

	private bool m_isProvision;

	private bool m_isUnProvision;

	private string serverStringId;

	private bool IsProvisionParam()
	{
		string text = base.Request.QueryString["Provision"];
		if (text != null && text.Equals("1", StringComparison.InvariantCultureIgnoreCase))
		{
			return true;
		}
		return false;
	}

	private bool IsUnprovisionParam()
	{
		string text = base.Request.QueryString["Unprovision"];
		if (text != null && text.Equals("1", StringComparison.InvariantCultureIgnoreCase))
		{
			return true;
		}
		return false;
	}

	private void Page_PreRender(object sender, EventArgs e)
	{
		((Control)(object)ApplicationPoolSection).Visible = false;
		if (m_isProvision)
		{
			if (!isNotesServiceApplicationAvailable())
			{
				((Control)(object)ApplicationPoolSection).Visible = true;
			}
			cmdOK.Text = StringResourceManager.GetString(LocStringId.ProvisionNotesServiceInstance);
			lotusNotesInstallationSteps.Text = string.Format("<br> <b>" + StringResourceManager.GetString(LocStringId.LotusNotesInstallationStepHeader) + "</b><br>" + StringResourceManager.GetString(LocStringId.LotusNotesInstallationStep1) + "<br>" + StringResourceManager.GetString(LocStringId.LotusNotesInstallationStep2) + "<br>" + StringResourceManager.GetString(LocStringId.LotusNotesInstallationStep3), string.Empty);
		}
		else if (m_isUnProvision)
		{
			cmdOK.Text = StringResourceManager.GetString(LocStringId.UnprovisionNotesServiceInstance);
			lotusNotesInstallationSteps.Text = "";
		}
		pageTitle.Text = pageTitle.Text.Replace("%1", ((SPPersistedObject)m_Server).Name);
		pageTitleArea.Text = pageTitleArea.Text.Replace("%1", ((SPPersistedObject)m_Server).Name);
	}

	private void Page_Init(object sender, EventArgs e)
	{
		m_isProvision = false;
		m_isUnProvision = false;
		if (IsUnprovisionParam())
		{
			m_isUnProvision = true;
		}
		else if (IsProvisionParam())
		{
			m_isProvision = true;
		}
		serverStringId = Page.Request.QueryString["ServerId"];
		if (serverStringId == null || serverStringId.Trim().Length == 0)
		{
			ErrorUtility.RedirectToStandardErrorPage(string.Format(StringResourceManager.GetString(LocStringId.IlegalServerIdParameter), string.Empty));
			return;
		}
		Guid guid = new Guid(serverStringId);
		m_Server = ((SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers).GetValue<SPServer>(guid);
		if ((SPPersistedObject)(object)m_Server == (SPPersistedObject)null)
		{
			ErrorUtility.RedirectToStandardErrorPage(string.Format(StringResourceManager.GetString(LocStringId.IlegalServerIdParameter), serverStringId));
		}
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Expected O, but got Unknown
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Invalid comparison between Unknown and I4
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Invalid comparison between Unknown and I4
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Expected O, but got Unknown
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Expected O, but got Unknown
		//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Expected O, but got Unknown
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Expected O, but got Unknown
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Invalid comparison between Unknown and I4
		if (!Page.IsValid)
		{
			return;
		}
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString(LocStringId.NotesServiceInstanceFailure));
		}
		NotesWebService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<NotesWebService>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
		{
			ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString(LocStringId.NotesServiceDoesNotExist));
		}
		NotesWebServiceProxy value2 = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<NotesWebServiceProxy>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value2)
		{
			ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString(LocStringId.NotesWebServiceProxyDoesNotExist));
		}
		SPServiceApplicationCollection applications = ((SPService)value).Applications;
		bool flag = false;
		string text = StringResourceManager.GetString(LocStringId.LotusNotesConnectorWebServiceName);
		foreach (NotesWebServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)applications)
		{
			flag = true;
			text = ((SPPersistedObject)item).Name;
		}
		NotesWebServiceApplication notesWebServiceApplication2 = null;
		NotesWebApplicationProxy notesWebApplicationProxy = null;
		if (!flag && m_isProvision)
		{
			SPIisWebServiceApplicationPool orCreateApplicationPool = ApplicationPoolSection.GetOrCreateApplicationPool();
			if ((SPPersistedObject)(object)orCreateApplicationPool == (SPPersistedObject)null)
			{
				throw new ArgumentNullException("notesAppPool");
			}
			notesWebServiceApplication2 = NotesWebServiceApplication.Create(text, value, orCreateApplicationPool);
			((SPPersistedObject)notesWebServiceApplication2).Update();
			((SPPersistedObject)notesWebServiceApplication2).Provision();
			((SPPersistedObject)notesWebServiceApplication2).Status = (SPObjectStatus)0;
			((SPPersistedObject)notesWebServiceApplication2).Update();
			notesWebApplicationProxy = new NotesWebApplicationProxy(text, value2, ((SPIisWebServiceApplication)notesWebServiceApplication2).Uri);
			((SPPersistedObject)notesWebApplicationProxy).Update();
			SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
			val.Add((SPServiceApplicationProxy)(object)notesWebApplicationProxy);
			((SPPersistedObject)val).Update();
			((SPPersistedObject)notesWebApplicationProxy).Provision();
			((SPPersistedObject)notesWebApplicationProxy).Status = (SPObjectStatus)0;
			((SPPersistedObject)notesWebApplicationProxy).Update();
		}
		else if (m_isProvision)
		{
			notesWebServiceApplication2 = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications).GetValue<NotesWebServiceApplication>(text);
			if ((SPPersistedObject)null == (SPPersistedObject)(object)notesWebServiceApplication2)
			{
				ULS.SendTraceTag(1684891696u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Notes Web Service Application could not be found.");
				ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString(LocStringId.NotesWebServiceApplicationDoesNotExist));
			}
			if ((int)((SPPersistedObject)notesWebServiceApplication2).Status == 2)
			{
				((SPPersistedObject)notesWebServiceApplication2).Provision();
				((SPPersistedObject)notesWebServiceApplication2).Status = (SPObjectStatus)0;
			}
			notesWebApplicationProxy = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value2).ApplicationProxies).GetValue<NotesWebApplicationProxy>(text);
			if ((SPPersistedObject)null == (SPPersistedObject)(object)notesWebApplicationProxy)
			{
				ULS.SendTraceTag(1684891697u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Notes Web Service Application Proxy could not be found.");
				ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString(LocStringId.NotesWebServiceProxyDoesNotExist));
			}
			if ((int)((SPPersistedObject)notesWebApplicationProxy).Status == 2)
			{
				((SPPersistedObject)notesWebApplicationProxy).Provision();
				((SPPersistedObject)notesWebApplicationProxy).Status = (SPObjectStatus)0;
			}
		}
		new Guid(serverStringId);
		m_notesWebServiceInstance = ((SPPersistedObjectCollection<SPServiceInstance>)(object)m_Server.ServiceInstances).GetValue<NotesWebServiceInstance>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)m_notesWebServiceInstance)
		{
			ErrorUtility.RedirectToStandardErrorPage(string.Format(StringResourceManager.GetString(LocStringId.NotesServiceInstanceDoesNotExist), m_Server.Address));
			return;
		}
		try
		{
			SPLongOperation val2 = new SPLongOperation((Page)this);
			try
			{
				val2.Begin();
				_ = ((SPServiceInstance)m_notesWebServiceInstance).Service;
				if (m_isProvision)
				{
					if ((int)((SPPersistedObject)m_notesWebServiceInstance).Status != 0)
					{
						if ((SPPersistedObject)(object)SPServer.Local == (SPPersistedObject)(object)((SPServiceInstance)m_notesWebServiceInstance).Server && IsCurrentUserMachineAdmin())
						{
							SPObjectStatus status = ((SPPersistedObject)m_notesWebServiceInstance).Status;
							try
							{
								((SPPersistedObject)m_notesWebServiceInstance).Provision();
								if ((int)((SPPersistedObject)m_notesWebServiceInstance).Status == 2)
								{
									throw new ApplicationException(StringResourceManager.GetString(LocStringId.LotusNotesConnectorFailure));
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(1684891698u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "The call to NotesWebServiceInstance.Provision (server '{0}') failed. Setting back to previous status '{1}'. {2}", ((SPPersistedObject)((SPServiceInstance)m_notesWebServiceInstance).Server).Name, ((object)status).ToString(), ex.ToString());
								if (((SPPersistedObject)m_notesWebServiceInstance).Status != status)
								{
									try
									{
										((SPPersistedObject)m_notesWebServiceInstance).Status = status;
										((SPPersistedObject)m_notesWebServiceInstance).Update();
									}
									catch (Exception ex2)
									{
										ULS.SendTraceTag(1684891699u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to restore previous status on the NotesWebServiceInstance (server '{0}'). {1}", ((SPPersistedObject)((SPServiceInstance)m_notesWebServiceInstance).Server).Name, Logs.ExceptionInfo(ex2));
									}
								}
								ErrorUtility.RedirectToStandardErrorPage(string.Format("<br> <b>" + StringResourceManager.GetString(LocStringId.LotusNotesConnectorFailure) + "<br>" + StringResourceManager.GetString(LocStringId.LotusNotesInstallationStepHeader) + "</b><br>" + StringResourceManager.GetString(LocStringId.LotusNotesInstallationStep1) + "<br>" + StringResourceManager.GetString(LocStringId.LotusNotesInstallationStep2) + "<br>" + StringResourceManager.GetString(LocStringId.LotusNotesInstallationStep3), string.Empty));
							}
						}
						else
						{
							SPServiceInstanceJobDefinition val3 = new SPServiceInstanceJobDefinition((SPServiceInstance)(object)m_notesWebServiceInstance, true);
							((SPJobDefinition)val3).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
							((SPPersistedObject)val3).Update();
						}
					}
				}
				else if (m_isUnProvision && (int)((SPPersistedObject)m_notesWebServiceInstance).Status == 0)
				{
					if ((SPPersistedObject)(object)SPServer.Local == (SPPersistedObject)(object)((SPServiceInstance)m_notesWebServiceInstance).Server && IsCurrentUserMachineAdmin())
					{
						SPObjectStatus status2 = ((SPPersistedObject)m_notesWebServiceInstance).Status;
						try
						{
							((SPPersistedObject)m_notesWebServiceInstance).Unprovision();
						}
						catch (Exception ex3)
						{
							ULS.SendTraceTag(1684891700u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "The call to NotesWebServiceInstance.Provision (server '{0}') failed. Setting back to previous status '{1}'. {2}", ((SPPersistedObject)((SPServiceInstance)m_notesWebServiceInstance).Server).Name, ((object)status2).ToString(), ex3.ToString());
							if (((SPPersistedObject)m_notesWebServiceInstance).Status != status2)
							{
								try
								{
									((SPPersistedObject)m_notesWebServiceInstance).Status = status2;
									((SPPersistedObject)m_notesWebServiceInstance).Update();
								}
								catch (Exception ex4)
								{
									ULS.SendTraceTag(1684891701u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to restore previous status on the NotesWebServiceInstance (server '{0}'). {1}", ((SPPersistedObject)((SPServiceInstance)m_notesWebServiceInstance).Server).Name, Logs.ExceptionInfo(ex4));
								}
							}
							ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString(LocStringId.NotesServiceInstanceFailure));
						}
					}
					else
					{
						SPServiceInstanceJobDefinition val4 = new SPServiceInstanceJobDefinition((SPServiceInstance)(object)m_notesWebServiceInstance, false);
						((SPJobDefinition)val4).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
						((SPPersistedObject)val4).Update();
					}
				}
				val2.End("/_admin/server.aspx", (SPRedirectFlags)2, Context, (string)null);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(1701405753u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exception in NotesWebServiceInstance provisioning : " + Logs.ExceptionInfo(ex5));
			throw ex5;
		}
	}

	private bool IsCurrentUserMachineAdmin()
	{
		WindowsPrincipal windowsPrincipal = new WindowsPrincipal(WindowsIdentity.GetCurrent());
		return windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator);
	}

	private static bool isNotesServiceApplicationAvailable()
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString(LocStringId.NotesServiceInstanceFailure));
		}
		NotesWebService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<NotesWebService>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
		{
			ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString(LocStringId.NotesServiceDoesNotExist));
		}
		NotesWebServiceProxy value2 = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<NotesWebServiceProxy>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value2)
		{
			ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString(LocStringId.NotesWebServiceProxyDoesNotExist));
		}
		SPServiceApplicationCollection applications = ((SPService)value).Applications;
		if (((SPPersistedObjectCollection<SPServiceApplication>)(object)applications).Count <= 0)
		{
			return false;
		}
		return true;
	}
}
