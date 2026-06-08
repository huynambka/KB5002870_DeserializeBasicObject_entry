using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly")]
public sealed class Kpi : IDisposable, IMetadataObject
{
	private InternalMetadataObject m_mpInternalMetadataObject;

	private CubeDef m_mpParentCube;

	public PropertyCollection Properties => m_mpInternalMetadataObject.GetProperties();

	public string StatusGraphic => m_mpInternalMetadataObject.GetPropertyString(12);

	public string TrendGraphic => m_mpInternalMetadataObject.GetPropertyString(13);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly")]
	public Kpi ParentKpi
	{
		get
		{
			string propertyString = m_mpInternalMetadataObject.GetPropertyString(16);
			if (null == propertyString)
			{
				return null;
			}
			return m_mpParentCube.Kpis.m_mpInternalCollection.GetItem(propertyString) as Kpi;
		}
	}

	public CubeDef ParentCube => m_mpParentCube;

	public string DisplayFolder => m_mpInternalMetadataObject.GetPropertyString(7);

	public string Description => m_mpInternalMetadataObject.GetPropertyString(6);

	public string Caption => m_mpInternalMetadataObject.GetPropertyString(5);

	public sealed override string UniqueName => Name;

	public sealed override string Name => m_mpInternalMetadataObject.GetPropertyString(4);

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	private void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			InternalMetadataObject mpInternalMetadataObject = m_mpInternalMetadataObject;
			if (null != mpInternalMetadataObject)
			{
				mpInternalMetadataObject.Dispose(fDestruction: false);
				m_mpInternalMetadataObject = null;
			}
			m_mpParentCube = null;
			GC.SuppressFinalize(this);
		}
	}

	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	internal unsafe Kpi(CubeDef parentCube, PCDiscoverRowset* in_pDiscRowset)
	{
		if (parentCube != null && in_pDiscRowset != null)
		{
			(m_mpInternalMetadataObject = new InternalMetadataObject()).PopulateProperties(in_pDiscRowset);
			m_mpParentCube = parentCube;
			return;
		}
		throw new ArgumentException();
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
