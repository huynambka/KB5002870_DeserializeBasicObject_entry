using System;
using System.ComponentModel;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Tabular;

public class Database : Database, ICloneable, IMajorObject
{
	private Model model;

	private bool isNew;

	private bool? cachedIsTm = null;

	private string cachedName;

	internal Server ParentOrException
	{
		get
		{
			IModelComponent parent = (IModelComponent)(object)((Database)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Server));
			}
			return (Server)(object)parent;
		}
	}

	internal Server ParentOrNull => (Server)(object)((Database)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public Server Parent => ParentOrNull;

	Server IMajorObject.ParentServer => Parent;

	Database IMajorObject.ParentDatabase => this;

	Type IMajorObject.BaseType => ((MajorObject)this).GetBaseType();

	string IMajorObject.Path
	{
		get
		{
			IMajorObject parent = Parent;
			return ((parent == null) ? string.Empty : parent.Path) + "<DatabaseID>" + ((NamedComponent)this).ID + "</DatabaseID>";
		}
	}

	ObjectReference IMajorObject.ObjectReference => (ObjectReference)(object)((MajorObject)this).GetObjectReference();

	[Browsable(false)]
	[XmlIgnore]
	private DatabaseBody Body => (DatabaseBody)(object)((MajorObject)this).Body;

	[Browsable(false)]
	[XmlIgnore]
	public bool IsInTransaction => ((Database)this).IsInTransactionInternal();

	[Browsable(false)]
	[XmlIgnore]
	public Model Model
	{
		get
		{
			((MajorObject)this).CheckBody();
			bool? cachedIsTM = CachedIsTM;
			if (cachedIsTM == true && cachedIsTM.HasValue && Parent != null && ((Server)Parent).Connected && !((Database)this).IsRemoved && !((Database)this).IsModelLoaded())
			{
				LoadModel();
			}
			return model;
		}
		set
		{
			((MajorObject)this).CheckBody();
			bool? cachedIsTM = CachedIsTM;
			if (cachedIsTM == true && cachedIsTM.HasValue && Parent != null && ((Server)Parent).Connected && !((Database)this).IsRemoved && !((Database)this).IsModelLoaded())
			{
				LoadModel();
			}
			if (model == value)
			{
				return;
			}
			if (value.Database != null)
			{
				throw new InvalidOperationException(TomSR.Exception_ModelAlreadyBelongsToAnotherDatabase);
			}
			if (((Database)this).IsRemoved)
			{
				throw new InvalidOperationException(TomSR.Exception_RemovedDatabaseCannotBeAttached);
			}
			if (model != null)
			{
				if (model.GetAllDescendants().Any())
				{
					throw new InvalidOperationException(TomSR.Exception_NonEmptyModelCannotBeReplaced);
				}
				model.DetachFromDatabase();
				model = null;
			}
			VerifyNoOtherModelInTransaction();
			SetModelInternal(value, isModelNew: true);
		}
	}

	internal TxManager TxManager { get; set; }

	internal bool IsTM => (int)((Database)this).StorageEngineUsed == 3;

	internal bool IsNew => isNew;

	internal override string NameOnServer => CachedName;

	internal bool? CachedIsTM => cachedIsTm;

	internal string CachedName => cachedName;

	[XmlElement(IsNullable = false)]
	[XmlIgnoreOnRead]
	private string AggregationPrefix { get; set; }

	[DefaultValue(/*Could not decode attribute arguments.*/)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300/300")]
	[XmlIgnoreOnRead]
	private DirectQueryMode DirectQueryMode { get; set; }

	[XmlElement(IsNullable = false)]
	[XmlIgnoreOnRead]
	private string MasterDataSourceID { get; set; }

	[DefaultValue(0)]
	[XmlIgnoreOnRead]
	private int ProcessingPriority { get; set; }

	[XmlElement(IsNullable = false)]
	[XmlIgnoreOnRead]
	private ImpersonationInfo DataSourceImpersonationInfo { get; set; }

	[XmlIgnoreOnRead]
	private MajorObjectCollection Accounts => null;

	[XmlIgnoreOnRead]
	private MajorObjectCollection Assemblies => null;

	[XmlIgnoreOnRead]
	private MajorObjectCollection Cubes => null;

	[XmlIgnoreOnRead]
	private MajorObjectCollection DatabasePermissions => null;

	[XmlIgnoreOnRead]
	private MajorObjectCollection DataSources => null;

	[XmlIgnoreOnRead]
	private MajorObjectCollection DataSourceViews => null;

	[XmlIgnoreOnRead]
	private MajorObjectCollection Dimensions => null;

	[XmlIgnoreOnRead]
	private MajorObjectCollection MiningStructures => null;

	[XmlIgnoreOnRead]
	private MajorObjectCollection Roles => null;

	[Browsable(false)]
	[XmlIgnore]
	public Server Server => Parent;

	public Database()
	{
		isNew = true;
	}

	public Database(string name)
		: base(name, name)
	{
		isNew = true;
	}

	public Database(string name, string id)
		: base(name, id)
	{
		isNew = true;
	}

	public Database(ModelType modelType, int compatibilityLevel)
		: base(modelType, compatibilityLevel)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		isNew = true;
	}

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteElementString("DatabaseID", ((NamedComponent)this).ID);
	}

	void IMajorObject.CreateBody()
	{
		((MajorObject)this).CreateBodyInternal();
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (Parent == obj)
		{
			return true;
		}
		return false;
	}

	internal sealed override int GetCompatibilityLevel()
	{
		if (!((MajorObject)this).IsBodyLoadable())
		{
			return 1200;
		}
		return ((DatabaseBody)Body).compatibilityLevel;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void OnCompatibilityLevelChange(int newCompatLevel, int currentCompatLevel)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)((Database)this).StorageEngineUsed == 3 && newCompatLevel < 1200)
		{
			throw new ArgumentOutOfRangeException("value", TomSR.Exception_CompatLevelOutOfRange(newCompatLevel.ToString(), 1200.ToString()));
		}
		if (model != null && model.CompatLevelRequirement > newCompatLevel)
		{
			throw new InvalidOperationException(TomSR.Exception_CompatLevelIsNotSupported(newCompatLevel.ToString(), model.CompatLevelRequirement.ToString(), model.CompatLevelRequestingPath));
		}
	}

	internal override IObjectReference GetObjectReference()
	{
		ObjectReference objectReference = new ObjectReference();
		objectReference.DatabaseID = ((NamedComponent)this).ID;
		return (IObjectReference)(object)objectReference;
	}

	internal override Type GetBaseType()
	{
		return typeof(Database);
	}

	internal override void CreateBodyInternal()
	{
		((MajorObject)this).body = (MajorObjectBody)(object)new DatabaseBody(this);
	}

	internal override void SerializeToJsonObject(object jsonObject, object options)
	{
		throw new NotImplementedException();
	}

	object ICloneable.Clone()
	{
		return CopyTo(new Database());
	}

	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new Database();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	public Database CopyTo(Database obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public Database Clone()
	{
		return CopyTo(new Database());
	}

	internal override bool IsModelLoaded()
	{
		return model != null;
	}

	internal void LoadModel()
	{
		Utils.Verify(model == null, "Attempt to LoadModel after model has been initially loaded");
		if (Parent != null && ((Server)Parent).Connected)
		{
			Model inputModel = null;
			bool captureXml = ((Server)Parent).CaptureXml;
			try
			{
				((Server)Parent).CaptureXml = false;
				inputModel = DdlUtil.DiscoverModel((Database)(object)this);
			}
			finally
			{
				((Server)Parent).CaptureXml = captureXml;
			}
			SetModelInternal(inputModel, isModelNew: false);
		}
	}

	internal void SetModelInternal(Model inputModel, bool isModelNew)
	{
		if (inputModel == null)
		{
			model = null;
			return;
		}
		model = inputModel;
		model.Database = (Database)(object)this;
		if (Parent != null)
		{
			model.TxManager = new TxManager();
			model.TxManager.CreateInitialSavepointsForModel(model, Parent.IsInTransaction && isModelNew, !isModelNew);
			if (isModelNew && Parent.IsInTransaction)
			{
				((Server)Parent).CurrentTransaction.ModifiedDatabase = (Database)(object)this;
			}
		}
	}

	internal override bool IsInTransactionInternal()
	{
		if (Parent != null && Parent.IsInTransaction && ((Server)Parent).CurrentTransaction.ModifiedDatabase != null)
		{
			return (object)((Server)Parent).CurrentTransaction.ModifiedDatabase == this;
		}
		return false;
	}

	internal void VerifyNoOtherModelInTransaction()
	{
		if (Parent != null && Parent.IsInTransaction && ((Server)Parent).CurrentTransaction.ModifiedDatabase != null && (object)((Server)Parent).CurrentTransaction.ModifiedDatabase != this)
		{
			throw new InvalidOperationException(TomSR.Exception_ModelCannotBeModifiedAnotherModelInActiveTransaction);
		}
	}

	internal override void OnAfterDrop()
	{
		((Database)this).IsRemoved = true;
		if (model != null)
		{
			model.MarkAsRemoved();
		}
	}

	internal override void OnBeforeRefresh(bool full = false, RefreshType? refreshType = null)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (!((MajorObject)this).IsLoaded || !full || !((Database)this).IsModelLoaded())
		{
			return;
		}
		if (refreshType.HasValue)
		{
			RefreshType? val = refreshType;
			if ((int)val.GetValueOrDefault() != 0 || !val.HasValue)
			{
				return;
			}
		}
		if (model.HasLocalChanges && !isNew)
		{
			throw new InvalidOperationException(TomSR.Exception_DatabaseModelHasLocalChanges(((NamedComponent)this).Name));
		}
	}

	internal override void OnAfterRefresh(bool full, RefreshType? refreshType = null)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Invalid comparison between Unknown and I4
		if ((int?)refreshType != 1)
		{
			UpdateCachedProperties();
		}
		if (!full)
		{
			return;
		}
		if ((int?)refreshType != 1 && CachedIsTM != true)
		{
			if (model != null)
			{
				model.DetachFromDatabase();
			}
			model = null;
			return;
		}
		if (refreshType.HasValue)
		{
			RefreshType? val = refreshType;
			if ((int)val.GetValueOrDefault() != 0 || !val.HasValue || !((Database)this).IsModelLoaded())
			{
				if ((int?)refreshType != 1)
				{
					return;
				}
				bool? cachedIsTM = CachedIsTM;
				if (cachedIsTM != true || !cachedIsTM.HasValue || ((Database)this).IsModelLoaded())
				{
					return;
				}
			}
		}
		if (((Database)this).IsModelLoaded())
		{
			if (!model.HasLocalChanges)
			{
				model.Sync();
			}
		}
		else
		{
			LoadModel();
		}
	}

	internal override void OnAfterUpdate(UpdateOptions options)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if (!((Server)Parent).CaptureXml)
		{
			UpdateCachedProperties();
		}
		if ((int)options == 1 && IsTM && ((Database)this).IsModelLoaded())
		{
			model.SaveChanges();
		}
		isNew = false;
	}

	private void UpdateCachedProperties()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if (((MajorObject)this).IsLoaded)
		{
			cachedIsTm = (int)((Database)this).StorageEngineUsed == 3;
			cachedName = ((NamedComponent)this).Name;
		}
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is Database database))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		((Database)this).CopyTo(destination, forceBodyLoading);
		if (model != null)
		{
			if (database.model == null)
			{
				Model inputModel = model.Clone();
				database.SetModelInternal(inputModel, isModelNew: true);
			}
			else
			{
				model.CopyTo(database.model);
			}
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

	internal override void RefreshMajorChildren(RefreshType type)
	{
	}
}
