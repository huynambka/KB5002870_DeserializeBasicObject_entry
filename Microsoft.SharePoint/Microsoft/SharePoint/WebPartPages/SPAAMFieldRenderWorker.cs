using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D5B RID: 11611
	internal class SPAAMFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C256 RID: 115286 RVA: 0x009967C4 File Offset: 0x009949C4
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			string text = base.RenderField(fieldInfo, navigator);
			try
			{
				return SPFarm.Local.AlternateUrlCollections.DeserializeUrlFromStorage(text, navigator._listItems.Fields.Web.Site.Zone, false);
			}
			catch (ArgumentOutOfRangeException)
			{
			}
			return text;
		}
	}
}
