using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(ISPListCollection))]
internal class SPListCollectionWrapper : SPWrapperBase<SPListCollection>, ISPListCollection
{
	private readonly ISelma selma;

	private readonly Dictionary<string, ISPList> listTitleCache = new Dictionary<string, ISPList>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<Guid, ISPList> listIdCache = new Dictionary<Guid, ISPList>();

	public ISPWeb Web
	{
		get
		{
			return GetWrapper<ISPWeb, SPWeb>(null, null, "Web");
		}
		set
		{
			SetWrapper<ISPWeb, SPWeb>(value, null, null, "Web");
		}
	}

	public SPListCollectionWrapper(SPListCollection underlying, ISelma selma)
		: base(underlying, selma)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		this.selma = selma;
	}

	public IEnumerable<ISPList> GetAllLists(bool includeSystemLists)
	{
		return from l in ((IEnumerable)base.Underlying).Cast<SPList>().Where(delegate(SPList l)
			{
				try
				{
					_ = l.Properties["vti_modifiedby"];
					return true;
				}
				catch (UnauthorizedAccessException)
				{
					return false;
				}
			}).Select(delegate(SPList l)
			{
				ISPList iSPList = selma.Get<ISPList>((object)new
				{
					underlying = l
				});
				InitList(iSPList);
				return iSPList;
			})
			where includeSystemLists || !l.IsSystemList
			select l;
	}

	public ISPList GetList(Guid listId, bool fetchMetadata)
	{
		if (!listIdCache.TryGetValue(listId, out var value))
		{
			value = selma.Get<ISPList>((object)new
			{
				underlying = Selma.F<SPList>((Func<SPList>)(() => base.Underlying.GetList(listId, fetchMetadata)))
			});
			InitList(value);
		}
		return value;
	}

	public ISPList GetListByName(string name, bool shouldThrowIfNotFound)
	{
		if (!listTitleCache.TryGetValue(name, out var value))
		{
			value = selma.Get<ISPList>((object)new
			{
				underlying = Selma.F<SPList>((Func<SPList>)(() => base.Underlying.GetListByName(name, shouldThrowIfNotFound)))
			});
			InitList(value);
		}
		return value;
	}

	private void InitList(ISPList list)
	{
		list.Web = Web;
		listIdCache[list.Id] = list;
		listTitleCache[list.Title] = list;
	}
}
