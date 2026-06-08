using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("A5CB30FE-BEF3-4158-9DDC-2D218E8DEDB0")]
[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public sealed class Partition : ProcessableMajorObject, IMajorObject, ICloneable, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
	internal MeasureGroup ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroup));
			}
			return (MeasureGroup)(object)parent;
		}
	}

	internal MeasureGroup ParentOrNull => (MeasureGroup)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public MeasureGroup Parent => ParentOrNull;

	internal Cube ParentCubeOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroup));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
			}
			return (Cube)(object)parent;
		}
	}

	internal Cube ParentCubeOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			return (Cube)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Cube ParentCube => ParentCubeOrNull;

	internal Database ParentDatabaseOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroup));
			}
			parent = parent.Parent;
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
			parent = parent.Parent;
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroup));
			}
			parent = parent.Parent;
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

	Database IMajorObject.ParentDatabase => ParentDatabaseOrNull;

	Server IMajorObject.ParentServer => ParentServerOrNull;

	Type IMajorObject.BaseType => typeof(Partition);

	string IMajorObject.Path
	{
		get
		{
			IMajorObject parent = Parent;
			return ((parent == null) ? string.Empty : parent.Path) + "<PartitionID>" + ((NamedComponent)this).ID + "</PartitionID>";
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
					objectReference.PartitionID = ((NamedComponent)this).ID;
					return objectReference;
				}
			}
			return null;
		}
	}

	Database IMajorObject.ParentDatabase => (Database)(object)ParentDatabaseOrNull;

	Server IMajorObject.ParentServer => (Server)(object)ParentServerOrNull;

	Type IMajorObject.BaseType => typeof(Partition);

	string IMajorObject.Path => ((IMajorObject)this).Path;

	IObjectReference IMajorObject.ObjectReference => (IObjectReference)(object)((IMajorObject)this).ObjectReference;

	private PartitionBody Body => (PartitionBody)(object)((MajorObject)this).Body;

	private ProactiveCaching ProactiveCachingDefinedOrInherited
	{
		get
		{
			ProactiveCaching proactiveCaching = ProactiveCaching;
			if (proactiveCaching != null)
			{
				return proactiveCaching;
			}
			MeasureGroup parentOrNull = ParentOrNull;
			if (parentOrNull == null)
			{
				return null;
			}
			proactiveCaching = parentOrNull.ProactiveCaching;
			if (proactiveCaching != null)
			{
				return proactiveCaching;
			}
			return parentOrNull.ParentOrNull?.ProactiveCaching;
		}
	}

	private bool HasRolapSettings
	{
		get
		{
			if (StorageMode == StorageMode.Rolap)
			{
				return true;
			}
			ProactiveCaching proactiveCachingDefinedOrInherited = ProactiveCachingDefinedOrInherited;
			if (proactiveCachingDefinedOrInherited != null && proactiveCachingDefinedOrInherited.Enabled)
			{
				return proactiveCachingDefinedOrInherited.OnlineMode == ProactiveCachingOnlineMode.Immediate;
			}
			return false;
		}
	}

	private bool HasPollingQueryWithNoProcessingQuery
	{
		get
		{
			ProactiveCaching proactiveCachingDefinedOrInherited = ProactiveCachingDefinedOrInherited;
			if (proactiveCachingDefinedOrInherited != null && proactiveCachingDefinedOrInherited.Enabled)
			{
				return proactiveCachingDefinedOrInherited.HasPollingQueryWithNoProcessingQuery;
			}
			return false;
		}
	}

	[Editor("Microsoft.AnalysisServices.Design.PartitionSourcePropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_Partition_Source")]
	[MergableProperty(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.PartitionSourceTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public TabularBinding Source
	{
		get
		{
			return Body.source;
		}
		set
		{
			Body.source = (TabularBinding)Binding.ChangeValue(this, Body.source, value);
		}
	}

	[DefaultValue(0)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Partition_ProcessingPriority")]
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

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Partition_AggregationPrefix")]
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

	[LocalizedCategory("PropertyCategory_Storage")]
	[LocalizedDescription("PropertyDescription_Partition_StorageMode")]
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

	[LocalizedDescription("PropertyDescription_Partition_CurrentStorageMode")]
	[ReadOnly(true)]
	public StorageMode CurrentStorageMode
	{
		get
		{
			return Body.currentStorageMode;
		}
		set
		{
			Body.currentStorageMode = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Partition_ProcessingMode")]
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

	[DefaultValue(null)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Partition_ErrorConfiguration")]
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

	[Editor("Microsoft.AnalysisServices.Design.Partitions.PartitionStorageTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Configurable")]
	[LocalizedDescription("PropertyDescription_Partition_StorageLocation")]
	[ReadOnly(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.Partitions.PartitionStorageLocationTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string StorageLocation
	{
		get
		{
			MeasureGroup parentOrNull = ParentOrNull;
			if (parentOrNull != null)
			{
				Cube parentOrNull2 = parentOrNull.ParentOrNull;
				if (parentOrNull2 != null)
				{
					return (string)((MajorObject)this).GetConfigurationValue("PartitionStorageLocations", new string[3]
					{
						((NamedComponent)parentOrNull2).ID,
						((NamedComponent)parentOrNull).ID,
						((NamedComponent)this).ID
					}, (object)Body.storageLocation);
				}
			}
			return Body.storageLocation;
		}
		set
		{
			Utils.CheckValidPath(value);
			string text = Utils.Trim(value);
			MeasureGroup parentOrNull = ParentOrNull;
			if (parentOrNull != null)
			{
				Cube parentOrNull2 = parentOrNull.ParentOrNull;
				if (parentOrNull2 != null)
				{
					((MajorObject)this).SetConfigurationValue("PartitionStorageLocations", new string[3]
					{
						((NamedComponent)parentOrNull2).ID,
						((NamedComponent)parentOrNull).ID,
						((NamedComponent)this).ID
					}, (object)text);
				}
			}
			Body.storageLocation = text;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Partition_RemoteDataSourceID")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string RemoteDataSourceID
	{
		get
		{
			return Body.remoteDataSourceID;
		}
		set
		{
			Body.remoteDataSourceID = Utils.Trim(value);
		}
	}

	[Editor("Microsoft.AnalysisServices.Design.MDXUITypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Partition_Slice")]
	[ReadOnly(false)]
	[XmlElement(IsNullable = false)]
	public string Slice
	{
		get
		{
			return Body.slice;
		}
		set
		{
			Body.slice = Utils.Trim(value);
		}
	}

	[DefaultValue(null)]
	[Editor("Microsoft.AnalysisServices.Design.ProactiveCachingTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Storage")]
	[LocalizedDescription("PropertyDescription_Partition_ProactiveCaching")]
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

	[DefaultValue(PartitionType.Data)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Partition_Type")]
	[ReadOnly(true)]
	public PartitionType Type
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

	[DefaultValue(0L)]
	[LocalizedCategory("PropertyCategory_Basic")]
	[LocalizedDescription("PropertyDescription_Partition_EstimatedSize")]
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

	[DefaultValue(0L)]
	[LocalizedCategory("PropertyCategory_Basic")]
	[LocalizedDescription("PropertyDescription_Partition_EstimatedRows")]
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

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Partition_AggregationDesignID")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string AggregationDesignID
	{
		get
		{
			return Body.aggregationDesignID;
		}
		set
		{
			Body.aggregationDesignID = value;
		}
	}

	[Browsable(false)]
	[XmlArrayItem("AggregationInstance", typeof(AggregationInstance))]
	[XmlArray]
	public AggregationInstanceCollection AggregationInstances => Body.aggregationInstances;

	[Browsable(false)]
	public DataSourceViewBinding AggregationInstanceSource
	{
		get
		{
			return Body.aggregationInstanceSource;
		}
		set
		{
			Body.aggregationInstanceSource = (DataSourceViewBinding)Binding.ChangeValue(this, Body.aggregationInstanceSource, value);
		}
	}

	[DefaultValue(1050)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Partition_StringStoresCompatibilityLevel")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public int StringStoresCompatibilityLevel
	{
		get
		{
			return Body.stringStoresCompatibilityLevel;
		}
		set
		{
			Body.stringStoresCompatibilityLevel = value;
		}
	}

	[DefaultValue(1050)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Partition_CurrentStringStoresCompatibilityLevel")]
	[ReadOnly(true)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public int CurrentStringStoresCompatibilityLevel
	{
		get
		{
			return Body.currentStringStoresCompatibilityLevel;
		}
		set
		{
			Body.currentStringStoresCompatibilityLevel = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(DirectQueryUsage.InMemoryWithDirectQuery)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Partition_DirectQueryUsage")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300/300")]
	public DirectQueryUsage DirectQueryUsage
	{
		get
		{
			return Body.directQueryUsage;
		}
		set
		{
			Body.directQueryUsage = value;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public DataSource DataSource => BindingResolver.GetDataSource(ParentDatabaseOrNull, Source, followReferences: true);

	[Browsable(false)]
	[XmlIgnore]
	public DataSourceView DataSourceView => BindingResolver.GetDataSourceView(ParentDatabaseOrNull, Source, followReferences: true);

	[Browsable(false)]
	[XmlIgnore]
	internal DataTable SourceDataTable
	{
		get
		{
			DataSet dataSet = DataSourceView?.Schema;
			if (dataSet == null)
			{
				return null;
			}
			return BindingResolver.GetDataTable(dataSet.Tables, Source);
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public DataSource RemoteDataSource
	{
		get
		{
			if (RemoteDataSourceID != null)
			{
				return RemoteDataSourceOrExceptionOrNull;
			}
			return null;
		}
	}

	internal DataSource RemoteDataSourceOrExceptionOrNull
	{
		get
		{
			string remoteDataSourceID = RemoteDataSourceID;
			if (remoteDataSourceID == ".")
			{
				return null;
			}
			return ParentDatabaseOrException.DataSources[remoteDataSourceID];
		}
	}

	internal DataSource RemoteDataSourceOrNull
	{
		get
		{
			string remoteDataSourceID = RemoteDataSourceID;
			if (remoteDataSourceID == null || remoteDataSourceID == ".")
			{
				return null;
			}
			return ParentDatabaseOrNull?.DataSources.Find(remoteDataSourceID);
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public AggregationDesign AggregationDesign
	{
		get
		{
			if (AggregationDesignID != null)
			{
				return AggregationDesignOrException;
			}
			return null;
		}
	}

	internal AggregationDesign AggregationDesignOrException => ParentOrException.AggregationDesigns[AggregationDesignID];

	internal AggregationDesign AggregationDesignOrNull => ParentOrNull?.AggregationDesigns.Find(AggregationDesignID);

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		((IMajorObject)ParentOrException).WriteRef(writer);
		writer.WriteElementString("PartitionID", ((NamedComponent)this).ID);
	}

	void IMajorObject.CreateBody()
	{
		((MajorObject)this).body = (MajorObjectBody)(object)new PartitionBody(this);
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
		if (ParentDatabaseOrNull != obj.ParentDatabase)
		{
			return false;
		}
		Database parentDatabaseOrNull = ParentDatabaseOrNull;
		if (obj is DataSource)
		{
			if (BindingResolver.GetDataSource(parentDatabaseOrNull, Source, followReferences: false) == obj)
			{
				return true;
			}
			if (RemoteDataSourceOrNull == obj)
			{
				return true;
			}
		}
		else if (obj is DataSourceView)
		{
			if (BindingResolver.GetDataSourceView(parentDatabaseOrNull, Source, followReferences: false) == obj)
			{
				return true;
			}
		}
		else if (obj is AggregationDesign && AggregationDesignOrNull == obj)
		{
			return true;
		}
		return false;
	}

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		((IMajorObject)this).WriteRef(writer);
	}

	void IMajorObject.CreateBody()
	{
		((MajorObject)this).body = (MajorObjectBody)(object)new PartitionBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		return ((IMajorObject)this).DependsOn((IMajorObject)obj);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new Partition());
	}

	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new Partition();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is Partition partition))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		((ProcessableMajorObject)this).CopyTo(destination, forceBodyLoading);
		if (((MajorObject)this).IsLoaded || forceBodyLoading)
		{
			ProactiveCaching proactiveCaching = ProactiveCaching;
			TabularBinding source = Source;
			DataSourceViewBinding aggregationInstanceSource = AggregationInstanceSource;
			partition.Source = ((source == null) ? null : ((TabularBinding)source.Clone()));
			partition.ProcessingPriority = ProcessingPriority;
			partition.AggregationPrefix = AggregationPrefix;
			partition.StorageMode = StorageMode;
			partition.CurrentStorageMode = CurrentStorageMode;
			partition.ProcessingMode = ProcessingMode;
			partition.ErrorConfiguration = ((ErrorConfiguration == null) ? null : ErrorConfiguration.Clone());
			partition.StorageLocation = StorageLocation;
			partition.RemoteDataSourceID = RemoteDataSourceID;
			partition.Slice = Slice;
			partition.ProactiveCaching = proactiveCaching?.Clone();
			partition.Type = Type;
			partition.EstimatedSize = EstimatedSize;
			partition.EstimatedRows = EstimatedRows;
			partition.AggregationDesignID = AggregationDesignID;
			((ModelComponentCollection)AggregationInstances).CopyTo((ModelComponentCollection)(object)partition.AggregationInstances);
			partition.AggregationInstanceSource = ((aggregationInstanceSource == null) ? null : ((DataSourceViewBinding)aggregationInstanceSource.Clone()));
			partition.StringStoresCompatibilityLevel = StringStoresCompatibilityLevel;
			partition.CurrentStringStoresCompatibilityLevel = CurrentStringStoresCompatibilityLevel;
			partition.DirectQueryUsage = DirectQueryUsage;
		}
	}

	public Partition()
	{
	}

	public Partition(string name)
		: base(name)
	{
		((NamedComponent)this).ID = Utils.GetNewID(name, ((object)this).GetType());
	}

	public Partition(string name, string id)
		: base(name, id)
	{
	}

	public Partition CopyTo(Partition obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public Partition Clone()
	{
		return CopyTo(new Partition());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		if (!Utils.IsEnterpriseEdition(serverEdition))
		{
			if (ProactiveCaching != null && ProactiveCaching.Enabled)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.ProactiveCaching_CanNotEnable);
			}
			if (RemoteDataSourceID != null && RemoteDataSourceID != ".")
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Partition_RemotePartitionNotAllowed);
			}
		}
		if (AggregationDesignID != null && AggregationDesignOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.AggregationDesign, AggregationDesignID, "AggregationDesignID"));
		}
		return count == errors.Count;
	}

	internal override void Validate(ValidationResultCollection results, ValidationOptions flags, ServerEdition serverEdition, DismissedValidationRuleCollection dismissedRules, DismissedValidationResultCollection dismissedResults)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		((MajorObject)this).Validate(results, flags, serverEdition, dismissedRules, dismissedResults);
		if ((flags & 4) == 0)
		{
			return;
		}
		int num = -1;
		TriStateBool triStateBool = TriStateBool.Undefined;
		if ((dismissedRules == null || !dismissedRules.Contains(ValidationRule.LargePartitionWithNoAggs)) && (dismissedResults == null || !dismissedResults.Contains((ModelComponent)(object)this, ValidationRule.LargePartitionWithNoAggs, new string[0])) && EstimatedRows >= 500000 && ((ModelComponentCollection)AggregationInstances).Count == 0)
		{
			AggregationDesign aggregationDesignOrNull = AggregationDesignOrNull;
			num = ((aggregationDesignOrNull != null) ? ((ModelComponentCollection)aggregationDesignOrNull.Aggregations).Count : 0);
			if (num == 0)
			{
				results.Add((ModelComponent)(object)this, ValidationRule.LargePartitionWithNoAggs, new string[0]);
			}
		}
		if ((dismissedRules == null || !dismissedRules.Contains(ValidationRule.PartitionWithTooManyAggregations)) && (dismissedResults == null || !dismissedResults.Contains((ModelComponent)(object)this, ValidationRule.PartitionWithTooManyAggregations, new string[0])))
		{
			if (num == -1)
			{
				AggregationDesign aggregationDesignOrNull2 = AggregationDesignOrNull;
				num = ((aggregationDesignOrNull2 != null) ? ((ModelComponentCollection)aggregationDesignOrNull2.Aggregations).Count : 0);
			}
			if (num >= 500)
			{
				results.Add((ModelComponent)(object)this, ValidationRule.PartitionWithTooManyAggregations, new string[0]);
			}
		}
		if (string.IsNullOrEmpty(Slice) && Type != PartitionType.Writeback)
		{
			triStateBool = (HasRolapSettings ? TriStateBool.True : TriStateBool.False);
			if (triStateBool == TriStateBool.True)
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.Partition_RolapWithNoSlice, dismissedRules, dismissedResults, new string[0]);
			}
		}
		if (RemoteDataSourceID != null)
		{
			if (triStateBool == TriStateBool.Undefined)
			{
				triStateBool = (HasRolapSettings ? TriStateBool.True : TriStateBool.False);
			}
			if (triStateBool == TriStateBool.True)
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.PartitionIsRemoteRolap, dismissedRules, dismissedResults, new string[0]);
			}
		}
		if (HasPollingQueryWithNoProcessingQuery)
		{
			results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.PartitionWithPollingQuery, dismissedRules, dismissedResults, new string[0]);
		}
	}

	public override Hashtable GetReferences(Hashtable references, bool forMajorChildrenAlso)
	{
		return GetReferences(references, forMajorChildrenAlso, outsideCubeOnly: false);
	}

	internal Hashtable GetReferences(Hashtable references, bool forMajorChildrenAlso, bool outsideCubeOnly)
	{
		Database parentDatabaseOrNull = ParentDatabaseOrNull;
		DataSource dataSource = BindingResolver.GetDataSource(parentDatabaseOrNull, Source, followReferences: false);
		DataSource remoteDataSourceOrNull = RemoteDataSourceOrNull;
		DataSourceView dataSourceView = BindingResolver.GetDataSourceView(parentDatabaseOrNull, Source, followReferences: false);
		if (!outsideCubeOnly)
		{
			references = ((MajorObject)this).GetReferences(references, forMajorChildrenAlso);
			AggregationDesign aggregationDesignOrNull = AggregationDesignOrNull;
			if (aggregationDesignOrNull != null)
			{
				references[aggregationDesignOrNull] = null;
			}
		}
		else if (references == null)
		{
			references = new Hashtable();
		}
		if (dataSource != null)
		{
			references[dataSource] = null;
		}
		if (dataSourceView != null)
		{
			references[dataSourceView] = null;
		}
		if (remoteDataSourceOrNull != null)
		{
			references[remoteDataSourceOrNull] = null;
		}
		return references;
	}

	public void Merge(IEnumerable sources)
	{
		if (sources == null)
		{
			throw new ArgumentNullException("sources");
		}
		Server parentServerOrNull = ParentServerOrNull;
		if (parentServerOrNull == null || !((Server)parentServerOrNull).Connected)
		{
			throw new InvalidOperationException(SR.InvalidOperation_NoConnectedParentServer);
		}
		parentServerOrNull.MergePartitions(sources, this);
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
		if ((int)processType != 5 && (int)processType != 0 && (int)processType != 1 && (int)processType != 3 && (int)processType != 4)
		{
			return (int)processType == 6;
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
		MeasureGroup measureGroup = (MeasureGroup)(object)((ModelComponent)errorConfiguration.parent).Parent;
		Cube cube = measureGroup?.Parent;
		if (cube != null)
		{
			return (string)errorConfiguration.parent.GetConfigurationValue("PartitionKeyErrorLogFiles", new string[3]
			{
				((NamedComponent)cube).ID,
				((NamedComponent)measureGroup).ID,
				((NamedComponent)errorConfiguration.parent).ID
			}, defaultValue);
		}
		return defaultValue;
	}

	internal override void SetErrorConfigurationValue(ErrorConfiguration errorConfiguration, string value)
	{
		MeasureGroup measureGroup = (MeasureGroup)(object)((ModelComponent)errorConfiguration.parent).Parent;
		Cube cube = measureGroup?.Parent;
		if (cube != null)
		{
			errorConfiguration.parent.SetConfigurationValue("PartitionKeyErrorLogFiles", new string[3]
			{
				((NamedComponent)cube).ID,
				((NamedComponent)measureGroup).ID,
				((NamedComponent)errorConfiguration.parent).ID
			}, (object)value);
		}
	}
}
