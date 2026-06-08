using System;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class DefaultContentDatabasePage : OperationsPage
{
	protected TextBox TxtDatabaseServer;

	protected TextBox TxtDatabaseAccount;

	protected TextBox TxtDatabasePassword;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			SPWebService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPWebService>();
			SPDatabaseServiceInstance defaultDatabaseInstance = value.DefaultDatabaseInstance;
			TxtDatabaseServer.Text = SPHttpUtility.NoEncode(defaultDatabaseInstance.NormalizedDataSource);
			TxtDatabaseAccount.Text = SPHttpUtility.NoEncode(value.DefaultDatabaseUsername);
		}
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		CodeToRunElevated val = null;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					SPUtility.ValidateDatabaseConnectionString(base.GlobalAdmin, TxtDatabaseServer.Text.Trim(), (string)null, TxtDatabaseAccount.Text.Trim(), TxtDatabasePassword.Text.Trim());
				};
			}
			SecurityContext.RunAsProcess(val);
		}
		catch (SqlException ex)
		{
			ULSEvent.eventWSSServerNotFound.Send(TxtDatabaseServer.Text, ex.Message);
			throw;
		}
		SPFarm local = SPFarm.Local;
		SPWebService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<SPWebService>();
		string[] array = TxtDatabaseServer.Text.Trim().Split('\\');
		string text = array[0];
		string text2 = string.Empty;
		if (array.Length > 1)
		{
			text2 = array[1];
		}
		SPServer val2 = ((SPPersistedChildCollection<SPServer>)(object)local.Servers).Ensure(new SPServer(text));
		SPDatabaseServiceInstance val3 = (SPDatabaseServiceInstance)((SPPersistedChildCollection<SPServiceInstance>)(object)val2.ServiceInstances).Ensure((SPServiceInstance)new SPDatabaseServiceInstance(text2, val2, ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<SPDatabaseService>()));
		((SPPersistedObject)val3).Update(true);
		value.DefaultDatabaseInstance = val3;
		value.DefaultDatabaseUsername = TxtDatabaseAccount.Text.Trim();
		value.DefaultDatabasePassword = TxtDatabasePassword.Text.Trim();
		((SPPersistedObject)value).Update();
		RedirectToOperationsPage();
	}
}
