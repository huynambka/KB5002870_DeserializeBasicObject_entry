using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x0200156D RID: 5485
	public class SPMobileMessageMmsPresentation
	{
		// Token: 0x170044A8 RID: 17576
		// (get) Token: 0x0600E071 RID: 57457 RVA: 0x0058A3C3 File Offset: 0x005885C3
		public Dictionary<string, string> MetaData
		{
			get
			{
				return this.m_MetaData;
			}
		}

		// Token: 0x170044A9 RID: 17577
		// (get) Token: 0x0600E072 RID: 57458 RVA: 0x0058A3CB File Offset: 0x005885CB
		// (set) Token: 0x0600E073 RID: 57459 RVA: 0x0058A3D3 File Offset: 0x005885D3
		public SPMobileMessageMmsPresentation.RootLayout TargetScreen
		{
			get
			{
				return this.m_RootLayout;
			}
			set
			{
				this.m_RootLayout = value;
			}
		}

		// Token: 0x170044AA RID: 17578
		// (get) Token: 0x0600E074 RID: 57460 RVA: 0x0058A3DC File Offset: 0x005885DC
		public List<SPMobileMessageMmsPresentation.LayoutRegion> LayoutRegions
		{
			get
			{
				return this.m_Regions;
			}
		}

		// Token: 0x170044AB RID: 17579
		// (get) Token: 0x0600E075 RID: 57461 RVA: 0x0058A3E4 File Offset: 0x005885E4
		public List<SPMobileMessageMmsPresentation.Slide> Slides
		{
			get
			{
				return this.m_Slides;
			}
		}

		// Token: 0x0600E077 RID: 57463 RVA: 0x0058A418 File Offset: 0x00588618
		public virtual void BuildXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentException("Null XmlWriter object!");
			}
			writer.WriteStartElement("mmsSlides");
			writer.WriteStartElement("head");
			this.WriteMetaDataSegment(writer);
			writer.WriteStartElement("layout");
			this.m_RootLayout.BuildXml(writer);
			foreach (SPMobileMessageMmsPresentation.LayoutRegion layoutRegion in this.m_Regions)
			{
				layoutRegion.BuildXml(writer);
			}
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteStartElement("body");
			foreach (SPMobileMessageMmsPresentation.Slide slide in this.m_Slides)
			{
				slide.BuildXml(writer);
			}
			writer.WriteEndElement();
			writer.WriteEndElement();
		}

		// Token: 0x0600E078 RID: 57464 RVA: 0x0058A514 File Offset: 0x00588714
		private void WriteMetaDataSegment(XmlWriter writer)
		{
			if (this.m_MetaData.Count > 0)
			{
				foreach (KeyValuePair<string, string> keyValuePair in this.m_MetaData)
				{
					writer.WriteStartElement("meta");
					writer.WriteAttributeString("name", keyValuePair.Key);
					writer.WriteAttributeString("content", keyValuePair.Value);
					writer.WriteEndElement();
				}
			}
		}

		// Token: 0x0600E079 RID: 57465 RVA: 0x0058A5A4 File Offset: 0x005887A4
		internal bool Validate(List<SPMobileMessageContentPart> parts)
		{
			if (this.m_RootLayout == null || this.m_Regions.Count == 0)
			{
				return false;
			}
			if (this.m_Slides.Count == 0)
			{
				return false;
			}
			foreach (SPMobileMessageMmsPresentation.Slide slide in this.m_Slides)
			{
				if (!this.ValidateRegionReference(slide.ImageProperties) || !this.ValidateContentReference(slide.ImageProperties, parts) || !this.ValidateRegionReference(slide.TextProperties) || !this.ValidateContentReference(slide.TextProperties, parts) || !this.ValidateContentReference(slide.AudioProperties, parts))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600E07A RID: 57466 RVA: 0x0058A690 File Offset: 0x00588890
		private bool ValidateRegionReference(Dictionary<string, string> properties)
		{
			if (properties.ContainsKey("region"))
			{
				if (this.m_Regions.Exists((SPMobileMessageMmsPresentation.LayoutRegion region) => region.Id == properties["region"]))
				{
					return true;
				}
			}
			return properties.Count == 0;
		}

		// Token: 0x0600E07B RID: 57467 RVA: 0x0058A714 File Offset: 0x00588914
		private bool ValidateContentReference(Dictionary<string, string> properties, List<SPMobileMessageContentPart> parts)
		{
			if (properties.ContainsKey("src"))
			{
				if (parts.Exists((SPMobileMessageContentPart part) => part.Id == properties["src"]))
				{
					return true;
				}
			}
			return properties.Count == 0;
		}

		// Token: 0x04008D2B RID: 36139
		internal const long FixedSize = 1000L;

		// Token: 0x04008D2C RID: 36140
		internal const long PerContentPartSize = 100L;

		// Token: 0x04008D2D RID: 36141
		private Dictionary<string, string> m_MetaData = new Dictionary<string, string>();

		// Token: 0x04008D2E RID: 36142
		private SPMobileMessageMmsPresentation.RootLayout m_RootLayout;

		// Token: 0x04008D2F RID: 36143
		private List<SPMobileMessageMmsPresentation.LayoutRegion> m_Regions = new List<SPMobileMessageMmsPresentation.LayoutRegion>();

		// Token: 0x04008D30 RID: 36144
		private List<SPMobileMessageMmsPresentation.Slide> m_Slides = new List<SPMobileMessageMmsPresentation.Slide>();

		// Token: 0x0200156E RID: 5486
		public class RootLayout
		{
			// Token: 0x0600E07C RID: 57468 RVA: 0x0058A76B File Offset: 0x0058896B
			public RootLayout(int width, int height, string color)
			{
				this.Width = width;
				this.Height = height;
				this.BackgroundColor = color;
			}

			// Token: 0x0600E07D RID: 57469 RVA: 0x0058A788 File Offset: 0x00588988
			public virtual void BuildXml(XmlWriter writer)
			{
				if (writer == null)
				{
					throw new ArgumentException("Null XmlWriter object!");
				}
				writer.WriteStartElement("root-layout");
				writer.WriteAttributeString("width", XmlConvert.ToString(this.Width));
				writer.WriteAttributeString("height", XmlConvert.ToString(this.Height));
				if (!string.IsNullOrEmpty(this.BackgroundColor))
				{
					writer.WriteAttributeString("background-color", this.BackgroundColor);
				}
				writer.WriteEndElement();
			}

			// Token: 0x04008D31 RID: 36145
			public int Width;

			// Token: 0x04008D32 RID: 36146
			public int Height;

			// Token: 0x04008D33 RID: 36147
			public string BackgroundColor;
		}

		// Token: 0x0200156F RID: 5487
		public class LayoutRegion
		{
			// Token: 0x0600E07E RID: 57470 RVA: 0x0058A800 File Offset: 0x00588A00
			public virtual void BuildXml(XmlWriter writer)
			{
				if (writer == null)
				{
					throw new ArgumentException("Null XmlWriter object!");
				}
				writer.WriteStartElement("region");
				writer.WriteAttributeString("id", this.Id);
				writer.WriteAttributeString("left", XmlConvert.ToString(this.Left));
				writer.WriteAttributeString("top", XmlConvert.ToString(this.Top));
				writer.WriteAttributeString("width", XmlConvert.ToString(this.Width));
				writer.WriteAttributeString("height", XmlConvert.ToString(this.Height));
				writer.WriteEndElement();
			}

			// Token: 0x04008D34 RID: 36148
			public string Id;

			// Token: 0x04008D35 RID: 36149
			public int Left;

			// Token: 0x04008D36 RID: 36150
			public int Top;

			// Token: 0x04008D37 RID: 36151
			public int Width;

			// Token: 0x04008D38 RID: 36152
			public int Height;
		}

		// Token: 0x02001570 RID: 5488
		public class Slide
		{
			// Token: 0x170044AC RID: 17580
			// (get) Token: 0x0600E080 RID: 57472 RVA: 0x0058A89D File Offset: 0x00588A9D
			public Dictionary<string, string> TextProperties
			{
				get
				{
					return this.m_TextProperties;
				}
			}

			// Token: 0x170044AD RID: 17581
			// (get) Token: 0x0600E081 RID: 57473 RVA: 0x0058A8A5 File Offset: 0x00588AA5
			public Dictionary<string, string> ImageProperties
			{
				get
				{
					return this.m_ImageProperties;
				}
			}

			// Token: 0x170044AE RID: 17582
			// (get) Token: 0x0600E082 RID: 57474 RVA: 0x0058A8AD File Offset: 0x00588AAD
			public Dictionary<string, string> AudioProperties
			{
				get
				{
					return this.m_AudioProperties;
				}
			}

			// Token: 0x0600E083 RID: 57475 RVA: 0x0058A8B8 File Offset: 0x00588AB8
			public Slide(int duration, string textSource, string textRegion, string imageSource, string imageRegion, string audioSource)
			{
				this.m_Duration = duration;
				if (!string.IsNullOrEmpty(audioSource))
				{
					this.m_AudioProperties.Add("src", audioSource);
				}
				if (!string.IsNullOrEmpty(imageSource) && !string.IsNullOrEmpty(imageRegion))
				{
					this.m_ImageProperties.Add("src", imageSource);
					this.m_ImageProperties.Add("region", imageRegion);
				}
				if (!string.IsNullOrEmpty(textSource) && !string.IsNullOrEmpty(textRegion))
				{
					this.m_TextProperties.Add("src", textSource);
					this.m_TextProperties.Add("region", textRegion);
				}
			}

			// Token: 0x0600E084 RID: 57476 RVA: 0x0058A978 File Offset: 0x00588B78
			public virtual void BuildXml(XmlWriter writer)
			{
				if (writer == null)
				{
					throw new ArgumentException("Null XmlWriter object!");
				}
				writer.WriteStartElement("par");
				string text = string.Format(CultureInfo.InvariantCulture, "{0}s", new object[] { XmlConvert.ToString(this.m_Duration) });
				writer.WriteAttributeString("dur", text);
				this.WriteRegionContentElement("img", this.m_ImageProperties, writer);
				this.WriteRegionContentElement("text", this.m_TextProperties, writer);
				this.WriteRegionContentElement("audio", this.m_AudioProperties, writer);
				writer.WriteEndElement();
			}

			// Token: 0x0600E085 RID: 57477 RVA: 0x0058AA0C File Offset: 0x00588C0C
			private void WriteRegionContentElement(string tag, Dictionary<string, string> properties, XmlWriter writer)
			{
				if (properties.Count > 0)
				{
					writer.WriteStartElement(tag);
					foreach (KeyValuePair<string, string> keyValuePair in properties)
					{
						writer.WriteAttributeString(keyValuePair.Key, keyValuePair.Value);
					}
					writer.WriteEndElement();
				}
			}

			// Token: 0x04008D39 RID: 36153
			public const string tagSource = "src";

			// Token: 0x04008D3A RID: 36154
			public const string tagRegion = "region";

			// Token: 0x04008D3B RID: 36155
			private int m_Duration;

			// Token: 0x04008D3C RID: 36156
			private Dictionary<string, string> m_ImageProperties = new Dictionary<string, string>();

			// Token: 0x04008D3D RID: 36157
			private Dictionary<string, string> m_TextProperties = new Dictionary<string, string>();

			// Token: 0x04008D3E RID: 36158
			private Dictionary<string, string> m_AudioProperties = new Dictionary<string, string>();
		}
	}
}
