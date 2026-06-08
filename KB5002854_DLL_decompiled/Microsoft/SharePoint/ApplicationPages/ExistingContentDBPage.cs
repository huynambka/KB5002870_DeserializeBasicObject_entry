using System;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ExistingContentDBPage : GlobalAdminPageBase
{
	protected Label LabelErrorMessage;

	protected HtmlInputHidden HiddenDatabaseId;

	protected HtmlInputHidden HiddenSiteCount;

	protected Label LabelDatabaseServer;

	protected SPDatabaseSchemaVersionList SchemaVersionList;

	protected Label LabelDatabaseName;

	protected Label LabelDatabaseReadOnly;

	protected Label WindowsAuthentication;

	protected TextBox TxtUserName;

	protected TextBox TxtPassword;

	protected TextBox TxtWarnSiteCount;

	protected TextBox TxtMaxSiteCount;

	protected TextBox TxtFailoverDatabaseServer;

	protected DropDownList DdlStatus;

	protected DropDownList DdlSearchServer;

	protected DropDownList DdlTimerServer;

	protected CheckBox ChkUnregister;

	protected PlaceHolder SqlAuthentication;

	protected ValidationSummary ValSummary;

	protected RequiredFieldValidator ValUserName;

	protected RequiredFieldValidator ValWarnSiteCount;

	protected RequiredFieldValidator ValMaxSiteCount;

	protected InputFormControl DatabaseUserInput;

	protected InputFormControl DatabasePasswordInput;

	private SPContentDatabase m_database;

	protected SPContentDatabase ContentDatabase
	{
		get
		{
			if ((SPPersistedObject)(object)m_database == (SPPersistedObject)null)
			{
				Guid value = SPRequestParameterUtility.GetValue<Guid?>(base.Request, "DatabaseId").Value;
				ref SPContentDatabase database = ref m_database;
				SPPersistedObject obj = SPFarm.Local.GetObject(value);
				database = (SPContentDatabase)(object)((obj is SPContentDatabase) ? obj : null);
				if ((SPPersistedObject)(object)m_database == (SPPersistedObject)null)
				{
					throw new ArgumentException();
				}
			}
			return m_database;
		}
	}

	protected override string[] RequiredPageParameters => new string[1] { "DatabaseId" };

	protected override string PageToRedirectOnMissingPageParameter => "/_admin/cntdbadm.aspx";

	public override string PageToRedirectOnCancel => "/_admin/cntdbadm.aspx";

	protected override void OnLoad(EventArgs e)
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected I4, but got Unknown
		base.OnLoad(e);
		SchemaVersionList.Database = (SPDatabase)(object)ContentDatabase;
		if (base.IsPostBack)
		{
			return;
		}
		LabelDatabaseServer.Text = SPHttpUtility.HtmlEncode(((SPDatabase)ContentDatabase).ServiceInstance.NormalizedDataSource);
		LabelDatabaseName.Text = SPHttpUtility.HtmlEncode(((SPPersistedObject)ContentDatabase).Name);
		TxtUserName.Text = SPHttpUtility.NoEncode(((SPDatabase)ContentDatabase).Username);
		TxtWarnSiteCount.Text = SPHttpUtility.NoEncode((object)ContentDatabase.WarningSiteCount);
		TxtMaxSiteCount.Text = SPHttpUtility.NoEncode((object)ContentDatabase.MaximumSiteCount);
		HiddenSiteCount.Value = SPHttpUtility.NoEncode((object)ContentDatabase.CurrentSiteCount);
		if ((SPPersistedObject)(object)((SPDatabase)ContentDatabase).FailoverServiceInstance != (SPPersistedObject)null)
		{
			TxtFailoverDatabaseServer.Text = SPHttpUtility.HtmlEncode(((SPDatabase)ContentDatabase).FailoverServiceInstance.NormalizedDataSource);
		}
		int num = (int)((SPPersistedObject)ContentDatabase).Status;
		if (num < 0 || num >= DdlStatus.Items.Count)
		{
			num = 0;
		}
		DdlStatus.SelectedIndex = num;
		bool flag = !string.IsNullOrEmpty(((SPDatabase)ContentDatabase).Username);
		SqlAuthentication.Visible = flag;
		WindowsAuthentication.Visible = !flag;
		try
		{
			if (((SPDatabase)ContentDatabase).IsReadOnly)
			{
				LabelDatabaseReadOnly.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("Yes", new object[0]));
			}
			else
			{
				LabelDatabaseReadOnly.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("No", new object[0]));
			}
		}
		catch (SqlException)
		{
			LabelDatabaseReadOnly.Text = SPResource.GetString("DatabaseNotResponding", new object[0]);
		}
		ContentDatabaseSection.InitializeSearchServerOptions(DdlSearchServer);
		SPServiceInstance searchServiceInstance = ContentDatabase.SearchServiceInstance;
		if ((SPPersistedObject)(object)searchServiceInstance != (SPPersistedObject)null)
		{
			DdlSearchServer.SelectedValue = ((SPPersistedObject)searchServiceInstance).Id.ToString();
		}
		PopulateTimerServerDropDown(DdlTimerServer);
		SPTimerServiceInstance preferredTimerServiceInstance = ContentDatabase.PreferredTimerServiceInstance;
		if ((SPPersistedObject)(object)preferredTimerServiceInstance != (SPPersistedObject)null)
		{
			DdlTimerServer.SelectedValue = ((SPPersistedObject)preferredTimerServiceInstance).Id.ToString();
		}
	}

	internal static void PopulateTimerServerDropDown(DropDownList DdlTimerServer)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		DdlTimerServer.Items.Clear();
		DdlTimerServer.Items.Add(new ListItem(SPResource.GetString("ContextSelectorNoSelection", new object[0]), string.Empty));
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			return;
		}
		SPTimerService timerService = local.TimerService;
		if ((SPPersistedObject)(object)timerService == (SPPersistedObject)null)
		{
			return;
		}
		foreach (SPServiceInstance item in (SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)timerService).Instances)
		{
			if (!((SPPersistedObject)(object)item == (SPPersistedObject)null) && item is SPTimerServiceInstance && (int)((SPPersistedObject)item).Status == 0 && SPContentDatabaseLockManager.SupportsContentDatabaseJobs(item.Server))
			{
				DdlTimerServer.Items.Add(new ListItem(item.Server.Address, ((SPPersistedObject)item).Id.ToString()));
			}
		}
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		if (!base.IsValid)
		{
			return;
		}
		try
		{
			if (ChkUnregister.Checked)
			{
				SPContentDatabaseCollection contentDatabases = ContentDatabase.WebApplication.ContentDatabases;
				contentDatabases.Delete(((SPPersistedObject)ContentDatabase).Id);
			}
			else
			{
				((SPPersistedObject)ContentDatabase).Status = (SPObjectStatus)DdlStatus.SelectedIndex;
				((SPDatabase)ContentDatabase).Username = TxtUserName.Text.Trim();
				((SPDatabase)ContentDatabase).Password = TxtPassword.Text.Trim();
				ContentDatabase.WarningSiteCount = int.Parse(TxtWarnSiteCount.Text.Trim());
				ContentDatabase.MaximumSiteCount = int.Parse(TxtMaxSiteCount.Text.Trim());
				((SPDatabase)ContentDatabase).AddFailoverServiceInstance(TxtFailoverDatabaseServer.Text.Trim());
				string selectedValue = DdlSearchServer.SelectedValue;
				if (string.IsNullOrEmpty(selectedValue))
				{
					ContentDatabase.SearchServiceInstance = null;
				}
				else
				{
					Guid guid = new Guid(selectedValue);
					_003F val = ContentDatabase;
					SPPersistedObject obj = SPFarm.Local.GetObject(guid);
					((SPContentDatabase)val).SearchServiceInstance = (SPServiceInstance)(object)((obj is SPServiceInstance) ? obj : null);
				}
				string selectedValue2 = DdlTimerServer.SelectedValue;
				if (string.IsNullOrEmpty(selectedValue2))
				{
					ContentDatabase.PreferredTimerServiceInstance = null;
				}
				else
				{
					Guid guid2 = new Guid(selectedValue2);
					_003F val2 = ContentDatabase;
					SPPersistedObject obj2 = SPFarm.Local.GetObject(guid2);
					((SPContentDatabase)val2).PreferredTimerServiceInstance = (SPTimerServiceInstance)(object)((obj2 is SPTimerServiceInstance) ? obj2 : null);
				}
				((SPPersistedObject)ContentDatabase).Update();
			}
			string text = SPRequestParameterUtility.GetValue<string>(base.Request, "Source");
			if (text == null)
			{
				text = "/_admin/cntdbadm.aspx";
			}
			else
			{
				try
				{
					if (!SPUtility.RedirectValidate(text, HttpContext.Current))
					{
						text = null;
					}
				}
				catch
				{
					text = null;
				}
			}
			SPUtility.Redirect(text, (SPRedirectFlags)1, Context);
		}
		catch (Exception ex)
		{
			LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(ex.Message);
		}
	}
}
