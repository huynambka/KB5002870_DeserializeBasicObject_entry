using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.DataWarehouse.Design.EmptyComponentDesigner, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", typeof(IDesigner))]
[Guid("85599CD4-B502-429b-85E9-51DECA0284C0")]
[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public sealed class AggregationDesign : MajorObject, IMajorObject, ICloneable, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
	private class Lock
	{
	}

	private sealed class AttributeRelationshipsCache
	{
		private Hashtable attributeToRelatedAttributes = new Hashtable();

		internal bool PathExists(DimensionAttribute from, DimensionAttribute to)
		{
			Hashtable hashtable = (Hashtable)attributeToRelatedAttributes[from];
			if (hashtable == null)
			{
				attributeToRelatedAttributes.Add(from, hashtable = GetAllRelatedAttributes(from));
			}
			return hashtable.Contains(to);
		}

		private Hashtable GetAllRelatedAttributes(DimensionAttribute a)
		{
			Hashtable hashtable = new Hashtable(((ModelComponentCollection)a.AttributeRelationships).Count);
			TraverseAttributes(a, hashtable);
			return hashtable;
		}

		private void TraverseAttributes(DimensionAttribute start, Hashtable visitedAttributes)
		{
			foreach (AttributeRelationship item in (ModelComponentCollection)start.AttributeRelationships)
			{
				DimensionAttribute attributeOrNull = item.AttributeOrNull;
				if (attributeOrNull != null && !visitedAttributes.Contains(attributeOrNull))
				{
					visitedAttributes.Add(attributeOrNull, null);
					TraverseAttributes(attributeOrNull, visitedAttributes);
				}
			}
		}

		internal void Clear()
		{
			attributeToRelatedAttributes.Clear();
		}
	}

	private AnalysisServicesClient analysisServicesClient = new AnalysisServicesClient();

	private Lock lockForIDF = new Lock();

	private Lock lockForState = new Lock();

	private string sessionID;

	private ConnectionInfo connectionInfo;

	private AggregationDesignState state;

	private bool designAggregationsWasCalled;

	Type IMajorObject.BaseType => typeof(AggregationDesign);

	string IMajorObject.Path
	{
		get
		{
			IMajorObject parent = Parent;
			return ((parent == null) ? string.Empty : parent.Path) + "<AggregationDesignID>" + ((NamedComponent)this).ID + "</AggregationDesignID>";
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
					objectReference.AggregationDesignID = ((NamedComponent)this).ID;
					return objectReference;
				}
			}
			return null;
		}
	}

	Database IMajorObject.ParentDatabase => (Database)(object)ParentDatabaseOrNull;

	Server IMajorObject.ParentServer => (Server)(object)ParentServerOrNull;

	Type IMajorObject.BaseType => typeof(AggregationDesign);

	string IMajorObject.Path => ((IMajorObject)this).Path;

	IObjectReference IMajorObject.ObjectReference => (IObjectReference)(object)((IMajorObject)this).ObjectReference;

	private AggregationDesignBody Body => (AggregationDesignBody)(object)((MajorObject)this).Body;

	[DefaultValue(0L)]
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

	[Browsable(false)]
	[XmlArrayItem("Dimension")]
	[XmlArray]
	public AggregationDesignDimensionCollection Dimensions => Body.dimensions;

	[Browsable(false)]
	[XmlArray]
	public AggregationCollection Aggregations => Body.aggregations;

	[DefaultValue(0)]
	[ReadOnly(true)]
	public int EstimatedPerformanceGain
	{
		get
		{
			return Body.estimatedPerformanceGain;
		}
		set
		{
			Body.estimatedPerformanceGain = value;
		}
	}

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

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		((IMajorObject)ParentOrException).WriteRef(writer);
		writer.WriteElementString("AggregationDesignID", ((NamedComponent)this).ID);
	}

	void IMajorObject.CreateBody()
	{
		base.body = (MajorObjectBody)(object)new AggregationDesignBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (Parent == obj || ParentCube == obj || ParentDatabase == obj || ParentServer == obj)
		{
			return true;
		}
		if (ParentDatabase != obj.ParentDatabase)
		{
			return false;
		}
		if (obj is Dimension)
		{
			AggregationDesignDimensionCollection dimensions = Dimensions;
			int i = 0;
			for (int count = ((ModelComponentCollection)dimensions).Count; i < count; i++)
			{
				if (dimensions[i].DimensionOrNull == obj)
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
		base.body = (MajorObjectBody)(object)new AggregationDesignBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		return ((IMajorObject)this).DependsOn((IMajorObject)obj);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new AggregationDesign());
	}

	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new AggregationDesign();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is AggregationDesign aggregationDesign))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		((MajorObject)this).CopyTo(destination, forceBodyLoading);
		if (((MajorObject)this).IsLoaded || forceBodyLoading)
		{
			aggregationDesign.EstimatedRows = EstimatedRows;
			((ModelComponentCollection)Dimensions).CopyTo((ModelComponentCollection)(object)aggregationDesign.Dimensions);
			((ModelComponentCollection)Aggregations).CopyTo((ModelComponentCollection)(object)aggregationDesign.Aggregations);
			aggregationDesign.EstimatedPerformanceGain = EstimatedPerformanceGain;
		}
	}

	protected internal override void BeforeRemove(bool cleanUp)
	{
		((ModelComponent)this).BeforeRemove(cleanUp);
		if (!cleanUp)
		{
			return;
		}
		MeasureGroup parentOrNull = ParentOrNull;
		if (parentOrNull == null)
		{
			return;
		}
		string iD = ((NamedComponent)this).ID;
		foreach (Partition item in (ModelComponentCollection)parentOrNull.Partitions)
		{
			if (Utils.AreTrimmedIDsEqual(iD, item.AggregationDesignID))
			{
				item.AggregationDesignID = null;
			}
		}
	}

	public AggregationDesign()
	{
	}

	public AggregationDesign(string name)
		: base(name)
	{
		((NamedComponent)this).ID = Utils.GetNewID(name, ((object)this).GetType());
	}

	public AggregationDesign(string name, string id)
		: base(name, id)
	{
	}

	public AggregationDesign Clone()
	{
		return CopyTo(new AggregationDesign());
	}

	public AggregationDesign CopyTo(AggregationDesign obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		foreach (AggregationDesignDimension item in (ModelComponentCollection)Dimensions)
		{
			((ModelComponent)item).Validate(errors, includeDetailedErrors, serverEdition);
		}
		foreach (Aggregation item2 in (ModelComponentCollection)Aggregations)
		{
			((ModelComponent)item2).Validate(errors, includeDetailedErrors, serverEdition);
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
		AttributeRelationshipsCache attributeRelationshipsCache = new AttributeRelationshipsCache();
		if (dismissedRules == null || !dismissedRules.Contains(ValidationRule.AggregationHasRelatedAttributes))
		{
			ArrayList arrayList = new ArrayList();
			foreach (Aggregation item in (ModelComponentCollection)Aggregations)
			{
				foreach (AggregationDimension item2 in (ModelComponentCollection)item.Dimensions)
				{
					AggregationAttributeCollection attributes = item2.Attributes;
					if (((ModelComponentCollection)attributes).Count < 2)
					{
						continue;
					}
					arrayList.Clear();
					int i = 0;
					for (int count = ((ModelComponentCollection)attributes).Count; i < count; i++)
					{
						DimensionAttribute attributeOrNull = attributes[i].AttributeOrNull;
						if (attributeOrNull != null)
						{
							arrayList.Add(attributeOrNull);
						}
					}
					int j = 1;
					for (int count2 = arrayList.Count; j < count2; j++)
					{
						DimensionAttribute attributeOrNull = (DimensionAttribute)arrayList[j];
						for (int k = 0; k < j; k++)
						{
							DimensionAttribute dimensionAttribute = (DimensionAttribute)arrayList[k];
							if (attributeRelationshipsCache.PathExists(attributeOrNull, dimensionAttribute))
							{
								results.AddIfAllowed((ModelComponent)(object)item, ValidationRule.AggregationHasRelatedAttributes, (DismissedValidationRuleCollection)null, dismissedResults, new string[2]
								{
									((NamedComponent)attributeOrNull).Name,
									((NamedComponent)dimensionAttribute).Name
								});
							}
							else if (attributeRelationshipsCache.PathExists(dimensionAttribute, attributeOrNull))
							{
								results.AddIfAllowed((ModelComponent)(object)item, ValidationRule.AggregationHasRelatedAttributes, (DismissedValidationRuleCollection)null, dismissedResults, new string[2]
								{
									((NamedComponent)dimensionAttribute).Name,
									((NamedComponent)attributeOrNull).Name
								});
							}
						}
					}
				}
			}
			arrayList.Clear();
			arrayList = null;
		}
		if (dismissedRules == null || !dismissedRules.Contains(ValidationRule.AggregationBelowGranularity))
		{
			foreach (Aggregation item3 in (ModelComponentCollection)Aggregations)
			{
				foreach (AggregationDimension item4 in (ModelComponentCollection)item3.Dimensions)
				{
					if (!(item4.MeasureGroupDimensionOrNull is RegularMeasureGroupDimension regularMeasureGroupDimension))
					{
						continue;
					}
					DimensionAttribute granularityAttribute = regularMeasureGroupDimension.GetGranularityAttribute();
					if (granularityAttribute == null || granularityAttribute.Usage == AttributeUsage.Key)
					{
						continue;
					}
					foreach (AggregationAttribute item5 in (ModelComponentCollection)item4.Attributes)
					{
						DimensionAttribute attributeOrNull2 = item5.AttributeOrNull;
						if (attributeOrNull2 != null && attributeOrNull2 != granularityAttribute && attributeRelationshipsCache.PathExists(attributeOrNull2, granularityAttribute))
						{
							results.AddIfAllowed((ModelComponent)(object)item4, ValidationRule.AggregationBelowGranularity, (DismissedValidationRuleCollection)null, dismissedResults, new string[2]
							{
								((NamedComponent)attributeOrNull2).Name,
								((NamedComponent)granularityAttribute).Name
							});
							break;
						}
					}
				}
			}
		}
		if (EstimatedRows <= 0)
		{
			results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.AggregationDesignWithNoEstimatedRows, dismissedRules, dismissedResults, new string[0]);
		}
		attributeRelationshipsCache.Clear();
		attributeRelationshipsCache = null;
	}

	public void InitializeDesign()
	{
		Server parentServer = ParentServer;
		if (parentServer == null || !((Server)parentServer).Connected)
		{
			throw new InvalidOperationException(SR.AggregationDesign_InitializeDesign_NoConnectedParentServer);
		}
		InitializeDesign(((Server)parentServer).ConnectionString, deployFullDatabaseOnInitialize: false);
	}

	public void InitializeDesign(string connectionString)
	{
		InitializeDesign(connectionString, deployFullDatabaseOnInitialize: true);
	}

	private void InitializeDesign(string connectionString, bool deployFullDatabaseOnInitialize)
	{
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected O, but got Unknown
		if (connectionString == null)
		{
			throw new ArgumentNullException("connectionString");
		}
		lock (lockForIDF)
		{
			Database parentDatabase = ParentDatabase;
			if (parentDatabase == null)
			{
				throw new InvalidOperationException(SR.AggregationDesign_InitializeDesign_NoParentDatabase);
			}
			lock (lockForState)
			{
				if (state == AggregationDesignState.Initialized)
				{
					throw new InvalidOperationException(SR.AggregationDesign_WasInitialized);
				}
				if (((XmlaClient)analysisServicesClient).IsConnected)
				{
					((XmlaClient)analysisServicesClient).Disconnect(false);
				}
				state = AggregationDesignState.Available;
				((XmlaClient)analysisServicesClient).Connect(connectionString);
				sessionID = ((XmlaClient)analysisServicesClient).SessionID;
				connectionInfo = ((XmlaClient)analysisServicesClient).ConnectionInfo;
				state = AggregationDesignState.Initializing;
			}
			try
			{
				((AnalysisServicesClient)analysisServicesClient).BeginTransaction();
			}
			catch
			{
				CleanUpForIDF(wasDesignFinalized: false, rollbackTransaction: false);
				throw;
			}
			try
			{
				lock (lockForState)
				{
					if (state == AggregationDesignState.Cancelled)
					{
						throw new OperationCanceledException(SR.AggregationDesign_WasCancelled);
					}
				}
				if (deployFullDatabaseOnInitialize)
				{
					ArrayList arrayList = new ArrayList(((ModelComponentCollection)parentDatabase.DataSources).Count + 1);
					try
					{
						ImpersonationInfo dataSourceImpersonationInfo = parentDatabase.DataSourceImpersonationInfo;
						if (RequiresSettingTempPassword(dataSourceImpersonationInfo))
						{
							dataSourceImpersonationInfo.Password = "A";
							arrayList.Add(dataSourceImpersonationInfo);
						}
						foreach (DataSource item in (ModelComponentCollection)parentDatabase.DataSources)
						{
							dataSourceImpersonationInfo = item.ImpersonationInfo;
							if (RequiresSettingTempPassword(dataSourceImpersonationInfo))
							{
								dataSourceImpersonationInfo.Password = "A";
								arrayList.Add(dataSourceImpersonationInfo);
							}
						}
						analysisServicesClient.Alter(parentDatabase, (ObjectExpansion)0, null, allowCreate: true, null, SerializationUtil.Utility.GetSerializer((ObjectExpansion)0));
					}
					finally
					{
						foreach (ImpersonationInfo item2 in arrayList)
						{
							ImpersonationInfo val = item2;
							val.Password = null;
						}
					}
				}
				else
				{
					analysisServicesClient.Alter(this, (ObjectExpansion)0, null, allowCreate: true, null, SerializationUtil.Utility.GetSerializer((ObjectExpansion)0));
				}
				lock (lockForState)
				{
					if (state == AggregationDesignState.Cancelled)
					{
						throw new OperationCanceledException(SR.AggregationDesign_WasCancelled);
					}
					state = AggregationDesignState.Initialized;
				}
				designAggregationsWasCalled = false;
			}
			catch
			{
				CleanUpForIDF(wasDesignFinalized: false, rollbackTransaction: true);
				throw;
			}
		}
	}

	public void DesignAggregations(out double optimization, out double storage, out long aggregationCount, out bool hasFinished)
	{
		DesignAggregations(out optimization, out storage, out aggregationCount, out hasFinished, null);
	}

	public void DesignAggregations(out double optimization, out double storage, out long aggregationCount, out bool hasFinished, StringCollection queries)
	{
		DesignAggregationsResult designAggregationsResult = DesignAggregations(TimeSpan.Zero, 1, 0.0, 0L, queries);
		if (designAggregationsResult != null)
		{
			optimization = designAggregationsResult.Optimization;
			storage = designAggregationsResult.Storage;
			aggregationCount = designAggregationsResult.AggregationCount;
			hasFinished = designAggregationsResult.LastStep;
		}
		else
		{
			optimization = 0.0;
			storage = 0.0;
			aggregationCount = 0L;
			hasFinished = false;
		}
	}

	public DesignAggregationsResult DesignAggregations(TimeSpan time, int steps, double optimization, long storage, StringCollection queries)
	{
		lock (lockForIDF)
		{
			lock (lockForState)
			{
				switch (state)
				{
				case AggregationDesignState.Available:
					throw new InvalidOperationException(SR.AggregationDesign_NotInitialized);
				case AggregationDesignState.Finalized:
					throw new InvalidOperationException(SR.AggregationDesign_WasFinalized);
				case AggregationDesignState.Cancelled:
					throw new OperationCanceledException(SR.AggregationDesign_WasCancelled);
				default:
					throw new InvalidOperationException(SR.AggregationDesign_InvalidInternalState);
				case AggregationDesignState.Initialized:
					break;
				}
			}
			try
			{
				if (designAggregationsWasCalled && queries != null && queries.Count > 0)
				{
					throw new InvalidOperationException(SR.AggregationDesign_DesignAggregations_QueriesCanOnlyBeUsedOnFirstCall);
				}
				DesignAggregationsResult result = analysisServicesClient.DesignAggregations(this, time, steps, optimization, storage, materialize: false, queries);
				designAggregationsWasCalled = true;
				return result;
			}
			catch
			{
				CleanUpForIDF(wasDesignFinalized: false, rollbackTransaction: true);
				throw;
			}
		}
	}

	public void FinalizeDesign()
	{
		lock (lockForIDF)
		{
			lock (lockForState)
			{
				switch (state)
				{
				case AggregationDesignState.Available:
					throw new InvalidOperationException(SR.AggregationDesign_NotInitialized);
				case AggregationDesignState.Finalized:
					throw new InvalidOperationException(SR.AggregationDesign_WasFinalized);
				case AggregationDesignState.Cancelled:
					throw new OperationCanceledException(SR.AggregationDesign_WasCancelled);
				default:
					throw new InvalidOperationException(SR.AggregationDesign_InvalidInternalState);
				case AggregationDesignState.Initialized:
					state = AggregationDesignState.Finalizing;
					break;
				}
			}
			bool wasDesignFinalized = false;
			try
			{
				analysisServicesClient.DesignAggregations(this, TimeSpan.Zero, 1, 0.0, 0L, materialize: true, null);
				((AggregationDesign)(object)analysisServicesClient.Discover(this, (ObjectExpansion)0, SerializationUtil.Utility.GetSerializer(writeMajorChildren: true, writeReadOnlyProperties: true))).CopyTo(this);
				wasDesignFinalized = true;
			}
			finally
			{
				CleanUpForIDF(wasDesignFinalized, rollbackTransaction: true);
			}
		}
	}

	public void CancelDesign()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		lock (lockForState)
		{
			if (sessionID != null && connectionInfo != null && state != AggregationDesignState.Available && state != AggregationDesignState.Finalized)
			{
				state = AggregationDesignState.Cancelled;
				XmlaClient val = new XmlaClient();
				val.Connect(connectionInfo, false);
				try
				{
					val.CancelSession(sessionID);
				}
				finally
				{
					val.Disconnect(false);
				}
				sessionID = null;
				connectionInfo = null;
			}
		}
	}

	private void CleanUpForIDF(bool wasDesignFinalized, bool rollbackTransaction)
	{
		lock (lockForState)
		{
			sessionID = null;
			connectionInfo = null;
			if (state == AggregationDesignState.Cancelled)
			{
				if (wasDesignFinalized)
				{
					state = AggregationDesignState.Finalized;
				}
				((XmlaClient)analysisServicesClient).Disconnect(false);
				return;
			}
			state = (wasDesignFinalized ? AggregationDesignState.Finalized : AggregationDesignState.Available);
			try
			{
				if (rollbackTransaction)
				{
					((AnalysisServicesClient)analysisServicesClient).RollbackTransaction();
				}
			}
			catch (OperationException)
			{
			}
			finally
			{
				((XmlaClient)analysisServicesClient).Disconnect();
			}
		}
	}

	private static bool RequiresSettingTempPassword(ImpersonationInfo impersonationInfo)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (impersonationInfo != null && (int)impersonationInfo.ImpersonationMode == 4 && (int)impersonationInfo.ImpersonationInfoSecurity == 0)
		{
			return string.IsNullOrEmpty(impersonationInfo.Password);
		}
		return false;
	}

	internal bool AllAggregationsHaveAttribute(CubeAttribute attribute)
	{
		string attributeID = attribute.AttributeID;
		string iD = ((NamedComponent)attribute.ParentOrException).ID;
		foreach (Aggregation item in (ModelComponentCollection)Aggregations)
		{
			AggregationDimension aggregationDimension = item.Dimensions.Find(iD);
			if (aggregationDimension == null || !aggregationDimension.Attributes.Contains(attributeID))
			{
				return false;
			}
		}
		return true;
	}

	internal bool HasAggregationsForAttribute(CubeAttribute attribute)
	{
		string attributeID = attribute.AttributeID;
		string iD = ((NamedComponent)attribute.ParentOrException).ID;
		foreach (Aggregation item in (ModelComponentCollection)Aggregations)
		{
			AggregationDimension aggregationDimension = item.Dimensions.Find(iD);
			if (aggregationDimension != null && aggregationDimension.Attributes.Contains(attributeID))
			{
				return true;
			}
		}
		return false;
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
}
