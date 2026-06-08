using System;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DAC RID: 11692
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class DataFormProviderConnectionPoint : ProviderConnectionPoint
	{
		// Token: 0x0601C5D7 RID: 116183 RVA: 0x009AB3B4 File Offset: 0x009A95B4
		public DataFormProviderConnectionPoint(MethodInfo callbackMethod, Type interfaceType, Type controlType, string displayName, string id, bool allowsMultipleConnections)
			: base(callbackMethod, interfaceType, controlType, displayName, id, allowsMultipleConnections)
		{
		}

		// Token: 0x0601C5D8 RID: 116184 RVA: 0x009AB3C8 File Offset: 0x009A95C8
		public override bool GetEnabled(Control control)
		{
			DataFormWebPart dataFormWebPart = control as DataFormWebPart;
			return dataFormWebPart == null || !(base.InterfaceType == typeof(IWebPartRow)) || dataFormWebPart.ShouldProvideRows();
		}
	}
}
