using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPAAMFieldRenderWorker : SPFieldRenderWorker
{
	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		string text = base.RenderField(fieldInfo, navigator);
		try
		{
			return SPFarm.Local.AlternateUrlCollections.DeserializeUrlFromStorage(text, navigator._listItems.Fields.Web.Site.Zone, bOriginalString: false);
		}
		catch (ArgumentOutOfRangeException)
		{
			return text;
		}
	}
}
