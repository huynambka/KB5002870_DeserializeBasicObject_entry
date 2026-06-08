using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic
{
	// Token: 0x02003687 RID: 13959
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal class Association : MethodInstance, IAssociation, IMethodInstance, IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct, IAssociationInternal, IAssociationReference
	{
		// Token: 0x0602056A RID: 132458 RVA: 0x00B315D4 File Offset: 0x00B2F7D4
		public Association(string name, IDynamicMetadataProvider provider, Method method, MethodInstanceType methodInstanceType, TypeDescriptor returnTypeDescriptor, IEntityReference[] sourceEntities, IEntityReference destinationEntity)
			: base(name, provider, methodInstanceType, method, returnTypeDescriptor, false)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if (sourceEntities == null)
			{
				throw new ArgumentNullException("sourceEntities");
			}
			if (sourceEntities.Length == 0)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Association_NSourceEntities"), "sourceEntities");
			}
			if (destinationEntity == null)
			{
				throw new ArgumentNullException("destinationEntity");
			}
			this.sources = new EntityReferenceCollection(sourceEntities);
			this.destination = destinationEntity;
		}

		// Token: 0x0602056B RID: 132459 RVA: 0x00B3165C File Offset: 0x00B2F85C
		public IEntity GetDestination()
		{
			IEntity entity = this.destination as IEntity;
			if (entity != null)
			{
				return entity;
			}
			lock (this.syncRoot)
			{
				UnboundEntityReference unboundEntityReference = this.destination as UnboundEntityReference;
				if (unboundEntityReference != null)
				{
					IEntity entity2 = unboundEntityReference.Bind(base.GetMethod().GetDataClass().Catalog);
					this.destination = (IEntityReference)entity2;
					return entity2;
				}
			}
			entity = this.destination as IEntity;
			if (entity != null)
			{
				return entity;
			}
			throw new InvalidProgramException();
		}

		// Token: 0x0602056C RID: 132460 RVA: 0x00B316FC File Offset: 0x00B2F8FC
		public INamespacedEntityDictionaryDictionary GetSources()
		{
			NamespacedEntityDictionaryDictionary namespacedEntityDictionaryDictionary = new NamespacedEntityDictionaryDictionary();
			int i = 0;
			for (i = 0; i < this.sources.Count; i++)
			{
				IEntityReference entityReference = this.sources[i];
				IEntity entity = entityReference as IEntity;
				if (entity == null)
				{
					lock (this.syncRoot)
					{
						entityReference = this.sources[i];
						UnboundEntityReference unboundEntityReference = entityReference as UnboundEntityReference;
						if (unboundEntityReference != null)
						{
							entity = unboundEntityReference.Bind(base.GetMethod().GetDataClass().Catalog);
							this.sources[i] = (IEntityReference)entity;
						}
						else
						{
							entity = entityReference as IEntity;
						}
					}
				}
				if (entity == null)
				{
					throw new InvalidProgramException();
				}
				namespacedEntityDictionaryDictionary.AddEntity(entity);
			}
			return namespacedEntityDictionaryDictionary;
		}

		// Token: 0x1700A58A RID: 42378
		// (get) Token: 0x0602056D RID: 132461 RVA: 0x00B317D4 File Offset: 0x00B2F9D4
		internal IAssociationGroup AssociationGroupInternal
		{
			get
			{
				return this.associationGroup;
			}
		}

		// Token: 0x1700A58B RID: 42379
		// (get) Token: 0x0602056E RID: 132462 RVA: 0x00B317DC File Offset: 0x00B2F9DC
		// (set) Token: 0x0602056F RID: 132463 RVA: 0x00B318E4 File Offset: 0x00B2FAE4
		public IAssociationGroup AssociationGroup
		{
			get
			{
				if (this.IsDestinationBound && this.associationGroup == null)
				{
					foreach (IAssociationGroup associationGroup in this.GetDestination().GetAssociationGroups().Values)
					{
						associationGroup.GetDestination();
					}
				}
				if (this.AreSourcesBound)
				{
					INamespacedEntityDictionaryDictionary namespacedEntityDictionaryDictionary = this.GetSources();
					if (namespacedEntityDictionaryDictionary.EntityCount == 1)
					{
						foreach (IEntity entity in namespacedEntityDictionaryDictionary)
						{
							foreach (IAssociationGroup associationGroup2 in entity.GetAssociationGroups().Values)
							{
								associationGroup2.GetDestination();
							}
						}
					}
				}
				return this.associationGroup;
			}
			internal set
			{
				this.associationGroup = value;
			}
		}

		// Token: 0x1700A58C RID: 42380
		// (get) Token: 0x06020570 RID: 132464 RVA: 0x00B318ED File Offset: 0x00B2FAED
		public bool IsBound
		{
			get
			{
				return this.IsDestinationBound && this.AreSourcesBound;
			}
		}

		// Token: 0x1700A58D RID: 42381
		// (get) Token: 0x06020571 RID: 132465 RVA: 0x00B31900 File Offset: 0x00B2FB00
		private bool IsDestinationBound
		{
			get
			{
				if (!(this.destination is IEntity))
				{
					lock (this.syncRoot)
					{
						UnboundEntityReference unboundEntityReference = this.destination as UnboundEntityReference;
						if (unboundEntityReference != null)
						{
							IEntity entity;
							if (!unboundEntityReference.TryBind(base.GetMethod().GetDataClass().Catalog, out entity))
							{
								return false;
							}
							this.destination = (IEntityReference)entity;
						}
					}
					return true;
				}
				return true;
			}
		}

		// Token: 0x1700A58E RID: 42382
		// (get) Token: 0x06020572 RID: 132466 RVA: 0x00B31988 File Offset: 0x00B2FB88
		private bool AreSourcesBound
		{
			get
			{
				bool flag = true;
				int i = 0;
				for (i = 0; i < this.sources.Count; i++)
				{
					IEntityReference entityReference = this.sources[i];
					if (!(entityReference is IEntity))
					{
						lock (this.syncRoot)
						{
							UnboundEntityReference unboundEntityReference = entityReference as UnboundEntityReference;
							if (unboundEntityReference != null)
							{
								IEntity entity;
								if (!unboundEntityReference.TryBind(base.GetMethod().GetDataClass().Catalog, out entity))
								{
									flag = false;
									break;
								}
								this.sources[i] = (IEntityReference)entity;
							}
						}
					}
				}
				return flag;
			}
		}

		// Token: 0x1700A58F RID: 42383
		// (get) Token: 0x06020573 RID: 132467 RVA: 0x00B31A38 File Offset: 0x00B2FC38
		public IEntityReference DestinationReference
		{
			get
			{
				return this.destination;
			}
		}

		// Token: 0x1700A590 RID: 42384
		// (get) Token: 0x06020574 RID: 132468 RVA: 0x00B31A40 File Offset: 0x00B2FC40
		public IEntityReferenceCollection SourceReferences
		{
			get
			{
				return this.sources;
			}
		}

		// Token: 0x06020575 RID: 132469 RVA: 0x00B31C40 File Offset: 0x00B2FE40
		internal new static Association ReadXml(XmlReader xmlReader, ParseContext parseContext, Method method, PackageContents packageContents, IMetadataCatalog metadataCatalog)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			return AssociationParser.ReadXml<Association, TypeDescriptor, Entity, IEntityReference, Parameter>(xmlReader, parseContext, packageContents, (string entityName, string entityNamespace) => new UnboundEntityReference(entityNamespace, entityName), delegate(string returnParameterName)
			{
				foreach (IParameter parameter in method.GetParameters())
				{
					if (parameter.Name.Equals(returnParameterName))
					{
						return (Parameter)parameter;
					}
				}
				return null;
			}, delegate(string returnTypeDescriptorName, Parameter returnParameter)
			{
				if (string.IsNullOrEmpty(returnTypeDescriptorName))
				{
					return (TypeDescriptor)returnParameter.GetRootTypeDescriptor();
				}
				if (returnTypeDescriptorName[0] != '\0')
				{
					ITypeDescriptor typeDescriptorByDotNotation = FieldValueHelpers.GetTypeDescriptorByDotNotation(returnParameter.GetRootTypeDescriptor(), returnTypeDescriptorName, null);
					return typeDescriptorByDotNotation as TypeDescriptor;
				}
				returnTypeDescriptorName = returnTypeDescriptorName.Substring(1);
				ITypeDescriptorCollection typeDescriptorsRecursive = ((ITypeDescriptorInternal)returnParameter.GetRootTypeDescriptor()).GetTypeDescriptorsRecursive((ITypeDescriptor td) => td.Name.Equals(returnTypeDescriptorName));
				if (typeDescriptorsRecursive.Count != 1)
				{
					throw new MetadataObjectNotFoundException(typeof(TypeDescriptor), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptorAdmin_NotFoundByNameAndLevel"), new object[] { "?", returnTypeDescriptorName }), ExceptionHelper.Instance);
				}
				return (TypeDescriptor)typeDescriptorsRecursive[0];
			}, delegate(string name, string displayName, bool isCached, MethodInstanceType miType, TypeDescriptor returnTypeDescriptor, IEntityReference destination, IEntityReference[] sources)
			{
				Association association = new Association(name, null, method, miType, returnTypeDescriptor, sources, destination);
				association.SetDefaultDisplayName((displayName != null) ? displayName : name);
				BdcEventBroker.Instance.NotifyDynamicMetadataObjectCreation(association.GetType(), association, parseContext, metadataCatalog);
				return association;
			}, delegate(Association association2, IDictionary locNames, IDictionary props, IAccessControlList acl)
			{
				Association.AppendLocalizedDisplayNamesPropertiesAndSecurity(association2, locNames, props, acl, parseContext);
			});
		}

		// Token: 0x06020576 RID: 132470 RVA: 0x00B31D78 File Offset: 0x00B2FF78
		internal new static Association MergeXml(XmlReader xmlReader, ParseContext parseContext, Method method, PackageContents packageContents, IMetadataCatalog metadataCatalog)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			return AssociationParser.MergeXml<Association>(xmlReader, parseContext, packageContents, (string name) => (Association)method.GetMethodInstances()[name], delegate(Association association)
			{
				association.ReadResources(xmlReader, parseContext, packageContents);
			});
		}

		// Token: 0x06020577 RID: 132471 RVA: 0x00B31E44 File Offset: 0x00B30044
		private static void AppendLocalizedDisplayNamesPropertiesAndSecurity(Association association, IDictionary readLocalizedNames, IDictionary readProperties, IAccessControlList acl, ParseContext context)
		{
			if (readLocalizedNames.Count > 0)
			{
				LocalizedNameDictionary localizedNameDictionary = association.GetLocalizedNames() as LocalizedNameDictionary;
				IDictionary<int, string> dictionary = new Dictionary<int, string>();
				foreach (KeyValuePair<int, string> keyValuePair in localizedNameDictionary)
				{
					dictionary[keyValuePair.Key] = keyValuePair.Value;
				}
				foreach (object obj in readLocalizedNames)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					if (dictionary.ContainsKey((int)dictionaryEntry.Key))
					{
						context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LocalizedNameCollectionAdmin_Exists"), new object[] { dictionaryEntry.Key, dictionaryEntry.Value }));
					}
					localizedNameDictionary.Set((int)dictionaryEntry.Key, (string)dictionaryEntry.Value);
				}
			}
			if (readProperties.Count > 0)
			{
				NamedPropertyDictionary namedPropertyDictionary = association.GetProperties() as NamedPropertyDictionary;
				IDictionary<string, object> dictionary2 = new Dictionary<string, object>();
				foreach (KeyValuePair<string, object> keyValuePair2 in namedPropertyDictionary)
				{
					dictionary2[keyValuePair2.Key] = keyValuePair2.Value;
				}
				if (namedPropertyDictionary.Count == 0)
				{
					namedPropertyDictionary = new NamedPropertyDictionary(dictionary2.Count);
					foreach (KeyValuePair<string, object> keyValuePair3 in association.GetProperties())
					{
						namedPropertyDictionary.Set(keyValuePair3.Key, keyValuePair3.Value);
					}
				}
				foreach (object obj2 in readProperties)
				{
					DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
					if (dictionary2.ContainsKey((string)dictionaryEntry2.Key))
					{
						context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_PropertyCollectionAdmin_Exists"), new object[]
						{
							dictionaryEntry2.Key,
							(dictionaryEntry2.Value != null) ? dictionaryEntry2.Value.ToString() : "null",
							association.Name
						}));
					}
					namedPropertyDictionary.Set((string)dictionaryEntry2.Key, dictionaryEntry2.Value);
				}
				association.SetProperties(namedPropertyDictionary);
			}
			if (acl != null)
			{
				association.SetAccessControlList(acl);
			}
		}

		// Token: 0x1700A591 RID: 42385
		// (get) Token: 0x06020578 RID: 132472 RVA: 0x00B32134 File Offset: 0x00B30334
		AssociationTypeEnum IAssociationInternal.AssociationType
		{
			get
			{
				if (this.associationType == null)
				{
					if (base.MethodInstanceType == MethodInstanceType.AssociationNavigator)
					{
						if (base.GetReturnTypeDescriptor().IsCollection)
						{
							this.associationType = new AssociationTypeEnum?(AssociationTypeEnum.ToMany);
						}
						else
						{
							bool? flag = null;
							foreach (IParameter parameter in base.GetMethod().GetParameters())
							{
								if (parameter.Direction != DirectionType.Out && parameter.Direction != DirectionType.Return)
								{
									ITypeDescriptorCollection typeDescriptorsWithIdentifiers = TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(parameter.GetRootTypeDescriptor());
									if (typeDescriptorsWithIdentifiers.Count != 0)
									{
										ITypeDescriptor typeDescriptor = typeDescriptorsWithIdentifiers[0];
										flag = new bool?(!typeDescriptor.IsAssociationSet);
										break;
									}
								}
							}
							if (flag.Value)
							{
								this.associationType = new AssociationTypeEnum?(AssociationTypeEnum.ToOneByDestination);
							}
							else
							{
								this.associationType = new AssociationTypeEnum?(AssociationTypeEnum.ToOneBySource);
							}
						}
					}
					else if (base.MethodInstanceType == MethodInstanceType.BulkAssociationNavigator)
					{
						if (this.AssociationGroup == null)
						{
							throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_BulkNavigatorAlone"), new object[]
							{
								base.Name,
								base.GetMethod().GetDataClass().Namespace,
								base.GetMethod().GetDataClass().Name
							}));
						}
						INamedAssociationDictionary namedAssociationDictionary;
						if (this.AssociationGroup.IsReverse(this))
						{
							namedAssociationDictionary = this.AssociationGroup.GetReverseNavigators();
						}
						else
						{
							namedAssociationDictionary = this.AssociationGroup.GetNavigators();
						}
						if (namedAssociationDictionary.Count == 0)
						{
							throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_BulkNavigatorAlone"), new object[]
							{
								base.Name,
								base.GetMethod().GetDataClass().Namespace,
								base.GetMethod().GetDataClass().Name
							}));
						}
						IAssociationInternal associationInternal = namedAssociationDictionary[0].Value as IAssociationInternal;
						this.associationType = new AssociationTypeEnum?(associationInternal.AssociationType);
					}
					else
					{
						this.associationType = new AssociationTypeEnum?(AssociationTypeEnum.ViewLess);
					}
				}
				return this.associationType.Value;
			}
		}

		// Token: 0x1700A592 RID: 42386
		// (get) Token: 0x06020579 RID: 132473 RVA: 0x00B32378 File Offset: 0x00B30578
		IEntityReference IAssociationReference.Entity
		{
			get
			{
				return (IEntityReference)base.GetMethod().GetDataClass();
			}
		}

		// Token: 0x1700A593 RID: 42387
		// (get) Token: 0x0602057A RID: 132474 RVA: 0x00B3238A File Offset: 0x00B3058A
		string IAssociationReference.Name
		{
			get
			{
				return base.Name;
			}
		}

		// Token: 0x0401A86C RID: 108652
		private EntityReferenceCollection sources;

		// Token: 0x0401A86D RID: 108653
		private IEntityReference destination;

		// Token: 0x0401A86E RID: 108654
		private IAssociationGroup associationGroup;

		// Token: 0x0401A86F RID: 108655
		private AssociationTypeEnum? associationType;

		// Token: 0x0401A870 RID: 108656
		private object syncRoot = new object();
	}
}
