using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SharePointHandler : IHttpHandler
{
	private IHttpHandler _pageHandler;

	[Obsolete("This method has been deprecated.")]
	public bool IsReusable
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	[Obsolete("This method has been deprecated.")]
	internal SharePointHandler(IHttpHandler pageHandler)
	{
		_pageHandler = pageHandler;
	}

	[Obsolete("This method has been deprecated.")]
	public SharePointHandler()
	{
	}

	[Obsolete("This method has been deprecated.")]
	private IHttpHandler GetPageHandler(HttpContext context)
	{
		if (_pageHandler == null && context != null && context.Request != null)
		{
			PageHandlerFactoryWrapper pageHandlerFactoryWrapper = new PageHandlerFactoryWrapper();
			HttpRequest request = context.Request;
			string path = request.Path;
			string httpMethod = request.HttpMethod;
			string physicalPath = request.PhysicalPath;
			_pageHandler = pageHandlerFactoryWrapper.GetHandler(context, httpMethod, path, physicalPath);
		}
		return _pageHandler;
	}

	[Obsolete("This method has been deprecated.")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void ProcessRequest(HttpContext context)
	{
		SPProcessRequest(context);
	}

	[Obsolete("This method has been deprecated.")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public void SPProcessRequest(HttpContext context)
	{
		GetPageHandler(context)?.ProcessRequest(context);
	}

	public static IEnumerable GetSafeControls(SPWeb spWeb)
	{
		IEnumerable result = null;
		if (spWeb.SafeControls.GuidToSafeControlTable != null)
		{
			List<Type> list = new List<Type>();
			foreach (GuidMapToTypeEntry value in spWeb.SafeControls.GuidToSafeControlTable.Values)
			{
				list.Add(value.Type);
			}
			result = list;
		}
		return result;
	}

	public static bool IsSafeControl(string assemblyName, string typeName, SPWeb spWeb)
	{
		Assembly assembly = ((!Utility.IsLayoutsRequest()) ? SPAssemblyLoader.Load(assemblyName) : SPAssemblyLoader.LoadForObjectModel(spWeb.Site, assemblyName));
		Type type = assembly.GetType(typeName);
		string unsafeErrorMessage;
		return spWeb.SafeControls.IsSafeControl(spWeb.IsAppWeb, type, out unsafeErrorMessage);
	}

	[Obsolete("This method has been deprecated.")]
	public static void DisposeResources(HttpContext context)
	{
	}
}
