using System.Security.Permissions;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Visio.Server.Cmdlet;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class TrustedDataProviderWrapper
{
	private string dataProviderId;

	private int dataProviderType;

	private string description;

	public string DataProviderId => dataProviderId;

	public int DataProviderType => dataProviderType;

	public string DataProviderTypeDescription => description;

	public TrustedDataProviderWrapper(TrustedDataProvider dataProvider)
	{
		if (dataProvider != null)
		{
			dataProviderId = dataProvider.DataProviderId;
			dataProviderType = dataProvider.DataProviderType;
			description = dataProvider.DataProviderTypeDescription;
		}
	}
}
