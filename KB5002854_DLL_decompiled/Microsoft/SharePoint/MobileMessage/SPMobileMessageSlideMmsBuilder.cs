using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileMessageSlideMmsBuilder : SPMobileMessageBuilder
{
	public enum SlideLayouts
	{
		ImageTopTextBottom,
		TextTopImageBottom,
		ImageLeftTextRight,
		TextLeftImageRight,
		TextOnly,
		ImageOnly
	}

	public enum RegionPartitions
	{
		GoldenPartition,
		HalfPartition,
		InverseGoldenPartition,
		NoPartition
	}

	private const string ImageRegionName = "image";

	private const string TextRegionName = "text";

	private const int DefaultScreenWidth = 120;

	private const int DefaultScreenHeight = 120;

	private const string DefaultBackgroundColor = null;

	public string Subject
	{
		get
		{
			return base.Message.Subject;
		}
		set
		{
			base.Message.Subject = value;
		}
	}

	public SPMobileMmsMessage Mms => (SPMobileMmsMessage)base.Message;

	public SPMobileMessageSlideMmsBuilder(SPMobileMessagingAccount account)
		: this(account, 120, 120, null, SlideLayouts.ImageTopTextBottom, RegionPartitions.GoldenPartition)
	{
	}

	public SPMobileMessageSlideMmsBuilder(SPMobileMessagingAccount account, int screenWidth, int screenHeight, string backgroundColor, SlideLayouts layoutType, RegionPartitions partition)
		: base(new SPMobileMmsMessage(account))
	{
		base.Message.Presentation = new SPMobileMessageMmsPresentation();
		SetLayout(screenWidth, screenHeight, backgroundColor, layoutType, partition);
	}

	public bool AddRecipient(string recipient)
	{
		return base.Message.AddRecipient(recipient);
	}

	public void AddMetaData(string name, string content)
	{
		base.Message.Presentation.MetaData.Add(name, content);
	}

	public void SetLayout(int screenWidth, int screenHeight, string backgroundColor, SlideLayouts layoutType, RegionPartitions partition)
	{
		SPMobileMessageMmsPresentation presentation = base.Message.Presentation;
		presentation.TargetScreen = new SPMobileMessageMmsPresentation.RootLayout(screenWidth, screenHeight, backgroundColor);
		InitializeLayoutRegions(layoutType, partition);
	}

	public bool AddSlide(int duration, string textContent, string imageMime, string imageExtension, Stream imageStream, string audioMime, string audioExtension, Stream audioStream)
	{
		if (base.Message.Presentation.Slides.Count >= Mms.MmsSender.MaxSlidesPerMessage)
		{
			return false;
		}
		long num = 0L;
		string textSource = null;
		SPMobileMessageContentPart sPMobileMessageContentPart = null;
		if (textContent != null)
		{
			sPMobileMessageContentPart = base.Message.CreateTextContentPart(textContent);
			textSource = sPMobileMessageContentPart.Id;
			num += sPMobileMessageContentPart.Size;
		}
		string imageSource = null;
		SPMobileMessageContentPart sPMobileMessageContentPart2 = null;
		if (imageStream != null)
		{
			if (num + imageStream.Length > Mms.MmsSender.MaxSizePerMessage)
			{
				return false;
			}
			sPMobileMessageContentPart2 = base.Message.CreateContentPart(imageMime, imageExtension, imageStream);
			imageSource = sPMobileMessageContentPart2.Id;
			num += sPMobileMessageContentPart2.Size;
		}
		string audioSource = null;
		SPMobileMessageContentPart sPMobileMessageContentPart3 = null;
		if (audioStream != null)
		{
			if (num + audioStream.Length > Mms.MmsSender.MaxSizePerMessage)
			{
				return false;
			}
			sPMobileMessageContentPart3 = base.Message.CreateContentPart(audioMime, audioExtension, audioStream);
			audioSource = sPMobileMessageContentPart3.Id;
			num += sPMobileMessageContentPart3.Size;
		}
		if (base.Message.EstimateMessageSize() + num + 100 > Mms.MmsSender.MaxSizePerMessage)
		{
			return false;
		}
		SPMobileMessageMmsPresentation.Slide item = new SPMobileMessageMmsPresentation.Slide(duration, textSource, "text", imageSource, "image", audioSource);
		if (sPMobileMessageContentPart != null)
		{
			base.Message.ContentParts.Add(sPMobileMessageContentPart);
		}
		if (sPMobileMessageContentPart2 != null)
		{
			base.Message.ContentParts.Add(sPMobileMessageContentPart2);
		}
		if (sPMobileMessageContentPart3 != null)
		{
			base.Message.ContentParts.Add(sPMobileMessageContentPart3);
		}
		base.Message.Presentation.Slides.Add(item);
		return true;
	}

	public bool AddSlide(int duration, string textContent)
	{
		return AddSlide(duration, textContent, null, null, null, null, null, null);
	}

	public bool AddSlide(int duration, string imageMime, string imageExtension, Stream imageStream)
	{
		return AddSlide(duration, null, imageMime, imageExtension, imageStream, null, null, null);
	}

	private void InitializeLayoutRegions(SlideLayouts layoutType, RegionPartitions partition)
	{
		SPMobileMessageMmsPresentation.RootLayout targetScreen = base.Message.Presentation.TargetScreen;
		SPMobileMessageMmsPresentation.LayoutRegion layoutRegion = new SPMobileMessageMmsPresentation.LayoutRegion();
		layoutRegion.Id = "image";
		layoutRegion.Left = 0;
		layoutRegion.Top = 0;
		layoutRegion.Width = targetScreen.Width;
		layoutRegion.Height = targetScreen.Height;
		SPMobileMessageMmsPresentation.LayoutRegion layoutRegion2 = layoutRegion;
		SPMobileMessageMmsPresentation.LayoutRegion layoutRegion3 = new SPMobileMessageMmsPresentation.LayoutRegion();
		layoutRegion3.Id = "text";
		layoutRegion3.Left = 0;
		layoutRegion3.Top = 0;
		layoutRegion3.Width = targetScreen.Width;
		layoutRegion3.Height = targetScreen.Height;
		SPMobileMessageMmsPresentation.LayoutRegion layoutRegion4 = layoutRegion3;
		double num = partition switch
		{
			RegionPartitions.HalfPartition => 0.5, 
			RegionPartitions.InverseGoldenPartition => 0.382, 
			RegionPartitions.NoPartition => 1.0, 
			_ => 0.618, 
		};
		int num2 = (int)((double)targetScreen.Width * num);
		int num3 = (int)((double)targetScreen.Height * num);
		switch (layoutType)
		{
		default:
			layoutRegion2.Height = num3;
			layoutRegion4.Top = num3;
			layoutRegion4.Height = targetScreen.Height - num3;
			break;
		case SlideLayouts.TextTopImageBottom:
			layoutRegion4.Height = num3;
			layoutRegion2.Top = num3;
			layoutRegion2.Height = targetScreen.Height - num3;
			break;
		case SlideLayouts.ImageLeftTextRight:
			layoutRegion2.Width = num2;
			layoutRegion4.Left = num2;
			layoutRegion4.Width = targetScreen.Width - num2;
			break;
		case SlideLayouts.TextLeftImageRight:
			layoutRegion4.Width = num2;
			layoutRegion2.Left = num2;
			layoutRegion2.Width = targetScreen.Width - num2;
			break;
		case SlideLayouts.TextOnly:
		case SlideLayouts.ImageOnly:
			break;
		}
		base.Message.Presentation.LayoutRegions.Clear();
		if (layoutType != SlideLayouts.ImageOnly)
		{
			base.Message.Presentation.LayoutRegions.Add(layoutRegion4);
		}
		if (layoutType != SlideLayouts.TextOnly)
		{
			base.Message.Presentation.LayoutRegions.Add(layoutRegion2);
		}
	}
}
