using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FF3 RID: 12275
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class FilterConsumerInfoBar : FilterInfoBar
	{
		// Token: 0x0601DBC8 RID: 121800 RVA: 0x00A46B02 File Offset: 0x00A44D02
		public FilterConsumerInfoBar()
		{
			this.consumerTypes = new Collection<Type>();
			this.consumerTypes.Add(typeof(ITransformableFilterValues));
		}

		// Token: 0x170098E5 RID: 39141
		// (get) Token: 0x0601DBC9 RID: 121801 RVA: 0x00A46B2A File Offset: 0x00A44D2A
		public Collection<Type> ConsumerFilterTypes
		{
			get
			{
				return this.consumerTypes;
			}
		}

		// Token: 0x170098E6 RID: 39142
		// (get) Token: 0x0601DBCA RID: 121802 RVA: 0x00A46B32 File Offset: 0x00A44D32
		// (set) Token: 0x0601DBCB RID: 121803 RVA: 0x00A46B3A File Offset: 0x00A44D3A
		public bool ShowStatusInViewMode
		{
			get
			{
				return this.showStatusInViewMode;
			}
			set
			{
				this.showStatusInViewMode = value;
			}
		}

		// Token: 0x0601DBCC RID: 121804 RVA: 0x00A46B44 File Offset: 0x00A44D44
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			WebPart filterConsumer = this.FilterConsumer;
			if (filterConsumer != null && base.WebPartManager != null && base.WebPartManager.DisplayMode.AllowPageDesign)
			{
				Collection<string> collection = new Collection<string>();
				Collection<string> collection2 = new Collection<string>();
				foreach (object obj in base.WebPartManager.SPWebPartConnections)
				{
					SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj;
					if (spwebPartConnection.IsActive)
					{
						Type interfaceType = spwebPartConnection.ProviderConnectionPoint.InterfaceType;
						if (spwebPartConnection.Consumer == filterConsumer)
						{
							bool flag = false;
							bool flag2 = false;
							string empty = string.Empty;
							foreach (Type type in this.consumerTypes)
							{
								if (interfaceType.Equals(type) || interfaceType.IsSubclassOf(type))
								{
									flag = true;
									IFilterValues filterValues = spwebPartConnection.ProviderConnectionPoint.GetObject(spwebPartConnection.Provider) as IFilterValues;
									if (filterValues == null)
									{
										filterValues = spwebPartConnection.Transformer as IFilterValues;
									}
									if (filterValues != null && filterValues.ParameterValues != null && filterValues.ParameterValues.Count > 0)
									{
										flag2 = true;
										break;
									}
									break;
								}
							}
							if (flag && (this.showStatusInViewMode || base.WebPartManager.DisplayMode != global::System.Web.UI.WebControls.WebParts.WebPartManager.BrowseDisplayMode))
							{
								collection.Add(spwebPartConnection.Provider.Title);
							}
							if (flag2)
							{
								collection2.Add(spwebPartConnection.Provider.Title);
							}
						}
					}
				}
				string @string = WebPartPageResource.GetString("FilteredByFormat", new object[] { CultureInfo.CurrentCulture });
				string string2 = WebPartPageResource.GetString("ActiveFiltersFormat", new object[] { CultureInfo.CurrentCulture });
				string string3 = WebPartPageResource.GetString("FilteredByDelimiterFormat", new object[] { CultureInfo.CurrentCulture });
				this.AddProvidersMessage(@string, string3, collection, false);
				this.AddProvidersMessage(string2, string3, collection2, true);
			}
		}

		// Token: 0x170098E7 RID: 39143
		// (get) Token: 0x0601DBCD RID: 121805 RVA: 0x00A46D80 File Offset: 0x00A44F80
		protected WebPart FilterConsumer
		{
			get
			{
				Control control = this.Parent;
				while (control != null && !(control is WebPart))
				{
					control = control.Parent;
				}
				WebPart webPart = control as WebPart;
				if (webPart == null)
				{
					ULS.SendTraceTag(943287399U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "FilterConsumerInfoBar is was not parented or parented under a non-WebPart control");
				}
				return webPart;
			}
		}

		// Token: 0x0601DBCE RID: 121806 RVA: 0x00A46DCC File Offset: 0x00A44FCC
		private void AddProvidersMessage(string messageFormat, string multiProvidersFormat, Collection<string> providers, bool showFilterIcon)
		{
			if (providers.Count > 0)
			{
				bool flag = true;
				string text = string.Empty;
				foreach (string text2 in providers)
				{
					if (flag)
					{
						text = text2;
						flag = false;
					}
					else
					{
						text = string.Format(CultureInfo.CurrentCulture, multiProvidersFormat, new object[] { text, text2 });
					}
				}
				base.AddMessage(string.Format(CultureInfo.CurrentCulture, messageFormat, new object[] { text }), showFilterIcon);
			}
		}

		// Token: 0x04018EC0 RID: 102080
		private Collection<Type> consumerTypes;

		// Token: 0x04018EC1 RID: 102081
		private bool showStatusInViewMode;
	}
}
