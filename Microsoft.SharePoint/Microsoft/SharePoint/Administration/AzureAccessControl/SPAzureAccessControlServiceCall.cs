using System;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.AzureAccessControl
{
	// Token: 0x020003A1 RID: 929
	internal static class SPAzureAccessControlServiceCall
	{
		// Token: 0x06002CC9 RID: 11465 RVA: 0x001F1040 File Offset: 0x001EF240
		internal static global::System.Data.Services.Client.DataServiceQuery<T> Expand<T>(this global::System.Data.Services.Client.DataServiceQuery<T> dataServiceQuery, params string[] propertyValues) where T : INotifyPropertyChanged
		{
			if (dataServiceQuery == null)
			{
				throw new ArgumentNullException("dataServiceQuery");
			}
			if (propertyValues == null || 0 >= propertyValues.Length)
			{
				throw new ArgumentNullException("propertyValues");
			}
			string text = propertyValues[0];
			if (1 < propertyValues.Length)
			{
				for (int i = 1; i < propertyValues.Length; i++)
				{
					text = string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[]
					{
						text,
						propertyValues[i]
					});
				}
			}
			ULS.SendTraceTag(796182U, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Verbose, "Built expansion string '{0}' for type '{1}'.", new object[]
			{
				text,
				typeof(T).FullName
			});
			return dataServiceQuery.Expand(text);
		}
	}
}
