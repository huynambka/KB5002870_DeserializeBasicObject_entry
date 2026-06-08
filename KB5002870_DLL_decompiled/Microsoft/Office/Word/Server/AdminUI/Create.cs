using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.Office.Word.Server.Service;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Word.Server.AdminUI;

public class Create : GlobalAdminPageBase, IFormattable
{
	private int m_currentPage;

	private Panel m_pagePanel1;

	private Panel m_pagePanel2;

	private TextBox m_wsAppName;

	private IisWebServiceApplicationPoolSection m_applicationPoolPicker;

	private CheckBox m_autoAssociateWebApp;

	private InputFormCustomValidator m_uniqueNameValidator;

	private ContentDatabaseSection m_databaseSection;

	protected TextBox WsAppName
	{
		get
		{
			return m_wsAppName;
		}
		set
		{
			m_wsAppName = value;
		}
	}

	protected IisWebServiceApplicationPoolSection ApplicationPoolPicker
	{
		get
		{
			return m_applicationPoolPicker;
		}
		set
		{
			m_applicationPoolPicker = value;
		}
	}

	protected CheckBox AutoAssociateWebApp
	{
		get
		{
			return m_autoAssociateWebApp;
		}
		set
		{
			m_autoAssociateWebApp = value;
		}
	}

	protected InputFormCustomValidator UniqueNameValidator
	{
		get
		{
			return m_uniqueNameValidator;
		}
		set
		{
			m_uniqueNameValidator = value;
		}
	}

	protected ContentDatabaseSection DatabaseSection
	{
		get
		{
			return m_databaseSection;
		}
		set
		{
			m_databaseSection = value;
		}
	}

	protected Panel PagePanel1
	{
		get
		{
			return m_pagePanel1;
		}
		set
		{
			m_pagePanel1 = value;
		}
	}

	protected Panel PagePanel2
	{
		get
		{
			return m_pagePanel2;
		}
		set
		{
			m_pagePanel2 = value;
		}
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
		if (!((Control)(object)this).Page.IsPostBack)
		{
			m_currentPage = 1;
			((Control)(object)this).ViewState.Add("currentPageNumber", m_currentPage);
			EnablePage(m_currentPage);
		}
		else
		{
			m_currentPage = (int)((Control)(object)this).ViewState["currentPageNumber"];
		}
	}

	protected void ValidateUniqueName(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		WordService wordService = WordService.FindService(SPFarm.Local, throwIfNotFound: true);
		WordServiceApplication wordServiceApplication = wordService.FindApplication(WsAppName.Text, throwIfNotFound: false);
		e.IsValid = (SPPersistedObject)(object)wordServiceApplication == (SPPersistedObject)null;
		((BaseValidator)(object)UniqueNameValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.ServiceAppAlreadyExists_Name, WsAppName.Text);
	}

	protected void OkButton_Click(object sender, EventArgs args)
	{
		m_currentPage++;
		((Control)(object)this).ViewState.Add("currentPageNumber", m_currentPage);
		EnablePage(m_currentPage);
	}

