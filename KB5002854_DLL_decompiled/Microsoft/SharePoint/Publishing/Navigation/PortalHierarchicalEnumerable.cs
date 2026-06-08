using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Navigation;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PortalHierarchicalEnumerable : IHierarchicalEnumerable, IEnumerable
{
	private PortalSiteMapDataSource owner;

	private PortalHierarchyData parent;

	private IHierarchicalEnumerable inner;

	private List<PortalHierarchyData> trimmed;

	public PortalHierarchicalEnumerable(PortalSiteMapDataSource owner, PortalHierarchyData parent, IHierarchicalEnumerable inner)
	{
		this.owner = owner;
		this.parent = parent;
		this.inner = inner;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		if (trimmed == null)
		{
			if (inner == null)
			{
				inner = parent.PortalSiteMapNode.ChildNodes;
			}
			trimmed = new List<PortalHierarchyData>();
			if (inner == null)
			{
				inner = parent.PortalSiteMapNode.ChildNodes;
			}
			PortalHierarchyData portalHierarchyData = null;
			foreach (PortalSiteMapNode item in inner)
			{
				portalHierarchyData = new PortalHierarchyData(owner, parent, item);
				owner.TrimNode(portalHierarchyData);
				if (portalHierarchyData.ShowNode)
				{
					trimmed.Add(portalHierarchyData);
				}
				else
				{
					if (!((IHierarchyData)portalHierarchyData).HasChildren)
					{
						continue;
					}
					IEnumerator enumerator2 = ((IHierarchyData)portalHierarchyData).GetChildren().GetEnumerator();
					while (enumerator2.MoveNext())
					{
						portalHierarchyData = (PortalHierarchyData)enumerator2.Current;
						if (portalHierarchyData.ShowNode)
						{
							trimmed.Add(portalHierarchyData);
						}
					}
				}
			}
		}
		return trimmed.GetEnumerator();
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	IHierarchyData IHierarchicalEnumerable.GetHierarchyData(object enumeratedItem)
	{
		return (IHierarchyData)enumeratedItem;
	}
}
