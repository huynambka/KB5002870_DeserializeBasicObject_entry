using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Offlining;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class ModelHelper
{
	internal static ILobSystemInstance GetLobSystemInstanceFromViewAndName(IView view, string lobSystemInstanceName)
	{
		return ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)((IDataClass)view.Entity).GetLobSystem().GetLobSystemInstances())[lobSystemInstanceName];
	}

	internal static string GetViewGroupOfView(IView view)
	{
		string text = null;
		text = view.RelatedSpecificFinderName;
		if (string.IsNullOrEmpty(text))
		{
			text = view.Name;
		}
		return text;
	}

	internal static IView GetViewFromViewGroupName(IEntity entity, string viewGroupName)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected I4, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		IView val = null;
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (viewGroupName == null)
		{
			throw new ArgumentNullException("viewGroupName");
		}
		IMethodInstance val2 = ((IReadOnlyDictionary<string, IMethodInstance>)(object)((IDataClass)entity).GetMethodInstances())[viewGroupName];
		if (val2 == null)
		{
			throw new ObjectNotFoundException();
		}
		MethodInstanceType methodInstanceType = val2.MethodInstanceType;
		switch (methodInstanceType - 1)
		{
		default:
			if ((int)methodInstanceType != 20)
			{
				break;
			}
			return entity.GetBulkSpecificFinderView(viewGroupName);
		case 1:
			return entity.GetSpecificFinderView(viewGroupName);
		case 0:
			return entity.GetFinderView(viewGroupName);
		case 4:
			return entity.GetIdentityEnumeratorView();
		case 2:
		case 3:
			break;
		}
		throw new ObjectNotFoundException();
	}

	internal static IDictionary<string, Pair<Type, object>> GetFields(IFieldValueDictionary fieldValues, IView view)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (fieldValues == null)
		{
			throw new ArgumentNullException("fieldValues");
		}
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		IDictionary<string, Pair<Type, object>> dictionary = null;
		if (view.Fields != null && ((IReadOnlyCollection<IField>)(object)view.Fields).Count > 0)
		{
			dictionary = new Dictionary<string, Pair<Type, object>>(((IReadOnlyCollection<IField>)(object)view.Fields).Count);
			foreach (IField item in (IEnumerable<IField>)view.Fields)
			{
				object obj = fieldValues[item];
				if (obj == DBNull.Value)
				{
					obj = null;
				}
				ITypeReflector typeReflector = item.TypeDescriptor.GetParameter().TypeReflector;
				Type dotNetType = typeReflector.GetDotNetType(item.TypeDescriptor);
				dictionary.Add(item.Name, new Pair<Type, object>(dotNetType, obj));
			}
		}
		return dictionary;
	}

	internal static string GetVersionFieldName(IView view)
	{
		INamedPropertyDictionary properties = ((IMetadataObject)view.Entity).GetProperties();
		object obj = default(object);
		if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("__BdcLastModifiedTimestamp", ref obj))
		{
			string text = obj as string;
			if (!string.IsNullOrEmpty(text) && FieldValueHelpers.VerifyDotNotation(view, text))
			{
				return text;
			}
		}
		return null;
	}

	internal static bool IsAnchorFilter(IFilterDescriptor filterDescriptor)
	{
		INamedPropertyDictionary properties = ((IMetadataObject)filterDescriptor).GetProperties();
		object obj = default(object);
		if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("LastChangeSeen", ref obj))
		{
			bool result = false;
			if (obj is bool)
			{
				result = (bool)obj;
			}
			return result;
		}
		return false;
	}

	internal static bool DoesCoverViewGroup(IView view)
	{
		string relatedSpecificFinderName = view.RelatedSpecificFinderName;
		if (relatedSpecificFinderName == null)
		{
			return true;
		}
		IView specificFinderView = view.Entity.GetSpecificFinderView(relatedSpecificFinderName);
		return ((IReadOnlyCollection<IField>)(object)specificFinderView.Fields).Count == ((IReadOnlyCollection<IField>)(object)view.Fields).Count;
	}

	internal static bool DoesCoverViewGroup(IView view1, IView view2)
	{
		if (IsViewInViewGroup(view1, view2))
		{
			return DoesCoverViewGroup(view1);
		}
		return false;
	}

	internal static bool IsViewInViewGroup(IView view, IView cacheView)
	{
		string relatedSpecificFinderName = view.RelatedSpecificFinderName;
		string relatedSpecificFinderName2 = cacheView.RelatedSpecificFinderName;
		if (relatedSpecificFinderName == null || relatedSpecificFinderName2 == null)
		{
			return view.Name == cacheView.Name;
		}
		IView specificFinderView = view.Entity.GetSpecificFinderView(relatedSpecificFinderName);
		IView specificFinderView2 = view.Entity.GetSpecificFinderView(relatedSpecificFinderName2);
		return ((IReadOnlyCollection<IField>)(object)specificFinderView.Fields).Count == ((IReadOnlyCollection<IField>)(object)specificFinderView2.Fields).Count;
	}

	internal static T GetMetadataObjectPropertyValueOrDefault<T>(IMetadataObject metadataObject, string propertyName)
	{
		T result = default(T);
		if (metadataObject != null && propertyName != null)
		{
			INamedPropertyDictionary properties = metadataObject.GetProperties();
			object obj = default(object);
			if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue(propertyName, ref obj) && obj is T result2)
			{
				return result2;
			}
		}
		return result;
	}

	internal static IDictionary<string, Pair<Type, object>> GetCacheFields(IFieldValueDictionary fieldValues, IList<string> offlineFields)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, Pair<Type, object>> dictionary = new Dictionary<string, Pair<Type, object>>();
		foreach (string offlineField in offlineFields)
		{
			object obj = null;
			if (fieldValues.ViewDefinition.Verify(offlineField))
			{
				obj = fieldValues[offlineField];
				Type type = fieldValues.ViewDefinition.GetType(offlineField);
				dictionary.Add(offlineField, new Pair<Type, object>(type, obj));
			}
		}
		return dictionary;
	}

	internal static IList<Pair<string, UserInputFilter>> GetCacheFilters(IView view, IFilterCollection filters)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Invalid comparison between Unknown and I4
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		List<Pair<string, UserInputFilter>> list = new List<Pair<string, UserInputFilter>>(((IReadOnlyCollection<IFilter>)(object)filters).Count);
		string relatedSpecificFinderName = view.RelatedSpecificFinderName;
		if (string.IsNullOrEmpty(relatedSpecificFinderName))
		{
			View view2 = view as View;
			IMethodInstance methodInstance = view2.MethodInstance;
			if ((int)methodInstance.MethodInstanceType != 13 && (int)methodInstance.MethodInstanceType != 1)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_ModelHelper_ViewCannotBeOfflined"));
			}
		}
		else
		{
			IMethodInstance methodInstance = ((IReadOnlyDictionary<string, IMethodInstance>)(object)((IDataClass)view.Entity).GetMethodInstances((MethodInstanceType)2))[relatedSpecificFinderName];
		}
		foreach (IFilter item in (IEnumerable<IFilter>)filters)
		{
			if (item is UserInputFilter userInputFilter && ((int)userInputFilter.FilterDescriptor.Type == 4 || !string.IsNullOrEmpty(userInputFilter.FilterDescriptor.FilterField)))
			{
				list.Add(new Pair<string, UserInputFilter>(userInputFilter.FilterDescriptor.FilterField, userInputFilter));
			}
		}
		return list;
	}

	internal static IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> GetCacheAssociations(IFieldValueDictionary entityInstance)
	{
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Expected O, but got Unknown
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Expected O, but got Unknown
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<long, Pair<IAssociation, Dictionary<long, object[]>>> dictionary = new Dictionary<long, Pair<IAssociation, Dictionary<long, object[]>>>();
		foreach (IField item in (IEnumerable<IField>)entityInstance.ViewDefinition.Fields)
		{
			ITypeDescriptorCollection typeDescriptorsWithIdentifiers = (ITypeDescriptorCollection)(object)TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(item.TypeDescriptor);
			if (((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptorsWithIdentifiers).Count <= 0)
			{
				continue;
			}
			foreach (ITypeDescriptor item2 in (IEnumerable<ITypeDescriptor>)typeDescriptorsWithIdentifiers)
			{
				IIdentifier identifier = item2.GetIdentifier();
				if (!item2.IsAssociationSet)
				{
					continue;
				}
				IAssociation association = item2.GetAssociation();
				Dictionary<long, object[]> dictionary2 = null;
				if (!dictionary.TryGetValue(((IMetadataStruct)association).Id, out var value))
				{
					dictionary2 = new Dictionary<long, object[]>();
					IAssociationInternal associationInternal = association as IAssociationInternal;
					if (associationInternal.AssociationType == AssociationTypeEnum.ToMany)
					{
						foreach (IEntity source in association.GetSources())
						{
							dictionary2.Add(((IMetadataStruct)source).Id, new object[source.GetIdentifierCount()]);
						}
					}
					else
					{
						IEntity destination = association.GetDestination();
						dictionary2.Add(((IMetadataStruct)destination).Id, new object[destination.GetIdentifierCount()]);
					}
					dictionary.Add(((IMetadataStruct)association).Id, new Pair<IAssociation, Dictionary<long, object[]>>(association, dictionary2));
				}
				else
				{
					dictionary2 = value.Second;
				}
				object obj = item.TypeDescriptor.GetParameter().TypeReflector.Get(item2, item.TypeDescriptor, entityInstance[item]);
				if (dictionary2.TryGetValue(((IMetadataStruct)item2.GetIdentifier().GetEntity()).Id, out var value2))
				{
					value2[identifier.OrdinalNumber] = obj;
					continue;
				}
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_AssociationCardinalityMismatch"), ((IMetadataStruct)item2.GetAssociation()).Name, ((IMetadataStruct)((IMethodInstance)item2.GetAssociation()).GetMethod().GetDataClass()).Name, ((IMethodInstance)item2.GetAssociation()).GetMethod().GetDataClass().Version, ((IMethodInstance)item2.GetAssociation()).GetMethod().GetDataClass().Namespace));
			}
		}
		IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> list = new List<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>>();
		foreach (Pair<IAssociation, Dictionary<long, object[]>> value3 in dictionary.Values)
		{
			bool flag = false;
			List<Pair<IEntity, Identity>> list2 = new List<Pair<IEntity, Identity>>();
			IAssociationInternal associationInternal2 = value3.First as IAssociationInternal;
			if (associationInternal2.AssociationType == AssociationTypeEnum.ToMany)
			{
				foreach (IEntity source2 in value3.First.GetSources())
				{
					object[] array = value3.Second[((IMetadataStruct)source2).Id];
					object[] array2 = array;
					foreach (object obj2 in array2)
					{
						if (obj2 == null)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						Identity val = new Identity(array);
						list2.Add(new Pair<IEntity, Identity>(source2, val));
						continue;
					}
					break;
				}
			}
			else
			{
				IEntity destination2 = value3.First.GetDestination();
				object[] array3 = value3.Second[((IMetadataStruct)destination2).Id];
				object[] array4 = array3;
				foreach (object obj3 in array4)
				{
					if (obj3 == null)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
				Identity val2 = new Identity(array3);
				list2.Add(new Pair<IEntity, Identity>(destination2, val2));
			}
			if (!flag)
			{
				list.Add(new Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>(new AssociationInfo(value3.First), (IList<Pair<IEntity, Identity>>)list2));
			}
		}
		return list;
	}

	internal static IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> GetCacheAssociations(AssociationEntityInstancesDictionary associations)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> list = new List<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>>();
		if (associations != null)
		{
			foreach (KeyValuePair<IAssociation, EntityInstanceCollection> item in (Dictionary<IAssociation, EntityInstanceCollection>)(object)associations)
			{
				List<Pair<IEntity, Identity>> list2 = new List<Pair<IEntity, Identity>>();
				foreach (IEntityInstance item2 in (List<IEntityInstance>)(object)item.Value)
				{
					list2.Add(new Pair<IEntity, Identity>(item2.Entity, item2.GetIdentity()));
				}
				list.Add(new Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>(new AssociationInfo(item.Key), (IList<Pair<IEntity, Identity>>)list2));
			}
		}
		return list;
	}

	internal static IList<Pair<IEntity, Identity>> GetEntityIdentityPair(EntityInstanceCollection entityInstances)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		List<Pair<IEntity, Identity>> list = new List<Pair<IEntity, Identity>>();
		foreach (IEntityInstance item in (List<IEntityInstance>)(object)entityInstances)
		{
			list.Add(GetEntityIdentityPair(item));
		}
		return list;
	}

	internal static Pair<IEntity, Identity> GetEntityIdentityPair(IEntityInstance entityInstance)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return new Pair<IEntity, Identity>(entityInstance.Entity, entityInstance.GetIdentity());
	}

	internal static IList<Pair<IEntity, Identity>> GetEntityIdentityPair(IAssociatedIdSet associatedIdSet, IAssociation association)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		List<Pair<IEntity, Identity>> list = new List<Pair<IEntity, Identity>>();
		foreach (IEntity source in association.GetSources())
		{
			list.Add(new Pair<IEntity, Identity>(source, associatedIdSet.GetSourceIdentity(source)));
		}
		return list;
	}

	internal static bool MethodInstanceExists(IEntity entity, MethodInstanceType methodInstanceType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)((IDataClass)entity).GetMethodInstances(methodInstanceType)).Count != 0;
	}

	internal static bool DoesContainFKOnReturn(IView view, IAssociation association, IEntity foreignEntity)
	{
		View view2 = view as View;
		return DoesContainFKOnReturn(view2.MethodInstance, association, foreignEntity);
	}

	internal static bool DoesContainFKOnReturn(IMethodInstance methodInstance, IAssociation association, IEntity foreignEntity)
	{
		return DoesContainFKOnReturn(methodInstance, new AssociationInfo(association), foreignEntity);
	}

	internal static bool DoesContainFKOnReturn(IView view, AssociationInfo association, IEntity foreignEntity)
	{
		View view2 = view as View;
		return DoesContainFKOnReturn(view2.MethodInstance, association, foreignEntity);
	}

	internal static bool DoesContainFKOnReturn(IMethodInstance methodInstance, AssociationInfo info, IEntity foreignEntity)
	{
		List<IIdentifier> list = new List<IIdentifier>();
		list.AddRange((IEnumerable<IIdentifier>)foreignEntity.GetIdentifiers());
		ITypeDescriptor returnTypeDescriptor = methodInstance.GetReturnTypeDescriptor();
		ITypeDescriptorCollection typeDescriptorsWithIdentifiers = (ITypeDescriptorCollection)(object)TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(returnTypeDescriptor);
		foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)typeDescriptorsWithIdentifiers)
		{
			IIdentifier identifier = item.GetIdentifier();
			if (item.IsAssociationSet)
			{
				IAssociation association = item.GetAssociation();
				if (info.IsSameAssociation(association))
				{
					list.Remove(identifier);
				}
			}
		}
		return list.Count == 0;
	}

	internal static string FindSpecificFinderContainingFK(IEntity entityToSearch, IAssociation association, IEntity foreignEntity)
	{
		INamedMethodInstanceDictionary methodInstances = ((IDataClass)entityToSearch).GetMethodInstances((MethodInstanceType)2);
		foreach (IMethodInstance value in ((IReadOnlyDictionary<string, IMethodInstance>)(object)methodInstances).Values)
		{
			if (DoesContainFKOnReturn(value, association, foreignEntity))
			{
				return ((IMetadataStruct)value).Name;
			}
		}
		return null;
	}

	internal static bool DoesAssociationDestinationHaveFK(IAssociation association)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if ((int)((IMethodInstance)association).MethodInstanceType == 14 || (int)((IMethodInstance)association).MethodInstanceType == 15)
		{
			return false;
		}
		if ((int)((IMethodInstance)association).MethodInstanceType == 22)
		{
			IAssociationGroup associationGroup = association.AssociationGroup;
			if (associationGroup != null)
			{
				INamedAssociationDictionary navigators = associationGroup.GetNavigators();
				if (((IReadOnlyCollection<KeyValuePair<string, IAssociation>>)(object)navigators).Count > 0)
				{
					return DoesAssociationDestinationHaveFK(((IReadOnlyCollection<KeyValuePair<string, IAssociation>>)(object)navigators)[0].Value);
				}
				if (associationGroup.GetAssociator() != null || associationGroup.GetDisassociator() != null)
				{
					return false;
				}
				return false;
			}
			return false;
		}
		List<IIdentifier> list = new List<IIdentifier>();
		IAssociationInternal associationInternal = association as IAssociationInternal;
		if (associationInternal.AssociationType == AssociationTypeEnum.ToOneByDestination)
		{
			return true;
		}
		foreach (IEntity source in association.GetSources())
		{
			list.AddRange((IEnumerable<IIdentifier>)source.GetIdentifiers());
		}
		View view = new View((IMethodInstance)(object)association);
		string relatedSpecificFinderName = view.RelatedSpecificFinderName;
		ITypeDescriptor returnTypeDescriptor;
		if (!string.IsNullOrEmpty(relatedSpecificFinderName))
		{
			IMethodInstance methodInstance = ((IDataClass)association.GetDestination()).GetMethodInstance(relatedSpecificFinderName, (MethodInstanceType)2);
			returnTypeDescriptor = methodInstance.GetReturnTypeDescriptor();
		}
		else
		{
			returnTypeDescriptor = ((IMethodInstance)association).GetReturnTypeDescriptor();
		}
		ITypeDescriptorCollection typeDescriptorsWithIdentifiers = (ITypeDescriptorCollection)(object)TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(returnTypeDescriptor);
		IAssociationGroup associationGroup2 = association.AssociationGroup;
		foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)typeDescriptorsWithIdentifiers)
		{
			IIdentifier identifier = item.GetIdentifier();
			if (item.IsAssociationSet)
			{
				IAssociation association2 = item.GetAssociation();
				if (((IMetadataStruct)association2).Id == ((IMetadataStruct)association).Id || (associationGroup2 != null && association2.AssociationGroup != null && ((IMetadataStruct)association2.AssociationGroup).Id == ((IMetadataStruct)associationGroup2).Id))
				{
					list.Remove(identifier);
				}
			}
		}
		return list.Count == 0;
	}

	internal static bool DoesStoreFK(IAssociation association, IView viewToCheck)
	{
		AssociationInfo ai = new AssociationInfo(association);
		foreach (IField item in (IEnumerable<IField>)viewToCheck.Fields)
		{
			ITypeDescriptor typeDescriptor = item.TypeDescriptor;
			if (typeDescriptor.ContainsIdentifier)
			{
				ITypeDescriptorCollection typeDescriptorsRecursive = (ITypeDescriptorCollection)(object)TypeDescriptorRuntime.Instance.GetTypeDescriptorsRecursive(typeDescriptor, (ITypeDescriptor tdToCheck) => tdToCheck.IsIdentifierSet && tdToCheck.IsAssociationSet && ai.IsSameAssociation(tdToCheck.GetAssociation()));
				if (((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptorsRecursive).Count > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static IAssociation GetRelatedAssociation(IAssociation association, MethodInstanceType targetType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		if (((IMethodInstance)association).MethodInstanceType == targetType)
		{
			return association;
		}
		IAssociationGroup associationGroup = association.AssociationGroup;
		if (associationGroup == null)
		{
			return null;
		}
		if ((int)targetType == 14)
		{
			return associationGroup.GetAssociator();
		}
		if ((int)targetType == 15)
		{
			return associationGroup.GetDisassociator();
		}
		return null;
	}

	internal static HashCode GetCombinedHashCode(HashCode fieldsHash, IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> associationData)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(((object)fieldsHash).ToString());
		foreach (Pair<AssociationInfo, IList<Pair<IEntity, Identity>>> associationDatum in associationData)
		{
			stringBuilder.AppendFormat(" {0}:", associationDatum.First.StorageName.Length);
			stringBuilder.Append(associationDatum.First.StorageName);
			SortedList<string, Pair<IEntity, Identity>> sortedList = new SortedList<string, Pair<IEntity, Identity>>();
			foreach (Pair<IEntity, Identity> item in associationDatum.Second)
			{
				string key = string.Format(CultureInfo.InvariantCulture, "{0}:{1}{2}:{3}", ((IDataClass)item.First).Namespace.Length, ((IDataClass)item.First).Namespace, ((IMetadataStruct)item.First).Name.Length, ((IMetadataStruct)item.First).Name);
				sortedList.Add(key, item);
			}
			foreach (Pair<IEntity, Identity> value in sortedList.Values)
			{
				stringBuilder.AppendFormat("{0}:", ((IDataClass)value.First).Namespace.Length);
				stringBuilder.Append(((IDataClass)value.First).Namespace);
				stringBuilder.AppendFormat("{0}:", ((IMetadataStruct)value.First).Name.Length);
				stringBuilder.Append(((IMetadataStruct)value.First).Name);
				string text = value.Second.Serialize();
				stringBuilder.AppendFormat("{0}:", text.Length);
				stringBuilder.Append(text);
			}
		}
		HashAlgorithm hashAlgorithm = FieldValueHelpers.GetHashAlgorithm();
		return new HashCode(hashAlgorithm.ComputeHash(Encoding.Unicode.GetBytes(stringBuilder.ToString())));
	}

	internal static IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> GetCacheAssociations(IMetadataCatalog catalog, IFieldValueDictionary fieldValues, IDictionary<AssociationInfo, IDictionary<IEntity, string>> associationSerializedEIRDictionary)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> cacheAssociations = GetCacheAssociations(fieldValues);
		int num = cacheAssociations.Count;
		if (associationSerializedEIRDictionary != null)
		{
			Pair<IEntity, Identity> val2 = default(Pair<IEntity, Identity>);
			foreach (KeyValuePair<AssociationInfo, IDictionary<IEntity, string>> item in associationSerializedEIRDictionary)
			{
				foreach (KeyValuePair<IEntity, string> item2 in item.Value)
				{
					IEntityInstance val = EntityInstanceReference.Deserialize(item2.Value, catalog).Materialize(false);
					val2._002Ector(val.Entity, val.GetIdentity());
					cacheAssociations.Add(new Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>(item.Key, (IList<Pair<IEntity, Identity>>)new Pair<IEntity, Identity>[1] { val2 }));
				}
				for (int i = 0; i < num; i++)
				{
					if (((IMetadataStruct)cacheAssociations[i].First.Association).Id == ((IMetadataStruct)item.Key.Association).Id)
					{
						cacheAssociations.RemoveAt(i);
						num--;
						break;
					}
				}
			}
		}
		return cacheAssociations;
	}
}
