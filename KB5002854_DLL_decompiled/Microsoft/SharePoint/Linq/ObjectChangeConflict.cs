using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Linq;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ObjectChangeConflict
{
	internal EntityRef EntityRef { get; private set; }

	internal SPListItem RefreshedListItem { get; private set; }

	public object Object => EntityRef.Entity;

	public bool IsDeleted { get; internal set; }

	public bool IsResolved { get; private set; }

	public ReadOnlyCollection<MemberChangeConflict> MemberConflicts { get; private set; }

	internal ObjectChangeConflict(EntityRef entityRef)
	{
		EntityRef = entityRef;
	}

	public void Resolve()
	{
		Resolve(RefreshMode.KeepChanges);
	}

	public void Resolve(RefreshMode refreshMode)
	{
		Resolve(refreshMode, autoResolveDeletes: true);
	}

	public void Resolve(RefreshMode refreshMode, bool autoResolveDeletes)
	{
		if (IsResolved)
		{
			return;
		}
		if (IsDeleted)
		{
			if (!autoResolveDeletes)
			{
				ULS.SendTraceTag(6875331u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot refresh deleted enity");
				throw new InvalidOperationException(Resources.GetString("CannotRefreshDeletedEntity"));
			}
			EntityRef.Item = RefreshedListItem;
			IsResolved = true;
			return;
		}
		if (MemberConflicts == null)
		{
			if (EntityRef.Entity is ICustomMapping customMapping)
			{
				customMapping.Resolve(refreshMode, EntityRef.Item, RefreshedListItem);
			}
			EntityRef.Item = RefreshedListItem;
			EntityRef.RefreshEntityWithListItem();
			IsResolved = true;
			return;
		}
		foreach (MemberChangeConflict memberConflict in MemberConflicts)
		{
			memberConflict.Resolve(refreshMode);
		}
	}

	internal void Update(RefreshMode refreshMode)
	{
		if (!IsResolved && MemberConflicts.All((MemberChangeConflict mcc) => mcc.IsResolved))
		{
			if (EntityRef.Entity is ICustomMapping customMapping)
			{
				customMapping.Resolve(refreshMode, EntityRef.Item, RefreshedListItem);
			}
			EntityRef.Item = RefreshedListItem;
			EntityRef.RefreshEntityWithListItem();
			IsResolved = true;
		}
	}

	internal void InitializeMemberChangeConflicts(SPListItem refreshedListItem)
	{
		RefreshedListItem = refreshedListItem;
		IList<MemberChangeConflict> list = null;
		IDictionary<string, object> originalValues = ((ITrackOriginalValues)EntityRef.Entity).OriginalValues;
		foreach (PropertyMap item in EntityRef.ItemMappingInfo.Properties.Where((PropertyMap pm) => AssociationType.Backward != pm.AssociationType && !pm.ReadOnly))
		{
			object fromEntity = item.GetFromEntity(EntityRef.Entity);
			object fromListItem = item.GetFromListItem(EntityRef.DataContext, RefreshedListItem, null, null);
			if (Util.AreValuesDifferent(fromEntity, fromListItem))
			{
				if (list == null)
				{
					list = new List<MemberChangeConflict>();
				}
				object value = null;
				bool isModified = originalValues?.TryGetValue(item.MemberName, out value) ?? false;
				list.Add(new MemberChangeConflict(item, this, fromEntity, value, fromListItem, isModified));
			}
		}
		if (list != null)
		{
			MemberConflicts = new ReadOnlyCollection<MemberChangeConflict>(list);
		}
	}
}
