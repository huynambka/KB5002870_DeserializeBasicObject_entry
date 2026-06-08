using System.Xml;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;

internal class PolicyDirtyCollection
{
	internal const string folderPolicyDirtyBag = "_PolicyInternalData";

	internal const string nsPolicyChangesBagUri = "microsoft.office.server.policy.changes";

	private SPContentType ct;

	private XmlDocument xmlDirtyItems;

	private XmlNamespaceManager nsManager;

	internal SPContentType ContentType => ct;

	internal XmlDocument Xml
	{
		get
		{
			return xmlDirtyItems;
		}
		set
		{
			xmlDirtyItems = value;
		}
	}

	internal XmlNamespaceManager NamespaceManager => nsManager;

	internal PolicyDirtyCollection(Policy policy, string xmlDirtyBag)
	{
		ct = policy.ContentType;
		xmlDirtyItems = CommonUtilities.LoadXml(xmlDirtyBag);
		nsManager = new XmlNamespaceManager(xmlDirtyItems.NameTable);
		nsManager.AddNamespace("dp", "microsoft.office.server.policy.changes");
	}
}
