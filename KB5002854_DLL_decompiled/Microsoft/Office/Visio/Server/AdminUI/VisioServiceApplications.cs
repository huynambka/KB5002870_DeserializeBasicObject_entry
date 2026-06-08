using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Visio.Server.AdminUI;

public class VisioServiceApplications : BasePage
{
	protected InputFormRequiredFieldValidator applicationNameValidator;

	protected CheckBox chkAddToDefaultGroup;

	protected TextBox serviceApplicationNameTextBox;

	protected IisWebServiceApplicationPoolSection applicationPoolSection;

	protected InputFormSection defaultProxy;

	private bool editMode;

	private Guid serviceapplicationid;

	protected override bool AccessibleByDelegatedAdminGroup => false;

	protected override void OnInit(EventArgs e)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		base.OnInit(e);
		((Page)(object)this).ViewStateUserKey = ((Page)(object)this).Session.SessionID;
		((DialogMaster)((Control)(object)this).Page.Master).OkButton.Click += OnClickOK;
	}

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		if (((Control)(object)this).Page.Request.QueryString["appid"] != null)
		{
			try
			{
				serviceapplicationid = new Guid(((Control)(object)this).Page.Request.QueryString["appid"]);
				editMode = true;
			}
			catch
			{
				SPUtility.Redirect("error.aspx", (SPRedirectFlags)0, HttpContext.Current);
				return;
			}
			PopulatePage();
		}
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new InvalidOperationException(StringResourceManager.GetString("FarmNotFound"));
		}
		VisioGraphicsService visioGraphicsService = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<VisioGraphicsService>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)visioGraphicsService)
		{
			visioGraphicsService = new VisioGraphicsService(local);
			((SPPersistedObject)visioGraphicsService).Update(true);
		}
		if (editMode)
		{
			VisioGraphicsServiceApplication value = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)visioGraphicsService).Applications).GetValue<VisioGraphicsServiceApplication>(serviceapplicationid);
			if ((SPPersistedObject)(object)((SPIisWebServiceApplication)value).ApplicationPool != (SPPersistedObject)(object)applicationPoolSection.GetOrCreateApplicationPool())
			{
				((SPIisWebServiceApplication)value).ApplicationPool = applicationPoolSection.GetOrCreateApplicationPool();
				((SPPersistedObject)value).Update();
			}
			Redirect();
			return;
		}
		VisioGraphicsServiceApplication value2 = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)visioGraphicsService).Applications).GetValue<VisioGraphicsServiceApplication>(serviceApplicationNameTextBox.Text);
		if ((SPPersistedObject)null != (SPPersistedObject)(object)value2)
		{
			((BaseValidator)(object)applicationNameValidator).IsValid = false;
			return;
		}
		SPLongOperation val = new SPLongOperation(((Control)(object)this).Page);
		try
		{
			val.Begin();
			VisioGraphicsServiceApplication visioGraphicsServiceApplication = VisioGraphicsServiceApplication.Create(serviceApplicationNameTextBox.Text, visioGraphicsService, applicationPoolSection.GetOrCreateApplicationPool());
			((SPPersistedObject)visioGraphicsServiceApplication).Update(true);
			IAsyncResult asyncResult = ((SPServiceApplication)visioGraphicsServiceApplication).BeginProvision((AsyncCallback)null, (object)null);
			((SPServiceApplication)visioGraphicsServiceApplication).EndProvision(asyncResult);
			ConfigurationManagerContainer.Instance.ReInitialize();
			if (chkAddToDefaultGroup.Checked)
			{
				CreateDefaultProxy(local, visioGraphicsServiceApplication);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		Redirect();
	}

	private void PopulatePage()
	{
		VisioGraphicsServiceApplication visioGraphicsServiceApplication = (VisioGraphicsServiceApplication)(object)((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<VisioGraphicsService>()).Applications)[serviceapplicationid];
		applicationPoolSection.SetSelectedApplicationPool(((SPIisWebServiceApplication)visioGraphicsServiceApplication).ApplicationPool);
		serviceApplicationNameTextBox.Text = ((SPPersistedObject)visioGraphicsServiceApplication).Name;
		serviceApplicationNameTextBox.Enabled = false;
		chkAddToDefaultGroup.Visible = false;
		((Control)(object)defaultProxy).Visible = false;
	}

	private void Redirect()
	{
		((Page)(object)this).Response.Clear();
		((Page)(object)this).Response.Write("<script type=\"text/javascript\">window.frameElement.commitPopup();</script>");
		((Page)(object)this).Response.End();
	}

	private void CreateDefaultProxy(SPFarm farm, VisioGraphicsServiceApplication application)
	{
		VisioGraphicsServiceProxy visioGraphicsServiceProxy = ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<VisioGraphicsServiceProxy>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)visioGraphicsServiceProxy)
		{
			visioGraphicsServiceProxy = new VisioGraphicsServiceProxy(farm);
			((SPPersistedObject)visioGraphicsServiceProxy).Update(true);
		}
		string text = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
		{
			StringResourceManager.GetString("ProxyNameBaseString"),
			serviceApplicationNameTextBox.Text
		});
		VisioGraphicsServiceApplicationProxy value = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)visioGraphicsServiceProxy).ApplicationProxies).GetValue<VisioGraphicsServiceApplicationProxy>(text);
		if (!((SPPersistedObject)null != (SPPersistedObject)(object)value))
		{
			VisioGraphicsServiceApplicationProxy visioGraphicsServiceApplicationProxy = new VisioGraphicsServiceApplicationProxy(text, visioGraphicsServiceProxy, ((SPIisWebServiceApplication)application).Uri);
			((SPPersistedObject)visioGraphicsServiceApplicationProxy).Update(true);
			SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
			val.Add((SPServiceApplicationProxy)(object)visioGraphicsServiceApplicationProxy);
			((SPPersistedObject)val).Update();
			((SPPersistedObject)visioGraphicsServiceApplicationProxy).Provision();
		}
	}
}
