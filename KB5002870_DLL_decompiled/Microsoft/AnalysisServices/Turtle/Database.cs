using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Turtle;

public class Database
{
	private class SavedModel
	{
		public Model Model { get; private set; }

		public long Version { get; private set; }

		public static SavedModel Clone(Model model, long version)
		{
			SavedModel savedModel = new SavedModel();
			savedModel.Model = ((model != null) ? ObjectTreeUtil.CloneModel(model) : null);
			savedModel.Version = version;
			return savedModel;
		}

		public SavedModel Clone()
		{
			return Clone(Model, Version);
		}
	}

	private class ModelOperation
	{
		public SavedModel Master;

		public Model Active;

		public List<DDLRequest> DeletionRequests = new List<DDLRequest>();
	}

	private class InternalOpGuard : IDisposable
	{
		private Database Database;

		public InternalOpGuard(Database db)
		{
			db._internalOpCount++;
			Database = db;
		}

		public void Dispose()
		{
			if (Database != null)
			{
				Database database = Database;
				Database = null;
				database._internalOpCount--;
			}
		}
	}

	private SavedModel transactionMaster;

	private Model initialModel;

	private ModelOperation modelOperation;

	internal int _internalOpCount;

	private string id;

	private string name;

	private string description;

	private bool dbObjectChanged;

	public bool IsInconsistent { get; private set; }

	public Server Server { get; internal set; }

	public Model Model
	{
		get
		{
			Util.Verify(IsTM, "This database is not a TM database");
			if (modelOperation == null)
			{
				return initialModel;
			}
			return modelOperation.Active;
		}
	}

