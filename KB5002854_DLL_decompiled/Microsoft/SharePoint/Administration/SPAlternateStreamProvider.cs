using System;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAlternateStreamProvider : SPAutoSerializingObject
{
	[Persisted]
	private string m_assemblyName;

	[Persisted]
	private string m_typeName;

	[Persisted]
	private byte m_version;

	[Persisted]
	private bool m_canFallBack;

	[Persisted]
	private bool m_SupportsMultipleStreams;

	public bool CanFallBack => m_canFallBack;

	public byte Version => m_version;

	public string AssemblyName => m_assemblyName;

	public string TypeName => m_typeName;

	public bool SupportsMultipleStreams => m_SupportsMultipleStreams;

	public SPAlternateStreamProvider()
	{
	}

	public SPAlternateStreamProvider(string assembly, string type, byte version, bool canFallBack)
		: this(assembly, type, version, canFallBack, supportsMultipleStreams: false)
	{
	}

	public SPAlternateStreamProvider(string assembly, string type, byte version, bool canFallBack, bool supportsMultipleStreams)
	{
		m_canFallBack = canFallBack;
		m_assemblyName = assembly;
		m_typeName = type;
		m_version = version;
		m_SupportsMultipleStreams = supportsMultipleStreams;
	}

	internal ISPFileAlternateStreamProvider CreateInstance()
	{
		ISPFileAlternateStreamProvider result = null;
		try
		{
			Assembly assm = null;
			SecurityContext.RunAsProcess(delegate
			{
				assm = Assembly.Load(m_assemblyName);
			});
			Type type = assm.GetType(m_typeName, throwOnError: true, ignoreCase: true);
			result = Activator.CreateInstance(type) as ISPFileAlternateStreamProvider;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4806413u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Could not instantiate alternate stream provider[{0}.{1}] {2}", m_assemblyName, m_typeName, ex);
		}
		return result;
	}
}
