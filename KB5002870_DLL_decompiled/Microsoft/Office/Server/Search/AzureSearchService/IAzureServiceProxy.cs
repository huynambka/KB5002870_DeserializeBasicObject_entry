using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.AzureSearchService;

[Guid("0FF1CE16-0184-0000-0000-000000000000")]
[InterfaceType(ComInterfaceType.InterfaceIsDual)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IAzureServiceProxy
{
	ulong SubmitDocuments(string azureServiceLocation, string authRealm, string SPOServiceTenantID, string SearchContentService_ContentFarmId, string portalURL, string testId, string farmLabel, string encryptionCert, bool allowUnencryptedSubmit, sSubmitDocument[] documents, out sDocumentResult[] results, out sAzureRequestInfo RequestInfo);

	ulong SubmitDocumentsWithoutEncryption(string azureServiceLocation, string authRealm, string SPOServiceTenantID, string SearchContentService_ContentFarmId, string portalURL, string testId, string farmLabel, bool enableSearchContentServiceAPI, sSubmitDocument[] documents, out sDocumentResult[] results, out sAzureRequestInfo RequestInfo);

	ulong GetDocumentsStatus(string authRealm, string SPOServiceTenantID, string[] operationsURLs, out sStatusResult[] results, out sAzureRequestInfo RequestInfo);

	ulong ConvertBLOB2String(byte[] blob, out string output, out sAzureRequestInfo RequestInfo);

	ulong SerializeString(string input, out string output, out sAzureRequestInfo RequestInfo);

	ulong FileTimeToDateTime(long fileTime, out string dateTime, out sAzureRequestInfo RequestInfo);

	ulong CheckString(string input, out bool isCorrect);

	ulong GetStatus(string portalURL, string tenantID, string authRealm, string SPOIndexTypeName, string accessURL, out bool bSearchable, out bool bIndexing);
}
