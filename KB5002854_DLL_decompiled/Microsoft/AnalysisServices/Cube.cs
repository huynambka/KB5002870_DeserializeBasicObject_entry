using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;
using Microsoft.AnalysisServices.Hosting;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.AnalysisServices.Design.CubeDesigner,Microsoft.AnalysisServices.Design", typeof(IRootDesigner))]
[DesignerCategory("Designer")]
[DesignerSerializer("Microsoft.DataWarehouse.Serialization.DesignXmlSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.DesignerComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[DesignerSerializer("Microsoft.DataWarehouse.Serialization.OnlineComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.OnlineComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[Guid("127B4EBB-5328-4f6a-8A3B-72CF9BDA5F77")]
[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public sealed class Cube : ProcessableMajorObject, IMajorObject, ICloneable, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
	Database IMajorObject.ParentDatabase => Parent;

	Type IMajorObject.BaseType => typeof(Cube);

	string IMajorObject.Path
	{
		get
		{
			IMajorObject parent = Parent;
			return ((parent == null) ? string.Empty : parent.Path) + "<CubeID>" + ((NamedComponent)this).ID + "</CubeID>";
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
					objectReference.CubeID = ((NamedComponent)this).ID;
					return objectReference;
				}
			}
			return null;
		}
	}

	Database IMajorObject.ParentDatabase => (Database)(object)Parent;

	Server IMajorObject.ParentServer => (Server)(object)ParentServerOrNull;

	Type IMajorObject.BaseType => typeof(Cube);

	string IMajorObject.Path => ((IMajorObject)this).Path;

	IObjectReference IMajorObject.ObjectReference => (IObjectReference)(object)((IMajorObject)this).ObjectReference;

	[Browsable(false)]
	[XmlIgnore]
	internal CubeBody Body => (CubeBody)(object)((MajorObject)this).Body;

	[Browsable(false)]
	[XmlIgnore]
	public DataSource DataSource
	{
		get
		{
			DataSourceViewBinding source = Source;
			if (source != null)
			{
				return ParentOrException.DataSourceViews[source.DataSourceViewID].DataSourceOrExceptionOrNull;
			}
			return null;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public DataSourceView DataSourceView
	{
		get
		{
			DataSourceViewBinding source = Source;
			if (source != null)
			{
				return ParentOrException.DataSourceViews[source.DataSourceViewID];
			}
			return null;
		}
	}

	[XmlIgnore]
	internal DataSourceView DataSourceViewOrNull
	{
		get
		{
			DataSourceViewBinding source = Source;
			Database parentOrNull = ParentOrNull;
			if (source != null && parentOrNull != null)
			{
				return parentOrNull.DataSourceViews.Find(source.DataSourceViewID);
			}
			return null;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public MdxScript DefaultMdxScript
	{
		get
		{
			foreach (MdxScript item in (ModelComponentCollection)MdxScripts)
			{
				if (item.DefaultScript)
				{
					return item;
				}
			}
			return null;
		}
	}

	[DefaultValue(0)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Cube_Language")]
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
	[LocalizedDescription("PropertyDescription_Cube_Collation")]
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

	[Browsable(false)]
	[XmlArrayItem("Dimension")]
	[XmlArray]
	public CubeDimensionCollection Dimensions => Body.dimensions;

	[Browsable(false)]
	[XmlArray]
	public CubePermissionCollection CubePermissions => Body.cubePermissions;

	[Browsable(false)]
	[XmlArray]
	public PerspectiveCollection Perspectives => Body.perspectives;

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Cube_DefaultMeasure")]
	[TypeConverter("Microsoft.AnalysisServices.Design.DefaultMeasureConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string DefaultMeasure
	{
		get
		{
			return Body.defaultMeasure;
		}
		set
		{
			Body.defaultMeasure = Utils.Trim(value);
		}
	}

	[DefaultValue(true)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Cube_Visible")]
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

	[Browsable(false)]
	[XmlArray]
	public MeasureGroupCollection MeasureGroups => Body.measureGroups;

	[Editor("Microsoft.AnalysisServices.Design.CubeSourcePropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Cube_Source")]
	[MergableProperty(false)]
	[ReadOnly(true)]
	[TypeConverter("Microsoft.AnalysisServices.Design.CubeSourceTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public DataSourceViewBinding Source
	{
		get
		{
			return Body.source;
		}
		set
		{
			Body.source = (DataSourceViewBinding)Binding.ChangeValue(this, Body.source, value);
		}
	}

	[Browsable(false)]
	[XmlArray]
	public MdxScriptCollection MdxScripts => Body.mdxScripts;

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Cube_AggregationPrefix")]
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

	[DefaultValue(0)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Cube_ProcessingPriority")]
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

	[DefaultValue(StorageMode.Molap)]
	[LocalizedCategory("PropertyCategory_Storage")]
	[LocalizedDescription("PropertyDescription_Cube_StorageMode")]
	[RefreshProperties(RefreshProperties.All)]
	public StorageMode StorageMode
	{
		get
		{
			return Body.storageMode;
		}
		set
		{
			Body.storageMode = value;
		}
	}

	[DefaultValue(ProcessingMode.Regular)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Cube_ProcessingMode")]
	public ProcessingMode ProcessingMode
	{
		get
		{
			return Body.processingMode;
		}
		set
		{
			Body.processingMode = value;
		}
	}

	[Browsable(false)]
	[XmlArray]
	public KpiCollection Kpis => Body.kpis;

	[DefaultValue(null)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Cube_ErrorConfiguration")]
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

	[Browsable(false)]
	[XmlArray]
	public ActionCollection Actions => Body.actions;

	[Editor("Microsoft.AnalysisServices.Design.StorageLocationTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Configurable")]
	[LocalizedDescription("PropertyDescription_Cube_StorageLocation")]
	[TypeConverter("Microsoft.AnalysisServices.Design.StorageLocationTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string StorageLocation
	{
		get
		{
			return (string)((MajorObject)this).GetConfigurationValue("CubeStorageLocations", new string[1] { ((NamedComponent)this).ID }, (object)Body.storageLocation);
		}
		set
		{
			Utils.CheckValidPath(value);
			string text = Utils.Trim(value);
			((MajorObject)this).SetConfigurationValue("CubeStorageLocations", new string[1] { ((NamedComponent)this).ID }, (object)text);
			Body.storageLocation = text;
		}
	}

	[DefaultValue(0L)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Cube_EstimatedRows")]
	public long EstimatedRows
	{
		get
		{
			return Body.estimatedRows;
		}
		set
		{
			Body.estimatedRows = value;
		}
	}

	[DefaultValue(null)]
	[Editor("Microsoft.AnalysisServices.Design.ProactiveCachingTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Storage")]
	[LocalizedDescription("PropertyDescription_Cube_ProactiveCaching")]
	[MergableProperty(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.ProactiveCachingTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public ProactiveCaching ProactiveCaching
	{
		get
		{
			return Body.proactiveCaching;
		}
		set
		{
			Body.proactiveCaching = ProactiveCaching.ChangeValue((ModelComponent)(object)this, Body.proactiveCaching, value);
		}
	}

	[DefaultValue(ScriptCacheProcessingMode.Regular)]
	[LocalizedDescription("PropertyDescription_Cube_ScriptCacheProcessingMode")]
	public ScriptCacheProcessingMode ScriptCacheProcessingMode
	{
		get
		{
			return Body.scriptCacheProcessingMode;
		}
		set
		{
			Body.scriptCacheProcessingMode = value;
		}
	}

	[DefaultValue(ScriptErrorHandlingMode.IgnoreNone)]
	[LocalizedDescription("PropertyDescription_Cube_ScriptErrorHandlingMode")]
	public ScriptErrorHandlingMode ScriptErrorHandlingMode
	{
		get
		{
			return Body.scriptErrorHandlingMode;
		}
		set
		{
			Body.scriptErrorHandlingMode = value;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public MeasureEnumerator AllMeasures => new MeasureEnumerator(this);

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
		writer.WriteElementString("CubeID", ((NamedComponent)this).ID);
	}

	void IMajorObject.CreateBody()
	{
		((MajorObject)this).body = (MajorObjectBody)(object)new CubeBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (Parent == obj || ParentServer == obj)
		{
			return true;
		}
		if (Parent != obj.ParentDatabase)
		{
			return false;
		}
		Database parent = Parent;
		if (parent == null)
		{
			return false;
		}
		if (obj is DataSource)
		{
			foreach (MeasureGroup item in (ModelComponentCollection)MeasureGroups)
			{
				if (BindingResolver.GetDataSource(parent, item.Source, followReferences: false) == obj)
				{
					return true;
				}
				foreach (Partition item2 in (ModelComponentCollection)item.Partitions)
				{
					if (BindingResolver.GetDataSource(parent, item2.Source, followReferences: false) == obj)
					{
						return true;
					}
				}
			}
		}
		else if (obj is DataSourceView)
		{
			if (BindingResolver.GetDataSourceView(parent, Source, followReferences: false) == obj)
			{
				return true;
			}
			foreach (MeasureGroup item3 in (ModelComponentCollection)MeasureGroups)
			{
				foreach (Partition item4 in (ModelComponentCollection)item3.Partitions)
				{
					if (BindingResolver.GetDataSourceView(parent, item4.Source, followReferences: false) == obj)
					{
						return true;
					}
				}
			}
		}
		else if (obj is Dimension)
		{
			foreach (CubeDimension item5 in (ModelComponentCollection)Dimensions)
			{
				if (item5.DimensionOrNull == obj)
				{
					return true;
				}
			}
		}
		else if (obj is Cube)
		{
			foreach (MeasureGroup item6 in (ModelComponentCollection)MeasureGroups)
			{
				if (BindingResolver.GetCube(parent, item6.Source) == obj)
				{
					return true;
				}
			}
		}
		else if (obj is Role)
		{
			foreach (CubePermission item7 in (ModelComponentCollection)CubePermissions)
			{
				if (item7.RoleOrNull == obj)
				{
					return true;
				}
			}
		}
		return false;
	}

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		((IMajorObject)ParentOrException).WriteRef(writer);
		writer.WriteElementString("CubeID", ((NamedComponent)this).ID);
	}

	void IMajorObject.CreateBody()
	{
		((MajorObject)this).body = (MajorObjectBody)(object)new CubeBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		return ((IMajorObject)this).DependsOn((IMajorObject)obj);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new Cube());
	}

	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new Cube();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is Cube cube))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		((ProcessableMajorObject)this).CopyTo(destination, forceBodyLoading);
		if (((MajorObject)this).IsLoaded || forceBodyLoading)
		{
			ProactiveCaching proactiveCaching = ProactiveCaching;
			DataSourceViewBinding source = Source;
			cube.Language = Language;
			cube.Collation = Collation;
			((ModelComponentCollection)Translations).CopyTo((ModelComponentCollection)(object)cube.Translations);
			((ModelComponentCollection)Dimensions).CopyTo((ModelComponentCollection)(object)cube.Dimensions);
			((MajorObjectCollection)CubePermissions).CopyTo((MajorObjectCollection)(object)cube.CubePermissions, forceBodyLoading);
			cube.DefaultMeasure = DefaultMeasure;
			cube.Visible = Visible;
			((MajorObjectCollection)MeasureGroups).CopyTo((MajorObjectCollection)(object)cube.MeasureGroups, forceBodyLoading);
			((MajorObjectCollection)MdxScripts).CopyTo((MajorObjectCollection)(object)cube.MdxScripts, forceBodyLoading);
			cube.Source = ((source == null) ? null : ((DataSourceViewBinding)source.Clone()));
			cube.AggregationPrefix = AggregationPrefix;
			cube.ProcessingPriority = ProcessingPriority;
			cube.StorageMode = StorageMode;
			cube.ProcessingMode = ProcessingMode;
			((ModelComponentCollection)Kpis).CopyTo((ModelComponentCollection)(object)cube.Kpis);
			((ModelComponentCollection)Actions).CopyTo((ModelComponentCollection)(object)cube.Actions);
			cube.ErrorConfiguration = ((ErrorConfiguration == null) ? null : ErrorConfiguration.Clone());
			cube.StorageLocation = StorageLocation;
			cube.EstimatedRows = EstimatedRows;
			((ProcessableMajorObject)cube).LastProcessed = ((ProcessableMajorObject)this).LastProcessed;
			cube.ProactiveCaching = proactiveCaching?.Clone();
			cube.ScriptCacheProcessingMode = ScriptCacheProcessingMode;
			cube.ScriptErrorHandlingMode = ScriptErrorHandlingMode;
			((MajorObjectCollection)Perspectives).CopyTo((MajorObjectCollection)(object)cube.Perspectives, forceBodyLoading);
		}
	}

	public Cube()
	{
	}

	public Cube(string name)
		: base(name)
	{
		((NamedComponent)this).ID = Utils.GetNewID(name, ((object)this).GetType());
	}

	public Cube(string name, string id)
		: base(name, id)
	{
	}

	public MeasureGroup LinkMeasureGroup(MeasureGroup source, string dataSourceId)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		return LinkMeasureGroup(source, dataSourceId, ((NamedComponentCollection)MeasureGroups).GetNewName(((NamedComponent)source).Name));
	}

	public MeasureGroup LinkMeasureGroup(MeasureGroup source, string dataSourceId, string name)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (dataSourceId == null)
		{
			throw new ArgumentNullException("dataSourceId");
		}
		if (source.Parent == null)
		{
			throw new ArgumentException(SR.SourceMeasureGroupForLinkingNeedsParentCube, "source");
		}
		MeasureGroupCollection measureGroups = MeasureGroups;
		MeasureGroup measureGroup = new MeasureGroup(((NamedComponentCollection)measureGroups).GetNewName(name), ((NamedComponentCollection)measureGroups).GetNewID(name));
		MeasureCollection measures = measureGroup.Measures;
		measureGroup.Source = new MeasureGroupBinding(dataSourceId, ((NamedComponent)source.ParentOrException).ID, ((NamedComponent)source).ID);
		measureGroups.Add(measureGroup);
		foreach (Measure item in (ModelComponentCollection)source.Measures)
		{
			if (item.Source != null)
			{
				Measure measure2 = item.Clone();
				((NamedComponent)measure2).ID = ((NamedComponentCollection)measures).GetNewID(((NamedComponent)item).ID);
				((NamedComponent)measure2).Name = ((NamedComponentCollection)measures).GetNewName(((NamedComponent)item).Name);
				measure2.Source.Source = new MeasureBinding(((NamedComponent)item).ID);
				measures.Add(measure2);
			}
		}
		return measureGroup;
	}

	protected internal override void AfterInsert(int index)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((MajorObject)this).InternalState != 0 || !((MajorObject)this).IsLoaded)
		{
			return;
		}
		foreach (CubeDimension item in (ModelComponentCollection)Dimensions)
		{
			item.UpdateDependents();
		}
	}

	internal override void RefreshMajorChildren(RefreshType type)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		foreach (MeasureGroup item in (ModelComponentCollection)MeasureGroups)
		{
			((MajorObject)item).Refresh(true, type);
		}
		foreach (Perspective item2 in (ModelComponentCollection)Perspectives)
		{
			((MajorObject)item2).Refresh(true, type);
		}
		foreach (MdxScript item3 in (ModelComponentCollection)MdxScripts)
		{
			((MajorObject)item3).Refresh(true, type);
		}
		foreach (CubePermission item4 in (ModelComponentCollection)CubePermissions)
		{
			((MajorObject)item4).Refresh(true, type);
		}
	}

	public Cube CopyTo(Cube obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public Cube Clone()
	{
		return CopyTo(new Cube());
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
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		if ((int)processType != 5 && (int)processType != 0 && (int)processType != 3 && (int)processType != 4 && (int)processType != 6 && (int)processType != 7 && (int)processType != 9)
		{
			return (int)processType == 11;
		}
		return true;
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return Validate(errors, includeDetailedErrors, validateBindings: true, serverEdition);
	}

	public bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, bool validateBindings, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		CubeDimensionCollection dimensions = Dimensions;
		if (Utils.IsStandardEdition(serverEdition))
		{
			if (((ModelComponentCollection)Translations).Count > 0)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Translation_NotAllow);
			}
			if (((ModelComponentCollection)Perspectives).Count > 0)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Cube_PerspectiveNotAllow);
			}
		}
		if (!Utils.IsEnterpriseEdition(serverEdition) && ProactiveCaching != null && ProactiveCaching.Enabled)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ProactiveCaching_CanNotEnable);
		}
		Source?.Validate((ModelComponent)(object)this, AllowedBindingsHelper.CubeSource, errors, DataSourceViewOrNull, serverEdition);
		foreach (Translation item in (ModelComponentCollection)Translations)
		{
			Translation val = item;
			((ModelComponent)val).Validate(errors, includeDetailedErrors, serverEdition);
		}
		if (((ModelComponentCollection)dimensions).Count == 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Cube_NoDimensionsDefined);
		}
		else
		{
			ArrayList arrayList = new ArrayList(((ModelComponentCollection)dimensions).Count);
			foreach (CubeDimension item2 in (ModelComponentCollection)dimensions)
			{
				((ModelComponent)item2).Validate(errors, includeDetailedErrors, serverEdition);
				if (item2.HierarchyUniqueNameStyle == HierarchyUniqueNameStyle.ExcludeDimensionName)
				{
					arrayList.Add(item2);
				}
			}
			int i = 0;
			for (int count2 = arrayList.Count; i < count2; i++)
			{
				for (int j = i + 1; j < count2; j++)
				{
					CubeDimension cubeDimension2 = (CubeDimension)arrayList[i];
					CubeDimension cubeDimension3 = (CubeDimension)arrayList[j];
					if (HaveCommonHierarchyOrAttributeHierarchyNames(cubeDimension2, cubeDimension3))
					{
						errors.Add((IModelComponent)(object)this, ValidationSR.Cube_CubeDimensionsWithExcludeDimensionNameAndDuplicateHierarchies(((NamedComponent)cubeDimension2).Name, ((NamedComponent)cubeDimension3).Name));
					}
				}
			}
		}
		foreach (CubePermission item3 in (ModelComponentCollection)CubePermissions)
		{
			((ModelComponent)item3).Validate(errors, includeDetailedErrors, serverEdition);
		}
		foreach (Perspective item4 in (ModelComponentCollection)Perspectives)
		{
			((ModelComponent)item4).Validate(errors, includeDetailedErrors, serverEdition);
		}
		foreach (MeasureGroup item5 in (ModelComponentCollection)MeasureGroups)
		{
			item5.Validate(errors, includeDetailedErrors, validateBindings, serverEdition);
		}
		MdxScriptCollection mdxScripts = MdxScripts;
		if (((ModelComponentCollection)mdxScripts).Count > 0)
		{
			ArrayList arrayList2 = new ArrayList(((ModelComponentCollection)mdxScripts).Count);
			foreach (MdxScript item6 in (ModelComponentCollection)mdxScripts)
			{
				((ModelComponent)item6).Validate(errors, includeDetailedErrors, serverEdition);
				if (item6.DefaultScript)
				{
					arrayList2.Add(item6);
				}
			}
			if (arrayList2.Count == 0)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Cube_NoDefaultMdxScriptDefined);
			}
			else if (arrayList2.Count > 1)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Cube_MultipleDefaultMdxScriptsDefined(Utils.GetLocalizedList(arrayList2)));
				if (includeDetailedErrors)
				{
					foreach (MdxScript item7 in arrayList2)
					{
						errors.Add((IModelComponent)(object)item7, ValidationSR.MdxScript_ThereAreOtherDefaultMdxScriptsInTheCube, (ErrorPriority)1);
					}
				}
			}
			arrayList2.Clear();
		}
		foreach (Kpi item8 in (ModelComponentCollection)Kpis)
		{
			((ModelComponent)item8).Validate(errors, includeDetailedErrors, serverEdition);
		}
		foreach (Action item9 in (ModelComponentCollection)Actions)
		{
			((ModelComponent)item9).Validate(errors, includeDetailedErrors, serverEdition);
		}
		return count == errors.Count;
	}

	internal override void Validate(ValidationResultCollection results, ValidationOptions flags, ServerEdition serverEdition, DismissedValidationRuleCollection dismissedRules, DismissedValidationResultCollection dismissedResults)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		((MajorObject)this).Validate(results, flags, serverEdition, dismissedRules, dismissedResults);
		MeasureGroupCollection measureGroups = MeasureGroups;
		int count = ((ModelComponentCollection)measureGroups).Count;
		foreach (MeasureGroup item in (ModelComponentCollection)measureGroups)
		{
			((MajorObject)item).Validate(results, flags, serverEdition, dismissedRules, dismissedResults);
		}
		foreach (Perspective item2 in (ModelComponentCollection)Perspectives)
		{
			((MajorObject)item2).Validate(results, flags, serverEdition, dismissedRules, dismissedResults);
		}
		if ((flags & 4) == 0)
		{
			return;
		}
		if (dismissedRules == null || !dismissedRules.Contains(ValidationRule.MeasureGroupsWithTheSameDimensionalityAndGranularity))
		{
			int i = 0;
			for (int num = count - 1; i < num; i++)
			{
				for (int j = i + 1; j < count; j++)
				{
					MeasureGroup measureGroup2 = measureGroups[i];
					MeasureGroup measureGroup3 = measureGroups[j];
					if ((dismissedResults == null || !dismissedResults.Contains((ModelComponent)(object)this, ValidationRule.MeasureGroupsWithTheSameDimensionalityAndGranularity, new string[2]
					{
						((NamedComponent)measureGroup2).Name,
						((NamedComponent)measureGroup3).Name
					})) && !measureGroup2.IsDistinctCountOnly && !measureGroup3.IsDistinctCountOnly && HaveTheSameDimensionalityAndGranularity(measureGroup2, measureGroup3))
					{
						results.Add((ModelComponent)(object)this, ValidationRule.MeasureGroupsWithTheSameDimensionalityAndGranularity, new string[2]
						{
							((NamedComponent)measureGroup2).Name,
							((NamedComponent)measureGroup3).Name
						});
					}
				}
			}
		}
		if (count >= 15)
		{
			results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.CubeHasTooManyMeasureGroups, dismissedRules, dismissedResults, new string[0]);
		}
		if (((ModelComponentCollection)Dimensions).Count == 1)
		{
			results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.CubeWithSingleDimension, dismissedRules, dismissedResults, new string[0]);
		}
		if (count >= 2 && (dismissedRules == null || !dismissedRules.Contains(ValidationRule.IndependentMeasureGroup)))
		{
			foreach (MeasureGroup item3 in (ModelComponentCollection)measureGroups)
			{
				if (dismissedResults != null && dismissedResults.Contains((ModelComponent)(object)item3, ValidationRule.IndependentMeasureGroup, new string[0]))
				{
					continue;
				}
				bool flag = true;
				MeasureGroupDimensionCollection dimensions = item3.Dimensions;
				foreach (MeasureGroup item4 in (ModelComponentCollection)measureGroups)
				{
					if (item4 != item3 && HaveCommonDimensions(dimensions, item4.Dimensions))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					results.Add((ModelComponent)(object)item3, ValidationRule.IndependentMeasureGroup, new string[0]);
				}
			}
		}
		if (count >= 2 && (dismissedRules == null || !dismissedRules.Contains(ValidationRule.IntermediateGranularityNotAggregated)))
		{
			foreach (MeasureGroupAttribute intermediateGranularity in GetIntermediateGranularities())
			{
				CubeAttribute cubeAttributeOrException = intermediateGranularity.CubeAttributeOrException;
				CubeDimension parentOrException = cubeAttributeOrException.ParentOrException;
				DimensionAttribute attributeOrNull = cubeAttributeOrException.AttributeOrNull;
				Dimension parentOrNull = attributeOrNull.ParentOrNull;
				if (attributeOrNull == null || parentOrNull == null || parentOrNull.StorageMode == DimensionStorageMode.Rolap)
				{
					continue;
				}
				MeasureGroup parentMeasureGroupOrNull = intermediateGranularity.ParentMeasureGroupOrNull;
				if (parentMeasureGroupOrNull == null || !((IOnDemandLoadableCollection)parentMeasureGroupOrNull.AggregationDesigns).Loaded)
				{
					continue;
				}
				foreach (AggregationDesign item5 in (ModelComponentCollection)parentMeasureGroupOrNull.AggregationDesigns)
				{
					if ((dismissedResults == null || !dismissedResults.Contains((ModelComponent)(object)item5, ValidationRule.IntermediateGranularityNotAggregated, new string[2]
					{
						((NamedComponent)parentOrException).Name,
						((NamedComponent)attributeOrNull).Name
					})) && !item5.HasAggregationsForAttribute(cubeAttributeOrException))
					{
						results.Add((ModelComponent)(object)item5, ValidationRule.IntermediateGranularityNotAggregated, new string[2]
						{
							((NamedComponent)parentOrException).Name,
							((NamedComponent)attributeOrNull).Name
						});
					}
				}
			}
		}
		if (dismissedRules != null && dismissedRules.Contains(ValidationRule.CubeAttributeAggregationUsageWithUnaryOperatorOrCustomRollup))
		{
			return;
		}
		foreach (CubeDimension item6 in (ModelComponentCollection)Dimensions)
		{
			Dimension dimensionOrNull = item6.DimensionOrNull;
			if (dimensionOrNull == null)
			{
				continue;
			}
			DimensionAttributeCollection attributes = dimensionOrNull.Attributes;
			foreach (CubeAttribute item7 in (ModelComponentCollection)item6.Attributes)
			{
				DimensionAttribute dimensionAttribute = attributes.Find(item7.AttributeID);
				if (dimensionAttribute == null || (dimensionAttribute.UnaryOperatorColumn == null && dimensionAttribute.CustomRollupColumn == null))
				{
					continue;
				}
				if (dimensionAttribute.Usage == AttributeUsage.Parent)
				{
					DimensionAttribute keyAttribute = dimensionOrNull.KeyAttribute;
					if (keyAttribute != null)
					{
						CubeAttribute cubeAttribute2 = item6.Attributes.Find(((NamedComponent)keyAttribute).ID);
						if (cubeAttribute2 != null && cubeAttribute2.AggregationUsage != AggregationUsage.Full)
						{
							results.AddIfAllowed((ModelComponent)(object)cubeAttribute2, ValidationRule.CubeAttributeAggregationUsageWithUnaryOperatorOrCustomRollup, (DismissedValidationRuleCollection)null, dismissedResults, new string[0]);
						}
					}
				}
				else if (item7.AggregationUsage != AggregationUsage.Full)
				{
					results.AddIfAllowed((ModelComponent)(object)item7, ValidationRule.CubeAttributeAggregationUsageWithUnaryOperatorOrCustomRollup, (DismissedValidationRuleCollection)null, dismissedResults, new string[0]);
				}
			}
		}
	}

	private IEnumerable GetIntermediateGranularities()
	{
		Hashtable hashtable = new Hashtable();
		foreach (MeasureGroup item in (ModelComponentCollection)MeasureGroups)
		{
			foreach (MeasureGroupDimension item2 in (ModelComponentCollection)item.Dimensions)
			{
				if (!(item2 is ManyToManyMeasureGroupDimension))
				{
					continue;
				}
				MeasureGroup measureGroupOrNull = ((ManyToManyMeasureGroupDimension)item2).MeasureGroupOrNull;
				if (measureGroupOrNull == null)
				{
					continue;
				}
				MeasureGroupDimensionCollection dimensions = measureGroupOrNull.Dimensions;
				if (((ModelComponentCollection)dimensions).Count == 0)
				{
					continue;
				}
				foreach (MeasureGroupDimension item3 in (ModelComponentCollection)item.Dimensions)
				{
					if (!(dimensions.Find(item3.CubeDimensionID) is RegularMeasureGroupDimension regularMeasureGroupDimension))
					{
						continue;
					}
					MeasureGroupAttribute measureGroupAttribute = null;
					foreach (MeasureGroupAttribute item4 in (ModelComponentCollection)regularMeasureGroupDimension.Attributes)
					{
						if (item4.Type == MeasureGroupAttributeType.Granularity)
						{
							measureGroupAttribute = item4;
							break;
						}
					}
					if (measureGroupAttribute != null)
					{
						hashtable[measureGroupAttribute] = null;
					}
				}
			}
		}
		return hashtable.Keys;
	}

	private static bool HaveTheSameDimensionalityAndGranularity(MeasureGroup mg1, MeasureGroup mg2)
	{
		MeasureGroupDimensionCollection dimensions = mg1.Dimensions;
		MeasureGroupDimensionCollection dimensions2 = mg2.Dimensions;
		if (((ModelComponentCollection)dimensions).Count != ((ModelComponentCollection)dimensions2).Count)
		{
			return false;
		}
		foreach (MeasureGroupDimension item in (ModelComponentCollection)mg1.Dimensions)
		{
			if (!item.HasSameDimensionalityAndGranularity(dimensions2.Find(item.CubeDimensionID)))
			{
				return false;
			}
		}
		return true;
	}

	private static bool HaveCommonDimensions(MeasureGroupDimensionCollection mgDimensions1, MeasureGroupDimensionCollection mgDimensions2)
	{
		foreach (MeasureGroupDimension item in (ModelComponentCollection)mgDimensions1)
		{
			if (mgDimensions2.Contains(item.CubeDimensionID))
			{
				return true;
			}
		}
		return false;
	}

	private bool HaveCommonHierarchyOrAttributeHierarchyNames(CubeDimension cubeDimension1, CubeDimension cubeDimension2)
	{
		Dimension dimensionOrNull = cubeDimension1.DimensionOrNull;
		if (dimensionOrNull == null)
		{
			return false;
		}
		Dimension dimensionOrNull2 = cubeDimension2.DimensionOrNull;
		if (dimensionOrNull2 == null)
		{
			return false;
		}
		foreach (CubeHierarchy item in (ModelComponentCollection)cubeDimension1.Hierarchies)
		{
			if (item.Enabled)
			{
				Hierarchy hierarchyOrNull = item.HierarchyOrNull;
				if (hierarchyOrNull != null && HasEnabledHierarchyOrAttributeHierarchy(dimensionOrNull2, cubeDimension2, ((NamedComponent)hierarchyOrNull).Name))
				{
					return true;
				}
			}
		}
		foreach (DimensionAttribute item2 in (ModelComponentCollection)dimensionOrNull.Attributes)
		{
			CubeAttribute cubeAttribute = cubeDimension1.Attributes.Find(((NamedComponent)item2).ID);
			if (((cubeAttribute == null && item2.AttributeHierarchyEnabled) || (cubeAttribute != null && cubeAttribute.AttributeHierarchyEnabled)) && HasEnabledHierarchyOrAttributeHierarchy(dimensionOrNull2, cubeDimension2, ((NamedComponent)item2).Name))
			{
				return true;
			}
		}
		return false;
	}

	private bool HasEnabledHierarchyOrAttributeHierarchy(Dimension dimension, CubeDimension cubeDimension, string hierarchyName)
	{
		Hierarchy hierarchy = dimension.Hierarchies.FindByName(hierarchyName);
		if (hierarchy != null)
		{
			CubeHierarchy cubeHierarchy = cubeDimension.Hierarchies.Find(((NamedComponent)hierarchy).ID);
			if (cubeHierarchy != null && cubeHierarchy.Enabled)
			{
				return true;
			}
		}
		DimensionAttribute dimensionAttribute = dimension.Attributes.FindByName(hierarchyName);
		if (dimensionAttribute != null)
		{
			return cubeDimension.Attributes.Find(((NamedComponent)dimensionAttribute).ID)?.AttributeHierarchyEnabled ?? dimensionAttribute.AttributeHierarchyEnabled;
		}
		return false;
	}

	public override Hashtable GetDependents(Hashtable dependents)
	{
		if (dependents == null)
		{
			throw new ArgumentNullException("dependents");
		}
		Database parent = Parent;
		if (parent == null)
		{
			return dependents;
		}
		foreach (MiningStructure item in (ModelComponentCollection)parent.MiningStructures)
		{
			if (!dependents.Contains(item) && this == BindingResolver.GetCube(parent, item.Source))
			{
				dependents.Add(item, this);
				((MajorObject)item).GetDependents(dependents);
			}
		}
		return dependents;
	}

	public override Hashtable GetReferences(Hashtable references, bool forMajorChildrenAlso)
	{
		references = ((MajorObject)this).GetReferences(references, forMajorChildrenAlso);
		DataSourceView dataSourceView = DataSourceView;
		if (dataSourceView != null)
		{
			references[dataSourceView] = null;
		}
		foreach (CubeDimension item in (ModelComponentCollection)Dimensions)
		{
			Dimension dimensionOrNull = item.DimensionOrNull;
			if (dimensionOrNull != null)
			{
				references[dimensionOrNull] = null;
			}
		}
		if (forMajorChildrenAlso)
		{
			foreach (CubePermission item2 in (ModelComponentCollection)CubePermissions)
			{
				Role roleOrNull = item2.RoleOrNull;
				if (roleOrNull != null)
				{
					references[roleOrNull] = null;
				}
			}
			foreach (MeasureGroup item3 in (ModelComponentCollection)MeasureGroups)
			{
				item3.GetReferences(references, forMajorChildrenAlso, outsideCubeOnly: true);
			}
		}
		return references;
	}

	protected internal override void GetCreateReferences(Hashtable createReferences, bool includePermissions, bool includePartitions)
	{
		DataSourceView dataSourceView = DataSourceView;
		if (dataSourceView != null)
		{
			((MajorObject)dataSourceView).GetCreateReferences(createReferences, includePermissions, includePartitions);
		}
		foreach (CubeDimension item in (ModelComponentCollection)Dimensions)
		{
			Dimension dimensionOrNull = item.DimensionOrNull;
			if (dimensionOrNull != null)
			{
				createReferences[dimensionOrNull] = null;
				((MajorObject)dimensionOrNull).GetCreateReferences(createReferences, includePermissions, includePartitions);
			}
		}
	}

	protected internal override void GetDropDependents(Hashtable dependentsToAlter, Hashtable dependentsToDrop)
	{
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
		return (string)errorConfiguration.parent.GetConfigurationValue("CubeKeyErrorLogFiles", new string[1] { ((NamedComponent)errorConfiguration.parent).ID }, defaultValue);
	}

	internal override void SetErrorConfigurationValue(ErrorConfiguration errorConfiguration, string value)
	{
		errorConfiguration.parent.SetConfigurationValue("CubeKeyErrorLogFiles", new string[1] { ((NamedComponent)errorConfiguration.parent).ID }, (object)value);
	}
}
