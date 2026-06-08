using System;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DAD RID: 11693
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class DataFormConsumerConnectionPoint : ConsumerConnectionPoint
	{
		// Token: 0x0601C5D9 RID: 116185 RVA: 0x009AB400 File Offset: 0x009A9600
		public DataFormConsumerConnectionPoint(MethodInfo callbackMethod, Type interfaceType, Type controlType, string displayName, string id, bool allowsMultipleConnections)
			: base(callbackMethod, interfaceType, controlType, displayName, id, allowsMultipleConnections)
		{
		}

		// Token: 0x0601C5DA RID: 116186 RVA: 0x009AB414 File Offset: 0x009A9614
		public override bool GetEnabled(Control control)
		{
			DataFormWebPart dataFormWebPart = control as DataFormWebPart;
			return dataFormWebPart == null || !(base.InterfaceType == typeof(IWebPartParameters)) || dataFormWebPart.ShouldConsumeParameters();
		}
	}
}
