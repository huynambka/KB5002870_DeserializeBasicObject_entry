using System;
using System.Runtime.InteropServices;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

public sealed class ServiceProvider : IServiceProvider, IDisposable
{
	private IOleServiceProvider _serviceProvider;

	public ServiceProvider(IOleServiceProvider serviceProvider)
	{
		_serviceProvider = serviceProvider;
	}

	void IDisposable.Dispose()
	{
		_serviceProvider = null;
	}

	object IServiceProvider.GetService(Type serviceType)
	{
		if (_serviceProvider == null)
		{
			return null;
		}
		if (serviceType == null)
		{
			throw new ArgumentNullException("serviceType");
		}
		Guid serviceId = serviceType.GUID;
		if (serviceId.Equals(Guid.Empty))
		{
			return null;
		}
		object result = null;
		Guid interfaceId = NativeMethods.IID_IUnknown;
		IntPtr unknown;
		int hr = _serviceProvider.QueryService(ref serviceId, ref interfaceId, out unknown);
		if (NativeMethods.Succeeded(hr) && unknown != IntPtr.Zero)
		{
			try
			{
				result = Marshal.GetObjectForIUnknown(unknown);
			}
			finally
			{
				Marshal.Release(unknown);
			}
		}
		else
		{
			result = null;
		}
		return result;
	}
}
