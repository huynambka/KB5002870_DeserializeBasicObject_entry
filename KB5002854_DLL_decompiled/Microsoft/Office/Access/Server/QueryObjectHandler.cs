using System;
using System.Xml;
using Microsoft.Office.Access.Server.Query;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server;

internal class QueryObjectHandler : SystemTableHandler
{
	private QueryManager m_queryManager;

	public QueryObjectHandler(SPWeb web)
		: base(web, null)
	{
		m_queryManager = new QueryManager(web, null);
	}

	public override UniqueList<Dependency> GetSupportingObjects(MSysAsoItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (item.IsSystemObject)
		{
			return null;
		}
		if (QueryUtilities.ValidObjectName(item.ServerObject))
		{
			UniqueList<Dependency> uniqueList = new UniqueList<Dependency>();
			uniqueList.Add(new Dependency(item.ServerObject, AccessServerObjectType.Query));
			return uniqueList;
		}
		using XmlReader xmlReader = Axl.CreateAxlReader(item.ServerObject, validate: true);
		return QueryManager.GenerateQueryAxlDependencies(xmlReader);
	}

	public override void ItemAdding(MSysAsoItem item)
	{
	}

	public override void ItemUpdating(MSysAsoItem oldItem, MSysAsoItem newItem)
	{
	}

	public override void ItemDeleting(MSysAsoItem item)
	{
	}

	public override void CompileItem(MSysAsoItem item)
	{
		if (!string.IsNullOrEmpty(item.ServerObject))
		{
			m_queryManager.CompileItem(item, updateStorage: false);
		}
	}
}
