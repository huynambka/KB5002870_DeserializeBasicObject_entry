using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FilterProviderInfoBar : FilterInfoBar
{
	private Collection<Type> providerTypes;

	public Collection<Type> ProviderFilterTypes => providerTypes;

	protected WebPart FilterProvider
	{
		get
		{
			WebPart webPart = Parent as WebPart;
			if (webPart == null)
			{
				ULS.SendTraceTag(943287400u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "FilterProviderInfoBar \"{0}\" is was not parented or parented under a non-WebPart control", ID.ToString());
			}
			return webPart;
		}
	}

	public FilterProviderInfoBar()
	{
		providerTypes = new Collection<Type>();
		providerTypes.Add(typeof(ITransformableFilterValues));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		WebPart filterProvider = FilterProvider;
		if (filterProvider == null || base.WebPartManager == null || !base.WebPartManager.DisplayMode.AllowPageDesign)
		{
			return;
		}
		Collection<string> collection = new Collection<string>();
		Collection<string> collection2 = new Collection<string>();
		foreach (SPWebPartConnection sPWebPartConnection in base.WebPartManager.SPWebPartConnections)
		{
			if (!sPWebPartConnection.IsActive)
			{
				continue;
			}
			bool flag = typeof(IDefaultFilterValue).IsAssignableFrom(sPWebPartConnection.ConsumerConnectionPoint.InterfaceType);
			bool flag2 = false;
			Type interfaceType = sPWebPartConnection.ProviderConnectionPoint.InterfaceType;
			foreach (Type providerFilterType in ProviderFilterTypes)
			{
				if (providerFilterType.IsAssignableFrom(interfaceType))
				{
					flag2 = true;
					break;
				}
			}
			if (sPWebPartConnection.Consumer == filterProvider && flag)
			{
				collection.Add(sPWebPartConnection.Provider.Title);
			}
			else if (sPWebPartConnection.Provider == filterProvider && flag2 && !flag)
			{
				collection2.Add(sPWebPartConnection.Consumer.Title);
			}
		}
		foreach (string item in collection)
		{
			AddMessage(string.Format(CultureInfo.CurrentCulture, WebPartPageResource.GetString("DefaultValuesSetBy", CultureInfo.CurrentUICulture), new object[1] { item }));
		}
		if (collection2.Count <= 0)
		{
			return;
		}
		string text = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ProvidingFilterValues", CultureInfo.CurrentUICulture));
		foreach (string item2 in collection2)
		{
			text = string.Format(CultureInfo.CurrentCulture, WebPartPageResource.GetString("FilterConsumerDelimiterFormatHtml", CultureInfo.CurrentUICulture), new object[2]
			{
				text,
				SPHttpUtility.HtmlEncode(item2)
			});
		}
		AddMessage(text, showFilterIcon: false, dontEncode: true);
	}
}
