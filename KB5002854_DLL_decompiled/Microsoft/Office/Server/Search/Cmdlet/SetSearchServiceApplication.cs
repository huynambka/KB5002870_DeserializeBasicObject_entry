using System;
using System.Globalization;
using System.Management.Automation;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class SetSearchServiceApplication : SPSetCmdletBase<SearchServiceApplication>
{
	private SPDatabaseParameters dbParams;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SearchServiceApplicationPipeBind Identity { get; set; }

	[Parameter(Mandatory = false)]
	public string FailoverDatabaseServer { get; set; }

	[Parameter(Mandatory = false)]
	public string DiacriticSensitive { get; set; }

	[Parameter(Mandatory = false)]
	public SearchProvider? DefaultSearchProvider { get; set; }

	[Parameter(Mandatory = false)]
	public string VerboseQueryMonitoring { get; set; }

	[Parameter(Mandatory = false)]
	public SPIisWebServiceApplicationPoolPipeBind ApplicationPool { get; set; }

	[Parameter(Mandatory = false)]
	public SPIisWebServiceApplicationPoolPipeBind AdminApplicationPool { get; set; }

	[Parameter(Mandatory = false)]
	public string DefaultContentAccessAccountName { get; set; }

	[Parameter(Mandatory = false)]
	public SecureString DefaultContentAccessAccountPassword { get; set; }

	[Parameter(Mandatory = false)]
	public string DatabaseServer { get; set; }

	[Parameter(Mandatory = false)]
	public string DatabaseName { get; set; }

	[Parameter(Mandatory = false)]
	public string DatabaseUsername { get; set; }

	[Parameter(Mandatory = false)]
	public SecureString DatabasePassword { get; set; }

	protected override void InternalValidate()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<SearchServiceApplication>)Identity).Read();
		}
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if ((DatabaseUsername != null && DatabasePassword == null) || (DatabaseUsername == null && DatabasePassword != null))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)2129));
		}
		if ((DefaultContentAccessAccountName != null && DefaultContentAccessAccountPassword == null) || (DefaultContentAccessAccountName == null && DefaultContentAccessAccountPassword != null))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)2131));
		}
		if (DatabaseServer != null || DatabaseName != null)
		{
			string text = ((DatabaseName != null) ? DatabaseName : ((SPPersistedObject)base.DataObject.SearchAdminDatabase).Name);
			dbParams = SPDatabaseParameters.CreateParameters(text, DatabaseServer, DatabaseUsername, DatabasePassword, FailoverDatabaseServer, (SPDatabaseParameterOptions)0);
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected O, but got Unknown
		if (dbParams != null)
		{
			string text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)3317), ((SPDatabase)base.DataObject.SearchAdminDatabase).ServiceInstance.NormalizedDataSource, ((SPPersistedObject)base.DataObject.SearchAdminDatabase).Name, dbParams.Server, dbParams.Database);
			if (!((Cmdlet)this).ShouldProcess(((SPPersistedObject)base.DataObject).Name, text))
			{
				return;
			}
		}
		if (DiacriticSensitive != null)
		{
			base.DataObject.DiacriticSensitive = Convert.ToBoolean(DiacriticSensitive);
		}
		if (DefaultSearchProvider.HasValue)
		{
			base.DataObject.DefaultSearchProvider = DefaultSearchProvider.Value;
		}
		if (VerboseQueryMonitoring != null)
		{
			base.DataObject.VerboseQueryMonitoring = Convert.ToBoolean(VerboseQueryMonitoring);
		}
		bool flag = false;
		if (ApplicationPool != null)
		{
			((SPIisWebServiceApplication)base.DataObject).ApplicationPool = ApplicationPool.Read();
			flag = true;
		}
		if (AdminApplicationPool != null)
		{
			SearchAdminWebServiceApplication application = SearchAdminWebService.GetApplication(base.DataObject);
			((SPIisWebServiceApplication)application).ApplicationPool = AdminApplicationPool.Read();
			((SPPersistedObject)application).Provision();
			flag = true;
		}
		if (flag)
		{
			((SPPersistedObject)base.DataObject).Provision();
		}
		if (dbParams != null)
		{
			SPDatabaseServiceInstance val = dbParams.EnsureServiceInstance();
			SearchAdminDatabase val2 = ((SPPersistedObject)val).GetChild<SearchAdminDatabase>(dbParams.Database);
			if ((SPPersistedObject)(object)val2 == (SPPersistedObject)null)
			{
				val2 = SearchAdminDatabase.CreateInstance(((SPPersistedObject)base.DataObject).Farm, dbParams, (SPDatabaseValidation)2);
				((SPPersistedObject)val2).Update();
			}
			if ((int)((SPPersistedObject)val2).Status == 0)
			{
				((SearchDatabase)val2).Provision(true);
			}
			base.DataObject.SearchAdminDatabase = val2;
			((SPPersistedObject)base.DataObject).Update();
			SearchAdminUtils.ReprovisionServiceAfterDBMove(base.DataObject);
		}
		if (FailoverDatabaseServer != null)
		{
			((SPDatabase)base.DataObject.SearchAdminDatabase).AddFailoverServiceInstance(FailoverDatabaseServer);
			((SPPersistedObject)base.DataObject.SearchAdminDatabase).Update();
		}
		((SPPersistedObject)base.DataObject).Update();
		if (string.IsNullOrEmpty(DefaultContentAccessAccountName) || DefaultContentAccessAccountPassword == null)
		{
			return;
		}
		Content val3 = new Content(base.DataObject);
		try
		{
			val3.SetDefaultGatheringAccount(DefaultContentAccessAccountName, DefaultContentAccessAccountPassword);
		}
		catch (COMException ex)
		{
			if (ex.ErrorCode == -2147023570)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2128)), ex);
			}
			throw;
		}
	}
}
