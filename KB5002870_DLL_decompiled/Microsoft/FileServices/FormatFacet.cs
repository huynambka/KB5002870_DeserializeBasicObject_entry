using System.Globalization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "format", RequiredRight = ResourceRight.None, ServerTypeId = "F317247B-5084-4A0B-9C45-34DE0E9D223F", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class FormatFacet
{
	[ClientCallableProperty(Name = "urlTemplate", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string UrlTemplate { get; internal set; }

	[ClientCallableProperty(Name = "url", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string Url { get; internal set; }

	[ClientCallableProperty(Name = "mediaType", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string MediaType { get; internal set; }

	internal FormatFacet()
	{
	}

	internal static FormatFacet GetFormatFacet(string mediaType, SupportedFormatTypes formatType, string itemUrlTemplatizedKey, string nonTemplatizedUrl = null)
	{
		FormatFacet formatFacet = new FormatFacet();
		formatFacet.MediaType = mediaType;
		FormatFacet formatFacet2 = formatFacet;
		if (!string.IsNullOrEmpty(itemUrlTemplatizedKey))
		{
			string text = null;
			switch (formatType)
			{
			case SupportedFormatTypes.OfficeBundleFragment:
				text = "GetOfficeBundleFragment";
				break;
			case SupportedFormatTypes.OfficeBundleGenerate:
				text = "GenerateOfficeBundle";
				break;
			case SupportedFormatTypes.PDF:
				text = "pdf";
				break;
			}
			formatFacet2.UrlTemplate = string.Format(CultureInfo.InvariantCulture, "{{{0}}}{1}{{{2}}}", new object[3]
			{
				PinnedTemplateKeys.mediaBase,
				text,
				itemUrlTemplatizedKey
			});
		}
		else
		{
			formatFacet2.Url = nonTemplatizedUrl;
		}
		return formatFacet2;
	}
}
