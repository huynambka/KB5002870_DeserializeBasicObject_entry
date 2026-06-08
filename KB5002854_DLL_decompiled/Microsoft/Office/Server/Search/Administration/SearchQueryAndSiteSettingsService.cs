using System;
using System.Collections;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("8EF0BBB1-66E7-4540-9EAB-F9E4427759EA")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SearchQueryAndSiteSettingsService : SPIisWebService, IServiceAdministration
{
	public override string TypeName => StringResourceManager.GetString(LocStringId.SearchAdmin_TypeName);

	public override string Description => StringResourceManager.GetString(LocStringId.SearchAdmin_Description);

	public override bool Required => true;

	public SearchQueryAndSiteSettingsService()
	{
	}

	internal SearchQueryAndSiteSettingsService(string name, SPFarm farm)
		: base(farm)
	{
	}

	public override SPAdministrationLink GetCreateApplicationLink(Type serviceApplicationType)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		if (SearchAdminUtils.IsSPFSKU())
		{
			return null;
		}
		return new SPAdministrationLink("/_admin/search/TopologyAppSettings.aspx");
	}

	public Type[] GetApplicationTypes()
	{
		return new Type[1] { typeof(SearchServiceApplication) };
	}

	internal SPIisWebServiceApplicationPool GetApplicationPool(string applicationPoolName)
	{
		return ((SPIisWebService)this).EnsureApplicationPool(applicationPoolName);
	}

	public SPPersistedTypeDescription GetApplicationTypeDescription(Type serviceApplicationType)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		if (serviceApplicationType != typeof(SearchServiceApplication))
		{
			throw new NotSupportedException();
		}
		return new SPPersistedTypeDescription(StringResourceManager.GetString(LocStringId.SearchAdmin_DefaultAppName_Title), StringResourceManager.GetString(LocStringId.SearchAdmin_DefaultAppName_Desc));
	}

	public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
	{
		if (provisioningContext == null)
		{
			throw new ArgumentNullException("provisioningContext");
		}
		if (serviceApplicationType != typeof(SearchServiceApplication))
		{
			throw new NotSupportedException();
		}
		SPProcessIdentity processIdentity = ((SPWindowsService)SearchService.Service).ProcessIdentity;
		if (processIdentity.Username != provisioningContext.ApplicationProcessAccount.LookupName())
		{
			processIdentity.ProcessAccount = provisioningContext.ApplicationProcessAccount;
			((SPPersistedObject)processIdentity).Update();
		}
		SearchRuntimeService searchRuntimeService = ((IEnumerable)SPFarm.Local.Services).OfType<SearchRuntimeService>().FirstOrDefault();
		if ((SPPersistedObject)(object)searchRuntimeService != (SPPersistedObject)null && ((SPWindowsService)searchRuntimeService).ProcessIdentity.Username != provisioningContext.ApplicationProcessAccount.LookupName())
		{
			((SPWindowsService)searchRuntimeService).ProcessIdentity.ProcessAccount = provisioningContext.ApplicationProcessAccount;
			((SPPersistedObject)((SPWindowsService)searchRuntimeService).ProcessIdentity).Update();
			((SPWindowsService)searchRuntimeService).ProcessIdentity.Deploy();
		}
		SearchConfigWizard farmSearchConfigWizard = SearchConfigWizard.FarmSearchConfigWizard;
		farmSearchConfigWizard.NewSSAName = name;
		farmSearchConfigWizard.SearchManagerWebServiceApplicationPool = provisioningContext.IisWebServiceApplicationPool;
		farmSearchConfigWizard.SearchAdminWebServiceApplicationPool = provisioningContext.IisWebServiceApplicationPool;
		farmSearchConfigWizard.UpdateContext();
		((SPJobDefinition)(object)SearchConfigurationJobDefinition.Create(farmSearchConfigWizard)).WaitForSharepointJob();
		farmSearchConfigWizard.RefreshContext();
		if (farmSearchConfigWizard.TimerJobExitStatus == SearchConfigurationTimerJobStatus.Pass)
		{
			return (SPServiceApplication)(object)SearchServiceApplication.GetApplicationByName(name);
		}
		throw new Exception(farmSearchConfigWizard.TimerJobFailureMessage);
	}

	public SPServiceApplicationProxy CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext)
	{
		if ((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		if (((object)serviceApplication).GetType() != typeof(SearchServiceApplication))
		{
			throw new NotSupportedException();
		}
		return (SPServiceApplicationProxy)(object)SearchService.Service.CreateProxy(name, serviceApplication as SearchServiceApplication);
	}
}
