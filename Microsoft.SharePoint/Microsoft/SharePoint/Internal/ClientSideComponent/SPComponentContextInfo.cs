using System;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Internal.ClientSideComponent
{
	// Token: 0x02001090 RID: 4240
	[ClientCallableType(Name = "ComponentContextInfo", IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{944D52E1-7032-4583-BB3A-A8198528856C}")]
	internal class SPComponentContextInfo
	{
		// Token: 0x0600AB45 RID: 43845 RVA: 0x0044E274 File Offset: 0x0044C474
		[ClientCallable]
		public SPComponentContextInfo()
		{
		}

		// Token: 0x170033F3 RID: 13299
		// (get) Token: 0x0600AB46 RID: 43846 RVA: 0x0044E27C File Offset: 0x0044C47C
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal string SerializedData
		{
			get
			{
				if (SPContext.Current == null || SPContext.Current.Web == null)
				{
					return string.Empty;
				}
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				SPPageContextInfo.IContextInfo contextInfo = CompMgrRoot.CreateInstance("Microsoft.SharePoint.Context.ContextInfo") as SPPageContextInfo.IContextInfo;
				if (contextInfo == null)
				{
					return string.Empty;
				}
				contextInfo.InitFarmProperties(SPContext.Current.Web, true, true, -1);
				return javaScriptSerializer.Serialize(contextInfo);
			}
		}
	}
}
