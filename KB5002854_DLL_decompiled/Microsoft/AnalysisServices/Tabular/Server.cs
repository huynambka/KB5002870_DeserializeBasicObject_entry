using System;
using System.Collections;
using System.ComponentModel;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Tabular;

public class Server : Server, ICloneable, IMajorObject
{
	private SessionTrace sessionTrace;

	Database IMajorObject.ParentDatabase => null;

	Server IMajorObject.ParentServer => this;

	Type IMajorObject.BaseType => ((MajorObject)this).GetBaseType();

	string IMajorObject.Path => string.Empty;

	ObjectReference IMajorObject.ObjectReference => (ObjectReference)(object)((MajorObject)this).GetObjectReference();

	private ServerBody Body => (ServerBody)(object)((MajorObject)this).Body;

	[XmlIgnore]
	public SessionTrace SessionTrace => sessionTrace;

	[XmlIgnore]
	public bool IsInTransaction => ((Server)this).IsInTransactionInternal();

	[Browsable(false)]
	[XmlArray]
	public DatabaseCollection Databases => Body.databases;

	[XmlIgnoreOnRead]
	internal AssemblyCollection Assemblies => Body.assemblies;

	[Browsable(false)]
	[XmlArray]
	public TraceCollection Traces => Body.traces;

	[XmlArray]
	public RoleCollection Roles => Body.roles;

	void IMajorObject.WriteRef(XmlWriter writer)
	{
	}

	void IMajorObject.CreateBody()
	{
		((MajorObject)this).CreateBodyInternal();
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		return false;
	}

	internal override IObjectReference GetObjectReference()
	{
		return (IObjectReference)(object)new ObjectReference();
	}

	internal override Type GetBaseType()
	{
		return typeof(Server);
	}

	internal override void CreateBodyInternal()
	{
		((MajorObject)this).body = (MajorObjectBody)(object)new ServerBody(this);
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new Server();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	public Server()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		base.analysisServicesClient = new AnalysisServicesClient(base.captureLog);
	}

