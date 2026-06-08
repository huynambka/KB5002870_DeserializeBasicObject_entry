using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[Guid("26012B6F-B59A-499a-AAF3-482374F74EFB")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportedServiceApplication("B7130291-C7B0-4fff-92F3-65A6FA0E3F7C", "1.0.0.0", typeof(MetadataWebServiceApplicationProxy))]
internal sealed class MetadataWebServiceProxy : SPIisWebServiceProxy, IServiceProxyAdministration, IBackupRestore
{
	public override string TypeName => Resources.GetString("ServiceProxyName");

	bool IBackupRestore.CanRenameOnRestore => false;

	bool IBackupRestore.CanSelectForBackup
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	bool IBackupRestore.CanSelectForRestore
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	ulong IBackupRestore.DiskSizeRequired => 0uL;

	public MetadataWebServiceProxy()
	{
	}

	internal MetadataWebServiceProxy(SPFarm farm)
		: base(farm)
	{
	}

	internal MetadataWebServiceProxy(string name, SPFarm farm)
		: base(farm)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public SPServiceApplicationProxy CreateProxy(Type serviceApplicationProxyType, string name, Uri serviceApplicationUri, SPServiceProvisioningContext provisioningContext)
	{
		if (serviceApplicationProxyType != typeof(MetadataWebServiceApplicationProxy))
		{
			throw new NotSupportedException();
		}
		return (SPServiceApplicationProxy)(object)CreateProxy(name, serviceApplicationUri);
	}

	internal MetadataWebServiceApplicationProxy CreateProxy(string name, Uri serviceApplicationUri)
	{
		MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)this).ApplicationProxies).GetValue<MetadataWebServiceApplicationProxy>(name);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)metadataWebServiceApplicationProxy)
		{
			metadataWebServiceApplicationProxy = new MetadataWebServiceApplicationProxy(name, this, serviceApplicationUri);
			metadataWebServiceApplicationProxy.IsPartitioned = false;
		}
		return metadataWebServiceApplicationProxy;
	}

	public SPPersistedTypeDescription GetProxyTypeDescription(Type serviceApplicationProxyType)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		return new SPPersistedTypeDescription(Resources.GetString("ServiceApplicationProxyName"), Resources.GetString("ServiceApplicationProxyDescription"));
	}

	public Type[] GetProxyTypes()
	{
		return new Type[1] { typeof(MetadataWebServiceApplicationProxy) };
	}

	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		CommonUtilities.ConfirmNotNull(parent, "parent");
		if (((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)this).ApplicationProxies).Count == 0)
		{
			ULS.SendTraceTag(1630828648u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebServiceProxy does not have any application proxy in the farm; so it does not have objects to back up");
			return;
		}
		SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
		val.Information.SetParameter("SPTypeName", (object)Resources.GetString("ServiceProxyName"));
		val.Information.SetParameter("SPDescription", (object)Resources.GetFormattedString("ServiceOrProxyBRDescription", Resources.GetString("ServiceProxyName")));
		foreach (SPServiceApplicationProxy item in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)this).ApplicationProxies)
		{
			MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = item as MetadataWebServiceApplicationProxy;
			if ((SPPersistedObject)(object)metadataWebServiceApplicationProxy != (SPPersistedObject)null)
			{
				IBackupRestore val2 = (IBackupRestore)(object)metadataWebServiceApplicationProxy;
				if (val2 != null)
				{
					val2.AddBackupObjects(val);
				}
			}
		}
	}

	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnBackup(object sender, SPBackupInformation info)
	{
		if (info != null)
		{
			((SPBackupRestoreInformation)info).CurrentProgress = 50;
		}
		return true;
	}

	bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation info)
	{
		if (info != null)
		{
			((SPBackupRestoreInformation)info).CurrentProgress = 100;
		}
		return true;
	}

	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation info)
	{
		if (info != null)
		{
			((SPBackupRestoreInformation)info).CurrentProgress = 100;
		}
		return true;
	}

	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnRestore(object sender, SPRestoreInformation info)
	{
		if (info != null)
		{
			((SPBackupRestoreInformation)info).CurrentProgress = 50;
		}
		return true;
	}
}
