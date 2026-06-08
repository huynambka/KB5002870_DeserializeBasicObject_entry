using System;

namespace Microsoft.SharePoint.DocumentPreview;

public static class PreviewStreamConstants
{
	internal const uint StreamIndex_PreviewImage_Start = 0u;

	internal const int MaxPreviewImagesPerDocument = 10000;

	internal const int MaxDifferentResolutions = 100;

	internal static uint GetPreviewStreamIndex(uint imageIndex, PreviewImageResolution resolution)
	{
		return GetPreviewStreamIndex(imageIndex, GetPreviewIndexFromResolution(resolution));
	}

	private static uint GetPreviewStreamIndex(uint imageIndex, int resolutionIndex)
	{
		if (imageIndex >= 10000)
		{
			throw new ArgumentOutOfRangeException("imageIndex");
		}
		if (resolutionIndex < 0 || resolutionIndex >= 100)
		{
			throw new ArgumentOutOfRangeException("resolutionIndex");
		}
		long num = 10000 * resolutionIndex;
		if (num < 0)
		{
			throw new ArgumentOutOfRangeException("resolutionIndex");
		}
		return (uint)(num + imageIndex);
	}

	public static PreviewImageResolution GetResolutionFromStreamIndex(uint streamIndex)
	{
		int num = (int)streamIndex / 10000;
		if (num < 0 || num >= 100 || !typeof(PreviewImageResolution).IsEnumDefined(num))
		{
			throw new ArgumentOutOfRangeException("streamIndex");
		}
		return (PreviewImageResolution)num;
	}

	public static uint GetImageIndexFromStreamIndex(uint streamIndex)
	{
		if (streamIndex >= 1000000)
		{
			throw new ArgumentOutOfRangeException("streamIndex");
		}
		return streamIndex % 10000;
	}

	internal static PreviewImageResolution GetBestResolution(int width, int height)
	{
		PreviewImageResolution previewImageResolution = PreviewImageResolution.Width300;
		foreach (PreviewImageResolution value in Enum.GetValues(typeof(PreviewImageResolution)))
		{
			if (value != PreviewImageResolution.Original && Math.Abs(GetPreviewMaxWidthFromResolution(value) - width) + Math.Abs(GetPreviewMaxWidthFromResolution(value) - height) < Math.Abs(GetPreviewMaxWidthFromResolution(previewImageResolution) - width) + Math.Abs(GetPreviewMaxWidthFromResolution(previewImageResolution) - height))
			{
				previewImageResolution = value;
			}
		}
		return previewImageResolution;
	}

	internal static int GetPreviewMaxWidthFromResolution(PreviewImageResolution resolution)
	{
		return resolution switch
		{
			PreviewImageResolution.Width300 => 300, 
			PreviewImageResolution.Width480 => 480, 
			PreviewImageResolution.Width750 => 750, 
			PreviewImageResolution.Width1024 => 1024, 
			PreviewImageResolution.Width1600 => 1600, 
			PreviewImageResolution.Width2560 => 2560, 
			_ => throw new ArgumentOutOfRangeException("resolution"), 
		};
	}

	internal static int GetPreviewIndexFromResolution(PreviewImageResolution resolution)
	{
		return resolution switch
		{
			PreviewImageResolution.Width300 => 0, 
			PreviewImageResolution.Width480 => 1, 
			PreviewImageResolution.Width750 => 2, 
			PreviewImageResolution.Width1024 => 3, 
			PreviewImageResolution.Width1600 => 4, 
			PreviewImageResolution.Width2560 => 5, 
			PreviewImageResolution.Original => 6, 
			_ => throw new ArgumentOutOfRangeException("resolution"), 
		};
	}
}