	public Server Clone()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		string connectionString = ((Server)this).ConnectionString;
		Server server = new Server();
		if (connectionString != null && connectionString.Length > 0)
		{
			((XmlaClient)((Server)server).analysisServicesClient).SetConnectionInfo(new ConnectionInfo(connectionString));
		}
		((Server)server).CaptureXml = ((Server)this).CaptureXml;
		((XmlaClient)((Server)server).analysisServicesClient).SessionID = ((Server)this).SessionID;
		Utils.Copy(((Server)this).CaptureLog, ((Server)server).CaptureLog);
		return CopyTo(server);
	}

	public Server CopyTo(Server obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public void BeginTransaction()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		if (((Server)this).AnyDatabaseHasLocalChanges())
		{
			throw new InvalidOperationException(TomSR.Exception_CannotStartTransactionLocalchanges);
		}
		((Server)this).BeginTransactionInternal();
		if (((Server)this).CurrentTransaction == null)
		{
			((Server)this).CurrentTransaction = new Transaction();
		}
	}

	internal override bool AnyDatabaseHasLocalChanges()
	{
		if (!((MajorObject)this).IsLoaded)
		{
			return false;
		}
		foreach (Database item in (ModelComponentCollection)Databases)
		{
			if (((MajorObject)item).IsLoaded && ((Database)item).IsModelLoaded() && item.Model.HasLocalChanges)
			{
				return true;
			}
		}
		return false;
	}

	public void CommitTransaction()
	{
		CommitTransactionPrivate();
	}

	public void CommitTransaction(out ModelOperationResult modelResult)
	{
		ModelOperationResult modelOperationResult = CommitTransactionPrivate();
		modelResult = modelOperationResult;
	}

	internal ModelOperationResult CommitTransactionPrivate()
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		ObjectImpact impact = ObjectImpact.Empty;
		Model model = null;
		if (((Server)this).CurrentTransaction != null && ((Server)this).CurrentTransaction.ModifiedDatabase != null && ((Server)this).CurrentTransaction.ModifiedDatabase.IsModelLoaded())
		{
			model = ((Database)(object)((Server)this).CurrentTransaction.ModifiedDatabase).Model;
		}
		bool flag = model != null && !model.IsRemoved;
		long impactSinceVersion = (flag ? model.Version : (-1000));
		string text = new XElement(XmlaConstants.XNS.ddl + "CommitTransaction").ToString();
		ImpactDataSet impactDataSet = null;
		XmlaResultCollection val = null;
		val = ExecuteUtil.RunCommand(text, null, flag, impactSinceVersion, (Server)(object)this, out impactDataSet);
		if (val != null && val.ContainsErrors)
		{
			throw new OperationException(TomSR.Exception_CommitTransactionFailed(val.GetAggregatedMessage()), val, text);
		}
		if (flag && !((Server)this).CaptureXml)
		{
			StringComparerInfo stringComparer = DdlUtil.GetStringComparer(model.Culture, model.Collation);
			ServerImpact serverImpact = impactDataSet.ConvertToServerImpact(stringComparer);
			if (serverImpact.IsUnknown)
			{
				Model model2 = DdlUtil.DiscoverModel((Database)(object)(Database)(object)model.Database);
				model.CopyFrom(model2, CopyFlags.IncludeObjectIds);
				model.Version = model2.Version;
			}
			else
			{
				model.ApplyImpact(serverImpact);
			}
		}
		base.transactionsCount--;
		if (base.transactionsCount == 0)
		{
			if (model != null && !model.IsRemoved)
			{
				impact = model.CompleteTransaction();
			}
			((Server)this).CurrentTransaction = null;
		}
		ModelOperationResult modelOperationResult = new ModelOperationResult();
		modelOperationResult.Impact = impact;
		modelOperationResult.XmlaResults = val;
		return modelOperationResult;
	}

	public void RollbackTransaction()
	{
		if (!IsInTransaction)
		{
			throw new InvalidOperationException(TomSR.Exception_NoActiveTransactionInSession);
		}
		try
		{
			((Server)this).RollbackTransactionInternal();
		}
		catch (ConnectionException)
		{
			throw;
		}
		catch (OperationException)
		{
		}
		catch
		{
			if (!((Server)this).Connected)
			{
				throw;
			}
		}
		try
		{
			Database modifiedDatabase = ((Server)this).CurrentTransaction.ModifiedDatabase;
			if (modifiedDatabase != null)
			{
				((Database)(object)modifiedDatabase).Model.RollbackTransaction();
			}
		}
		finally
		{
			base.transactionsCount = 0;
			((Server)this).CurrentTransaction = null;
		}
	}

	public override void Disconnect(bool endSession)
	{
		try
		{
			base.transactionsCount = 0;
			if (sessionTrace != null)
			{
				if (sessionTrace.IsStarted)
				{
					sessionTrace.Stop();
				}
				sessionTrace.parent = null;
				sessionTrace = null;
			}
			if (((MajorObject)this).IsLoaded)
			{
				foreach (Trace item in (ModelComponentCollection)Traces)
				{
					if (item.IsStarted)
					{
						item.Stop();
					}
				}
			}
			if (endSession)
			{
				lock (base.analysisServicesClient)
				{
					((XmlaClient)base.analysisServicesClient).Disconnect(true);
					return;
				}
			}
			((XmlaClient)base.analysisServicesClient).Disconnect(false);
		}
		finally
		{
			((NamedComponent)this).Reset();
		}
	}

	internal override void OnBeforeRefresh(bool full = false, RefreshType? refreshType = null)
	{
		if (!((MajorObject)this).IsLoaded)
		{
			return;
		}
		foreach (Database item in (ModelComponentCollection)Databases)
		{
			((MajorObject)item).OnBeforeRefresh(full, refreshType);
		}
	}

	internal override void OnAfterRefresh(bool full = false, RefreshType? refreshType = null)
	{
		if (!((MajorObject)this).IsLoaded || !full)
		{
			return;
		}
		foreach (Database item in (ModelComponentCollection)Databases)
		{
			((MajorObject)item).OnAfterRefresh(full, refreshType);
		}
	}

	internal override MajorObject GetReferenceMajorObject(IObjectReference objectReference)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		return (MajorObject)((ObjectReference)(object)objectReference).ResolveReference(this);
	}

	[Browsable(false)]
	public DateTime GetLastSchemaUpdate(IMajorObject obj)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		return ((Server)this).GetLastSchemaUpdate((IMajorObject)obj);
	}

	public void UpdateObjects(IMajorObject[] objects)
	{
		UpdateObjects(objects, null);
	}

	public void UpdateObjects(IMajorObject[] objects, ImpactDetailCollection impactResult)
	{
		if (objects == null)
		{
			throw new ArgumentNullException("objects");
		}
		int num = ((impactResult != null) ? impactResult.Count : 0);
		lock (base.analysisServicesClient)
		{
			((Server)this).CheckIfConnected(false);
			foreach (IMajorObject majorObject in objects)
			{
				if (majorObject != null && majorObject.ParentServer == this)
				{
					majorObject.Refresh(full: true, (RefreshType)1);
				}
			}
			base.analysisServicesClient.Alter(((Server)this).OrderDependentObjects(objects.Cast<IMajorObject>().ToArray()), impactResult, true, SerializationUtil.Utility.GetSerializer((ObjectExpansion)0));
		}
		if (impactResult != null)
		{
			((Server)this).ResolveImpactReferences(impactResult, num);
			return;
		}
		foreach (object obj in objects)
		{
			if (obj != null)
			{
				lock (base.pendingCreations.SyncRoot)
				{
					base.pendingCreations.Remove(obj);
				}
			}
		}
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		if (!((Server)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		if (((int)serverEdition == 8 || (int)serverEdition == 9) && ((ModelComponentCollection)Assemblies).Count > 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Server_AssemblyNotAllowed);
		}
		return count == errors.Count;
	}

	internal override void CheckIfConnected(bool offlineCaptureXmlAllowed = false)
	{
		if (!((Server)this).Connected && (!((Server)this).CaptureXml || !offlineCaptureXmlAllowed))
		{
			throw new InvalidOperationException(SR.Server_IsNotConnected);
		}
		_ = ((Server)this).Connected;
	}

	internal override void CreateSessionTrace()
	{
		sessionTrace = new SessionTrace(this);
	}

	internal override IMajorObject[] OrderDependentObjects(IMajorObject[] objects)
	{
		for (int i = 0; i < objects.Length; i++)
		{
			_ = (IMajorObject)objects[i];
		}
		IMajorObject[] objects2 = objects.Cast<IMajorObject>().ToArray();
		IMajorObject[] array = DependenciesCalculator.OrderObjects(objects2);
		IMajorObject[] array2 = array;
		for (int j = 0; j < array2.Length; j++)
		{
			_ = array2[j];
		}
		return array.Cast<IMajorObject>().ToArray();
	}

	internal override void ValidateAssemblies(ValidationErrorCollection errors, ServerEdition serverEdition)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if (((int)serverEdition == 8 || (int)serverEdition == 9) && ((ModelComponentCollection)Assemblies).Count > 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Server_AssemblyNotAllowed);
		}
	}

	internal override void ResolveImpactReferences(ImpactDetailCollection impacts, int startIndex)
	{
		int i = startIndex;
		for (int count = impacts.Count; i < count; i++)
		{
			ImpactDetail val = impacts[i];
			if (val.ObjectReference == null)
			{
				throw new ArgumentException(SR.ImpactAnalysisResult_ObjectReferenceMissing);
			}
			val.obj = ((Server)this).GetReferenceMajorObject(val.ObjectReference);
			if (val.Object == null)
			{
				throw new OutOfSyncException((ObjectReference)(object)val.ObjectReference);
			}
		}
	}

	internal void NotifyDatabaseAdding(Database db)
	{
		if (((Database)db).IsModelLoaded())
		{
			if (db.Model.IsRemoved)
			{
				throw new InvalidOperationException(TomSR.Exception_RemovedModelCannotBeAttached);
			}
			db.VerifyNoOtherModelInTransaction();
		}
	}

	internal void NotifyDatabaseAdded(Database db)
	{
		if (((Database)db).IsModelLoaded() && db.Model.TxManager == null)
		{
			db.Model.TxManager = new TxManager();
			db.Model.TxManager.CreateInitialSavepointsForModel(db.Model, IsInTransaction, modelIsSynced: false);
			if (IsInTransaction)
			{
				((Server)this).CurrentTransaction.ModifiedDatabase = (Database)(object)db;
			}
		}
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is Server server))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		((Server)this).CopyTo(destination, forceBodyLoading);
		if (((MajorObject)this).IsLoaded || forceBodyLoading)
		{
			((MajorObjectCollection)Databases).CopyTo((MajorObjectCollection)(object)server.Databases, forceBodyLoading);
			((MajorObjectCollection)Traces).CopyTo((MajorObjectCollection)(object)server.Traces, forceBodyLoading);
			((MajorObjectCollection)Roles).CopyTo((MajorObjectCollection)(object)server.Roles, forceBodyLoading);
		}
	}

	internal override void RefreshMajorChildren(RefreshType type)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		foreach (Database item in (ModelComponentCollection)Databases)
		{
			((MajorObject)item).Refresh(true, type);
		}
		foreach (Role item2 in (ModelComponentCollection)Roles)
		{
			((MajorObject)item2).Refresh(true, type);
		}
		foreach (Trace item3 in (ModelComponentCollection)Traces)
		{
			((MajorObject)item3).Refresh(true, type);
		}
		foreach (Assembly item4 in (ModelComponentCollection)Assemblies)
		{
			((MajorObject)item4).Refresh(true, type);
		}
	}

	internal override bool IsSyntacticallyValidID(string newValue, Type type, out string error)
	{
		return Utils.IsSyntacticallyValidID(newValue, type, ref error);
	}

	internal override bool IsValidName(string newValue, Type type, ModelType modelType, int compatibilityLevel, NamedComponentCollection namedComponentCollection, out string error)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsValidName(newValue, type, modelType, compatibilityLevel, namedComponentCollection, ref error);
	}

	internal override JaXmlSerializer GetSerializer(bool writeMajorChildren, bool writeReadOnlyProperties)
	{
		return SerializationUtil.Utility.GetSerializer(writeMajorChildren, writeReadOnlyProperties);
	}

	internal override JaXmlSerializer GetSerializer(ObjectExpansion objectExpansion)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return SerializationUtil.Utility.GetSerializer(objectExpansion);
	}

	internal override void SendBatch(ArrayList objectsToDelete, ArrayList objectToAlter)
	{
		throw new NotImplementedException();
	}
}
