using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;
using Microsoft.AnalysisServices.Hosting;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.AnalysisServices.Design.MeasureGroupDesigner, Microsoft.AnalysisServices.Design, PublicKeyToken=89845dcd8080cc91")]
[Guid("0A29598F-69D9-4380-BA02-A784A5798FE0")]
[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public sealed class MeasureGroup : ProcessableMajorObject, IMajorObject, ICloneable, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
	Database IMajorObject.ParentDatabase => ParentDatabaseOrNull;

	Server IMajorObject.ParentServer => ParentServerOrNull;

	Type IMajorObject.BaseType => typeof(MeasureGroup);

	string IMajorObject.Path
	{
		get
		{
			IMajorObject parent = Parent;
			return ((parent == null) ? string.Empty : parent.Path) + "<MeasureGroupID>" + ((NamedComponent)this).ID + "</MeasureGroupID>";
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
					objectReference.MeasureGroupID = ((NamedComponent)this).ID;
					return objectReference;
				}
			}
			return null;
		}
	}

	Database IMajorObject.ParentDatabase => (Database)(object)ParentDatabaseOrNull;

	Server IMajorObject.ParentServer => (Server)(object)ParentServerOrNull;

	Type IMajorObject.BaseType => typeof(MeasureGroup);

	string IMajorObject.Path => ((IMajorObject)this).Path;

	IObjectReference IMajorObject.ObjectReference => (IObjectReference)(object)((IMajorObject)this).ObjectReference;

	private MeasureGroupBody Body => (MeasureGroupBody)(object)((MajorObject)this).Body;

	[Browsable(false)]
	[XmlIgnore]
	public bool IsLinked => null != Source;

	[Browsable(false)]
	[XmlIgnore]
	internal bool IsDistinctCountOnly
	{
		get
		{
			MeasureCollection measures = Measures;
			if (((ModelComponentCollection)measures).Count == 1)
			{
				return measures[0].AggregateFunction == AggregationFunction.DistinctCount;
			}
			return false;
		}
	}

	[Browsable(false)]
	[XmlArray]
	public TranslationCollection Translations => Body.translations;

	[DefaultValue(MeasureGroupType.Regular)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_MeasureGroup_Type")]
	public MeasureGroupType Type
	{
		get
		{
			return Body.type;
		}
		set
		{
			Body.type = value;
		}
	}

	[Browsable(false)]
	[XmlArray]
	public MeasureCollection Measures => Body.measures;

	[DefaultValue(DataAggregationMode.DataAndCacheAggregatable)]
	[LocalizedDescription("PropertyDescription_MeasureGroup_DataAggregation")]
	public DataAggregationMode DataAggregation
	{
		get
		{
			return Body.dataAggregation;
		}
		set
		{
			Body.dataAggregation = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_MeasureGroup_Source")]
	[MergableProperty(false)]
	[ReadOnly(true)]
	[TypeConverter("Microsoft.AnalysisServices.Design.BindingTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public MeasureGroupBinding Source
	{
		get
		{
			return Body.source;
		}
		set
		{
			Body.source = (MeasureGroupBinding)Binding.ChangeValue(this, Body.source, value);
		}
	}

	[LocalizedCategory("PropertyCategory_Storage")]
	[LocalizedDescription("PropertyDescription_MeasureGroup_StorageMode")]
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

	[Editor("Microsoft.AnalysisServices.Design.StorageLocationTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Configurable")]
	[LocalizedDescription("PropertyDescription_MeasureGroup_StorageLocation")]
	[TypeConverter("Microsoft.AnalysisServices.Design.StorageLocationTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string StorageLocation
	{
		get
		{
			Cube parentOrNull = ParentOrNull;
			if (parentOrNull == null)
			{
				return Body.storageLocation;
			}
			return (string)((MajorObject)this).GetConfigurationValue("MeasureGroupStorageLocations", new string[2]
			{
				((NamedComponent)parentOrNull).ID,
				((NamedComponent)this).ID
			}, (object)Body.storageLocation);
		}
		set
		{
			Utils.CheckValidPath(value);
			string text = Utils.Trim(value);
			Cube parentOrNull = ParentOrNull;
			if (parentOrNull != null)
			{
				((MajorObject)this).SetConfigurationValue("MeasureGroupStorageLocations", new string[2]
				{
					((NamedComponent)parentOrNull).ID,
					((NamedComponent)this).ID
				}, (object)text);
			}
			Body.storageLocation = text;
		}
	}

	[DefaultValue(true)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_MeasureGroup_IgnoreUnrelatedDimensions")]
	public bool IgnoreUnrelatedDimensions
	{
		get
		{
			return Body.ignoreUnrelatedDimensions;
		}
		set
		{
			Body.ignoreUnrelatedDimensions = value;
		}
	}

	[DefaultValue(0L)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_MeasureGroup_EstimatedRows")]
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
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_MeasureGroup_ErrorConfiguration")]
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

	[DefaultValue(0L)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_MeasureGroup_EstimatedSize")]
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

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_MeasureGroup_ProcessingMode")]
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

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_MeasureGroup_AggregationPrefix")]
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
	[LocalizedDescription("PropertyDescription_MeasureGroup_ProcessingPriority")]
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
	[XmlArrayItem("Dimension")]
	[XmlArray]
	public MeasureGroupDimensionCollection Dimensions => Body.dimensions;

	[Browsable(false)]
	[XmlArray]
	public PartitionCollection Partitions => Body.partitions;

	[Browsable(false)]
	[XmlArray]
	public AggregationDesignCollection AggregationDesigns => Body.aggregationDesigns;

	[DefaultValue(null)]
	[Editor("Microsoft.AnalysisServices.Design.ProactiveCachingTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Storage")]
	[LocalizedDescription("PropertyDescription_MeasureGroup_ProactiveCaching")]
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

	[DefaultValue(ShardingMode.NotSharded)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500")]
	public ShardingMode ShardedMode
	{
		get
		{
			return Body.shardedMode;
		}
		set
		{
			Body.shardedMode = value;
		}
	}

	internal DataSource SourceDataSource => BindingResolver.GetDataSource(ParentDatabaseOrNull, Source, followReferences: true);

	internal Cube SourceCube => BindingResolver.GetCube(ParentDatabaseOrNull, Source);

	internal MeasureGroup SourceMeasureGroup => BindingResolver.GetMeasureGroup(ParentDatabaseOrNull, Source);

	private DataSet Schema => ParentOrNull?.DataSourceViewOrNull?.Schema;

	internal Cube ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
			}
			return (Cube)(object)parent;
		}
	}

	internal Cube ParentOrNull => (Cube)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public Cube Parent => ParentOrNull;

	internal Database ParentDatabaseOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Database));
			}
			return (Database)(object)parent;
		}
	}

	internal Database ParentDatabaseOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			return (Database)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Database ParentDatabase => ParentDatabaseOrNull;

	internal Server ParentServerOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
			}
			parent = parent.Parent;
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
			parent = parent.Parent;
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
		writer.WriteElementString("MeasureGroupID", ((NamedComponent)this).ID);
	}

	void IMajorObject.CreateBody()
	{
		((MajorObject)this).body = (MajorObjectBody)(object)new MeasureGroupBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (Parent == obj || ParentDatabaseOrNull == obj || ParentServerOrNull == obj)
		{
			return true;
		}
		Database parentDatabaseOrNull = ParentDatabaseOrNull;
		if (parentDatabaseOrNull != obj.ParentDatabase)
		{
			return false;
		}
		if (parentDatabaseOrNull != null)
		{
			if (obj is DataSource)
			{
				if (BindingResolver.GetDataSource(parentDatabaseOrNull, Source, followReferences: false) == obj)
				{
					return true;
				}
				foreach (Partition item in (ModelComponentCollection)Partitions)
				{
					if (BindingResolver.GetDataSource(parentDatabaseOrNull, item.Source, followReferences: false) == obj)
					{
						return true;
					}
				}
			}
			else if (obj is DataSourceView)
			{
				foreach (Partition item2 in (ModelComponentCollection)Partitions)
				{
					if (BindingResolver.GetDataSourceView(parentDatabaseOrNull, item2.Source, followReferences: false) == obj)
					{
						return true;
					}
				}
			}
			else if (obj is Dimension)
			{
				foreach (MeasureGroupDimension item3 in (ModelComponentCollection)Dimensions)
				{
					if (item3.DimensionOrNull == obj)
					{
						return true;
					}
					if (item3 is ReferenceMeasureGroupDimension)
					{
						if (((ReferenceMeasureGroupDimension)item3).IntermediateDimensionOrNull == obj)
						{
							return true;
						}
					}
					else if (item3 is DataMiningMeasureGroupDimension && ((DataMiningMeasureGroupDimension)item3).CaseDimensionOrNull == obj)
					{
						return true;
					}
				}
			}
		}
		if (obj is MeasureGroup)
		{
			foreach (MeasureGroupDimension item4 in (ModelComponentCollection)Dimensions)
			{
				if (item4 is ManyToManyMeasureGroupDimension && ((ManyToManyMeasureGroupDimension)item4).MeasureGroupOrNull == obj)
				{
					return false;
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
		((MajorObject)this).body = (MajorObjectBody)(object)new MeasureGroupBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		return ((IMajorObject)this).DependsOn((IMajorObject)obj);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new MeasureGroup());
	}

	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new MeasureGroup();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is MeasureGroup measureGroup))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		((ProcessableMajorObject)this).CopyTo(destination, forceBodyLoading);
		if (((MajorObject)this).IsLoaded || forceBodyLoading)
		{
			ProactiveCaching proactiveCaching = ProactiveCaching;
			MeasureGroupBinding source = Source;
			((ModelComponentCollection)Translations).CopyTo((ModelComponentCollection)(object)measureGroup.Translations);
			measureGroup.Type = Type;
			((ModelComponentCollection)Measures).CopyTo((ModelComponentCollection)(object)measureGroup.Measures);
			measureGroup.DataAggregation = DataAggregation;
			measureGroup.Source = ((source == null) ? null : ((MeasureGroupBinding)source.Clone()));
			measureGroup.StorageMode = StorageMode;
			measureGroup.StorageLocation = StorageLocation;
			measureGroup.IgnoreUnrelatedDimensions = IgnoreUnrelatedDimensions;
			measureGroup.EstimatedRows = EstimatedRows;
			measureGroup.ErrorConfiguration = ((ErrorConfiguration == null) ? null : ErrorConfiguration.Clone());
			measureGroup.EstimatedSize = EstimatedSize;
			measureGroup.ProcessingMode = ProcessingMode;
			measureGroup.AggregationPrefix = AggregationPrefix;
			measureGroup.ProcessingPriority = ProcessingPriority;
			((ModelComponentCollection)Dimensions).CopyTo((ModelComponentCollection)(object)measureGroup.Dimensions);
			((MajorObjectCollection)Partitions).CopyTo((MajorObjectCollection)(object)measureGroup.Partitions, forceBodyLoading);
			((MajorObjectCollection)AggregationDesigns).CopyTo((MajorObjectCollection)(object)measureGroup.AggregationDesigns, forceBodyLoading);
			measureGroup.ProactiveCaching = proactiveCaching?.Clone();
			measureGroup.ShardedMode = ShardedMode;
		}
	}

	protected internal override void BeforeRemove(bool cleanUp)
	{
		Cube parentOrNull = ParentOrNull;
		if (parentOrNull == null)
		{
			return;
		}
		string iD = ((NamedComponent)this).ID;
		foreach (MeasureGroup item in (ModelComponentCollection)parentOrNull.MeasureGroups)
		{
			if (item == this)
			{
				continue;
			}
			MeasureGroupDimensionCollection dimensions = item.Dimensions;
			int i = 0;
			for (int num = ((ModelComponentCollection)dimensions).Count; i < num; i++)
			{
				if (dimensions[i] is ManyToManyMeasureGroupDimension manyToManyMeasureGroupDimension && manyToManyMeasureGroupDimension.MeasureGroupOrNull == this)
				{
					((ModelComponentCollection)dimensions).RemoveAt(i, true);
					num--;
					i--;
				}
			}
		}
		foreach (Perspective item2 in (ModelComponentCollection)parentOrNull.Perspectives)
		{
			((ModelComponentCollection)item2.MeasureGroups).Remove(iD, true, false);
		}
	}

	public MeasureGroup()
	{
	}

	public MeasureGroup(string name)
		: base(name)
	{
		((NamedComponent)this).ID = Utils.GetNewID(name, ((object)this).GetType());
		((MajorObject)this).body = (MajorObjectBody)(object)new MeasureGroupBody(this);
	}

	public MeasureGroup(string name, string id)
		: base(name, id)
	{
		((MajorObject)this).body = (MajorObjectBody)(object)new MeasureGroupBody(this);
	}

	public MeasureGroup CopyTo(MeasureGroup obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public MeasureGroup Clone()
	{
		return CopyTo(new MeasureGroup());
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
		//IL_0016: Invalid comparison between Unknown and I4
		if ((int)processType != 5 && (int)processType != 0 && (int)processType != 3 && (int)processType != 4 && (int)processType != 6)
		{
			return (int)processType == 11;
		}
		return true;
	}

	internal override void RefreshMajorChildren(RefreshType type)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		foreach (Partition item in (ModelComponentCollection)Partitions)
		{
			((MajorObject)item).Refresh(true, type);
		}
		foreach (AggregationDesign item2 in (ModelComponentCollection)AggregationDesigns)
		{
			((MajorObject)item2).Refresh(true, type);
		}
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return Validate(errors, includeDetailedErrors, validateBindings: true, serverEdition);
	}

	private string GetCubeDimensionTextForValidate(MeasureGroupDimension msrGrpDim)
	{
		CubeDimension cubeDimensionOrNull = msrGrpDim.CubeDimensionOrNull;
		if (cubeDimensionOrNull != null)
		{
			return ((NamedComponent)cubeDimensionOrNull).Name;
		}
		return msrGrpDim.CubeDimensionID;
	}

	internal bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, bool validateBindings, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		MeasureGroupBinding source = Source;
		if (Utils.IsStandardEdition(serverEdition))
		{
			if (source != null && source.DataSourceID != null && source.DataSourceID != ".")
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.MeasureGroup_LinkingToAnotherDatabaseNotAllowed);
			}
			if (((ModelComponentCollection)Translations).Count > 0)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Translation_NotAllow);
			}
		}
		if (!Utils.IsEnterpriseEdition(serverEdition) && ProactiveCaching != null && ProactiveCaching.Enabled)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ProactiveCaching_CanNotEnable);
		}
		_ = ((NamedComponent)ParentOrException).Name;
		string name = ((NamedComponent)this).Name;
		MeasureGroupDimensionCollection dimensions = Dimensions;
		MeasureCollection measures = Measures;
		bool isLinked = IsLinked;
		bool flag = false;
		bool flag2 = false;
		ArrayList arrayList = new ArrayList(1);
		ArrayList arrayList2 = new ArrayList(1);
		if (source != null && source.Validate((ModelComponent)(object)this, AllowedBindingsHelper.MeasureGroupSource, ParentDatabaseOrNull, errors, serverEdition) && source.DataSourceID == "." && Utils.AreIDsEqual(source.CubeID, ((NamedComponent)ParentOrException).ID))
		{
			if (Utils.AreIDsEqual(source.MeasureGroupID, ((NamedComponent)this).ID))
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.MeasureGroup_SourceIsSelf);
			}
			else
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.MeasureGroup_SourceMeasureGroupIsInTheSameCube);
			}
		}
		if (((ModelComponentCollection)dimensions).Count == 0)
		{
			if (!isLinked)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.MeasureGroup_NoDimensionsDefined(name));
			}
		}
		else
		{
			Dimension dimension = null;
			bool flag3 = false;
			ArrayList arrayList3 = new ArrayList();
			bool flag4 = false;
			foreach (MeasureGroupDimension item in (ModelComponentCollection)dimensions)
			{
				Dimension dimensionOrNull = item.DimensionOrNull;
				((ModelComponent)item).Validate(errors, includeDetailedErrors, serverEdition);
				if (dimensionOrNull == null)
				{
					continue;
				}
				if (dimensionOrNull.Type == DimensionType.Time)
				{
					flag2 = true;
				}
				if (dimensionOrNull.Type == DimensionType.Accounts)
				{
					arrayList2.Add(dimensionOrNull);
				}
				if (item is DegenerateMeasureGroupDimension)
				{
					if (dimension == null)
					{
						dimension = dimensionOrNull;
					}
					else if (dimension != dimensionOrNull)
					{
						flag3 = true;
					}
				}
				else
				{
					if (!(item is ReferenceMeasureGroupDimension) || arrayList3.IndexOf(item) >= 0)
					{
						continue;
					}
					int count2 = arrayList3.Count;
					ReferenceMeasureGroupDimension referenceMeasureGroupDimension = (ReferenceMeasureGroupDimension)item;
					do
					{
						int num = arrayList3.IndexOf(referenceMeasureGroupDimension);
						if (num >= count2)
						{
							flag4 = true;
							if (includeDetailedErrors)
							{
								StringCollection stringCollection = new StringCollection();
								int i = num;
								for (int count3 = arrayList3.Count; i < count3; i++)
								{
									MeasureGroupDimension msrGrpDim = (MeasureGroupDimension)arrayList3[i];
									stringCollection.Add(GetCubeDimensionTextForValidate(msrGrpDim));
								}
								string text = ValidationSR.ReferenceMeasureGroupDimension_LoopDetected(Utils.GetLocalizedList(stringCollection), name);
								int j = num;
								for (int count4 = arrayList3.Count; j < count4; j++)
								{
									MeasureGroupDimension measureGroupDimension2 = (MeasureGroupDimension)arrayList3[j];
									errors.Add((IModelComponent)(object)measureGroupDimension2, text);
								}
							}
							break;
						}
						if (num >= 0)
						{
							break;
						}
						arrayList3.Add(referenceMeasureGroupDimension);
						referenceMeasureGroupDimension = dimensions.Find(referenceMeasureGroupDimension.IntermediateCubeDimensionID) as ReferenceMeasureGroupDimension;
					}
					while (referenceMeasureGroupDimension != null);
				}
			}
			if (flag4)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.MeasureGroup_ContainsRelationshipsParticipatingInLoops(name));
			}
			if (flag3)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.MeasureGroup_DegenerateDimensionsAreBasedOnDifferentDimensions);
			}
			else if (dimension != null)
			{
				string iD = ((NamedComponent)dimension).ID;
				foreach (CubeDimension item2 in (ModelComponentCollection)ParentOrException.Dimensions)
				{
					if (Utils.AreIDsEqual(item2.DimensionID, iD) && !(dimensions.Find(((NamedComponent)item2).ID) is DegenerateMeasureGroupDimension))
					{
						errors.Add((IModelComponent)(object)this, ValidationSR.MeasureGroup_CubeDimensionIsNotIncludedAsDegenerate(((NamedComponent)item2).Name, name));
					}
				}
			}
		}
		if (((ModelComponentCollection)measures).Count == 0)
		{
			if (!isLinked)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.MeasureGroup_NoMeasuresDefined);
			}
		}
		else
		{
			foreach (Measure item3 in (ModelComponentCollection)Measures)
			{
				item3.Validate(errors, includeDetailedErrors, validateBindings, serverEdition);
				if (item3.IsSemiadditive)
				{
					flag = true;
				}
				if (item3.AggregateFunction == AggregationFunction.ByAccount)
				{
					arrayList.Add(item3);
				}
			}
		}
		if (flag && !flag2)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.MeasureGroup_SemiadditiveMeasureRequiresTimeDimension);
		}
		if (arrayList.Count > 0)
		{
			bool flag6;
			if (arrayList2.Count == 1)
			{
				Dimension dimension2 = (Dimension)arrayList2[0];
				DimensionAttribute dimensionAttribute = null;
				int num2 = 0;
				bool flag5 = false;
				foreach (DimensionAttribute item4 in (ModelComponentCollection)dimension2.Attributes)
				{
					if (item4.Type == AttributeType.Account)
					{
						dimensionAttribute = item4;
						num2++;
					}
					if (item4.Usage == AttributeUsage.Parent)
					{
						flag5 = true;
					}
				}
				flag6 = num2 != 1 || (flag5 && dimensionAttribute.Usage != AttributeUsage.Parent);
			}
			else
			{
				flag6 = true;
			}
			if (flag6)
			{
				foreach (Measure item5 in arrayList)
				{
					errors.Add((IModelComponent)(object)item5, ValidationSR.Measure_ByAccountRequiresAccountDimensionAndAttribute);
				}
			}
		}
		if (((IOnDemandLoadableCollection)AggregationDesigns).Loaded)
		{
			foreach (AggregationDesign item6 in (ModelComponentCollection)AggregationDesigns)
			{
				((ModelComponent)item6).Validate(errors, includeDetailedErrors, serverEdition);
			}
		}
		if (((IOnDemandLoadableCollection)Partitions).Loaded)
		{
			int num3 = 0;
			ArrayList arrayList4 = new ArrayList(1);
			foreach (Partition item7 in (ModelComponentCollection)Partitions)
			{
				((ModelComponent)item7).Validate(errors, includeDetailedErrors, serverEdition);
				if (item7.Type == PartitionType.Writeback)
				{
					arrayList4.Add(item7);
				}
				else
				{
					num3++;
				}
			}
			if (arrayList4.Count > 0)
			{
				DataSet schema = Schema;
				if (schema != null)
				{
					ArrayList arrayList5 = new ArrayList();
					DataTableCollection tables = schema.Tables;
					foreach (Measure item8 in (ModelComponentCollection)measures)
					{
						if (item8.AggregateFunction != AggregationFunction.Sum || IsBoundToUnsignedColumn(item8, tables))
						{
							arrayList5.Add(item8);
						}
					}
					if (arrayList5.Count > 0)
					{
						string localizedList = Utils.GetLocalizedList(arrayList4);
						string localizedList2 = Utils.GetLocalizedList(arrayList5);
						errors.Add((IModelComponent)(object)this, ValidationSR.MeasureGroup_WriteEnabledWithNonSumOrUnsignedMeasures(localizedList, localizedList2));
					}
				}
			}
			if (!Utils.IsEnterpriseEdition(serverEdition) && num3 > 3)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.MeasureGroup_AtMostTwoNonWritebackPartition);
			}
		}
		return count == errors.Count;
	}

	internal override void Validate(ValidationResultCollection results, ValidationOptions flags, ServerEdition serverEdition, DismissedValidationRuleCollection dismissedRules, DismissedValidationResultCollection dismissedResults)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		((MajorObject)this).Validate(results, flags, serverEdition, dismissedRules, dismissedResults);
		bool flag = false;
		int num = 0;
		PartitionCollection partitions = Partitions;
		AggregationDesignCollection aggregationDesigns = AggregationDesigns;
		StringDictionary stringDictionary = new StringDictionary();
		foreach (MeasureGroupDimension item in (ModelComponentCollection)Dimensions)
		{
			item.Validate(results, flags, serverEdition, dismissedRules, dismissedResults);
		}
		if (((IOnDemandLoadableCollection)partitions).Loaded)
		{
			foreach (Partition item2 in (ModelComponentCollection)partitions)
			{
				((MajorObject)item2).Validate(results, flags, serverEdition, dismissedRules, dismissedResults);
				if (item2.EstimatedRows == 0)
				{
					if (item2.EstimatedSize > 262144000)
					{
						flag = true;
					}
					else if (item2.EstimatedSize < 52428800)
					{
						num++;
					}
				}
				else if (item2.EstimatedRows > 20000000)
				{
					flag = true;
				}
				else if (item2.EstimatedRows < 2000000)
				{
					num++;
				}
				string aggregationDesignID = item2.AggregationDesignID;
				if (aggregationDesignID != null)
				{
					stringDictionary[aggregationDesignID] = null;
				}
			}
			if (!IsLinked && ((ModelComponentCollection)partitions).Count == 0)
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.MeasureGroupWithNoPartitions, dismissedRules, dismissedResults, new string[0]);
			}
		}
		if (((IOnDemandLoadableCollection)aggregationDesigns).Loaded)
		{
			foreach (AggregationDesign item3 in (ModelComponentCollection)aggregationDesigns)
			{
				((MajorObject)item3).Validate(results, flags, serverEdition, dismissedRules, dismissedResults);
			}
		}
		if ((flags & 4) == 0)
		{
			return;
		}
		bool flag2 = false;
		bool flag3 = true;
		foreach (Measure item4 in (ModelComponentCollection)Measures)
		{
			if (item4.IsSemiadditive)
			{
				flag2 = true;
				if (!flag3)
				{
					break;
				}
			}
			else
			{
				flag3 = false;
				if (flag2)
				{
					break;
				}
			}
		}
		if (flag)
		{
			results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.MeasureGroupHasLargePartitions, dismissedRules, dismissedResults, new string[0]);
		}
		if (num >= 5)
		{
			results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.MeasureGroupHasPartitionsToConsolidate, dismissedRules, dismissedResults, new string[0]);
		}
		if (((IOnDemandLoadableCollection)aggregationDesigns).Loaded)
		{
			int count = ((ModelComponentCollection)aggregationDesigns).Count;
			if (stringDictionary.Count < count && (dismissedRules == null || !dismissedRules.Contains(ValidationRule.AggregationDesignIsNotUsedByAnyPartition)))
			{
				foreach (AggregationDesign item5 in (ModelComponentCollection)aggregationDesigns)
				{
					if (!stringDictionary.ContainsKey(((NamedComponent)item5).ID))
					{
						results.AddIfAllowed((ModelComponent)(object)item5, ValidationRule.AggregationDesignIsNotUsedByAnyPartition, (DismissedValidationRuleCollection)null, dismissedResults, new string[0]);
					}
				}
			}
			if (count > 3)
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.MeasureGroupHasTooManyAggregationDesigns, dismissedRules, dismissedResults, new string[0]);
			}
		}
		stringDictionary.Clear();
		stringDictionary = null;
		if (dismissedRules == null || !dismissedRules.Contains(ValidationRule.DistinctCountMeasure))
		{
			MeasureCollection measures = Measures;
			if (((ModelComponentCollection)measures).Count > 1)
			{
				foreach (Measure item6 in (ModelComponentCollection)measures)
				{
					if (item6.AggregateFunction == AggregationFunction.DistinctCount)
					{
						results.AddIfAllowed((ModelComponent)(object)item6, ValidationRule.DistinctCountMeasure, (DismissedValidationRuleCollection)null, dismissedResults, new string[0]);
					}
				}
			}
		}
		if (flag2 && (dismissedRules == null || !dismissedRules.Contains(ValidationRule.MeasureGroupWithSemiAdditiveMeasuresAndRolapDimension)))
		{
			foreach (MeasureGroupDimension item7 in (ModelComponentCollection)Dimensions)
			{
				CubeDimension cubeDimensionOrNull = item7.CubeDimensionOrNull;
				if (cubeDimensionOrNull != null && (dismissedResults == null || !dismissedResults.Contains((ModelComponent)(object)this, ValidationRule.MeasureGroupWithSemiAdditiveMeasuresAndRolapDimension, new string[1] { ((NamedComponent)cubeDimensionOrNull).Name })))
				{
					Dimension dimensionOrNull = cubeDimensionOrNull.DimensionOrNull;
					if (dimensionOrNull != null && dimensionOrNull.HasRolapSettings)
					{
						results.Add((ModelComponent)(object)this, ValidationRule.MeasureGroupWithSemiAdditiveMeasuresAndRolapDimension, new string[1] { ((NamedComponent)cubeDimensionOrNull).Name });
					}
				}
			}
		}
		if (!((IOnDemandLoadableCollection)aggregationDesigns).Loaded)
		{
			return;
		}
		if (flag3)
		{
			if (dismissedRules != null && dismissedRules.Contains(ValidationRule.AggregationsForTimeGranularityWithOnlySemiAdditiveMeasures))
			{
				return;
			}
			CubeAttribute timeGranularity = GetTimeGranularity();
			{
				foreach (AggregationDesign item8 in (ModelComponentCollection)AggregationDesigns)
				{
					if ((dismissedResults == null || !dismissedResults.Contains((ModelComponent)(object)item8, ValidationRule.AggregationsForTimeGranularityWithOnlySemiAdditiveMeasures, new string[0])) && !item8.AllAggregationsHaveAttribute(timeGranularity))
					{
						results.Add((ModelComponent)(object)item8, ValidationRule.AggregationsForTimeGranularityWithOnlySemiAdditiveMeasures, new string[0]);
					}
				}
				return;
			}
		}
		if (!flag2 || (dismissedRules != null && dismissedRules.Contains(ValidationRule.AggregationsForTimeGranularityWithSemiAdditiveMeasures)))
		{
			return;
		}
		CubeAttribute timeGranularity2 = GetTimeGranularity();
		foreach (AggregationDesign item9 in (ModelComponentCollection)AggregationDesigns)
		{
			if ((dismissedResults == null || !dismissedResults.Contains((ModelComponent)(object)item9, ValidationRule.AggregationsForTimeGranularityWithSemiAdditiveMeasures, new string[0])) && !item9.HasAggregationsForAttribute(timeGranularity2))
			{
				results.Add((ModelComponent)(object)item9, ValidationRule.AggregationsForTimeGranularityWithSemiAdditiveMeasures, new string[0]);
			}
		}
	}

	private CubeAttribute GetTimeGranularity()
	{
		foreach (MeasureGroupDimension item in (ModelComponentCollection)Dimensions)
		{
			if (!(item is RegularMeasureGroupDimension))
			{
				continue;
			}
			Dimension dimensionOrNull = item.DimensionOrNull;
			if (dimensionOrNull == null || dimensionOrNull.Type != DimensionType.Time)
			{
				continue;
			}
			foreach (MeasureGroupAttribute item2 in (ModelComponentCollection)((RegularMeasureGroupDimension)item).Attributes)
			{
				if (item2.Type == MeasureGroupAttributeType.Granularity)
				{
					return item2.CubeAttributeOrNull;
				}
			}
		}
		return null;
	}

	private bool IsBoundToUnsignedColumn(Measure measure, DataTableCollection tables)
	{
		DataItem source = measure.Source;
		if (source == null)
		{
			return false;
		}
		if (!(source.Source is ColumnBinding columnBinding))
		{
			return false;
		}
		DataTable dataTable = tables[columnBinding.TableID];
		if (dataTable == null)
		{
			return false;
		}
		DataColumn dataColumn = dataTable.Columns[columnBinding.ColumnID];
		if (dataColumn == null)
		{
			return false;
		}
		Type dataType = dataColumn.DataType;
		if (dataType != typeof(byte) && dataType != typeof(ushort) && dataType != typeof(uint))
		{
			return dataType == typeof(ulong);
		}
		return true;
	}

	public override Hashtable GetReferences(Hashtable references, bool forMajorChildrenAlso)
	{
		return GetReferences(references, forMajorChildrenAlso, outsideCubeOnly: false);
	}

	internal Hashtable GetReferences(Hashtable references, bool forMajorChildrenAlso, bool outsideCubeOnly)
	{
		if (!outsideCubeOnly)
		{
			references = ((MajorObject)this).GetReferences(references, forMajorChildrenAlso);
		}
		else if (references == null)
		{
			references = new Hashtable();
		}
		if (forMajorChildrenAlso)
		{
			foreach (Partition item in (ModelComponentCollection)Partitions)
			{
				item.GetReferences(references, forMajorChildrenAlso: true, outsideCubeOnly: true);
			}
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

	internal override object GetErrorConfigurationValue(ErrorConfiguration errorConfiguration, object defaultValue)
	{
		Cube cube = (Cube)(object)((ModelComponent)errorConfiguration.parent).Parent;
		if (cube != null)
		{
			return (string)errorConfiguration.parent.GetConfigurationValue("MeasureGroupKeyErrorLogFiles", new string[2]
			{
				((NamedComponent)cube).ID,
				((NamedComponent)errorConfiguration.parent).ID
			}, defaultValue);
		}
		return defaultValue;
	}

	internal override void SetErrorConfigurationValue(ErrorConfiguration errorConfiguration, string value)
	{
		Cube cube = (Cube)(object)((ModelComponent)errorConfiguration.parent).Parent;
		if (cube != null)
		{
			errorConfiguration.parent.SetConfigurationValue("MeasureGroupKeyErrorLogFiles", new string[2]
			{
				((NamedComponent)cube).ID,
				((NamedComponent)errorConfiguration.parent).ID
			}, (object)value);
		}
	}
}
