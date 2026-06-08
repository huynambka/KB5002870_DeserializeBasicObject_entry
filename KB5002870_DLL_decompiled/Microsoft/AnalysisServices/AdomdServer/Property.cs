using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

[DefaultMember("Value")]
[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords")]
public sealed class Property : IDisposable, IMetadataObject
{
	internal string name;

	internal object value;

	public Type Type
	{
		get
		{
			object obj = value;
			if (null == obj)
			{
				return null;
			}
			return obj.GetType();
		}
	}

	public object Value => value;

	public sealed override string UniqueName => Name;

	public sealed override string Name => name;

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		GC.SuppressFinalize(this);
	}

	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	internal Property()
	{
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
