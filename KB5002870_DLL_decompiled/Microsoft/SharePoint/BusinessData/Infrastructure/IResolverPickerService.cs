using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[ServiceContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlSerializerFormat]
internal interface IResolverPickerService
{
	[OperationContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	uint GetEntityInstances(string siteId, string systemInstanceName, string entityNamespace, string entityName, string finderName, string displayFieldName, string searchToken, bool usedForPicking, uint maxResults, uint refreshInterval, out string[] columnNames, out string[] localizedColumnNames, out bool[] showInPicker, out string[] values, out bool hasEntityMetadata, out string message, out bool success);

	[OperationContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	string[] DecodeEntityInstanceId(string bstrSiteId, string bstrEntityInstanceId, bool fFormatAsXml, out string message, out bool success);

	[OperationContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool ReadEntityInstance(string siteId, string entityInstanceReference, string displayFieldName, bool fFormatAsXml, out string[] ids, out string displayName, out string message, out bool success);
}
