using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Data;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.AnalysisServices.Design.MiningModelDesigner, Microsoft.AnalysisServices.Design", typeof(IRootDesigner))]
[DesignerCategory("Designer")]
[DesignerSerializer("Microsoft.DataWarehouse.Serialization.DesignXmlSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.DesignerComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[DesignerSerializer("Microsoft.DataWarehouse.Serialization.OnlineComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.OnlineComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[Guid("EEF145A8-5946-492d-9422-032C1178B04F")]
[XmlRoot(ElementName = "MiningStructure", Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public sealed class MiningStructure : ProcessableMajorObject, IMajorObject, ICloneable, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
	Database IMajorObject.ParentDatabase => ParentOrNull;

	Server IMajorObject.ParentServer => ParentServerOrNull;

	Type IMajorObject.BaseType => typeof(MiningStructure);

	string IMajorObject.Path
	{
		get
		{
			IMajorObject parent = Parent;
			return ((parent == null) ? string.Empty : parent.Path) + "<MiningStructureID>" + ((NamedComponent)this).ID + "</MiningStructureID>";
		}
	}

	ObjectReference IMajorObject.ObjectReference
	{
		get
		{
			IMajorObject parent = Parent;
			if (parent != null)
			{
				ObjectReference objectReference = parent.ObjectReference;
				if (objectReference != null)
				{
					objectReference.MiningStructureID = ((NamedComponent)this).ID;
					return objectReference;
				}
			}
			return null;
		}
	}

	Database IMajorObject.ParentDatabase => (Database)(object)ParentOrNull;

	Server IMajorObject.ParentServer => (Server)(object)ParentServerOrNull;

	Type IMajorObject.BaseType => typeof(MiningStructure);

	string IMajorObject.Path => ((IMajorObject)this).Path;

	IObjectReference IMajorObject.ObjectReference => (IObjectReference)(object)((IMajorObject)this).ObjectReference;

	private MiningStructureBody Body => (MiningStructureBody)(object)((MajorObject)this).Body;

	internal ScalarMiningStructureColumn PrimaryKeyColumn
	{
		get
		{
			ArrayList arrayList = new ArrayList(1);
			foreach (MiningStructureColumn item in (ModelComponentCollection)Columns)
			{
				if (!(item is ScalarMiningStructureColumn))
				{
					continue;
				}
				ScalarMiningStructureColumn scalarMiningStructureColumn = (ScalarMiningStructureColumn)item;
				if (scalarMiningStructureColumn.IsKey)
				{
					if (!(scalarMiningStructureColumn.Content == "Key Time"))
					{
						return scalarMiningStructureColumn;
					}
					arrayList.Add(scalarMiningStructureColumn);
				}
			}
			if (arrayList.Count == 1)
			{
				return (ScalarMiningStructureColumn)arrayList[0];
			}
			return null;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public string CaseTableName
	{
		get
		{
			string text = ((ModelComponent)this).Annotations.GetText(GetAnnotationNameWithNameSpace("CaseTableName"));
			if (text != null)
			{
				return text;
			}
			foreach (MiningStructureColumn item in (ModelComponentCollection)Columns)
			{
				if (item is ScalarMiningStructureColumn scalarMiningStructureColumn && scalarMiningStructureColumn.KeyColumns.Count > 0 && scalarMiningStructureColumn.KeyColumns[0].Source is ColumnBinding columnBinding)
				{
					return columnBinding.TableID;
				}
			}
			return null;
		}
		set
		{
			((ModelComponent)this).Annotations.SetText(GetAnnotationNameWithNameSpace("CaseTableName"), value);
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public DataSource DataSource => BindingResolver.GetDataSource(ParentOrNull, Source, followReferences: true);

	[Browsable(false)]
	[XmlIgnore]
	public DataSourceView DataSourceView => BindingResolver.GetDataSourceView(ParentOrNull, Source, followReferences: true);

	internal DataSet SourceSchema => DataSourceView?.Schema;

	internal CubeDimension SourceCubeDimension
	{
		get
		{
			if (Source is CubeDimensionBinding { DataSourceID: "." } cubeDimensionBinding)
			{
				Database parentOrNull = ParentOrNull;
				if (parentOrNull != null)
				{
					Cube cube = parentOrNull.Cubes.Find(cubeDimensionBinding.CubeID);
					if (cube != null)
					{
						return cube.Dimensions.Find(cubeDimensionBinding.CubeDimensionID);
					}
				}
			}
			return null;
		}
	}

	internal Cube SourceCube
	{
		get
		{
			if (Source is CubeDimensionBinding { DataSourceID: "." } cubeDimensionBinding)
			{
				Database parentOrNull = ParentOrNull;
				if (parentOrNull != null)
				{
					return parentOrNull.Cubes.Find(cubeDimensionBinding.CubeID);
				}
			}
			return null;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public string FilterComponent
	{
		get
		{
			return ((ModelComponent)this).Annotations.GetText("MDXFilterComponent");
		}
		set
		{
			((ModelComponent)this).Annotations.SetText("MDXFilterComponent", value);
		}
	}

	[LocalizedDescription("PropertyDescription_MiningStructure_Source")]
	[MergableProperty(false)]
	[ReadOnly(true)]
	[TypeConverter("Microsoft.AnalysisServices.Design.BindingTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public Binding Source
	{
		get
		{
			return Body.source;
		}
		set
		{
			Body.source = Binding.ChangeValue(this, Body.source, value);
		}
	}

	[Browsable(false)]
	[XmlArrayItem(typeof(Translation), ElementName = "Translation")]
	public TranslationCollection Translations => Body.translations;

	[DefaultValue(0)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_MiningStructure_Language")]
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
	[LocalizedDescription("PropertyDescription_MiningStructure_Collation")]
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
	[XmlArrayItem(typeof(MiningStructureColumn), ElementName = "Column")]
	public MiningStructureColumnCollection Columns => Body.columns;

	[Browsable(false)]
	[XmlArrayItem(typeof(MiningModel), ElementName = "MiningModel")]
	public MiningModelCollection MiningModels => Body.miningModels;

	[Browsable(false)]
	[XmlArray]
	public MiningStructurePermissionCollection MiningStructurePermissions => Body.permissions;

	[DefaultValue(null)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_MiningStructure_ErrorConfiguration")]
	[XmlElement(IsNullable = false)]
	public ErrorConfiguration ErrorConfiguration
	{
		get
		{
			return Body.errorConfiguration;
		}
		set
		{
			Body.errorConfiguration = Utils.ChangeValue((MajorObject)(object)this, Body.errorConfiguration, value);
		}
	}

	[DefaultValue(MiningStructureCacheMode.KeepTrainingCases)]
	[LocalizedDescription("PropertyDescription_MiningStructure_CacheMode")]
	[RefreshProperties(RefreshProperties.All)]
	public MiningStructureCacheMode CacheMode
	{
		get
		{
			return Body.cacheMode;
		}
		set
		{
			Body.cacheMode = value;
		}
	}

	[DefaultValue(0)]
	[LocalizedDescription("PropertyDescription_MiningStructure_HoldoutMaxPercent")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2008/engine/100/100")]
	public int HoldoutMaxPercent
	{
		get
		{
			return Body.holdoutMaxPercent;
		}
		set
		{
			if (value > 99)
			{
				value = 99;
			}
			if (value < 0)
			{
				value = 0;
			}
			Body.holdoutMaxPercent = value;
		}
	}

	[DefaultValue(0L)]
	[LocalizedDescription("PropertyDescription_MiningStructure_HoldoutMaxCases")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2008/engine/100/100")]
	public long HoldoutMaxCases
	{
		get
		{
			return Body.holdoutMaxCases;
		}
		set
		{
			if (value < 0)
			{
				value = 0L;
			}
			Body.holdoutMaxCases = value;
		}
	}

	[DefaultValue(0L)]
	[LocalizedDescription("PropertyDescription_MiningStructure_HoldoutSeed")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2008/engine/100/100")]
	public long HoldoutSeed
	{
		get
		{
			return Body.holdoutSeed;
		}
		set
		{
			if (value < 0)
			{
				value = 0L;
			}
			Body.holdoutSeed = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(0L)]
	[LocalizedDescription("PropertyDescription_MiningStructure_HoldoutActualSize")]
	[ReadOnly(true)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2008/engine/100/100")]
	public long HoldoutActualSize
	{
		get
		{
			return Body.holdoutActualSize;
		}
		set
		{
			Body.holdoutActualSize = value;
		}
	}

	internal Database ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Database));
			}
			return (Database)(object)parent;
		}
	}

	internal Database ParentOrNull => (Database)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public Database Parent => ParentOrNull;

	internal Server ParentServerOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Database));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Server));
			}
			return (Server)(object)parent;
		}
	}

	internal Server ParentServerOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			return (Server)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Server ParentServer => ParentServerOrNull;

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		((IMajorObject)ParentOrException).WriteRef(writer);
		writer.WriteElementString("MiningStructureID", ((NamedComponent)this).ID);
	}

	void IMajorObject.CreateBody()
	{
		((MajorObject)this).body = (MajorObjectBody)(object)new MiningStructureBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (Parent == obj || ParentServerOrNull == obj)
		{
			return true;
		}
		if (Parent != obj.ParentDatabase)
		{
			return false;
		}
		Database parentOrNull = ParentOrNull;
		if (parentOrNull == null)
		{
			return false;
		}
		if (obj is DataSource)
		{
			if (BindingResolver.GetDataSource(parentOrNull, Source, followReferences: false) == obj)
			{
				return true;
			}
		}
		else if (obj is DataSourceView)
		{
			if (BindingResolver.GetDataSourceView(parentOrNull, Source, followReferences: false) == obj)
			{
				return true;
			}
		}
		else if (obj is Cube)
		{
			if (BindingResolver.GetCube(parentOrNull, Source) == obj)
			{
				return true;
			}
		}
		else if (obj is Role)
		{
			foreach (MiningStructurePermission item in (ModelComponentCollection)MiningStructurePermissions)
			{
				if (item.RoleOrNull == obj)
				{
					return true;
				}
			}
		}
		return false;
	}

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		((IMajorObject)this).WriteRef(writer);
	}

	void IMajorObject.CreateBody()
	{
		((MajorObject)this).body = (MajorObjectBody)(object)new MiningStructureBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		return ((IMajorObject)this).DependsOn((IMajorObject)obj);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new MiningStructure());
	}

	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new MiningStructure();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is MiningStructure miningStructure))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		((ProcessableMajorObject)this).CopyTo(destination, forceBodyLoading);
		if (((MajorObject)this).IsLoaded || forceBodyLoading)
		{
			miningStructure.Source = Source?.Clone();
			((ModelComponentCollection)Translations).CopyTo((ModelComponentCollection)(object)miningStructure.Translations);
			miningStructure.Language = Language;
			miningStructure.Collation = Collation;
			((ModelComponentCollection)Columns).CopyTo((ModelComponentCollection)(object)miningStructure.Columns);
			((MajorObjectCollection)MiningStructurePermissions).CopyTo((MajorObjectCollection)(object)miningStructure.MiningStructurePermissions, forceBodyLoading);
			((MajorObjectCollection)MiningModels).CopyTo((MajorObjectCollection)(object)miningStructure.MiningModels, forceBodyLoading);
			miningStructure.ErrorConfiguration = ((ErrorConfiguration == null) ? null : ErrorConfiguration.Clone());
			miningStructure.CacheMode = CacheMode;
			miningStructure.HoldoutMaxPercent = HoldoutMaxPercent;
			miningStructure.HoldoutMaxCases = HoldoutMaxCases;
			miningStructure.HoldoutSeed = HoldoutSeed;
			miningStructure.HoldoutActualSize = HoldoutActualSize;
		}
	}

	public MiningStructure()
	{
	}

	public MiningStructure(string name)
		: base(name)
	{
		((NamedComponent)this).ID = Utils.GetNewID(name, ((object)this).GetType());
	}

	public MiningStructure(string name, string id)
		: base(name, id)
	{
	}

	public MiningModel CreateMiningModel()
	{
		return CreateMiningModel(addToCollection: true);
	}

	public MiningModel CreateMiningModel(bool addToCollection)
	{
		return CreateMiningModel(addToCollection, ((NamedComponentCollection)MiningModels).GetNewName(((NamedComponent)this).Name.TrimStart('_')));
	}

	public MiningModel CreateMiningModel(bool addToCollection, string name)
	{
		MiningModel miningModel = ((!addToCollection) ? new MiningModel(name) : MiningModels.Add(name));
		miningModel.Algorithm = "Microsoft_Decision_Trees";
		miningModel.Language = Language;
		foreach (MiningStructureColumn item in (ModelComponentCollection)Columns)
		{
			miningModel.Columns.Add(item.CreateDerivedColumn());
		}
		return miningModel;
	}

	public MiningStructure CopyTo(MiningStructure obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public MiningStructure Clone()
	{
		return CopyTo(new MiningStructure());
	}

	internal override void RefreshMajorChildren(RefreshType type)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		foreach (MiningModel item in (ModelComponentCollection)MiningModels)
		{
			((MajorObject)item).Refresh(true, type);
		}
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		bool flag = false;
		if (Utils.IsStandardEdition(serverEdition) && ((ModelComponentCollection)Translations).Count > 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Translation_NotAllow);
		}
		Binding source = Source;
		if (source is DataSourceViewBinding)
		{
			flag = true;
			((DataSourceViewBinding)source).Validate((ModelComponent)(object)this, AllowedBindingsHelper.MiningStructureSource, errors, DataSourceView, serverEdition);
		}
		else if (source is CubeDimensionBinding)
		{
			((CubeDimensionBinding)source).Validate((ModelComponent)(object)this, AllowedBindingsHelper.MiningStructureSource, ParentOrException, errors, serverEdition);
		}
		else if (source != null)
		{
			Type[] allowedBindingTypes = AllowedBindingsHelper.GetAllowedBindingTypes(this, AllowedBindingsHelper.MiningStructureSource);
			errors.Add((IModelComponent)(object)this, ValidationSR.BindingProperty_InvalidType(AllowedBindingsHelper.MiningStructureSource, source.GetType().Name, Utils.GetLocalizedList(allowedBindingTypes)));
		}
		bool flag2 = false;
		foreach (MiningModel item in (ModelComponentCollection)MiningModels)
		{
			((ModelComponent)item).Validate(errors, includeDetailedErrors, serverEdition);
			if (string.Compare(item.Algorithm, "Microsoft_Time_Series", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				flag2 = true;
			}
		}
		MiningStructureColumnCollection columns = Columns;
		ArrayList arrayList = new ArrayList(1);
		ArrayList arrayList2 = new ArrayList(1);
		bool flag3 = true;
		ArrayList arrayList3 = new ArrayList(((ModelComponentCollection)columns).Count);
		ArrayList arrayList4 = new ArrayList(((ModelComponentCollection)columns).Count);
		DataSet dataSet = (flag ? DataSourceView : null)?.Schema;
		foreach (MiningStructureColumn item2 in (ModelComponentCollection)columns)
		{
			bool flag4 = ((ModelComponent)item2).Validate(errors, includeDetailedErrors, serverEdition);
			if (item2 is ScalarMiningStructureColumn)
			{
				ScalarMiningStructureColumn scalarMiningStructureColumn = (ScalarMiningStructureColumn)item2;
				if (scalarMiningStructureColumn.IsKey)
				{
					if (flag && dataSet != null)
					{
						CheckIfKeyColumnsAreNotBasedOnGuidDataColumns(errors, scalarMiningStructureColumn, dataSet);
					}
					if (scalarMiningStructureColumn.Content == "Key Time")
					{
						arrayList2.Add(item2);
					}
					else
					{
						arrayList.Add(item2);
					}
					if (!flag4)
					{
						flag3 = false;
					}
				}
				else if (flag4)
				{
					arrayList4.Add(item2);
				}
			}
			else
			{
				arrayList3.Add(item2);
			}
		}
		if (arrayList.Count == 0 && arrayList2.Count == 1)
		{
			arrayList.Add(arrayList2[0]);
			arrayList2.Clear();
		}
		for (int num = arrayList2.Count - 1; num >= 0; num--)
		{
			arrayList4.Add(arrayList2[num]);
		}
		if (arrayList.Count == 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.MiningStructureColumns_KeyColumnNotDefined);
		}
		else if (arrayList.Count > 1)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.MiningStructureColumns_MultipleKeyColumnsDefined(Utils.GetLocalizedList(arrayList)));
		}
		else
		{
			if (flag && flag3 && arrayList4.Count > 0)
			{
				Utils.CheckThePathsBetweenTheKeyAndTheOtherColumns(errors, (ScalarMiningStructureColumn)arrayList[0], arrayList4, DataSourceView);
			}
			if (flag2)
			{
				CheckForKeyType((ICollection)(object)columns, "Key Time", out var hasKeyType, out var hasMultipleKeyType, out var hasMultipleKey);
				if (!hasKeyType && arrayList3.Count == 0)
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.MiningStructure_KeyTimeNotDefined);
				}
				if (hasKeyType && arrayList3.Count > 0)
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.MiningStructure_KeyTimeNotAllowed);
				}
				if (hasMultipleKeyType)
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.MiningStructure_MultipleKeyTimeNotAllowed);
				}
				foreach (TableMiningStructureColumn item3 in arrayList3)
				{
					CheckForKeyType((ICollection)(object)item3.Columns, "Key Time", out hasKeyType, out hasMultipleKeyType, out hasMultipleKey);
					if (!hasKeyType)
					{
						errors.Add((IModelComponent)(object)item3, ValidationSR.MiningStructure_KeyTimeInNestedTableNotDefined(((NamedComponent)item3).Name));
					}
					else if (hasMultipleKey)
					{
						errors.Add((IModelComponent)(object)item3, ValidationSR.MiningStructure_MultipleKeyNotAllowedInNestedTable(((NamedComponent)item3).Name));
					}
				}
			}
		}
		arrayList.Clear();
		arrayList3.Clear();
		arrayList4.Clear();
		return count == errors.Count;
	}

	private void CheckIfKeyColumnsAreNotBasedOnGuidDataColumns(ValidationErrorCollection errors, ScalarMiningStructureColumn column, DataSet dataSet)
	{
		DataTableCollection tables = dataSet.Tables;
		foreach (DataItem item in (IEnumerable)column.KeyColumns)
		{
			if (!(item.Source is ColumnBinding columnBinding))
			{
				continue;
			}
			DataTable dataTable = tables[columnBinding.TableID];
			if (dataTable != null)
			{
				DataColumn dataColumn = dataTable.Columns[columnBinding.ColumnID];
				if (dataColumn != null && dataColumn.DataType == typeof(Guid))
				{
					errors.Add((IModelComponent)(object)column, ValidationSR.MiningStructureColumn_KeyColumnIsBasedOnGuidDataColumn(dataTable.TableName, dataColumn.ColumnName));
					break;
				}
			}
		}
	}

	private static string GetAnnotationNameWithNameSpace(string annotationName)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}:{1}", "http://schemas.microsoft.com/DataWarehouse/Designer/1.0", annotationName);
	}

	private void CheckForKeyType(ICollection columns, string keyType, out bool hasKeyType, out bool hasMultipleKeyType, out bool hasMultipleKey)
	{
		int num = 0;
		hasKeyType = (hasMultipleKeyType = false);
		foreach (MiningStructureColumn column in columns)
		{
			if (!(column is ScalarMiningStructureColumn { IsKey: not false } scalarMiningStructureColumn))
			{
				continue;
			}
			num++;
			if (scalarMiningStructureColumn.Content == keyType)
			{
				if (hasKeyType)
				{
					hasMultipleKeyType = true;
				}
				hasKeyType = true;
			}
		}
		hasMultipleKey = num > 1;
	}

	public override bool CanProcess(ProcessType processType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if ((int)processType != 5 && (int)processType != 0 && (int)processType != 6 && (int)processType != 7)
		{
			return (int)processType == 8;
		}
		return true;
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

	internal override object GetErrorConfigurationValue(ErrorConfiguration errorConfiguration, object defaultValue)
	{
		return (string)errorConfiguration.parent.GetConfigurationValue("MiningStructureKeyErrorLogFiles", new string[1] { ((NamedComponent)errorConfiguration.parent).ID }, defaultValue);
	}

	internal override void SetErrorConfigurationValue(ErrorConfiguration errorConfiguration, string value)
	{
		errorConfiguration.parent.SetConfigurationValue("MiningStructureKeyErrorLogFiles", new string[1] { ((NamedComponent)errorConfiguration.parent).ID }, (object)value);
	}
}
