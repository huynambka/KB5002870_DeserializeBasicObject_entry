using System;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.Project.Server.Administration;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class PSWebServiceBackupBehaviorAttribute : IisWebServiceApplicationBackupBehaviorAttribute
{
	public override bool CanRenameOnRestore => false;

	public override bool CanSelectForBackup
	{
		get
		{
			PsiServiceApplication psi = (PsiServiceApplication)(object)((IisWebServiceApplicationBackupBehaviorAttribute)this).ServiceApplication;
			return ProjectInstanceManager.GetFirstValidInstance(psi) != null;
		}
		set
		{
		}
	}

	public override void AddChildObjects(SPBackupRestoreObject self)
	{
		self.Information.SetParameter("SPTypeName", (object)PrjAdminResourceManager.GetLocalizedString("admin_backup_projectpsisharedapp_description"));
		self.Information.SetParameter("SPDescription", (object)PrjAdminResourceManager.GetLocalizedString("admin_backup_projectpsisharedapp_description"));
	}

	public override bool OnPrepareBackup(object sender, SPBackupInformation args)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		PsiServiceApplication psiServiceApplication = (PsiServiceApplication)(object)((IisWebServiceApplicationBackupBehaviorAttribute)this).ServiceApplication;
		((SPBackupRestoreInformation)args).SetParameter("Id", (object)((SPPersistedObject)psiServiceApplication).Id);
		((SPBackupRestoreInformation)args).SetParameter("SPName", (object)((SPPersistedObject)psiServiceApplication).Name);
		if ((int)psiServiceApplication.CurrentIdentityType == 3)
		{
			((SPBackupRestoreInformation)args).SetParameter("SPUserName", (object)psiServiceApplication.Username);
		}
		return true;
	}

	public override bool OnBackup(object sender, SPBackupInformation args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		((SPBackupRestoreInformation)args).CurrentProgress = 50;
		return true;
	}

	public override bool OnBackupComplete(object sender, SPBackupInformation args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		((SPBackupRestoreInformation)args).CurrentProgress = 100;
		return true;
	}

	public override bool OnPreRestore(object sender, SPRestoreInformation args)
	{
		PsiServiceApplication psiServiceApplication = (PsiServiceApplication)(object)((IisWebServiceApplicationBackupBehaviorAttribute)this).ServiceApplication;
		((SPPersistedObject)psiServiceApplication).Id = new Guid(((SPBackupRestoreInformation)args).GetParameter("Id"));
		((SPPersistedObject)psiServiceApplication).Name = ((SPBackupRestoreInformation)args).GetParameter("SPName");
		if (!args.Initializing)
		{
			ULS.SendTraceTag(946630007u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "OnPreRestore for PsiServiceApplication {0}.", ((SPBackupRestoreInformation)args).Self.Id);
		}
		return true;
	}

	public override bool OnRestore(object sender, SPRestoreInformation args)
	{
		PsiServiceApplication psiServiceApplication = (PsiServiceApplication)(object)((IisWebServiceApplicationBackupBehaviorAttribute)this).ServiceApplication;
		PsiService value = ((SPPersistedObjectCollection<SPService>)(object)((SPPersistedObject)psiServiceApplication).Farm.Services).GetValue<PsiService>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)0, string.Format(Utils.GetUserLocaleCulture(), "Can't obtain ProjectApplicationService restoring object '{0}.", new object[1] { ((SPBackupRestoreInformation)args).GetParameter("SPName") }));
			throw new InvalidOperationException("ProjectSite.OnRestore");
		}
		args.ChangePersistedObjectParentId(((SPPersistedObject)value).Id);
		((SPPersistedObject)psiServiceApplication).Status = (SPObjectStatus)2;
		((SPPersistedObject)psiServiceApplication).Update();
		((SPBackupRestoreInformation)args).CurrentProgress = 50;
		return true;
	}

	public override bool OnPostRestore(object sender, SPRestoreInformation args)
	{
		PsiServiceApplication psiServiceApplication = (PsiServiceApplication)(object)((IisWebServiceApplicationBackupBehaviorAttribute)this).ServiceApplication;
		((SPPersistedObject)psiServiceApplication).Status = (SPObjectStatus)0;
		((SPPersistedObject)psiServiceApplication).Update();
		((SPBackupRestoreInformation)args).CurrentProgress = 100;
		return true;
	}
}
