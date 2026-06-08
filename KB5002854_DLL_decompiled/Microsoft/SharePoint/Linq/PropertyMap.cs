using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Linq.Provider;

namespace Microsoft.SharePoint.Linq;

internal abstract class PropertyMap
{
	private Type transferType;

	private bool isLookupId;

	private bool isLookupValue;

	private bool isCalculated;

	private string internalName;

	private string lookupListName;

	private AssociationType associationType;

	private SPDataFieldType fieldType;

	private PropertyMapType propertyMapType;

	private Func<object, object> projectedValueConverter;

	private Func<object, object> nonProjectedValueConverter;

	private Func<DataContext, SPListItem, object, JoinPath, object> untypedListItemGetter;

	private Action<DataContext, SPListItem, object> untypedListItemSetter;

	private static readonly MethodInfo M_MakeMaterializeChoice = OpUtil.GetMethodOperator(() => MakeMaterializeChoice<object>(null));

	private static readonly MethodInfo M_MakeMaterializeLookupList = OpUtil.GetMethodOperator(() => MakeMaterializeLookupList<object>(null));

	private static readonly MethodInfo M_MakeMaterializeEntityRef = OpUtil.GetMethodOperator(() => MakeMaterializeEntityRef<object>(null));

	private static readonly MethodInfo M_MakeMaterializeForwardEntitySet = OpUtil.GetMethodOperator(() => MakeMaterializeForwardEntitySet<object>(null));

	private static readonly MethodInfo M_MakeMaterializeBackwardEntitySet = OpUtil.GetMethodOperator(() => MakeMaterializeBackwardEntitySet<object>(null));

	public abstract MemberInfo Member { get; }

	public abstract MemberInfo StorageMember { get; }

	public abstract Type MemberType { get; }

	public abstract Type StorageMemberType { get; }

	public abstract string MemberName { get; }

	public abstract bool ReadOnly { get; }

	public abstract SPDataField Field { get; }

	public abstract string ResourceSetName { get; }

	internal abstract Type EnumType { get; }

	internal abstract string ForwardLookupColumnName { get; }

	internal abstract Dictionary<string, string> FieldToEnum { get; }

	internal abstract Dictionary<string, string> EnumToField { get; }

	internal abstract SPItemMappingInfo ItemMappingInfo { get; }

	public Type TransferType => transferType;

	public SPDataFieldType FieldType => fieldType;

	public PropertyMapType PropertyMapType => propertyMapType;

	public AssociationType AssociationType => associationType;

	public string InternalName => internalName;

	public string LookupListName => lookupListName;

	public bool IsLookupId => isLookupId;

	public bool IsLookupValue => isLookupValue;

	internal PropertyMap(Type transferType, bool isLookupId, bool isLookupValue, bool isCalculated, string internalName, string lookupListName, AssociationType associationType, SPDataFieldType fieldType, PropertyMapType propertyMapType)
	{
		this.isLookupId = isLookupId;
		this.isLookupValue = isLookupValue;
		this.isCalculated = isCalculated;
		this.transferType = transferType;
		this.internalName = internalName;
		this.associationType = associationType;
		this.fieldType = fieldType;
		this.propertyMapType = propertyMapType;
		this.lookupListName = lookupListName;
		nonProjectedValueConverter = GetValueConverter(isProjectedField: false);
	}

	public abstract void SetToEntity(object entity, object value);

	public abstract object GetFromEntity(object entity);

	public FieldRef ToFieldRef(JoinPath joinPath)
	{
		return new FieldRef(joinPath, internalName, fieldType, isLookupId || PropertyMapType.Association == propertyMapType);
	}

	public object GetFromListItem(DataContext dc, SPListItem item, object entity, JoinPath joinPath)
	{
		if (untypedListItemGetter == null)
		{
			untypedListItemGetter = GetUntypedListItemGetter();
		}
		return untypedListItemGetter(dc, item, entity, joinPath);
	}

