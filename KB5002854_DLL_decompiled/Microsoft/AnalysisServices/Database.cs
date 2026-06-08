using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Drawing.Design;
using System.Linq;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.AnalysisServices.Design.DatabaseDesigner,Microsoft.AnalysisServices.Design", typeof(IRootDesigner))]
[DesignerCategory("Designer")]
[DesignerSerializer("Microsoft.AnalysisServices.Project.ComponentModel.DatabaseOnlineSerializer, Microsoft.AnalysisServices.Project, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.OnlineComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[DesignerSerializer("Microsoft.DataWarehouse.Serialization.DesignXmlSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.DesignerComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[Guid("47922F3A-A6AF-4f2a-AE68-8B08E0CF38A8")]
[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public sealed class Database : Database, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable, ICloneable, IConnectionStringHolder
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

	bool IConnectionStringHolder.ReturnPassword
	{
		get
		{
			foreach (IConnectionStringHolder item in (ModelComponentCollection)DataSources)
			{
				if (item.ReturnPassword)
				{
					return true;
				}
			}
			return false;
		}
		set
		{
			foreach (IConnectionStringHolder item in (ModelComponentCollection)DataSources)
			{
				item.ReturnPassword = value;
			}
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Database_AggregationPrefix")]
	[XmlElement(IsNullable = false)]
	public string AggregationPrefix
	{
		get
		{
			return Body.aggregationPrefix;
		}
		set
		{
			Body.aggregationPrefix = Utils.Trim(value);
		}
	}

	[Editor("Microsoft.AnalysisServices.Design.ImpersonationInfoPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Security")]
	[LocalizedDescription("PropertyDescription_Database_DataSourceImpersonationInfo")]
	[TypeConverter("Microsoft.AnalysisServices.Design.ImpersonationInfoTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public ImpersonationInfo DataSourceImpersonationInfo
	{
		get
		{
			return Body.dataSourceImpersonationInfo;
		}
		set
		{
			Body.dataSourceImpersonationInfo = value;
		}
	}

	[DefaultValue(/*Could not decode attribute arguments.*/)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Database_DirectQueryMode")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300/300")]
	public DirectQueryMode DirectQueryMode
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return Body.directQueryMode;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			Body.directQueryMode = value;
		}
	}

	[Editor("Microsoft.AnalysisServices.Design.ImpersonationInfoPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Security")]
	[LocalizedDescription("PropertyDescription_Database_DataSourceImpersonationInfo")]
	[TypeConverter("Microsoft.AnalysisServices.Design.ImpersonationInfoTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string MasterDataSourceID
	{
		get
		{
			return Body.masterDataSourceID;
		}
		set
		{
			Body.masterDataSourceID = Utils.Trim(value);
		}
	}

	[DefaultValue(0)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Database_ProcessingPriority")]
	public int ProcessingPriority
	{
		get
		{
			return Body.processingPriority;
		}
		set
		{
			Body.processingPriority = value;
		}
	}

	[Browsable(false)]
	[XmlArray]
	public DimensionCollection Dimensions => Body.dimensions;

	[Browsable(false)]
	[XmlArray]
	public CubeCollection Cubes => Body.cubes;

	[Browsable(false)]
	[XmlArrayItem("MiningStructure")]
	[XmlArray]
	public MiningStructureCollection MiningStructures => Body.miningStructures;

	[Browsable(false)]
	[XmlArray]
	public AssemblyCollection Assemblies => Body.assemblies;

	[Browsable(false)]
	[XmlArray]
	public DataSourceCollection DataSources => Body.dataSources;

	[Browsable(false)]
	[XmlArray]
	public DataSourceViewCollection DataSourceViews => Body.dataSourceViews;

	[Browsable(false)]
	[XmlArray]
	public AccountCollection Accounts => Body.accounts;

	[XmlArray]
	public RoleCollection Roles => Body.roles;

	[Browsable(false)]
	[XmlArray]
	public DatabasePermissionCollection DatabasePermissions => Body.databasePermissions;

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
				if (((MetadataObject)model).GetAllDescendants().Any())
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

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is Database database))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		((Database)this).CopyTo(destination, forceBodyLoading);
		if (!((MajorObject)this).IsLoaded && !forceBodyLoading)
		{
			return;
		}
		((MajorObjectCollection)Dimensions).CopyTo((MajorObjectCollection)(object)database.Dimensions, forceBodyLoading);
		((MajorObjectCollection)Cubes).CopyTo((MajorObjectCollection)(object)database.Cubes, forceBodyLoading);
		((MajorObjectCollection)MiningStructures).CopyTo((MajorObjectCollection)(object)database.MiningStructures, forceBodyLoading);
		((MajorObjectCollection)Assemblies).CopyTo((MajorObjectCollection)(object)database.Assemblies, forceBodyLoading);
		((MajorObjectCollection)DataSources).CopyTo((MajorObjectCollection)(object)database.DataSources, forceBodyLoading);
		((MajorObjectCollection)DataSourceViews).CopyTo((MajorObjectCollection)(object)database.DataSourceViews, forceBodyLoading);
		((ModelComponentCollection)Accounts).CopyTo((ModelComponentCollection)(object)database.Accounts);
		((MajorObjectCollection)Roles).CopyTo((MajorObjectCollection)(object)database.Roles, forceBodyLoading);
		((MajorObjectCollection)DatabasePermissions).CopyTo((MajorObjectCollection)(object)database.DatabasePermissions, forceBodyLoading);
		((ModelComponentCollection)((Database)this).Translations).CopyTo((ModelComponentCollection)(object)((Database)database).Translations);
		ImpersonationInfo dataSourceImpersonationInfo = DataSourceImpersonationInfo;
		database.DataSourceImpersonationInfo = ((dataSourceImpersonationInfo == null) ? null : dataSourceImpersonationInfo.Clone());
		database.AggregationPrefix = AggregationPrefix;
		database.MasterDataSourceID = MasterDataSourceID;
		database.ProcessingPriority = ProcessingPriority;
		database.DirectQueryMode = DirectQueryMode;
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

	public Dimension LinkDimension(Dimension source, string dataSourceId)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		return LinkDimension(source, dataSourceId, ((NamedComponentCollection)Dimensions).GetNewName(((NamedComponent)source).Name));
	}

	public Dimension LinkDimension(Dimension source, string dataSourceId, string name)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (dataSourceId == null)
		{
			throw new ArgumentNullException("dataSourceId");
		}
		Dimension dimension = source.Clone();
		((ModelComponentCollection)dimension.DimensionPermissions).Clear();
		((NamedComponent)dimension).ID = ((NamedComponentCollection)Dimensions).GetNewID(name);
		((NamedComponent)dimension).Name = name;
		dimension.Source = new DimensionBinding(dataSourceId, ((NamedComponent)source).ID);
		foreach (DimensionAttribute item in (ModelComponentCollection)dimension.Attributes)
		{
			foreach (DataItem item2 in (IEnumerable)item.KeyColumns)
			{
				item2.Source = null;
			}
			if (item.NameColumn != null)
			{
				item.NameColumn.Source = null;
			}
			foreach (AttributeTranslation item3 in (ModelComponentCollection)item.Translations)
			{
				if (item3.CaptionColumn != null)
				{
					item3.CaptionColumn.Source = null;
				}
			}
			if (item.SkippedLevelsColumn != null)
			{
				item.SkippedLevelsColumn.Source = null;
			}
			if (item.CustomRollupColumn != null)
			{
				item.CustomRollupColumn.Source = null;
			}
			if (item.CustomRollupPropertiesColumn != null)
			{
				item.CustomRollupPropertiesColumn.Source = null;
			}
			if (item.UnaryOperatorColumn != null)
			{
				item.UnaryOperatorColumn.Source = null;
			}
		}
		Dimensions.Add(dimension);
		return dimension;
	}

	internal override void RefreshMajorChildren(RefreshType type)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		foreach (DataSource item in (ModelComponentCollection)DataSources)
		{
			((MajorObject)item).Refresh(true, type);
		}
		foreach (DataSourceView item2 in (ModelComponentCollection)DataSourceViews)
		{
			((MajorObject)item2).Refresh(true, type);
		}
		foreach (Dimension item3 in (ModelComponentCollection)Dimensions)
		{
			((MajorObject)item3).Refresh(true, type);
		}
		foreach (Cube item4 in (ModelComponentCollection)Cubes)
		{
			((MajorObject)item4).Refresh(true, type);
		}
		foreach (MiningStructure item5 in (ModelComponentCollection)MiningStructures)
		{
			((MajorObject)item5).Refresh(true, type);
		}
		foreach (DatabasePermission item6 in (ModelComponentCollection)DatabasePermissions)
		{
			((MajorObject)item6).Refresh(true, type);
		}
		foreach (Role item7 in (ModelComponentCollection)Roles)
		{
			((MajorObject)item7).Refresh(true, type);
		}
		foreach (Assembly item8 in (ModelComponentCollection)Assemblies)
		{
			((MajorObject)item8).Refresh(true, type);
		}
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected O, but got Unknown
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Invalid comparison between Unknown and I4
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Invalid comparison between Unknown and I4
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		if (Utils.IsStandardEdition(serverEdition) && ((ModelComponentCollection)((Database)this).Translations).Count > 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Translation_NotAllow);
		}
		foreach (DataSource item in (ModelComponentCollection)DataSources)
		{
			((ModelComponent)item).Validate(errors, includeDetailedErrors, serverEdition);
		}
		foreach (DataSourceView item2 in (ModelComponentCollection)DataSourceViews)
		{
			((ModelComponent)item2).Validate(errors, includeDetailedErrors, serverEdition);
		}
		foreach (Dimension item3 in (ModelComponentCollection)Dimensions)
		{
			((ModelComponent)item3).Validate(errors, includeDetailedErrors, serverEdition);
		}
		foreach (Cube item4 in (ModelComponentCollection)Cubes)
		{
			((ModelComponent)item4).Validate(errors, includeDetailedErrors, serverEdition);
		}
		foreach (MiningStructure item5 in (ModelComponentCollection)MiningStructures)
		{
			((ModelComponent)item5).Validate(errors, includeDetailedErrors, serverEdition);
		}
		foreach (Role item6 in (ModelComponentCollection)Roles)
		{
			((ModelComponent)item6).Validate(errors, includeDetailedErrors, serverEdition);
		}
		foreach (DatabasePermission item7 in (ModelComponentCollection)DatabasePermissions)
		{
			((ModelComponent)item7).Validate(errors, includeDetailedErrors, serverEdition);
		}
		foreach (Assembly item8 in (ModelComponentCollection)Assemblies)
		{
			((ModelComponent)item8).Validate(errors, includeDetailedErrors, serverEdition);
		}
		foreach (Translation item9 in (ModelComponentCollection)((Database)this).Translations)
		{
			Translation val = item9;
			((ModelComponent)val).Validate(errors, includeDetailedErrors, serverEdition);
		}
		foreach (Account item10 in (ModelComponentCollection)Accounts)
		{
			((ModelComponent)item10).Validate(errors, includeDetailedErrors, serverEdition);
		}
		if (((int)serverEdition == 8 || (int)serverEdition == 9) && ((ModelComponentCollection)Assemblies).Count > 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Database_AssemblyNotAllowed);
		}
		return count == errors.Count;
	}

	internal override void Validate(ValidationResultCollection results, ValidationOptions flags, ServerEdition serverEdition, DismissedValidationRuleCollection dismissedRules, DismissedValidationResultCollection dismissedResults)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		((MajorObject)this).Validate(results, flags, serverEdition, dismissedRules, dismissedResults);
		int num = 0;
		bool flag = false;
		int num2 = 0;
		foreach (DataSource item in (ModelComponentCollection)DataSources)
		{
			((MajorObject)item).Validate(results, flags, serverEdition, dismissedRules, dismissedResults);
		}
		foreach (Dimension item2 in (ModelComponentCollection)Dimensions)
		{
			item2.Validate(results, flags, serverEdition, dismissedRules, dismissedResults, out var isParentChildWithOutlineCalcs);
			if (isParentChildWithOutlineCalcs)
			{
				num2++;
			}
			if (((ModelComponentCollection)item2.Attributes).Count == 1)
			{
				num++;
			}
			if (item2.Type == DimensionType.Time)
			{
				flag = true;
			}
		}
		foreach (Cube item3 in (ModelComponentCollection)Cubes)
		{
			((MajorObject)item3).Validate(results, flags, serverEdition, dismissedRules, dismissedResults);
		}
		if ((flags & 4) != 0)
		{
			if (num >= 10)
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.DatabaseHasTooManyDimensionsWithSingleAttribute, dismissedRules, dismissedResults, new string[0]);
			}
			if (!flag && ((ModelComponentCollection)Cubes).Count >= 1)
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.NoTimeDimension, dismissedRules, dismissedResults, new string[0]);
			}
			if (num2 > 3)
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.TooManyParentChildDimsWithOutlineCalcs, dismissedRules, dismissedResults, new string[0]);
			}
		}
	}

	public override Hashtable GetReferences(Hashtable references, bool forMajorChildrenAlso)
	{
		if (references == null)
		{
			references = new Hashtable();
		}
		return references;
	}

	internal override bool IsSyntacticallyValidID(string newValue, Type type, out string error)
	{
		return Utils.IsSyntacticallyValidID(newValue, type, out error);
	}

	internal override bool IsValidName(string newValue, Type type, ModelType modelType, int compatibilityLevel, NamedComponentCollection namedComponentCollection, out string error)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsValidName(newValue, type, modelType, compatibilityLevel, namedComponentCollection, out error);
	}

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
		if (model != null && ((MetadataObject)model).CompatLevelRequirement > newCompatLevel)
		{
			throw new InvalidOperationException(TomSR.Exception_CompatLevelIsNotSupported(newCompatLevel.ToString(), ((MetadataObject)model).CompatLevelRequirement.ToString(), ((MetadataObject)model).CompatLevelRequestingPath));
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
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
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
			((MetadataObject)model).MarkAsRemoved();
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
}
