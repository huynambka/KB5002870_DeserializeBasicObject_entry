using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy.WebServices;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TermStoreGenericParent
{
	private string parentId;

	private string parentName;

	private List<TermStoreGenericObject> children;

	public string PId
	{
		get
		{
			return parentId;
		}
		set
		{
			parentId = value;
		}
	}

	public string PN
	{
		get
		{
			return parentName;
		}
		set
		{
			parentName = value;
		}
	}

	public List<TermStoreGenericObject> Ch
	{
		get
		{
			if (children == null)
			{
				children = new List<TermStoreGenericObject>();
			}
			return children;
		}
	}

	public void AddChildCollection(List<TermStoreGenericObject> childCollection)
	{
		children = childCollection;
	}
}
