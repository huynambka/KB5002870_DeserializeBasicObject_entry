namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SmtImageLinkProvider
{
	internal const string BrokenLinkIdentifier = "__SMTBROKEN";

	internal const string VariantSiteIdentifier = "__SMTVARIANTSITE";

	internal const string VariantPageIdentifier = "__SMTVARIANTPAGE";

	private string context;

	private string imageUrl;

	private string tooltip = string.Empty;

	private static string DefaultImageUrl => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/mapped.gif");

	private static string BrokenLinkUrl => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/brokenlink.gif");

	private static string VariantSiteUrl => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/sitevariation.gif");

	private static string VariantPageUrl => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/pagevariation.gif");

	private static string ExternalImageUrl => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/link.gif");

	internal string ImageUrl
	{
		get
		{
			if (string.IsNullOrEmpty(imageUrl))
			{
				if (context.Equals("__SMTBROKEN"))
				{
					imageUrl = BrokenLinkUrl;
					tooltip = Resources.GetString("RelatedBrokenLink");
				}
				else if (context.Equals("__SMTVARIANTSITE"))
				{
					imageUrl = VariantSiteUrl;
				}
				else if (context.Equals("__SMTVARIANTPAGE"))
				{
					imageUrl = VariantPageUrl;
				}
				else if (ObjectSerializer.IsObjectExternal(context))
				{
					imageUrl = ExternalImageUrl;
					tooltip = Resources.GetString("SmtExternalImageToolTip");
				}
				else if (!ObjectSerializer.IsValidContext(context))
				{
					imageUrl = DefaultImageUrl;
					tooltip = Resources.GetString("SmtUnknownObjectTooltip");
				}
				else
				{
					ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(context);
					if (objectSerializer.IconUrl.ToUpperInvariant().Contains("SCRIPT") || objectSerializer.IconUrl.Contains("\n") || objectSerializer.IconUrl.Contains("\r"))
					{
						imageUrl = DefaultImageUrl;
						tooltip = Resources.GetString("SmtUnknownObjectTooltip");
					}
					else
					{
						imageUrl = objectSerializer.IconUrl;
						tooltip = objectSerializer.IconToolTip;
					}
				}
			}
			return imageUrl;
		}
	}

	internal string ImageAltText => tooltip;

	private SmtImageLinkProvider()
	{
	}

	internal SmtImageLinkProvider(string objectIdentifier)
	{
		context = objectIdentifier;
	}
}
