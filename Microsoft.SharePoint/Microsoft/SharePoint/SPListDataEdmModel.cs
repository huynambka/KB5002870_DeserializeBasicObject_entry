using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Annotations;
using Microsoft.Data.Edm.Library;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Rest;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020014F1 RID: 5361
	internal class SPListDataEdmModel : IEdmModel, IEdmElement
	{
		// Token: 0x0600D9A4 RID: 55716 RVA: 0x00553E93 File Offset: 0x00552093
		public SPListDataEdmModel(ProxyContext proxyContext, EdmModelUsage usage, object target)
		{
			this.m_proxyContext = proxyContext;
			this.m_edmModelUsage = usage;
			this.m_target = target;
		}

		// Token: 0x0600D9A5 RID: 55717 RVA: 0x00553EB0 File Offset: 0x005520B0
		internal IEnumerable<TypeInformation> GetTypes()
		{
			this.EnsureInit();
			return this.m_typeNameToTypeInformationMap.Values;
		}

		// Token: 0x170042F4 RID: 17140
		// (get) Token: 0x0600D9A6 RID: 55718 RVA: 0x00553EC3 File Offset: 0x005520C3
		public IEdmDirectValueAnnotationsManager DirectValueAnnotationsManager
		{
			get
			{
				this.EnsureInit();
				return this.m_model.DirectValueAnnotationsManager;
			}
		}

		// Token: 0x0600D9A7 RID: 55719 RVA: 0x00553ED6 File Offset: 0x005520D6
		public IEdmEntityContainer FindDeclaredEntityContainer(string name)
		{
			if (name == "SP.ListData" || name == "ListData")
			{
				this.EnsureInit();
				return this.m_model.FindDeclaredEntityContainer(name);
			}
			return null;
		}

		// Token: 0x0600D9A8 RID: 55720 RVA: 0x00553F06 File Offset: 0x00552106
		public IEnumerable<IEdmFunction> FindDeclaredFunctions(string qualifiedName)
		{
			return Enumerable.Empty<IEdmFunction>();
		}

		// Token: 0x0600D9A9 RID: 55721 RVA: 0x00553F0D File Offset: 0x0055210D
		public IEdmSchemaType FindDeclaredType(string qualifiedName)
		{
			if (qualifiedName != null && qualifiedName.StartsWith("SP.Data", StringComparison.Ordinal))
			{
				this.EnsureInit();
				return this.m_model.FindDeclaredType(qualifiedName);
			}
			return null;
		}

		// Token: 0x0600D9AA RID: 55722 RVA: 0x00553F34 File Offset: 0x00552134
		public IEnumerable<IEdmStructuredType> FindDirectlyDerivedTypes(IEdmStructuredType baseType)
		{
			return Enumerable.Empty<IEdmStructuredType>();
		}

		// Token: 0x170042F5 RID: 17141
		// (get) Token: 0x0600D9AB RID: 55723 RVA: 0x00553F3B File Offset: 0x0055213B
		public IEnumerable<IEdmSchemaElement> SchemaElements
		{
			get
			{
				this.EnsureInit();
				return this.m_model.SchemaElements;
			}
		}

		// Token: 0x170042F6 RID: 17142
		// (get) Token: 0x0600D9AC RID: 55724 RVA: 0x00553F4E File Offset: 0x0055214E
		public IEnumerable<IEdmModel> ReferencedModels
		{
			get
			{
				return Enumerable.Empty<IEdmModel>();
			}
		}

		// Token: 0x170042F7 RID: 17143
		// (get) Token: 0x0600D9AD RID: 55725 RVA: 0x00553F55 File Offset: 0x00552155
		public IEnumerable<IEdmVocabularyAnnotation> VocabularyAnnotations
		{
			get
			{
				return Enumerable.Empty<IEdmVocabularyAnnotation>();
			}
		}

		// Token: 0x0600D9AE RID: 55726 RVA: 0x00553F5C File Offset: 0x0055215C
		public IEnumerable<IEdmVocabularyAnnotation> FindDeclaredVocabularyAnnotations(IEdmVocabularyAnnotatable element)
		{
			return Enumerable.Empty<IEdmVocabularyAnnotation>();
		}

		// Token: 0x0600D9AF RID: 55727 RVA: 0x00553F63 File Offset: 0x00552163
		public IEdmValueTerm FindDeclaredValueTerm(string qualifiedName)
		{
			return null;
		}

		// Token: 0x0600D9B0 RID: 55728 RVA: 0x00553F68 File Offset: 0x00552168
		private void EnsureInit()
		{
			if (this.m_typeNameToListMap == null)
			{
				this.m_typeNameToListMap = new Dictionary<string, SPList>(StringComparer.OrdinalIgnoreCase);
				this.m_listIdToListMap = new Dictionary<Guid, SPList>();
				this.m_typeNameToEntityTypeMap = new Dictionary<string, EdmEntityType>(StringComparer.OrdinalIgnoreCase);
				this.m_typeNameToTypeInformationMap = new Dictionary<string, TypeInformation>(StringComparer.OrdinalIgnoreCase);
				this.m_model = new EdmModel();
				if (this.m_edmModelUsage == EdmModelUsage.Default && this.m_target != null)
				{
					SPListItemEntityCollection splistItemEntityCollection = this.m_target as SPListItemEntityCollection;
					if (splistItemEntityCollection != null)
					{
						this.m_list = splistItemEntityCollection.List;
					}
					SPListItem splistItem = this.m_target as SPListItem;
					if (splistItem != null)
					{
						this.m_list = splistItem.ParentList;
					}
				}
				if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.DoesUserHavePermissions(SPBasePermissions.Open))
				{
					SPList splist = null;
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						try
						{
							foreach (object obj in SPContext.Current.Web.Lists)
							{
								SPList splist2 = (SPList)obj;
								string listItemEntityTypeName = SPListItemEntityMetadata.GetListItemEntityTypeName(splist2);
								this.m_typeNameToListMap[listItemEntityTypeName] = splist2;
								if (splist2.IsUserInformationList)
								{
									splist = splist2;
								}
								this.m_listIdToListMap[splist2.ID] = splist2;
							}
						}
						catch (UnauthorizedAccessException ex)
						{
							ULS.SendTraceTag(2365444U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "Cannot get list collection. Exception={0}", new object[] { ex.ToString() });
						}
					}
					if (splist == null && SPContext.Current.Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
					{
						splist = SPContext.Current.Web.SiteUserInfoList;
						string listItemEntityTypeName2 = SPListItemEntityMetadata.GetListItemEntityTypeName(splist);
						this.m_typeNameToListMap[listItemEntityTypeName2] = splist;
						this.m_listIdToListMap[splist.ID] = splist;
					}
				}
				if (this.m_list == null)
				{
					this.InitEdmModelForAllLists();
					return;
				}
				this.InitEdmModelForOneList();
			}
		}

		// Token: 0x0600D9B1 RID: 55729 RVA: 0x00554194 File Offset: 0x00552394
		private void InitEdmModelForAllLists()
		{
			List<string> list = new List<string>(this.m_typeNameToListMap.Keys);
			foreach (string text in list)
			{
				try
				{
					this.GetResourceType(text, true);
				}
				catch (Exception ex)
				{
					if (SPUtility.FIsFatalException(ex))
					{
						throw;
					}
					ULS.SendTraceTag(2433545U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "Cannot get resource type for the type {0}. The list may not be accessible or corrupted. Ignore error and continue. Exception Detail: {1}", new object[]
					{
						text,
						ex.ToString()
					});
				}
			}
			foreach (EdmEntityType edmEntityType in this.m_typeNameToEntityTypeMap.Values)
			{
				this.m_model.AddElement(edmEntityType);
			}
			if (this.m_typeNameToEntityTypeMap.Count > 0)
			{
				EdmEntityContainer edmEntityContainer = new EdmEntityContainer("SP", "ListData");
				Dictionary<string, EdmEntitySet> dictionary = new Dictionary<string, EdmEntitySet>();
				foreach (string text2 in this.m_typeNameToEntityTypeMap.Keys)
				{
					string entitySetNameFromListItemEntityTypeName = SPListItemEntityMetadata.GetEntitySetNameFromListItemEntityTypeName(text2);
					EdmEntitySet edmEntitySet = new EdmEntitySet(edmEntityContainer, entitySetNameFromListItemEntityTypeName, this.m_typeNameToEntityTypeMap[text2]);
					dictionary[text2] = edmEntitySet;
					edmEntityContainer.AddElement(edmEntitySet);
				}
				foreach (string text3 in this.m_typeNameToEntityTypeMap.Keys)
				{
					EdmEntitySet edmEntitySet2 = dictionary[text3];
					EdmEntityType edmEntityType2 = this.m_typeNameToEntityTypeMap[text3];
					foreach (IEdmNavigationProperty edmNavigationProperty in edmEntityType2.DeclaredNavigationProperties())
					{
						string name = edmNavigationProperty.ToEntityType().Name;
						EdmEntitySet edmEntitySet3 = dictionary[name];
						edmEntitySet2.AddNavigationTarget(edmNavigationProperty, edmEntitySet3);
					}
				}
				this.m_model.AddElement(edmEntityContainer);
			}
		}

		// Token: 0x0600D9B2 RID: 55730 RVA: 0x005543F8 File Offset: 0x005525F8
		private void InitEdmModelForOneList()
		{
			this.m_listIdToListMap[this.m_list.ID] = this.m_list;
			string listItemEntityTypeName = SPListItemEntityMetadata.GetListItemEntityTypeName(this.m_list);
			this.m_typeNameToListMap[listItemEntityTypeName] = this.m_list;
			this.GetResourceType(listItemEntityTypeName, false);
			foreach (EdmEntityType edmEntityType in this.m_typeNameToEntityTypeMap.Values)
			{
				this.m_model.AddElement(edmEntityType);
			}
		}

		// Token: 0x0600D9B3 RID: 55731 RVA: 0x00554498 File Offset: 0x00552698
		private EdmEntityType GetResourceType(string typeName, bool useStrongTypedLookupField)
		{
			EdmEntityType edmEntityType;
			if (this.m_typeNameToEntityTypeMap.TryGetValue(typeName, out edmEntityType))
			{
				return edmEntityType;
			}
			SPList splist;
			if (!this.m_typeNameToListMap.TryGetValue(typeName, out splist))
			{
				ULS.SendTraceTag(2365445U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "The requested type {0} does not exists in the current web.", new object[] { typeName });
				throw new ArgumentOutOfRangeException("typeName");
			}
			SPListItemEntityMetadata splistItemEntityMetadata = new SPListItemEntityMetadata(splist);
			IEdmType edmType;
			if (!EdmModelProvider.TryResolveResourceTypeFromDefaultProvider(this.m_proxyContext, typeof(SPListItem), out edmType) || edmType == null)
			{
				ULS.SendTraceTag(2402499U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "Cannot find EdmType for SPListItem.");
				throw new InvalidOperationException();
			}
			IEdmEntityType edmEntityType2 = (IEdmEntityType)edmType;
			edmEntityType = new EdmEntityType("SP.Data", typeName, edmEntityType2);
			TypeInformation typeInformation = new TypeInformation();
			typeInformation.IsValueObject = false;
			typeInformation.BaseTypeFullName = "SP.ListItem";
			typeInformation.FullName = "SP.Data." + typeName;
			this.m_typeNameToEntityTypeMap[typeName] = edmEntityType;
			this.m_typeNameToTypeInformationMap[typeName] = typeInformation;
			List<IEdmStructuralProperty> list = new List<IEdmStructuralProperty>();
			foreach (SPListItemEntityScalarPropertyInfo splistItemEntityScalarPropertyInfo in splistItemEntityMetadata.ScalarFieldPropInfos)
			{
				if (edmEntityType2.FindProperty(splistItemEntityScalarPropertyInfo.PropertyInfo.Name) == null)
				{
					IEdmType edmType3;
					if (splistItemEntityScalarPropertyInfo.PropertyInfo.PropertyODataType == ODataType.Primitive)
					{
						IEdmPrimitiveTypeReference edmPrimitiveTypeReference;
						if (!EdmTypeUtility.TryGetEdmPrimitiveTypeReference(splistItemEntityScalarPropertyInfo.PropertyInfo.PropertyType, out edmPrimitiveTypeReference))
						{
							ULS.SendTraceTag(2365446U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "Cannot get EDM type for {0}", new object[] { splistItemEntityScalarPropertyInfo.PropertyInfo.PropertyType.FullName });
							throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "REST_CannotHandleType", new object[] { splistItemEntityScalarPropertyInfo.PropertyInfo.PropertyType.FullName }));
						}
						EdmStructuralProperty edmStructuralProperty = edmEntityType.AddStructuralProperty(splistItemEntityScalarPropertyInfo.PropertyInfo.Name, edmPrimitiveTypeReference.PrimitiveKind(), true);
						if (splistItemEntityScalarPropertyInfo.PropertyInfo.Name == "ID")
						{
							list.Add(edmStructuralProperty);
						}
						splistItemEntityScalarPropertyInfo.PropertyInfo.PropertyTypeFullName = edmPrimitiveTypeReference.FullName();
						PropertyInformation propertyInformation = new PropertyInformation();
						propertyInformation.Name = splistItemEntityScalarPropertyInfo.PropertyInfo.Name;
						propertyInformation.PropertyType = splistItemEntityScalarPropertyInfo.PropertyInfo.PropertyType;
						if (propertyInformation.PropertyType.IsValueType)
						{
							propertyInformation.PropertyType = typeof(Nullable<>).MakeGenericType(new Type[] { propertyInformation.PropertyType });
						}
						typeInformation.Properties.Add(propertyInformation);
					}
					else if (splistItemEntityScalarPropertyInfo.PropertyInfo.PropertyODataType == ODataType.MultiValue)
					{
						IEdmTypeReference edmTypeReference = null;
						Type elementType = Microsoft.SharePoint.Utilities.ExpressionUtility.GetElementType(splistItemEntityScalarPropertyInfo.PropertyInfo.PropertyType);
						if (elementType == null)
						{
							ULS.SendTraceTag(2365447U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "Cannot handle type {0}", new object[] { splistItemEntityScalarPropertyInfo.PropertyInfo.PropertyType.FullName });
							throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "REST_CannotHandleType", new object[] { splistItemEntityScalarPropertyInfo.PropertyInfo.PropertyType.FullName }));
						}
						IEdmPrimitiveTypeReference edmPrimitiveTypeReference2 = null;
						IEdmType edmType2;
						if (EdmTypeUtility.TryGetEdmPrimitiveTypeReference(elementType, out edmPrimitiveTypeReference2))
						{
							edmTypeReference = edmPrimitiveTypeReference2;
						}
						else if (EdmModelProvider.TryResolveResourceTypeFromDefaultProvider(this.m_proxyContext, elementType, out edmType2) && edmType2.TypeKind == EdmTypeKind.Complex)
						{
							edmTypeReference = new EdmComplexTypeReference((IEdmComplexType)edmType2, true);
						}
						if (edmTypeReference == null)
						{
							ULS.SendTraceTag(2365448U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "Cannot get EDM type for {0}", new object[] { elementType.FullName });
							throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "REST_CannotHandleType", new object[] { elementType.FullName }));
						}
						EdmCollectionTypeReference edmCollectionTypeReference = new EdmCollectionTypeReference(new EdmCollectionType(edmTypeReference), true);
						edmEntityType.AddStructuralProperty(splistItemEntityScalarPropertyInfo.PropertyInfo.Name, edmCollectionTypeReference);
						splistItemEntityScalarPropertyInfo.PropertyInfo.PropertyTypeFullName = Utility.GetCollectionTypeName(edmTypeReference.FullName());
						typeInformation.Properties.Add(splistItemEntityScalarPropertyInfo.PropertyInfo);
					}
					else if (splistItemEntityScalarPropertyInfo.PropertyInfo.PropertyODataType == ODataType.ComplexType && RESTfulOperationContext.Current != null && EdmModelProvider.TryResolveResourceTypeFromDefaultProvider(this.m_proxyContext, splistItemEntityScalarPropertyInfo.PropertyInfo.PropertyType, out edmType3))
					{
						IEdmComplexType edmComplexType = edmType3 as IEdmComplexType;
						edmEntityType.AddStructuralProperty(splistItemEntityScalarPropertyInfo.PropertyInfo.Name, new EdmComplexTypeReference(edmComplexType, true));
						splistItemEntityScalarPropertyInfo.PropertyInfo.PropertyTypeFullName = edmComplexType.FullName();
						typeInformation.Properties.Add(splistItemEntityScalarPropertyInfo.PropertyInfo);
					}
				}
			}
			foreach (SPFieldLookup spfieldLookup in splistItemEntityMetadata.NavigationFields)
			{
				string entityPropertyName = SPListItemEntityMetadata.GetEntityPropertyName(spfieldLookup);
				if (edmEntityType2.FindProperty(entityPropertyName) == null)
				{
					SPList splist2 = null;
					Guid userInfoListId;
					if (spfieldLookup is SPFieldUser)
					{
						userInfoListId = SPContext.Current.Web.UserInfoListId;
					}
					else
					{
						userInfoListId = new Guid(spfieldLookup.LookupList);
					}
					if (this.m_listIdToListMap.TryGetValue(userInfoListId, out splist2))
					{
						string listItemEntityTypeName = SPListItemEntityMetadata.GetListItemEntityTypeName(splist2);
						if (!this.m_typeNameToListMap.ContainsKey(listItemEntityTypeName))
						{
							this.m_typeNameToListMap[listItemEntityTypeName] = splist;
						}
						IEdmEntityType edmEntityType3;
						if (useStrongTypedLookupField)
						{
							edmEntityType3 = this.GetResourceType(listItemEntityTypeName, useStrongTypedLookupField);
						}
						else
						{
							edmEntityType3 = edmEntityType2;
						}
						EdmNavigationPropertyInfo edmNavigationPropertyInfo = new EdmNavigationPropertyInfo();
						edmNavigationPropertyInfo.Target = edmEntityType3;
						edmNavigationPropertyInfo.Name = entityPropertyName;
						if (spfieldLookup.AllowMultipleValues)
						{
							edmNavigationPropertyInfo.TargetMultiplicity = EdmMultiplicity.Many;
						}
						else
						{
							edmNavigationPropertyInfo.TargetMultiplicity = EdmMultiplicity.ZeroOrOne;
						}
						edmEntityType.AddUnidirectionalNavigation(edmNavigationPropertyInfo);
						PropertyInformation propertyInformation2 = new PropertyInformation();
						propertyInformation2.Name = entityPropertyName;
						if (spfieldLookup.AllowMultipleValues)
						{
							propertyInformation2.PropertyTypeFullName = Utility.GetCollectionTypeName(edmEntityType3.FullName());
						}
						else
						{
							propertyInformation2.PropertyTypeFullName = edmEntityType3.FullName();
						}
						typeInformation.Properties.Add(propertyInformation2);
					}
					else
					{
						ULS.SendTraceTag(2365449U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Medium, "The target list of field {0}, {1}, does not exists in the current web or the current user does not have permissioin to see it. Skip it.", new object[] { spfieldLookup.Title, spfieldLookup.InternalName });
					}
				}
			}
			this.AddMembersFromBaseTypeInformation(typeInformation);
			return edmEntityType;
		}

		// Token: 0x0600D9B4 RID: 55732 RVA: 0x00554B44 File Offset: 0x00552D44
		private void AddMembersFromBaseTypeInformation(TypeInformation typeInformation)
		{
			TypeInformation typeInformation2;
			if (!EdmModelProvider.TryResolveTypeInformationFromDefaultProvider(this.m_proxyContext, typeof(SPListItem), out typeInformation2))
			{
				ULS.SendTraceTag(2365450U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Verbose, "Cannot get type information for {0}", new object[] { typeof(SPListItem) });
				throw new ClientServiceException();
			}
			using (IEnumerator<PropertyInformation> enumerator = typeInformation2.Properties.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					PropertyInformation propInfo = enumerator.Current;
					if (!propInfo.IsStatic)
					{
						if (!typeInformation.Properties.Any<PropertyInformation>((PropertyInformation p) => p.Name == propInfo.Name))
						{
							typeInformation.Properties.Add(propInfo);
						}
					}
				}
			}
			using (IEnumerator<MethodInformation> enumerator2 = typeInformation2.Methods.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					MethodInformation methodInfo = enumerator2.Current;
					if (!methodInfo.IsStatic)
					{
						if (!typeInformation.Methods.Any<MethodInformation>((MethodInformation m) => m.Name == methodInfo.Name))
						{
							typeInformation.Methods.Add(methodInfo);
						}
					}
				}
			}
		}

		// Token: 0x040089F5 RID: 35317
		private ProxyContext m_proxyContext;

		// Token: 0x040089F6 RID: 35318
		private EdmModelUsage m_edmModelUsage;

		// Token: 0x040089F7 RID: 35319
		private object m_target;

		// Token: 0x040089F8 RID: 35320
		private SPList m_list;

		// Token: 0x040089F9 RID: 35321
		private Dictionary<string, SPList> m_typeNameToListMap;

		// Token: 0x040089FA RID: 35322
		private Dictionary<Guid, SPList> m_listIdToListMap;

		// Token: 0x040089FB RID: 35323
		private Dictionary<string, EdmEntityType> m_typeNameToEntityTypeMap;

		// Token: 0x040089FC RID: 35324
		private Dictionary<string, TypeInformation> m_typeNameToTypeInformationMap;

		// Token: 0x040089FD RID: 35325
		private EdmModel m_model;
	}
}
