using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C26 RID: 7206
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class GanttStyleInfo : IJsonSerializable
	{
		// Token: 0x06011DA1 RID: 73121 RVA: 0x006E5039 File Offset: 0x006E3239
		public GanttStyleInfo()
		{
			this.BarStyles = new Dictionary<object, GanttBarStyle>();
		}

		// Token: 0x17005710 RID: 22288
		// (get) Token: 0x06011DA2 RID: 73122 RVA: 0x006E504C File Offset: 0x006E324C
		// (set) Token: 0x06011DA3 RID: 73123 RVA: 0x006E5054 File Offset: 0x006E3254
		public IEnumerable<string> FieldKeyRedrawFilter { get; set; }

		// Token: 0x17005711 RID: 22289
		// (get) Token: 0x06011DA4 RID: 73124 RVA: 0x006E505D File Offset: 0x006E325D
		// (set) Token: 0x06011DA5 RID: 73125 RVA: 0x006E5065 File Offset: 0x006E3265
		private IDictionary<object, GanttBarStyle> BarStyles { get; set; }

		// Token: 0x06011DA6 RID: 73126 RVA: 0x006E506E File Offset: 0x006E326E
		public void AddBarStyle(GanttBarStyle barStyle)
		{
			this.BarStyles[barStyle.ID] = barStyle;
		}

		// Token: 0x06011DA7 RID: 73127 RVA: 0x006E5082 File Offset: 0x006E3282
		public string ToJson(Serializer s)
		{
			return JsonUtility.SerializeToJsonFromProperties(s, this);
		}
	}
}
