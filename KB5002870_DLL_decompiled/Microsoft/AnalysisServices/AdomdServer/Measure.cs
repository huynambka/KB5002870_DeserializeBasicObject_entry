using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class Measure : IDisposable, IMetadataObject
{
	private InternalMetadataObject m_mpInternalMetadataObject;

	private CubeDef m_mpParentCube;

	public PropertyCollection Properties => m_mpInternalMetadataObject.GetProperties();

	public CubeDef ParentCube => m_mpParentCube;

	public string Expression => m_mpInternalMetadataObject.GetPropertyString(13);

	public string Units => m_mpInternalMetadataObject.GetPropertyString(11);

	public int NumericScale => m_mpInternalMetadataObject.GetPropertyInt(10);

	public int NumericPrecision => m_mpInternalMetadataObject.GetPropertyInt(9);

	public string DisplayFolder => m_mpInternalMetadataObject.GetPropertyString(19);

	public string Caption => m_mpInternalMetadataObject.GetPropertyString(5);

	public string Description => m_mpInternalMetadataObject.GetPropertyString(12);

	public sealed override string UniqueName => m_mpInternalMetadataObject.GetPropertyString(4);

	public sealed override string Name => m_mpInternalMetadataObject.GetPropertyString(3);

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

	internal unsafe Measure(CubeDef parentCube, PCDiscoverRowset* in_pDiscRowset)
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
