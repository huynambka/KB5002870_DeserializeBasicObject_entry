using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.Access.Services.MossHost;

internal sealed class AccessServicesWebServiceApplicationBackupBehaviorAttribute : IisWebServiceApplicationBackupBehaviorAttribute
{
	private AccessServicesWebServiceApplication m_serviceApplication;

	public override bool CanRenameOnRestore => true;

	private AccessServicesWebServiceApplication ServiceApplication
	{
		get
		{
			if ((SPPersistedObject)(object)m_serviceApplication == (SPPersistedObject)null)
			{
				m_serviceApplication = ((IisWebServiceApplicationBackupBehaviorAttribute)this).ServiceApplication as AccessServicesWebServiceApplication;
			}
			return m_serviceApplication;
		}
	}

	public override bool OnPreRestore(object sender, SPRestoreInformation args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		((SPPersistedObject)ServiceApplication).Name = ((SPBackupRestoreInformation)args).GetParameter("SPName");
		return true;
	}

	public override bool OnRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		((SPBackupRestoreInformation)info).Log((SPBackupRestoreLogSeverity)7, string.Format(CultureInfo.InvariantCulture, "Restoring {0}.", new object[1] { ((SPPersistedObject)ServiceApplication).Name }));
		AccessServicesWebServiceApplication applicationByName = AccessServicesWebServiceApplication.GetApplicationByName(((SPPersistedObject)ServiceApplication).Name);
		if ((SPPersistedObject)(object)applicationByName != (SPPersistedObject)null)
		{
			((SPBackupRestoreInformation)info).Log((SPBackupRestoreLogSeverity)7, string.Format(CultureInfo.InvariantCulture, "Merging backed-up object with live object (Name: {0}; ID: {1})", new object[2]
			{
				((SPPersistedObject)applicationByName).Name,
				((SPPersistedObject)applicationByName).Id
			}));
		}
		info.ChangePersistedObjectParentId(((SPPersistedObject)AccessServicesWebService.Local).Id);
		return true;
	}

	public override bool OnPostRestore(object sender, SPRestoreInformation info)
	{
		((SPBackupRestoreInformation)info).Log((SPBackupRestoreLogSeverity)7, string.Format(CultureInfo.InvariantCulture, "Successfully restored application {0}.", new object[1] { ((SPPersistedObject)ServiceApplication).Name }));
		return true;
	}

	public override void AddChildObjects(SPBackupRestoreObject parent)
	{
		ULS.SendTraceTag(566162u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "AccessServicesWebServiceApplicationBackupBehaviorAttribute.AddBackupObjects: Storing type name and description");
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		parent.Parent.Information.SetParameter("SPDescription", (object)StringManager.GetString(StringManager.StringId.Administration_Services_IBackupRestore_Description, BrandStrings.AccessServices, BrandStrings.Access));
		parent.Information.SetParameter("SPDescription", (object)StringManager.GetString(StringManager.StringId.Administration_Services_IBackupRestore_Application_Description, BrandStrings.AccessServices, BrandStrings.Access));
	}
}
