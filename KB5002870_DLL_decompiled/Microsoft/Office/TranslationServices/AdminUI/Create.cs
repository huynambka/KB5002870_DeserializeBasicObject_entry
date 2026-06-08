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

public class Create : GlobalAdminPageBase, IFormattable
{
	protected TextBox AppName { get; set; }

	protected IisWebServiceApplicationPoolSection ApplicationPoolPicker { get; set; }

	protected CheckBox AutoAssociateWebApp { get; set; }

	protected InputFormCustomValidator UniqueNameValidator { get; set; }

	protected ContentDatabaseSection DatabaseSection { get; set; }

	protected Button OkButton { get; set; }

	protected void ValidateUniqueName(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		TranslationService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<TranslationService>();
		TranslationServiceApplication translationServiceApplication = null;
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			translationServiceApplication = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications).GetValue<TranslationServiceApplication>(AppName.Text);
		}
		e.IsValid = (SPPersistedObject)(object)value != (SPPersistedObject)null && (SPPersistedObject)(object)translationServiceApplication == (SPPersistedObject)null;
		((BaseValidator)(object)UniqueNameValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.ServiceAppAlreadyExists_Name, AppName.Text);
	}

	protected void OkButton_Click(object sender, EventArgs args)
	{
		if (!SPUtility.ValidateFormDigest())
		{
			throw new UnauthorizedAccessException();
		}
		CreateServiceApplication();
		((Page)this).Response.Clear();
		((Page)this).Response.Write("<script type=\"text/javascript\">window.frameElement.commitPopup();</script>");
		((Page)this).Response.End();
	}

	private void CreateServiceApplication()
	{
		Log.TraceTag(137167u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}:  Beginning to create the {1} and {2}", this, "App", "Proxy");
		TranslationServiceApplication translationServiceApplication = null;
		TranslationServiceApplicationProxy translationServiceApplicationProxy = null;
		try
		{
			Log.TraceTag(137168u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Creating the database", this);
			SPDatabaseParameters dbParams = Microsoft.Office.ConversionServices.Service.QueueDatabase.CreateDatabaseParams(AppName.Text, DatabaseSection.DatabaseName, DatabaseSection.DatabaseServer, DatabaseSection.DatabaseUserName, DatabaseSection.DatabasePassword);
			Log.TraceTag(137169u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Setting up application pool", this);
			SPIisWebServiceApplicationPool orCreateApplicationPool = ApplicationPoolPicker.GetOrCreateApplicationPool();
			Log.TraceTag(137170u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Getting the {1}", this, "Service");
			TranslationService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<TranslationService>();
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.ServiceNotFound_Farm, SPFarm.Local));
			}
			Log.TraceTag(137171u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Creating the new {1}", this, "App");
			translationServiceApplication = ConversionServiceApplication.Create(AppName.Text, value, dbParams, orCreateApplicationPool);
			Log.TraceTag(137172u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Updating {1:T} in config db", this, translationServiceApplication);
			((SPPersistedObject)translationServiceApplication).Update(true);
			Log.TraceTag(137173u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Provisioning {1:T}", this, translationServiceApplication);
			((SPPersistedObject)translationServiceApplication).Provision();
			TranslationServiceProxy value2 = ((SPPersistedObjectCollection<SPServiceProxy>)(object)SPFarm.Local.ServiceProxies).GetValue<TranslationServiceProxy>();
			if ((SPPersistedObject)(object)value2 == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.ServiceNotFound_Farm, SPFarm.Local));
			}
			Log.TraceTag(137174u, Log.Category.AdminUI, Log.Level.Info, "{0:T}: Creating the new {1}", this, "Proxy");
			translationServiceApplicationProxy = ConversionServiceApplicationProxy.Create(AppName.Text, value2, ((SPIisWebServiceApplication)translationServiceApplication).Uri);
			Log.TraceTag(137175u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Updating {1:T} in config db", this, translationServiceApplicationProxy);
			((SPPersistedObject)translationServiceApplicationProxy).Update(true);
			Log.TraceTag(137176u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Provisioning {1:T}", this, translationServiceApplicationProxy);
			((SPPersistedObject)translationServiceApplicationProxy).Provision();
			if (AutoAssociateWebApp.Checked)
			{
				Log.TraceTag(137177u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Getting the proxy group", this);
				SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
				Log.TraceTag(137178u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Adding {1:T} to the proxy group", this, translationServiceApplicationProxy);
				val.Add((SPServiceApplicationProxy)(object)translationServiceApplicationProxy);
				Log.TraceTag(137179u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Updating proxy group in config db", this);
				((SPPersistedObject)val).Update(true);
			}
		}
		catch (Exception ex)
		{
			Log.TraceTag(2143119u, Log.Category.AdminUI, Log.Level.Error, "{0:T}: Failure creating/provisioning: {1}", this, ex);
			try
			{
				if ((SPPersistedObject)(object)translationServiceApplicationProxy != (SPPersistedObject)null)
				{
					((SPPersistedObject)translationServiceApplicationProxy).Delete();
				}
				if ((SPPersistedObject)(object)translationServiceApplication != (SPPersistedObject)null)
				{
					QueueDatabase database = translationServiceApplication.Database;
					QueueJob queueJob = translationServiceApplication.QueueJob;
					((SPPersistedObject)translationServiceApplication).Delete();
					if ((SPPersistedObject)(object)database != (SPPersistedObject)null)
					{
						((SPPersistedObject)database).Delete();
					}
					if ((SPPersistedObject)(object)queueJob != (SPPersistedObject)null)
					{
						((SPPersistedObject)queueJob).Delete();
					}
				}
			}
			catch (Exception ex2)
			{
				Log.TraceTag(2209865u, Log.Category.AdminUI, Log.Level.Error, "Error cleaning up after failed service provisioning: {0}", ex2);
			}
			throw;
		}
		Log.TraceTag(137181u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}:  Finished creating {1:T} and {2:T}", this, translationServiceApplication, translationServiceApplicationProxy);
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return this.ToFixedTraceString(format, "Create", formatProvider);
	}
}
