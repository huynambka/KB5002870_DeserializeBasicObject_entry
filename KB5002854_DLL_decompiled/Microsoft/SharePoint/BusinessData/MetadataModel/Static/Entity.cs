using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class Entity : DataClass, IEntity, IDataClass, IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct, IEntityEvents, IEntityInternal, IEntityReference
{
	internal const string EstimatedInstanceCountFieldName = "estimatedInstanceCount";

	internal const string DefaultOperationModeFieldName = "defaultOperationMode";

	private object syncRoot1 = new object();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint estimatedInstanceCount;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private OperationMode defaultOperationMode;

	private IdentifierCollection identifiers;

	private uint identifierRelationshipCacheInvalidationStamp;

	private uint identifierObjectCacheInvalidationStamp;

	private NamedAssociationDictionary sourceAssociations;

	private NamedAssociationDictionary destinationAssociations;

	private uint associationRelationshipCacheInvalidationStamp;

	private uint associationObjectCacheInvalidationStamp;

	private NamedAssociationGroupDictionary associationGroups;

	private uint associationGroupRelationshipCacheInvalidationStamp;

	private uint associationGroupObjectCacheInvalidationStamp;

	public long EstimatedInstanceCount => estimatedInstanceCount;

	internal Entity(DatabaseBackedMetadataCatalog metadataCatalog)
		: base(metadataCatalog)
	{
		Initialize();
	}

	internal new static Entity GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
	{
		return (Entity)materializerFactory.CreateEntityMaterializer().GetById(metadataObjectId);
	}

	public IView GetCreatorView(string constructorName)
	{
		return EntityCommon.Instance.GetCreatorView((IEntity)(object)this, constructorName);
	}

	public IView GetUpdaterView(string updaterName)
	{
		return EntityCommon.Instance.GetUpdaterView((IEntity)(object)this, updaterName);
	}

	public IView GetFinderView(string finderName)
	{
		return EntityCommon.Instance.GetFinderView((IEntity)(object)this, finderName);
	}

	public IView GetSpecificFinderView(string specificFinderName)
	{
		return EntityCommon.Instance.GetSpecificFinderView((IEntity)(object)this, specificFinderName);
	}

	public IView GetDefaultSpecificFinderView()
	{
		return EntityCommon.Instance.GetDefaultSpecificFinderView((IEntity)(object)this);
	}

	public IView GetAssociationView(IAssociation association)
	{
		return EntityCommon.Instance.GetAssociationView((IEntity)(object)this, association);
	}

	public IView GetIdentityEnumeratorView()
	{
		return EntityCommon.Instance.GetIdentityEnumeratorView((IEntity)(object)this);
	}

	public IView GetChangedIdentityEnumeratorView()
	{
		return EntityCommon.Instance.GetChangedIdentityEnumeratorView((IEntity)(object)this);
	}

	public IView GetDeletedIdentityEnumeratorView()
	{
		return EntityCommon.Instance.GetDeletedIdentityEnumeratorView((IEntity)(object)this);
	}

	public IView GetBulkSpecificFinderView(string bulkSpecificFinderName)
	{
		return EntityCommon.Instance.GetBulkSpecificFinderView((IEntity)(object)this, bulkSpecificFinderName);
	}

	public IView GetDefaultBulkSpecificFinderView()
	{
		return EntityCommon.Instance.GetDefaultBulkSpecificFinderView((IEntity)(object)this);
	}

	public IView GetBulkIdentityEnumeratorView()
	{
		return EntityCommon.Instance.GetBulkIdentityEnumeratorView((IEntity)(object)this);
	}

	public IEntityInstance FindSpecific(Identity identity, ILobSystemInstance lobSystemInstance)
	{
		return EntityRuntime.Instance.FindSpecific((IEntity)(object)this, identity, lobSystemInstance, GetDefaultOperationMode());
	}

	public IEntityInstance FindSpecific(Identity identity, string specificFinderName, ILobSystemInstance lobSystemInstance)
	{
		return FindSpecific(identity, specificFinderName, lobSystemInstance, GetDefaultOperationMode());
	}

	public IEntityInstance FindSpecific(Identity identity, string specificFinderName, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
	{
		return EntityRuntime.Instance.FindSpecific((IEntity)(object)this, identity, specificFinderName, lobSystemInstance, operationMode);
	}

	public IEntityInstance FindSpecific(object identifierValue, string specificFinderName, ILobSystemInstance lobSystemInstance)
	{
		return EntityRuntime.Instance.FindSpecific((IEntity)(object)this, identifierValue, specificFinderName, lobSystemInstance);
	}

	public IEntityInstance FindSpecific(Identity identity, ILobSystemInstance lobSystemInstance, bool readNow)
	{
		return EntityRuntime.Instance.FindSpecific((IEntity)(object)this, identity, lobSystemInstance, GetDefaultOperationMode(), readNow);
	}

	public IEntityInstance FindSpecific(Identity identity, string specificFinderName, ILobSystemInstance lobSystemInstance, bool readNow)
	{
		return FindSpecific(identity, specificFinderName, lobSystemInstance, GetDefaultOperationMode(), readNow);
	}

	public IEntityInstance FindSpecific(Identity identity, string specificFinderName, ILobSystemInstance lobSystemInstance, OperationMode operationMode, bool readNow)
	{
		return EntityRuntime.Instance.FindSpecific((IEntity)(object)this, identity, specificFinderName, lobSystemInstance, operationMode, readNow);
	}

	public IFilterCollection GetDefaultFinderFilters()
	{
		return EntityRuntime.Instance.GetDefaultFinderFilters((IEntity)(object)this);
	}

	public IEntityInstanceEnumerator FindFiltered(IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
	{
		return EntityRuntime.Instance.FindFiltered((IEntity)(object)this, filterCollection, lobSystemInstance, null);
	}

	public IEntityInstanceEnumerator FindFiltered(IFilterCollection filterCollection, string finderName, ILobSystemInstance lobSystemInstance)
	{
		return EntityRuntime.Instance.FindFiltered((IEntity)(object)this, filterCollection, finderName, lobSystemInstance);
	}

	public IEntityInstanceEnumerator FindFiltered(IFilterCollection filterCollection, string finderName, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
	{
		return EntityRuntime.Instance.FindFiltered((IEntity)(object)this, filterCollection, finderName, lobSystemInstance);
	}

	public IEntityInstanceEnumerator EnumerateIdentities(IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
	{
		return EntityRuntime.Instance.EnumerateIdentities((IEntity)(object)this, filterCollection, lobSystemInstance);
	}

	public IEntityInstanceEnumerator EnumerateChangedIdentities(DateTime timeStamp, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
	{
		return EntityRuntime.Instance.EnumerateChangedIdentities((IEntity)(object)this, timeStamp, filterCollection, lobSystemInstance);
	}

	public IEntityInstanceEnumerator EnumerateDeletedIdentities(DateTime timeStamp, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
	{
		return EntityRuntime.Instance.EnumerateDeletedIdentities((IEntity)(object)this, timeStamp, filterCollection, lobSystemInstance);
	}

	public object ExecuteScalar(string methodInstanceName, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
	{
		return EntityRuntime.Instance.ExecuteScalar((IEntity)(object)this, methodInstanceName, filterCollection, lobSystemInstance);
	}

	public byte[] GetSecurityDescriptor(Identity identity, ILobSystemInstance lobSystemInstance)
	{
		return EntityRuntime.Instance.GetSecurityDescriptor((IEntity)(object)this, identity, lobSystemInstance);
	}

	public Identity Create(IFieldValueDictionary fieldValues, ILobSystemInstance lsi)
	{
		return EntityRuntime.Instance.Create((IEntity)(object)this, fieldValues, null, null, lsi);
	}

	public Identity Create(IFieldValueDictionary fieldValues, Identity identity, ILobSystemInstance lsi)
	{
		return EntityRuntime.Instance.Create((IEntity)(object)this, fieldValues, identity, null, lsi);
	}

	public Identity Create(IFieldValueDictionary fieldValues, AssociationEntityInstancesDictionary aeid, ILobSystemInstance lsi)
	{
		return EntityRuntime.Instance.Create((IEntity)(object)this, fieldValues, null, aeid, lsi);
	}

	public Identity Create(IFieldValueDictionary fieldValues, Identity identity, AssociationEntityInstancesDictionary aeid, ILobSystemInstance lsi)
	{
		return EntityRuntime.Instance.Create((IEntity)(object)this, fieldValues, identity, aeid, lsi);
	}

	public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, ILobSystemInstance lsi)
	{
		return EntityRuntime.Instance.CreateWithFields((IEntity)(object)this, fieldValues, null, null, lsi, GetDefaultOperationMode());
	}

	public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, Identity identity, ILobSystemInstance lsi)
	{
		return EntityRuntime.Instance.CreateWithFields((IEntity)(object)this, fieldValues, identity, null, lsi, GetDefaultOperationMode());
	}

	public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, AssociationEntityInstancesDictionary aeid, ILobSystemInstance lsi)
	{
		return EntityRuntime.Instance.CreateWithFields((IEntity)(object)this, fieldValues, null, aeid, lsi, GetDefaultOperationMode());
	}

	public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, Identity identity, AssociationEntityInstancesDictionary aeid, ILobSystemInstance lsi)
	{
		return EntityRuntime.Instance.CreateWithFields((IEntity)(object)this, fieldValues, identity, aeid, lsi, GetDefaultOperationMode());
	}

	public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, ILobSystemInstance lsi, OperationMode operationMode)
	{
		return EntityRuntime.Instance.CreateWithFields((IEntity)(object)this, fieldValues, null, null, lsi, operationMode);
	}

	public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, Identity identity, ILobSystemInstance lsi, OperationMode operationMode)
	{
		return EntityRuntime.Instance.CreateWithFields((IEntity)(object)this, fieldValues, identity, null, lsi, operationMode);
	}

	public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, AssociationEntityInstancesDictionary aeid, ILobSystemInstance lsi, OperationMode operationMode)
	{
		return EntityRuntime.Instance.CreateWithFields((IEntity)(object)this, fieldValues, null, aeid, lsi, operationMode);
	}

	public EntityInstanceReference CreateWithFields(IFieldValueDictionary fieldValues, Identity identity, AssociationEntityInstancesDictionary aeid, ILobSystemInstance lsi, OperationMode operationMode)
	{
		return EntityRuntime.Instance.CreateWithFields((IEntity)(object)this, fieldValues, identity, aeid, lsi, operationMode);
	}

	public IEntityInstanceEnumerator FindAssociated(EntityInstanceCollection sourceEntityInstances, ILobSystemInstance lobSystemInstance)
	{
		return EntityRuntime.Instance.FindAssociated((IEntity)(object)this, sourceEntityInstances, lobSystemInstance);
	}

	public IEntityInstanceEnumerator FindAssociated(EntityInstanceCollection sourceEntityInstances, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
	{
		return EntityRuntime.Instance.FindAssociated((IEntity)(object)this, sourceEntityInstances, filterCollection, lobSystemInstance, GetDefaultOperationMode());
	}

	public IEntityInstanceEnumerator FindAssociated(EntityInstanceCollection sourceEntityInstances, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
	{
		return EntityRuntime.Instance.FindAssociated((IEntity)(object)this, sourceEntityInstances, filterCollection, lobSystemInstance, operationMode);
	}

	public IEntityInstanceEnumerator FindAssociated(EntityInstanceCollection sourceEntityInstances, IAssociation association, ILobSystemInstance lobSystemInstance)
	{
		return EntityRuntime.Instance.FindAssociated((IEntity)(object)this, sourceEntityInstances, association, lobSystemInstance, GetDefaultOperationMode());
	}

	public IEntityInstanceEnumerator FindAssociated(EntityInstanceCollection sourceEntityInstances, IAssociation association, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
	{
		return EntityRuntime.Instance.FindAssociated((IEntity)(object)this, sourceEntityInstances, association, lobSystemInstance, operationMode);
	}

	public IEntityInstanceEnumerator FindAssociated(EntityInstanceCollection sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
	{
		return EntityRuntime.Instance.FindAssociated((IEntity)(object)this, sourceEntityInstances, association, filterCollection, lobSystemInstance);
	}

	public IEntityInstanceEnumerator FindAssociated(EntityInstanceCollection sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance, OperationMode operationMode)
	{
		return EntityRuntime.Instance.FindAssociated((IEntity)(object)this, sourceEntityInstances, association, filterCollection, lobSystemInstance);
	}

	public void Associate(EntityInstanceCollection sourceEntityInstances, IEntityInstance destinationEntityInstance, IAssociation association, ILobSystemInstance lobSystemInstance)
	{
		EntityRuntime.Instance.AssociateOrDisassociate((IEntity)(object)this, sourceEntityInstances, destinationEntityInstance, association, lobSystemInstance);
	}

	public void Disassociate(EntityInstanceCollection sourceEntityInstances, IEntityInstance destinationEntityInstance, IAssociation association, ILobSystemInstance lobSystemInstance)
	{
		EntityRuntime.Instance.AssociateOrDisassociate((IEntity)(object)this, sourceEntityInstances, destinationEntityInstance, association, lobSystemInstance);
	}

	public IEntityInstanceEnumerator FindSpecificMultiple(IList<Identity> identities, string bulkSpecificFinderName, ILobSystemInstance lsi, OperationMode mode)
	{
		return EntityRuntime.Instance.FindSpecificMultiple((IEntity)(object)this, identities, bulkSpecificFinderName, lsi, mode);
	}

	public IEntityInstanceEnumerator FindSpecificMultiple(IList<Identity> identities, ILobSystemInstance lsi)
	{
		return EntityRuntime.Instance.FindSpecificMultiple((IEntity)(object)this, identities, lsi);
	}

	public IEntityInstanceEnumerator FindSpecificMultiple(IList<Identity> identities, string bulkSpecificFinderName, ILobSystemInstance lsi)
	{
		return EntityRuntime.Instance.FindSpecificMultiple((IEntity)(object)this, identities, bulkSpecificFinderName, lsi, GetDefaultOperationMode());
	}

	public IAssociatedIdSetEnumerator BulkEnumerateAssociatedIds(EntityInstanceCollection sourceEntityInstances, IAssociation associatedIdEnumerator, ILobSystemInstance lsi)
	{
		return EntityRuntime.Instance.BulkEnumerateAssociatedIds((IEntity)(object)this, sourceEntityInstances, associatedIdEnumerator, lsi);
	}

	public IAssociatedIdSetEnumerator BulkEnumerateAssociatedIds(EntityInstanceCollection sourceEntityInstances, IAssociation associatedIdEnumerator, IFilterCollection filters, ILobSystemInstance lsi)
	{
		return EntityRuntime.Instance.BulkEnumerateAssociatedIds((IEntity)(object)this, sourceEntityInstances, associatedIdEnumerator, filters, lsi);
	}

	public IEntityInstanceEnumerator FindAssociatedMultiple(IList<EntityInstanceCollection> sourceEntityInstances, IAssociation association, ILobSystemInstance lobSystemInstance)
	{
		return EntityRuntime.Instance.FindAssociatedMultiple((IEntity)(object)this, sourceEntityInstances, association, lobSystemInstance);
	}

	public IEntityInstanceEnumerator FindAssociatedMultiple(IList<EntityInstanceCollection> sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance)
	{
		return EntityRuntime.Instance.FindAssociatedMultiple((IEntity)(object)this, sourceEntityInstances, association, filterCollection, lobSystemInstance, GetDefaultOperationMode());
	}

	public IEntityInstanceEnumerator FindAssociatedMultiple(IList<EntityInstanceCollection> sourceEntityInstances, IAssociation association, ILobSystemInstance lobSystemInstance, OperationMode mode)
	{
		return EntityRuntime.Instance.FindAssociatedMultiple((IEntity)(object)this, sourceEntityInstances, association, lobSystemInstance, mode);
	}

	public IEntityInstanceEnumerator FindAssociatedMultiple(IList<EntityInstanceCollection> sourceEntityInstances, IAssociation association, IFilterCollection filterCollection, ILobSystemInstance lobSystemInstance, OperationMode mode)
	{
		return EntityRuntime.Instance.FindAssociatedMultiple((IEntity)(object)this, sourceEntityInstances, association, filterCollection, lobSystemInstance, mode);
	}

	public IEntityInstanceEnumerator BulkEnumerateIdentities(IList<Identity> identities, ILobSystemInstance lobSystemInstance)
	{
		return EntityRuntime.Instance.BulkEnumerateIds((IEntity)(object)this, identities, lobSystemInstance);
	}

	public Subscription Subscribe(EntityEventType eventType, NotificationCallback callback, ILobSystemInstance lobSystemInstance)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return EntityRuntime.Instance.Subscribe((IEntity)(object)this, eventType, callback, lobSystemInstance);
	}

	public Subscription Subscribe(EntityEventType eventType, NotificationCallback callback, string subscriberName, ILobSystemInstance lobSystemInstance)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return EntityRuntime.Instance.Subscribe((IEntity)(object)this, eventType, callback, subscriberName, lobSystemInstance);
	}

	public Subscription Subscribe(EntityEventType eventType, NotificationCallback notificationCallback, string onBehalfOfUser, string subscriberName, ILobSystemInstance lobSystemInstance)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return EntityRuntime.Instance.Subscribe((IEntity)(object)this, eventType, notificationCallback, onBehalfOfUser, subscriberName, lobSystemInstance);
	}

	public void Unsubscribe(Subscription subscription, ILobSystemInstance lobSystemInstance)
	{
		EntityRuntime.Instance.Unsubscribe((IEntity)(object)this, subscription, lobSystemInstance);
	}

	public void Unsubscribe(Subscription subscription, string unsubscriberName, ILobSystemInstance lobSystemInstance)
	{
		EntityRuntime.Instance.Unsubscribe((IEntity)(object)this, subscription, unsubscriberName, lobSystemInstance);
	}

	public void Unsubscribe(Subscription subscription, string onBehalfOfUser, string unsubscriberName, ILobSystemInstance lobSystemInstance)
	{
		EntityRuntime.Instance.Unsubscribe((IEntity)(object)this, subscription, onBehalfOfUser, unsubscriberName, lobSystemInstance);
	}

	public OperationMode GetDefaultOperationMode()
	{
		INamedPropertyDictionary val = GetProperties();
		bool flag = false;
		if (((IReadOnlyDictionary<string, object>)(object)val).ContainsKey("DoNotDetectConflicts") && defaultOperationMode != null)
		{
			flag = (bool)((IReadOnlyDictionary<string, object>)(object)val)["DoNotDetectConflicts"];
			defaultOperationMode.DoNotDetectConflicts = flag;
		}
		return defaultOperationMode;
	}

	public long[] CheckAccess(Identity[] entityInstanceIdentityArray, ILobSystemInstance lobSystemInstance)
	{
		return EntityRuntime.Instance.CheckAccess((IEntity)(object)this, entityInstanceIdentityArray, lobSystemInstance);
	}

	object IEntityInternal.ExecuteInternal(ILobSystemInstance lobSystemInstance, ILobSystem lobSystem, IMethodInstance methodInstanceToExecute, IMethod methodToExecute, IParameterCollection nonReturnParameters, ref object[] overrideArgs)
	{
		return EntityRuntime.Instance.ExecuteInternal((IDataClass)(object)this, lobSystemInstance, lobSystem, methodInstanceToExecute, methodToExecute, nonReturnParameters, ref overrideArgs, methodInstanceToExecute.GetFilters());
	}

	public INamedAssociationGroupDictionary GetAssociationGroups()
	{
		uint[] array = null;
		IAssociationGroupMaterializer associationGroupMaterializer = base.MaterializerFactory.CreateAssociationGroupMaterializer();
		if (associationGroups == null || associationGroupRelationshipCacheInvalidationStamp != associationGroupMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (associationGroups == null || associationGroupRelationshipCacheInvalidationStamp != associationGroupMaterializer.RelationshipCacheInvalidationStamp)
				{
					array = associationGroupMaterializer.GetAssociationGroupIdsForEntityId((uint)base.Id);
					associationGroupRelationshipCacheInvalidationStamp = associationGroupMaterializer.RelationshipCacheInvalidationStamp;
					associationGroups = null;
				}
			}
		}
		if (associationGroups == null || associationGroupObjectCacheInvalidationStamp != associationGroupMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (associationGroups == null || associationGroupObjectCacheInvalidationStamp != associationGroupMaterializer.ObjectCacheInvalidationStamp)
				{
					if (array == null)
					{
						array = associationGroupMaterializer.GetAssociationGroupIdsForEntityId((uint)base.Id);
					}
					associationGroups = associationGroupMaterializer.GetNamedAssociationGroupDictionary(array);
					associationGroupObjectCacheInvalidationStamp = associationGroupMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (INamedAssociationGroupDictionary)(object)associationGroups;
	}

	public INamedAssociationDictionary GetDestinationAssociations()
	{
		uint[] array = null;
		IAssociationMaterializer associationMaterializer = base.MaterializerFactory.CreateAssociationMaterializer();
		if (destinationAssociations == null || associationRelationshipCacheInvalidationStamp != associationMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (destinationAssociations == null || associationRelationshipCacheInvalidationStamp != associationMaterializer.RelationshipCacheInvalidationStamp)
				{
					array = associationMaterializer.GetAssociationIdsForDestinationEntityId((uint)base.Id);
					sourceAssociations = null;
					destinationAssociations = null;
					associationRelationshipCacheInvalidationStamp = associationMaterializer.RelationshipCacheInvalidationStamp;
				}
			}
		}
		if (destinationAssociations == null || associationObjectCacheInvalidationStamp != associationMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (destinationAssociations == null || associationObjectCacheInvalidationStamp != associationMaterializer.ObjectCacheInvalidationStamp)
				{
					if (array == null)
					{
						array = associationMaterializer.GetAssociationIdsForDestinationEntityId((uint)base.Id);
					}
					destinationAssociations = associationMaterializer.GetNamedAssociationDictionary(array);
					associationObjectCacheInvalidationStamp = associationMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (INamedAssociationDictionary)(object)destinationAssociations;
	}

	public INamedAssociationDictionary GetSourceAssociations()
	{
		uint[] array = null;
		IAssociationMaterializer associationMaterializer = base.MaterializerFactory.CreateAssociationMaterializer();
		if (sourceAssociations == null || associationRelationshipCacheInvalidationStamp != associationMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (sourceAssociations == null || associationRelationshipCacheInvalidationStamp != associationMaterializer.RelationshipCacheInvalidationStamp)
				{
					array = associationMaterializer.GetAssociationIdsForSourceEntityId((uint)base.Id);
					destinationAssociations = null;
					sourceAssociations = null;
					associationRelationshipCacheInvalidationStamp = associationMaterializer.RelationshipCacheInvalidationStamp;
				}
			}
		}
		if (sourceAssociations == null || associationObjectCacheInvalidationStamp != associationMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (sourceAssociations == null || associationObjectCacheInvalidationStamp != associationMaterializer.ObjectCacheInvalidationStamp)
				{
					if (array == null)
					{
						array = associationMaterializer.GetAssociationIdsForSourceEntityId((uint)base.Id);
					}
					sourceAssociations = associationMaterializer.GetNamedAssociationDictionary(array);
					associationObjectCacheInvalidationStamp = associationMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (INamedAssociationDictionary)(object)sourceAssociations;
	}

	public IIdentifierCollection GetIdentifiers()
	{
		uint[] array = null;
		IIdentifierMaterializer identifierMaterializer = base.MaterializerFactory.CreateIdentifierMaterializer();
		if (identifiers == null || identifierRelationshipCacheInvalidationStamp != identifierMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (identifiers == null || identifierRelationshipCacheInvalidationStamp != identifierMaterializer.RelationshipCacheInvalidationStamp)
				{
					array = identifierMaterializer.GetIdentifierIdsForEntity((uint)base.Id);
					identifierRelationshipCacheInvalidationStamp = identifierMaterializer.RelationshipCacheInvalidationStamp;
					identifiers = null;
				}
			}
		}
		if (identifiers == null || identifierObjectCacheInvalidationStamp != identifierMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (identifiers == null || identifierObjectCacheInvalidationStamp != identifierMaterializer.ObjectCacheInvalidationStamp)
				{
					if (array == null)
					{
						array = identifierMaterializer.GetIdentifierIdsForEntity((uint)base.Id);
					}
					identifiers = identifierMaterializer.GetIdentifierCollection(array);
					identifierObjectCacheInvalidationStamp = identifierMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (IIdentifierCollection)(object)identifiers;
	}

	public int GetIdentifierCount()
	{
		return ((IReadOnlyCollection<IIdentifier>)(object)GetIdentifiers()).Count;
	}

	protected new void Initialize()
	{
		estimatedInstanceCount = 10000u;
		defaultOperationMode = null;
		identifiers = null;
		identifierRelationshipCacheInvalidationStamp = uint.MaxValue;
		identifierObjectCacheInvalidationStamp = uint.MaxValue;
		destinationAssociations = null;
		sourceAssociations = null;
		associationRelationshipCacheInvalidationStamp = uint.MaxValue;
		associationObjectCacheInvalidationStamp = uint.MaxValue;
	}
}
