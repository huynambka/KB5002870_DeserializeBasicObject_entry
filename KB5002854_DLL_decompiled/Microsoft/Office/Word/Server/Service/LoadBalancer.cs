using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Word.Server.Service;

[Guid("33DE9688-E34D-4DA0-B68F-48185FE0EAB5")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LoadBalancer : Microsoft.Office.ConversionServices.Service.LoadBalancer
{
	public LoadBalancer()
	{
	}

	internal LoadBalancer(Uri serviceAddress)
		: base(serviceAddress)
	{
	}
}
