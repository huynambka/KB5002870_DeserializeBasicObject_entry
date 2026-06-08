using System;
using Microsoft.SharePoint.Client;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint
{
	// Token: 0x020012A7 RID: 4775
	[ClientCallableType(Name = "ConnectorResult", ServerTypeId = "{d6ca3680-8029-441c-b872-75df2c2bc0a2}", IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	public class SPConnectorResult
	{
		// Token: 0x0600BD14 RID: 48404 RVA: 0x004C917F File Offset: 0x004C737F
		internal SPConnectorResult(object result, JObject contextData = null)
		{
			this.value = JsonConvert.SerializeObject(result);
			this.contextData = JsonConvert.SerializeObject(contextData);
		}

		// Token: 0x17003886 RID: 14470
		// (get) Token: 0x0600BD15 RID: 48405 RVA: 0x004C919F File Offset: 0x004C739F
		[ClientCallable(IsBeta = true)]
		public string Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x17003887 RID: 14471
		// (get) Token: 0x0600BD16 RID: 48406 RVA: 0x004C91A7 File Offset: 0x004C73A7
		[ClientCallable(IsBeta = true)]
		public string ContextData
		{
			get
			{
				return this.contextData;
			}
		}

		// Token: 0x04006F67 RID: 28519
		private string value;

		// Token: 0x04006F68 RID: 28520
		private string contextData;
	}
}
