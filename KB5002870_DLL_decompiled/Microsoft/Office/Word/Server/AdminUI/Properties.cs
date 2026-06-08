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

public class Properties : GlobalAdminPageBase, IFormattable
{
	private WordServiceApplication m_sa;

	private ContentDatabaseSection m_databaseSection;

	private IisWebServiceApplicationPoolSection m_applicationPoolPicker;

	protected override bool AccessibleByDelegatedAdminGroup => false;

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

	protected override void OnInit(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		((Page)this).OnInit(e);
		((DialogMaster)((Control)(object)this).Page.Master).OkButton.Click += OkButton_Click;
	}

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		WordService wordService = WordService.FindService(SPFarm.Local, throwIfNotFound: true);
		Guid id = new Guid(((Page)this).Request.QueryString["id"]);
		m_sa = wordService.FindApplication(id, throwIfNotFound: true);
		m_sa.DemandAdministrationAccess();
		if (!((Control)(object)this).Page.IsPostBack)
		{
			m_databaseSection.DatabaseName = ((SPPersistedObject)m_sa.Database).Name;
			m_databaseSection.DatabaseServer = ((SPPersistedObject)((SPDatabase)m_sa.Database).Server).Name;
			Log.TraceTag(1832023672u, Log.Category.AdminUI, Log.Level.Error, "database username {0}", m_databaseSection.DatabaseUserName);
			if (((SPDatabase)m_sa.Database).Password == null)
			{
				m_databaseSection.UseWindowsAuthentication = true;
			}
			else
			{
				m_databaseSection.UseWindowsAuthentication = false;
				m_databaseSection.DatabaseUserName = ((SPDatabase)m_sa.Database).Username;
			}
			if ((SPPersistedObject)(object)((SPIisWebServiceApplication)m_sa).ApplicationPool != (SPPersistedObject)null)
			{
				m_applicationPoolPicker.SetSelectedApplicationPool(((SPIisWebServiceApplication)m_sa).ApplicationPool);
			}
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		if (((Page)this).IsValid)
		{
			Log.TraceTag(1832023673u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Beginning to change {1:T}", this, m_sa);
			try
			{
				Log.TraceTag(1832023674u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Creating the application pool", this);
				((SPIisWebServiceApplication)m_sa).ApplicationPool = m_applicationPoolPicker.GetOrCreateApplicationPool();
				((SPPersistedObject)m_sa).Update();
			}
			catch (Exception exc)
			{
				Log.SendExceptionTag(1832023856u, Log.Category.AdminUI, exc);
				throw;
			}
			((Page)this).Response.Clear();
			((Page)this).Response.Write("<script type=\"text/javascript\">window.frameElement.commitPopup();</script>");
			((Page)this).Response.End();
		}
	}

	protected void ValidateDatabase(object sender, ServerValidateEventArgs e)
	{
		Log.TraceTag(1832023857u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Creating database parameters for {1}", this, m_databaseSection.DatabaseName);
		SPDatabaseParameters dbParams = Microsoft.Office.ConversionServices.Service.QueueDatabase.CreateDatabaseParams(((SPPersistedObject)m_sa).Name, m_databaseSection.DatabaseName, m_databaseSection.DatabaseServer, m_databaseSection.DatabaseUserName, m_databaseSection.DatabasePassword);
		Log.TraceTag(1832023858u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Updating the database for {1:T}", this, m_sa);
		m_sa.UpdateDatabase(dbParams);
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return this.ToFixedTraceString(format, "Properties", formatProvider);
	}
}
