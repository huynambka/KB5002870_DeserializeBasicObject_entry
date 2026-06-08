using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Linq.Provider;

namespace Microsoft.SharePoint.Linq;

internal class SPItemMappingInfo
{
	private struct DerivedListMapping
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		public struct DerivedListMappingComparer : IComparer<DerivedListMapping>
		{
			public int Compare(DerivedListMapping x, DerivedListMapping y)
			{
				int num = string.Compare(x.List, y.List, StringComparison.OrdinalIgnoreCase);
				if (num != 0)
				{
					return num;
				}
				return string.Compare(x.Id, y.Id, StringComparison.OrdinalIgnoreCase);
			}
		}

		public string Id;

		public string List;

		public SPItemMappingInfo ItemMappingInfo;

		public static readonly DerivedListMappingComparer Comparer = default(DerivedListMappingComparer);
	}

	private struct DerivedWebMapping
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		public struct DerivedWebMappingComparer : IComparer<DerivedWebMapping>
		{
			public int Compare(DerivedWebMapping x, DerivedWebMapping y)
			{
				return string.Compare(x.Id, y.Id, StringComparison.OrdinalIgnoreCase);
			}
		}

		public string Id;

		public SPItemMappingInfo ItemMappingInfo;

		public static readonly DerivedWebMappingComparer Comparer = default(DerivedWebMappingComparer);
	}

	private DerivedListMapping[] DerivedListMappings;

	private DerivedWebMapping[] DerivedWebMappings;

	private IList<FieldRef> MappedFields;

	private static Dictionary<Type, SPItemMappingInfo> cachedMappings;

	private static Dictionary<Type, Dictionary<string, FieldInfo>> cachedStorageMembers;

	private static object obj = new object();

	public Type EntityType { get; private set; }

	public LambdaExpression Materializer { get; private set; }

	public PropertyMap IdPropertyMap { get; private set; }

	public PropertyMap FolderPropertyMap { get; private set; }

	public PropertyMap FilePropertyMap { get; private set; }

	public PropertyMap DataServiceContentTypeIdPropertyMap { get; set; }

	public bool IsUpdatable { get; private set; }

	public ICollection<PropertyMap> Properties { get; private set; }

	public IEnumerable<string> CustomMappedColumns { get; private set; }

	private MemberExpressionMap MemberExprMap { get; set; }

	private PropertyMap ContentTypeIdPropertyMap { get; set; }

	public ContentTypeAttribute ContentTypeAttribute { get; private set; }

	private IList<SPItemMappingInfo> DerivedItemMappingInfos { get; set; }

	private Func<object> CreateInstance { get; set; }

	private string GetContentTypeIdPrefix()
	{
		if (ContentTypeAttribute == null)
		{
			return null;
		}
		if (string.IsNullOrEmpty(ContentTypeAttribute.List))
		{
			return ContentTypeAttribute.Id;
		}
		return ContentTypeAttribute.Id + "00";
	}

	public SPDataComparison GetContentTypeIdPredicate()
	{
		if (ContentTypeIdPropertyMap == null)
		{
			return null;
		}
		return new SPDataComparison(SPDataCompOp.BeginsWith, ContentTypeIdPropertyMap.ToFieldRef(null), GetContentTypeIdPrefix());
	}

	public Expression GetDerivedContentTypePredicate(Type derivedType, JoinPath joinPath, ParameterExpression selectorParam)
	{
		SPItemMappingInfo sPItemMappingInfo = FindDerivedMapping(derivedType);
		if (sPItemMappingInfo == null)
		{
			return null;
		}
		return Expression.Call(Expression.Call(OpUtil.SPQ_GetSPFieldValue.MakeGenericMethod(typeof(string)), Expression.Constant(ContentTypeIdPropertyMap, typeof(PropertyMap)), Expression.Constant(null, typeof(DataContext)), selectorParam, Expression.Constant(null, typeof(object)), Expression.Constant(joinPath, typeof(JoinPath))), OpUtil.S_StringStartsWith, Expression.Constant(sPItemMappingInfo.GetContentTypeIdPrefix(), typeof(string)));
	}

	private SPItemMappingInfo FindMapToInstantiate(string id, string list)
	{
		if (DerivedListMappings == null)
		{
			List<DerivedListMapping> list2 = new List<DerivedListMapping>();
			List<DerivedWebMapping> list3 = new List<DerivedWebMapping>();
			if (DerivedItemMappingInfos != null)
			{
				foreach (SPItemMappingInfo derivedItemMappingInfo in DerivedItemMappingInfos)
				{
					if (!string.IsNullOrEmpty(derivedItemMappingInfo.ContentTypeAttribute.List))
					{
						list2.Add(new DerivedListMapping
						{
							List = derivedItemMappingInfo.ContentTypeAttribute.List,
							Id = derivedItemMappingInfo.ContentTypeAttribute.Id,
							ItemMappingInfo = derivedItemMappingInfo
						});
					}
					else
					{
						list3.Add(new DerivedWebMapping
						{
							Id = derivedItemMappingInfo.ContentTypeAttribute.Id,
							ItemMappingInfo = derivedItemMappingInfo
						});
					}
				}
				list2.Sort(DerivedListMapping.Comparer);
				list3.Sort(DerivedWebMapping.Comparer);
			}
			DerivedWebMappings = list3.ToArray();
			DerivedListMappings = list2.ToArray();
		}
		if (DerivedWebMappings.Length != 0)
		{
			int num = Array.BinarySearch(DerivedWebMappings, new DerivedWebMapping
			{
				Id = id
			}, DerivedWebMapping.Comparer);
			if (num >= 0)
			{
				return DerivedWebMappings[num].ItemMappingInfo;
			}
			num = -1 - num;
			if (num > 0 && id.StartsWith(DerivedWebMappings[num - 1].Id, StringComparison.OrdinalIgnoreCase))
			{
				return DerivedWebMappings[num - 1].ItemMappingInfo.FindMapToInstantiate(id, list);
			}
		}
		if (DerivedListMappings.Length != 0)
		{
			int num2 = Array.BinarySearch(DerivedListMappings, new DerivedListMapping
			{
				List = list,
				Id = id.Substring(0, id.Length - 34)
			}, DerivedListMapping.Comparer);
			if (num2 >= 0)
			{
				return DerivedListMappings[num2].ItemMappingInfo;
			}
		}
		return this;
	}

	private static FieldInfo GetStorageMember(PropertyInfo member, DataAttribute attr)
	{
		if (string.IsNullOrEmpty(attr.Storage))
		{
			ULS.SendTraceTag(6877186u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot find storage member for property '{0}'", new object[1] { member.Name });
			throw new InvalidOperationException(Resources.GetString("CannotFindStorageMember", member.Name));
		}
		if (cachedStorageMembers == null)
		{
			cachedStorageMembers = new Dictionary<Type, Dictionary<string, FieldInfo>>();
		}
		if (!cachedStorageMembers.TryGetValue(member.DeclaringType, out var value))
		{
			value = new Dictionary<string, FieldInfo>();
			FieldInfo[] fields = member.DeclaringType.GetFields(BindingFlags.Instance | BindingFlags.NonPublic);
			foreach (FieldInfo fieldInfo in fields)
			{
				value[fieldInfo.Name] = fieldInfo;
			}
			cachedStorageMembers[member.DeclaringType] = value;
		}
		if (!value.TryGetValue(attr.Storage, out var value2))
		{
			ULS.SendTraceTag(6877187u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot find storage member for property '{0}'", new object[1] { member.Name });
			throw new InvalidOperationException(Resources.GetString("CannotFindStorageMember", member.Name));
		}
		return value2;
	}

	private static DataServicePropertyMap GetDataServicePropertyMap(PropertyInfo member, Type memberType, string memberName, SPDataField field, SPDataList lookupList, string resourceSetName)
	{
		if (typeof(EntityRef<DataServiceEntity>) == memberType)
		{
			if (SPDataFieldType.Lookup == field.FieldType || SPDataFieldType.User == field.FieldType)
			{
				return new DataServicePropertyMap(member, memberType, memberName, typeof(int?), field.InternalName, field.FieldType, PropertyMapType.Association, AssociationType.Single, field.ReadOnlyField, isLookupId: false, isLookupValue: false, isCalculated: false, lookupList.Name, null, null);
			}
			if (SPDataFieldType.Choice == field.FieldType)
			{
				return new DataServicePropertyMap(member, memberType, memberName, typeof(string), field.InternalName, field.FieldType, PropertyMapType.DataServiceChoice, AssociationType.None, field.ReadOnlyField, isLookupId: false, isLookupValue: false, isCalculated: false, null, field, null);
			}
			ULS.SendTraceTag(6877188u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid operation for field with type '{0}'", new object[1] { field.FieldType });
			throw new InvalidOperationException();
		}
		if (typeof(EntitySet<DataServiceEntity>) == memberType)
		{
			if (SPDataFieldType.Lookup == field.FieldType || SPDataFieldType.User == field.FieldType)
			{
				return new DataServicePropertyMap(member, memberType, memberName, typeof(int?[]), field.InternalName, field.FieldType, PropertyMapType.Association, AssociationType.Multi, field.ReadOnlyField, isLookupId: false, isLookupValue: false, isCalculated: false, lookupList.Name, null, null);
			}
			if (SPDataFieldType.MultiChoice == field.FieldType)
			{
				return new DataServicePropertyMap(member, memberType, memberName, typeof(string[]), field.InternalName, field.FieldType, PropertyMapType.DataServiceChoice, AssociationType.None, field.ReadOnlyField, isLookupId: false, isLookupValue: false, isCalculated: false, null, field, null);
			}
			if (SPDataFieldType.Attachments == field.FieldType)
			{
				return new DataServicePropertyMap(member, memberType, memberName, typeof(string[]), field.InternalName, field.FieldType, PropertyMapType.Attachments, AssociationType.None, field.ReadOnlyField, isLookupId: false, isLookupValue: false, isCalculated: false, null, null, resourceSetName);
			}
			ULS.SendTraceTag(6877189u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid operation for field with type '{0}'", new object[1] { field.FieldType });
			throw new InvalidOperationException();
		}
		if (typeof(DataFile) == memberType)
		{
			return new DataServicePropertyMap(member, memberType, memberName, typeof(string), field.InternalName, field.FieldType, PropertyMapType.DataFile, AssociationType.None, field.ReadOnlyField, isLookupId: false, isLookupValue: false, isCalculated: false, null, null, null);
		}
		return new DataServicePropertyMap(propertyMapType: IsId(memberType, field.InternalName) ? PropertyMapType.Id : (IsFolder(memberType, field.InternalName) ? PropertyMapType.Folder : (IsContentTypeId(memberType, field.InternalName) ? PropertyMapType.DataServiceContentTypeId : PropertyMapType.None)), member: member, memberType: memberType, memberName: memberName, transferType: memberType, internalName: field.InternalName, fieldType: field.FieldType, associationType: AssociationType.None, readOnly: field.ReadOnlyField, isLookupId: IsLookupId(memberType, field.FieldType), isLookupValue: IsLookupValue(memberType, field.FieldType), isCalculated: field.IsCalculated, lookupListName: null, field: null, resourceSetName: null);
	}

	private static bool IsId(Type transferType, string internalName)
	{
		if (string.Equals(internalName, "ID", StringComparison.OrdinalIgnoreCase))
		{
			if (!(typeof(int?) == transferType))
			{
				return typeof(int) == transferType;
			}
			return true;
		}
		return false;
	}

	private static bool IsFolder(Type transferType, string internalName)
	{
		if (string.Equals(internalName, "FileDirRef", StringComparison.OrdinalIgnoreCase))
		{
			return typeof(string) == transferType;
		}
		return false;
	}

	private static bool IsContentTypeId(Type transferType, string internalName)
	{
		if (string.Equals(internalName, "ContentTypeId", StringComparison.OrdinalIgnoreCase))
		{
			return typeof(string) == transferType;
		}
		return false;
	}

	private static bool IsLookupValue(Type transferType, SPDataFieldType fieldType)
	{
		if (SPDataFieldType.Lookup == fieldType || SPDataFieldType.User == fieldType)
		{
			if (!(typeof(string[]) == transferType))
			{
				return typeof(string) == transferType;
			}
			return true;
		}
		return false;
	}

	private static bool IsLookupId(Type transferType, SPDataFieldType fieldType)
	{
		if (SPDataFieldType.Lookup == fieldType || SPDataFieldType.User == fieldType)
		{
			if (!(typeof(int?[]) == transferType))
			{
				return typeof(int?) == transferType;
			}
			return true;
		}
		return false;
	}

	private static StaticPropertyMap GetStaticPropertyMap(PropertyInfo member, FieldInfo storageMember, DataAttribute attr, SPItemMappingInfo itemMappingInfo)
	{
		Type type = (storageMember.FieldType.IsGenericType ? storageMember.FieldType.GetGenericTypeDefinition() : null);
		if (typeof(EntityRef<>) == type)
		{
			AssociationAttribute associationAttribute = (AssociationAttribute)attr;
			return new StaticPropertyMap(member, storageMember, PropertyMapType.Association, associationAttribute.Name, typeof(int?), SPDataFieldType.Lookup, associationAttribute.MultivalueType, null, null, null, null, associationAttribute.ReadOnly, isLookupId: false, isLookupValue: false, isCalculated: false, associationAttribute.List, null);
		}
		if (typeof(EntitySet<>) == type)
		{
			AssociationAttribute associationAttribute2 = (AssociationAttribute)attr;
			return new StaticPropertyMap(member, storageMember, PropertyMapType.Association, associationAttribute2.Name, typeof(int?[]), SPDataFieldType.Lookup, associationAttribute2.MultivalueType, (AssociationType.Backward == associationAttribute2.MultivalueType) ? associationAttribute2.Name : null, null, null, null, associationAttribute2.ReadOnly, isLookupId: false, isLookupValue: false, isCalculated: false, associationAttribute2.List, (AssociationType.Backward == associationAttribute2.MultivalueType) ? itemMappingInfo : null);
		}
		ColumnAttribute columnAttribute = (ColumnAttribute)attr;
		if (typeof(LookupList<>) == type)
		{
			return new StaticPropertyMap(member, storageMember, PropertyMapType.LookupList, columnAttribute.Name, columnAttribute.IsLookupId ? typeof(int?[]) : typeof(string[]), GetDataFieldType(columnAttribute.FieldType), AssociationType.None, null, null, null, null, columnAttribute.ReadOnly, columnAttribute.IsLookupId, columnAttribute.IsLookupValue, columnAttribute.IsCalculated, null, null);
		}
		Type type2 = (Util.IsNullable(storageMember.FieldType) ? storageMember.FieldType.GetGenericArguments()[0] : storageMember.FieldType);
		if (type2.IsEnum)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			FieldInfo[] fields = type2.GetFields(BindingFlags.Static | BindingFlags.Public);
			foreach (FieldInfo fieldInfo in fields)
			{
				if (fieldInfo.GetCustomAttributes(typeof(ChoiceAttribute), inherit: false).FirstOrDefault() is ChoiceAttribute choiceAttribute)
				{
					dictionary.Add(choiceAttribute.Value, fieldInfo.Name);
					dictionary2.Add(fieldInfo.Name, choiceAttribute.Value);
				}
				else
				{
					dictionary2.Add(fieldInfo.Name, null);
				}
			}
			return new StaticPropertyMap(member, storageMember, PropertyMapType.Enum, columnAttribute.Name, type2.GetCustomAttributes(typeof(FlagsAttribute), inherit: false).Any() ? typeof(string[]) : typeof(string), GetDataFieldType(columnAttribute.FieldType), AssociationType.None, null, dictionary, dictionary2, type2, columnAttribute.ReadOnly, columnAttribute.IsLookupId, columnAttribute.IsLookupValue, columnAttribute.IsCalculated, null, null);
		}
		PropertyMapType propertyMapType = (IsId(storageMember.FieldType, columnAttribute.Name) ? PropertyMapType.Id : (IsFolder(storageMember.FieldType, columnAttribute.Name) ? PropertyMapType.Folder : PropertyMapType.None));
		return new StaticPropertyMap(member, storageMember, propertyMapType, columnAttribute.Name, storageMember.FieldType, GetDataFieldType(columnAttribute.FieldType), AssociationType.None, null, null, null, null, columnAttribute.ReadOnly, columnAttribute.IsLookupId, columnAttribute.IsLookupValue, columnAttribute.IsCalculated, null, null);
	}

	private static IEnumerable<PropertyMap> GetStaticPropertyMaps(SPItemMappingInfo itemMappingInfo, Type type)
	{
		try
		{
			PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
			foreach (PropertyInfo member in properties)
			{
				if (member.GetCustomAttributes(typeof(DataAttribute), inherit: false).FirstOrDefault() is DataAttribute attr)
				{
					FieldInfo storageMember = GetStorageMember(member, attr);
					yield return GetStaticPropertyMap(member, storageMember, attr, itemMappingInfo);
				}
			}
		}
		finally
		{
		}
	}

	private static IEnumerable<PropertyMap> GetDataServicePropertyMaps(SPDataList list, string resourceSetName, IDictionary<Guid, SPDataList> listIdToList)
	{
		List<string> memberNames = new List<string>();
		foreach (SPDataField field in list.Fields)
		{
			if ((field.Hidden && IsHiddenFieldExcluded(list.BaseType, field.InternalName)) || string.IsNullOrEmpty(field.Title))
			{
				continue;
			}
			Type memberType = null;
			Type memberType2 = null;
			SPDataList lookupList = null;
			switch (field.FieldType)
			{
			case SPDataFieldType.Attachments:
				if (list.EnableAttachments)
				{
					memberType = typeof(EntitySet<DataServiceEntity>);
				}
				break;
			case SPDataFieldType.File:
				memberType = typeof(DataFile);
				break;
			case SPDataFieldType.Computed:
				if ("ContentType" == field.InternalName)
				{
					memberType = typeof(string);
				}
				break;
			case SPDataFieldType.Boolean:
			case SPDataFieldType.Recurrence:
			case SPDataFieldType.CrossProjectLink:
			case SPDataFieldType.AllDayEvent:
				memberType = typeof(bool?);
				break;
			case SPDataFieldType.Text:
			case SPDataFieldType.Note:
			case SPDataFieldType.Url:
			case SPDataFieldType.Threading:
			case SPDataFieldType.GridChoice:
			case SPDataFieldType.ModStat:
			case SPDataFieldType.ContentTypeId:
			case SPDataFieldType.PageSeparator:
			case SPDataFieldType.WorkflowEventType:
			case SPDataFieldType.Geolocation:
				memberType = typeof(string);
				break;
			case SPDataFieldType.Guid:
				memberType = typeof(Guid?);
				break;
			case SPDataFieldType.Integer:
			case SPDataFieldType.ThreadIndex:
			case SPDataFieldType.WorkflowStatus:
				memberType = typeof(int?);
				break;
			case SPDataFieldType.Counter:
				memberType = (("ID" == field.InternalName) ? typeof(int) : typeof(int?));
				break;
			case SPDataFieldType.Number:
			case SPDataFieldType.Currency:
				memberType = typeof(double?);
				break;
			case SPDataFieldType.DateTime:
				memberType = typeof(DateTime?);
				break;
			case SPDataFieldType.Choice:
				memberType = typeof(EntityRef<DataServiceEntity>);
				memberType2 = typeof(string);
				break;
			case SPDataFieldType.MultiChoice:
				memberType = typeof(EntitySet<DataServiceEntity>);
				break;
			case SPDataFieldType.Lookup:
			case SPDataFieldType.User:
				if ("FileDirRef" == field.InternalName || "VirusStatus" == field.InternalName)
				{
					memberType = typeof(string);
				}
				else
				{
					if (!string.IsNullOrWhiteSpace(field.PrimaryFieldId))
					{
						break;
					}
					string lookupListId = field.LookupList;
					if (Util.IsValidGuid(lookupListId))
					{
						if (listIdToList.TryGetValue(new Guid(lookupListId), out lookupList))
						{
							memberType = (field.AllowMultipleValues ? typeof(EntitySet<DataServiceEntity>) : typeof(EntityRef<DataServiceEntity>));
						}
						memberType2 = (field.AllowMultipleValues ? null : typeof(int?));
					}
				}
				break;
			}
			if (null != memberType)
			{
				string memberName = ((!IsId(memberType, field.InternalName)) ? Util.GetUniqueName(Util.GetFriendlyName(field.Title), memberNames) : Util.GetUniqueName(Util.RemoveInvalidChars(Resources.GetString("IdPropertyName")), memberNames));
				memberNames.Add(memberName);
				yield return GetDataServicePropertyMap(DataServiceUtil.DataServiceEntityProperties, memberType, memberName, field, lookupList, resourceSetName);
			}
			if (null != memberType2)
			{
				string memberName2;
				switch (field.FieldType)
				{
				case SPDataFieldType.Choice:
					memberName2 = Util.GetUniqueName(Util.GetFriendlyName(field.Title) + "Value", memberNames);
					break;
				case SPDataFieldType.Lookup:
				case SPDataFieldType.User:
					memberName2 = Util.GetUniqueName(Util.GetFriendlyName(field.Title) + "Id", memberNames);
					break;
				default:
					ULS.SendTraceTag(6877190u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid operation for field with type '{0}'", new object[1] { field.FieldType });
					throw new InvalidOperationException();
				}
				memberNames.Add(memberName2);
				yield return GetDataServicePropertyMap(DataServiceUtil.DataServiceEntityProperties, memberType2, memberName2, field, lookupList, resourceSetName);
			}
		}
	}

	private static bool IsHiddenFieldExcluded(SPDataBaseType baseType, string internalName)
	{
		bool result = SPDataBaseType.DocumentLibrary != baseType || ("Subject" != internalName && "File_x0020_Size" != internalName && "_Category" != internalName && "_Status" != internalName && "CheckoutUser" != internalName && "VirusStatus" != internalName && "_IsCurrentVersion" != internalName && "_ModerationStatus" != internalName);
		if ("owshiddenversion" != internalName && "FileDirRef" != internalName && "ContentType" != internalName && "ContentTypeId" != internalName && "UniqueId" != internalName)
		{
			return result;
		}
		return false;
	}

	public static SPItemMappingInfo Create(Type entityType, SPDataList list, string resourceSetName, IDictionary<Guid, SPDataList> listIdToList)
	{
		return new SPItemMappingInfo(entityType, list, resourceSetName, listIdToList);
	}

	public static SPItemMappingInfo Create(Type entityType)
	{
		lock (obj)
		{
			return Create(entityType, new Stack<Type>(), derived: false);
		}
	}

	private static SPItemMappingInfo Create(Type entityType, Stack<Type> parentTypes, bool derived)
	{
		if (cachedMappings != null && cachedMappings.TryGetValue(entityType, out var value))
		{
			return value;
		}
		if (parentTypes.Contains(entityType))
		{
			ULS.SendTraceTag(6877191u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Circular hierarchy detected for type '{0}'", new object[1] { entityType.FullName });
			throw new InvalidOperationException(Resources.GetString("CircularTypeHierarchyDetected", entityType.FullName));
		}
		parentTypes.Push(entityType);
		ContentTypeAttribute contentTypeAttribute = entityType.GetCustomAttributes(typeof(ContentTypeAttribute), inherit: false).FirstOrDefault() as ContentTypeAttribute;
		if (contentTypeAttribute == null && derived)
		{
			ULS.SendTraceTag(6877192u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ContentTypeAttribute is required on derived type '{0}'", new object[1] { entityType.FullName });
			throw new InvalidOperationException(Resources.GetString("ContentTypeAttributeRequiredOnDerivedType", entityType.FullName));
		}
		PropertyMap contentTypeIdPropertyMap = null;
		if (contentTypeAttribute != null)
		{
			contentTypeIdPropertyMap = new StaticPropertyMap(null, null, PropertyMapType.None, "ContentTypeId", typeof(string), SPDataFieldType.ContentTypeId, AssociationType.None, null, null, null, null, readOnly: true, isLookupId: false, isLookupValue: false, isCalculated: false, null, null);
		}
		IList<SPItemMappingInfo> list = null;
		IEnumerable<DerivedEntityClassAttribute> enumerable = entityType.GetCustomAttributes(typeof(DerivedEntityClassAttribute), inherit: false).Cast<DerivedEntityClassAttribute>();
		foreach (DerivedEntityClassAttribute item in enumerable)
		{
			if (list == null)
			{
				if (contentTypeAttribute == null)
				{
					ULS.SendTraceTag(6877193u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ContentTypeAttribute is required on derived type '{0}'", new object[1] { entityType.FullName });
					throw new InvalidOperationException(Resources.GetString("ContentTypeAttributeRequiredOnParentType", entityType.FullName));
				}
				list = new List<SPItemMappingInfo>();
			}
			SPItemMappingInfo sPItemMappingInfo = Create(item.Type, parentTypes, derived: true);
			if (!sPItemMappingInfo.ContentTypeAttribute.Id.StartsWith(contentTypeAttribute.Id, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(6877194u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Child content type's ID must derive off of parent content type's. Parent '{0}', child '{1}'", new object[2]
				{
					entityType.FullName,
					sPItemMappingInfo.EntityType.FullName
				});
				throw new InvalidOperationException(Resources.GetString("InvalidDerivedContentTypeId", entityType.FullName, sPItemMappingInfo.EntityType.FullName));
			}
			if (!string.IsNullOrEmpty(contentTypeAttribute.List))
			{
				ULS.SendTraceTag(6877195u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot derive from list-scoped content type '{0}'", new object[1] { entityType.FullName });
				throw new InvalidOperationException(Resources.GetString("CannotDeriveFromListScopedContentType", entityType.FullName));
			}
			if (sPItemMappingInfo.ContentTypeAttribute.Id.Equals(contentTypeAttribute.Id, StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(sPItemMappingInfo.ContentTypeAttribute.List))
			{
				ULS.SendTraceTag(6877196u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ontentTypeAttribute.List is required for list-scoped content type '{0}'", new object[1] { sPItemMappingInfo.EntityType.FullName });
				throw new InvalidOperationException(Resources.GetString("ContentTypeAttributeListPropertyRequiredOnContentType", sPItemMappingInfo.EntityType.FullName));
			}
			list.Add(sPItemMappingInfo);
		}
		parentTypes.Pop();
		value = new SPItemMappingInfo(entityType);
		value.ContentTypeAttribute = contentTypeAttribute;
		value.ContentTypeIdPropertyMap = contentTypeIdPropertyMap;
		value.DerivedItemMappingInfos = list;
		if (cachedMappings == null)
		{
			cachedMappings = new Dictionary<Type, SPItemMappingInfo>();
		}
		cachedMappings.Add(entityType, value);
		return value;
	}

	private static IEnumerable<string> GetCustomMappedColumns(Type entityType)
	{
		if (typeof(ICustomMapping).IsAssignableFrom(entityType))
		{
			InterfaceMapping iFaceMap = entityType.GetInterfaceMap(typeof(ICustomMapping));
			MethodInfo methodInfo = iFaceMap.TargetMethods.Where((MethodInfo m, int i) => string.Equals("MapFrom", iFaceMap.InterfaceMethods[i].Name, StringComparison.OrdinalIgnoreCase)).First();
			if (methodInfo.GetCustomAttributes(typeof(CustomMappingAttribute), inherit: false).FirstOrDefault() is CustomMappingAttribute customMappingAttribute)
			{
				return customMappingAttribute.Columns;
			}
		}
		return null;
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	private SPItemMappingInfo(Type entityType, SPDataList list, string resourceSetName, IDictionary<Guid, SPDataList> listIdToList)
	{
		EntityType = entityType;
		Properties = new Collection<PropertyMap>();
		MemberExprMap = new MemberExpressionMap();
		ParameterExpression parameterExpression = Expression.Parameter(typeof(SPListItem), "i");
		ParameterExpression parameterExpression2 = Expression.Parameter(typeof(DataContext), "dc");
		ParameterExpression arg = Expression.Parameter(entityType, "entity");
		ParameterExpression parameterExpression3 = Expression.Parameter(typeof(SPDataList), "list");
		ParameterExpression parameterExpression4 = Expression.Parameter(typeof(JoinPath), "joinPath");
		foreach (PropertyMap dataServicePropertyMap in GetDataServicePropertyMaps(list, resourceSetName, listIdToList))
		{
			Expression e = Expression.Call(OpUtil.SPQ_GetSPFieldValue.MakeGenericMethod(dataServicePropertyMap.StorageMemberType), Expression.Constant(dataServicePropertyMap, typeof(PropertyMap)), parameterExpression2, parameterExpression, arg, parameterExpression4);
			if (PropertyMapType.Id == dataServicePropertyMap.PropertyMapType)
			{
				IdPropertyMap = dataServicePropertyMap;
			}
			else if (PropertyMapType.Folder == dataServicePropertyMap.PropertyMapType)
			{
				FolderPropertyMap = dataServicePropertyMap;
			}
			else if (PropertyMapType.DataFile == dataServicePropertyMap.PropertyMapType)
			{
				FilePropertyMap = dataServicePropertyMap;
			}
			else if (PropertyMapType.DataServiceContentTypeId == dataServicePropertyMap.PropertyMapType)
			{
				DataServiceContentTypeIdPropertyMap = dataServicePropertyMap;
			}
			Properties.Add(dataServicePropertyMap);
			MemberExprMap.Add(dataServicePropertyMap.MemberName, e);
		}
		Materializer = Expression.Lambda(Expression.Lambda(Expression.Call(OpUtil.SPI_MaterializeDataServiceEntity, parameterExpression2, parameterExpression3, parameterExpression, Expression.Constant(this, typeof(SPItemMappingInfo)), parameterExpression4), parameterExpression), parameterExpression2, parameterExpression3, parameterExpression4);
		IsUpdatable = IdPropertyMap != null && (SPDataBaseType.DocumentLibrary != list.BaseType || FilePropertyMap != null) && typeof(INotifyPropertyChanged).IsAssignableFrom(entityType) && typeof(INotifyPropertyChanging).IsAssignableFrom(entityType) && typeof(ITrackEntityState).IsAssignableFrom(entityType) && typeof(ITrackOriginalValues).IsAssignableFrom(entityType);
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	private SPItemMappingInfo(Type entityType)
	{
		EntityType = entityType;
		CustomMappedColumns = GetCustomMappedColumns(entityType);
		Properties = new Collection<PropertyMap>();
		MemberExprMap = new MemberExpressionMap();
		ParameterExpression parameterExpression = Expression.Parameter(typeof(SPListItem), "i");
		ParameterExpression parameterExpression2 = Expression.Parameter(typeof(DataContext), "dc");
		ParameterExpression arg = Expression.Parameter(entityType, "entity");
		ParameterExpression parameterExpression3 = Expression.Parameter(typeof(SPDataList), "list");
		ParameterExpression parameterExpression4 = Expression.Parameter(typeof(JoinPath), "joinPath");
		foreach (PropertyMap staticPropertyMap in GetStaticPropertyMaps(this, entityType))
		{
			Expression e = Expression.Call(OpUtil.SPQ_GetSPFieldValue.MakeGenericMethod(staticPropertyMap.StorageMemberType), Expression.Constant(staticPropertyMap, typeof(PropertyMap)), parameterExpression2, parameterExpression, arg, parameterExpression4);
			if (PropertyMapType.Id == staticPropertyMap.PropertyMapType)
			{
				IdPropertyMap = staticPropertyMap;
			}
			else if (PropertyMapType.Folder == staticPropertyMap.PropertyMapType)
			{
				FolderPropertyMap = staticPropertyMap;
			}
			Properties.Add(staticPropertyMap);
			MemberExprMap.Add(staticPropertyMap.Member, e);
		}
		Materializer = Expression.Lambda(Expression.Lambda(Expression.Call(OpUtil.SPI_MaterializeEntity.MakeGenericMethod(entityType), parameterExpression2, parameterExpression3, parameterExpression, Expression.Constant(this, typeof(SPItemMappingInfo)), parameterExpression4), parameterExpression), parameterExpression2, parameterExpression3, parameterExpression4);
		IsUpdatable = IdPropertyMap != null && typeof(INotifyPropertyChanged).IsAssignableFrom(entityType) && typeof(INotifyPropertyChanging).IsAssignableFrom(entityType) && typeof(ITrackEntityState).IsAssignableFrom(entityType) && typeof(ITrackOriginalValues).IsAssignableFrom(entityType);
		DynamicMethod dynamicMethod = new DynamicMethod("CreateInstance", EntityType, null, EntityType);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		iLGenerator.Emit(OpCodes.Newobj, EntityType.GetConstructor(new Type[0]));
		iLGenerator.Emit(OpCodes.Ret);
		CreateInstance = (Func<object>)dynamicMethod.CreateDelegate(typeof(Func<object>));
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	internal static TEntity MaterializeEntity<TEntity>(DataContext dc, SPDataList list, SPListItem item, SPItemMappingInfo itemMappingInfo, JoinPath joinPath)
	{
		EntityId entityId;
		if (dc.ObjectTrackingEnabled)
		{
			entityId = itemMappingInfo.GetId(item, list.Name);
			if (dc.EntityTracker.TryGetRef(entityId, out var eref))
			{
				return (TEntity)eref.Entity;
			}
		}
		else
		{
			entityId = null;
		}
		if (itemMappingInfo.DerivedItemMappingInfos != null)
		{
			string id = (string)itemMappingInfo.ContentTypeIdPropertyMap.GetFromListItem(null, item, null, null);
			itemMappingInfo = itemMappingInfo.FindMapToInstantiate(id, list.Name);
		}
		object obj = itemMappingInfo.CreateInstance();
		if (dc.ObjectTrackingEnabled)
		{
			EntityRef eref = new EntityRef(obj, list, item, itemMappingInfo, dc);
			dc.EntityTracker.Add(entityId, eref);
		}
		foreach (PropertyMap property in itemMappingInfo.Properties)
		{
			if (PropertyMapType.Id == property.PropertyMapType && entityId != null)
			{
				property.SetToEntity(obj, entityId.Value());
			}
			else
			{
				property.SetToEntity(obj, property.GetFromListItem(dc, item, obj, null));
			}
		}
		if (obj is ICustomMapping customMapping)
		{
			customMapping.MapFrom(item);
		}
		return (TEntity)obj;
	}

	internal static DataServiceEntity MaterializeDataServiceEntity(DataContext dc, SPDataList list, SPListItem item, SPItemMappingInfo itemMappingInfo, JoinPath joinPath)
	{
		EntityId entityId;
		if (dc.ObjectTrackingEnabled)
		{
			entityId = itemMappingInfo.GetId(item, list.Name);
			if (dc.EntityTracker.TryGetRef(entityId, out var eref))
			{
				return (DataServiceEntity)eref.Entity;
			}
		}
		else
		{
			entityId = null;
		}
		DataServiceEntity dataServiceEntity = new DataServiceEntity();
		dataServiceEntity.Token = list.Name;
		DataServiceEntity dataServiceEntity2 = dataServiceEntity;
		if (dc.ObjectTrackingEnabled)
		{
			EntityRef eref = new EntityRef(dataServiceEntity2, list, item, itemMappingInfo, dc);
			dc.EntityTracker.Add(entityId, eref);
		}
		else
		{
			EntityRef eref = null;
		}
		foreach (PropertyMap property in itemMappingInfo.Properties)
		{
			if (PropertyMapType.Id == property.PropertyMapType && entityId != null)
			{
				dataServiceEntity2.Properties[property.MemberName] = entityId.Value();
			}
			else
			{
				dataServiceEntity2.Properties[property.MemberName] = property.GetFromListItem(dc, item, dataServiceEntity2, null);
			}
		}
		return dataServiceEntity2;
	}

	internal MemberExpressionMap RewriteMemberExprMap(DataContext dc, JoinPath joinPath, object entity, ParameterExpression selectorParam, PropertyMap pm)
	{
		MemberExpressionMap memberExpressionMap = new MemberExpressionMap();
		foreach (KeyValuePair<object, Expression> item in MemberExprMap)
		{
			MethodCallExpression methodCallExpression = (MethodCallExpression)item.Value;
			memberExpressionMap.Add(e: (pm == null || PropertyMapType.Association != pm.PropertyMapType || AssociationType.Single != pm.AssociationType || !JoinPath.IsValidJoinPath(joinPath) || JoinPath.IsValidJoinPath(joinPath.LeftJoin) || PropertyMapType.Id != ((PropertyMap)((ConstantExpression)methodCallExpression.Arguments[0]).Value).PropertyMapType) ? Expression.Call(methodCallExpression.Method, methodCallExpression.Arguments[0], Expression.Constant(dc, typeof(DataContext)), selectorParam, Expression.Constant(entity, typeof(object)), Expression.Constant(joinPath, typeof(JoinPath))) : Expression.Call(arg0: Expression.Constant((!(pm is StaticPropertyMap)) ? ((PropertyMap)new DataServicePropertyMap(null, null, null, typeof(int?), pm.InternalName, pm.FieldType, PropertyMapType.None, AssociationType.None, readOnly: false, isLookupId: true, isLookupValue: false, isCalculated: false, pm.LookupListName, null, null)) : ((PropertyMap)new StaticPropertyMap(null, null, PropertyMapType.None, pm.InternalName, typeof(int?), pm.FieldType, AssociationType.None, null, null, null, null, readOnly: false, isLookupId: true, isLookupValue: false, isCalculated: false, pm.LookupListName, null)), typeof(PropertyMap)), method: methodCallExpression.Method, arg1: Expression.Constant(dc, typeof(DataContext)), arg2: selectorParam, arg3: Expression.Constant(entity, typeof(object)), arg4: Expression.Constant(null, typeof(JoinPath))), key: item.Key);
		}
		return memberExpressionMap;
	}

	internal IEnumerable<FieldRef> GetMappedFields()
	{
		if (MappedFields == null)
		{
			lock (obj)
			{
				if (MappedFields == null)
				{
					IList<FieldRef> list = new List<FieldRef>();
					foreach (PropertyMap property in Properties)
					{
						if (AssociationType.Backward != property.AssociationType)
						{
							list.Add(property.ToFieldRef(null));
						}
					}
					if (CustomMappedColumns != null)
					{
						foreach (string customMappedColumn in CustomMappedColumns)
						{
							list.Add(new FieldRef(null, customMappedColumn, SPDataFieldType.Invalid, isLookupId: false));
						}
					}
					if (DerivedItemMappingInfos != null)
					{
						list.Add(ContentTypeIdPropertyMap.ToFieldRef(null));
						foreach (SPItemMappingInfo derivedItemMappingInfo in DerivedItemMappingInfos)
						{
							foreach (FieldRef mappedField in derivedItemMappingInfo.GetMappedFields())
							{
								list.Add(mappedField);
							}
						}
					}
					MappedFields = list;
				}
			}
		}
		return MappedFields;
	}

	internal SPItemMappingInfo FindDerivedMapping(Type type)
	{
		if (!EntityType.IsAssignableFrom(type))
		{
			return null;
		}
		SPItemMappingInfo sPItemMappingInfo = FindDerivedMapping(this, type);
		if (sPItemMappingInfo == this)
		{
			return null;
		}
		return sPItemMappingInfo;
	}

	private static SPItemMappingInfo FindDerivedMapping(SPItemMappingInfo itemMappingInfo, Type type)
	{
		while (type != itemMappingInfo.EntityType && itemMappingInfo.DerivedItemMappingInfos != null)
		{
			bool flag = false;
			foreach (SPItemMappingInfo derivedItemMappingInfo in itemMappingInfo.DerivedItemMappingInfos)
			{
				if (derivedItemMappingInfo.EntityType.IsAssignableFrom(type))
				{
					flag = true;
					itemMappingInfo = derivedItemMappingInfo;
					break;
				}
			}
			if (!flag)
			{
				break;
			}
		}
		return itemMappingInfo;
	}

	internal EntityId GetId(SPListItem item, string listName)
	{
		return new EntityId(IdPropertyMap.GetFromListItem(null, item, null, null), listName);
	}

	internal EntityId GetId(object entity, string listName)
	{
		return new EntityId(IdPropertyMap.GetFromEntity(entity), listName);
	}

	private static SPDataFieldType GetDataFieldType(string fieldType)
	{
		return fieldType switch
		{
			"Integer" => SPDataFieldType.Integer, 
			"Text" => SPDataFieldType.Text, 
			"Note" => SPDataFieldType.Note, 
			"DateTime" => SPDataFieldType.DateTime, 
			"Counter" => SPDataFieldType.Counter, 
			"Choice" => SPDataFieldType.Choice, 
			"Lookup" => SPDataFieldType.Lookup, 
			"Boolean" => SPDataFieldType.Boolean, 
			"Number" => SPDataFieldType.Number, 
			"Currency" => SPDataFieldType.Currency, 
			"Url" => SPDataFieldType.Url, 
			"Computed" => SPDataFieldType.Computed, 
			"Threading" => SPDataFieldType.Threading, 
			"Guid" => SPDataFieldType.Guid, 
			"MultiChoice" => SPDataFieldType.MultiChoice, 
			"GridChoice" => SPDataFieldType.GridChoice, 
			"Calculated" => SPDataFieldType.Calculated, 
			"File" => SPDataFieldType.File, 
			"Attachments" => SPDataFieldType.Attachments, 
			"User" => SPDataFieldType.User, 
			"Recurrence" => SPDataFieldType.Recurrence, 
			"CrossProjectLink" => SPDataFieldType.CrossProjectLink, 
			"ModStat" => SPDataFieldType.ModStat, 
			"Error" => SPDataFieldType.Error, 
			"ContentTypeId" => SPDataFieldType.ContentTypeId, 
			"PageSeparator" => SPDataFieldType.PageSeparator, 
			"ThreadIndex" => SPDataFieldType.ThreadIndex, 
			"WorkflowStatus" => SPDataFieldType.WorkflowStatus, 
			"AllDayEvent" => SPDataFieldType.AllDayEvent, 
			"WorkflowEventType" => SPDataFieldType.WorkflowEventType, 
			"Geolocation" => SPDataFieldType.Geolocation, 
			"MaxItems" => SPDataFieldType.MaxItems, 
			_ => SPDataFieldType.Invalid, 
		};
	}
}
