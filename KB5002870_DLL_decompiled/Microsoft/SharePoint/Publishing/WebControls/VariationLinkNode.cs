using System;
using System.Collections.ObjectModel;

namespace Microsoft.SharePoint.Publishing.WebControls;

internal sealed class VariationLinkNode
{
	private const string TypeConst = "VariationLinkNode";

	internal const string UnknownLabel = "UnknownLabel";

	private string variantObjectUrl;

	private string name;

	private string displayText;

	private string toolTip;

	public string Name
	{
		get
		{
			if (name != null)
			{
				return name;
			}
			return string.Empty;
		}
	}

	public string DisplayText
	{
		get
		{
			if (displayText != null)
			{
				return displayText;
			}
			return string.Empty;
		}
	}

	public string NavigateUrl
	{
		get
		{
			if (variantObjectUrl != null)
			{
				return variantObjectUrl;
			}
			return string.Empty;
		}
	}

	public string ToolTip
	{
		get
		{
			if (toolTip != null)
			{
				return toolTip;
			}
			return string.Empty;
		}
	}

	public static string Type => "VariationLinkNode";

	internal VariationLinkNode(string variantObjectUrl, ReadOnlyCollection<VariationLabel> spawnedLabels)
	{
		this.variantObjectUrl = variantObjectUrl;
		toolTip = this.variantObjectUrl;
		initializeLinkNodeNames(spawnedLabels);
	}

	private void initializeLinkNodeNames(ReadOnlyCollection<VariationLabel> spawnedLabels)
	{
		foreach (VariationLabel spawnedLabel in spawnedLabels)
		{
			if (spawnedLabel.TopWebUrl != null && variantObjectUrl.IndexOf(spawnedLabel.TopWebUrl, StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (variantObjectUrl.Length <= spawnedLabel.TopWebUrl.Length)
				{
					name = spawnedLabel.Title;
					displayText = spawnedLabel.DisplayName;
					return;
				}
				if (variantObjectUrl[spawnedLabel.TopWebUrl.Length] == '/')
				{
					name = spawnedLabel.Title;
					displayText = spawnedLabel.DisplayName;
					return;
				}
			}
		}
		name = "UnknownLabel";
		displayText = "UnknownLabel";
	}
}
