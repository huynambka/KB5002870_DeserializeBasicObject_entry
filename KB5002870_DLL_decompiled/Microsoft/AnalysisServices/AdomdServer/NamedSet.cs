using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class NamedSet : IDisposable, IMetadataObject
{
	internal InternalMetadataObject m_mpInternalMetadataObject;

	internal CubeDef m_mpParentCube;

	public PropertyCollection Properties => m_mpInternalMetadataObject.GetProperties();

	public CubeDef ParentCube => m_mpParentCube;

	public string Expression => m_mpInternalMetadataObject.GetPropertyString(6);

	public string Description => m_mpInternalMetadataObject.GetPropertyString(5);

	public sealed override string UniqueName => Name;

	public sealed override string Name => m_mpInternalMetadataObject.GetPropertyString(3);

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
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

	internal unsafe NamedSet(CubeDef parentCube, MDNamedSet* in_pNamedSet, PCDiscoverRowset* in_pDiscRowset)
	{
		if (parentCube != null && in_pNamedSet != null && in_pDiscRowset != null)
		{
			(m_mpInternalMetadataObject = new InternalMetadataObject((global::IUnknown*)in_pNamedSet)).PopulateProperties(in_pDiscRowset);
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
