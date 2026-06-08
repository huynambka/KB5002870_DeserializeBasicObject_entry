using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Linq.Provider;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Linq;

[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class EntityList<TEntity> : IOrderedQueryable<TEntity>, IQueryable<TEntity>, IEnumerable<TEntity>, IOrderedQueryable, IQueryable, IEnumerable, IBaseList
{
	private DataContext dc;

	private SPDataList list;

	private Expression expression;

	private SPItemMappingInfo itemMappingInfo;

	private Func<SPDataQuery, TEntity> entityFetcher;

	private Func<SPDataQuery, IEnumerable<TEntity>> entitiesFetcher;

	private Func<SPDataQuery, IEnumerable<TEntity>> backwardEntitiesFetcher;

	private Func<SPDataQuery, TEntity> EntityFetcher
	{
		get
		{
			if (entityFetcher == null)
			{
				ParameterExpression parameterExpression = Expression.Parameter(typeof(SPDataQuery), "query");
				Expression<Func<SPDataQuery, TEntity>> expression = Expression.Lambda<Func<SPDataQuery, TEntity>>(Expression.Call(OpUtil.E_FirstOrDefault.MakeGenericMethod(typeof(TEntity)), Expression.Call(OpUtil.E_Select.MakeGenericMethod(typeof(SPListItem), typeof(TEntity)), Expression.Call(OpUtil.SPQ_GetSPDataListItems, Expression.Constant(dc, typeof(DataContext)), Expression.Constant(list, typeof(SPDataList)), parameterExpression, Expression.Constant(new object[0], typeof(object[]))), Expression.Invoke(itemMappingInfo.Materializer, Expression.Constant(dc, typeof(DataContext)), Expression.Constant(list, typeof(SPDataList)), Expression.Constant(null, typeof(JoinPath))))), new ParameterExpression[1] { parameterExpression });
				entityFetcher = expression.Compile();
			}
			return entityFetcher;
		}
	}

	private Func<SPDataQuery, IEnumerable<TEntity>> EntitiesFetcher
	{
		get
		{
			if (entitiesFetcher == null)
			{
				ParameterExpression parameterExpression = Expression.Parameter(typeof(SPDataQuery), "query");
				Expression<Func<SPDataQuery, IEnumerable<TEntity>>> expression = Expression.Lambda<Func<SPDataQuery, IEnumerable<TEntity>>>(Expression.Call(OpUtil.E_Select.MakeGenericMethod(typeof(SPListItem), typeof(TEntity)), Expression.Call(OpUtil.SPQ_GetSPDataListItems, Expression.Constant(dc, typeof(DataContext)), Expression.Constant(list, typeof(SPDataList)), parameterExpression, Expression.Constant(new object[0], typeof(object[]))), Expression.Invoke(itemMappingInfo.Materializer, Expression.Constant(dc, typeof(DataContext)), Expression.Constant(list, typeof(SPDataList)), Expression.Constant(null, typeof(JoinPath)))), new ParameterExpression[1] { parameterExpression });
				entitiesFetcher = expression.Compile();
			}
			return entitiesFetcher;
		}
	}

	private Func<SPDataQuery, IEnumerable<TEntity>> BackwardEntitiesFetcher
	{
		get
		{
			if (backwardEntitiesFetcher == null)
			{
				ParameterExpression parameterExpression = Expression.Parameter(typeof(SPDataQuery), "query");
				Expression<Func<SPDataQuery, IEnumerable<TEntity>>> expression = Expression.Lambda<Func<SPDataQuery, IEnumerable<TEntity>>>(Expression.Call(OpUtil.E_Select.MakeGenericMethod(typeof(SPListItem), typeof(TEntity)), Expression.Call(OpUtil.SPQ_GetSPDataListItems, Expression.Constant(dc, typeof(DataContext)), Expression.Constant(list, typeof(SPDataList)), parameterExpression, Expression.Constant(new object[0], typeof(object[]))), Expression.Invoke(itemMappingInfo.Materializer, Expression.Constant(dc, typeof(DataContext)), Expression.Constant(list, typeof(SPDataList)), Expression.Constant(null, typeof(JoinPath)))), new ParameterExpression[1] { parameterExpression });
				backwardEntitiesFetcher = expression.Compile();
			}
			return backwardEntitiesFetcher;
		}
	}

	Expression IQueryable.Expression => expression;

	Type IQueryable.ElementType => typeof(TEntity);

	IQueryProvider IQueryable.Provider => SPLinqProvider.Singleton;

	SPItemMappingInfo IBaseList.ItemMappingInfo => itemMappingInfo;

	SPDataList IBaseList.DataList => list;

	internal EntityList(DataContext dc, SPDataList list, SPItemMappingInfo itemMappingInfo)
		: this(dc, list, (SPDataFolderScope)null, itemMappingInfo)
	{
	}

	private EntityList(DataContext dc, SPDataList list, SPDataFolderScope scope, SPItemMappingInfo itemMappingInfo)
	{
		this.dc = dc;
		this.list = list;
		this.itemMappingInfo = itemMappingInfo;
		SPDataQuery query = new SPDataQuery
		{
			Where = this.itemMappingInfo.GetContentTypeIdPredicate(),
			Scope = scope,
			FetchAllFields = (this.itemMappingInfo.CustomMappedColumns != null && this.itemMappingInfo.CustomMappedColumns.Any((string c) => "*" == c))
		};
		LambdaExpression selector = Util.Invoke(this.itemMappingInfo.Materializer, Expression.Constant(this.dc, typeof(DataContext)), Expression.Constant(this.list, typeof(SPDataList)), Expression.Constant(null, typeof(JoinPath))) as LambdaExpression;
		expression = Expression.Call(OpUtil.Q_AsQueryable.MakeGenericMethod(typeof(TEntity)), SPQueryable.MakeSelectWithInfo(typeof(SPListItem), typeof(TEntity), SPQueryable.MakeGetSPDataListItems(this.dc, this.list, query, Enumerable.Empty<Expression>()), selector, new SelectMappingInfo(selector)));
	}

	internal TEntity FetchEntity(EntityId eid)
	{
		if (eid == null || !eid.HasValue())
		{
			return default(TEntity);
		}
		if (dc.EntityTracker.TryGetRef(eid, out var eref))
		{
			return (TEntity)eref.Entity;
		}
		SPDataQuery arg = Util.BuildFetchEntitiesQuery(itemMappingInfo.IdPropertyMap.ToFieldRef(null), eid.GetElementAsEnumerable());
		return EntityFetcher(arg);
	}

	internal IEnumerable<TEntity> FetchEntities(IEnumerable<EntityId> eids)
	{
		if (eids == null || eids.Count() == 0)
		{
			return Enumerable.Empty<TEntity>();
		}
		IDictionary<EntityId, TEntity> dictionary = new Dictionary<EntityId, TEntity>();
		IList<EntityId> list = new List<EntityId>();
		foreach (EntityId eid in eids)
		{
			if (dc.EntityTracker.TryGetRef(eid, out var eref))
			{
				dictionary.Add(eid, (TEntity)eref.Entity);
				continue;
			}
			if (eid.HasValue())
			{
				dictionary.Add(eid, default(TEntity));
				list.Add(eid);
				continue;
			}
			ULS.SendTraceTag(6875160u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "InvalidOperation occured");
			throw new InvalidOperationException();
		}
		foreach (IEnumerable<EntityId> item in list.Batcher(100))
		{
			SPDataQuery arg = Util.BuildFetchEntitiesQuery(itemMappingInfo.IdPropertyMap.ToFieldRef(null), item);
			IEnumerable<TEntity> enumerable = EntitiesFetcher(arg);
			foreach (TEntity item2 in enumerable)
			{
				dictionary[itemMappingInfo.GetId((object)item2, this.list.Name)] = item2;
			}
		}
		return dictionary.Values.Where((TEntity e) => null != (object)e);
	}

	internal IEnumerable<TEntity> FetchBackwardAssociatedEntities(string internalName, EntityId eid)
	{
		if (eid == null || !eid.HasValue())
		{
			return new TEntity[0];
		}
		FieldRef field = new FieldRef(null, internalName, SPDataFieldType.Lookup, isLookupId: true);
		SPDataQuery arg = Util.BuildFetchEntitiesQuery(field, eid.GetElementAsEnumerable());
		return BackwardEntitiesFetcher(arg);
	}

	public IEnumerator<TEntity> GetEnumerator()
	{
		return SPLinqProvider.Execute<IEnumerable<TEntity>>(expression).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public IQueryable<TEntity> ScopeToFolder(string folderUrl, bool recursive)
	{
		if (folderUrl == null)
		{
			throw new ArgumentException("folderUrl");
		}
		return new EntityList<TEntity>(dc, list, new SPDataFolderScope
		{
			FolderUrl = folderUrl,
			Recursive = recursive,
			FromScopeToFolder = true
		}, itemMappingInfo);
	}

	public void InsertAllOnSubmit(IEnumerable<TEntity> entities)
	{
		if (entities == null)
		{
			throw new ArgumentNullException("entities");
		}
		if (!dc.ObjectTrackingEnabled)
		{
			ULS.SendTraceTag(6875161u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ObjectTrackingEnabled needs to be set to true");
			throw new InvalidOperationException(Resources.GetString("ObjectTrackingEnabledNeedsToBeSet"));
		}
		foreach (TEntity entity in entities)
		{
			dc.EntityTracker.Add(entity, list);
		}
	}

	public void InsertOnSubmit(TEntity entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (!dc.ObjectTrackingEnabled)
		{
			ULS.SendTraceTag(6875162u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ObjectTrackingEnabled needs to be set to true");
			throw new InvalidOperationException(Resources.GetString("ObjectTrackingEnabledNeedsToBeSet"));
		}
		dc.EntityTracker.Add(entity, list);
	}

	internal void InsertAttachmentOnSubmit(int id, string fileName, DataFile dataFile)
	{
		if (string.IsNullOrEmpty(fileName))
		{
			throw new ArgumentNullException("fileName");
		}
		if (dataFile == null)
		{
			throw new ArgumentNullException("dataFile");
		}
		if (!dc.ObjectTrackingEnabled)
		{
			ULS.SendTraceTag(6875163u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ObjectTrackingEnabled needs to be set to true");
			throw new InvalidOperationException(Resources.GetString("ObjectTrackingEnabledNeedsToBeSet"));
		}
		dc.EntityTracker.AddAttachment(id, fileName, dataFile, list);
	}

	public void Attach(TEntity entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (!dc.ObjectTrackingEnabled)
		{
			ULS.SendTraceTag(6875164u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ObjectTrackingEnabled needs to be set to true");
			throw new InvalidOperationException(Resources.GetString("ObjectTrackingEnabledNeedsToBeSet"));
		}
		dc.EntityTracker.Attach(entity, list);
	}

	internal void UpdateAttachmentOnSubmit(int id, string fileName, DataFile dataFile)
	{
		if (string.IsNullOrEmpty(fileName))
		{
			throw new ArgumentNullException("fileName");
		}
		if (dataFile == null)
		{
			throw new ArgumentNullException("dataFile");
		}
		if (!dc.ObjectTrackingEnabled)
		{
			ULS.SendTraceTag(6875165u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ObjectTrackingEnabled needs to be set to true");
			throw new InvalidOperationException(Resources.GetString("ObjectTrackingEnabledNeedsToBeSet"));
		}
		dc.EntityTracker.UpdateAttachment(id, fileName, dataFile, list);
	}

	public void RecycleAllOnSubmit(IEnumerable<TEntity> entities)
	{
		if (entities == null)
		{
			throw new ArgumentNullException("entities");
		}
		if (!dc.ObjectTrackingEnabled)
		{
			ULS.SendTraceTag(6875166u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ObjectTrackingEnabled needs to be set to true");
			throw new InvalidOperationException(Resources.GetString("ObjectTrackingEnabledNeedsToBeSet"));
		}
		foreach (TEntity entity in entities)
		{
			dc.EntityTracker.Delete(entity, EntityState.ToBeRecycled);
		}
	}

	public void RecycleOnSubmit(TEntity entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (!dc.ObjectTrackingEnabled)
		{
			ULS.SendTraceTag(6875167u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ObjectTrackingEnabled needs to be set to true");
			throw new InvalidOperationException(Resources.GetString("ObjectTrackingEnabledNeedsToBeSet"));
		}
		dc.EntityTracker.Delete(entity, EntityState.ToBeRecycled);
	}

	public void DeleteAllOnSubmit(IEnumerable<TEntity> entities)
	{
		if (entities == null)
		{
			throw new ArgumentNullException("entities");
		}
		if (!dc.ObjectTrackingEnabled)
		{
			ULS.SendTraceTag(6875168u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ObjectTrackingEnabled needs to be set to true");
			throw new InvalidOperationException(Resources.GetString("ObjectTrackingEnabledNeedsToBeSet"));
		}
		foreach (TEntity entity in entities)
		{
			dc.EntityTracker.Delete(entity, EntityState.ToBeDeleted);
		}
	}

	internal void DeleteAttachmentOnSubmit(int id, string fileName)
	{
		if (string.IsNullOrEmpty(fileName))
		{
			throw new ArgumentNullException("fileName");
		}
		if (!dc.ObjectTrackingEnabled)
		{
			ULS.SendTraceTag(6875169u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ObjectTrackingEnabled needs to be set to true");
			throw new InvalidOperationException(Resources.GetString("ObjectTrackingEnabledNeedsToBeSet"));
		}
		dc.EntityTracker.DeleteAttachment(id, fileName, list);
	}

	public void DeleteOnSubmit(TEntity entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (!dc.ObjectTrackingEnabled)
		{
			ULS.SendTraceTag(6875170u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ObjectTrackingEnabled needs to be set to true");
			throw new InvalidOperationException(Resources.GetString("ObjectTrackingEnabledNeedsToBeSet"));
		}
		dc.EntityTracker.Delete(entity, EntityState.ToBeDeleted);
	}
}
