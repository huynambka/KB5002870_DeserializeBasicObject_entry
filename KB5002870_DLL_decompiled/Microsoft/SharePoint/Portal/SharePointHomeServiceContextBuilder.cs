using System;
using System.Security.Permissions;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Portal.Home;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(ServerTypeId = "{75331E7B-08FE-45C0-9459-AC69A53B5A4A}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SharePointHomeServiceContextBuilder
{
	[ClientCallable(RequiredRight = ResourceRight.None)]
	public SharePointHomeServiceContextBuilder()
	{
	}

	[ClientCallableMethod(Name = "Context", RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read)]
	public SharePointHomeServiceContext Context()
	{
		return new SharePointHomeServiceContext();
	}

	public static SharePointHomeServiceContext Context(SharePointHomePageContextBuilder contextBuilder, string slotOverride = null)
	{
		if (contextBuilder == null)
		{
			throw new ArgumentNullException("contextBuilder");
		}
		return new SharePointHomeServiceContext(contextBuilder, slotOverride);
	}

	internal static string GetSerializedServiceContext(SharePointHomePageContextBuilder contextBuilder, string slotOverride = null)
	{
		SharePointHomeServiceContext obj = Context(contextBuilder, slotOverride);
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return javaScriptSerializer.Serialize(obj);
	}
}
