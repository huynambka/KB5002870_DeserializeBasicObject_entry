using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic
{
	// Token: 0x0200368B RID: 13963
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class Entity : DataClass, IEntity, IDataClass, IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct, IEntityEvents, IEntityInternal, IEntityReference
	{
		// Token: 0x060205AB RID: 132523 RVA: 0x00B34028 File Offset: 0x00B32228
		internal Entity(string entityNamespace, string name, Version version, IDynamicMetadataProvider provider, IMetadataCatalog catalog, uint estimatedInstanceCount, LobSystem lobSystem, CacheUsage defaultOperationMode)
			: base(entityNamespace, name, version, provider, catalog, lobSystem)
		{
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			this.estimatedInstanceCount = estimatedInstanceCount;
			if (defaultOperationMode == CacheUsage.Default)
			{
				if (!(base.Catalog is FileBackedMetadataCatalog))
				{
					defaultOperationMode = CacheUsage.Cached;
				}
				else
				{
					defaultOperationMode = CacheUsage.Online;
				}
			}
			this.defaultOperationMode = new OperationMode(defaultOperationMode);
		}

		// Token: 0x1700A59C RID: 42396
		// (get) Token: 0x060205AC RID: 132524 RVA: 0x00B34086 File Offset: 0x00B32286
		public long EstimatedInstanceCount
		{
			get
			{
				return (long)((ulong)this.estimatedInstanceCount);
			}
		}

		// Token: 0x060205AD RID: 132525 RVA: 0x00B3408F File Offset: 0x00B3228F
		public IView GetCreatorView(string constructorName)
		{
			return EntityCommon.Instance.GetCreatorView(this, constructorName);
		}

		// Token: 0x060205AE RID: 132526 RVA: 0x00B3409D File Offset: 0x00B3229D
		public IView GetUpdaterView(string updaterName)
		{
			return EntityCommon.Instance.GetUpdaterView(this, updaterName);
		}

		// Token: 0x060205AF RID: 132527 RVA: 0x00B340AB File Offset: 0x00B322AB
		public IView GetFinderView(string finderName)
		{
			return EntityCommon.Instance.GetFinderView(this, finderName);
		}

		// Token: 0x060205B0 RID: 132528 RVA: 0x00B340B9 File Offset: 0x00B322B9
		public IView GetSpecificFinderView(string specificFinderName)
		{
			return EntityCommon.Instance.GetSpecificFinderView(this, specificFinderName);
		}

		// Token: 0x060205B1 RID: 132529 RVA: 0x00B340C7 File Offset: 0x00B322C7
		public IView GetDefaultSpecificFinderView()
		{
			return EntityCommon.Instance.GetDefaultSpecificFinderView(this);
		}

		// Token: 0x060205B2 RID: 132530 RVA: 0x00B340D4 File Offset: 0x00B322D4
		public IView GetAssociationView(IAssociation association)
		{
			return EntityCommon.Instance.GetAssociationView(this, association);
		}

		// Token: 0x060205B3 RID: 132531 RVA: 0x00B340E2 File Offset: 0x00B322E2
		public IView GetIdentityEnumeratorView()
		{
			return EntityCommon.Instance.GetIdentityEnumeratorView(this);
		}

		// Token: 0x060205B4 RID: 132532 RVA: 0x00B340EF File Offset: 0x00B322EF
		public IView GetChangedIdentityEnumeratorView()
		{
			return EntityCommon.Instance.GetChangedIdentityEnumeratorView(this);
		}

		// Token: 0x060205B5 RID: 132533 RVA: 0x00B340FC File Offset: 0x00B322FC
		public IView GetDeletedIdentityEnumeratorView()
		{
			return EntityCommon.Instance.GetDeletedIdentityEnumeratorView(this);
		}

		// Token: 0x060205B6 RID: 132534 RVA: 0x00B34109 File Offset: 0x00B32309
		public IView GetBulkSpecificFinderView(string bulkSpecificFinderName)
		{
			return EntityCommon.Instance.GetBulkSpecificFinderView(this, bulkSpecificFinderName);
		}

		// Token: 0x060205B7 RID: 132535 RVA: 0x00B34117 File Offset: 0x00B32317
		public IView GetDefaultBulkSpecificFinderView()
		{
			return EntityCommon.Instance.GetDefaultBulkSpecificFinderView(this);
		}

		// Token: 0x060205B8 RID: 132536 RVA: 0x00B34124 File Offset: 0x00B32324
		public IView GetBulkIdentityEnumeratorView()
		{
			return EntityCommon.Instance.GetBulkIdentityEnumeratorView(this);
		}

		// Token: 0x060205B9 RID: 132537 RVA: 0x00B34134 File Offset: 0x00B32334
		public INamedAssociationDictionary GetDestinationAssociations()
		{
			NamedAssociationDictionary namedAssociationDictionary = new NamedAssociationDictionary();
			INamespacedEntityDictionaryDictionary entities = base.Catalog.GetEntities("*");
			foreach (IEntity entity in entities)
			{
				foreach (IMethodInstance methodInstance in entity.GetMethodInstances().Values)
				{
					Association association = methodInstance as Association;
					if (association != null && association.DestinationReference.Name == base.Name && association.DestinationReference.Namespace == this.Namespace)
					{
						namedAssociationDictionary.Set(association.Name, association);
					}
				}
			}
			return namedAssociationDictionary;
		}

		// Token: 0x060205BA RID: 132538 RVA: 0x00B34224 File Offset: 0x00B32424
		public INamedAssociationDictionary GetSourceAssociations()
		{
			NamedAssociationDictionary namedAssociationDictionary = new NamedAssociationDictionary();
			INamespacedEntityDictionaryDictionary entities = base.Catalog.GetEntities("*");
			foreach (IEntity entity in entities)
			{
				foreach (IMethodInstance methodInstance in entity.GetMethodInstances().Values)
				{
					IAssociation association = methodInstance as IAssociation;
					if (association != null)
					{
						foreach (IEntityReference entityReference in association.SourceReferences)
						{
							if (entityReference.Name == base.Name && entityReference.Namespace == this.Namespace)
							{
								namedAssociationDictionary.Set(association.Name, association);
								break;
							}
						}
					}
				}
			}
			return namedAssociationDictionary;
		}

		// Token: 0x060205BB RID: 132539 RVA: 0x00B3434C File Offset: 0x00B3254C
		public IIdentifierCollection GetIdentifiers()
		{
			if (this.identifiers == null)
			{
				if (base.DynamicMetadataProvider != null)
				{
					this.identifiers = base.DynamicMetadataProvider.GetIdentifiers(this);
				}
				else
				{
					this.identifiers = new IdentifierCollection(1);
				}
			}
			return this.identifiers;
		}

		// Token: 0x060205BC RID: 132540 RVA: 0x00B34384 File Offset: 0x00B32584
		public int GetIdentifierCount()
		{
			return this.GetIdentifiers().Count;
		}

		// Token: 0x060205BD RID: 132541 RVA: 0x00B34394 File Offset: 0x00B32594
		public OperationMode GetDefaultOperationMode()
		{
			INamedPropertyDictionary properties = base.GetProperties();
			if (properties.ContainsKey("DoNotDetectConflicts") && this.defaultOperationMode != null)
			{
				bool flag = (bool)properties["DoNotDetectConflicts"];
				this.defaultOperationMode.DoNotDetectConflicts = flag;
			}
			return this.defaultOperationMode;
		}

		// Token: 0x060205BE RID: 132542 RVA: 0x00B343E2 File Offset: 0x00B325E2
		public IEntityInstance FindSpecific(Identity identity, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindSpecific(this, identity, lobSystemInstance, this.GetDefaultOperationMode());
		}

		// Token: 0x060205BF RID: 132543 RVA: 0x00B343F7 File Offset: 0x00B325F7
		public IEntityInstance FindSpecific(Identity identity, string specificFinderName, ILobSystemInstance lobSystemInstance)
		{
			return this.FindSpecific(identity, specificFinderName, lobSystemInstance, this.GetDefaultOperationMode());
		}

		// Token: 0x060205C0 RID: 132544 RVA: 0x00B34408 File Offset: 0x00B32608
		public IEntityInstance FindSpecific(Identity identity, string specificFinderName, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
		{
			return EntityRuntime.Instance.FindSpecific(this, identity, specificFinderName, lobSystemInstance, operationMode);
		}

		// Token: 0x060205C1 RID: 132545 RVA: 0x00B3441A File Offset: 0x00B3261A
		public IEntityInstance FindSpecific(object identifierValue, string specificFinderName, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindSpecific(this, identifierValue, specificFinderName, lobSystemInstance);
		}

		// Token: 0x060205C2 RID: 132546 RVA: 0x00B3442A File Offset: 0x00B3262A
		public IEntityInstance FindSpecific(Identity identity, ILobSystemInstance lobSystemInstance, bool readNow)
		{
			return EntityRuntime.Instance.FindSpecific(this, identity, lobSystemInstance, this.GetDefaultOperationMode(), readNow);
		}

		// Token: 0x060205C3 RID: 132547 RVA: 0x00B34440 File Offset: 0x00B32640
		public IEntityInstance FindSpecific(Identity identity, string specificFinderName, ILobSystemInstance lobSystemInstance, bool readNow)
		{
			return this.FindSpecific(identity, specificFinderName, lobSystemInstance, this.GetDefaultOperationMode(), readNow);
		}

		// Token: 0x060205C4 RID: 132548 RVA: 0x00B34453 File Offset: 0x00B32653
		public IEntityInstance FindSpecific(Identity identity, string specificFinderName, ILobSystemInstance lobSystemInstance, OperationMode operationMode, bool readNow)
		{
			return EntityRuntime.Instance.FindSpecific(this, identity, specificFinderName, lobSystemInstance, operationMode, readNow);
		}

		// Token: 0x060205C5 RID: 132549 RVA: 0x00B34467 File Offset: 0x00B32667
		public IFilterCollection GetDefaultFinderFilters()
		{
			return EntityRuntime.Instance.GetDefaultFinderFilters(this);
		}

		// Token: 0x060205C6 RID: 132550 RVA: 0x00B34474 File Offset: 0x00B32674
		public IEntityInstanceEnumerator FindFiltered(IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindFiltered(this, filterCollection, lobSystemInstance, this.GetDefaultOperationMode());
		}

		// Token: 0x060205C7 RID: 132551 RVA: 0x00B34489 File Offset: 0x00B32689
		public IEntityInstanceEnumerator FindFiltered(IFilterCollection filterCollection, string finderName, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindFiltered(this, filterCollection, finderName, lobSystemInstance, this.GetDefaultOperationMode());
		}

		// Token: 0x060205C8 RID: 132552 RVA: 0x00B3449F File Offset: 0x00B3269F
		public IEntityInstanceEnumerator FindFiltered(IFilterCollection filterCollection, string finderName, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
		{
			return EntityRuntime.Instance.FindFiltered(this, filterCollection, finderName, lobSystemInstance, operationMode);
		}

		// Token: 0x060205C9 RID: 132553 RVA: 0x00B344B1 File Offset: 0x00B326B1
		public IEntityInstanceEnumerator EnumerateIdentities(IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.EnumerateIdentities(this, filterCollection, lobSystemInstance);
		}

		// Token: 0x060205CA RID: 132554 RVA: 0x00B344C0 File Offset: 0x00B326C0
		public IEntityInstanceEnumerator EnumerateChangedIdentities(DateTime timeStamp, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.EnumerateChangedIdentities(this, timeStamp, filterCollection, lobSystemInstance);
		}

		// Token: 0x060205CB RID: 132555 RVA: 0x00B344D0 File Offset: 0x00B326D0
		public IEntityInstanceEnumerator EnumerateDeletedIdentities(DateTime timeStamp, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.EnumerateDeletedIdentities(this, timeStamp, filterCollection, lobSystemInstance);
		}

		// Token: 0x060205CC RID: 132556 RVA: 0x00B344E0 File Offset: 0x00B326E0
		public object ExecuteScalar(string methodInstanceName, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.ExecuteScalar(this, methodInstanceName, filterCollection, lobSystemInstance);
		}

		// Token: 0x060205CD RID: 132557 RVA: 0x00B344F0 File Offset: 0x00B326F0
		public byte[] GetSecurityDescriptor(Identity identity, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.GetSecurityDescriptor(this, identity, lobSystemInstance);
		}

		// Token: 0x060205CE RID: 132558 RVA: 0x00B344FF File Offset: 0x00B326FF
		public Identity Create(IFieldValueDictionary fieldValues, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.Create(this, fieldValues, null, null, lsi);
		}

		// Token: 0x060205CF RID: 132559 RVA: 0x00B34510 File Offset: 0x00B32710
		public Identity Create(IFieldValueDictionary fieldValues, Identity identity, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.Create(this, fieldValues, identity, null, lsi);
		}

		// Token: 0x060205D0 RID: 132560 RVA: 0x00B34521 File Offset: 0x00B32721
		public Identity Create(IFieldValueDictionary fieldValues, AssociationEntityInstancesDictionary aeid, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.Create(this, fieldValues, null, aeid, lsi);
		}

		// Token: 0x060205D1 RID: 132561 RVA: 0x00B34532 File Offset: 0x00B32732
		public Identity Create(IFieldValueDictionary fieldValues, Identity identity, AssociationEntityInstancesDictionary aeid, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.Create(this, fieldValues, identity, aeid, lsi);
		}

		// Token: 0x060205D2 RID: 132562 RVA: 0x00B34544 File Offset: 0x00B32744
		public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.CreateWithFields(this, fieldValues, null, null, lsi, this.GetDefaultOperationMode());
		}

		// Token: 0x060205D3 RID: 132563 RVA: 0x00B3455B File Offset: 0x00B3275B
		public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, Identity identity, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.CreateWithFields(this, fieldValues, identity, null, lsi, this.GetDefaultOperationMode());
		}

		// Token: 0x060205D4 RID: 132564 RVA: 0x00B34572 File Offset: 0x00B32772
		public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, AssociationEntityInstancesDictionary aeid, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.CreateWithFields(this, fieldValues, null, aeid, lsi, this.GetDefaultOperationMode());
		}

		// Token: 0x060205D5 RID: 132565 RVA: 0x00B34589 File Offset: 0x00B32789
		public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, Identity identity, AssociationEntityInstancesDictionary aeid, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.CreateWithFields(this, fieldValues, identity, aeid, lsi, this.GetDefaultOperationMode());
		}

		// Token: 0x060205D6 RID: 132566 RVA: 0x00B345A1 File Offset: 0x00B327A1
		public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, ILobSystemInstance lsi, OperationMode operationMode)
		{
			return EntityRuntime.Instance.CreateWithFields(this, fieldValues, null, null, lsi, operationMode);
		}

		// Token: 0x060205D7 RID: 132567 RVA: 0x00B345B3 File Offset: 0x00B327B3
		public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, Identity identity, ILobSystemInstance lsi, OperationMode operationMode)
		{
			return EntityRuntime.Instance.CreateWithFields(this, fieldValues, identity, null, lsi, operationMode);
		}

		// Token: 0x060205D8 RID: 132568 RVA: 0x00B345C6 File Offset: 0x00B327C6
		public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, AssociationEntityInstancesDictionary aeid, ILobSystemInstance lsi, OperationMode operationMode)
		{
			return EntityRuntime.Instance.CreateWithFields(this, fieldValues, null, aeid, lsi, operationMode);
		}

		// Token: 0x060205D9 RID: 132569 RVA: 0x00B345D9 File Offset: 0x00B327D9
		public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, Identity identity, AssociationEntityInstancesDictionary aeid, ILobSystemInstance lsi, OperationMode operationMode)
		{
			return EntityRuntime.Instance.CreateWithFields(this, fieldValues, identity, aeid, lsi, operationMode);
		}

		// Token: 0x060205DA RID: 132570 RVA: 0x00B345ED File Offset: 0x00B327ED
		public IEntityInstanceEnumerator FindAssociated(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindAssociated(this, sourceEntityInstances, lobSystemInstance);
		}

		// Token: 0x060205DB RID: 132571 RVA: 0x00B345FC File Offset: 0x00B327FC
		public IEntityInstanceEnumerator FindAssociated(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindAssociated(this, sourceEntityInstances, filterCollection, lobSystemInstance, this.GetDefaultOperationMode());
		}

		// Token: 0x060205DC RID: 132572 RVA: 0x00B34612 File Offset: 0x00B32812
		public IEntityInstanceEnumerator FindAssociated(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
		{
			return EntityRuntime.Instance.FindAssociated(this, sourceEntityInstances, filterCollection, lobSystemInstance, operationMode);
		}

		// Token: 0x060205DD RID: 132573 RVA: 0x00B34624 File Offset: 0x00B32824
		public IEntityInstanceEnumerator FindAssociated(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IAssociation association, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindAssociated(this, sourceEntityInstances, association, lobSystemInstance, this.GetDefaultOperationMode());
		}

		// Token: 0x060205DE RID: 132574 RVA: 0x00B3463A File Offset: 0x00B3283A
		public IEntityInstanceEnumerator FindAssociated(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IAssociation association, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
		{
			return EntityRuntime.Instance.FindAssociated(this, sourceEntityInstances, association, lobSystemInstance, operationMode);
		}

		// Token: 0x060205DF RID: 132575 RVA: 0x00B3464C File Offset: 0x00B3284C
		public IEntityInstanceEnumerator FindAssociated(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindAssociated(this, sourceEntityInstances, association, filterCollection, lobSystemInstance, this.GetDefaultOperationMode());
		}

		// Token: 0x060205E0 RID: 132576 RVA: 0x00B34664 File Offset: 0x00B32864
		public IEntityInstanceEnumerator FindAssociated(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
		{
			return EntityRuntime.Instance.FindAssociated(this, sourceEntityInstances, association, filterCollection, lobSystemInstance, operationMode);
		}

		// Token: 0x060205E1 RID: 132577 RVA: 0x00B34678 File Offset: 0x00B32878
		public void Associate(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IEntityInstance destinationEntityInstance, IAssociation association, ILobSystemInstance lobSystemInstance)
		{
			EntityRuntime.Instance.AssociateOrDisassociate(this, sourceEntityInstances, destinationEntityInstance, association, lobSystemInstance);
		}

		// Token: 0x060205E2 RID: 132578 RVA: 0x00B3468A File Offset: 0x00B3288A
		public void Disassociate(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IEntityInstance destinationEntityInstance, IAssociation association, ILobSystemInstance lobSystemInstance)
		{
			EntityRuntime.Instance.AssociateOrDisassociate(this, sourceEntityInstances, destinationEntityInstance, association, lobSystemInstance);
		}

		// Token: 0x060205E3 RID: 132579 RVA: 0x00B3469C File Offset: 0x00B3289C
		public INamedAssociationGroupDictionary GetAssociationGroups()
		{
			if (this.associationGroups == null && base.DynamicMetadataProvider == null)
			{
				this.associationGroups = new NamedAssociationGroupDictionary(3);
			}
			return this.associationGroups;
		}

		// Token: 0x060205E4 RID: 132580 RVA: 0x00B346C0 File Offset: 0x00B328C0
		public IEntityInstanceEnumerator FindSpecificMultiple(IList<Identity> identities, string bulkSpecificFinderName, ILobSystemInstance lsi, OperationMode mode)
		{
			return EntityRuntime.Instance.FindSpecificMultiple(this, identities, bulkSpecificFinderName, lsi, mode);
		}

		// Token: 0x060205E5 RID: 132581 RVA: 0x00B346D2 File Offset: 0x00B328D2
		public IEntityInstanceEnumerator FindSpecificMultiple(IList<Identity> identities, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.FindSpecificMultiple(this, identities, lsi);
		}

		// Token: 0x060205E6 RID: 132582 RVA: 0x00B346E1 File Offset: 0x00B328E1
		public IEntityInstanceEnumerator FindSpecificMultiple(IList<Identity> identities, string bulkSpecificFinderName, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.FindSpecificMultiple(this, identities, bulkSpecificFinderName, lsi, this.GetDefaultOperationMode());
		}

		// Token: 0x060205E7 RID: 132583 RVA: 0x00B346F7 File Offset: 0x00B328F7
		public IAssociatedIdSetEnumerator BulkEnumerateAssociatedIds(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IAssociation associatedIdEnumerator, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.BulkEnumerateAssociatedIds(this, sourceEntityInstances, associatedIdEnumerator, lsi);
		}

		// Token: 0x060205E8 RID: 132584 RVA: 0x00B34707 File Offset: 0x00B32907
		public IAssociatedIdSetEnumerator BulkEnumerateAssociatedIds(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IAssociation associatedIdEnumerator, IFilterCollection filters, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.BulkEnumerateAssociatedIds(this, sourceEntityInstances, associatedIdEnumerator, filters, lsi);
		}

		// Token: 0x060205E9 RID: 132585 RVA: 0x00B34719 File Offset: 0x00B32919
		public IEntityInstanceEnumerator FindAssociatedMultiple(IList<Microsoft.BusinessData.Runtime.EntityInstanceCollection> sourceEntityInstances, IAssociation association, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindAssociatedMultiple(this, sourceEntityInstances, association, lobSystemInstance);
		}

		// Token: 0x060205EA RID: 132586 RVA: 0x00B34729 File Offset: 0x00B32929
		public IEntityInstanceEnumerator FindAssociatedMultiple(IList<Microsoft.BusinessData.Runtime.EntityInstanceCollection> sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindAssociatedMultiple(this, sourceEntityInstances, association, filterCollection, lobSystemInstance, this.GetDefaultOperationMode());
		}

		// Token: 0x060205EB RID: 132587 RVA: 0x00B34741 File Offset: 0x00B32941
		public IEntityInstanceEnumerator FindAssociatedMultiple(IList<Microsoft.BusinessData.Runtime.EntityInstanceCollection> sourceEntityInstances, IAssociation association, ILobSystemInstance lobSystemInstance, OperationMode mode)
		{
			return EntityRuntime.Instance.FindAssociatedMultiple(this, sourceEntityInstances, association, lobSystemInstance, mode);
		}

		// Token: 0x060205EC RID: 132588 RVA: 0x00B34753 File Offset: 0x00B32953
		public IEntityInstanceEnumerator FindAssociatedMultiple(IList<Microsoft.BusinessData.Runtime.EntityInstanceCollection> sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance, OperationMode mode)
		{
			return EntityRuntime.Instance.FindAssociatedMultiple(this, sourceEntityInstances, association, filterCollection, lobSystemInstance, mode);
		}

		// Token: 0x060205ED RID: 132589 RVA: 0x00B34767 File Offset: 0x00B32967
		public IEntityInstanceEnumerator BulkEnumerateIdentities(IList<Identity> identities, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.BulkEnumerateIds(this, identities, lobSystemInstance);
		}

		// Token: 0x060205EE RID: 132590 RVA: 0x00B34776 File Offset: 0x00B32976
		public Microsoft.BusinessData.Runtime.Subscription Subscribe(Microsoft.BusinessData.Runtime.EntityEventType eventType, Microsoft.BusinessData.Runtime.NotificationCallback callback, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.Subscribe(this, eventType, callback, lobSystemInstance);
		}

		// Token: 0x060205EF RID: 132591 RVA: 0x00B34786 File Offset: 0x00B32986
		public Microsoft.BusinessData.Runtime.Subscription Subscribe(Microsoft.BusinessData.Runtime.EntityEventType eventType, Microsoft.BusinessData.Runtime.NotificationCallback callback, string subscriberName, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.Subscribe(this, eventType, callback, subscriberName, lobSystemInstance);
		}

		// Token: 0x060205F0 RID: 132592 RVA: 0x00B34798 File Offset: 0x00B32998
		public Microsoft.BusinessData.Runtime.Subscription Subscribe(Microsoft.BusinessData.Runtime.EntityEventType eventType, Microsoft.BusinessData.Runtime.NotificationCallback notificationCallback, string onBehalfOfUser, string subscriberName, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.Subscribe(this, eventType, notificationCallback, onBehalfOfUser, subscriberName, lobSystemInstance);
		}

		// Token: 0x060205F1 RID: 132593 RVA: 0x00B347AC File Offset: 0x00B329AC
		public void Unsubscribe(Microsoft.BusinessData.Runtime.Subscription subscription, ILobSystemInstance lobSystemInstance)
		{
			EntityRuntime.Instance.Unsubscribe(this, subscription, lobSystemInstance);
		}

		// Token: 0x060205F2 RID: 132594 RVA: 0x00B347BB File Offset: 0x00B329BB
		public void Unsubscribe(Microsoft.BusinessData.Runtime.Subscription subscription, string unsubscriberName, ILobSystemInstance lobSystemInstance)
		{
			EntityRuntime.Instance.Unsubscribe(this, subscription, unsubscriberName, lobSystemInstance);
		}

		// Token: 0x060205F3 RID: 132595 RVA: 0x00B347CB File Offset: 0x00B329CB
		public void Unsubscribe(Microsoft.BusinessData.Runtime.Subscription subscription, string onBehalfOfUser, string unsubscriberName, ILobSystemInstance lobSystemInstance)
		{
			EntityRuntime.Instance.Unsubscribe(this, subscription, onBehalfOfUser, unsubscriberName, lobSystemInstance);
		}

		// Token: 0x060205F4 RID: 132596 RVA: 0x00B347DD File Offset: 0x00B329DD
		public long[] CheckAccess(Identity[] entityInstanceIdentityArray, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.CheckAccess(this, entityInstanceIdentityArray, lobSystemInstance);
		}

		// Token: 0x060205F5 RID: 132597 RVA: 0x00B347EC File Offset: 0x00B329EC
		public object ExecuteScalar(IMethodInstance methodInstanceToExecute, ILobSystemInstance lobSystemInstance, ref object[] overrideArgs)
		{
			return EntityRuntime.Instance.Execute(this, methodInstanceToExecute, lobSystemInstance, ref overrideArgs);
		}

		// Token: 0x060205F6 RID: 132598 RVA: 0x00B347FC File Offset: 0x00B329FC
		object IEntityInternal.ExecuteInternal(ILobSystemInstance lobSystemInstance, ILobSystem lobSystem, IMethodInstance methodInstanceToExecute, IMethod methodToExecute, IParameterCollection nonReturnParameters, ref object[] overrideArgs)
		{
			return EntityRuntime.Instance.ExecuteInternal(this, lobSystemInstance, lobSystem, methodInstanceToExecute, methodToExecute, nonReturnParameters, ref overrideArgs, methodInstanceToExecute.GetFilters());
		}

		// Token: 0x060205F7 RID: 132599 RVA: 0x00B34958 File Offset: 0x00B32B58
		internal static Entity ReadXml(XmlReader xmlReader, ParseContext parseContext, LobSystem lobSystem, PackageContents packageContents, IMetadataCatalog metadataCatalog)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobSystem");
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
			return EntityParser.ReadXml<Entity, Identifier, Method, AssociationGroup, Action>(xmlReader, parseContext, delegate(string @namespace, string name, string displayName, bool isCached, Version version, uint estimatedInstanceCount, CacheUsage defaultOperationMode)
			{
				Entity entity2 = new Entity(@namespace, name, version, null, metadataCatalog, estimatedInstanceCount, lobSystem, defaultOperationMode);
				entity2.SetDefaultDisplayName((displayName != null) ? displayName : string.Format("{0}.{1}", @namespace, name));
				return entity2;
			}, delegate(Entity entity)
			{
				entity.ReadResources(xmlReader, parseContext, packageContents);
			}, delegate(Entity entity)
			{
				Identifier identifier = Identifier.ReadXml(xmlReader, parseContext, entity, packageContents, metadataCatalog);
				entity.AddIdentifier(identifier);
				return identifier;
			}, delegate(Entity entity)
			{
				Method method = Method.ReadXml(xmlReader, parseContext, entity, packageContents, metadataCatalog);
				entity.AddMethod(method);
				return method;
			}, delegate(Entity entity)
			{
				AssociationGroup associationGroup = AssociationGroup.ReadXml(xmlReader, parseContext, entity, packageContents, metadataCatalog);
				entity.AddAssociationGroup(associationGroup);
				return associationGroup;
			}, delegate(Entity entity)
			{
				Action action = Action.ReadXml(xmlReader, parseContext, entity, packageContents, metadataCatalog);
				entity.AddAction(action);
				return action;
			}, packageContents);
		}

		// Token: 0x060205F8 RID: 132600 RVA: 0x00B34B8C File Offset: 0x00B32D8C
		internal static Entity MergeXml(XmlReader xmlReader, ParseContext parseContext, LobSystem lobSystem, PackageContents packageContents, IMetadataCatalog metadataCatalog)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobSystem");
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
			return EntityParser.MergeXml<Entity, Identifier, Method, AssociationGroup, Action>(xmlReader, parseContext, delegate(string @namespace, string name, Version version)
			{
				IEntity entity2 = null;
				INamedEntityDictionary namedEntityDictionary = null;
				lobSystem.GetEntities().TryGetValue(@namespace, out namedEntityDictionary);
				if (namedEntityDictionary != null)
				{
					namedEntityDictionary.TryGetValue(name, out entity2);
				}
				if (entity2.Version.Equals(version))
				{
					return (Entity)entity2;
				}
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_CannotMerge"), new object[] { name, @namespace, version, entity2.Version }), parseContext);
			}, delegate(Entity entity)
			{
				entity.ReadResources(xmlReader, parseContext, packageContents);
			}, (Entity entity) => Identifier.MergeXml(xmlReader, parseContext, entity, packageContents, metadataCatalog), (Entity entity) => Method.MergeXml(xmlReader, parseContext, entity, packageContents, metadataCatalog), (Entity entity) => AssociationGroup.MergeXml(xmlReader, parseContext, entity, packageContents, metadataCatalog), (Entity entity) => Action.MergeXml(xmlReader, parseContext, entity, packageContents, metadataCatalog), packageContents);
		}

		// Token: 0x060205F9 RID: 132601 RVA: 0x00B34C94 File Offset: 0x00B32E94
		private void AddIdentifier(Identifier identifier)
		{
			IdentifierCollection identifierCollection = this.GetIdentifiers() as IdentifierCollection;
			if (identifierCollection == null)
			{
				if (this.identifiers != null)
				{
					identifierCollection = new IdentifierCollection(this.identifiers.Count);
					using (IEnumerator<IIdentifier> enumerator = this.identifiers.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							IIdentifier identifier2 = enumerator.Current;
							Identifier identifier3 = (Identifier)identifier2;
							identifierCollection.Add(identifier3);
						}
						goto IL_0064;
					}
				}
				identifierCollection = new IdentifierCollection(5);
				IL_0064:
				this.identifiers = identifierCollection;
			}
			foreach (IIdentifier identifier4 in identifierCollection)
			{
				Identifier identifier5 = (Identifier)identifier4;
				if (identifier5.Name.Equals(identifier.Name))
				{
					throw new DuplicateMetadataObjectException(identifier5, "Name", ExceptionHelper.Instance);
				}
			}
			identifierCollection.Add(identifier);
		}

		// Token: 0x060205FA RID: 132602 RVA: 0x00B34D84 File Offset: 0x00B32F84
		private void AddAssociationGroup(AssociationGroup associationGroup)
		{
			NamedAssociationGroupDictionary namedAssociationGroupDictionary = this.GetAssociationGroups() as NamedAssociationGroupDictionary;
			if (namedAssociationGroupDictionary == null)
			{
				if (this.associationGroups != null)
				{
					namedAssociationGroupDictionary = new NamedAssociationGroupDictionary(this.associationGroups.Count);
					using (IEnumerator<IAssociationGroup> enumerator = this.associationGroups.Values.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							IAssociationGroup associationGroup2 = enumerator.Current;
							namedAssociationGroupDictionary.Set(associationGroup2.Name, associationGroup2);
						}
						goto IL_0069;
					}
				}
				namedAssociationGroupDictionary = new NamedAssociationGroupDictionary();
				IL_0069:
				this.associationGroups = namedAssociationGroupDictionary;
			}
			namedAssociationGroupDictionary.Set(associationGroup.Name, associationGroup);
		}

		// Token: 0x0401A887 RID: 108679
		private uint estimatedInstanceCount;

		// Token: 0x0401A888 RID: 108680
		private IdentifierCollection identifiers;

		// Token: 0x0401A889 RID: 108681
		private OperationMode defaultOperationMode;

		// Token: 0x0401A88A RID: 108682
		private NamedAssociationGroupDictionary associationGroups;

		// Token: 0x0401A88B RID: 108683
		internal static RuntimeTypeHandle TypeHandle = typeof(Entity).TypeHandle;
	}
}
