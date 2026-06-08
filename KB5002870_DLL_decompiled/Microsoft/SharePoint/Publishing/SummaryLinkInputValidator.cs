using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal class SummaryLinkInputValidator
{
	internal const int MaxNameLength = 500;

	internal const int MaxDescriptionLength = 1000;

	internal const int MaxImageUrlAltTextLength = 500;

	internal const int MaxLinkToolTipLength = 500;

	internal const int MaxGroupLength = 500;

	private SummaryLinkInputValidator()
	{
	}

	internal static string TrimAndValidateTitle(string title)
	{
		title = title.Trim();
		if (title.Length > 500)
		{
			throw new ArgumentException(Resources.GetFormattedString("ErrorInvalidTextPropertyLength", 500));
		}
		return title;
	}

	internal static string TrimAndValidateDescription(string description)
	{
		description = description.Trim();
		if (description.Length > 1000)
		{
			throw new ArgumentException(Resources.GetFormattedString("ErrorInvalidTextPropertyLength", 1000));
		}
		return description;
	}

	internal static string TrimAndValidateLinkUrl(string linkUrl)
	{
		linkUrl = linkUrl.Trim();
		linkUrl = CommonUtilities.ValidateLinkUrl(linkUrl);
		return linkUrl;
	}

	internal static string TrimAndValidateLinkToolTip(string linkToolTip)
	{
		linkToolTip = linkToolTip.Trim();
		if (linkToolTip.Length > 500)
		{
			throw new ArgumentException(Resources.GetFormattedString("ErrorInvalidTextPropertyLength", 500));
		}
		return linkToolTip;
	}

	internal static string TrimAndValidateImageUrl(string imageUrl)
	{
		imageUrl = imageUrl.Trim();
		if (imageUrl.Length > 0)
		{
			imageUrl = CommonUtilities.ValidateLinkUrl(imageUrl);
		}
		return imageUrl;
	}

	internal static string TrimAndValidateImageUrlAltText(string imageUrlAltText)
	{
		imageUrlAltText = imageUrlAltText.Trim();
		if (imageUrlAltText.Length > 500)
		{
			throw new ArgumentException(Resources.GetFormattedString("ErrorInvalidTextPropertyLength", 500));
		}
		return imageUrlAltText;
	}

	internal static string TrimAndValidateGroupName(string groupName)
	{
		groupName = groupName.Trim();
		if (groupName.Length > 500)
		{
			throw new ArgumentException(Resources.GetFormattedString("ErrorInvalidTextPropertyLength", 500));
		}
		return groupName;
	}

	internal static void ValidateGroupNameAgainstAvailableGroups(string groupName, List<string> availableGroups)
	{
		foreach (string availableGroup in availableGroups)
		{
			if (string.Compare(availableGroup, groupName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				throw new ArgumentException(Resources.GetString("ErrorGroupNameAlreadyExists"));
			}
		}
	}
}
