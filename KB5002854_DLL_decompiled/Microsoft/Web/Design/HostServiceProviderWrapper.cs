using System;
using System.ComponentModel.Design;
using System.Web.UI.Design;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

internal class HostServiceProviderWrapper : IServiceProvider, IDisposable
{
	private IWebDocument _webDocument;

	private IServiceProvider _hostServiceProvider;

	private IWebApplication _webApplication;

	private ITypeResolutionService _typeResolutionService;

	internal HostServiceProviderWrapper(IOleServiceProvider hostServiceProvider, IWebDocument webDocument)
	{
		if (hostServiceProvider != null)
		{
			_hostServiceProvider = new ServiceProvider(hostServiceProvider);
		}
		_webDocument = webDocument;
	}

	void IDisposable.Dispose()
	{
		if (_webApplication != null)
		{
			((IDisposable)_webApplication).Dispose();
			_webApplication = null;
		}
		_typeResolutionService = null;
		_hostServiceProvider = null;
	}

	object IServiceProvider.GetService(Type serviceType)
	{
		if (_hostServiceProvider == null)
		{
			return null;
		}
		object obj = _hostServiceProvider.GetService(serviceType);
		if (obj == null)
		{
			if (serviceType == typeof(IWebApplication))
			{
				if (_webApplication == null && _hostServiceProvider.GetService(typeof(IFPACWebApplication)) is IFPACWebApplication fpacWebApplication)
				{
					_webApplication = new WebApplication(fpacWebApplication);
				}
				obj = _webApplication;
			}
			else if (serviceType == typeof(ITypeResolutionService))
			{
				if (_typeResolutionService == null && _hostServiceProvider.GetService(typeof(IFPACWebApplication)) is IFPACWebApplication iFPACWebApplication)
				{
					try
					{
						IFPACWebProjectItem projectItemFromUrl = iFPACWebApplication.GetProjectItemFromUrl(_webDocument.GetAppRelativeUrl());
						if (projectItemFromUrl != null)
						{
							_typeResolutionService = projectItemFromUrl.GetTypeResolutionService() as ITypeResolutionService;
						}
						else
						{
							_typeResolutionService = new TypeResolutionService();
						}
					}
					finally
					{
						iFPACWebApplication.Dispose();
					}
				}
				obj = _typeResolutionService;
			}
		}
		return obj;
	}
}
