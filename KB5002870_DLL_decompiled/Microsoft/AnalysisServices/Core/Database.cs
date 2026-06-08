using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.Core;

[Designer("Microsoft.AnalysisServices.Design.DatabaseDesigner,Microsoft.AnalysisServices.Design", typeof(IRootDesigner))]
[DesignerCategory("Designer")]
[DesignerSerializer("Microsoft.AnalysisServices.Project.ComponentModel.DatabaseOnlineSerializer, Microsoft.AnalysisServices.Project, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.OnlineComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[DesignerSerializer("Microsoft.DataWarehouse.Serialization.DesignXmlSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.DesignerComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[Guid("335EBEB5-D280-4A95-A133-429AD9E0D33F")]
[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public abstract class Database : ProcessableMajorObject, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
	private DateTime lastUpdate = DateTime.MinValue;

	private string imagePath;

	private string imageUniqueId;

	private string imageVersion;

	private string imageUrl;

	private DismissedValidationRuleCollection dismissedValidationRules;

	private DismissedValidationResultCollection dismissedValidationResults;

	Server IMajorObject.ParentServer => Parent;

	Database IMajorObject.ParentDatabase => this;

	Type IMajorObject.BaseType => GetBaseType();

	string IMajorObject.Path
	{
		get
		{
			IMajorObject parent = Parent;
			return ((parent == null) ? string.Empty : parent.Path) + "<DatabaseID>" + base.ID + "</DatabaseID>";
		}
	}

	IObjectReference IMajorObject.ObjectReference => GetObjectReference();

	internal bool IsRemoved { get; set; }

	[Browsable(false)]
	[XmlIgnore]
	private new DatabaseBody Body => (DatabaseBody)base.Body;

	[Browsable(false)]
	[XmlIgnore]
	public DismissedValidationRuleCollection DismissedValidationRules
	{
		get
		{
			if (dismissedValidationRules == null)
			{
				dismissedValidationRules = new DismissedValidationRuleCollection(Annotations);
			}
			return dismissedValidationRules;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public DismissedValidationResultCollection DismissedValidationResults
	{
		get
		{
			if (dismissedValidationResults == null)
			{
				dismissedValidationResults = new DismissedValidationResultCollection(Annotations);
			}
			return dismissedValidationResults;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Database_LastUpdate")]
	[ReadOnly(true)]
	public DateTime LastUpdate
	{
		get
		{
			return lastUpdate;
		}
		set
		{
			lastUpdate = value;
		}
	}

	[DefaultValue(true)]
	public bool Visible
	{
		get
		{
			return Body.visible;
		}
		set
		{
			Body.visible = value;
		}
	}

	[DefaultValue(0)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Database_Language")]
	[TypeConverter("Microsoft.AnalysisServices.Design.LanguageIdTypeConverter, Microsoft.AnalysisServices.Design")]
	public int Language
	{
		get
		{
			return Body.language;
		}
		set
		{
			Body.language = value;
		}
	}

	[Editor("Microsoft.AnalysisServices.Design.CollationPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_Database_Collation")]
	[TypeConverter("Microsoft.AnalysisServices.Design.CollationTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string Collation
	{
		get
		{
			return Body.collation;
		}
		set
		{
			Body.collation = Utils.Trim(value);
		}
	}

	[Browsable(false)]
	[XmlArray]
	public TranslationCollection Translations => Body.translations;

	[DefaultValue(ReadWriteMode.ReadWrite)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Database_ReadWriteMode")]
	[ReadOnly(true)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2008/engine/100")]
	public ReadWriteMode ReadWriteMode
	{
		get
		{
			return Body.readWriteMode;
		}
		set
		{
			Body.readWriteMode = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Configurable")]
	[LocalizedDescription("PropertyDescription_Database_DbStorageLocation")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2008/engine/100/100")]
	public string DbStorageLocation
	{
		get
		{
			return (string)GetConfigurationValue("DatabaseStorageLocations", new string[1] { base.ID }, Body.dbStorageLocation);
		}
		set
		{
			Utils.CheckValidPath(value);
			string text = Utils.Trim(value);
			SetConfigurationValue("DatabaseStorageLocations", new string[1] { base.ID }, text);
			Body.dbStorageLocation = text;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Database_ImagePath")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2010/engine/200/200")]
	public string ImagePath
	{
		get
		{
			return imagePath;
		}
		set
		{
			imagePath = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Database_ImageUniqueID")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2010/engine/200/200")]
	public string ImageUniqueID
	{
		get
		{
			return imageUniqueId;
		}
		set
		{
			imageUniqueId = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Database_ImageVersion")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2010/engine/200/200")]
	public string ImageVersion
	{
		get
		{
			return imageVersion;
		}
		set
		{
			imageVersion = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Database_ImageUrl")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2010/engine/200/200")]
	public string ImageUrl
	{
		get
		{
			return imageUrl;
		}
		set
		{
			imageUrl = value;
		}
	}

	[DefaultValue(StorageEngineUsed.Traditional)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Database_StorageEngineUsed")]
	[PropertyOrder(2)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2010/engine/200/200")]
	public StorageEngineUsed StorageEngineUsed
	{
		get
		{
			return Body.storageEngineUsed;
		}
		set
		{
			Body.storageEngineUsed = value;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public ModelType ModelType
	{
		get
		{
			switch (IsBodyLoadable() ? Body.storageEngineUsed : StorageEngineUsed.Traditional)
			{
			case StorageEngineUsed.InMemory:
			case StorageEngineUsed.TabularMetadata:
				return ModelType.Tabular;
			default:
				return ModelType.Multidimensional;
			}
		}
		set
		{
			switch (value)
			{
			case ModelType.Default:
				StorageEngineUsed = StorageEngineUsed.Traditional;
				break;
			case ModelType.Tabular:
				StorageEngineUsed = StorageEngineUsed.InMemory;
				break;
			case ModelType.Multidimensional:
				StorageEngineUsed = StorageEngineUsed.Traditional;
				break;
			}
		}
	}

	[DefaultValue(1050)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[PropertyOrder(1)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2010/engine/200")]
	public int CompatibilityLevel
	{
		get
		{
			return Body.compatibilityLevel;
		}
		set
		{
			OnCompatibilityLevelChange(value, GetCompatibilityLevel());
			Body.compatibilityLevel = value;
		}
	}

	[DefaultValue(0L)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Database_Version")]
	[ReadOnly(true)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500")]
	public long Version
	{
		get
		{
			return Body.version;
		}
		set
		{
			Body.version = value;
		}
	}

	[DefaultValue(0L)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Database_EstimatedSize")]
	[ReadOnly(true)]
	public long EstimatedSize
	{
		get
		{
			return Body.estimatedSize;
		}
		set
		{
			Body.estimatedSize = value;
		}
	}

	internal abstract string NameOnServer { get; }

	internal Server ParentOrException
	{
		get
		{
			IModelComponent parent = base.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException(this, typeof(Server));
			}
			return (Server)parent;
		}
	}

	internal Server ParentOrNull => (Server)base.Parent;

	[Browsable(false)]
	[XmlIgnore]
	public new Server Parent => ParentOrNull;

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteElementString("DatabaseID", base.ID);
	}

	void IMajorObject.CreateBody()
	{
		CreateBodyInternal();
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

	internal Database()
	{
	}

	internal Database(string name)
		: base(name, name)
	{
	}

	internal Database(string name, string id)
		: base(name, id)
	{
	}

	internal Database(ModelType modelType, int compatibilityLevel)
	{
		ModelType = modelType;
		CompatibilityLevel = compatibilityLevel;
	}

	internal override IObjectReference GetObjectReference()
	{
		throw new NotImplementedException();
	}

	internal override Type GetBaseType()
	{
		return typeof(Database);
	}

	internal override void CreateBodyInternal()
	{
		body = new DatabaseBody(this);
	}

	internal abstract void SerializeToJsonObject(object jsonObject, object options);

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
		base.CopyTo(destination, forceBodyLoading);
		database.LastUpdate = LastUpdate;
		database.ImagePath = ImagePath;
		database.ImageUniqueID = ImageUniqueID;
		database.ImageVersion = ImageVersion;
		database.ImageUrl = ImageUrl;
		if (base.IsLoaded || forceBodyLoading)
		{
			database.EstimatedSize = EstimatedSize;
			database.Visible = Visible;
			database.Language = Language;
			database.Collation = Collation;
			database.StorageEngineUsed = StorageEngineUsed;
			database.CompatibilityLevel = CompatibilityLevel;
			Translations.CopyTo(database.Translations);
			database.ReadWriteMode = ReadWriteMode;
			database.DbStorageLocation = DbStorageLocation;
			database.Version = Version;
			if (dismissedValidationRules != null)
			{
				dismissedValidationRules.Dispose();
				dismissedValidationRules = null;
			}
			if (dismissedValidationResults != null)
			{
				dismissedValidationResults.Dispose();
				dismissedValidationResults = null;
			}
		}
	}

	internal override ModelType GetModelType()
	{
		Server parentOrNull = ParentOrNull;
		if (parentOrNull != null)
		{
			switch (parentOrNull.ServerMode)
			{
			case ServerMode.Multidimensional:
				return ModelType.Multidimensional;
			case ServerMode.SharePoint:
			case ServerMode.Tabular:
				return ModelType.Tabular;
			}
		}
		return ModelType;
	}

	internal override int GetCompatibilityLevel()
	{
		if (!IsBodyLoadable())
		{
			return 1050;
		}
		return Body.compatibilityLevel;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected virtual void OnCompatibilityLevelChange(int newCompatLevel, int currentCompatLevel)
	{
	}

	public override bool CanProcess(ProcessType processType)
	{
		if (processType != ProcessType.ProcessDefault && processType != ProcessType.ProcessFull && processType != ProcessType.ProcessClear && processType != ProcessType.ProcessRecalc)
		{
			return processType == ProcessType.ProcessDefrag;
		}
		return true;
	}

	public override Hashtable GetReferences(Hashtable references, bool forMajorChildrenAlso)
	{
		if (references == null)
		{
			references = new Hashtable();
		}
		return references;
	}

	protected Server GetConnectedParentServer()
	{
		Server parentOrNull = ParentOrNull;
		if (parentOrNull == null || !parentOrNull.Connected)
		{
			throw new InvalidOperationException(SR.InvalidOperation_NoConnectedParentServer);
		}
		return parentOrNull;
	}

	public void Backup(string file)
	{
		GetConnectedParentServer().Backup(this, file, allowOverwrite: false, backupRemotePartitions: false, null, applyCompression: true, null);
	}

	public void Backup(string file, bool allowOverwrite)
	{
		GetConnectedParentServer().Backup(this, file, allowOverwrite, backupRemotePartitions: false, null, applyCompression: true, null);
	}

	public void Backup(string file, bool allowOverwrite, bool backupRemotePartitions)
	{
		GetConnectedParentServer().Backup(this, file, allowOverwrite, backupRemotePartitions, null, applyCompression: true, null);
	}

	public void Backup(string file, bool allowOverwrite, bool backupRemotePartitions, BackupLocation[] locations)
	{
		GetConnectedParentServer().Backup(this, file, allowOverwrite, backupRemotePartitions, locations, applyCompression: true, null);
	}

	public void Backup(string file, bool allowOverwrite, bool backupRemotePartitions, BackupLocation[] locations, bool applyCompression)
	{
		GetConnectedParentServer().Backup(this, file, allowOverwrite, backupRemotePartitions, locations, applyCompression, null);
	}

	public void Backup(string file, bool allowOverwrite, bool backupRemotePartitions, BackupLocation[] locations, bool applyCompression, string password)
	{
		GetConnectedParentServer().Backup(this, file, allowOverwrite, backupRemotePartitions, locations, applyCompression, password);
	}

	public void Backup(BackupInfo backupInfo)
	{
		GetConnectedParentServer().Backup(this, backupInfo);
	}

	public void Detach()
	{
		GetConnectedParentServer().Detach(this, null);
	}

	public void Detach(string password)
	{
		GetConnectedParentServer().Detach(this, password);
	}

	protected internal override void AddToContainer(IContainer container)
	{
		if (container == null)
		{
			return;
		}
		if (Site == null)
		{
			container.Add(this);
		}
		if (!base.IsLoaded)
		{
			return;
		}
		foreach (Translation translation in Translations)
		{
			translation.AddToContainer(container);
		}
	}

	internal abstract bool IsModelLoaded();

	internal abstract bool IsInTransactionInternal();
}
