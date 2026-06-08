using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[Guid("361789E9-7EFB-4b5a-AC08-2526ECA608B9")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class MetadataWebService : SPIisWebService, IServiceAdministration, IBackupRestore
{
	public override string TypeName => Resources.GetString("ServiceName");

	public override string Description => Resources.GetString("ServiceDescription");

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

	public MetadataWebService()
	{
	}

	internal MetadataWebService(SPFarm farm)
		: base(farm)
	{
	}

	internal MetadataWebService(string name, SPFarm farm)
		: base(farm)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(name, "name");
		if (serviceApplicationType != typeof(MetadataWebServiceApplication))
		{
			throw new NotSupportedException();
		}
		SPDatabaseParameters databaseParameters = SPDatabaseParameters.CreateParameters(name, (SPDatabaseParameterOptions)1);
		MetadataWebServiceApplication metadataWebServiceApplication = ((SPPersistedObject)this).Farm.GetObject(name, ((SPPersistedObject)this).Id, serviceApplicationType) as MetadataWebServiceApplication;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)metadataWebServiceApplication)
		{
			SPIisWebServiceApplicationPool applicationPool = null;
			if (provisioningContext != null && (SPPersistedObject)(object)provisioningContext.IisWebServiceApplicationPool != (SPPersistedObject)null)
			{
				applicationPool = provisioningContext.IisWebServiceApplicationPool;
			}
			metadataWebServiceApplication = MetadataWebServiceApplication.Create(name, this, databaseParameters, applicationPool);
		}
		return (SPServiceApplication)(object)metadataWebServiceApplication;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public SPServiceApplicationProxy CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(name, "name");
		if ((SPPersistedObject)null == (SPPersistedObject)(object)serviceApplication)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		if (((object)serviceApplication).GetType() != typeof(MetadataWebServiceApplication))
		{
			throw new NotSupportedException();
		}
		MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = CreateProxy(name, ((SPIisWebServiceApplication)(MetadataWebServiceApplication)(object)serviceApplication).Uri) as MetadataWebServiceApplicationProxy;
		SetConfigDefaultProxyValues(metadataWebServiceApplicationProxy);
		return (SPServiceApplicationProxy)(object)metadataWebServiceApplicationProxy;
	}

	public SPPersistedTypeDescription GetApplicationTypeDescription(Type serviceApplicationType)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		if (serviceApplicationType != typeof(MetadataWebServiceApplication))
		{
			throw new NotSupportedException();
		}
		return new SPPersistedTypeDescription(Resources.GetString("ServiceApplicationName"), Resources.GetString("MetadataServiceApplicationDescription"));
	}

	public Type[] GetApplicationTypes()
	{
		return new Type[1] { typeof(MetadataWebServiceApplication) };
	}

	public override SPAdministrationLink GetCreateApplicationLink(Type serviceApplicationType)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return new SPAdministrationLink("/_admin/ManageMetadataService.aspx");
	}

	internal SPServiceApplicationProxy CreateProxy(string name, Uri serviceApplicationUri)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(name, "name");
		CommonUtilities.ConfirmNotNull(serviceApplicationUri, "serviceApplicationUri");
		MetadataWebServiceProxy metadataWebServiceProxy = (MetadataWebServiceProxy)(object)((SPPersistedObject)this).Farm.GetObject(string.Empty, ((SPPersistedObject)((SPPersistedObject)this).Farm).Id, typeof(MetadataWebServiceProxy));
		if ((SPPersistedObject)null == (SPPersistedObject)(object)metadataWebServiceProxy)
		{
			throw new InvalidOperationException(Resources.GetString("ErrorProxyNotExisting"));
		}
		return (SPServiceApplicationProxy)(object)metadataWebServiceProxy.CreateProxy(name, serviceApplicationUri);
	}

	internal static void EnableQuotaAndSetQuotaValues(Guid contentDatabaseId, int groupsPerPartition, int termSetsPerPartition, int termsPerPartition, int labelsPerPartition, int propertiesPerPartition)
	{
		ULS.SendTraceTag(7354332u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Metadata quota updated via MetadataWebService.EnableQuotaAndSetQuotaValues");
		SPContentDatabase contentDatabase = SPServiceDsnObjectProvider.GetContentDatabase(contentDatabaseId);
		TaxonomyDatabaseExtensionConnectionInfo connectionInfo = new TaxonomyDatabaseExtensionConnectionInfo(contentDatabase);
		TaxonomyDatabaseAdapter taxonomyDatabaseAdapter = new TaxonomyDatabaseAdapter(connectionInfo);
		taxonomyDatabaseAdapter.EnableAndUpdatePartitionQuota(groupsPerPartition, termSetsPerPartition, termsPerPartition, labelsPerPartition, propertiesPerPartition);
	}

	internal static void DisableQuota(Guid contentDatabaseId)
	{
		ULS.SendTraceTag(7354333u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Metadata quota disabled via MetadataWebService.DisableQuota");
		SPContentDatabase contentDatabase = SPServiceDsnObjectProvider.GetContentDatabase(contentDatabaseId);
		TaxonomyDatabaseExtensionConnectionInfo connectionInfo = new TaxonomyDatabaseExtensionConnectionInfo(contentDatabase);
		TaxonomyDatabaseAdapter taxonomyDatabaseAdapter = new TaxonomyDatabaseAdapter(connectionInfo);
		taxonomyDatabaseAdapter.DisablePartitionQuota();
	}

	internal static void SetConfigDefaultProxyValues(MetadataWebServiceApplicationProxy defaultProxy)
	{
		SPFarm local = SPFarm.Local;
		bool flag = false;
		bool flag2 = false;
		MetadataWebServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<MetadataWebServiceProxy>();
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			SPServiceApplicationProxyCollection applicationProxies = ((SPServiceProxy)value).ApplicationProxies;
			foreach (SPServiceApplicationProxy item in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)applicationProxies)
			{
				MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = null;
				if ((SPPersistedObject)(object)item != (SPPersistedObject)null)
				{
					metadataWebServiceApplicationProxy = item as MetadataWebServiceApplicationProxy;
				}
				if ((SPPersistedObject)(object)metadataWebServiceApplicationProxy != (SPPersistedObject)null)
				{
					if (metadataWebServiceApplicationProxy.IsDefaultKeywordTaxonomy)
					{
						flag = true;
					}
					if (metadataWebServiceApplicationProxy.IsDefaultSiteCollectionTaxonomy)
					{
						flag2 = true;
					}
				}
			}
		}
		bool flag3 = false;
		if (!flag)
		{
			defaultProxy.IsDefaultKeywordTaxonomy = true;
			flag3 = true;
		}
		if (!flag2)
		{
			defaultProxy.IsDefaultSiteCollectionTaxonomy = true;
			flag3 = true;
		}
		if (flag3)
		{
			((SPPersistedObject)defaultProxy).Update();
		}
		ULS.SendTraceTag(1647865397u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "MetadataWebServiceApplicationProxy '{0}' configured default values. IsDefaultKeywordTaxonomy: {1} IsDefaultSiteCollectionTaxonomy: {2}", ((SPPersistedObject)defaultProxy).Name, !flag, !flag2);
	}

	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		CommonUtilities.ConfirmNotNull(parent, "parent");
		if (((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)this).Applications).Count == 0)
		{
			ULS.SendTraceTag(947531827u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "MetadataWebService does not have any application in the farm; so it does not have objects to back up");
			return;
		}
		SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
		val.Information.SetParameter("SPTypeName", (object)Resources.GetString("ServiceName"));
		val.Information.SetParameter("SPDescription", (object)Resources.GetFormattedString("ServiceOrProxyBRDescription", Resources.GetString("ServiceName")));
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)this).Applications)
		{
			MetadataWebServiceApplication metadataWebServiceApplication = item as MetadataWebServiceApplication;
			if ((SPPersistedObject)(object)metadataWebServiceApplication != (SPPersistedObject)null)
			{
				IBackupRestore val2 = (IBackupRestore)(object)metadataWebServiceApplication;
				if (val2 != null)
				{
					val2.AddBackupObjects(val);
				}
			}
		}
		foreach (SPJobDefinition item2 in (SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)this).JobDefinitions)
		{
			HubTimerJobDefinition hubTimerJobDefinition = item2 as HubTimerJobDefinition;
			if ((SPPersistedObject)(object)hubTimerJobDefinition != (SPPersistedObject)null)
			{
				IBackupRestore val3 = (IBackupRestore)(object)hubTimerJobDefinition;
				if (val3 != null)
				{
					val3.AddBackupObjects(val);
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
