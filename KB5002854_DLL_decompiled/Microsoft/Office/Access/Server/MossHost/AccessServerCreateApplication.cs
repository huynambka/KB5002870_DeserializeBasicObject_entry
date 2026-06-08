using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Access.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Access.Server.MossHost;

[CLSCompliant(false)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class AccessServerCreateApplication : GlobalAdminPageBase
{
	protected TextBox m_asAppName;

	protected IisWebServiceApplicationPoolSection m_applicationPoolSection;

	protected CheckBox m_default;

	protected RequiredFieldValidator m_asAppNameValidator;

	protected CustomValidator m_uniqueNameValidator;

	private Guid ApplicationId
	{
		get
		{
			Guid result = Guid.Empty;
			if (((Page)this).Request.QueryString != null)
			{
				string text = ((Page)this).Request.QueryString["appid"];
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						result = new Guid(text);
					}
					catch (FormatException)
					{
						ULS.SendTraceTag(1651079733u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerCreateApplication.ApplicationId: invalid application id. id={0}", text);
						throw new ManagementUIException(AccessServerMessageId.ManagementUIInternalError);
					}
				}
			}
			return result;
		}
	}

	protected void CancelButtonClick(object sender, EventArgs e)
	{
		SendResponseForPopUI();
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		((Page)this).OnInit(e);
		((DialogMaster)((Control)(object)this).Page.Master).OkButton.Click += OkButton_Click;
	}

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		Guid applicationId = ApplicationId;
		if (applicationId != Guid.Empty)
		{
			if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1651079734u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerCreateApplication.OnLoad: Farm not found");
				throw new ManagementUIException(AccessServerMessageId.ManagementUIInternalError);
			}
			AccessServerWebServiceApplication accessServerWebServiceApplication = SPFarm.Local.GetObject(applicationId) as AccessServerWebServiceApplication;
			if (!((SPPersistedObject)(object)accessServerWebServiceApplication != (SPPersistedObject)null))
			{
				ULS.SendTraceTag(1651079735u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerCreateApplication.OnLoad: application (id: {0}) not found", applicationId);
				throw new ManagementUIException(AccessServerMessageId.ManagementUIInternalError);
			}
			m_asAppName.Text = ((SPPersistedObject)accessServerWebServiceApplication).Name;
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsValid)
		{
			Guid applicationId = ApplicationId;
			if (applicationId == Guid.Empty)
			{
				CreateNewAccessServiceApp();
			}
			SendResponseForPopUI();
		}
	}

	protected void ValidateUniqueName(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1651079736u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerCreateApplication.ValidateUniqueName: Farm not found");
			throw new ManagementUIException(AccessServerMessageId.ManagementUIInternalError);
		}
		string text = m_asAppName.Text.Trim();
		AccessServerWebServiceApplication applicationByName = AccessServerWebServiceApplication.GetApplicationByName(text);
		bool isValid = true;
		if ((SPPersistedObject)(object)applicationByName != (SPPersistedObject)null)
		{
			isValid = false;
		}
		e.IsValid = isValid;
		m_uniqueNameValidator.ErrorMessage = StringManager.GetString(StringManager.StringId.Administration_CreateApplication_ApplicationName_AlreadyUsed, false, StringManager.EncodingType.HtmlEncoding, text);
	}

	private void CreateNewAccessServiceApp()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		SPLongOperation val = new SPLongOperation((Page)(object)this);
		try
		{
			val.Begin();
			try
			{
				string name = m_asAppName.Text.Trim();
				if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
				{
					ULS.SendTraceTag(1651079737u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerCreateApplication.CreateNewAccessServiceApp: Farm not found");
					throw new ManagementUIException(AccessServerMessageId.ManagementUIInternalError);
				}
				AccessServerWebServiceApplication accessServerWebServiceApplication = AccessServerWebService.Local.CreateApplication(name, checkIfExist: false, (m_applicationPoolSection == null) ? null : m_applicationPoolSection.GetOrCreateApplicationPool());
				if ((SPPersistedObject)(object)accessServerWebServiceApplication == (SPPersistedObject)null)
				{
					ULS.SendTraceTag(1651126320u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerCreateApplication.CreateNewAccessServiceApp: Failed to create Access Service Application");
					throw new ManagementUIException(AccessServerMessageId.ManagementUIInternalError);
				}
				((SPPersistedObject)accessServerWebServiceApplication).Update(true);
				((SPPersistedObject)accessServerWebServiceApplication).Provision();
				AccessServerWebServiceApplicationProxy accessServerWebServiceApplicationProxy = (AccessServerWebServiceApplicationProxy)(object)AccessServerWebService.Local.CreateProxy(name, checkIfExist: false, (SPServiceApplication)(object)accessServerWebServiceApplication, null);
				((SPPersistedObject)accessServerWebServiceApplicationProxy).Update(true);
				((SPPersistedObject)accessServerWebServiceApplicationProxy).Provision();
				if (m_default.Checked)
				{
					accessServerWebServiceApplication.RegisterAsDefaultApplication();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1651126321u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.High, "AccessServerCreateApplication.CreateNewAccessServiceApp failed to create a new Access Service Application. Exception: {0}", ex.Message);
				throw new SPException(StringManager.GetString(StringManager.StringId.Administration_CreateApplication_Failed, false, StringManager.EncodingType.NoEncoding));
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void SendResponseForPopUI()
	{
		((Page)this).Response.Clear();
		((Page)this).Response.Write("<script type=\"text/javascript\">window.frameElement.commitPopup();</script>");
		((Page)this).Response.End();
	}
}
