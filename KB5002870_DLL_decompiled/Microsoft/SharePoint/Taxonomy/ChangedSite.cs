using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "FAB02250-F233-461f-812E-EE265E246459", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ChangedSite : ChangedItem
{
	private const string SiteChanged = "SiteGuid";

	private const string TermSetChanged = "TermSetId";

	private const string TermChanged = "TermId";

	private Guid siteId;

	private Guid termSetId;

	private Guid termId;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid SiteId => siteId;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid TermSetId => termSetId;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid TermId => termId;

	internal ChangedSite(IDataReader dataReader)
		: base(dataReader)
	{
	}

	internal override void Initialize(string changeData)
	{
		if (string.IsNullOrEmpty(changeData))
		{
			return;
		}
		XmlDocument xmlDocument = CommonUtilities.LoadXml(changeData);
		if (xmlDocument.ChildNodes.Count != 1)
		{
			return;
		}
		foreach (XmlNode childNode in xmlDocument.ChildNodes[0].ChildNodes)
		{
			string text = childNode.Name.Trim();
			if (text.Equals("SiteGuid", StringComparison.OrdinalIgnoreCase))
			{
				siteId = new Guid(childNode.InnerText);
			}
			else if (text.Equals("TermId", StringComparison.OrdinalIgnoreCase))
			{
				termId = new Guid(childNode.InnerText);
			}
			else if (text.Equals("TermSetId", StringComparison.OrdinalIgnoreCase))
			{
				termSetId = new Guid(childNode.InnerText);
			}
		}
	}
}
