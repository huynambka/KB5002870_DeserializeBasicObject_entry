using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AnalysisServices.Core;
using Microsoft.AnalysisServices.Tabular.DataRefresh;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class Model : NamedMetadataObject, INotifyObjectIdChange
{
	internal class Body : NamedMetadataObjectBody<Model>
	{
		internal string Name;

		internal string Description;

		internal string StorageLocation;

		internal ModeType DefaultMode;

		internal DataViewType DefaultDataView;

		internal string Culture;

		internal string Collation;

		internal DateTime ModifiedTime;

		internal DateTime StructureModifiedTime;

		public Body(Model owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			StructureModifiedTime = DateTime.MinValue;
		}

		internal bool IsEqualTo(Body other, CopyContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(Name, other.Name))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(Description, other.Description))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(StorageLocation, other.StorageLocation))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(DefaultMode, other.DefaultMode))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(DefaultDataView, other.DefaultDataView))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(Culture, other.Culture))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(Collation, other.Collation))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(StructureModifiedTime, other.StructureModifiedTime))
			{
				return false;
			}
			return true;
		}

		internal void CopyFrom(Body other, CopyContext context)
		{
			if ((context.Flags & CopyFlags.CloningBody) == CopyFlags.CloningBody)
			{
				CopyFrom(other);
				return;
			}
			base.Owner.Name = other.Name;
			Description = other.Description;
			StorageLocation = other.StorageLocation;
			DefaultMode = other.DefaultMode;
			DefaultDataView = other.DefaultDataView;
			if (!string.IsNullOrEmpty(other.Culture))
			{
				Culture = other.Culture;
			}
			if (!string.IsNullOrEmpty(other.Collation))
			{
				Collation = other.Collation;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModifiedTime = other.ModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				StructureModifiedTime = other.StructureModifiedTime;
			}
		}

		internal void CopyFrom(Body other)
		{
			Name = other.Name;
			Description = other.Description;
			StorageLocation = other.StorageLocation;
			DefaultMode = other.DefaultMode;
			DefaultDataView = other.DefaultDataView;
			Culture = other.Culture;
			Collation = other.Collation;
			ModifiedTime = other.ModifiedTime;
			StructureModifiedTime = other.StructureModifiedTime;
		}

		public override void CopyFrom(MetadataObjectBody<Model> other, CopyContext context)
		{
			base.CopyFrom(other, context);
			CopyFrom((Body)other, context);
		}

		internal void CompareWith(Body other, CompareContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(Name, other.Name))
			{
				PropertyFlags propertyFlags = (base.RenameRequestedThroughAPI ? PropertyFlags.User : PropertyFlags.DdlAndUser);
				context.RegisterPropertyChange(base.Owner, "Name", typeof(string), propertyFlags, other.Name, Name);
			}
			if (!PropertyHelper.AreValuesIdentical(Description, other.Description))
			{
				context.RegisterPropertyChange(base.Owner, "Description", typeof(string), PropertyFlags.DdlAndUser, other.Description, Description);
			}
			if (!PropertyHelper.AreValuesIdentical(StorageLocation, other.StorageLocation))
			{
				context.RegisterPropertyChange(base.Owner, "StorageLocation", typeof(string), PropertyFlags.DdlAndUser, other.StorageLocation, StorageLocation);
			}
			if (!PropertyHelper.AreValuesIdentical(DefaultMode, other.DefaultMode))
			{
				context.RegisterPropertyChange(base.Owner, "DefaultMode", typeof(ModeType), PropertyFlags.DdlAndUser, other.DefaultMode, DefaultMode);
			}
			if (!PropertyHelper.AreValuesIdentical(DefaultDataView, other.DefaultDataView))
			{
				context.RegisterPropertyChange(base.Owner, "DefaultDataView", typeof(DataViewType), PropertyFlags.DdlAndUser, other.DefaultDataView, DefaultDataView);
			}
			if (!PropertyHelper.AreValuesIdentical(Culture, other.Culture))
			{
				context.RegisterPropertyChange(base.Owner, "Culture", typeof(string), PropertyFlags.DdlAndUser, other.Culture, Culture);
			}
			if (!PropertyHelper.AreValuesIdentical(Collation, other.Collation))
			{
				context.RegisterPropertyChange(base.Owner, "Collation", typeof(string), PropertyFlags.DdlAndUser, other.Collation, Collation);
			}
			if (!PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "ModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ModifiedTime, ModifiedTime);
			}
			if (!PropertyHelper.AreValuesIdentical(StructureModifiedTime, other.StructureModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "StructureModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.StructureModifiedTime, StructureModifiedTime);
			}
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	private Dictionary<ObjectId, MetadataObject> objectMap = new Dictionary<ObjectId, MetadataObject>();

	private Dictionary<ObjectId, MetadataObject> mapAddedObjectsByIdSinceBeginTx = new Dictionary<ObjectId, MetadataObject>();

	private Dictionary<ObjectId, MetadataObject> mapDeletedObjectsByIdSinceBeginTx = new Dictionary<ObjectId, MetadataObject>();

	private Dictionary<ObjectId, MetadataObject> mapAddedObjectsByIdSinceSync = new Dictionary<ObjectId, MetadataObject>();

	private Dictionary<ObjectId, MetadataObject> mapDeletedObjectsByIdSinceSync = new Dictionary<ObjectId, MetadataObject>();

	private Database database;

	internal Body body;

	private TableCollection _Tables;

	private RelationshipCollection _Relationships;

	private DataSourceCollection _DataSources;

	private PerspectiveCollection _Perspectives;

	private CultureCollection _Cultures;

	private ModelRoleCollection _Roles;

	private ModelAnnotationCollection _Annotations;

	public Database Database
	{
		get
		{
			return database;
		}
		internal set
		{
			if (value != null && ((ModelComponent)value).GetCompatibilityLevel() < base.CompatLevelRequirement)
			{
				throw new InvalidOperationException(TomSR.Exception_CompatLevelIsNotSupported(((ModelComponent)value).GetCompatibilityLevel().ToString(), base.CompatLevelRequirement.ToString(), base.CompatLevelRequestingPath));
			}
			database = value;
		}
	}

	public Server Server
	{
		get
		{
			if (database != null)
			{
				return database.Parent;
			}
			return null;
		}
	}

	internal new TxManager TxManager { get; set; }

	internal bool IsInTransaction
	{
		get
		{
			if (Server != null)
			{
				return Server.IsInTransactionInternal();
			}
			return false;
		}
	}

	internal long Version { get; set; }

	public bool HasLocalChanges
	{
		get
		{
			if (TxManager != null)
			{
				TxSavepoint currentSavepoint = TxManager.CurrentSavepoint;
				return currentSavepoint.Name == "Modified";
			}
			return false;
		}
	}

	public override ObjectType ObjectType => ObjectType.Model;

	public override MetadataObject Parent
	{
		get
		{
			return null;
		}
		internal set
		{
			if (value != null)
			{
				throw Utils.CreateOopsException("Cannot set Model's parent because Model is a top-level metadata object");
			}
		}
	}

	internal override ObjectId ParentId => ObjectId.Null;

	internal override IMetadataObjectBody _Body
	{
		get
		{
			return body;
		}
		set
		{
			body = (Body)value;
		}
	}

	public TableCollection Tables => _Tables;

	public RelationshipCollection Relationships => _Relationships;

	public DataSourceCollection DataSources => _DataSources;

	public PerspectiveCollection Perspectives => _Perspectives;

	public CultureCollection Cultures => _Cultures;

	public ModelRoleCollection Roles => _Roles;

	public ModelAnnotationCollection Annotations => _Annotations;

	public override string Name
	{
		get
		{
			return body.Name;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Name, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Name", typeof(string), body.Name, value);
				string name = body.Name;
				body.Name = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Name", typeof(string), name, value);
			}
		}
	}

	public string Description
	{
		get
		{
			return body.Description;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Description, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Description", typeof(string), body.Description, value);
				string description = body.Description;
				body.Description = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Description", typeof(string), description, value);
			}
		}
	}

	public string StorageLocation
	{
		get
		{
			return body.StorageLocation;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.StorageLocation, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "StorageLocation", typeof(string), body.StorageLocation, value);
				string storageLocation = body.StorageLocation;
				body.StorageLocation = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "StorageLocation", typeof(string), storageLocation, value);
			}
		}
	}

	public ModeType DefaultMode
	{
		get
		{
			return body.DefaultMode;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.DefaultMode, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "DefaultMode", typeof(ModeType), body.DefaultMode, value);
				ModeType defaultMode = body.DefaultMode;
				body.DefaultMode = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "DefaultMode", typeof(ModeType), defaultMode, value);
			}
		}
	}

	public DataViewType DefaultDataView
	{
		get
		{
			return body.DefaultDataView;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.DefaultDataView, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "DefaultDataView", typeof(DataViewType), body.DefaultDataView, value);
				DataViewType defaultDataView = body.DefaultDataView;
				body.DefaultDataView = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "DefaultDataView", typeof(DataViewType), defaultDataView, value);
			}
		}
	}

	public string Culture
	{
		get
		{
			return body.Culture;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Culture, value))
			{
				OnPropertySettingCulture(value);
				ObjectChangeTracker.RegisterPropertyChanging(this, "Culture", typeof(string), body.Culture, value);
				string culture = body.Culture;
				body.Culture = value;
				OnPropertySetCulture(value);
				ObjectChangeTracker.RegisterPropertyChanged(this, "Culture", typeof(string), culture, value);
			}
		}
	}

	public string Collation
	{
		get
		{
			return body.Collation;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Collation, value))
			{
				OnPropertySettingCollation(value);
				ObjectChangeTracker.RegisterPropertyChanging(this, "Collation", typeof(string), body.Collation, value);
				string collation = body.Collation;
				body.Collation = value;
				OnPropertySetCollation(value);
				ObjectChangeTracker.RegisterPropertyChanged(this, "Collation", typeof(string), collation, value);
			}
		}
	}

	public DateTime ModifiedTime
	{
		get
		{
			return body.ModifiedTime;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.ModifiedTime, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "ModifiedTime", typeof(DateTime), body.ModifiedTime, value);
				DateTime modifiedTime = body.ModifiedTime;
				body.ModifiedTime = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "ModifiedTime", typeof(DateTime), modifiedTime, value);
			}
		}
	}

	public DateTime StructureModifiedTime
	{
		get
		{
			return body.StructureModifiedTime;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.StructureModifiedTime, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "StructureModifiedTime", typeof(DateTime), body.StructureModifiedTime, value);
				DateTime structureModifiedTime = body.StructureModifiedTime;
				body.StructureModifiedTime = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "StructureModifiedTime", typeof(DateTime), structureModifiedTime, value);
			}
		}
	}

	private void OnAfterConstructor()
	{
		base.Id = ObjectId.Model;
	}

	public ModelOperationResult Sync()
	{
		if (Server == null)
		{
			throw new InvalidOperationException(TomSR.Exception_CannotSyncModelDisconnected);
		}
		if (TxManager.CurrentSavepoint.Name != "Synced")
		{
			throw new InvalidOperationException(TomSR.Exception_CannotSyncModelModified);
		}
		if (Server.IsInTransactionInternal() && Server.CurrentTransaction.ModifiedDatabase != null && Server.CurrentTransaction.ModifiedDatabase != database)
		{
			throw new InvalidOperationException(TomSR.Exception_CannotSyncModelAnotherModelInTransaction);
		}
		if (Server.IsInTransactionInternal() && Server.CurrentTransaction.ModifiedDatabase == null)
		{
			Server.CurrentTransaction.ModifiedDatabase = database;
			TxManager.CurrentSavepoint.Name = "BeginTransaction";
			TxManager.AddSavepoint("Synced");
		}
		bool captureXml = Server.CaptureXml;
		try
		{
			Server.CaptureXml = false;
			Model model = DdlUtil.DiscoverModel(database);
			TxManager.AddSavepoint("SyncedMostRecent");
			TxSavepoint currentSavepoint = TxManager.CurrentSavepoint;
			CopyFrom(model, CopyFlags.IncludeObjectIds);
			Version = model.Version;
			TxManager.GetSyncedSavepoint();
			ObjectChangelist deltaFromPrevious = currentSavepoint.GetDeltaFromPrevious();
			ObjectImpact impact = deltaFromPrevious.ConvertToImpact();
			currentSavepoint.MergeWithPreviousSavepoint();
			currentSavepoint.Name = "Synced";
			ModelOperationResult modelOperationResult = new ModelOperationResult();
			modelOperationResult.Impact = impact;
			modelOperationResult.XmlaResults = null;
			return modelOperationResult;
		}
		finally
		{
			Server.CaptureXml = captureXml;
		}
	}

	public ModelOperationResult SaveChanges()
	{
		return SaveChanges(SaveFlags.Default);
	}

	public ModelOperationResult SaveChanges(SaveFlags saveFlags)
	{
		return SaveChanges(new SaveOptions
		{
			SaveFlags = saveFlags
		});
	}

	public ModelOperationResult SaveChanges(SaveOptions saveOptions)
	{
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		if (saveOptions == null)
		{
			throw new ArgumentNullException("saveOptions");
		}
		if (Server == null)
		{
			throw new InvalidOperationException(TomSR.Exception_CannotSaveChangesDisconnectedModel);
		}
		if (Server.IsInTransactionInternal() && Server.CurrentTransaction.ModifiedDatabase != null && Server.CurrentTransaction.ModifiedDatabase != database)
		{
			throw new InvalidOperationException(TomSR.Exception_CannotSaveChangeAnotherModelInTransaction);
		}
		if ((saveOptions.SaveFlags & SaveFlags.DelayValidation) == SaveFlags.DelayValidation && (saveOptions.SaveFlags & SaveFlags.ForceValidation) == SaveFlags.ForceValidation)
		{
			throw new InvalidOperationException(TomSR.Exception_ValidationFlagsSimultaneousUse);
		}
		if (!Server.IsInTransactionInternal() && (saveOptions.SaveFlags & (SaveFlags.DelayValidation | SaveFlags.ForceValidation)) != SaveFlags.Default)
		{
			throw new InvalidOperationException(TomSR.Exception_ValidationFlagsOutsideTransaction);
		}
		XmlaResultCollection xmlaResults = null;
		if (Server.CaptureXml)
		{
			IEnumerable<string> saveModelChangesScriptAsCommandTextSequence = ExecuteUtil.GetSaveModelChangesScriptAsCommandTextSequence(saveOptions, database, TxManager);
			foreach (string item in saveModelChangesScriptAsCommandTextSequence)
			{
				Server.Execute(item);
			}
		}
		else
		{
			string saveModelChangesScriptAsBatch = ExecuteUtil.GetSaveModelChangesScriptAsBatch(saveOptions, database, TxManager);
			if (!ExecuteUtil.TryExecuteXmla(saveModelChangesScriptAsBatch, database, this, TxManager, out xmlaResults))
			{
				throw new OperationException(TomSR.Exception_SaveModelChangesFailed(xmlaResults.GetAggregatedMessage()), xmlaResults, saveModelChangesScriptAsBatch);
			}
		}
		ObjectImpact impact = CompleteModelChanges(TxManager);
		ModelOperationResult modelOperationResult = new ModelOperationResult();
		modelOperationResult.Impact = impact;
		modelOperationResult.XmlaResults = xmlaResults;
		return modelOperationResult;
	}

	public ModelOperationResult ExecuteXmla(string xmlaRequest)
	{
		if (Server == null)
		{
			throw new InvalidOperationException(TomSR.Exception_CannotExecuteXmlaDisconnectedModel);
		}
		if (Server.IsInTransactionInternal() && Server.CurrentTransaction.ModifiedDatabase != null && Server.CurrentTransaction.ModifiedDatabase != database)
		{
			throw new InvalidOperationException(TomSR.Exception_CannotExecuteXmlaAnotherModelInTransaction);
		}
		return ExecuteUtil.ExecuteXmla(xmlaRequest, database, this, TxManager);
	}

	public void UndoLocalChanges()
	{
		if (TxManager == null)
		{
			throw new InvalidOperationException(TomSR.Exception_CannotUndoChangesDisconnectedModel);
		}
		TxSavepoint currentSavepoint = TxManager.CurrentSavepoint;
		TxSavepoint syncedSavepoint = TxManager.GetSyncedSavepoint();
		TxSavepoint beginTxSavepoint = TxManager.GetBeginTxSavepoint();
		if (currentSavepoint != syncedSavepoint && currentSavepoint != beginTxSavepoint)
		{
			if (currentSavepoint.Prev != syncedSavepoint && currentSavepoint.Prev != beginTxSavepoint)
			{
				throw Utils.CreateOopsException("Cannot undo model changes, because a savepoint to revert to cannot be found.");
			}
			TxManager.RevertToSavepoint(currentSavepoint.Prev);
			RevertObjectMapToSyncedState();
		}
	}

	internal void RollbackTransaction()
	{
		if (TxManager == null)
		{
			throw Utils.CreateOopsException("Cannot rollback transaction. This Model does not have any save points created.");
		}
		TxSavepoint beginTxSavepoint = TxManager.GetBeginTxSavepoint();
		if (beginTxSavepoint == null)
		{
			throw Utils.CreateOopsException("Cannot rollback transaction. Can't find 'BeginTransaction' savepoint.");
		}
		TxManager.RevertToSavepoint(beginTxSavepoint);
		beginTxSavepoint.Name = "Synced";
		RevertObjectMapToBeginTxState();
	}

	internal ObjectImpact CompleteTransaction()
	{
		if (TxManager == null)
		{
			throw Utils.CreateOopsException("Cannot complete transaction. This Model does not have any save points created.");
		}
		TxSavepoint beginTxSavepoint = TxManager.GetBeginTxSavepoint();
		if (beginTxSavepoint == null)
		{
			throw Utils.CreateOopsException("Cannot complete transaction. Can't find 'BeginTransaction' savepoint.");
		}
		if (TxManager.CurrentSavepoint == beginTxSavepoint)
		{
			TxManager.CurrentSavepoint.Name = "Synced";
			return ObjectImpact.Empty;
		}
		while (TxManager.CurrentSavepoint.Prev != beginTxSavepoint)
		{
			TxManager.CurrentSavepoint.MergeWithPreviousSavepoint();
		}
		ObjectChangelist deltaFromPrevious = TxManager.CurrentSavepoint.GetDeltaFromPrevious();
		ObjectImpact result = deltaFromPrevious.ConvertToImpact();
		TxManager.CurrentSavepoint.MergeWithPreviousSavepoint();
		TxManager.CurrentSavepoint.DropPreviousSavepoints();
		TxManager.CurrentSavepoint.Name = "Synced";
		mapDeletedObjectsByIdSinceBeginTx.Clear();
		mapDeletedObjectsByIdSinceSync.Clear();
		mapAddedObjectsByIdSinceBeginTx.Clear();
		mapAddedObjectsByIdSinceSync.Clear();
		return result;
	}

	internal ObjectChangelist GetChangelistFromCurrentSavepoint()
	{
		Utils.Verify(TxManager != null && TxManager.CurrentSavepoint != null, "GetChangelistFromCurrentSavepoint is called when there is no current savepoint");
		TxSavepoint currentSavepoint = TxManager.CurrentSavepoint;
		return currentSavepoint.GetDeltaFromPrevious();
	}

	internal void AddModelTreeIntoCurrentSavepoint()
	{
		TxSavepoint currentSavepoint = TxManager.CurrentSavepoint;
		ObjectChangeTracker.RegisterAddedSubtreeWithSavepoint(currentSavepoint, this);
	}

	internal void ApplyImpact(ServerImpact impact)
	{
		if (TxManager.CurrentSavepoint != null)
		{
			TxManager.CurrentSavepoint.AnyRenameRequestedThroughAPI = false;
			TxManager.CurrentSavepoint.AllMergePartitionsRequestedTables.Clear();
		}
		HandleImpactDeletedObjects(impact);
		HandleImpactAffectedObjects(impact);
		if (impact.CurrentModelVersion > 0)
		{
			Version = impact.CurrentModelVersion;
		}
	}

	internal void HandleImpactDeletedObjects(ServerImpact impact)
	{
		foreach (ObjectId deletedObjectId in impact.DeletedObjectIds)
		{
			if ((!objectMap.ContainsKey(deletedObjectId) && !mapDeletedObjectsByIdSinceBeginTx.ContainsKey(deletedObjectId) && !mapDeletedObjectsByIdSinceSync.ContainsKey(deletedObjectId)) || !objectMap.ContainsKey(deletedObjectId))
			{
				continue;
			}
			MetadataObject objToDelete = objectMap[deletedObjectId];
			if (objToDelete.ParentCollection != null)
			{
				objToDelete.ParentCollection.Remove(objToDelete);
				continue;
			}
			if (objToDelete.Parent == null)
			{
				throw Utils.CreateOopsException("Model can't be deleted from the Database");
			}
			ObjectChangeTracker.RegisterUpcomingPropertyChange(objToDelete.Parent);
			IObjectLink objectLink = (from link in objToDelete.Parent.GetChildLinks()
				where link.ObjectId == objToDelete.Id
				select link).SingleOrDefault();
			if (objectLink != null)
			{
				objectLink.Object = null;
			}
		}
	}

	internal void HandleImpactAffectedObjects(ServerImpact impact)
	{
		Dictionary<ObjectId, MetadataObject> dictionary = new Dictionary<ObjectId, MetadataObject>();
		foreach (MetadataObject affectedObject in impact.AffectedObjects)
		{
			dictionary[affectedObject.Id] = affectedObject;
		}
		foreach (MetadataObject affectedObject2 in impact.AffectedObjects)
		{
			affectedObject2.ResolveLinks(dictionary, throwIfCantResolve: false);
		}
		List<MetadataObject> list = impact.AffectedObjects.Where((MetadataObject obj) => obj.Parent == null).ToList();
		list.Sort((MetadataObject o1, MetadataObject o2) => ObjectTreeHelper.GetObjectTypeTopologicalOrder(o1.ObjectType) - ObjectTreeHelper.GetObjectTypeTopologicalOrder(o2.ObjectType));
		CopyFlags copyFlags = CopyFlags.IncludeObjectIds | CopyFlags.DontResolveCrossLinks;
		if (!impact.ContainsFullModel)
		{
			copyFlags |= CopyFlags.Incremental;
		}
		CopyContext copyContext = new CopyContext(copyFlags);
		foreach (MetadataObject item in list)
		{
			MergeAffectedSubtree(item, copyContext);
		}
		foreach (MetadataObject copiedObject in copyContext.CopiedObjects)
		{
			copiedObject.ResolveCrossLinks(objectMap, throwIfCantResolve: true);
		}
	}

	internal void MergeAffectedSubtree(MetadataObject affectedSubtreeRoot, CopyContext mergeCopyContext)
	{
		Utils.Verify(!affectedSubtreeRoot.Id.IsNull, "Every object from AffectedObjects list must have an Id. It's coming from Server and Server must always assign Id.");
		MetadataObject metadataObject = null;
		if (objectMap.ContainsKey(affectedSubtreeRoot.Id))
		{
			metadataObject = objectMap[affectedSubtreeRoot.Id];
		}
		else
		{
			ObjectId parentId = affectedSubtreeRoot.ParentId;
			Utils.Verify(objectMap.ContainsKey(parentId), "Can't find parent of affected object in Model tree.");
			MetadataObject parent = objectMap[parentId];
			IMetadataObjectCollection parentCollection = affectedSubtreeRoot.GetParentCollection(parent);
			if (parentCollection != null)
			{
				INamedMetadataObjectCollection namedMetadataObjectCollection = parentCollection as INamedMetadataObjectCollection;
				NamedMetadataObject namedMetadataObject = affectedSubtreeRoot as NamedMetadataObject;
				metadataObject = namedMetadataObjectCollection.Find(namedMetadataObject.Name);
				if (metadataObject == null)
				{
					metadataObject = affectedSubtreeRoot.CreateObjectOfSameType();
					namedMetadataObjectCollection.Add(metadataObject);
				}
			}
		}
		metadataObject.CopyFrom(affectedSubtreeRoot, mergeCopyContext);
	}

	internal ObjectImpact CompleteModelChanges(TxManager txManager)
	{
		ObjectImpact result = ObjectImpact.Empty;
		TxSavepoint modifiedSavepoint = txManager.GetModifiedSavepoint();
		TxSavepoint syncedSavepoint = txManager.GetSyncedSavepoint();
		if (syncedSavepoint != txManager.CurrentSavepoint)
		{
			modifiedSavepoint.ClearPendingOperationFlags();
			ObjectChangelist deltaFromPrevious = modifiedSavepoint.GetDeltaFromPrevious();
			result = deltaFromPrevious.ConvertToImpact();
			modifiedSavepoint.MergeWithPreviousSavepoint();
			modifiedSavepoint.Name = "Synced";
		}
		NotifyModelSaved();
		return result;
	}

	void INotifyObjectIdChange.NotifyIdChanging(MetadataObject obj, ObjectId newId)
	{
	}

	void INotifyObjectIdChange.NotifyIdChanged(MetadataObject obj, ObjectId oldId)
	{
		objectMap[obj.Id] = obj;
	}

	internal void NotifySubtreeRemoved(MetadataObject obj)
	{
		if (obj.Id.IsNull)
		{
			return;
		}
		foreach (MetadataObject selfAndAllDescendant in obj.GetSelfAndAllDescendants())
		{
			if (selfAndAllDescendant.Id.IsNull)
			{
				continue;
			}
			objectMap.Remove(selfAndAllDescendant.Id);
			if (TxManager != null)
			{
				mapDeletedObjectsByIdSinceSync[selfAndAllDescendant.Id] = selfAndAllDescendant;
				if (IsInTransaction)
				{
					mapDeletedObjectsByIdSinceBeginTx[selfAndAllDescendant.Id] = selfAndAllDescendant;
				}
			}
		}
	}

	internal void NotifySubtreeAdded(MetadataObject obj)
	{
		if (obj.Id.IsNull)
		{
			return;
		}
		foreach (MetadataObject selfAndAllDescendant in obj.GetSelfAndAllDescendants())
		{
			objectMap[selfAndAllDescendant.Id] = selfAndAllDescendant;
			if (TxManager != null)
			{
				mapAddedObjectsByIdSinceSync[selfAndAllDescendant.Id] = selfAndAllDescendant;
				if (IsInTransaction)
				{
					mapAddedObjectsByIdSinceBeginTx[selfAndAllDescendant.Id] = selfAndAllDescendant;
				}
			}
		}
	}

	internal void NotifyModelSaved()
	{
		mapDeletedObjectsByIdSinceSync.Clear();
		mapAddedObjectsByIdSinceSync.Clear();
	}

	private void RevertObjectMapToSyncedState()
	{
		Dictionary<ObjectId, MetadataObject> dictionary = mapDeletedObjectsByIdSinceSync.Except(mapAddedObjectsByIdSinceSync).ToDictionary((KeyValuePair<ObjectId, MetadataObject> p) => p.Key, (KeyValuePair<ObjectId, MetadataObject> p) => p.Value);
		Dictionary<ObjectId, MetadataObject> dictionary2 = mapAddedObjectsByIdSinceSync.Except(mapDeletedObjectsByIdSinceSync).ToDictionary((KeyValuePair<ObjectId, MetadataObject> p) => p.Key, (KeyValuePair<ObjectId, MetadataObject> p) => p.Value);
		foreach (ObjectId key in dictionary2.Keys)
		{
			mapAddedObjectsByIdSinceBeginTx.Remove(key);
			objectMap.Remove(key);
		}
		foreach (ObjectId key2 in dictionary.Keys)
		{
			mapDeletedObjectsByIdSinceBeginTx.Remove(key2);
			objectMap[key2] = dictionary[key2];
		}
		mapAddedObjectsByIdSinceSync.Clear();
		mapDeletedObjectsByIdSinceSync.Clear();
	}

	private void RevertObjectMapToBeginTxState()
	{
		Dictionary<ObjectId, MetadataObject> dictionary = mapDeletedObjectsByIdSinceBeginTx.Except(mapAddedObjectsByIdSinceBeginTx).ToDictionary((KeyValuePair<ObjectId, MetadataObject> p) => p.Key, (KeyValuePair<ObjectId, MetadataObject> p) => p.Value);
		Dictionary<ObjectId, MetadataObject> dictionary2 = mapAddedObjectsByIdSinceBeginTx.Except(mapDeletedObjectsByIdSinceBeginTx).ToDictionary((KeyValuePair<ObjectId, MetadataObject> p) => p.Key, (KeyValuePair<ObjectId, MetadataObject> p) => p.Value);
		foreach (ObjectId key in dictionary2.Keys)
		{
			objectMap.Remove(key);
		}
		foreach (ObjectId key2 in dictionary.Keys)
		{
			objectMap[key2] = dictionary[key2];
		}
		mapDeletedObjectsByIdSinceBeginTx.Clear();
		mapDeletedObjectsByIdSinceSync.Clear();
		mapAddedObjectsByIdSinceBeginTx.Clear();
		mapAddedObjectsByIdSinceSync.Clear();
	}

	private void OnPropertySettingCulture(string value)
	{
		CanUpdateChildCollections(value, Collation);
	}

	private void OnPropertySettingCollation(string value)
	{
		CanUpdateChildCollections(Culture, value);
	}

	private void CanUpdateChildCollections(string culture, string collation)
	{
		foreach (MetadataObject selfAndAllDescendant in GetSelfAndAllDescendants())
		{
			foreach (IMetadataObjectCollection childrenCollection in selfAndAllDescendant.GetChildrenCollections())
			{
				if (childrenCollection is INamedMetadataObjectCollection)
				{
					ObjectChangeTracker.RegisterCollectionChanging(childrenCollection);
					if (!((INamedMetadataObjectCollection)childrenCollection).CanUpdateCultureInfo(culture, collation))
					{
						throw new ArgumentException(TomSR.Exception_CannotUpdateCultureCollation);
					}
				}
			}
		}
	}

	private void OnPropertySetCulture(string value)
	{
		UpdateChildCollections(value, Collation);
	}

	private void OnPropertySetCollation(string value)
	{
		UpdateChildCollections(Culture, value);
	}

	private void UpdateChildCollections(string culture, string collation)
	{
		foreach (MetadataObject selfAndAllDescendant in GetSelfAndAllDescendants())
		{
			foreach (IMetadataObjectCollection childrenCollection in selfAndAllDescendant.GetChildrenCollections())
			{
				if (childrenCollection is INamedMetadataObjectCollection)
				{
					ObjectChangeTracker.RegisterCollectionChanging(childrenCollection);
					((INamedMetadataObjectCollection)childrenCollection).UpdateCultureInfo(culture, collation);
				}
			}
		}
	}

	internal void DetachFromDatabase()
	{
		database = null;
		MarkAsRemoved();
	}

	internal override string GetFormattedObjectPath()
	{
		return TomSR.ObjectPath_Model_1Arg(Name);
	}

	public Model()
	{
		body = new Body(this);
		body.Name = "Model";
		body.Description = string.Empty;
		body.StorageLocation = string.Empty;
		body.DefaultMode = PropertyHelper.ModeTypeDefaultFromXsd(0);
		body.DefaultDataView = PropertyHelper.DataViewTypeDefaultFromXsd(0);
		body.Culture = string.Empty;
		body.Collation = string.Empty;
		_Tables = new TableCollection(this);
		_Relationships = new RelationshipCollection(this);
		_DataSources = new DataSourceCollection(this);
		_Perspectives = new PerspectiveCollection(this);
		_Cultures = new CultureCollection(this);
		_Roles = new ModelRoleCollection(this);
		_Annotations = new ModelAnnotationCollection(this);
		OnAfterConstructor();
	}

	internal Model(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		body.Name = "Model";
		body.Description = string.Empty;
		body.StorageLocation = string.Empty;
		body.DefaultMode = PropertyHelper.ModeTypeDefaultFromXsd(0);
		body.DefaultDataView = PropertyHelper.DataViewTypeDefaultFromXsd(0);
		body.Culture = string.Empty;
		body.Collation = string.Empty;
		_Tables = new TableCollection(this, comparerInfo);
		_Relationships = new RelationshipCollection(this, comparerInfo);
		_DataSources = new DataSourceCollection(this, comparerInfo);
		_Perspectives = new PerspectiveCollection(this, comparerInfo);
		_Cultures = new CultureCollection(this, comparerInfo);
		_Roles = new ModelRoleCollection(this, comparerInfo);
		_Annotations = new ModelAnnotationCollection(this, comparerInfo);
		OnAfterConstructor();
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new Model();
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return null;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
	}

	internal override void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
	}

	internal override IEnumerable<IMetadataObjectCollection> GetChildrenCollections()
	{
		yield return _Tables;
		yield return _Relationships;
		yield return _DataSources;
		yield return _Perspectives;
		yield return _Cultures;
		yield return _Roles;
		yield return _Annotations;
	}

	internal override IEnumerable<IObjectLink> GetLinks()
	{
		yield break;
	}

	internal void CopyFrom(Model other, CopyContext context)
	{
		base.CopyFrom(other, context);
		if (!body.IsEqualTo(other.body, context))
		{
			ObjectChangeTracker.RegisterUpcomingPropertyChange(this);
		}
		body.CopyFrom(other.body, context);
		if ((context.Flags & CopyFlags.ShallowCopy) != CopyFlags.ShallowCopy)
		{
			Tables.CopyFrom(other.Tables, context);
			Relationships.CopyFrom(other.Relationships, context);
			DataSources.CopyFrom(other.DataSources, context);
			Perspectives.CopyFrom(other.Perspectives, context);
			Cultures.CopyFrom(other.Cultures, context);
			Roles.CopyFrom(other.Roles, context);
			Annotations.CopyFrom(other.Annotations, context);
		}
	}

	internal override void CopyFrom(MetadataObject other, CopyContext context)
	{
		CopyFrom((Model)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(Model other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(Model other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public Model Clone()
	{
		return CloneInternal<Model>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (!string.Equals(body.Name, "Model", StringComparison.Ordinal))
		{
			writer.WriteProperty("Name", body.Name);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Description))
		{
			writer.WriteProperty("Description", body.Description);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.StorageLocation))
		{
			writer.WriteProperty("StorageLocation", body.StorageLocation);
		}
		if (body.DefaultMode != PropertyHelper.ModeTypeDefaultFromXsd(0))
		{
			writer.WriteProperty("DefaultMode", body.DefaultMode);
		}
		if (body.DefaultDataView != PropertyHelper.DataViewTypeDefaultFromXsd(0))
		{
			writer.WriteProperty("DefaultDataView", body.DefaultDataView);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Culture))
		{
			writer.WriteProperty("Culture", body.Culture);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Collation))
		{
			writer.WriteProperty("Collation", body.Collation);
		}
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<string>("Name", out var propValue))
		{
			body.Name = propValue;
		}
		if (reader.TryReadProperty<string>("Description", out var propValue2))
		{
			body.Description = propValue2;
		}
		if (reader.TryReadProperty<string>("StorageLocation", out var propValue3))
		{
			body.StorageLocation = propValue3;
		}
		if (reader.TryReadProperty<ModeType>("DefaultMode", out var propValue4))
		{
			body.DefaultMode = propValue4;
		}
		if (reader.TryReadProperty<DataViewType>("DefaultDataView", out var propValue5))
		{
			body.DefaultDataView = propValue5;
		}
		if (reader.TryReadProperty<string>("Culture", out var propValue6))
		{
			body.Culture = propValue6;
		}
		if (reader.TryReadProperty<string>("Collation", out var propValue7))
		{
			body.Collation = propValue7;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue8))
		{
			body.ModifiedTime = propValue8;
		}
		if (reader.TryReadProperty<DateTime>("StructureModifiedTime", out var propValue9))
		{
			body.StructureModifiedTime = propValue9;
		}
	}

	[Obsolete("Deprecated. Use RequestRefresh method instead.", false)]
	public void Refresh(RefreshType type)
	{
		ObjectChangeTracker.RegisterObjectForRefresh(this, type);
	}

	[Obsolete("Deprecated. Use RequestRefresh method instead.", false)]
	public void Refresh(RefreshType type, ICollection<OverrideCollection> overrides)
	{
		ObjectChangeTracker.RegisterObjectForRefresh(this, type, overrides);
	}

	public void RequestRefresh(RefreshType type)
	{
		ObjectChangeTracker.RegisterObjectForRefresh(this, type);
	}

	public void RequestRefresh(RefreshType type, ICollection<OverrideCollection> overrides)
	{
		ObjectChangeTracker.RegisterObjectForRefresh(this, type, overrides);
	}

	[Obsolete("Deprecated. Use RequestRename method instead.", false)]
	public void Rename(string newName)
	{
		ObjectChangeTracker.RegisterObjectRenaming(this);
		Name = newName;
		INamedMetadataObjectBody namedMetadataObjectBody = (INamedMetadataObjectBody)_Body;
		namedMetadataObjectBody.RenameRequestedThroughAPI = true;
		ObjectChangeTracker.RegisterObjectRenamed(this);
	}

	public void RequestRename(string newName)
	{
		ObjectChangeTracker.RegisterObjectRenaming(this);
		Name = newName;
		INamedMetadataObjectBody namedMetadataObjectBody = (INamedMetadataObjectBody)_Body;
		namedMetadataObjectBody.RenameRequestedThroughAPI = true;
		ObjectChangeTracker.RegisterObjectRenamed(this);
	}
}
