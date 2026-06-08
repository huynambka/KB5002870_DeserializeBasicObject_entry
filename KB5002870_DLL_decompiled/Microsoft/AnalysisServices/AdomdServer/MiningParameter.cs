using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

[DefaultMember("Value")]
public sealed class MiningParameter : IDisposable, IMetadataObject
{
	internal string name;

	internal string value;

	internal PropertyCollection properties;

	internal InternalObject m_parent;

	public PropertyCollection Properties => properties;

	public string Value => value;

	public sealed override string UniqueName => Name;

	public sealed override string Name => name;

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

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
			PropertyCollection propertyCollection = properties;
			if (null != propertyCollection)
			{
				propertyCollection.Dispose(fDestruction: false);
				properties = null;
			}
			GC.SuppressFinalize(this);
		}
	}

	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	internal MiningParameter()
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
