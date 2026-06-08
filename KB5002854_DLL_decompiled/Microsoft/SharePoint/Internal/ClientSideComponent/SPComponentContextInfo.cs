using System.Web.Script.Serialization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Internal.ClientSideComponent;

[ClientCallableType(Name = "ComponentContextInfo", IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{944D52E1-7032-4583-BB3A-A8198528856C}")]
internal class SPComponentContextInfo
{
	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal string SerializedData
	{
		get
		{
			if (SPContext.Current != null && SPContext.Current.Web != null)
			{
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				if (!(CompMgrRoot.CreateInstance("Microsoft.SharePoint.Context.ContextInfo") is SPPageContextInfo.IContextInfo contextInfo))
				{
					return string.Empty;
				}
				contextInfo.InitFarmProperties(SPContext.Current.Web, includeODBSettings: true, emitNavigationInfo: true, -1);
				return javaScriptSerializer.Serialize(contextInfo);
			}
			return string.Empty;
		}
	}

	[ClientCallable]
	public SPComponentContextInfo()
	{
	}
}
