using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Visio.Server.Model;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal abstract class ObjectMarshalData : IDisposable
{
	protected abstract void DisposeObject();

	public void Dispose()
	{
		DisposeObject();
		GC.SuppressFinalize(this);
	}
}
