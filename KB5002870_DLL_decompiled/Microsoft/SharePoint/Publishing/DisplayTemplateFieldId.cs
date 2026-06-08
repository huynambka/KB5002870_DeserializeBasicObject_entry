using System;

namespace Microsoft.SharePoint.Publishing;

internal static class DisplayTemplateFieldId
{
	public static Guid Title => SPBuiltInFieldId.Title;

	public static Guid Description => SPBuiltInFieldId.Comments;

	public static Guid Hidden => new Guid("0A9EC8F0-0340-4E24-9B35-CA86A6DED5AB");

	public static Guid TargetControlType => new Guid("CAB85295-B195-4AC2-8323-87C602E6AC9D");

	public static Guid CrawlerXSLFile => new Guid("3C318A40-0D51-408D-BA71-16FA845B9FE5");

	public static Guid DisplayTemplateLevel => new Guid("FA181E85-8465-42fd-BD81-4AFEA427D3FE");

	public static Guid ManagedPropertyMapping => new Guid("A0DD6C22-0988-453E-B3E2-77479DC9F014");

	public static Guid CompatibleSearchDataTypes => new Guid("DCB8E2A9-42D1-495F-9FDA-4BF9C706BC46");

	public static Guid CompatibleManagedProperties => new Guid("BAB0A619-D1EC-40D7-847B-3E4408080C17");
}
