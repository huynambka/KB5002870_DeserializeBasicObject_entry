using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.SoapServer;

[ServiceContract(Namespace = "http://schemas.microsoft.com/sharepoint/claims/")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlSerializerFormat]
public interface IClaimProviderWebService
{
	[OperationContract]
	string[] ClaimTypes(string[] providerNames);

	[OperationContract]
	string[] ClaimValueTypes(string[] providerNames);

	[OperationContract]
	string[] EntityTypes(string[] providerNames);

	[OperationContract]
	SPProviderSchema[] ProviderSchemas(string[] providerNames);

	[OperationContract]
	SPProviderSchema HierarchyProviderSchema();

	[OperationContract(Name = "GetHierarchyAll")]
	SPProviderHierarchyTree[] GetHierarchy(string[] providerNames, SPPrincipalType principalType, int numberOfLevels);

	[OperationContract]
	SPProviderHierarchyTree GetHierarchy(string providerName, SPPrincipalType principalType, string hierarchyNodeID, int numberOfLevels);

	[OperationContract(Name = "SearchAll")]
	SPProviderHierarchyTree[] Search(string[] providerNames, SPPrincipalType principalType, string searchPattern, int maxCount);

	[OperationContract]
	SPProviderHierarchyTree[] Search(SPProviderSearchArguments[] providerSearchArguments, SPPrincipalType principalType, string searchPattern);

	[OperationContract]
	PickerEntity[] Resolve(string[] providerNames, SPPrincipalType principalType, string resolveInput);

	[OperationContract(Name = "ResolveClaim")]
	PickerEntity[] Resolve(string[] providerNames, SPPrincipalType principalType, SPClaim resolveInput);

	[OperationContract(Name = "ResolveMultiple")]
	PickerEntity[] Resolve(string[] providerNames, SPPrincipalType principalType, string[] resolveInput);

	[OperationContract(Name = "ResolveMultipleClaim")]
	PickerEntity[] Resolve(string[] providerNames, SPPrincipalType principalType, SPClaim[] resolveInput);
}
