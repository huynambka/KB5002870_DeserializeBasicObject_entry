using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Offlining
{
	// Token: 0x0200369B RID: 13979
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class ModelHelper
	{
		// Token: 0x060206B7 RID: 132791 RVA: 0x00B393F4 File Offset: 0x00B375F4
		internal static ILobSystemInstance GetLobSystemInstanceFromViewAndName(IView view, string lobSystemInstanceName)
		{
			return view.Entity.GetLobSystem().GetLobSystemInstances()[lobSystemInstanceName];
		}

		// Token: 0x060206B8 RID: 132792 RVA: 0x00B3941C File Offset: 0x00B3761C
		internal static string GetViewGroupOfView(IView view)
		{
			string text = view.RelatedSpecificFinderName;
			if (string.IsNullOrEmpty(text))
			{
				text = view.Name;
			}
			return text;
		}

		// Token: 0x060206B9 RID: 132793 RVA: 0x00B39444 File Offset: 0x00B37644
		internal static IView GetViewFromViewGroupName(IEntity entity, string viewGroupName)
		{
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			if (viewGroupName == null)
			{
				throw new ArgumentNullException("viewGroupName");
			}
			IMethodInstance methodInstance = entity.GetMethodInstances()[viewGroupName];
			if (methodInstance == null)
			{
				throw new ObjectNotFoundException();
			}
			MethodInstanceType methodInstanceType = methodInstance.MethodInstanceType;
			switch (methodInstanceType)
			{
			case MethodInstanceType.Finder:
				return entity.GetFinderView(viewGroupName);
			case MethodInstanceType.SpecificFinder:
				return entity.GetSpecificFinderView(viewGroupName);
			case (MethodInstanceType)3:
			case MethodInstanceType.GenericInvoker:
				break;
			case MethodInstanceType.IdEnumerator:
				return entity.GetIdentityEnumeratorView();
			default:
				if (methodInstanceType == MethodInstanceType.BulkSpecificFinder)
				{
					return entity.GetBulkSpecificFinderView(viewGroupName);
				}
				break;
			}
			throw new ObjectNotFoundException();
		}

		// Token: 0x060206BA RID: 132794 RVA: 0x00B394E0 File Offset: 0x00B376E0
		internal static IDictionary<string, Pair<Type, object>> GetFields(IFieldValueDictionary fieldValues, IView view)
		{
			if (fieldValues == null)
			{
				throw new ArgumentNullException("fieldValues");
			}
			if (view == null)
			{
				throw new ArgumentNullException("view");
			}
			IDictionary<string, Pair<Type, object>> dictionary = null;
			if (view.Fields != null && view.Fields.Count > 0)
			{
				dictionary = new Dictionary<string, Pair<Type, object>>(view.Fields.Count);
				foreach (IField field in view.Fields)
				{
					object obj = fieldValues[field];
					if (obj == DBNull.Value)
					{
						obj = null;
					}
					ITypeReflector typeReflector = field.TypeDescriptor.GetParameter().TypeReflector;
					Type dotNetType = typeReflector.GetDotNetType(field.TypeDescriptor);
					dictionary.Add(field.Name, new Pair<Type, object>(dotNetType, obj));
				}
			}
			return dictionary;
		}

		// Token: 0x060206BB RID: 132795 RVA: 0x00B395BC File Offset: 0x00B377BC
		internal static string GetVersionFieldName(IView view)
		{
			INamedPropertyDictionary properties = view.Entity.GetProperties();
			object obj;
			if (properties.TryGetValue("__BdcLastModifiedTimestamp", out obj))
			{
				string text = obj as string;
				if (!string.IsNullOrEmpty(text) && FieldValueHelpers.VerifyDotNotation(view, text))
				{
					return text;
				}
			}
			return null;
		}

		// Token: 0x060206BC RID: 132796 RVA: 0x00B39600 File Offset: 0x00B37800
		internal static bool IsAnchorFilter(IFilterDescriptor filterDescriptor)
		{
			INamedPropertyDictionary properties = filterDescriptor.GetProperties();
			object obj;
			if (properties.TryGetValue("LastChangeSeen", out obj))
			{
				bool flag = false;
				if (obj is bool)
				{
					flag = (bool)obj;
				}
				return flag;
			}
			return false;
		}

		// Token: 0x060206BD RID: 132797 RVA: 0x00B39638 File Offset: 0x00B37838
		internal static bool DoesCoverViewGroup(IView view)
		{
			string relatedSpecificFinderName = view.RelatedSpecificFinderName;
			if (relatedSpecificFinderName == null)
			{
				return true;
			}
			IView specificFinderView = view.Entity.GetSpecificFinderView(relatedSpecificFinderName);
			return specificFinderView.Fields.Count == view.Fields.Count;
		}

		// Token: 0x060206BE RID: 132798 RVA: 0x00B39676 File Offset: 0x00B37876
		internal static bool DoesCoverViewGroup(IView view1, IView view2)
		{
			return ModelHelper.IsViewInViewGroup(view1, view2) && ModelHelper.DoesCoverViewGroup(view1);
		}

		// Token: 0x060206BF RID: 132799 RVA: 0x00B3968C File Offset: 0x00B3788C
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
			return specificFinderView.Fields.Count == specificFinderView2.Fields.Count;
		}

		// Token: 0x060206C0 RID: 132800 RVA: 0x00B396F4 File Offset: 0x00B378F4
		internal static T GetMetadataObjectPropertyValueOrDefault<T>(IMetadataObject metadataObject, string propertyName)
		{
			T t = default(T);
			if (metadataObject != null && propertyName != null)
			{
				INamedPropertyDictionary properties = metadataObject.GetProperties();
				object obj;
				if (properties.TryGetValue(propertyName, out obj) && obj is T)
				{
					t = (T)((object)obj);
				}
			}
			return t;
		}

		// Token: 0x060206C1 RID: 132801 RVA: 0x00B39734 File Offset: 0x00B37934
		internal static IDictionary<string, Pair<Type, object>> GetCacheFields(IFieldValueDictionary fieldValues, IList<string> offlineFields)
		{
			Dictionary<string, Pair<Type, object>> dictionary = new Dictionary<string, Pair<Type, object>>();
			foreach (string text in offlineFields)
			{
				bool flag = fieldValues.ViewDefinition.Verify(text);
				if (flag)
				{
					object obj = fieldValues[text];
					Type type = fieldValues.ViewDefinition.GetType(text);
					dictionary.Add(text, new Pair<Type, object>(type, obj));
				}
			}
			return dictionary;
		}

		// Token: 0x060206C2 RID: 132802 RVA: 0x00B397B8 File Offset: 0x00B379B8
		internal static IList<Pair<string, UserInputFilter>> GetCacheFilters(IView view, IFilterCollection filters)
		{
			List<Pair<string, UserInputFilter>> list = new List<Pair<string, UserInputFilter>>(filters.Count);
			string relatedSpecificFinderName = view.RelatedSpecificFinderName;
			if (string.IsNullOrEmpty(relatedSpecificFinderName))
			{
				View view2 = view as View;
				IMethodInstance methodInstance = view2.MethodInstance;
				if (methodInstance.MethodInstanceType != MethodInstanceType.AssociationNavigator && methodInstance.MethodInstanceType != MethodInstanceType.Finder)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_ModelHelper_ViewCannotBeOfflined"));
				}
			}
			else
			{
				IMethodInstance methodInstance = view.Entity.GetMethodInstances(MethodInstanceType.SpecificFinder)[relatedSpecificFinderName];
			}
			foreach (IFilter filter in filters)
			{
				UserInputFilter userInputFilter = filter as UserInputFilter;
				if (userInputFilter != null && (userInputFilter.FilterDescriptor.Type == FilterType.Limit || !string.IsNullOrEmpty(userInputFilter.FilterDescriptor.FilterField)))
				{
					list.Add(new Pair<string, UserInputFilter>(userInputFilter.FilterDescriptor.FilterField, userInputFilter));
				}
			}
			return list;
		}

		// Token: 0x060206C3 RID: 132803 RVA: 0x00B398AC File Offset: 0x00B37AAC
		internal static IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> GetCacheAssociations(IFieldValueDictionary entityInstance)
		{
			Dictionary<long, Pair<IAssociation, Dictionary<long, object[]>>> dictionary = new Dictionary<long, Pair<IAssociation, Dictionary<long, object[]>>>();
			foreach (IField field in entityInstance.ViewDefinition.Fields)
			{
				ITypeDescriptorCollection typeDescriptorsWithIdentifiers = TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(field.TypeDescriptor);
				if (typeDescriptorsWithIdentifiers.Count > 0)
				{
					foreach (ITypeDescriptor typeDescriptor in typeDescriptorsWithIdentifiers)
					{
						IIdentifier identifier = typeDescriptor.GetIdentifier();
						if (typeDescriptor.IsAssociationSet)
						{
							IAssociation association = typeDescriptor.GetAssociation();
							Dictionary<long, object[]> dictionary2 = null;
							Pair<IAssociation, Dictionary<long, object[]>> pair;
							if (!dictionary.TryGetValue(association.Id, out pair))
							{
								dictionary2 = new Dictionary<long, object[]>();
								IAssociationInternal associationInternal = association as IAssociationInternal;
								if (associationInternal.AssociationType == AssociationTypeEnum.ToMany)
								{
									using (IEnumerator<IEntity> enumerator3 = association.GetSources().GetEnumerator())
									{
										while (enumerator3.MoveNext())
										{
											IEntity entity = enumerator3.Current;
											dictionary2.Add(entity.Id, new object[entity.GetIdentifierCount()]);
										}
										goto IL_0110;
									}
									goto IL_00ED;
								}
								goto IL_00ED;
								IL_0110:
								dictionary.Add(association.Id, new Pair<IAssociation, Dictionary<long, object[]>>(association, dictionary2));
								goto IL_0131;
								IL_00ED:
								IEntity destination = association.GetDestination();
								dictionary2.Add(destination.Id, new object[destination.GetIdentifierCount()]);
								goto IL_0110;
							}
							dictionary2 = pair.Second;
							IL_0131:
							object obj = field.TypeDescriptor.GetParameter().TypeReflector.Get(typeDescriptor, field.TypeDescriptor, entityInstance[field]);
							object[] array;
							if (!dictionary2.TryGetValue(typeDescriptor.GetIdentifier().GetEntity().Id, out array))
							{
								throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_AssociationCardinalityMismatch"), new object[]
								{
									typeDescriptor.GetAssociation().Name,
									typeDescriptor.GetAssociation().GetMethod().GetDataClass()
										.Name,
									typeDescriptor.GetAssociation().GetMethod().GetDataClass()
										.Version,
									typeDescriptor.GetAssociation().GetMethod().GetDataClass()
										.Namespace
								}));
							}
							array[(int)identifier.OrdinalNumber] = obj;
						}
					}
				}
			}
			IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> list = new List<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>>();
			foreach (Pair<IAssociation, Dictionary<long, object[]>> pair2 in dictionary.Values)
			{
				bool flag = false;
				List<Pair<IEntity, Identity>> list2 = new List<Pair<IEntity, Identity>>();
				IAssociationInternal associationInternal2 = pair2.First as IAssociationInternal;
				if (associationInternal2.AssociationType == AssociationTypeEnum.ToMany)
				{
					using (IEnumerator<IEntity> enumerator5 = pair2.First.GetSources().GetEnumerator())
					{
						while (enumerator5.MoveNext())
						{
							IEntity entity2 = enumerator5.Current;
							object[] array2 = pair2.Second[entity2.Id];
							object[] array3 = array2;
							for (int i = 0; i < array3.Length; i++)
							{
								if (array3[i] == null)
								{
									flag = true;
									break;
								}
							}
							if (flag)
							{
								break;
							}
							Identity identity = new Identity(array2);
							list2.Add(new Pair<IEntity, Identity>(entity2, identity));
						}
						goto IL_0375;
					}
					goto IL_030E;
				}
				goto IL_030E;
				IL_0375:
				if (!flag)
				{
					list.Add(new Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>(new AssociationInfo(pair2.First), list2));
					continue;
				}
				continue;
				IL_030E:
				IEntity destination2 = pair2.First.GetDestination();
				object[] array4 = pair2.Second[destination2.Id];
				object[] array5 = array4;
				for (int j = 0; j < array5.Length; j++)
				{
					if (array5[j] == null)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					Identity identity2 = new Identity(array4);
					list2.Add(new Pair<IEntity, Identity>(destination2, identity2));
					goto IL_0375;
				}
				break;
			}
			return list;
		}

		// Token: 0x060206C4 RID: 132804 RVA: 0x00B39CE8 File Offset: 0x00B37EE8
		internal static IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> GetCacheAssociations(AssociationEntityInstancesDictionary associations)
		{
			IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> list = new List<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>>();
			if (associations != null)
			{
				foreach (KeyValuePair<IAssociation, Microsoft.BusinessData.Runtime.EntityInstanceCollection> keyValuePair in associations)
				{
					List<Pair<IEntity, Identity>> list2 = new List<Pair<IEntity, Identity>>();
					foreach (IEntityInstance entityInstance in keyValuePair.Value)
					{
						list2.Add(new Pair<IEntity, Identity>(entityInstance.Entity, entityInstance.GetIdentity()));
					}
					list.Add(new Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>(new AssociationInfo(keyValuePair.Key), list2));
				}
			}
			return list;
		}

		// Token: 0x060206C5 RID: 132805 RVA: 0x00B39DB0 File Offset: 0x00B37FB0
		internal static IList<Pair<IEntity, Identity>> GetEntityIdentityPair(Microsoft.BusinessData.Runtime.EntityInstanceCollection entityInstances)
		{
			List<Pair<IEntity, Identity>> list = new List<Pair<IEntity, Identity>>();
			foreach (IEntityInstance entityInstance in entityInstances)
			{
				list.Add(ModelHelper.GetEntityIdentityPair(entityInstance));
			}
			return list;
		}

		// Token: 0x060206C6 RID: 132806 RVA: 0x00B39E0C File Offset: 0x00B3800C
		internal static Pair<IEntity, Identity> GetEntityIdentityPair(IEntityInstance entityInstance)
		{
			return new Pair<IEntity, Identity>(entityInstance.Entity, entityInstance.GetIdentity());
		}

		// Token: 0x060206C7 RID: 132807 RVA: 0x00B39E20 File Offset: 0x00B38020
		internal static IList<Pair<IEntity, Identity>> GetEntityIdentityPair(IAssociatedIdSet associatedIdSet, IAssociation association)
		{
			List<Pair<IEntity, Identity>> list = new List<Pair<IEntity, Identity>>();
			foreach (IEntity entity in association.GetSources())
			{
				list.Add(new Pair<IEntity, Identity>(entity, associatedIdSet.GetSourceIdentity(entity)));
			}
			return list;
		}

		// Token: 0x060206C8 RID: 132808 RVA: 0x00B39E80 File Offset: 0x00B38080
		internal static bool MethodInstanceExists(IEntity entity, MethodInstanceType methodInstanceType)
		{
			return entity.GetMethodInstances(methodInstanceType).Count != 0;
		}

		// Token: 0x060206C9 RID: 132809 RVA: 0x00B39E94 File Offset: 0x00B38094
		internal static bool DoesContainFKOnReturn(IView view, IAssociation association, IEntity foreignEntity)
		{
			View view2 = view as View;
			return ModelHelper.DoesContainFKOnReturn(view2.MethodInstance, association, foreignEntity);
		}

		// Token: 0x060206CA RID: 132810 RVA: 0x00B39EB5 File Offset: 0x00B380B5
		internal static bool DoesContainFKOnReturn(IMethodInstance methodInstance, IAssociation association, IEntity foreignEntity)
		{
			return ModelHelper.DoesContainFKOnReturn(methodInstance, new AssociationInfo(association), foreignEntity);
		}

		// Token: 0x060206CB RID: 132811 RVA: 0x00B39EC4 File Offset: 0x00B380C4
		internal static bool DoesContainFKOnReturn(IView view, AssociationInfo association, IEntity foreignEntity)
		{
			View view2 = view as View;
			return ModelHelper.DoesContainFKOnReturn(view2.MethodInstance, association, foreignEntity);
		}

		// Token: 0x060206CC RID: 132812 RVA: 0x00B39EE8 File Offset: 0x00B380E8
		internal static bool DoesContainFKOnReturn(IMethodInstance methodInstance, AssociationInfo info, IEntity foreignEntity)
		{
			List<IIdentifier> list = new List<IIdentifier>();
			list.AddRange(foreignEntity.GetIdentifiers());
			ITypeDescriptor returnTypeDescriptor = methodInstance.GetReturnTypeDescriptor();
			ITypeDescriptorCollection typeDescriptorsWithIdentifiers = TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(returnTypeDescriptor);
			foreach (ITypeDescriptor typeDescriptor in typeDescriptorsWithIdentifiers)
			{
				IIdentifier identifier = typeDescriptor.GetIdentifier();
				if (typeDescriptor.IsAssociationSet)
				{
					IAssociation association = typeDescriptor.GetAssociation();
					if (info.IsSameAssociation(association))
					{
						list.Remove(identifier);
					}
				}
			}
			return list.Count == 0;
		}

		// Token: 0x060206CD RID: 132813 RVA: 0x00B39F88 File Offset: 0x00B38188
		internal static string FindSpecificFinderContainingFK(IEntity entityToSearch, IAssociation association, IEntity foreignEntity)
		{
			INamedMethodInstanceDictionary methodInstances = entityToSearch.GetMethodInstances(MethodInstanceType.SpecificFinder);
			foreach (IMethodInstance methodInstance in methodInstances.Values)
			{
				if (ModelHelper.DoesContainFKOnReturn(methodInstance, association, foreignEntity))
				{
					return methodInstance.Name;
				}
			}
			return null;
		}

		// Token: 0x060206CE RID: 132814 RVA: 0x00B39FEC File Offset: 0x00B381EC
		internal static bool DoesAssociationDestinationHaveFK(IAssociation association)
		{
			if (association.MethodInstanceType == MethodInstanceType.Associator || association.MethodInstanceType == MethodInstanceType.Disassociator)
			{
				return false;
			}
			if (association.MethodInstanceType == MethodInstanceType.BulkAssociatedIdEnumerator)
			{
				IAssociationGroup associationGroup = association.AssociationGroup;
				if (associationGroup == null)
				{
					return false;
				}
				INamedAssociationDictionary navigators = associationGroup.GetNavigators();
				if (navigators.Count > 0)
				{
					return ModelHelper.DoesAssociationDestinationHaveFK(navigators[0].Value);
				}
				return (associationGroup.GetAssociator() != null || associationGroup.GetDisassociator() != null) && false;
			}
			else
			{
				List<IIdentifier> list = new List<IIdentifier>();
				IAssociationInternal associationInternal = association as IAssociationInternal;
				if (associationInternal.AssociationType == AssociationTypeEnum.ToOneByDestination)
				{
					return true;
				}
				foreach (IEntity entity in association.GetSources())
				{
					list.AddRange(entity.GetIdentifiers());
				}
				View view = new View(association);
				string relatedSpecificFinderName = view.RelatedSpecificFinderName;
				ITypeDescriptor typeDescriptor;
				if (!string.IsNullOrEmpty(relatedSpecificFinderName))
				{
					IMethodInstance methodInstance = association.GetDestination().GetMethodInstance(relatedSpecificFinderName, MethodInstanceType.SpecificFinder);
					typeDescriptor = methodInstance.GetReturnTypeDescriptor();
				}
				else
				{
					typeDescriptor = association.GetReturnTypeDescriptor();
				}
				ITypeDescriptorCollection typeDescriptorsWithIdentifiers = TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(typeDescriptor);
				IAssociationGroup associationGroup2 = association.AssociationGroup;
				foreach (ITypeDescriptor typeDescriptor2 in typeDescriptorsWithIdentifiers)
				{
					IIdentifier identifier = typeDescriptor2.GetIdentifier();
					if (typeDescriptor2.IsAssociationSet)
					{
						IAssociation association2 = typeDescriptor2.GetAssociation();
						if (association2.Id == association.Id || (associationGroup2 != null && association2.AssociationGroup != null && association2.AssociationGroup.Id == associationGroup2.Id))
						{
							list.Remove(identifier);
						}
					}
				}
				return list.Count == 0;
			}
		}

		// Token: 0x060206CF RID: 132815 RVA: 0x00B3A1DC File Offset: 0x00B383DC
		internal static bool DoesStoreFK(IAssociation association, IView viewToCheck)
		{
			AssociationInfo ai = new AssociationInfo(association);
			foreach (IField field in viewToCheck.Fields)
			{
				ITypeDescriptor typeDescriptor = field.TypeDescriptor;
				if (typeDescriptor.ContainsIdentifier)
				{
					ITypeDescriptorCollection typeDescriptorsRecursive = TypeDescriptorRuntime.Instance.GetTypeDescriptorsRecursive(typeDescriptor, (ITypeDescriptor tdToCheck) => tdToCheck.IsIdentifierSet && tdToCheck.IsAssociationSet && ai.IsSameAssociation(tdToCheck.GetAssociation()));
					if (typeDescriptorsRecursive.Count > 0)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060206D0 RID: 132816 RVA: 0x00B3A27C File Offset: 0x00B3847C
		internal static IAssociation GetRelatedAssociation(IAssociation association, MethodInstanceType targetType)
		{
			if (association.MethodInstanceType == targetType)
			{
				return association;
			}
			IAssociationGroup associationGroup = association.AssociationGroup;
			if (associationGroup == null)
			{
				return null;
			}
			if (targetType == MethodInstanceType.Associator)
			{
				return associationGroup.GetAssociator();
			}
			if (targetType == MethodInstanceType.Disassociator)
			{
				return associationGroup.GetDisassociator();
			}
			return null;
		}

		// Token: 0x060206D1 RID: 132817 RVA: 0x00B3A2BC File Offset: 0x00B384BC
		internal static HashCode GetCombinedHashCode(HashCode fieldsHash, IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> associationData)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(fieldsHash.ToString());
			foreach (Pair<AssociationInfo, IList<Pair<IEntity, Identity>>> pair in associationData)
			{
				stringBuilder.AppendFormat(" {0}:", pair.First.StorageName.Length);
				stringBuilder.Append(pair.First.StorageName);
				SortedList<string, Pair<IEntity, Identity>> sortedList = new SortedList<string, Pair<IEntity, Identity>>();
				foreach (Pair<IEntity, Identity> pair2 in pair.Second)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "{0}:{1}{2}:{3}", new object[]
					{
						pair2.First.Namespace.Length,
						pair2.First.Namespace,
						pair2.First.Name.Length,
						pair2.First.Name
					});
					sortedList.Add(text, pair2);
				}
				foreach (Pair<IEntity, Identity> pair3 in sortedList.Values)
				{
					stringBuilder.AppendFormat("{0}:", pair3.First.Namespace.Length);
					stringBuilder.Append(pair3.First.Namespace);
					stringBuilder.AppendFormat("{0}:", pair3.First.Name.Length);
					stringBuilder.Append(pair3.First.Name);
					string text2 = pair3.Second.Serialize();
					stringBuilder.AppendFormat("{0}:", text2.Length);
					stringBuilder.Append(text2);
				}
			}
			HashAlgorithm hashAlgorithm = FieldValueHelpers.GetHashAlgorithm();
			return new HashCode(hashAlgorithm.ComputeHash(Encoding.Unicode.GetBytes(stringBuilder.ToString())));
		}

		// Token: 0x060206D2 RID: 132818 RVA: 0x00B3A530 File Offset: 0x00B38730
		internal static IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> GetCacheAssociations(IMetadataCatalog catalog, IFieldValueDictionary fieldValues, IDictionary<AssociationInfo, IDictionary<IEntity, string>> associationSerializedEIRDictionary)
		{
			IList<Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>> cacheAssociations = ModelHelper.GetCacheAssociations(fieldValues);
			int num = cacheAssociations.Count;
			if (associationSerializedEIRDictionary != null)
			{
				foreach (KeyValuePair<AssociationInfo, IDictionary<IEntity, string>> keyValuePair in associationSerializedEIRDictionary)
				{
					foreach (KeyValuePair<IEntity, string> keyValuePair2 in keyValuePair.Value)
					{
						IEntityInstance entityInstance = EntityInstanceReference.Deserialize(keyValuePair2.Value, catalog).Materialize(false);
						Pair<IEntity, Identity> pair = new Pair<IEntity, Identity>(entityInstance.Entity, entityInstance.GetIdentity());
						cacheAssociations.Add(new Pair<AssociationInfo, IList<Pair<IEntity, Identity>>>(keyValuePair.Key, new Pair<IEntity, Identity>[] { pair }));
					}
					for (int i = 0; i < num; i++)
					{
						if (cacheAssociations[i].First.Association.Id == keyValuePair.Key.Association.Id)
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
}
