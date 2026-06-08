using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.TranslationServices.AdminUI;

public class Properties : GlobalAdminPageBase, IFormattable
{
	private TranslationServiceApplication m_serviceApp;

	protected override bool AccessibleByDelegatedAdminGroup => false;

	protected ContentDatabaseSection DatabaseSection { get; set; }

	protected IisWebServiceApplicationPoolSection ApplicationPoolPicker { get; set; }

	protected Button OkButton { get; set; }

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		TranslationService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<TranslationService>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.ServiceNotFound_Farm, SPFarm.Local));
		}
		Guid guid = new Guid(((Page)this).Request.QueryString["id"]);
		m_serviceApp = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications).GetValue<TranslationServiceApplication>(guid);
		if ((SPPersistedObject)(object)m_serviceApp == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.ServiceAppProxyNotFound_Id, guid));
		}
		m_serviceApp.DemandAdministrationAccess();
		if (!((Control)(object)this).Page.IsPostBack)
		{
			DatabaseSection.DatabaseName = ((SPPersistedObject)m_serviceApp.Database).Name;
			DatabaseSection.DatabaseServer = ((SPPersistedObject)((SPDatabase)m_serviceApp.Database).Server).Name;
			Log.TraceTag(137216u, Log.Category.AdminUI, Log.Level.Verbose, "database username {0}", DatabaseSection.DatabaseUserName);
			if (((SPDatabase)m_serviceApp.Database).Password == null)
			{
				DatabaseSection.UseWindowsAuthentication = true;
			}
			else
			{
				DatabaseSection.UseWindowsAuthentication = false;
				DatabaseSection.DatabaseUserName = ((SPDatabase)m_serviceApp.Database).Username;
			}
			if ((SPPersistedObject)(object)((SPIisWebServiceApplication)m_serviceApp).ApplicationPool != (SPPersistedObject)null)
			{
				ApplicationPoolPicker.SetSelectedApplicationPool(((SPIisWebServiceApplication)m_serviceApp).ApplicationPool);
			}
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		if (!SPUtility.ValidateFormDigest())
		{
			throw new UnauthorizedAccessException();
		}
		if (((Page)this).IsValid)
		{
			Log.TraceTag(137217u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Beginning to change {1:T}", this, m_serviceApp);
			try
			{
				Log.TraceTag(137218u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Creating the application pool", this);
				((SPIisWebServiceApplication)m_serviceApp).ApplicationPool = ApplicationPoolPicker.GetOrCreateApplicationPool();
				((SPPersistedObject)m_serviceApp).Update();
			}
			catch (Exception ex)
			{
				Log.TraceTag(2143121u, Log.Category.AdminUI, Log.Level.Error, "{0:T}: Error updating application pool: {1}", this, ex);
				throw;
			}
			((Page)this).Response.Clear();
			((Page)this).Response.Write("<script type=\"text/javascript\">window.frameElement.commitPopup();</script>");
			((Page)this).Response.End();
		}
	}

	protected void ValidateDatabase(object sender, ServerValidateEventArgs e)
	{
		Log.TraceTag(137220u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Creating database parameters for {1}", this, DatabaseSection.DatabaseName);
		SPDatabaseParameters dbParams = Microsoft.Office.ConversionServices.Service.QueueDatabase.CreateDatabaseParams(((SPPersistedObject)m_serviceApp).Name, DatabaseSection.DatabaseName, DatabaseSection.DatabaseServer, DatabaseSection.DatabaseUserName, DatabaseSection.DatabasePassword);
		Log.TraceTag(137221u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Updating the database for {1:T}", this, m_serviceApp);
		m_serviceApp.UpdateDatabase(dbParams);
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return this.ToFixedTraceString(format, "Properties", formatProvider);
	}
}
