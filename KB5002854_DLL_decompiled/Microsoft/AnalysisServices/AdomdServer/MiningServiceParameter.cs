using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MiningServiceParameter : IDisposable, IMetadataObject
{
	internal string name;

	internal string description;

	internal string parameterType;

	internal string defaultValue;

	internal string valueEnumeration;

	internal string serviceName;

	internal bool fIsRequired;

	internal PropertyCollection properties;

	internal InternalObject m_parent;

	public PropertyCollection Properties => properties;

	public bool IsRequired
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return fIsRequired;
		}
	}

	public string ServiceName
	{
		get
		{
			string text = serviceName;
			return (text == null) ? null : string.Copy(text);
		}
	}

	public string ParameterType => string.Copy(parameterType);

	public string ValueEnumeration => string.Copy(valueEnumeration);

	public string DefaultValue => string.Copy(defaultValue);

	public string Description => string.Copy(description);

	public sealed override string UniqueName => Name;

	public sealed override string Name => string.Copy(name);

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

	internal MiningServiceParameter()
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
