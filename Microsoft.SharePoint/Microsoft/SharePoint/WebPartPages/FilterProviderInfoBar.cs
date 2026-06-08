using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FF4 RID: 12276
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class FilterProviderInfoBar : FilterInfoBar
	{
		// Token: 0x0601DBCF RID: 121807 RVA: 0x00A46E6C File Offset: 0x00A4506C
		public FilterProviderInfoBar()
		{
			this.providerTypes = new Collection<Type>();
			this.providerTypes.Add(typeof(ITransformableFilterValues));
		}

		// Token: 0x170098E8 RID: 39144
		// (get) Token: 0x0601DBD0 RID: 121808 RVA: 0x00A46E94 File Offset: 0x00A45094
		public Collection<Type> ProviderFilterTypes
		{
			get
			{
				return this.providerTypes;
			}
		}

		// Token: 0x0601DBD1 RID: 121809 RVA: 0x00A46E9C File Offset: 0x00A4509C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			WebPart filterProvider = this.FilterProvider;
			if (filterProvider != null && base.WebPartManager != null && base.WebPartManager.DisplayMode.AllowPageDesign)
			{
				Collection<string> collection = new Collection<string>();
				Collection<string> collection2 = new Collection<string>();
				foreach (object obj in base.WebPartManager.SPWebPartConnections)
				{
					SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj;
					if (spwebPartConnection.IsActive)
					{
						bool flag = typeof(IDefaultFilterValue).IsAssignableFrom(spwebPartConnection.ConsumerConnectionPoint.InterfaceType);
						bool flag2 = false;
						Type interfaceType = spwebPartConnection.ProviderConnectionPoint.InterfaceType;
						foreach (Type type in this.ProviderFilterTypes)
						{
							if (type.IsAssignableFrom(interfaceType))
							{
								flag2 = true;
								break;
							}
						}
						if (spwebPartConnection.Consumer == filterProvider && flag)
						{
							collection.Add(spwebPartConnection.Provider.Title);
						}
						else if (spwebPartConnection.Provider == filterProvider && flag2 && !flag)
						{
							collection2.Add(spwebPartConnection.Consumer.Title);
						}
					}
				}
				foreach (string text in collection)
				{
					base.AddMessage(string.Format(CultureInfo.CurrentCulture, WebPartPageResource.GetString("DefaultValuesSetBy", new object[] { CultureInfo.CurrentUICulture }), new object[] { text }));
				}
				if (collection2.Count > 0)
				{
					string text2 = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ProvidingFilterValues", new object[] { CultureInfo.CurrentUICulture }));
					foreach (string text3 in collection2)
					{
						text2 = string.Format(CultureInfo.CurrentCulture, WebPartPageResource.GetString("FilterConsumerDelimiterFormatHtml", new object[] { CultureInfo.CurrentUICulture }), new object[]
						{
							text2,
							SPHttpUtility.HtmlEncode(text3)
						});
					}
					base.AddMessage(text2, false, true);
				}
			}
		}

		// Token: 0x170098E9 RID: 39145
		// (get) Token: 0x0601DBD2 RID: 121810 RVA: 0x00A47124 File Offset: 0x00A45324
		protected WebPart FilterProvider
		{
			get
			{
				WebPart webPart = this.Parent as WebPart;
				if (webPart == null)
				{
					ULS.SendTraceTag(943287400U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "FilterProviderInfoBar \"{0}\" is was not parented or parented under a non-WebPart control", new object[] { this.ID.ToString() });
				}
				return webPart;
			}
		}

		// Token: 0x04018EC2 RID: 102082
		private Collection<Type> providerTypes;
	}
}
