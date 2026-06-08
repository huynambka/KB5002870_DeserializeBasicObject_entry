using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D5D RID: 11613
	internal class SPContentTypeFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C25B RID: 115291 RVA: 0x00996B54 File Offset: 0x00994D54
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			SPField field = base.GetField(fieldInfo, navigator);
			string text = string.Empty;
			if (field != null)
			{
				text = (string)navigator.GetRowValue(fieldInfo.fieldIndex2);
				SPContentTypeId spcontentTypeId = new SPContentTypeId(text);
				SPContentTypeCollection contentTypes = field.ParentList.ContentTypes;
				foreach (object obj in contentTypes)
				{
					SPContentType spcontentType = (SPContentType)obj;
					if (spcontentType.Id == spcontentTypeId)
					{
						return spcontentType.Name;
					}
				}
				return field.ParentList.Title;
			}
			return "";
		}
	}
}
