using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class SPOutOfBoxAppId
{
	public const string IdStringDelimiter = ";";

	private Guid featureId = Guid.Empty;

	private SPListTemplateType listTemplateType = SPListTemplateType.InvalidType;

	private SPOutOfBoxAppType type = SPOutOfBoxAppType.InvalidType;

	private string customTemplateName = string.Empty;

	internal Guid FeatureId => featureId;

	internal SPListTemplateType ListTemplateType => listTemplateType;

	internal string CustomTemplateName => customTemplateName;

	internal SPOutOfBoxAppType Type => type;

	internal SPOutOfBoxAppId(string appId)
	{
		if (string.IsNullOrEmpty(appId))
		{
			return;
		}
		string[] array = appId.Split(";".ToCharArray());
		if (array.Length < 2 || !Enum.TryParse<SPOutOfBoxAppType>(array[0], out type))
		{
			return;
		}
		switch (type)
		{
		case SPOutOfBoxAppType.Feature:
			if (!Guid.TryParse(array[1], out featureId))
			{
				type = SPOutOfBoxAppType.InvalidType;
			}
			break;
		case SPOutOfBoxAppType.ListTemplate:
			if (array.Length < 4 || !Guid.TryParse(array[1], out featureId) || !Enum.TryParse<SPListTemplateType>(array[2], out listTemplateType))
			{
				type = SPOutOfBoxAppType.InvalidType;
			}
			else if (!string.IsNullOrEmpty(array[3]))
			{
				customTemplateName = SPEncode.UrlDecodeAsUrl(array[3]);
			}
			break;
		}
	}

	internal static string GetOOBAppId(SPFeatureDefinition featureDefinition)
	{
		return GetOOBAppId(featureDefinition.Id);
	}

	internal static string GetOOBAppId(SPListTemplate listTemplate)
	{
		string text = (listTemplate.IsCustomTemplate ? listTemplate.InternalName : string.Empty);
		return GetOOBAppId(listTemplate.FeatureId, listTemplate.Type, text);
	}

	internal static string GetOOBAppId(Guid featureId, SPListTemplateType listTemplateType)
	{
		return GetOOBAppId(featureId, listTemplateType, null);
	}

	internal static string GetOOBAppId(Guid featureId, SPListTemplateType listTemplateType, string customTemplateName)
	{
		customTemplateName = (string.IsNullOrEmpty(customTemplateName) ? string.Empty : customTemplateName);
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{1}{3}{1}{4}", 0, ";", featureId, (int)listTemplateType, SPEncode.UrlEncodeAsUrl(customTemplateName));
	}

	internal static string GetOOBAppId(Guid featureId)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3] { 1, ";", featureId });
	}
}