	public string ID
	{
		get
		{
			return id;
		}
		set
		{
			if (!IsNew)
			{
				throw new InvalidOperationException("Database ID cannot be changed once it has been created");
			}
			if (Server != null)
			{
				throw new InvalidOperationException("Database ID cannot be changed once it is added to the server's collection");
			}
			id = value;
		}
	}

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (Server != null)
			{
				Server.Databases.OnRename(this, value);
			}
			name = value;
			dbObjectChanged = true;
		}
	}

	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
			dbObjectChanged = true;
		}
	}

	public bool IsTM { get; private set; }

	internal bool IsNew { get; private set; }

	internal bool IsDeleted { get; set; }

	public long Version { get; private set; }

	public bool HasRequestsPending
	{
		get
		{
			if (IsDeleted || IsNew || dbObjectChanged)
			{
				return true;
			}
			if (modelOperation != null)
			{
				return true;
			}
			return false;
		}
	}

	internal void EnsureModelOperation()
	{
		if (_internalOpCount == 0 && this.modelOperation == null)
		{
			ModelOperation modelOperation = new ModelOperation();
			modelOperation.Active = Model;
			modelOperation.Master = SavedModel.Clone(modelOperation.Active, Version);
			initialModel = null;
			this.modelOperation = modelOperation;
			if (Server != null)
			{
				Server.OnModelOperation(this);
			}
		}
	}

	public Database()
	{
		IsTM = true;
		IsNew = true;
		CreateDefaultModel();
	}

	private void CreateDefaultModel()
	{
		initialModel = new Model();
		initialModel.Database = this;
		initialModel.ClearChangedFlags();
		initialModel.IsNew = false;
	}

	public DatabaseUpdateResult Update(UpdateParameters updateParams, UpdateFlags flags = UpdateFlags.None)
	{
		return Server.UpdateDatabase(this, updateParams, flags);
	}

	public DatabaseUpdateResult Update(UpdateFlags flags = UpdateFlags.ThrowOnError)
	{
		return Update(null, flags);
	}

	public void Refresh()
	{
		Refresh(discardChanges: false);
	}

	public void Refresh(bool discardChanges)
	{
		Util.Verify(!IsDeleted);
		Server.RefreshDatabase(this, discardChanges);
	}

	private void RefreshFromImpact(ImpactDataSet impactDataSet, SavedModel master, out TurtleTransactionImpact impact)
	{
		Util.Verify(!IsDeleted);
		if (master == null || impactDataSet.IsEmpty || Server.IncludeInternalObjects)
		{
			Refresh(discardChanges: true);
			impact = TurtleTransactionImpact.CreateUnknown();
			return;
		}
		if (Server.Databases[impactDataSet.DatabaseName] != this)
		{
			throw new Exception("Got impact for wrong database");
		}
		DatabaseInfo databaseInfo = new DatabaseInfo();
		databaseInfo.ID = ID;
		databaseInfo.Name = Name;
		databaseInfo.Description = Description;
		databaseInfo.IsTM = true;
		if (impactDataSet.BaseVersion < 0)
		{
			Util.Verify(Server.InTransaction);
		}
		Model model = Model;
		modelOperation = null;
		Model model2 = master.Model;
		ObjectTreeUtil.ApplyImpact(ref model2, impactDataSet, out impact, out var objectMap);
		if (model2 != null && impactDataSet.CurrentVersion != -1 && impactDataSet.BaseVersion != 0)
		{
			Util.Verify(impactDataSet.CurrentVersion == Version + 1, "This exception most likely means that someone performed a model operation without using turtle and didn't refresh it afterwards.");
		}
		UpdateModel(model, model2, impactDataSet.CurrentVersion, objectMap);
		if (Server.EnableRefreshValidation)
		{
			VerifyModel();
		}
	}

	private void VerifyModel()
	{
		DiscoverUtil.Options options = DiscoverUtil.Options.None;
		if (Server.IncludeInternalObjects)
		{
			options |= DiscoverUtil.Options.IncludeSystemObjects | DiscoverUtil.Options.IncludeStorageObjects;
		}
		Dictionary<ObjectId, MetadataObject> objectMap;
		Model model = DiscoverUtil.LoadModel(Name, options, Server.AMOServer, out objectMap);
		Util.Verify(Model == null == (model == null));
		if (Model != null)
		{
			try
			{
				model.Compare(Model, default(CompareSchemaOpts));
			}
			catch (CompareSchemaException ex)
			{
				throw new OopsException("Bug in refresh code: {0}", ex.Message);
			}
		}
	}

	internal void RefreshAfterCommit(ImpactDataSet impactDataSet, out TurtleTransactionImpact impact)
	{
		using (new InternalOpGuard(this))
		{
			try
			{
				RefreshFromImpact(impactDataSet, transactionMaster, out impact);
			}
			finally
			{
				transactionMaster = null;
			}
		}
	}

	internal Database(Server server, DatabaseInfo dbInfo)
	{
		Server = server;
		CopyProperties(dbInfo, includeId: true);
		LoadDatabase(dbInfo);
	}

	internal void Reload(DatabaseInfo dbInfo)
	{
		CopyProperties(dbInfo, includeId: false);
		LoadDatabase(dbInfo);
	}

	private void CopyProperties(DatabaseInfo dbInfo, bool includeId)
	{
		if (includeId)
		{
			id = dbInfo.ID;
		}
		name = dbInfo.Name;
		description = dbInfo.Description;
		dbObjectChanged = false;
	}

	internal void DeletedOnServer()
	{
		if (IsTM)
		{
			ModelDeletedOnServer();
			modelOperation = null;
			transactionMaster = null;
			initialModel = null;
		}
		IsDeleted = true;
		Server = null;
	}

	private void ModelDeletedOnServer()
	{
		if (Model != null)
		{
			Model.IsDeleted = true;
			Model.Database = null;
		}
	}

	internal void AddDeletionRequest(MetadataObject obj)
	{
		Util.DebugVerify(modelOperation != null);
		Util.DebugVerify(!(obj is Model));
		modelOperation.DeletionRequests.Add(DDLRequest.DeletionRequest(obj));
	}

	private void LoadDatabase(DatabaseInfo dbInfo)
	{
		Model currentModel = (IsTM ? Model : null);
		IsTM = dbInfo.IsTM;
		Dictionary<ObjectId, MetadataObject> objectMap = null;
		long version = 0L;
		Model newModel = null;
		if (IsTM)
		{
			DiscoverUtil.Options options = DiscoverUtil.Options.None;
			if (Server.IncludeInternalObjects)
			{
				options |= DiscoverUtil.Options.IncludeSystemObjects | DiscoverUtil.Options.IncludeStorageObjects;
			}
			newModel = DiscoverUtil.LoadModel(Name, options, Server.AMOServer, out objectMap, out version);
		}
		initialModel = null;
		UpdateModel(currentModel, newModel, version, objectMap);
	}

	private void UpdateModel(Model currentModel, Model newModel, long version, Dictionary<ObjectId, MetadataObject> objectMap)
	{
		using (new InternalOpGuard(this))
		{
			modelOperation = null;
			if (newModel == null)
			{
				if (currentModel != null)
				{
					currentModel.IsDeleted = true;
					currentModel.Database = null;
				}
				currentModel = null;
			}
			else if (currentModel != null)
			{
				currentModel.Update(newModel, objectMap);
				foreach (KeyValuePair<ObjectId, MetadataObject> item in objectMap)
				{
					item.Value.FixReferences(postLoad: false, objectMap, null);
				}
			}
			else
			{
				currentModel = newModel;
				currentModel.Database = this;
			}
			initialModel = currentModel;
			if (version >= 0)
			{
				Version = version;
			}
			IsInconsistent = false;
		}
	}

	internal List<XElement> GetModelDDLRequests(ScriptGenerationMode mode)
	{
		return GetModelDDLRequests(mode, null);
	}

	public List<XElement> GetModelDDLRequests(ScriptGenerationMode mode, UpdateParameters updateParams, bool forceSequencePoint = false)
	{
		bool flag = false;
		if (mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Regular && mode != ScriptGenerationMode.Upgrade)
		{
			Util.Oops("Unknown script generation mode {0}", mode);
		}
		List<XElement> list = new List<XElement>();
		if (mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade && modelOperation != null && modelOperation.DeletionRequests.Count != 0)
		{
			list.Add(DDLUtil.FormatDelete(ID, modelOperation.DeletionRequests));
		}
		if (Model != null)
		{
			RequestCollection requestCollection = new RequestCollection();
			Model.CollectRequests(mode, requestCollection);
			if (!Server.DisableValidation && requestCollection.RenameRequests.Count > 0 && (requestCollection.AlterRequests.Count > 0 || requestCollection.RefreshRequests.Count > 0 || requestCollection.CreateRequests.Count > 0 || requestCollection.ModelAlter != null || requestCollection.RenameRequests.Count > 1))
			{
				throw new OopsException("Server.Update needs to be called after each Rename request.");
			}
			if (requestCollection.ModelAlter != null)
			{
				list.Add(DDLUtil.FormatAlter(ID, ObjectType.Model, requestCollection.ModelAlter));
			}
			if (requestCollection.CreateRequests.Count != 0)
			{
				list.Add(DDLUtil.FormatCreate(ID, requestCollection.CreateRequests));
			}
			if (requestCollection.AlterRequests.Count != 0)
			{
				list.Add(DDLUtil.FormatAlter(ID, requestCollection.AlterRequests));
			}
			if (requestCollection.RenameRequests.Count != 0)
			{
				list.Add(DDLUtil.FormatRename(ID, requestCollection.RenameRequests));
			}
			if (requestCollection.RefreshRequests.Count != 0)
			{
				list.Add(DDLUtil.FormatRefresh(ID, requestCollection.RefreshRequests, updateParams));
				flag = true;
			}
			if (forceSequencePoint)
			{
				list.Add(DDLUtil.FormatSequencePoint(ID));
			}
		}
		Util.Verify(flag || UpdateParameters.IsEmpty(updateParams));
		if (list.Count <= 0)
		{
			return null;
		}
		return list;
	}

	internal DatabaseUpdateResult FlushRequests(UpdateParameters updateParams, UpdateFlags flags)
	{
		using (new InternalOpGuard(this))
		{
			if (updateParams == null)
			{
				updateParams = new UpdateParameters();
			}
			XElement xElement = GetDatabaseDDLRequest(ScriptGenerationMode.Regular);
			Util.DebugVerify(!IsNew || xElement != null);
			Util.Verify(!Server.InTransaction || xElement == null || modelOperation == null, "Attempt to modify both the database and the model in a single transaction");
			DatabaseUpdateResult databaseUpdateResult = new DatabaseUpdateResult(IsDeleted ? null : this);
			if (xElement != null)
			{
				if (updateParams.ExtraParameters != null)
				{
					xElement = DDLUtil.AddParameters(((Server)Server.AMOServer).SessionID, updateParams.ExtraParameters, xElement);
				}
				databaseUpdateResult.DbRequest = xElement.ToString();
				databaseUpdateResult.DbResults = ((Server)Server.AMOServer).Execute(databaseUpdateResult.DbRequest);
				if (databaseUpdateResult.DbResults.ContainsErrors)
				{
					IsInconsistent = true;
					return databaseUpdateResult;
				}
				IsNew = false;
				dbObjectChanged = false;
			}
			if (modelOperation != null || (flags & UpdateFlags.ForceSequencePoint) != UpdateFlags.None)
			{
				FlushModelRequests(updateParams, flags, databaseUpdateResult);
			}
			return databaseUpdateResult;
		}
	}

	private void FlushModelRequests(UpdateParameters updateParams, UpdateFlags flags, DatabaseUpdateResult result)
	{
		bool flag = (flags & (UpdateFlags.TriggerSequencePoint | UpdateFlags.ForceSequencePoint)) != 0;
		Util.DebugVerify(modelOperation != null || flag);
		List<XElement> list = GetModelDDLRequests(ScriptGenerationMode.Regular, updateParams);
		Util.Verify(modelOperation == null || list != null);
		if (flag)
		{
			if (list == null)
			{
				list = new List<XElement>();
			}
			list.Add(DDLUtil.FormatSequencePoint(ID));
		}
		XElement command = ((list.Count != 1) ? new XElement(XNS.ddl + "Batch", new XAttribute("Transaction", "true"), list) : list[0]);
		bool flag2 = (flags & UpdateFlags.NoModelRefresh) == 0;
		long impactSinceVersion = (Server.InTransaction ? (-1) : Version);
		result.ModelResults = Server.RunCommand(command, updateParams.Parameters, flag2, impactSinceVersion, out result.ModelRequest, out result.ImpactDataSet);
		IsInconsistent = true;
		if (!result.ModelResults.ContainsErrors)
		{
			bool flag3 = updateParams?.IsUnfinishedPipeline ?? false;
			if (flag2 && !flag3)
			{
				if (Server.InTransaction && transactionMaster == null)
				{
					if (modelOperation != null)
					{
						transactionMaster = modelOperation.Master.Clone();
					}
					else
					{
						transactionMaster = SavedModel.Clone(Model, Version);
					}
				}
				RefreshFromImpact(master: (modelOperation == null) ? SavedModel.Clone(Model, Version) : modelOperation.Master, impactDataSet: result.ImpactDataSet, impact: out result.Impact);
			}
			else
			{
				Util.Verify(modelOperation != null);
				if (Server.InTransaction && transactionMaster == null)
				{
					transactionMaster = modelOperation.Master;
				}
				initialModel = modelOperation.Active;
				modelOperation = null;
				if (flag3)
				{
					ClearRefreshRequests();
					IsInconsistent = false;
				}
			}
		}
		else
		{
			Rollback();
			Server.TransactionFailed();
		}
		if (result.Impact == null)
		{
			result.Impact = TurtleTransactionImpact.CreateEmpty();
		}
	}

	private void ClearRefreshRequests()
	{
		if (Model == null)
		{
			return;
		}
		Model.ClearRefreshRequests();
		foreach (Table table in Model.Tables)
		{
			table.ClearRefreshRequests();
			foreach (Partition partition in table.Partitions)
			{
				partition.ClearRefreshRequests();
			}
		}
	}

	internal void Rollback()
	{
		SavedModel master = transactionMaster;
		transactionMaster = null;
		if (master == null && modelOperation != null)
		{
			master = modelOperation.Master;
		}
		if (master != null)
		{
			using (new InternalOpGuard(this))
			{
				Dictionary<ObjectId, MetadataObject> objectMap = ObjectTreeUtil.GetObjectMap(master.Model);
				UpdateModel(Model, master.Model, Version, objectMap);
			}
		}
	}

	internal XElement GetDatabaseDDLRequest(ScriptGenerationMode mode)
	{
		if (mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Regular)
		{
			Util.Oops("Unknown script generation mode {0}", mode);
		}
		new List<XElement>();
		if (IsDeleted)
		{
			return new XElement(XNS.ddl + "Delete", FormatObjectPath());
		}
		if (mode == ScriptGenerationMode.Create || IsNew)
		{
			return new XElement(XNS.ddl + "Create", FormatObjectDefinition());
		}
		if (dbObjectChanged)
		{
			return new XElement(XNS.ddl + "Alter", FormatObjectPath(), FormatObjectDefinition());
		}
		return null;
	}

	public IEnumerable<string> GenerateScript()
	{
		if (IsDeleted)
		{
			throw new Exception("No serialization for zombies");
		}
		List<XElement> modelDDLRequests = GetModelDDLRequests(ScriptGenerationMode.Create);
		return modelDDLRequests.Select((XElement r) => r.ToString());
	}

	public XElement SerializeDatabase()
	{
		Util.Verify(!IsDeleted, "No serialization for zombies");
		return FormatDatabasePart();
	}

	public XElement SerializeModel()
	{
		Util.Verify(!IsDeleted, "No serialization for zombies");
		if (Model == null)
		{
			return null;
		}
		List<XElement> modelDDLRequests = GetModelDDLRequests(ScriptGenerationMode.Create);
		Util.Verify(modelDDLRequests.Count == 1);
		return modelDDLRequests[0];
	}

	private XElement FormatObjectPath()
	{
		return new XElement(XNS.ddl + "Object", new XElement(XNS.ddl + "DatabaseID", ID));
	}

	private XElement FormatDatabasePart()
	{
		return new XElement(XNS.ddl + "Database", new XAttribute(XNamespace.Xmlns + "ddl200", "http://schemas.microsoft.com/analysisservices/2010/engine/200"), new XAttribute(XNamespace.Xmlns + "ddl200_200", "http://schemas.microsoft.com/analysisservices/2010/engine/200/200"), new XElement(XNS.ddl + "ID", ID), new XElement(XNS.ddl + "Name", Name), new XElement(XNS.ddl200_200 + "StorageEngineUsed", "TabularMetadata"), new XElement(XNS.ddl200 + "CompatibilityLevel", "1200"));
	}

	private XElement FormatObjectDefinition()
	{
		return new XElement(XNS.ddl + "ObjectDefinition", FormatDatabasePart());
	}

	internal void CreateOnServer(Server amoServer)
	{
		XElement xElement = new XElement(XNS.ddl + "Create", FormatObjectDefinition());
		((Server)amoServer).Execute(xElement.ToString());
	}

	internal void DeleteFromServer(Server amoServer)
	{
		XElement xElement = new XElement(XNS.ddl + "Delete", FormatObjectPath());
		((Server)amoServer).Execute(xElement.ToString());
	}

	internal void ModifyOnServer(Server amoServer)
	{
		XElement xElement = new XElement(XNS.ddl + "Alter", FormatObjectPath(), FormatObjectDefinition());
		((Server)amoServer).Execute(xElement.ToString());
	}

	internal XElement GenerateUpgradeToTabularCommand(Model model)
	{
		RequestCollection requestCollection = null;
		if (model != null)
		{
			requestCollection = new RequestCollection();
			model.CollectRequests(ScriptGenerationMode.Upgrade, requestCollection);
			Util.DebugVerify(requestCollection.CreateRequests.Count > 0 && requestCollection.AlterRequests.Count == 0 && requestCollection.RefreshRequests.Count == 0 && requestCollection.RenameRequests.Count == 0 && requestCollection.ModelAlter == null);
		}
		return DDLUtil.FormatUpgrade(ID, requestCollection?.CreateRequests);
	}

	public XElement GenerateUpgradeToTabularCommand()
	{
		Util.Verify(IsTM);
		return GenerateUpgradeToTabularCommand(Model);
	}

	public void UpgradeToTabular(Model model)
	{
		Util.Verify(!IsTM);
		XElement command = GenerateUpgradeToTabularCommand(model);
		string requestText;
		ImpactDataSet impactDataSet;
		XmlaResultCollection results = Server.RunCommand(command, null, requestImpact: false, 0L, out requestText, out impactDataSet);
		Util.CheckErrors(results);
	}
}
