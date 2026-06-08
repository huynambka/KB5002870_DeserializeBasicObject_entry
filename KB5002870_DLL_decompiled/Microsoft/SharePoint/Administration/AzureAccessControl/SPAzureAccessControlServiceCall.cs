using System;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.AzureAccessControl;

internal static class SPAzureAccessControlServiceCall
{
	internal static DataServiceQuery<T> Expand<T>(this DataServiceQuery<T> dataServiceQuery, params string[] propertyValues) where T : INotifyPropertyChanged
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
				text = string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[2]
				{
					text,
					propertyValues[i]
				});
			}
		}
		ULS.SendTraceTag(796182u, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Verbose, "Built expansion string '{0}' for type '{1}'.", text, typeof(T).FullName);
		return dataServiceQuery.Expand(text);
	}
}
