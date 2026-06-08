using System;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F50 RID: 12112
	[AttributeUsage(AttributeTargets.Method)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class TimelineConnectionProviderAttribute : ConnectionProviderAttribute
	{
		// Token: 0x0601D5D7 RID: 120279 RVA: 0x00A10C4D File Offset: 0x00A0EE4D
		public TimelineConnectionProviderAttribute()
			: base("Timeline_ConnectionConsumer_Label", "ITimelineDataProvider")
		{
			base.AllowsMultipleConnections = false;
		}

		// Token: 0x17009779 RID: 38777
		// (get) Token: 0x0601D5D8 RID: 120280 RVA: 0x00A10C68 File Offset: 0x00A0EE68
		public override string DisplayName
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (!this._replaced)
				{
					string @string = WebPartPageResource.GetString(base.DisplayName);
					if (!string.IsNullOrEmpty(@string))
					{
						base.DisplayNameValue = @string;
					}
					this._replaced = true;
				}
				return base.DisplayName;
			}
		}

		// Token: 0x040189FA RID: 100858
		internal const string ConnectionProviderLocId = "Timeline_ConnectionConsumer_Label";

		// Token: 0x040189FB RID: 100859
		internal const string InterfaceProvider = "ITimelineDataProvider";

		// Token: 0x040189FC RID: 100860
		private bool _replaced;
	}
}
