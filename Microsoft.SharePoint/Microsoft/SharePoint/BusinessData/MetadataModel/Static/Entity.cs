using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static
{
	// Token: 0x02003848 RID: 14408
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class Entity : DataClass, IEntity, IDataClass, IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct, IEntityEvents, IEntityInternal, IEntityReference
	{
		// Token: 0x06021381 RID: 136065 RVA: 0x00B86330 File Offset: 0x00B84530
		internal Entity(DatabaseBackedMetadataCatalog metadataCatalog)
			: base(metadataCatalog)
		{
			this.Initialize();
		}

		// Token: 0x06021382 RID: 136066 RVA: 0x00B8634C File Offset: 0x00B8454C
		internal new static Entity GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
		{
			return (Entity)materializerFactory.CreateEntityMaterializer().GetById(metadataObjectId);
		}

		// Token: 0x1700A822 RID: 43042
		// (get) Token: 0x06021383 RID: 136067 RVA: 0x00B8636C File Offset: 0x00B8456C
		public long EstimatedInstanceCount
		{
			get
			{
				return (long)((ulong)this.estimatedInstanceCount);
			}
		}

		// Token: 0x06021384 RID: 136068 RVA: 0x00B86375 File Offset: 0x00B84575
		public IView GetCreatorView(string constructorName)
		{
			return EntityCommon.Instance.GetCreatorView(this, constructorName);
		}

		// Token: 0x06021385 RID: 136069 RVA: 0x00B86383 File Offset: 0x00B84583
		public IView GetUpdaterView(string updaterName)
		{
			return EntityCommon.Instance.GetUpdaterView(this, updaterName);
		}

		// Token: 0x06021386 RID: 136070 RVA: 0x00B86391 File Offset: 0x00B84591
		public IView GetFinderView(string finderName)
		{
			return EntityCommon.Instance.GetFinderView(this, finderName);
		}

		// Token: 0x06021387 RID: 136071 RVA: 0x00B8639F File Offset: 0x00B8459F
		public IView GetSpecificFinderView(string specificFinderName)
		{
			return EntityCommon.Instance.GetSpecificFinderView(this, specificFinderName);
		}

		// Token: 0x06021388 RID: 136072 RVA: 0x00B863AD File Offset: 0x00B845AD
		public IView GetDefaultSpecificFinderView()
		{
			return EntityCommon.Instance.GetDefaultSpecificFinderView(this);
		}

		// Token: 0x06021389 RID: 136073 RVA: 0x00B863BA File Offset: 0x00B845BA
		public IView GetAssociationView(IAssociation association)
		{
			return EntityCommon.Instance.GetAssociationView(this, association);
		}

		// Token: 0x0602138A RID: 136074 RVA: 0x00B863C8 File Offset: 0x00B845C8
		public IView GetIdentityEnumeratorView()
		{
			return EntityCommon.Instance.GetIdentityEnumeratorView(this);
		}

		// Token: 0x0602138B RID: 136075 RVA: 0x00B863D5 File Offset: 0x00B845D5
		public IView GetChangedIdentityEnumeratorView()
		{
			return EntityCommon.Instance.GetChangedIdentityEnumeratorView(this);
		}

		// Token: 0x0602138C RID: 136076 RVA: 0x00B863E2 File Offset: 0x00B845E2
		public IView GetDeletedIdentityEnumeratorView()
		{
			return EntityCommon.Instance.GetDeletedIdentityEnumeratorView(this);
		}

		// Token: 0x0602138D RID: 136077 RVA: 0x00B863EF File Offset: 0x00B845EF
		public IView GetBulkSpecificFinderView(string bulkSpecificFinderName)
		{
			return EntityCommon.Instance.GetBulkSpecificFinderView(this, bulkSpecificFinderName);
		}

		// Token: 0x0602138E RID: 136078 RVA: 0x00B863FD File Offset: 0x00B845FD
		public IView GetDefaultBulkSpecificFinderView()
		{
			return EntityCommon.Instance.GetDefaultBulkSpecificFinderView(this);
		}

		// Token: 0x0602138F RID: 136079 RVA: 0x00B8640A File Offset: 0x00B8460A
		public IView GetBulkIdentityEnumeratorView()
		{
			return EntityCommon.Instance.GetBulkIdentityEnumeratorView(this);
		}

		// Token: 0x06021390 RID: 136080 RVA: 0x00B86417 File Offset: 0x00B84617
		public IEntityInstance FindSpecific(Identity identity, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindSpecific(this, identity, lobSystemInstance, this.GetDefaultOperationMode());
		}

		// Token: 0x06021391 RID: 136081 RVA: 0x00B8642C File Offset: 0x00B8462C
		public IEntityInstance FindSpecific(Identity identity, string specificFinderName, ILobSystemInstance lobSystemInstance)
		{
			return this.FindSpecific(identity, specificFinderName, lobSystemInstance, this.GetDefaultOperationMode());
		}

		// Token: 0x06021392 RID: 136082 RVA: 0x00B8643D File Offset: 0x00B8463D
		public IEntityInstance FindSpecific(Identity identity, string specificFinderName, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
		{
			return EntityRuntime.Instance.FindSpecific(this, identity, specificFinderName, lobSystemInstance, operationMode);
		}

		// Token: 0x06021393 RID: 136083 RVA: 0x00B8644F File Offset: 0x00B8464F
		public IEntityInstance FindSpecific(object identifierValue, string specificFinderName, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindSpecific(this, identifierValue, specificFinderName, lobSystemInstance);
		}

		// Token: 0x06021394 RID: 136084 RVA: 0x00B8645F File Offset: 0x00B8465F
		public IEntityInstance FindSpecific(Identity identity, ILobSystemInstance lobSystemInstance, bool readNow)
		{
			return EntityRuntime.Instance.FindSpecific(this, identity, lobSystemInstance, this.GetDefaultOperationMode(), readNow);
		}

		// Token: 0x06021395 RID: 136085 RVA: 0x00B86475 File Offset: 0x00B84675
		public IEntityInstance FindSpecific(Identity identity, string specificFinderName, ILobSystemInstance lobSystemInstance, bool readNow)
		{
			return this.FindSpecific(identity, specificFinderName, lobSystemInstance, this.GetDefaultOperationMode(), readNow);
		}

		// Token: 0x06021396 RID: 136086 RVA: 0x00B86488 File Offset: 0x00B84688
		public IEntityInstance FindSpecific(Identity identity, string specificFinderName, ILobSystemInstance lobSystemInstance, OperationMode operationMode, bool readNow)
		{
			return EntityRuntime.Instance.FindSpecific(this, identity, specificFinderName, lobSystemInstance, operationMode, readNow);
		}

		// Token: 0x06021397 RID: 136087 RVA: 0x00B8649C File Offset: 0x00B8469C
		public IFilterCollection GetDefaultFinderFilters()
		{
			return EntityRuntime.Instance.GetDefaultFinderFilters(this);
		}

		// Token: 0x06021398 RID: 136088 RVA: 0x00B864A9 File Offset: 0x00B846A9
		public IEntityInstanceEnumerator FindFiltered(IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindFiltered(this, filterCollection, lobSystemInstance, null);
		}

		// Token: 0x06021399 RID: 136089 RVA: 0x00B864B9 File Offset: 0x00B846B9
		public IEntityInstanceEnumerator FindFiltered(IFilterCollection filterCollection, string finderName, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindFiltered(this, filterCollection, finderName, lobSystemInstance);
		}

		// Token: 0x0602139A RID: 136090 RVA: 0x00B864C9 File Offset: 0x00B846C9
		public IEntityInstanceEnumerator FindFiltered(IFilterCollection filterCollection, string finderName, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
		{
			return EntityRuntime.Instance.FindFiltered(this, filterCollection, finderName, lobSystemInstance);
		}

		// Token: 0x0602139B RID: 136091 RVA: 0x00B864D9 File Offset: 0x00B846D9
		public IEntityInstanceEnumerator EnumerateIdentities(IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.EnumerateIdentities(this, filterCollection, lobSystemInstance);
		}

		// Token: 0x0602139C RID: 136092 RVA: 0x00B864E8 File Offset: 0x00B846E8
		public IEntityInstanceEnumerator EnumerateChangedIdentities(DateTime timeStamp, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.EnumerateChangedIdentities(this, timeStamp, filterCollection, lobSystemInstance);
		}

		// Token: 0x0602139D RID: 136093 RVA: 0x00B864F8 File Offset: 0x00B846F8
		public IEntityInstanceEnumerator EnumerateDeletedIdentities(DateTime timeStamp, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.EnumerateDeletedIdentities(this, timeStamp, filterCollection, lobSystemInstance);
		}

		// Token: 0x0602139E RID: 136094 RVA: 0x00B86508 File Offset: 0x00B84708
		public object ExecuteScalar(string methodInstanceName, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.ExecuteScalar(this, methodInstanceName, filterCollection, lobSystemInstance);
		}

		// Token: 0x0602139F RID: 136095 RVA: 0x00B86518 File Offset: 0x00B84718
		public byte[] GetSecurityDescriptor(Identity identity, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.GetSecurityDescriptor(this, identity, lobSystemInstance);
		}

		// Token: 0x060213A0 RID: 136096 RVA: 0x00B86527 File Offset: 0x00B84727
		public Identity Create(IFieldValueDictionary fieldValues, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.Create(this, fieldValues, null, null, lsi);
		}

		// Token: 0x060213A1 RID: 136097 RVA: 0x00B86538 File Offset: 0x00B84738
		public Identity Create(IFieldValueDictionary fieldValues, Identity identity, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.Create(this, fieldValues, identity, null, lsi);
		}

		// Token: 0x060213A2 RID: 136098 RVA: 0x00B86549 File Offset: 0x00B84749
		public Identity Create(IFieldValueDictionary fieldValues, AssociationEntityInstancesDictionary aeid, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.Create(this, fieldValues, null, aeid, lsi);
		}

		// Token: 0x060213A3 RID: 136099 RVA: 0x00B8655A File Offset: 0x00B8475A
		public Identity Create(IFieldValueDictionary fieldValues, Identity identity, AssociationEntityInstancesDictionary aeid, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.Create(this, fieldValues, identity, aeid, lsi);
		}

		// Token: 0x060213A4 RID: 136100 RVA: 0x00B8656C File Offset: 0x00B8476C
		public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.CreateWithFields(this, fieldValues, null, null, lsi, this.GetDefaultOperationMode());
		}

		// Token: 0x060213A5 RID: 136101 RVA: 0x00B86583 File Offset: 0x00B84783
		public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, Identity identity, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.CreateWithFields(this, fieldValues, identity, null, lsi, this.GetDefaultOperationMode());
		}

		// Token: 0x060213A6 RID: 136102 RVA: 0x00B8659A File Offset: 0x00B8479A
		public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, AssociationEntityInstancesDictionary aeid, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.CreateWithFields(this, fieldValues, null, aeid, lsi, this.GetDefaultOperationMode());
		}

		// Token: 0x060213A7 RID: 136103 RVA: 0x00B865B1 File Offset: 0x00B847B1
		public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, Identity identity, AssociationEntityInstancesDictionary aeid, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.CreateWithFields(this, fieldValues, identity, aeid, lsi, this.GetDefaultOperationMode());
		}

		// Token: 0x060213A8 RID: 136104 RVA: 0x00B865C9 File Offset: 0x00B847C9
		public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, ILobSystemInstance lsi, OperationMode operationMode)
		{
			return EntityRuntime.Instance.CreateWithFields(this, fieldValues, null, null, lsi, operationMode);
		}

		// Token: 0x060213A9 RID: 136105 RVA: 0x00B865DB File Offset: 0x00B847DB
		public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, Identity identity, ILobSystemInstance lsi, OperationMode operationMode)
		{
			return EntityRuntime.Instance.CreateWithFields(this, fieldValues, identity, null, lsi, operationMode);
		}

		// Token: 0x060213AA RID: 136106 RVA: 0x00B865EE File Offset: 0x00B847EE
		public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, AssociationEntityInstancesDictionary aeid, ILobSystemInstance lsi, OperationMode operationMode)
		{
			return EntityRuntime.Instance.CreateWithFields(this, fieldValues, null, aeid, lsi, operationMode);
		}

		// Token: 0x060213AB RID: 136107 RVA: 0x00B86601 File Offset: 0x00B84801
		public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, Identity identity, AssociationEntityInstancesDictionary aeid, ILobSystemInstance lsi, OperationMode operationMode)
		{
			return EntityRuntime.Instance.CreateWithFields(this, fieldValues, identity, aeid, lsi, operationMode);
		}

		// Token: 0x060213AC RID: 136108 RVA: 0x00B86615 File Offset: 0x00B84815
		public IEntityInstanceEnumerator FindAssociated(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindAssociated(this, sourceEntityInstances, lobSystemInstance);
		}

		// Token: 0x060213AD RID: 136109 RVA: 0x00B86624 File Offset: 0x00B84824
		public IEntityInstanceEnumerator FindAssociated(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindAssociated(this, sourceEntityInstances, filterCollection, lobSystemInstance, this.GetDefaultOperationMode());
		}

		// Token: 0x060213AE RID: 136110 RVA: 0x00B8663A File Offset: 0x00B8483A
		public IEntityInstanceEnumerator FindAssociated(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
		{
			return EntityRuntime.Instance.FindAssociated(this, sourceEntityInstances, filterCollection, lobSystemInstance, operationMode);
		}

		// Token: 0x060213AF RID: 136111 RVA: 0x00B8664C File Offset: 0x00B8484C
		public IEntityInstanceEnumerator FindAssociated(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IAssociation association, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindAssociated(this, sourceEntityInstances, association, lobSystemInstance, this.GetDefaultOperationMode());
		}

		// Token: 0x060213B0 RID: 136112 RVA: 0x00B86662 File Offset: 0x00B84862
		public IEntityInstanceEnumerator FindAssociated(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IAssociation association, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
		{
			return EntityRuntime.Instance.FindAssociated(this, sourceEntityInstances, association, lobSystemInstance, operationMode);
		}

		// Token: 0x060213B1 RID: 136113 RVA: 0x00B86674 File Offset: 0x00B84874
		public IEntityInstanceEnumerator FindAssociated(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindAssociated(this, sourceEntityInstances, association, filterCollection, lobSystemInstance);
		}

		// Token: 0x060213B2 RID: 136114 RVA: 0x00B86686 File Offset: 0x00B84886
		public IEntityInstanceEnumerator FindAssociated(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
		{
			return EntityRuntime.Instance.FindAssociated(this, sourceEntityInstances, association, filterCollection, lobSystemInstance);
		}

		// Token: 0x060213B3 RID: 136115 RVA: 0x00B86698 File Offset: 0x00B84898
		public void Associate(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IEntityInstance destinationEntityInstance, IAssociation association, ILobSystemInstance lobSystemInstance)
		{
			EntityRuntime.Instance.AssociateOrDisassociate(this, sourceEntityInstances, destinationEntityInstance, association, lobSystemInstance);
		}

		// Token: 0x060213B4 RID: 136116 RVA: 0x00B866AA File Offset: 0x00B848AA
		public void Disassociate(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IEntityInstance destinationEntityInstance, IAssociation association, ILobSystemInstance lobSystemInstance)
		{
			EntityRuntime.Instance.AssociateOrDisassociate(this, sourceEntityInstances, destinationEntityInstance, association, lobSystemInstance);
		}

		// Token: 0x060213B5 RID: 136117 RVA: 0x00B866BC File Offset: 0x00B848BC
		public IEntityInstanceEnumerator FindSpecificMultiple(IList<Identity> identities, string bulkSpecificFinderName, ILobSystemInstance lsi, OperationMode mode)
		{
			return EntityRuntime.Instance.FindSpecificMultiple(this, identities, bulkSpecificFinderName, lsi, mode);
		}

		// Token: 0x060213B6 RID: 136118 RVA: 0x00B866CE File Offset: 0x00B848CE
		public IEntityInstanceEnumerator FindSpecificMultiple(IList<Identity> identities, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.FindSpecificMultiple(this, identities, lsi);
		}

		// Token: 0x060213B7 RID: 136119 RVA: 0x00B866DD File Offset: 0x00B848DD
		public IEntityInstanceEnumerator FindSpecificMultiple(IList<Identity> identities, string bulkSpecificFinderName, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.FindSpecificMultiple(this, identities, bulkSpecificFinderName, lsi, this.GetDefaultOperationMode());
		}

		// Token: 0x060213B8 RID: 136120 RVA: 0x00B866F3 File Offset: 0x00B848F3
		public IAssociatedIdSetEnumerator BulkEnumerateAssociatedIds(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IAssociation associatedIdEnumerator, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.BulkEnumerateAssociatedIds(this, sourceEntityInstances, associatedIdEnumerator, lsi);
		}

		// Token: 0x060213B9 RID: 136121 RVA: 0x00B86703 File Offset: 0x00B84903
		public IAssociatedIdSetEnumerator BulkEnumerateAssociatedIds(Microsoft.BusinessData.Runtime.EntityInstanceCollection sourceEntityInstances, IAssociation associatedIdEnumerator, IFilterCollection filters, ILobSystemInstance lsi)
		{
			return EntityRuntime.Instance.BulkEnumerateAssociatedIds(this, sourceEntityInstances, associatedIdEnumerator, filters, lsi);
		}

		// Token: 0x060213BA RID: 136122 RVA: 0x00B86715 File Offset: 0x00B84915
		public IEntityInstanceEnumerator FindAssociatedMultiple(IList<Microsoft.BusinessData.Runtime.EntityInstanceCollection> sourceEntityInstances, IAssociation association, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindAssociatedMultiple(this, sourceEntityInstances, association, lobSystemInstance);
		}

		// Token: 0x060213BB RID: 136123 RVA: 0x00B86725 File Offset: 0x00B84925
		public IEntityInstanceEnumerator FindAssociatedMultiple(IList<Microsoft.BusinessData.Runtime.EntityInstanceCollection> sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.FindAssociatedMultiple(this, sourceEntityInstances, association, filterCollection, lobSystemInstance, this.GetDefaultOperationMode());
		}

		// Token: 0x060213BC RID: 136124 RVA: 0x00B8673D File Offset: 0x00B8493D
		public IEntityInstanceEnumerator FindAssociatedMultiple(IList<Microsoft.BusinessData.Runtime.EntityInstanceCollection> sourceEntityInstances, IAssociation association, ILobSystemInstance lobSystemInstance, OperationMode mode)
		{
			return EntityRuntime.Instance.FindAssociatedMultiple(this, sourceEntityInstances, association, lobSystemInstance, mode);
		}

		// Token: 0x060213BD RID: 136125 RVA: 0x00B8674F File Offset: 0x00B8494F
		public IEntityInstanceEnumerator FindAssociatedMultiple(IList<Microsoft.BusinessData.Runtime.EntityInstanceCollection> sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance, OperationMode mode)
		{
			return EntityRuntime.Instance.FindAssociatedMultiple(this, sourceEntityInstances, association, filterCollection, lobSystemInstance, mode);
		}

		// Token: 0x060213BE RID: 136126 RVA: 0x00B86763 File Offset: 0x00B84963
		public IEntityInstanceEnumerator BulkEnumerateIdentities(IList<Identity> identities, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.BulkEnumerateIds(this, identities, lobSystemInstance);
		}

		// Token: 0x060213BF RID: 136127 RVA: 0x00B86772 File Offset: 0x00B84972
		public Microsoft.BusinessData.Runtime.Subscription Subscribe(Microsoft.BusinessData.Runtime.EntityEventType eventType, Microsoft.BusinessData.Runtime.NotificationCallback callback, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.Subscribe(this, eventType, callback, lobSystemInstance);
		}

		// Token: 0x060213C0 RID: 136128 RVA: 0x00B86782 File Offset: 0x00B84982
		public Microsoft.BusinessData.Runtime.Subscription Subscribe(Microsoft.BusinessData.Runtime.EntityEventType eventType, Microsoft.BusinessData.Runtime.NotificationCallback callback, string subscriberName, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.Subscribe(this, eventType, callback, subscriberName, lobSystemInstance);
		}

		// Token: 0x060213C1 RID: 136129 RVA: 0x00B86794 File Offset: 0x00B84994
		public Microsoft.BusinessData.Runtime.Subscription Subscribe(Microsoft.BusinessData.Runtime.EntityEventType eventType, Microsoft.BusinessData.Runtime.NotificationCallback notificationCallback, string onBehalfOfUser, string subscriberName, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.Subscribe(this, eventType, notificationCallback, onBehalfOfUser, subscriberName, lobSystemInstance);
		}

		// Token: 0x060213C2 RID: 136130 RVA: 0x00B867A8 File Offset: 0x00B849A8
		public void Unsubscribe(Microsoft.BusinessData.Runtime.Subscription subscription, ILobSystemInstance lobSystemInstance)
		{
			EntityRuntime.Instance.Unsubscribe(this, subscription, lobSystemInstance);
		}

		// Token: 0x060213C3 RID: 136131 RVA: 0x00B867B7 File Offset: 0x00B849B7
		public void Unsubscribe(Microsoft.BusinessData.Runtime.Subscription subscription, string unsubscriberName, ILobSystemInstance lobSystemInstance)
		{
			EntityRuntime.Instance.Unsubscribe(this, subscription, unsubscriberName, lobSystemInstance);
		}

		// Token: 0x060213C4 RID: 136132 RVA: 0x00B867C7 File Offset: 0x00B849C7
		public void Unsubscribe(Microsoft.BusinessData.Runtime.Subscription subscription, string onBehalfOfUser, string unsubscriberName, ILobSystemInstance lobSystemInstance)
		{
			EntityRuntime.Instance.Unsubscribe(this, subscription, onBehalfOfUser, unsubscriberName, lobSystemInstance);
		}

		// Token: 0x060213C5 RID: 136133 RVA: 0x00B867DC File Offset: 0x00B849DC
		public OperationMode GetDefaultOperationMode()
		{
			INamedPropertyDictionary properties = this.GetProperties();
			if (properties.ContainsKey("DoNotDetectConflicts") && this.defaultOperationMode != null)
			{
				bool flag = (bool)properties["DoNotDetectConflicts"];
				this.defaultOperationMode.DoNotDetectConflicts = flag;
			}
			return this.defaultOperationMode;
		}

		// Token: 0x060213C6 RID: 136134 RVA: 0x00B8682A File Offset: 0x00B84A2A
		public long[] CheckAccess(Identity[] entityInstanceIdentityArray, ILobSystemInstance lobSystemInstance)
		{
			return EntityRuntime.Instance.CheckAccess(this, entityInstanceIdentityArray, lobSystemInstance);
		}

		// Token: 0x060213C7 RID: 136135 RVA: 0x00B8683C File Offset: 0x00B84A3C
		object IEntityInternal.ExecuteInternal(ILobSystemInstance lobSystemInstance, ILobSystem lobSystem, IMethodInstance methodInstanceToExecute, IMethod methodToExecute, IParameterCollection nonReturnParameters, ref object[] overrideArgs)
		{
			return EntityRuntime.Instance.ExecuteInternal(this, lobSystemInstance, lobSystem, methodInstanceToExecute, methodToExecute, nonReturnParameters, ref overrideArgs, methodInstanceToExecute.GetFilters());
		}

		// Token: 0x060213C8 RID: 136136 RVA: 0x00B86864 File Offset: 0x00B84A64
		public INamedAssociationGroupDictionary GetAssociationGroups()
		{
			uint[] array = null;
			IAssociationGroupMaterializer associationGroupMaterializer = base.MaterializerFactory.CreateAssociationGroupMaterializer();
			if (this.associationGroups == null || this.associationGroupRelationshipCacheInvalidationStamp != associationGroupMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.associationGroups == null || this.associationGroupRelationshipCacheInvalidationStamp != associationGroupMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = associationGroupMaterializer.GetAssociationGroupIdsForEntityId((uint)base.Id);
						this.associationGroupRelationshipCacheInvalidationStamp = associationGroupMaterializer.RelationshipCacheInvalidationStamp;
						this.associationGroups = null;
					}
				}
			}
			if (this.associationGroups == null || this.associationGroupObjectCacheInvalidationStamp != associationGroupMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.associationGroups == null || this.associationGroupObjectCacheInvalidationStamp != associationGroupMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = associationGroupMaterializer.GetAssociationGroupIdsForEntityId((uint)base.Id);
						}
						this.associationGroups = associationGroupMaterializer.GetNamedAssociationGroupDictionary(array);
						this.associationGroupObjectCacheInvalidationStamp = associationGroupMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.associationGroups;
		}

		// Token: 0x060213C9 RID: 136137 RVA: 0x00B86984 File Offset: 0x00B84B84
		public INamedAssociationDictionary GetDestinationAssociations()
		{
			uint[] array = null;
			IAssociationMaterializer associationMaterializer = base.MaterializerFactory.CreateAssociationMaterializer();
			if (this.destinationAssociations == null || this.associationRelationshipCacheInvalidationStamp != associationMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.destinationAssociations == null || this.associationRelationshipCacheInvalidationStamp != associationMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = associationMaterializer.GetAssociationIdsForDestinationEntityId((uint)base.Id);
						this.sourceAssociations = null;
						this.destinationAssociations = null;
						this.associationRelationshipCacheInvalidationStamp = associationMaterializer.RelationshipCacheInvalidationStamp;
					}
				}
			}
			if (this.destinationAssociations == null || this.associationObjectCacheInvalidationStamp != associationMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.destinationAssociations == null || this.associationObjectCacheInvalidationStamp != associationMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = associationMaterializer.GetAssociationIdsForDestinationEntityId((uint)base.Id);
						}
						this.destinationAssociations = associationMaterializer.GetNamedAssociationDictionary(array);
						this.associationObjectCacheInvalidationStamp = associationMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.destinationAssociations;
		}

		// Token: 0x060213CA RID: 136138 RVA: 0x00B86AAC File Offset: 0x00B84CAC
		public INamedAssociationDictionary GetSourceAssociations()
		{
			uint[] array = null;
			IAssociationMaterializer associationMaterializer = base.MaterializerFactory.CreateAssociationMaterializer();
			if (this.sourceAssociations == null || this.associationRelationshipCacheInvalidationStamp != associationMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.sourceAssociations == null || this.associationRelationshipCacheInvalidationStamp != associationMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = associationMaterializer.GetAssociationIdsForSourceEntityId((uint)base.Id);
						this.destinationAssociations = null;
						this.sourceAssociations = null;
						this.associationRelationshipCacheInvalidationStamp = associationMaterializer.RelationshipCacheInvalidationStamp;
					}
				}
			}
			if (this.sourceAssociations == null || this.associationObjectCacheInvalidationStamp != associationMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.sourceAssociations == null || this.associationObjectCacheInvalidationStamp != associationMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = associationMaterializer.GetAssociationIdsForSourceEntityId((uint)base.Id);
						}
						this.sourceAssociations = associationMaterializer.GetNamedAssociationDictionary(array);
						this.associationObjectCacheInvalidationStamp = associationMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.sourceAssociations;
		}

		// Token: 0x060213CB RID: 136139 RVA: 0x00B86BD4 File Offset: 0x00B84DD4
		public IIdentifierCollection GetIdentifiers()
		{
			uint[] array = null;
			IIdentifierMaterializer identifierMaterializer = base.MaterializerFactory.CreateIdentifierMaterializer();
			if (this.identifiers == null || this.identifierRelationshipCacheInvalidationStamp != identifierMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.identifiers == null || this.identifierRelationshipCacheInvalidationStamp != identifierMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = identifierMaterializer.GetIdentifierIdsForEntity((uint)base.Id);
						this.identifierRelationshipCacheInvalidationStamp = identifierMaterializer.RelationshipCacheInvalidationStamp;
						this.identifiers = null;
					}
				}
			}
			if (this.identifiers == null || this.identifierObjectCacheInvalidationStamp != identifierMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.identifiers == null || this.identifierObjectCacheInvalidationStamp != identifierMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = identifierMaterializer.GetIdentifierIdsForEntity((uint)base.Id);
						}
						this.identifiers = identifierMaterializer.GetIdentifierCollection(array);
						this.identifierObjectCacheInvalidationStamp = identifierMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.identifiers;
		}

		// Token: 0x060213CC RID: 136140 RVA: 0x00B86CF4 File Offset: 0x00B84EF4
		public int GetIdentifierCount()
		{
			return this.GetIdentifiers().Count;
		}

		// Token: 0x060213CD RID: 136141 RVA: 0x00B86D04 File Offset: 0x00B84F04
		protected new void Initialize()
		{
			this.estimatedInstanceCount = 10000U;
			this.defaultOperationMode = null;
			this.identifiers = null;
			this.identifierRelationshipCacheInvalidationStamp = uint.MaxValue;
			this.identifierObjectCacheInvalidationStamp = uint.MaxValue;
			this.destinationAssociations = null;
			this.sourceAssociations = null;
			this.associationRelationshipCacheInvalidationStamp = uint.MaxValue;
			this.associationObjectCacheInvalidationStamp = uint.MaxValue;
		}

		// Token: 0x0401AEEF RID: 110319
		internal const string EstimatedInstanceCountFieldName = "estimatedInstanceCount";

		// Token: 0x0401AEF0 RID: 110320
		internal const string DefaultOperationModeFieldName = "defaultOperationMode";

		// Token: 0x0401AEF1 RID: 110321
		private object syncRoot1 = new object();

		// Token: 0x0401AEF2 RID: 110322
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private uint estimatedInstanceCount;

		// Token: 0x0401AEF3 RID: 110323
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private OperationMode defaultOperationMode;

		// Token: 0x0401AEF4 RID: 110324
		private IdentifierCollection identifiers;

		// Token: 0x0401AEF5 RID: 110325
		private uint identifierRelationshipCacheInvalidationStamp;

		// Token: 0x0401AEF6 RID: 110326
		private uint identifierObjectCacheInvalidationStamp;

		// Token: 0x0401AEF7 RID: 110327
		private NamedAssociationDictionary sourceAssociations;

		// Token: 0x0401AEF8 RID: 110328
		private NamedAssociationDictionary destinationAssociations;

		// Token: 0x0401AEF9 RID: 110329
		private uint associationRelationshipCacheInvalidationStamp;

		// Token: 0x0401AEFA RID: 110330
		private uint associationObjectCacheInvalidationStamp;

		// Token: 0x0401AEFB RID: 110331
		private NamedAssociationGroupDictionary associationGroups;

		// Token: 0x0401AEFC RID: 110332
		private uint associationGroupRelationshipCacheInvalidationStamp;

		// Token: 0x0401AEFD RID: 110333
		private uint associationGroupObjectCacheInvalidationStamp;
	}
}
