using System;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Project.Server.Data;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true, ApplyToMembers = false)]
internal abstract class ProjectServiceBase : SPWindowsService, IServiceIdentityWithAccessToDatabase
{
	public override bool Hidden => true;

	public override bool AutoProvision
	{
		get
		{
			PsiService psiService = PsiService.Get(((SPPersistedObject)this).Farm);
			if ((SPPersistedObject)(object)psiService == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(8419266u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Unexpected, "Failed to get the PsiService. Fall back to returning false for AutoProvision property of service '{0}'", ((SPPersistedObject)this).TypeName);
				return false;
			}
			return ((SPService)psiService).AutoProvision;
		}
		set
		{
			throw new InvalidOperationException(PrjAdminResourceManager.GetLocalizedString("ProjectService_AutoProvisionReadOnly_Error", ((SPPersistedObject)this).TypeName));
		}
	}

	public abstract SqlDatabaseRole[] SqlRolesTheIdentityMustBeIn { get; }

	public string NewUsername => ((SPWindowsService)this).ProcessIdentity.Username;

	public ProjectServiceBase()
	{
	}

	public ProjectServiceBase(string name, SPFarm farm)
		: base(name, farm)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)null == (SPPersistedObject)(object)farm.TimerService || (SPPersistedObject)null == (SPPersistedObject)(object)((SPWindowsService)farm.TimerService).ProcessIdentity)
		{
			throw new ProvisionException(string.Format(CultureInfo.InvariantCulture, "{0} - Could not find TimerService or TimerService Identity.", new object[1] { name }));
		}
		SPProcessIdentity processIdentity = ((SPWindowsService)this).ProcessIdentity;
		SPProcessIdentity processIdentity2 = ((SPWindowsService)farm.TimerService).ProcessIdentity;
		processIdentity.ManagedAccount = processIdentity2.ManagedAccount;
		processIdentity.CurrentIdentityType = processIdentity2.CurrentIdentityType;
	}

	public override void Provision()
	{
		ULS.SendTraceTag(959805554u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Beginning ProjectBaseService.Provision for {0}.", ((SPPersistedObject)this).TypeName);
		try
		{
			((SPPersistedObject)this).Provision();
		}
		catch (Exception ex)
		{
			GeneralExceptionHandler.SendExceptionTag(1381458u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ex, null);
		}
		finally
		{
			ULS.SendTraceTag(959805556u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Ending ProjectBaseService.Provision for {0}.", ((SPPersistedObject)this).TypeName);
		}
	}

	public override void UpdateCredentials(string formerUsername)
	{
		((SPWindowsService)this).UpdateCredentials(formerUsername);
		if ((SPPersistedObject)(object)((SPPersistedObject)this).Farm == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1731604582u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Unexpected, "Skipping UpdateCredentials for {0} because its farm cannot be found.", ((SPPersistedObject)this).Name);
			return;
		}
		PsiService psiService = PsiService.Get(((SPPersistedObject)this).Farm);
		if ((SPPersistedObject)(object)psiService == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1731475043u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Skipping UpdateCredentials for {0} because PsiService is not set", ((SPPersistedObject)this).Name);
			return;
		}
		foreach (PsiServiceApplication allPsiServiceApplication in PsiServiceApplication.GetAllPsiServiceApplications())
		{
			ULS.SendTraceTag(4506244u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "UpdateCredentials for Project Service Application with Id='{0}', Name='{1}'", ((SPPersistedObject)allPsiServiceApplication).Id, ((SPPersistedObject)allPsiServiceApplication).Name);
			foreach (IProjectDataStorage database in allPsiServiceApplication.Databases)
			{
				DatabasePermissionsManager instance = DatabasePermissionsManager.GetInstance(allPsiServiceApplication, database);
				instance.TryGrantPermissionsToProjectServerSchema(this);
			}
			allPsiServiceApplication.GrantAccessToWebApps(allPsiServiceApplication.WebApplications.Select((SPWebApplication wa) => ((SPPersistedObject)wa).Id), ((SPWindowsService)this).ProcessIdentity.Username);
		}
	}
}