	private Func<DataContext, SPListItem, object, JoinPath, object> GetUntypedListItemGetter()
	{
		if (PropertyMapType.Association == propertyMapType)
		{
			Type type = StorageMemberType.GetGenericArguments()[0];
			if (AssociationType.Single == associationType)
			{
				return (Func<DataContext, SPListItem, object, JoinPath, object>)M_MakeMaterializeEntityRef.MakeGenericMethod(type).Invoke(null, new object[1] { this });
			}
			if (AssociationType.Multi == associationType)
			{
				return (Func<DataContext, SPListItem, object, JoinPath, object>)M_MakeMaterializeForwardEntitySet.MakeGenericMethod(type).Invoke(null, new object[1] { this });
			}
			if (AssociationType.Backward == associationType)
			{
				return (Func<DataContext, SPListItem, object, JoinPath, object>)M_MakeMaterializeBackwardEntitySet.MakeGenericMethod(type).Invoke(null, new object[1] { this });
			}
			ULS.SendTraceTag(6875332u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid AssociationType enum value '{0}'", new object[1] { associationType });
			throw new NotImplementedException(Resources.GetString("InvalidAssociationType", associationType));
		}
		if (PropertyMapType.LookupList == propertyMapType)
		{
			Type type2 = StorageMemberType.GetGenericArguments()[0];
			return (Func<DataContext, SPListItem, object, JoinPath, object>)M_MakeMaterializeLookupList.MakeGenericMethod(type2).Invoke(null, new object[1] { this });
		}
		if (PropertyMapType.Enum == propertyMapType)
		{
			return (Func<DataContext, SPListItem, object, JoinPath, object>)M_MakeMaterializeChoice.MakeGenericMethod(StorageMemberType).Invoke(null, new object[1] { this });
		}
		if (PropertyMapType.DataServiceChoice == propertyMapType)
		{
			return (DataContext dc, SPListItem item, object entity, JoinPath joinPath) => MaterializeDataServiceChoice(this, item, GetSPFieldValue(this, item, joinPath));
		}
		if (PropertyMapType.DataFile == propertyMapType)
		{
			return (DataContext dc, SPListItem item, object entity, JoinPath joinPath) => MaterializeDataFile(item);
		}
		if (PropertyMapType.Attachments == propertyMapType)
		{
			return (DataContext dc, SPListItem item, object entity, JoinPath joinPath) => MaterializeAttachments(this, item);
		}
		return (DataContext dc, SPListItem item, object entity, JoinPath joinPath) => GetSPFieldValue(this, item, joinPath);
	}

	public void SetToListItem(DataContext dc, SPListItem item, object value)
	{
		if (untypedListItemSetter == null)
		{
			untypedListItemSetter = GetUntypedListItemSetter();
		}
		untypedListItemSetter(dc, item, value);
	}

	private Action<DataContext, SPListItem, object> GetUntypedListItemSetter()
	{
		if (PropertyMapType.Association == propertyMapType)
		{
			if (AssociationType.Single == associationType)
			{
				return delegate(DataContext dc, SPListItem item, object value)
				{
					SetSingleValuedLookup(this, dc, item, value);
				};
			}
			if (AssociationType.Multi == associationType)
			{
				return delegate(DataContext dc, SPListItem item, object value)
				{
					SetMultiValuedLookup(this, dc, item, value);
				};
			}
			ULS.SendTraceTag(6875333u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid Operation '{0}'", new object[1] { propertyMapType });
			throw new InvalidOperationException();
		}
		if (PropertyMapType.LookupList == propertyMapType)
		{
			return delegate(DataContext dc, SPListItem item, object value)
			{
				SetLookupListValue(this, item, value);
			};
		}
		if (PropertyMapType.Enum == propertyMapType)
		{
			return delegate(DataContext dc, SPListItem item, object value)
			{
				SetChoiceValue(this, item, value);
			};
		}
		if (PropertyMapType.DataServiceChoice == propertyMapType)
		{
			return delegate(DataContext dc, SPListItem item, object value)
			{
				SetDataServiceChoiceValue(this, item, value);
			};
		}
		if (PropertyMapType.DataFile == propertyMapType)
		{
			return delegate(DataContext dc, SPListItem item, object value)
			{
				SetDataFileValue(this, item, value);
			};
		}
		if (PropertyMapType.Attachments == propertyMapType)
		{
			ULS.SendTraceTag(6875334u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "InvalidOperation, properyMapType 'PropertyMapType.Attachments'");
			throw new InvalidOperationException();
		}
		return delegate(DataContext dc, SPListItem item, object value)
		{
			SetSPFieldValue(this, item, value);
		};
	}

	private static object MaterializeChoice<TChoice>(PropertyMap pm, object value)
	{
		if (SPDataFieldType.MultiChoice == pm.fieldType)
		{
			if (!(value is IEnumerable<string> enumerable) || enumerable.Count() == 0)
			{
				return default(TChoice);
			}
			string text = null;
			foreach (string item in enumerable)
			{
				if (pm.FieldToEnum.TryGetValue(item, out var value2))
				{
					text = text + ((text == null) ? "" : ", ") + value2;
					continue;
				}
				if (pm.EnumToField.ContainsKey("Invalid"))
				{
					text = text + ((text == null) ? "" : ", ") + "Invalid";
					continue;
				}
				ULS.SendTraceTag(6875335u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot map '{0}' to an enum", new object[1] { value2 });
				throw new InvalidOperationException(Resources.GetString("CannotMapFieldToEnum", value2));
			}
			return Enum.Parse(pm.EnumType, text);
		}
		if (SPDataFieldType.Choice == pm.fieldType)
		{
			if (!(value is string key))
			{
				return default(TChoice);
			}
			if (pm.FieldToEnum.TryGetValue(key, out var value3))
			{
				return Enum.Parse(pm.EnumType, value3);
			}
			if (pm.EnumToField.ContainsKey("Invalid"))
			{
				return Enum.Parse(pm.EnumType, "Invalid");
			}
			ULS.SendTraceTag(6875336u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot map '{0}' to an enum", new object[1] { value3 });
			throw new InvalidOperationException(Resources.GetString("CannotMapFieldToEnum", value3));
		}
		ULS.SendTraceTag(6875337u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Field is not a choice field, fieldType '{0}'", new object[1] { pm.fieldType });
		throw new InvalidOperationException(Resources.GetString("NotAChoiceField"));
	}

	private static Func<DataContext, SPListItem, object, JoinPath, object> MakeMaterializeChoice<TChoice>(PropertyMap pm)
	{
		return (DataContext dc, SPListItem item, object entity, JoinPath joinPath) => MaterializeChoice<TChoice>(pm, GetSPFieldValue(pm, item, joinPath));
	}

	private static object MaterializeLookupList<TLookupList>(PropertyMap pm, object entity, object values)
	{
		LookupList<TLookupList> lookupList = ((entity == null) ? null : ((LookupList<TLookupList>)pm.GetFromEntity(entity)));
		LookupList<TLookupList> lookupList2 = ((lookupList == null) ? new LookupList<TLookupList>() : lookupList);
		lookupList2.Assign((IEnumerable<TLookupList>)values, fireEvents: false);
		return lookupList2;
	}

	private static Func<DataContext, SPListItem, object, JoinPath, object> MakeMaterializeLookupList<TLookupList>(PropertyMap pm)
	{
		return (DataContext dc, SPListItem item, object entity, JoinPath joinPath) => MaterializeLookupList<TLookupList>(pm, entity, GetSPFieldValue(pm, item, joinPath));
	}

	private static object MaterializeEntityRef<TReferencedEntity>(PropertyMap pm, DataContext dc, SPListItem item, object entity, JoinPath joinPath) where TReferencedEntity : class
	{
		EntityRef<TReferencedEntity> entityRef = ((entity == null) ? null : ((EntityRef<TReferencedEntity>)pm.GetFromEntity(entity)));
		EntityRef<TReferencedEntity> entityRef2 = ((entityRef == null) ? new EntityRef<TReferencedEntity>() : entityRef);
		if (dc.DeferredLoadingEnabled && !entityRef2.Loaded)
		{
			entityRef2.Func = () => dc.GetList<TReferencedEntity>(pm.lookupListName).FetchEntity(GetLookupId(pm, item, joinPath));
		}
		return entityRef2;
	}

	private static EntityId GetLookupId(PropertyMap pm, SPListItem item, JoinPath joinPath)
	{
		object sPFieldValue = GetSPFieldValue(pm, item, joinPath);
		if (sPFieldValue != null)
		{
			return new EntityId(sPFieldValue, pm.lookupListName);
		}
		return null;
	}

	private static Func<DataContext, SPListItem, object, JoinPath, object> MakeMaterializeEntityRef<TReferencedEntity>(PropertyMap pm) where TReferencedEntity : class
	{
		return (DataContext dc, SPListItem item, object entity, JoinPath joinPath) => MaterializeEntityRef<TReferencedEntity>(pm, dc, item, entity, joinPath);
	}

	private static object MaterializeForwardEntitySet<TReferencedEntity>(PropertyMap pm, DataContext dc, SPListItem item, object entity, JoinPath joinPath) where TReferencedEntity : class
	{
		EntitySet<TReferencedEntity> entitySet = ((entity == null) ? null : ((EntitySet<TReferencedEntity>)pm.GetFromEntity(entity)));
		EntitySet<TReferencedEntity> entitySet2 = ((entitySet == null) ? new EntitySet<TReferencedEntity>() : entitySet);
		if (dc.DeferredLoadingEnabled && !entitySet2.Loaded)
		{
			entitySet2.Func = () => dc.GetList<TReferencedEntity>(pm.lookupListName).FetchEntities(GetForwardLookupIds(pm, item, joinPath));
		}
		return entitySet2;
	}

	private static IEnumerable<EntityId> GetForwardLookupIds(PropertyMap pm, SPListItem item, JoinPath joinPath)
	{
		object sPFieldValue = GetSPFieldValue(pm, item, joinPath);
		if (sPFieldValue != null)
		{
			return from object id in (IEnumerable)sPFieldValue
				select new EntityId(id, pm.lookupListName);
		}
		return null;
	}

	private static Func<DataContext, SPListItem, object, JoinPath, object> MakeMaterializeForwardEntitySet<TReferencedEntity>(PropertyMap pm) where TReferencedEntity : class
	{
		return (DataContext dc, SPListItem item, object entity, JoinPath joinPath) => MaterializeForwardEntitySet<TReferencedEntity>(pm, dc, item, entity, joinPath);
	}

	private static object MaterializeBackwardEntitySet<TReferencedEntity>(PropertyMap pm, DataContext dc, SPListItem item, object entity, JoinPath joinPath) where TReferencedEntity : class
	{
		EntitySet<TReferencedEntity> entitySet = ((entity == null) ? null : ((EntitySet<TReferencedEntity>)pm.GetFromEntity(entity)));
		EntitySet<TReferencedEntity> entitySet2 = ((entitySet == null) ? new EntitySet<TReferencedEntity>() : entitySet);
		if (dc.DeferredLoadingEnabled)
		{
			entitySet2.Func = () => dc.GetList<TReferencedEntity>(pm.lookupListName).FetchBackwardAssociatedEntities(pm.ForwardLookupColumnName, GetBackwardLookupId(pm, item, joinPath));
		}
		return entitySet2;
	}

	private static EntityId GetBackwardLookupId(PropertyMap pm, SPListItem item, JoinPath joinPath)
	{
		object sPFieldValue = GetSPFieldValue(pm.ItemMappingInfo.IdPropertyMap, item, joinPath);
		if (sPFieldValue != null)
		{
			return new EntityId(sPFieldValue, null);
		}
		return null;
	}

	private static Func<DataContext, SPListItem, object, JoinPath, object> MakeMaterializeBackwardEntitySet<TReferencedEntity>(PropertyMap pm) where TReferencedEntity : class
	{
		return (DataContext dc, SPListItem item, object entity, JoinPath joinPath) => MaterializeBackwardEntitySet<TReferencedEntity>(pm, dc, item, entity, joinPath);
	}

	private static object MaterializeDataServiceChoice(PropertyMap pm, SPListItem item, object value)
	{
		if (SPDataFieldType.MultiChoice == pm.fieldType)
		{
			EntitySet<DataServiceEntity> entitySet = new EntitySet<DataServiceEntity>();
			entitySet.Func = () => MaterializeDataServiceChoiceValues(pm, item, value);
			return entitySet;
		}
		if (SPDataFieldType.Choice == pm.fieldType)
		{
			EntityRef<DataServiceEntity> entityRef = new EntityRef<DataServiceEntity>();
			entityRef.Func = () => MaterializeDataServiceChoiceValue(pm, item, value);
			return entityRef;
		}
		ULS.SendTraceTag(6875338u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Field is not a choice field, field type '{0}'", new object[1] { pm.fieldType });
		throw new InvalidOperationException(Resources.GetString("NotAChoiceField"));
	}

	private static DataServiceEntity MaterializeDataServiceChoiceValue(PropertyMap pm, SPListItem item, object value)
	{
		if (!(value is string value2))
		{
			return null;
		}
		DataServiceEntity dataServiceEntity = new DataServiceEntity();
		dataServiceEntity.Properties["Value"] = value2;
		dataServiceEntity.Token = item.ParentList.Title + pm.Field.Id.ToString();
		return dataServiceEntity;
	}

	private static IEnumerable<DataServiceEntity> MaterializeDataServiceChoiceValues(PropertyMap pm, SPListItem item, object values)
	{
		if (!(values is IEnumerable<string> enumerable) || enumerable.Count() == 0)
		{
			return Enumerable.Empty<DataServiceEntity>();
		}
		IList<DataServiceEntity> list = new List<DataServiceEntity>();
		foreach (string item2 in enumerable)
		{
			DataServiceEntity dataServiceEntity = new DataServiceEntity();
			dataServiceEntity.Properties["Value"] = item2;
			dataServiceEntity.Token = item.ParentList.Title + pm.Field.Id.ToString();
			list.Add(dataServiceEntity);
		}
		return list;
	}

	private static object MaterializeDataFile(SPListItem item)
	{
		DataFile dataFile = new DataFile();
		if (item.File != null)
		{
			dataFile.File = item.File;
			dataFile.SetName(item.File.Name, fireEvents: false);
		}
		else
		{
			dataFile.SetName(item.Name, fireEvents: false);
		}
		return dataFile;
	}

	private static object MaterializeAttachments(PropertyMap pm, SPListItem item)
	{
		EntitySet<DataServiceEntity> entitySet = new EntitySet<DataServiceEntity>();
		entitySet.Func = () => MaterializeAttachmentsValues(pm, item);
		return entitySet;
	}

	private static IEnumerable<DataServiceEntity> MaterializeAttachmentsValues(PropertyMap pm, SPListItem item)
	{
		IList<DataServiceEntity> list = new List<DataServiceEntity>();
		foreach (string attachment in item.Attachments)
		{
			string text2 = item.Attachments.UrlPrefix + attachment;
			DataFile dataFile = new DataFile();
			dataFile.File = item.ParentList.ParentWeb.GetFile(text2);
			dataFile.SetName(attachment, fireEvents: false);
			DataServiceEntity dataServiceEntity = new DataServiceEntity();
			dataServiceEntity.Properties["EntitySet"] = pm.ResourceSetName;
			dataServiceEntity.Properties["ItemId"] = ((SPItem)item).ID;
			dataServiceEntity.Properties["Name"] = dataFile;
			dataServiceEntity.Token = "65D086F8-7D5C-404A-A6CF-12D869A59AF1";
			list.Add(dataServiceEntity);
		}
		return list;
	}

	private static object GetSPFieldValue(PropertyMap pm, SPListItem item, JoinPath joinPath)
	{
		object obj;
		try
		{
			if (!JoinPath.IsValidJoinPath(joinPath))
			{
				obj = ((SPItem)item)[pm.internalName];
				if (pm.nonProjectedValueConverter != null && obj != null)
				{
					obj = pm.nonProjectedValueConverter(obj);
				}
			}
			else
			{
				if (pm.projectedValueConverter == null)
				{
					pm.projectedValueConverter = pm.GetValueConverter(isProjectedField: true);
				}
				obj = ((SPItem)item)[pm.ToFieldRef(joinPath).FullyQualifiedName];
				if (obj != null)
				{
					obj = pm.projectedValueConverter(obj);
				}
			}
		}
		catch (ArgumentException ex)
		{
			if (!((SPItem)item).Fields.ContainsField(pm.internalName))
			{
				return null;
			}
			Util.LogException(TaggingUtilities.ReserveTag(6875339u), ex);
			throw;
		}
		return obj;
	}

	private static void SetSPFieldValue(PropertyMap pm, SPListItem item, object value)
	{
		if (PropertyMapType.Association == pm.propertyMapType)
		{
			if (AssociationType.Single == pm.associationType)
			{
				((SPItem)item)[pm.internalName] = value;
				return;
			}
			if (AssociationType.Multi != pm.associationType)
			{
				ULS.SendTraceTag(6875340u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid operation, associationType '{0}'", new object[1] { pm.AssociationType });
				throw new InvalidOperationException();
			}
			string text = string.Empty;
			foreach (object item2 in (IEnumerable<object>)value)
			{
				text = string.Concat(text, item2, ";#;#");
			}
			((SPItem)item)[pm.internalName] = text;
		}
		else if (PropertyMapType.Enum == pm.propertyMapType || PropertyMapType.DataServiceChoice == pm.PropertyMapType)
		{
			if (SPDataFieldType.MultiChoice == pm.fieldType)
			{
				string text2 = ";#";
				foreach (string item3 in (IEnumerable<string>)value)
				{
					text2 = text2 + item3 + ";#";
				}
				((SPItem)item)[pm.internalName] = text2;
			}
			else
			{
				if (SPDataFieldType.Choice != pm.fieldType)
				{
					ULS.SendTraceTag(6875341u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Field is not a choice field, field type '{0}'", new object[1] { pm.fieldType });
					throw new InvalidOperationException(Resources.GetString("NotAChoiceField"));
				}
				((SPItem)item)[pm.internalName] = value;
			}
		}
		else if (PropertyMapType.LookupList == pm.propertyMapType)
		{
			if (SPDataFieldType.Lookup == pm.fieldType || SPDataFieldType.User == pm.fieldType)
			{
				string text3 = string.Empty;
				foreach (object item4 in (IEnumerable<object>)value)
				{
					text3 = string.Concat(text3, item4, ";#;#");
				}
				((SPItem)item)[pm.internalName] = text3;
				return;
			}
			if (SPDataFieldType.MultiChoice != pm.fieldType)
			{
				ULS.SendTraceTag(6875342u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "InvalidOperation fieldType '{0}'", new object[1] { pm.fieldType });
				throw new InvalidOperationException();
			}
			string text4 = ";#";
			foreach (object item5 in (IEnumerable<object>)value)
			{
				text4 = string.Concat(text4, item5, ";#");
			}
			((SPItem)item)[pm.internalName] = text4;
		}
		else
		{
			((SPItem)item)[pm.internalName] = value;
		}
	}

	private static void SetSingleValuedLookup(PropertyMap pm, DataContext dc, SPListItem item, object value)
	{
		IBaseEntityRef baseEntityRef = (IBaseEntityRef)value;
		object untypedEntity = baseEntityRef.GetUntypedEntity();
		if (untypedEntity == null)
		{
			SetSPFieldValue(pm, item, "");
			return;
		}
		if (dc.EntityTracker.TryGetId(untypedEntity, out var eid) && dc.EntityTracker.TryGetRef(eid, out var _))
		{
			SetSPFieldValue(pm, item, eid.Value());
			return;
		}
		SPItemMappingInfo itemMappingInfo = dc.GetItemMappingInfo(untypedEntity.GetType(), pm.lookupListName);
		eid = itemMappingInfo.GetId(untypedEntity, pm.lookupListName);
		SetSPFieldValue(pm, item, eid.Value());
	}

	private static void SetMultiValuedLookup(PropertyMap pm, DataContext dc, SPListItem item, object value)
	{
		IBaseEntitySet baseEntitySet = (IBaseEntitySet)value;
		IList<object> list = new List<object>();
		foreach (object untypedEntity in baseEntitySet.GetUntypedEntities())
		{
			if (dc.EntityTracker.TryGetId(untypedEntity, out var eid) && dc.EntityTracker.TryGetRef(eid, out var _))
			{
				list.Add(eid.Value());
				continue;
			}
			SPItemMappingInfo itemMappingInfo = dc.GetItemMappingInfo(untypedEntity.GetType(), pm.lookupListName);
			eid = itemMappingInfo.GetId(untypedEntity, pm.lookupListName);
			list.Add(eid.Value());
		}
		SetSPFieldValue(pm, item, list);
	}

	private static void SetLookupListValue(PropertyMap pm, SPListItem item, object value)
	{
		IBaseLookupList baseLookupList = (IBaseLookupList)value;
		SetSPFieldValue(pm, item, baseLookupList.GetUntypedItems());
	}

	private static void SetChoiceValue(PropertyMap pm, SPListItem item, object value)
	{
		if (value == null)
		{
			SetSPFieldValue(pm, item, value);
			return;
		}
		if (SPDataFieldType.MultiChoice == pm.fieldType)
		{
			bool flag = false;
			Collection<string> collection = new Collection<string>();
			string[] array = value.ToString().Split(Constants.ENUM_DELIMITER, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				if ("None" == text)
				{
					SetSPFieldValue(pm, item, null);
					return;
				}
				if ("Invalid" == text)
				{
					flag = true;
				}
				else
				{
					collection.Add(pm.EnumToField[text]);
				}
			}
			if (!flag)
			{
				SetSPFieldValue(pm, item, collection);
				return;
			}
			object fromListItem = pm.GetFromListItem(null, item, null, null);
			if (fromListItem == null)
			{
				SetSPFieldValue(pm, item, collection);
				return;
			}
			SetSPFieldValue(pm, item, collection.Union(from c in fromListItem.ToString().Split(Constants.ENUM_DELIMITER, StringSplitOptions.RemoveEmptyEntries)
				where !pm.FieldToEnum.ContainsKey(c)
				select c));
			return;
		}
		if (SPDataFieldType.Choice == pm.fieldType)
		{
			string text2 = value.ToString();
			if (!("Invalid" == text2))
			{
				if ("None" == text2)
				{
					SetSPFieldValue(pm, item, null);
				}
				else
				{
					SetSPFieldValue(pm, item, pm.EnumToField[text2]);
				}
			}
			return;
		}
		ULS.SendTraceTag(6875343u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Field is not a choice field, field type '{0}'", new object[1] { pm.fieldType });
		throw new InvalidOperationException(Resources.GetString("NotAChoiceField"));
	}

	private static void SetDataServiceChoiceValue(PropertyMap pm, SPListItem item, object value)
	{
		if (SPDataFieldType.MultiChoice == pm.fieldType)
		{
			if (!(value is EntitySet<DataServiceEntity> source))
			{
				ULS.SendTraceTag(6875344u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Object is not of type EntitySet<DataServiceEntity>, type is '{0}'", new object[1] { (value == null) ? "null" : value.GetType().FullName });
				throw new InvalidOperationException();
			}
			SetSPFieldValue(pm, item, source.Select((DataServiceEntity e) => (string)e.Properties["Value"]));
			return;
		}
		if (SPDataFieldType.Choice == pm.fieldType)
		{
			if (!(value is EntityRef<DataServiceEntity> entityRef))
			{
				ULS.SendTraceTag(6875345u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Object is not of type EntityRef<DataServiceEntity>, type is '{0}'", new object[1] { (value == null) ? "null" : value.GetType().FullName });
				throw new InvalidOperationException();
			}
			DataServiceEntity entity = entityRef.GetEntity();
			SetSPFieldValue(pm, item, (entity == null) ? null : ((string)entity.Properties["Value"]));
			return;
		}
		ULS.SendTraceTag(6875346u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Field is not a choice field, field type '{0}'", new object[1] { pm.fieldType });
		throw new InvalidOperationException(Resources.GetString("NotAChoiceField"));
	}

	private static void SetDataFileValue(PropertyMap pm, SPListItem item, object value)
	{
		SetSPFieldValue(pm, item, ((DataFile)value).GetName());
	}

	private Func<object, object> GetValueConverter(bool isProjectedField)
	{
		if (isLookupId)
		{
			if (typeof(int) == transferType)
			{
				return (object value) => Int32Parse(ExtractSingleLookupValue(value, extractId: true));
			}
			if (typeof(int[]) == transferType)
			{
				return (object value) => ExtractMultiLookupValue(value, extractId: true, (object o, bool b) => Int32Parse(ExtractSingleLookupValue(o, b)));
			}
			if (typeof(int?) == transferType)
			{
				return (object value) => new int?(Int32Parse(ExtractSingleLookupValue(value, extractId: true)));
			}
			if (typeof(int?[]) == transferType)
			{
				return (object value) => ExtractMultiLookupValue(value, extractId: true, (Func<object, bool, int?>)((object o, bool b) => Int32Parse(ExtractSingleLookupValue(o, b))));
			}
			ULS.SendTraceTag(6875347u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid transfer type '{0}'", new object[1] { transferType.FullName });
			throw new NotImplementedException(Resources.GetString("InvalidTransferType", transferType.ToString()));
		}
		if (isLookupValue || isCalculated || isProjectedField)
		{
			if (typeof(int) == transferType)
			{
				return (object value) => Int32Parse(ExtractSingleLookupValue(value, extractId: false));
			}
			if (typeof(int[]) == transferType)
			{
				return (object value) => ExtractMultiLookupValue(value, extractId: false, (object o, bool b) => Int32Parse(ExtractSingleLookupValue(o, b)));
			}
			if (typeof(int?) == transferType)
			{
				return (object value) => new int?(Int32Parse(ExtractSingleLookupValue(value, extractId: false)));
			}
			if (typeof(int?[]) == transferType)
			{
				return (object value) => ExtractMultiLookupValue(value, extractId: false, (Func<object, bool, int?>)((object o, bool b) => Int32Parse(ExtractSingleLookupValue(o, b))));
			}
			if (typeof(string) == transferType)
			{
				return (object value) => ExtractSingleLookupValue(value, extractId: false);
			}
			if (typeof(string[]) == transferType)
			{
				return (object value) => ExtractMultiLookupValue(value, extractId: false, (object o, bool b) => ExtractSingleLookupValue(o, b));
			}
			if (typeof(DateTime) == transferType)
			{
				return (object value) => ExtractSingleDateTimeValue(value, (string v) => string.IsNullOrEmpty(v) ? default(DateTime) : DateTimeParse(v));
			}
			if (typeof(DateTime?) == transferType)
			{
				return (object value) => ExtractSingleDateTimeValue(value, (string v) => string.IsNullOrEmpty(v) ? ((DateTime?)null) : new DateTime?(DateTimeParse(v)));
			}
			if (typeof(DateTime[]) == transferType)
			{
				return (object value) => ExtractMultiDateTimeValue(value, (string v) => (!string.IsNullOrEmpty(v)) ? DateTimeParse(v) : default(DateTime));
			}
			if (typeof(DateTime?[]) == transferType)
			{
				return (object value) => ExtractMultiDateTimeValue(value, (string v) => (!string.IsNullOrEmpty(v)) ? new DateTime?(DateTimeParse(v)) : ((DateTime?)null));
			}
			if (typeof(bool) == transferType)
			{
				return (object value) => ExtractSingleBooleanValue(value, extractId: false);
			}
			if (typeof(bool[]) == transferType)
			{
				return (object value) => ExtractMultiLookupValue(value, extractId: false, (object o, bool b) => ExtractSingleBooleanValue(o, b));
			}
			if (typeof(bool?) == transferType)
			{
				return (object value) => new bool?(ExtractSingleBooleanValue(value, extractId: false));
			}
			if (typeof(bool?[]) == transferType)
			{
				return (object value) => ExtractMultiLookupValue(value, extractId: false, (Func<object, bool, bool?>)((object o, bool b) => ExtractSingleBooleanValue(o, b)));
			}
			if (typeof(double) == transferType)
			{
				return (object value) => DoubleParse(ExtractSingleLookupValue(value, extractId: false));
			}
			if (typeof(double[]) == transferType)
			{
				return (object value) => ExtractMultiLookupValue(value, extractId: false, (object o, bool b) => DoubleParse(ExtractSingleLookupValue(o, b)));
			}
			if (typeof(double?) == transferType)
			{
				return (object value) => new double?(DoubleParse(ExtractSingleLookupValue(value, extractId: false)));
			}
			if (typeof(double?[]) == transferType)
			{
				return (object value) => ExtractMultiLookupValue(value, extractId: false, (Func<object, bool, double?>)((object o, bool b) => DoubleParse(ExtractSingleLookupValue(o, b))));
			}
			ULS.SendTraceTag(6875348u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid transfer type '{0}'", new object[1] { transferType.FullName });
			throw new NotImplementedException(Resources.GetString("InvalidTransferType", transferType.ToString()));
		}
		if (SPDataFieldType.Lookup == fieldType || SPDataFieldType.User == fieldType)
		{
			if (typeof(int?) == transferType)
			{
				return (object value) => new int?(Int32Parse(ExtractSingleLookupValue(value, extractId: true)));
			}
			if (typeof(int?[]) == transferType)
			{
				return (object value) => ExtractMultiLookupValue(value, extractId: true, (Func<object, bool, int?>)((object o, bool b) => Int32Parse(ExtractSingleLookupValue(o, b))));
			}
			ULS.SendTraceTag(6875349u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid transfer type '{0}'", new object[1] { transferType.FullName });
			throw new NotImplementedException(Resources.GetString("InvalidTransferType", transferType.ToString()));
		}
		if (SPDataFieldType.MultiChoice == fieldType)
		{
			if (typeof(string[]) == transferType)
			{
				return (object value) => ((string)value).Split(Constants.CHOICE_DELIMITER, StringSplitOptions.RemoveEmptyEntries);
			}
			ULS.SendTraceTag(6875350u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid transfer type '{0}'", new object[1] { transferType.FullName });
			throw new NotImplementedException(Resources.GetString("InvalidTransferType", transferType.ToString()));
		}
		if (SPDataFieldType.ContentTypeId == fieldType)
		{
			if (typeof(string) == transferType)
			{
				return (object value) => ((object)(SPContentTypeId)value/*cast due to .constrained prefix*/).ToString();
			}
			ULS.SendTraceTag(6875351u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid transfer type '{0}'", new object[1] { transferType.FullName });
			throw new NotImplementedException(Resources.GetString("InvalidTransferType", transferType.ToString()));
		}
		if (SPDataFieldType.Guid == fieldType)
		{
			if (typeof(Guid) == transferType)
			{
				return (object value) => new Guid((string)value);
			}
			if (typeof(Guid?) == transferType)
			{
				return (object value) => new Guid?(new Guid((string)value));
			}
			ULS.SendTraceTag(6875352u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid transfer type '{0}'", new object[1] { transferType.FullName });
			throw new NotImplementedException(Resources.GetString("InvalidTransferType", transferType.ToString()));
		}
		if (SPDataFieldType.Geolocation == fieldType)
		{
			if (typeof(string) == transferType)
			{
				return (object value) => ((object)(SPFieldGeolocationValue)value).ToString();
			}
			ULS.SendTraceTag(6875353u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid transfer type '{0}'", new object[1] { transferType.FullName });
			throw new NotImplementedException(Resources.GetString("InvalidTransferType", transferType.ToString()));
		}
		return null;
	}

	private static DateTime DateTimeParse(string value)
	{
		if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			return result;
		}
		ULS.SendTraceTag(6652745u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Cannot parse datetime value '{0}'", new object[1] { value });
		return default(DateTime);
	}

	private static int Int32Parse(string value)
	{
		if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		ULS.SendTraceTag(6652746u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Cannot parse int value '{0}'", new object[1] { value });
		return 0;
	}

	private static double DoubleParse(string value)
	{
		if (double.TryParse(value, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		ULS.SendTraceTag(6652747u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Cannot parse double value '{0}'", new object[1] { value });
		return 0.0;
	}

	private static string ExtractSingleLookupValue(object value, bool extractId)
	{
		string text = value as string;
		int num = text.IndexOf(";#", StringComparison.OrdinalIgnoreCase);
		if (-1 == num)
		{
			return text;
		}
		if (extractId)
		{
			return text.Substring(0, num);
		}
		return text.Substring(num + ";#".Length);
	}

	private static object ExtractSingleDateTimeValue(object value, Func<string, object> extractDateTime)
	{
		string arg = ExtractSingleLookupValue(value, extractId: false);
		return extractDateTime(arg);
	}

	private static T[] ExtractMultiDateTimeValue<T>(object value, Func<string, T> extractDateTime)
	{
		IEnumerator enumerator = ((IEnumerable)value).GetEnumerator();
		Collection<T> collection = new Collection<T>();
		while (enumerator.MoveNext())
		{
			collection.Add(extractDateTime(enumerator.Current.ToString()));
		}
		return collection.ToArray();
	}

	private static bool ExtractSingleBooleanValue(object boolValue, bool extractId)
	{
		string text = ExtractSingleLookupValue(boolValue, extractId);
		switch (text)
		{
		case "0":
			text = "false";
			break;
		case "1":
			text = "true";
			break;
		}
		return Convert.ToBoolean(text, CultureInfo.InvariantCulture);
	}

	private static T[] ExtractMultiLookupValue<T>(object value, bool extractId, Func<object, bool, T> extract)
	{
		IEnumerator enumerator = ((IEnumerable)value).GetEnumerator();
		Collection<T> collection = new Collection<T>();
		while (enumerator.MoveNext())
		{
			collection.Add(extract(enumerator.Current.ToString(), extractId));
		}
		return collection.ToArray();
	}
}
