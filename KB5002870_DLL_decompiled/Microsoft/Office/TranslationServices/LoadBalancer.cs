using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.TranslationServices;

[Guid("3eaa09d2-e036-446a-8830-8ca2c81b49ce")]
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