	protected void EnablePage(int pageNumber)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		switch (pageNumber)
		{
		case 1:
			PagePanel1.Visible = true;
			PagePanel2.Visible = false;
			((DialogMaster)((Control)(object)this).Page.Master).OkButton.Text = ResourceHelper.GetString(LocStringId.AdminUiNextButtonText);
			break;
		case 2:
			PagePanel1.Visible = false;
			PagePanel2.Visible = true;
			((DialogMaster)((Control)(object)this).Page.Master).OkButton.Text = ResourceHelper.GetString(LocStringId.AdminUiFinishButtonText);
			break;
		case 3:
			CreateWordService();
			((Page)this).Response.Clear();
			((Page)this).Response.Write("<script type=\"text/javascript\">window.frameElement.commitPopup();</script>");
			((Page)this).Response.End();
			break;
		}
	}

	private void CreateWordService()
	{
		Log.TraceTag(1832023859u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}:  Beginning to create the {1} and {2}", this, "App", "Proxy");
		WordServiceApplication wordServiceApplication = null;
		WordServiceApplicationProxy wordServiceApplicationProxy = null;
		try
		{
			Log.TraceTag(1832023860u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Getting the {1}", this, "Service");
			WordService service = WordService.FindService(SPFarm.Local, throwIfNotFound: true);
			Log.TraceTag(1832023861u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Creating the database", this);
			SPDatabaseParameters dbParams = Microsoft.Office.ConversionServices.Service.QueueDatabase.CreateDatabaseParams(WsAppName.Text, m_databaseSection.DatabaseName, m_databaseSection.DatabaseServer, m_databaseSection.DatabaseUserName, m_databaseSection.DatabasePassword);
			Log.TraceTag(1832023862u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Setting up application pool", this);
			SPIisWebServiceApplicationPool orCreateApplicationPool = m_applicationPoolPicker.GetOrCreateApplicationPool();
			Log.TraceTag(1832023863u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Creating the new {1}", this, "App");
			wordServiceApplication = ConversionServiceApplication.Create(WsAppName.Text, service, dbParams, orCreateApplicationPool);
			Log.TraceTag(1832023864u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Updating {1:T} in config db", this, wordServiceApplication);
			((SPPersistedObject)wordServiceApplication).Update(true);
			Log.TraceTag(1832023865u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Provisioning {1:T}", this, wordServiceApplication);
			((SPPersistedObject)wordServiceApplication).Provision();
			WordServiceProxy serviceProxy = WordServiceProxy.FindServiceProxy(SPFarm.Local, throwIfNotFound: true);
			Log.TraceTag(1832023905u, Log.Category.AdminUI, Log.Level.Info, "{0:T}: Creating the new {1}", this, "Proxy");
			wordServiceApplicationProxy = ConversionServiceApplicationProxy.Create(WsAppName.Text, serviceProxy, ((SPIisWebServiceApplication)wordServiceApplication).Uri);
			Log.TraceTag(1832023906u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Updating {1:T} in config db", this, wordServiceApplicationProxy);
			((SPPersistedObject)wordServiceApplicationProxy).Update(true);
			Log.TraceTag(1832023907u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Provisioning {1:T}", this, wordServiceApplicationProxy);
			((SPPersistedObject)wordServiceApplicationProxy).Provision();
			if (m_autoAssociateWebApp.Checked)
			{
				Log.TraceTag(1832023908u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Getting the proxy group", this);
				SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
				Log.TraceTag(1832023909u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Adding {1:T} to the proxy group", this, wordServiceApplicationProxy);
				val.Add((SPServiceApplicationProxy)(object)wordServiceApplicationProxy);
				Log.TraceTag(1832023910u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Updating proxy group in config db", this);
				((SPPersistedObject)val).Update(true);
			}
		}
		catch (Exception exc)
		{
			Log.SendExceptionTag(1832023911u, Log.Category.AdminUI, exc, "{0:T}: Failure creating/provisioning", this);
			if ((SPPersistedObject)(object)wordServiceApplicationProxy != (SPPersistedObject)null)
			{
				Log.TraceTag(1832023912u, Log.Category.AdminUI, Log.Level.Warning, "{0:T}: Deleting {1:T}", this, wordServiceApplicationProxy);
				((SPPersistedObject)wordServiceApplicationProxy).Delete();
			}
			if ((SPPersistedObject)(object)wordServiceApplication != (SPPersistedObject)null)
			{
				Log.TraceTag(1832023913u, Log.Category.AdminUI, Log.Level.Warning, "{0:T}: Deleting {1:T}", this, wordServiceApplication);
				((SPPersistedObject)wordServiceApplication).Delete();
			}
			Log.TraceTag(1832023914u, Log.Category.AdminUI, Log.Level.Warning, "{0:T}: Succesfully removed partially created/provisioned objects", this);
			throw;
		}
		Log.TraceTag(1832023915u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}:  Finished creating {1:T} and {2:T}", this, wordServiceApplication, wordServiceApplicationProxy);
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return this.ToFixedTraceString(format, "Create", formatProvider);
	}
}
