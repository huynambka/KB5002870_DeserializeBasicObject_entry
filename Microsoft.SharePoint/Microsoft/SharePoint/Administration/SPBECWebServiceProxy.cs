using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000622 RID: 1570
	[Guid("09B7B58F-DA9D-401d-9887-2086F5B79A36")]
	internal sealed class SPBECWebServiceProxy : SPServiceProxy
	{
		// Token: 0x06003E3F RID: 15935 RVA: 0x001FCCA0 File Offset: 0x001FAEA0
		public SPBECWebServiceProxy()
		{
		}

		// Token: 0x06003E40 RID: 15936 RVA: 0x001FCCA8 File Offset: 0x001FAEA8
		public SPBECWebServiceProxy(string name, SPFarm farm)
			: base(name, farm)
		{
		}

		// Token: 0x17001137 RID: 4407
		// (get) Token: 0x06003E41 RID: 15937 RVA: 0x001FCCB2 File Offset: 0x001FAEB2
		public override string TypeName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentCulture, "BECWebServiceProxyTypeName", new object[0]);
			}
		}
	}
}
