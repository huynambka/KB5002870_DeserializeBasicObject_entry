using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "78C8F4D6-FC4F-46d4-8D00-7BB050DD7059", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ChangedItem
{
	private Guid partitionId;

	private Guid changedItemId;

	private ChangedItemType changedItemType;

	private ChangedOperationType operationType;

	private DateTime changedTime;

	private string modifiedBy;

	private int changedItemInternalId;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string ChangedBy => modifiedBy;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public DateTime ChangedTime => changedTime;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid Id => changedItemId;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public ChangedItemType ItemType => changedItemType;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public ChangedOperationType Operation => operationType;

	internal Guid PartitionId => partitionId;

	internal int InternalId => changedItemInternalId;

	private ChangedItem()
	{
	}

	internal ChangedItem(IDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		partitionId = dataReader.GetGuid("a0");
		if (!dataReader.IsNull("a50"))
		{
			changedItemId = dataReader.GetGuid("a50");
		}
		changedItemType = (ChangedItemType)dataReader.GetInt("a52");
		changedTime = dataReader.GetDateTime("a54");
		operationType = (ChangedOperationType)dataReader.GetInt("a53");
		if (!dataReader.IsNull("a56"))
		{
			modifiedBy = dataReader.GetString("a56");
		}
		if (!dataReader.IsNull("a51"))
		{
			changedItemInternalId = dataReader.GetInt("a51");
		}
		if (!dataReader.IsNull("a55"))
		{
			string changeData = dataReader.GetString("a55");
			Initialize(changeData);
		}
	}

	internal virtual void Initialize(string changeData)
	{
	}

	internal static string GetElementValue(XmlDocument document, string elementName)
	{
		XmlNodeList elementsByTagName = document.GetElementsByTagName(elementName);
		string result = null;
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			result = elementsByTagName[0].InnerText;
		}
		return result;
	}
}
