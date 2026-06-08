using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Offlining;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic
{
	// Token: 0x02003688 RID: 13960
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class AssociationGroup : MetadataObject, IAssociationGroup, IMetadataObject, IMetadataStruct
	{
		// Token: 0x0602057D RID: 132477 RVA: 0x00B32392 File Offset: 0x00B30592
		internal AssociationGroup(string name, IEntity entity, IDynamicMetadataProvider provider, IMetadataCatalog catalog)
			: base(name, provider)
		{
			this.references = new List<AssociationGroup.AssociationReference>();
			this.catalog = catalog;
			this.destination = (IEntityReference)entity;
		}

		// Token: 0x0602057E RID: 132478 RVA: 0x00B323C8 File Offset: 0x00B305C8
		public IEntity GetDestination()
		{
			this.EnsureBindAll();
			return this.destination as IEntity;
		}

		// Token: 0x0602057F RID: 132479 RVA: 0x00B323E8 File Offset: 0x00B305E8
		public INamespacedEntityDictionaryDictionary GetSources()
		{
			this.EnsureBindAll();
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
							entity = unboundEntityReference.Bind(this.catalog);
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

		// Token: 0x06020580 RID: 132480 RVA: 0x00B324BC File Offset: 0x00B306BC
		public INamedAssociationDictionary GetNavigators()
		{
			return this.GetAssociations(MethodInstanceType.AssociationNavigator, false);
		}

		// Token: 0x06020581 RID: 132481 RVA: 0x00B324C7 File Offset: 0x00B306C7
		public INamedAssociationDictionary GetReverseNavigators()
		{
			return this.GetAssociations(MethodInstanceType.AssociationNavigator, true);
		}

		// Token: 0x06020582 RID: 132482 RVA: 0x00B324D2 File Offset: 0x00B306D2
		public IAssociation GetAssociator()
		{
			return this.TryGetFirstAssociation(MethodInstanceType.Associator, false);
		}

		// Token: 0x06020583 RID: 132483 RVA: 0x00B324DD File Offset: 0x00B306DD
		public IAssociation GetDisassociator()
		{
			return this.TryGetFirstAssociation(MethodInstanceType.Disassociator, false);
		}

		// Token: 0x06020584 RID: 132484 RVA: 0x00B324E8 File Offset: 0x00B306E8
		public INamedAssociationDictionary GetBulkNavigators()
		{
			return this.GetAssociations(MethodInstanceType.BulkAssociationNavigator, false);
		}

		// Token: 0x06020585 RID: 132485 RVA: 0x00B324F3 File Offset: 0x00B306F3
		public INamedAssociationDictionary GetReverseBulkNavigators()
		{
			return this.GetAssociations(MethodInstanceType.BulkAssociationNavigator, true);
		}

		// Token: 0x06020586 RID: 132486 RVA: 0x00B32500 File Offset: 0x00B30700
		public IAssociation GetBulkAssociatedIdEnumerator(IEntity source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (this.bulkAssociatedIdEnumerators == null)
			{
				this.CreateBulkAssociatedIdEnumeratorDictionary();
			}
			if (this.bulkAssociatedIdEnumerators.Contains(source.Id))
			{
				return (IAssociation)this.bulkAssociatedIdEnumerators[source.Id];
			}
			foreach (IEntityReference entityReference in this.sources)
			{
				if (entityReference.Name == source.Name && entityReference.Namespace == source.Namespace)
				{
					throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_EntityDoesNotHaveAssociatedIdEnumerator"), new object[]
					{
						source.Name,
						source.Namespace,
						base.Name,
						this.destination.Name,
						this.destination.Namespace
					}));
				}
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_EntityDoesNotBelongToThisGroup"), new object[]
			{
				source.Name,
				source.Namespace,
				base.Name,
				this.destination.Name,
				this.destination.Namespace
			}));
		}

		// Token: 0x06020587 RID: 132487 RVA: 0x00B32680 File Offset: 0x00B30880
		public IAssociation GetReverseBulkAssociatedIdEnumerator()
		{
			return this.TryGetFirstAssociation(MethodInstanceType.BulkAssociatedIdEnumerator, true);
		}

		// Token: 0x06020588 RID: 132488 RVA: 0x00B3268C File Offset: 0x00B3088C
		public bool IsReverse(IAssociation association)
		{
			if (association == null)
			{
				throw new ArgumentNullException("association");
			}
			this.EnsureBindAll();
			foreach (AssociationGroup.AssociationReference associationReference in this.references)
			{
				if (associationReference.Association.Id == association.Id)
				{
					return associationReference.Reverse;
				}
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_AssociationDoesNotBelongToThisGroup"), new object[]
			{
				association.Name,
				association.GetMethod().GetDataClass().Name,
				association.GetMethod().GetDataClass().Namespace,
				base.Name,
				this.destination.Name,
				this.destination.Namespace
			}));
		}

		// Token: 0x1700A594 RID: 42388
		// (get) Token: 0x06020589 RID: 132489 RVA: 0x00B32784 File Offset: 0x00B30984
		public bool IsBound
		{
			get
			{
				foreach (AssociationGroup.AssociationReference associationReference in this.references)
				{
					if (associationReference.Association != null)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x1700A595 RID: 42389
		// (get) Token: 0x0602058A RID: 132490 RVA: 0x00B327DC File Offset: 0x00B309DC
		public IEntityReference DestinationReference
		{
			get
			{
				return this.destination;
			}
		}

		// Token: 0x1700A596 RID: 42390
		// (get) Token: 0x0602058B RID: 132491 RVA: 0x00B327E4 File Offset: 0x00B309E4
		public IEntityReferenceCollection SourceReferences
		{
			get
			{
				return this.sources;
			}
		}

		// Token: 0x0602058C RID: 132492 RVA: 0x00B327EC File Offset: 0x00B309EC
		internal void AddReference(string entityName, string entityNamespace, string associationName, bool reverse)
		{
			this.references.Add(new AssociationGroup.AssociationReference(entityName, entityNamespace, associationName, reverse));
		}

		// Token: 0x0602058D RID: 132493 RVA: 0x00B32804 File Offset: 0x00B30A04
		internal void EnsureBindAll()
		{
			if (!this.bound)
			{
				bool flag = true;
				bool flag2 = false;
				bool flag3 = false;
				lock (this.syncRoot)
				{
					foreach (AssociationGroup.AssociationReference associationReference in this.references)
					{
						associationReference.EnsureBinding(this.catalog);
						IAssociation association = associationReference.Association;
						if (association == null)
						{
							flag = false;
						}
						else
						{
							Association association2 = association as Association;
							if (association2.AssociationGroupInternal != null)
							{
								AssociationGroup associationGroup = association2.AssociationGroupInternal as AssociationGroup;
								if (associationGroup.Id != base.Id)
								{
									throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_AssociationCanBeInOnlyOneGroup"), new object[]
									{
										association.Name,
										association.GetMethod().GetDataClass().Namespace,
										association.GetMethod().GetDataClass().Name,
										base.Name,
										this.destination.Namespace,
										this.destination.Name,
										association2.AssociationGroupInternal.Name,
										associationGroup.destination.Namespace,
										associationGroup.destination.Name
									}));
								}
							}
							association2.AssociationGroup = this;
							this.TypeValidations(ref flag2, ref flag3, associationReference, association);
							if (this.sources == null)
							{
								IEntityReference entityReference;
								EntityReferenceCollection entityReferenceCollection;
								if (!associationReference.Reverse)
								{
									entityReference = association.DestinationReference;
									entityReferenceCollection = new EntityReferenceCollection(association.SourceReferences);
								}
								else
								{
									IEnumerator<IEntityReference> enumerator2 = association.SourceReferences.GetEnumerator();
									enumerator2.MoveNext();
									entityReference = enumerator2.Current;
									if (enumerator2.MoveNext())
									{
										throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_MultiSourceCannotBeReverse"), new object[]
										{
											association.Name,
											association.GetMethod().GetDataClass().Namespace,
											association.GetMethod().GetDataClass().Name,
											base.Name,
											entityReference.Namespace,
											entityReference.Name,
											association.GetSources().EntityCount
										}));
									}
									IEntityReference destinationReference = association.DestinationReference;
									entityReferenceCollection = new EntityReferenceCollection { destinationReference };
								}
								if (this.destination.Name != entityReference.Name || this.destination.Namespace != entityReference.Namespace)
								{
									throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_MustBeOnDestination"), new object[]
									{
										association.Name,
										association.GetMethod().GetDataClass().Namespace,
										association.GetMethod().GetDataClass().Name,
										base.Name,
										entityReference.Namespace,
										entityReference.Name,
										this.destination.Namespace,
										this.destination.Name,
										association.GetSources().EntityCount
									}));
								}
								this.sources = entityReferenceCollection;
							}
							else
							{
								IEntityReference entityReference2;
								IList<IEntityReference> list;
								if (associationReference.Reverse)
								{
									IEnumerator<IEntityReference> enumerator3 = association.SourceReferences.GetEnumerator();
									enumerator3.MoveNext();
									entityReference2 = enumerator3.Current;
									if (enumerator3.MoveNext())
									{
										throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_MultiSourceCannotBeReverse"), new object[]
										{
											association.Name,
											association.GetMethod().GetDataClass().Namespace,
											association.GetMethod().GetDataClass().Name,
											base.Name,
											this.destination.Namespace,
											this.destination.Name,
											association.GetSources().EntityCount
										}));
									}
									IEntityReference destinationReference2 = association.DestinationReference;
									list = new List<IEntityReference> { destinationReference2 };
								}
								else
								{
									entityReference2 = association.DestinationReference;
									list = new List<IEntityReference>(association.SourceReferences);
								}
								if (entityReference2.Name != this.destination.Name || entityReference2.Namespace != this.destination.Namespace)
								{
									throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_ReferenceDestinationMismatch"), new object[]
									{
										association.Name,
										association.GetMethod().GetDataClass().Namespace,
										association.GetMethod().GetDataClass().Name,
										entityReference2.Namespace,
										entityReference2.Name,
										base.Name,
										this.destination.Namespace,
										this.destination.Name
									}));
								}
								if (list.Count != this.sources.Count)
								{
									throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_ReferenceSourceMismatch"), new object[]
									{
										association.Name,
										association.GetMethod().GetDataClass().Namespace,
										association.GetMethod().GetDataClass().Name,
										base.Name,
										this.destination.Namespace,
										this.destination.Name
									}));
								}
								foreach (IEntityReference entityReference3 in list)
								{
									if (!this.sources.Contains(entityReference3))
									{
										throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_ReferenceSourceMismatch"), new object[]
										{
											association.Name,
											association.GetMethod().GetDataClass().Namespace,
											association.GetMethod().GetDataClass().Name,
											base.Name,
											this.destination.Namespace,
											this.destination.Name
										}));
									}
								}
							}
						}
					}
				}
				this.bound = flag;
				this.VerifyFKStatus();
			}
		}

		// Token: 0x0602058E RID: 132494 RVA: 0x00B32F2C File Offset: 0x00B3112C
		private void VerifyFKStatus()
		{
			bool? flag = null;
			bool? flag2 = null;
			foreach (AssociationGroup.AssociationReference associationReference in this.references)
			{
				if (associationReference.Association != null && associationReference.Association.IsBound)
				{
					bool flag3 = ModelHelper.DoesAssociationDestinationHaveFK(associationReference.Association);
					if (associationReference.Reverse)
					{
						if (flag2 == null)
						{
							flag2 = new bool?(flag3);
						}
						else if (flag2 != flag3)
						{
							throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_FKMismatch"), new object[]
							{
								associationReference.Association.Name,
								associationReference.Association.GetMethod().GetDataClass().Namespace,
								associationReference.Association.GetMethod().GetDataClass().Name,
								base.Name,
								this.destination.Namespace,
								this.destination.Name
							}));
						}
					}
					else if (flag == null)
					{
						flag = new bool?(flag3);
					}
					else if (flag != flag3)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_FKMismatch"), new object[]
						{
							associationReference.Association.Name,
							associationReference.Association.GetMethod().GetDataClass().Namespace,
							associationReference.Association.GetMethod().GetDataClass().Name,
							base.Name,
							this.destination.Namespace,
							this.destination.Name
						}));
					}
				}
			}
		}

		// Token: 0x0602058F RID: 132495 RVA: 0x00B33160 File Offset: 0x00B31360
		private void TypeValidations(ref bool hasAssociator, ref bool hasDisassociator, AssociationGroup.AssociationReference ar, IAssociation association)
		{
			if (association.MethodInstanceType == MethodInstanceType.Associator)
			{
				if (hasAssociator)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_ThereCanBeSingleOfMethodInstanceType"), new object[]
					{
						MethodInstanceType.Associator,
						base.Name,
						this.destination.Namespace,
						this.destination.Name,
						association.Name,
						association.GetMethod().GetDataClass().Namespace,
						association.GetMethod().GetDataClass().Name
					}));
				}
				hasAssociator = true;
			}
			if (association.MethodInstanceType == MethodInstanceType.Disassociator)
			{
				if (hasDisassociator)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_ThereCanBeSingleOfMethodInstanceType"), new object[]
					{
						MethodInstanceType.Disassociator,
						base.Name,
						this.destination.Namespace,
						this.destination.Name,
						association.Name,
						association.GetMethod().GetDataClass().Namespace,
						association.GetMethod().GetDataClass().Name
					}));
				}
				hasDisassociator = true;
			}
			if (ar.Reverse && association.MethodInstanceType != MethodInstanceType.AssociationNavigator && association.MethodInstanceType != MethodInstanceType.BulkAssociatedIdEnumerator && association.MethodInstanceType != MethodInstanceType.BulkAssociationNavigator)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_StereotypeCannotBeReverse"), new object[]
				{
					association.Name,
					association.GetMethod().GetDataClass().Namespace,
					association.GetMethod().GetDataClass().Name,
					association.MethodInstanceType,
					base.Name,
					this.destination.Namespace,
					this.destination.Name
				}));
			}
		}

		// Token: 0x06020590 RID: 132496 RVA: 0x00B33370 File Offset: 0x00B31570
		private INamedAssociationDictionary GetAssociations(MethodInstanceType type, bool reverse)
		{
			this.EnsureBindAll();
			NamedAssociationDictionary namedAssociationDictionary = new NamedAssociationDictionary();
			foreach (AssociationGroup.AssociationReference associationReference in this.references)
			{
				IAssociation association = associationReference.Association;
				if (association != null && association.MethodInstanceType == type && associationReference.Reverse == reverse)
				{
					namedAssociationDictionary.Set(association.Name, association);
				}
			}
			return namedAssociationDictionary;
		}

		// Token: 0x06020591 RID: 132497 RVA: 0x00B333EC File Offset: 0x00B315EC
		private IAssociation TryGetFirstAssociation(MethodInstanceType type, bool reverse)
		{
			this.EnsureBindAll();
			foreach (AssociationGroup.AssociationReference associationReference in this.references)
			{
				IAssociation association = associationReference.Association;
				if (association != null && association.MethodInstanceType == type && associationReference.Reverse == reverse)
				{
					return association;
				}
			}
			return null;
		}

		// Token: 0x06020592 RID: 132498 RVA: 0x00B3345C File Offset: 0x00B3165C
		private void CreateBulkAssociatedIdEnumeratorDictionary()
		{
			this.bulkAssociatedIdEnumerators = new HybridDictionary();
			INamedAssociationDictionary associations = this.GetAssociations(MethodInstanceType.BulkAssociatedIdEnumerator, false);
			if (this.sources.Count == 1)
			{
				if (associations.Count == 1)
				{
					IEntityReference entityReference = this.sources[0];
					IEntity entity = entityReference as IEntity;
					if (entity == null)
					{
						UnboundEntityReference unboundEntityReference = entityReference as UnboundEntityReference;
						if (unboundEntityReference.TryBind(this.catalog, out entity))
						{
							this.sources[0] = (IEntityReference)entity;
						}
					}
					if (entity != null)
					{
						this.bulkAssociatedIdEnumerators.Add(entity.Id, associations[0].Value);
						return;
					}
				}
			}
			else
			{
				foreach (IAssociation association in associations.Values)
				{
					foreach (IParameter parameter in association.GetMethod().GetParameters())
					{
						if (parameter.Direction != DirectionType.Out && parameter.Direction != DirectionType.Return)
						{
							ITypeDescriptor typeDescriptor = parameter.GetRootTypeDescriptor();
							if (typeDescriptor.ContainsIdentifier)
							{
								using (IEnumerator<ITypeDescriptor> enumerator3 = TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(typeDescriptor).GetEnumerator())
								{
									if (enumerator3.MoveNext())
									{
										ITypeDescriptor typeDescriptor2 = enumerator3.Current;
										typeDescriptor = typeDescriptor2;
									}
								}
								this.bulkAssociatedIdEnumerators.Add(typeDescriptor.GetIdentifier().GetEntity().Id, association);
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x06020593 RID: 132499 RVA: 0x00B336A0 File Offset: 0x00B318A0
		internal static AssociationGroup ReadXml(XmlReader xmlReader, ParseContext parseContext, Entity entity, PackageContents packageContents, IMetadataCatalog metadataCatalog)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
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
			return AssociationGroupParser.ReadXml<AssociationGroup>(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached)
			{
				AssociationGroup associationGroup2 = new AssociationGroup(name, entity, null, metadataCatalog);
				associationGroup2.SetDefaultDisplayName((displayName != null) ? displayName : name);
				return associationGroup2;
			}, delegate(AssociationGroup groupToAdd, string entityName, string entityNamespace, string associationName, bool reverse)
			{
				groupToAdd.AddReference(entityName, entityNamespace, associationName, reverse);
				return groupToAdd;
			}, delegate(out string entityName, out string entityNamespace)
			{
				entityName = entity.Name;
				entityNamespace = entity.Namespace;
			}, delegate(AssociationGroup associationGroup)
			{
				associationGroup.ReadResources(xmlReader, parseContext, packageContents);
			});
		}

		// Token: 0x06020594 RID: 132500 RVA: 0x00B337E8 File Offset: 0x00B319E8
		internal static AssociationGroup MergeXml(XmlReader xmlReader, ParseContext parseContext, Entity entity, PackageContents packageContents, IMetadataCatalog metadataCatalog)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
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
			return AssociationGroupParser.MergeXml<AssociationGroup>(xmlReader, parseContext, (string name) => entity.GetAssociationGroups()[name] as AssociationGroup, delegate(AssociationGroup associationGroup)
			{
				associationGroup.ReadResources(xmlReader, parseContext, packageContents);
			}, packageContents);
		}

		// Token: 0x0401A873 RID: 108659
		private IList<AssociationGroup.AssociationReference> references;

		// Token: 0x0401A874 RID: 108660
		private IMetadataCatalog catalog;

		// Token: 0x0401A875 RID: 108661
		private bool bound;

		// Token: 0x0401A876 RID: 108662
		private HybridDictionary bulkAssociatedIdEnumerators;

		// Token: 0x0401A877 RID: 108663
		private IEntityReference destination;

		// Token: 0x0401A878 RID: 108664
		private EntityReferenceCollection sources;

		// Token: 0x0401A879 RID: 108665
		private object syncRoot = new object();

		// Token: 0x02003689 RID: 13961
		private class AssociationReference
		{
			// Token: 0x06020596 RID: 132502 RVA: 0x00B338B3 File Offset: 0x00B31AB3
			public AssociationReference(string entityName, string entityNamespace, string associationName, bool reverse)
			{
				this.entityName = entityName;
				this.entityNamespace = entityNamespace;
				this.associationName = associationName;
				this.reverse = reverse;
			}

			// Token: 0x06020597 RID: 132503 RVA: 0x00B338D8 File Offset: 0x00B31AD8
			public void EnsureBinding(IMetadataCatalog catalog)
			{
				if (this.association == null)
				{
					IEntity entity = null;
					INamedEntityDictionary entities = catalog.GetEntities(this.entityNamespace, this.entityName.Replace("\\", "\\\\").Replace("*", "\\*"));
					if (entities.Count == 1)
					{
						entity = entities[0].Value;
					}
					if (entity != null)
					{
						this.association = entity.GetMethodInstances()[this.associationName] as IAssociation;
						if (this.association == null)
						{
							throw new MetadataObjectNotFoundException(typeof(IAssociation), this.associationName, ExceptionHelper.Instance);
						}
						this.entityName = null;
						this.entityNamespace = null;
						this.associationName = null;
					}
				}
			}

			// Token: 0x1700A597 RID: 42391
			// (get) Token: 0x06020598 RID: 132504 RVA: 0x00B33993 File Offset: 0x00B31B93
			public IAssociation Association
			{
				get
				{
					return this.association;
				}
			}

			// Token: 0x1700A598 RID: 42392
			// (get) Token: 0x06020599 RID: 132505 RVA: 0x00B3399B File Offset: 0x00B31B9B
			public bool Reverse
			{
				get
				{
					return this.reverse;
				}
			}

			// Token: 0x0401A87B RID: 108667
			private IAssociation association;

			// Token: 0x0401A87C RID: 108668
			private string entityName;

			// Token: 0x0401A87D RID: 108669
			private string entityNamespace;

			// Token: 0x0401A87E RID: 108670
			private string associationName;

			// Token: 0x0401A87F RID: 108671
			private bool reverse;
		}
	}
}
