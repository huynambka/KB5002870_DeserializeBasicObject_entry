using System;
using System.Web.Services;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class People : GenericService, IPeople
{
	[WebMethod]
	public bool IsClaimsMode()
	{
		try
		{
			bool flag = false;
			Uri contextUri = SPAlternateUrl.ContextUri;
			return SPClaimProviderOperations.IsClaimsMode(contextUri);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public PrincipalInfo[] ResolvePrincipals(string[] principalKeys, SPPrincipalType principalType, bool addToUserInfoList)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			IPeople people = base.Factory.CreatePeople();
			return people.ResolvePrincipals(principalKeys, principalType, addToUserInfoList);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public PrincipalInfo[] SearchPrincipals(string searchText, int maxResults, SPPrincipalType principalType)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			IPeople people = base.Factory.CreatePeople();
			return people.SearchPrincipals(searchText, maxResults, principalType);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}
}
