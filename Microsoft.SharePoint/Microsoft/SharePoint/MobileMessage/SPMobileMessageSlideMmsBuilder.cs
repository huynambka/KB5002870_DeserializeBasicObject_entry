using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001565 RID: 5477
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileMessageSlideMmsBuilder : SPMobileMessageBuilder
	{
		// Token: 0x17004496 RID: 17558
		// (get) Token: 0x0600E035 RID: 57397 RVA: 0x00589691 File Offset: 0x00587891
		// (set) Token: 0x0600E036 RID: 57398 RVA: 0x0058969E File Offset: 0x0058789E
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

		// Token: 0x17004497 RID: 17559
		// (get) Token: 0x0600E037 RID: 57399 RVA: 0x005896AC File Offset: 0x005878AC
		public SPMobileMmsMessage Mms
		{
			get
			{
				return (SPMobileMmsMessage)base.Message;
			}
		}

		// Token: 0x0600E038 RID: 57400 RVA: 0x005896B9 File Offset: 0x005878B9
		public SPMobileMessageSlideMmsBuilder(SPMobileMessagingAccount account)
			: this(account, 120, 120, null, SPMobileMessageSlideMmsBuilder.SlideLayouts.ImageTopTextBottom, SPMobileMessageSlideMmsBuilder.RegionPartitions.GoldenPartition)
		{
		}

		// Token: 0x0600E039 RID: 57401 RVA: 0x005896C9 File Offset: 0x005878C9
		public SPMobileMessageSlideMmsBuilder(SPMobileMessagingAccount account, int screenWidth, int screenHeight, string backgroundColor, SPMobileMessageSlideMmsBuilder.SlideLayouts layoutType, SPMobileMessageSlideMmsBuilder.RegionPartitions partition)
			: base(new SPMobileMmsMessage(account))
		{
			base.Message.Presentation = new SPMobileMessageMmsPresentation();
			this.SetLayout(screenWidth, screenHeight, backgroundColor, layoutType, partition);
		}

		// Token: 0x0600E03A RID: 57402 RVA: 0x005896F5 File Offset: 0x005878F5
		public bool AddRecipient(string recipient)
		{
			return base.Message.AddRecipient(recipient);
		}

		// Token: 0x0600E03B RID: 57403 RVA: 0x00589703 File Offset: 0x00587903
		public void AddMetaData(string name, string content)
		{
			base.Message.Presentation.MetaData.Add(name, content);
		}

		// Token: 0x0600E03C RID: 57404 RVA: 0x0058971C File Offset: 0x0058791C
		public void SetLayout(int screenWidth, int screenHeight, string backgroundColor, SPMobileMessageSlideMmsBuilder.SlideLayouts layoutType, SPMobileMessageSlideMmsBuilder.RegionPartitions partition)
		{
			SPMobileMessageMmsPresentation presentation = base.Message.Presentation;
			presentation.TargetScreen = new SPMobileMessageMmsPresentation.RootLayout(screenWidth, screenHeight, backgroundColor);
			this.InitializeLayoutRegions(layoutType, partition);
		}

		// Token: 0x0600E03D RID: 57405 RVA: 0x00589750 File Offset: 0x00587950
		public bool AddSlide(int duration, string textContent, string imageMime, string imageExtension, Stream imageStream, string audioMime, string audioExtension, Stream audioStream)
		{
			if (base.Message.Presentation.Slides.Count >= this.Mms.MmsSender.MaxSlidesPerMessage)
			{
				return false;
			}
			long num = 0L;
			string text = null;
			SPMobileMessageContentPart spmobileMessageContentPart = null;
			if (textContent != null)
			{
				spmobileMessageContentPart = base.Message.CreateTextContentPart(textContent);
				text = spmobileMessageContentPart.Id;
				num += spmobileMessageContentPart.Size;
			}
			string text2 = null;
			SPMobileMessageContentPart spmobileMessageContentPart2 = null;
			if (imageStream != null)
			{
				if (num + imageStream.Length > (long)this.Mms.MmsSender.MaxSizePerMessage)
				{
					return false;
				}
				spmobileMessageContentPart2 = base.Message.CreateContentPart(imageMime, imageExtension, imageStream);
				text2 = spmobileMessageContentPart2.Id;
				num += spmobileMessageContentPart2.Size;
			}
			string text3 = null;
			SPMobileMessageContentPart spmobileMessageContentPart3 = null;
			if (audioStream != null)
			{
				if (num + audioStream.Length > (long)this.Mms.MmsSender.MaxSizePerMessage)
				{
					return false;
				}
				spmobileMessageContentPart3 = base.Message.CreateContentPart(audioMime, audioExtension, audioStream);
				text3 = spmobileMessageContentPart3.Id;
				num += spmobileMessageContentPart3.Size;
			}
			if (base.Message.EstimateMessageSize() + num + 100L > (long)this.Mms.MmsSender.MaxSizePerMessage)
			{
				return false;
			}
			SPMobileMessageMmsPresentation.Slide slide = new SPMobileMessageMmsPresentation.Slide(duration, text, "text", text2, "image", text3);
			if (spmobileMessageContentPart != null)
			{
				base.Message.ContentParts.Add(spmobileMessageContentPart);
			}
			if (spmobileMessageContentPart2 != null)
			{
				base.Message.ContentParts.Add(spmobileMessageContentPart2);
			}
			if (spmobileMessageContentPart3 != null)
			{
				base.Message.ContentParts.Add(spmobileMessageContentPart3);
			}
			base.Message.Presentation.Slides.Add(slide);
			return true;
		}

		// Token: 0x0600E03E RID: 57406 RVA: 0x005898DC File Offset: 0x00587ADC
		public bool AddSlide(int duration, string textContent)
		{
			return this.AddSlide(duration, textContent, null, null, null, null, null, null);
		}

		// Token: 0x0600E03F RID: 57407 RVA: 0x005898F8 File Offset: 0x00587AF8
		public bool AddSlide(int duration, string imageMime, string imageExtension, Stream imageStream)
		{
			return this.AddSlide(duration, null, imageMime, imageExtension, imageStream, null, null, null);
		}

		// Token: 0x0600E040 RID: 57408 RVA: 0x00589914 File Offset: 0x00587B14
		private void InitializeLayoutRegions(SPMobileMessageSlideMmsBuilder.SlideLayouts layoutType, SPMobileMessageSlideMmsBuilder.RegionPartitions partition)
		{
			SPMobileMessageMmsPresentation.RootLayout targetScreen = base.Message.Presentation.TargetScreen;
			SPMobileMessageMmsPresentation.LayoutRegion layoutRegion = new SPMobileMessageMmsPresentation.LayoutRegion
			{
				Id = "image",
				Left = 0,
				Top = 0,
				Width = targetScreen.Width,
				Height = targetScreen.Height
			};
			SPMobileMessageMmsPresentation.LayoutRegion layoutRegion2 = new SPMobileMessageMmsPresentation.LayoutRegion
			{
				Id = "text",
				Left = 0,
				Top = 0,
				Width = targetScreen.Width,
				Height = targetScreen.Height
			};
			double num;
			switch (partition)
			{
			default:
				num = 0.618;
				break;
			case SPMobileMessageSlideMmsBuilder.RegionPartitions.HalfPartition:
				num = 0.5;
				break;
			case SPMobileMessageSlideMmsBuilder.RegionPartitions.InverseGoldenPartition:
				num = 0.382;
				break;
			case SPMobileMessageSlideMmsBuilder.RegionPartitions.NoPartition:
				num = 1.0;
				break;
			}
			int num2 = (int)((double)targetScreen.Width * num);
			int num3 = (int)((double)targetScreen.Height * num);
			switch (layoutType)
			{
			default:
				layoutRegion.Height = num3;
				layoutRegion2.Top = num3;
				layoutRegion2.Height = targetScreen.Height - num3;
				break;
			case SPMobileMessageSlideMmsBuilder.SlideLayouts.TextTopImageBottom:
				layoutRegion2.Height = num3;
				layoutRegion.Top = num3;
				layoutRegion.Height = targetScreen.Height - num3;
				break;
			case SPMobileMessageSlideMmsBuilder.SlideLayouts.ImageLeftTextRight:
				layoutRegion.Width = num2;
				layoutRegion2.Left = num2;
				layoutRegion2.Width = targetScreen.Width - num2;
				break;
			case SPMobileMessageSlideMmsBuilder.SlideLayouts.TextLeftImageRight:
				layoutRegion2.Width = num2;
				layoutRegion.Left = num2;
				layoutRegion.Width = targetScreen.Width - num2;
				break;
			case SPMobileMessageSlideMmsBuilder.SlideLayouts.TextOnly:
			case SPMobileMessageSlideMmsBuilder.SlideLayouts.ImageOnly:
				break;
			}
			base.Message.Presentation.LayoutRegions.Clear();
			if (layoutType != SPMobileMessageSlideMmsBuilder.SlideLayouts.ImageOnly)
			{
				base.Message.Presentation.LayoutRegions.Add(layoutRegion2);
			}
			if (layoutType != SPMobileMessageSlideMmsBuilder.SlideLayouts.TextOnly)
			{
				base.Message.Presentation.LayoutRegions.Add(layoutRegion);
			}
		}

		// Token: 0x04008D02 RID: 36098
		private const string ImageRegionName = "image";

		// Token: 0x04008D03 RID: 36099
		private const string TextRegionName = "text";

		// Token: 0x04008D04 RID: 36100
		private const int DefaultScreenWidth = 120;

		// Token: 0x04008D05 RID: 36101
		private const int DefaultScreenHeight = 120;

		// Token: 0x04008D06 RID: 36102
		private const string DefaultBackgroundColor = null;

		// Token: 0x02001566 RID: 5478
		public enum SlideLayouts
		{
			// Token: 0x04008D08 RID: 36104
			ImageTopTextBottom,
			// Token: 0x04008D09 RID: 36105
			TextTopImageBottom,
			// Token: 0x04008D0A RID: 36106
			ImageLeftTextRight,
			// Token: 0x04008D0B RID: 36107
			TextLeftImageRight,
			// Token: 0x04008D0C RID: 36108
			TextOnly,
			// Token: 0x04008D0D RID: 36109
			ImageOnly
		}

		// Token: 0x02001567 RID: 5479
		public enum RegionPartitions
		{
			// Token: 0x04008D0F RID: 36111
			GoldenPartition,
			// Token: 0x04008D10 RID: 36112
			HalfPartition,
			// Token: 0x04008D11 RID: 36113
			InverseGoldenPartition,
			// Token: 0x04008D12 RID: 36114
			NoPartition
		}
	}
}
