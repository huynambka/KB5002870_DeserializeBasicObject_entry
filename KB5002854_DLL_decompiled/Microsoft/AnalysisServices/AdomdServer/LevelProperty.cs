using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class LevelProperty : IDisposable, IMetadataObject
{
	internal InternalMetadataObject m_mpInternalMetadataObject;

	internal Level m_mpParentLevel;

	public Level ParentLevel => m_mpParentLevel;

	public string Caption => m_mpInternalMetadataObject.GetPropertyString(9);

	public string Description => m_mpInternalMetadataObject.GetPropertyString(15);

	public unsafe sealed override string UniqueName => m_mpParentLevel.UniqueName + new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13JOFGPIOO_0040_003F_0024AA_003F4_003F_0024AA_003F_0024AA_0040)) + PXMGDOMUtils.Enquote(Name, new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13MCLHKIEA_0040_003F_0024AA_003F_0024FL_003F_0024AA_003F_0024AA_0040)), new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13OHNMPHJM_0040_003F_0024AA_003F_0024FN_003F_0024AA_003F_0024AA_0040)));

	public sealed override string Name => m_mpInternalMetadataObject.GetPropertyString(8);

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
			m_mpParentLevel = null;
			GC.SuppressFinalize(this);
		}
	}

	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	internal unsafe LevelProperty(Level in_mpParentLevel, PCDiscoverRowset* in_pDiscRowset)
	{
		if (in_pDiscRowset != null && in_mpParentLevel != null)
		{
			m_mpParentLevel = in_mpParentLevel;
			(m_mpInternalMetadataObject = new InternalMetadataObject()).PopulateProperties(in_pDiscRowset);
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
