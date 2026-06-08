using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Guid("D56CAC61-2924-49fb-A4F1-58D1085A9CFD")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SessionStateServiceApplication : SPServiceApplication
{
	[Persisted]
	private SessionStateDatabase database;

	public override string TypeName => StringResourceManager.GetString("SessionStateServiceInstanceTypeName");

	public override string DisplayName => ((SPPersistedObject)this).TypeName;

	public SessionStateDatabase Database => database;

	internal static SPPersistedTypeDescription GetTypeDescription()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		return new SPPersistedTypeDescription(StringResourceManager.GetString("SessionStateServiceApplicationName"), StringResourceManager.GetString("SessionStateServiceApplicationDescription"));
	}

	[Obsolete("This method is reserved for SharePoint adminstration only.")]
	public SessionStateServiceApplication()
	{
	}

	public SessionStateServiceApplication(string name, SessionStateService service)
		: base(name, (SPService)(object)service)
	{
		if (name == null)
		{
			ULS.SendTraceTag(1651276345u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateServiceApplication.SessionStateServiceApplication() No name specified");
			throw new ArgumentNullException("name");
		}
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1651322928u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateServiceApplication.SessionStateServiceApplication() No service specified ({0})", name);
			throw new ArgumentNullException("service");
		}
		SessionStateService sessionStateService = SessionStateService.TryGetService(((SPPersistedObject)this).Farm);
		ULS.SendTraceTag(1630888247u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.High, "SessionStateServiceApplication: Created with name \"{0}\" (service is local:{1}).", name, (SPPersistedObject)(object)sessionStateService == (SPPersistedObject)(object)service);
	}

	protected override void OnDependentProcessIdentityChanged()
	{
		ULS.SendTraceTag(1651322931u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Verbose, "OnDependentProcessIdentityChanged() called on SessionStateServiceApplication ({0} ({1})", ((SPPersistedObject)this).Name, ((SPPersistedObject)this).Id);
		((SPServiceApplication)this).OnDependentProcessIdentityChanged();
		List<SecurityIdentifier> list = new List<SecurityIdentifier>();
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)local)
		{
			SPApplicationPool applicationPool = ((SPWebApplication)local).ApplicationPool;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)applicationPool)
			{
				SecurityIdentifier currentSecurityIdentifier = ((SPProcessIdentity)applicationPool).CurrentSecurityIdentifier;
				if (null != currentSecurityIdentifier && !list.Contains(currentSecurityIdentifier))
				{
					list.Add(currentSecurityIdentifier);
				}
			}
		}
		if (list.Count == 0)
		{
			ULS.SendTraceTag(1681011555u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Verbose, "SessionStateServiceApplication.OnDependentProcessIdentityChanged(): No security identifier found for the administration webapp.");
		}
		SPWebService contentService = SPWebService.ContentService;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)contentService)
		{
			foreach (SPApplicationPool item in (SPPersistedObjectCollection<SPApplicationPool>)(object)contentService.ApplicationPools)
			{
				SecurityIdentifier currentSecurityIdentifier2 = ((SPProcessIdentity)item).CurrentSecurityIdentifier;
				if (null != currentSecurityIdentifier2 && !list.Contains(currentSecurityIdentifier2))
				{
					list.Add(currentSecurityIdentifier2);
				}
			}
		}
		GrantAccessInternal(list);
	}

	private void GrantAccessInternal(IEnumerable<SecurityIdentifier> securityIdentifiers)
	{
		ULS.SendTraceTag(1630888248u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "GrantAccessInternal() called on SessionStateServiceApplication ([{0}, {1}])", ((SPPersistedObject)this).Name, ((SPPersistedObject)this).Id);
		if (securityIdentifiers == null)
		{
			return;
		}
		foreach (SecurityIdentifier securityIdentifier in securityIdentifiers)
		{
			Database.GrantAccessInternal(securityIdentifier);
		}
	}

	public override void Provision()
	{
		ULSCat msoulscat_sessionstateservice = ULSCat.msoulscat_sessionstateservice;
		object[] array = new object[2]
		{
			((SPPersistedObject)this).Name,
			null
		};
		_ = ((SPPersistedObject)this).Id;
		array[1] = ((SPPersistedObject)this).Id.ToString();
		ULS.SendTraceTag(1630888249u, msoulscat_sessionstateservice, ULSTraceLevel.High, "SessionStateServiceApplication.Provision() called ([{0}, {1}]).", array);
		if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
		{
			ULS.SendTraceTag(1651322932u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Verbose, "SessionStateServiceApplication.Provision ({0}): Attempting to access farm admin restricted mode.", ((SPPersistedObject)this).Name);
			throw new SecurityException();
		}
		SPDatabaseParameters databaseParameters = SPDatabaseParameters.CreateParameters("SessionStateService", (SPDatabaseParameterOptions)1);
		Provision(databaseParameters);
	}

	internal void Provision(SPDatabaseParameters databaseParameters)
	{
		ULS.SendTraceTag(1651650865u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.High, "SessionStateServiceApplication.Provision() called ({0} [{1}])({2}).", ((SPPersistedObject)this).Name, ((SPPersistedObject)this).Id.ToString(), (databaseParameters == null) ? "<null>" : ((object)databaseParameters).ToString());
		if ((SPPersistedObject)(object)Database == (SPPersistedObject)null)
		{
			CreateAndProvision(databaseParameters);
		}
		else
		{
			ULS.SendTraceTag(1630888289u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.High, "SessionStateServiceApplication.Provision() is not creating a new database since it already has at least one.");
		}
	}

	private void CreateAndProvision(SPDatabaseParameters databaseParameters)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1630888290u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.High, "SessionStateServiceApplication.CreateAndProvision() called.");
		databaseParameters.Validate((SPDatabaseValidation)1);
		databaseParameters.EnsureServiceInstance();
		bool flag = false;
		try
		{
			database = new SessionStateDatabase(databaseParameters);
			((SPPersistedObject)database).Update();
			((SPPersistedObject)database).Provision();
			((SPPersistedObject)this).Update();
			((SPServiceApplication)this).OnDependentProcessIdentityChanged();
			((SPServiceApplication)this).Provision();
			flag = true;
			SessionStateService.RefreshWebConfigModificationsInternal(SPWebService.ContentService, shouldHaveModifications: true);
			ULSCat msoulscat_sessionstateservice = ULSCat.msoulscat_sessionstateservice;
			object[] array = new object[3]
			{
				((SPPersistedObject)database).Name,
				null,
				null
			};
			_ = ((SPPersistedObject)database).Id;
			array[1] = ((SPPersistedObject)database).Id.ToString();
			array[2] = ((SPDatabase)database).Exists.ToString(CultureInfo.InvariantCulture);
			ULS.SendTraceTag(1630888291u, msoulscat_sessionstateservice, ULSTraceLevel.High, "SessionStateServiceApplication.CreateAndProvision() Created database {0} ({1}) (Exists={2})", array);
		}
		finally
		{
			if (!flag && (SPPersistedObject)(object)database != (SPPersistedObject)null)
			{
				SPDatabase val = (SPDatabase)(object)database;
				database = null;
				if ((int)((SPPersistedObject)val).Status == 0)
				{
					((SPPersistedObject)val).Unprovision();
				}
				((SPPersistedObject)val).Delete();
			}
		}
	}

	public override void Unprovision(bool deleteData)
	{
		ULS.SendTraceTag(1630888292u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.High, "SessionStateServiceApplication.Unprovision() called (Database specified={0}, Id={1})", ((SPPersistedObject)(object)database == (SPPersistedObject)null) ? "false" : "true", ((SPPersistedObject)(object)database == (SPPersistedObject)null) ? "<null>" : ((SPPersistedObject)database).Id.ToString());
		if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
		{
			ULS.SendTraceTag(1651322933u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Verbose, "SessionStateServiceApplication.Unprovision ({0}): Attempting to access farm admin restricted mode.", ((SPPersistedObject)this).Name);
			throw new SecurityException();
		}
		((SPServiceApplication)this).Unprovision(deleteData);
		if ((SPPersistedObject)(object)database != (SPPersistedObject)null)
		{
			SessionStateDatabase sessionStateDatabase = database;
			database = null;
			((SPPersistedObject)this).Update();
			if (deleteData)
			{
				((SPPersistedObject)sessionStateDatabase).Unprovision();
			}
			((SPPersistedObject)sessionStateDatabase).Delete();
		}
		SessionStateService.RefreshWebConfigModificationsInternal(SPWebService.ContentService, shouldHaveModifications: false);
	}
}
