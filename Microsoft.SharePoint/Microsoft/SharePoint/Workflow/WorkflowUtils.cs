using System;
using System.Collections;
using System.IO;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x0200252D RID: 9517
	internal static class WorkflowUtils
	{
		// Token: 0x060175C4 RID: 95684 RVA: 0x008EB704 File Offset: 0x008E9904
		internal static string FixFileExtension(string fileName, string templateName)
		{
			if (Path.GetExtension(fileName).Length > 0 || templateName.Length == 0)
			{
				return fileName;
			}
			string text = Path.GetExtension(templateName);
			if (text.Length == 0)
			{
				return fileName;
			}
			if (".dot" == text)
			{
				text = ".doc";
			}
			else if (".dotx" == text)
			{
				text = ".docx";
			}
			else if (".dotm" == text)
			{
				text = ".docm";
			}
			else if (".pot" == text)
			{
				text = ".ppt";
			}
			else if (".potx" == text)
			{
				text = ".pptx";
			}
			else if (".potm" == text)
			{
				text = ".pptm";
			}
			else if (".xlt" == text)
			{
				text = ".xls";
			}
			else if (".xltx" == text)
			{
				text = ".xlsx";
			}
			else if (".xltm" == text)
			{
				text = ".xlsm";
			}
			else if (".xltb" == text)
			{
				text = ".xlsb";
			}
			return Path.ChangeExtension(fileName, text);
		}

		// Token: 0x060175C5 RID: 95685 RVA: 0x008EB81C File Offset: 0x008E9A1C
		internal static string DetermineTemplateUrl(SPList theSPList, Hashtable itemProperties)
		{
			SPDocumentLibrary spdocumentLibrary = theSPList as SPDocumentLibrary;
			if (spdocumentLibrary == null)
			{
				throw new ArgumentException("theSPList");
			}
			string text = spdocumentLibrary.DocumentTemplateUrl;
			if (spdocumentLibrary.AllowContentTypes)
			{
				string text2 = "";
				if (itemProperties.Contains(SPBuiltInFieldId.ContentTypeId) && itemProperties[SPBuiltInFieldId.ContentTypeId] != null)
				{
					text2 = itemProperties[SPBuiltInFieldId.ContentTypeId].ToString();
				}
				else if (itemProperties.Contains("ContentTypeId") && itemProperties["ContentTypeId"] != null)
				{
					text2 = itemProperties["ContentTypeId"].ToString();
				}
				if (!string.IsNullOrEmpty(text2))
				{
					SPContentTypeId spcontentTypeId = new SPContentTypeId(text2);
					SPContentType spcontentType = spdocumentLibrary.ContentTypes[spcontentTypeId];
					if (spcontentType != null && !string.IsNullOrEmpty(spcontentType.DocumentTemplateUrl))
					{
						text = spcontentType.DocumentTemplateUrl;
					}
				}
			}
			return text;
		}
	}
}
