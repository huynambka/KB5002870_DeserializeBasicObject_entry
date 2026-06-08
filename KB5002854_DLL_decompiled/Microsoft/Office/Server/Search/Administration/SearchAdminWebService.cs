using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("002D0E91-FB01-4e52-B902-9D27160D7E7F")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SearchAdminWebService : SPIisWebService
{
	public override string TypeName => StringResourceManager.GetString(LocStringId.SearchAdminWebService_TypeName_Text);

	public override string Description => StringResourceManager.GetString(LocStringId.SearchAdminWebService_Description_Text);

	public override bool SystemService => true;

	public SearchAdminWebService()
	{
	}

	internal SearchAdminWebService(string name, SPFarm farm)
		: base(farm)
	{
		((SPPersistedObject)this).Update(true);
	}

	internal static void EnsureApplication(SearchServiceApplication searchApp, SPIisWebServiceApplicationPool applicationPool)
	{
		SPFarm farm = ((SPPersistedObject)searchApp).Farm;
		SearchAdminWebService value = ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<SearchAdminWebService>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.SearchAdminWebServiceNotFound));
		}
		SearchAdminWebServiceApplication searchAdminWebServiceApplication = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications).GetValue<SearchAdminWebServiceApplication>(((SPPersistedObject)searchApp).Id.ToString());
		if ((SPPersistedObject)(object)searchAdminWebServiceApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1684695349u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Creating SearchAdminWebServiceApplication for search application {0}.", ((SPPersistedObject)searchApp).Name);
			searchAdminWebServiceApplication = new SearchAdminWebServiceApplication(((SPPersistedObject)searchApp).Id.ToString(), value, applicationPool);
			((SPPersistedObject)searchAdminWebServiceApplication).Update();
		}
		searchAdminWebServiceApplication.EnsureProvisioned();
	}

	internal static SearchAdminWebServiceApplication GetApplication(SearchServiceApplication searchApp)
	{
		SPFarm farm = ((SPPersistedObject)searchApp).Farm;
		SearchAdminWebService value = ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<SearchAdminWebService>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.SearchAdminWebServiceNotFound));
		}
		SearchAdminWebServiceApplication value2 = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications).GetValue<SearchAdminWebServiceApplication>(((SPPersistedObject)searchApp).Id.ToString());
		if ((SPPersistedObject)(object)value2 == (SPPersistedObject)null)
		{
			string message = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.SearchAdminWebServiceApplicationNotFound), new object[1] { ((SPPersistedObject)searchApp).DisplayName });
			throw new InvalidOperationException(message);
		}
		return value2;
	}

	internal static void DeleteApplication(SearchServiceApplication searchApp)
	{
		SPFarm farm = ((SPPersistedObject)searchApp).Farm;
		SearchAdminWebService value = ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<SearchAdminWebService>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.SearchAdminWebServiceNotFound));
		}
		SearchAdminWebServiceApplication value2 = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications).GetValue<SearchAdminWebServiceApplication>(((SPPersistedObject)searchApp).Id.ToString());
		if ((SPPersistedObject)(object)value2 != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1684695351u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Deleting SearchAdminWebServiceApplication associated with search application {0}.", ((SPPersistedObject)searchApp).Name);
			((SPPersistedObject)value2).Unprovision();
			value2.Delete(force: true);
		}
	}

	internal static ISearchApplicationAdminWebService GetApplicationProxy(SearchServiceApplication searchApp, SPServer server)
	{
		SPFarm farm = ((SPPersistedObject)searchApp).Farm;
		SearchAdminWebService value = ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<SearchAdminWebService>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.SearchAdminWebServiceNotFound));
		}
		SearchAdminWebServiceApplication value2 = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications).GetValue<SearchAdminWebServiceApplication>(((SPPersistedObject)searchApp).Id.ToString());
		if ((SPPersistedObject)(object)value2 == (SPPersistedObject)null)
		{
			string message = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.SearchAdminWebServiceApplicationNotFound), new object[1] { ((SPPersistedObject)searchApp).DisplayName });
			throw new InvalidOperationException(message);
		}
		return value2.GetProxy(server);
	}
}
