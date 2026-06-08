using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "5E776E93-0414-44a7-9A54-A00C594ED47C", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ChangedTermSet : ChangedItem
{
	private const string FromGroupGuidTag = "FromGroupGuid";

	private const string FromTermSetIdTag = "FromTermSetId";

	private Guid groupId;

	private Guid fromGroupId;

	private int fromTermSetInternalId;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid GroupId => groupId;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid FromGroupId => fromGroupId;

	internal int FromTermSetInternalId => fromTermSetInternalId;

	internal ChangedTermSet(IDataReader dataReader)
		: base(dataReader)
	{
		groupId = dataReader.GetGuid("a48");
	}

	internal override void Initialize(string changeData)
	{
		if (!string.IsNullOrEmpty(changeData))
		{
			XmlDocument document = CommonUtilities.LoadXml(changeData);
			if (base.Operation == ChangedOperationType.Move)
			{
				string elementValue = ChangedItem.GetElementValue(document, "FromGroupGuid");
				fromGroupId = XmlConvert.ToGuid(elementValue);
			}
			else if (base.Operation == ChangedOperationType.Copy)
			{
				string elementValue = ChangedItem.GetElementValue(document, "FromTermSetId");
				fromTermSetInternalId = XmlConvert.ToInt32(elementValue);
			}
		}
	}
}
