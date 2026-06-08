using System;
using System.Collections;
using System.IO;

namespace Microsoft.SharePoint.Workflow;

internal static class WorkflowUtils
{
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

	internal static string DetermineTemplateUrl(SPList theSPList, Hashtable itemProperties)
	{
		if (!(theSPList is SPDocumentLibrary { DocumentTemplateUrl: var documentTemplateUrl } sPDocumentLibrary))
		{
			throw new ArgumentException("theSPList");
		}
		if (sPDocumentLibrary.AllowContentTypes)
		{
			string text = "";
			if (itemProperties.Contains(SPBuiltInFieldId.ContentTypeId) && itemProperties[SPBuiltInFieldId.ContentTypeId] != null)
			{
				text = itemProperties[SPBuiltInFieldId.ContentTypeId].ToString();
			}
			else if (itemProperties.Contains("ContentTypeId") && itemProperties["ContentTypeId"] != null)
			{
				text = itemProperties["ContentTypeId"].ToString();
			}
			if (!string.IsNullOrEmpty(text))
			{
				SPContentTypeId id = new SPContentTypeId(text);
				SPContentType sPContentType = sPDocumentLibrary.ContentTypes[id];
				if (sPContentType != null && !string.IsNullOrEmpty(sPContentType.DocumentTemplateUrl))
				{
					documentTemplateUrl = sPContentType.DocumentTemplateUrl;
				}
			}
		}
		return documentTemplateUrl;
	}
}
