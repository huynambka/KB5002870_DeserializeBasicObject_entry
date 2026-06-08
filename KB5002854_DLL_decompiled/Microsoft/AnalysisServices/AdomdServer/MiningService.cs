using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MiningService : IDisposable, IMetadataObject
{
	internal string name;

	internal string description;

	internal string viewerType;

	internal string displayName;

	internal Guid guid;

	internal int predictionLimit;

	internal MiningColumnDistribution[] rgDistributionFlags;

	internal string[] rgInputContentTypes;

	internal string[] rgOutputContentTypes;

	internal string[] rgModelingFlags;

	internal MiningServiceTrainingComplexity trainingComplexity;

	internal MiningServicePredictionComplexity predictionComplexity;

	internal MiningServiceExpectedQuality expectedQuality;

	internal MiningServiceScaling scaling;

	internal MiningServiceControl control;

	internal bool fAllowIncrementalInsert;

	internal bool fAllowDuplicateKey;

	internal bool fSupportsDMDimensions;

	internal bool fSupportsDrillThrough;

	internal bool fAllowPMMLInitialization;

	internal PropertyCollection properties;

	internal InternalObject m_parent;

	[SuppressMessage("Microsoft.Naming", "CA1705:LongAcronymsShouldBePascalCased")]
	public bool AllowsPMMLInitialization
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return fAllowPMMLInitialization;
		}
	}

	public bool SupportsDrillThrough
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return fSupportsDrillThrough;
		}
	}

	public bool SupportsDMDimensions
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return fSupportsDMDimensions;
		}
	}

	public bool AllowsDuplicateKey
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return fAllowDuplicateKey;
		}
	}

	public bool AllowsIncrementalInsert
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return fAllowIncrementalInsert;
		}
	}

	public MiningServiceControl Control => control;

	public MiningServiceScaling Scaling => scaling;

	public MiningServiceExpectedQuality ExpectedQuality => expectedQuality;

	public MiningServicePredictionComplexity PredictionComplexity => predictionComplexity;

	public MiningServiceTrainingComplexity TrainingComplexity => trainingComplexity;

	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
	public string[] SupportedModelingFlags => rgModelingFlags;

	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
	public string[] SupportedPredictionContentTypes => rgOutputContentTypes;

	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
	public string[] SupportedInputContentTypes => rgInputContentTypes;

	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
	public MiningColumnDistribution[] SupportedDistributionFlags => rgDistributionFlags;

	public int PredictionLimit => predictionLimit;

	public Guid Guid => guid;

	public string DisplayName => string.Copy(displayName);

	public PropertyCollection Properties => properties;

	public MiningServiceParameterCollection AvailableParameters => new MiningServiceParameterCollection(Name);

	public string ViewerType => string.Copy(viewerType);

	public string Description => string.Copy(description);

	public sealed override string UniqueName => Name;

	public sealed override string Name => string.Copy(name);

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			InternalObject parent = m_parent;
			if (null != parent)
			{
				parent.Dispose(fDestruction: false);
				m_parent = null;
			}
			GC.SuppressFinalize(this);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	internal MiningService()
	{
		m_parent = new InternalObject();
		properties = new PropertyCollection();
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
