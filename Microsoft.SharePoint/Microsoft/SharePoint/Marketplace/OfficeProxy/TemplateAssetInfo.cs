using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CC5 RID: 7365
	internal class TemplateAssetInfo : AssetInfo
	{
		// Token: 0x17005897 RID: 22679
		// (get) Token: 0x060123B8 RID: 74680 RVA: 0x00701D5C File Offset: 0x006FFF5C
		// (set) Token: 0x060123B9 RID: 74681 RVA: 0x00701D64 File Offset: 0x006FFF64
		public string Description { get; set; }

		// Token: 0x17005898 RID: 22680
		// (get) Token: 0x060123BA RID: 74682 RVA: 0x00701D6D File Offset: 0x006FFF6D
		// (set) Token: 0x060123BB RID: 74683 RVA: 0x00701D75 File Offset: 0x006FFF75
		public TrustLevel TrustLevel { get; set; }

		// Token: 0x17005899 RID: 22681
		// (get) Token: 0x060123BC RID: 74684 RVA: 0x00701D7E File Offset: 0x006FFF7E
		// (set) Token: 0x060123BD RID: 74685 RVA: 0x00701D86 File Offset: 0x006FFF86
		public DateTime LastModified { get; set; }

		// Token: 0x1700589A RID: 22682
		// (get) Token: 0x060123BE RID: 74686 RVA: 0x00701D8F File Offset: 0x006FFF8F
		// (set) Token: 0x060123BF RID: 74687 RVA: 0x00701D97 File Offset: 0x006FFF97
		public DateTime Created { get; set; }

		// Token: 0x1700589B RID: 22683
		// (get) Token: 0x060123C0 RID: 74688 RVA: 0x00701DA0 File Offset: 0x006FFFA0
		// (set) Token: 0x060123C1 RID: 74689 RVA: 0x00701DA8 File Offset: 0x006FFFA8
		public string ThumbnailImageUrl { get; set; }

		// Token: 0x1700589C RID: 22684
		// (get) Token: 0x060123C2 RID: 74690 RVA: 0x00701DB1 File Offset: 0x006FFFB1
		// (set) Token: 0x060123C3 RID: 74691 RVA: 0x00701DB9 File Offset: 0x006FFFB9
		public string FirstScreenshotUrl { get; set; }

		// Token: 0x1700589D RID: 22685
		// (get) Token: 0x060123C4 RID: 74692 RVA: 0x00701DC2 File Offset: 0x006FFFC2
		// (set) Token: 0x060123C5 RID: 74693 RVA: 0x00701DCA File Offset: 0x006FFFCA
		public long Size { get; set; }

		// Token: 0x1700589E RID: 22686
		// (get) Token: 0x060123C6 RID: 74694 RVA: 0x00701DD3 File Offset: 0x006FFFD3
		// (set) Token: 0x060123C7 RID: 74695 RVA: 0x00701DDB File Offset: 0x006FFFDB
		public int TotalDownloads { get; set; }

		// Token: 0x1700589F RID: 22687
		// (get) Token: 0x060123C8 RID: 74696 RVA: 0x00701DE4 File Offset: 0x006FFFE4
		// (set) Token: 0x060123C9 RID: 74697 RVA: 0x00701DEC File Offset: 0x006FFFEC
		public int Rating { get; set; }

		// Token: 0x170058A0 RID: 22688
		// (get) Token: 0x060123CA RID: 74698 RVA: 0x00701DF5 File Offset: 0x006FFFF5
		public double FiveStarRating
		{
			get
			{
				return (double)this.Rating / 20.0;
			}
		}

		// Token: 0x170058A1 RID: 22689
		// (get) Token: 0x060123CB RID: 74699 RVA: 0x00701E08 File Offset: 0x00700008
		// (set) Token: 0x060123CC RID: 74700 RVA: 0x00701E10 File Offset: 0x00700010
		public int TotalRatingVotes { get; set; }

		// Token: 0x170058A2 RID: 22690
		// (get) Token: 0x060123CD RID: 74701 RVA: 0x00701E19 File Offset: 0x00700019
		// (set) Token: 0x060123CE RID: 74702 RVA: 0x00701E21 File Offset: 0x00700021
		public string ProviderName { get; set; }

		// Token: 0x170058A3 RID: 22691
		// (get) Token: 0x060123CF RID: 74703 RVA: 0x00701E2A File Offset: 0x0070002A
		// (set) Token: 0x060123D0 RID: 74704 RVA: 0x00701E32 File Offset: 0x00700032
		public string ProviderUrl { get; set; }

		// Token: 0x170058A4 RID: 22692
		// (get) Token: 0x060123D1 RID: 74705 RVA: 0x00701E3B File Offset: 0x0070003B
		// (set) Token: 0x060123D2 RID: 74706 RVA: 0x00701E43 File Offset: 0x00700043
		public string EULA { get; set; }

		// Token: 0x170058A5 RID: 22693
		// (get) Token: 0x060123D3 RID: 74707 RVA: 0x00701E4C File Offset: 0x0070004C
		// (set) Token: 0x060123D4 RID: 74708 RVA: 0x00701E54 File Offset: 0x00700054
		public SupportLevel SupportLevel { get; set; }

		// Token: 0x170058A6 RID: 22694
		// (get) Token: 0x060123D5 RID: 74709 RVA: 0x00701E5D File Offset: 0x0070005D
		// (set) Token: 0x060123D6 RID: 74710 RVA: 0x00701E65 File Offset: 0x00700065
		public string Price { get; set; }

		// Token: 0x170058A7 RID: 22695
		// (get) Token: 0x060123D7 RID: 74711 RVA: 0x00701E6E File Offset: 0x0070006E
		// (set) Token: 0x060123D8 RID: 74712 RVA: 0x00701E76 File Offset: 0x00700076
		public string PriceValue { get; set; }

		// Token: 0x170058A8 RID: 22696
		// (get) Token: 0x060123D9 RID: 74713 RVA: 0x00701E7F File Offset: 0x0070007F
		// (set) Token: 0x060123DA RID: 74714 RVA: 0x00701E87 File Offset: 0x00700087
		public int PriceType { get; set; }

		// Token: 0x170058A9 RID: 22697
		// (get) Token: 0x060123DB RID: 74715 RVA: 0x00701E90 File Offset: 0x00700090
		// (set) Token: 0x060123DC RID: 74716 RVA: 0x00701E98 File Offset: 0x00700098
		public string PriceContract { get; set; }

		// Token: 0x170058AA RID: 22698
		// (get) Token: 0x060123DD RID: 74717 RVA: 0x00701EA1 File Offset: 0x007000A1
		// (set) Token: 0x060123DE RID: 74718 RVA: 0x00701EA9 File Offset: 0x007000A9
		public int PriceModel { get; set; }

		// Token: 0x170058AB RID: 22699
		// (get) Token: 0x060123DF RID: 74719 RVA: 0x00701EB2 File Offset: 0x007000B2
		// (set) Token: 0x060123E0 RID: 74720 RVA: 0x00701EBA File Offset: 0x007000BA
		public string PricePromotion { get; set; }

		// Token: 0x170058AC RID: 22700
		// (get) Token: 0x060123E1 RID: 74721 RVA: 0x00701EC3 File Offset: 0x007000C3
		// (set) Token: 0x060123E2 RID: 74722 RVA: 0x00701ECB File Offset: 0x007000CB
		public string PricePercentOff { get; set; }

		// Token: 0x170058AD RID: 22701
		// (get) Token: 0x060123E3 RID: 74723 RVA: 0x00701ED4 File Offset: 0x007000D4
		// (set) Token: 0x060123E4 RID: 74724 RVA: 0x00701EDC File Offset: 0x007000DC
		public string FullDescription { get; set; }

		// Token: 0x170058AE RID: 22702
		// (get) Token: 0x060123E5 RID: 74725 RVA: 0x00701EE5 File Offset: 0x007000E5
		// (set) Token: 0x060123E6 RID: 74726 RVA: 0x00701EED File Offset: 0x007000ED
		public string Version { get; set; }

		// Token: 0x170058AF RID: 22703
		// (get) Token: 0x060123E7 RID: 74727 RVA: 0x00701EF6 File Offset: 0x007000F6
		// (set) Token: 0x060123E8 RID: 74728 RVA: 0x00701EFE File Offset: 0x007000FE
		public Guid ProductId { get; set; }

		// Token: 0x170058B0 RID: 22704
		// (get) Token: 0x060123E9 RID: 74729 RVA: 0x00701F07 File Offset: 0x00700107
		// (set) Token: 0x060123EA RID: 74730 RVA: 0x00701F0F File Offset: 0x0070010F
		public int Trial { get; set; }

		// Token: 0x170058B1 RID: 22705
		// (get) Token: 0x060123EB RID: 74731 RVA: 0x00701F18 File Offset: 0x00700118
		// (set) Token: 0x060123EC RID: 74732 RVA: 0x00701F20 File Offset: 0x00700120
		public int TrialUsers { get; set; }

		// Token: 0x170058B2 RID: 22706
		// (get) Token: 0x060123ED RID: 74733 RVA: 0x00701F29 File Offset: 0x00700129
		// (set) Token: 0x060123EE RID: 74734 RVA: 0x00701F31 File Offset: 0x00700131
		public int TrialLength { get; set; }

		// Token: 0x170058B3 RID: 22707
		// (get) Token: 0x060123EF RID: 74735 RVA: 0x00701F3A File Offset: 0x0070013A
		// (set) Token: 0x060123F0 RID: 74736 RVA: 0x00701F42 File Offset: 0x00700142
		public int State { get; set; }

		// Token: 0x170058B4 RID: 22708
		// (get) Token: 0x060123F1 RID: 74737 RVA: 0x00701F4B File Offset: 0x0070014B
		// (set) Token: 0x060123F2 RID: 74738 RVA: 0x00701F53 File Offset: 0x00700153
		public bool Tax { get; set; }

		// Token: 0x170058B5 RID: 22709
		// (get) Token: 0x060123F3 RID: 74739 RVA: 0x00701F5C File Offset: 0x0070015C
		// (set) Token: 0x060123F4 RID: 74740 RVA: 0x00701F64 File Offset: 0x00700164
		public bool IsSupportedMarket { get; set; }

		// Token: 0x170058B6 RID: 22710
		// (get) Token: 0x060123F5 RID: 74741 RVA: 0x00701F6D File Offset: 0x0070016D
		// (set) Token: 0x060123F6 RID: 74742 RVA: 0x00701F75 File Offset: 0x00700175
		public string Permissions { get; set; }

		// Token: 0x170058B7 RID: 22711
		// (get) Token: 0x060123F7 RID: 74743 RVA: 0x00701F7E File Offset: 0x0070017E
		// (set) Token: 0x060123F8 RID: 74744 RVA: 0x00701F86 File Offset: 0x00700186
		public string VideoUrl { get; set; }

		// Token: 0x170058B8 RID: 22712
		// (get) Token: 0x060123F9 RID: 74745 RVA: 0x00701F8F File Offset: 0x0070018F
		// (set) Token: 0x060123FA RID: 74746 RVA: 0x00701F97 File Offset: 0x00700197
		public List<string> ImageUrls { get; set; }

		// Token: 0x170058B9 RID: 22713
		// (get) Token: 0x060123FB RID: 74747 RVA: 0x00701FA0 File Offset: 0x007001A0
		// (set) Token: 0x060123FC RID: 74748 RVA: 0x00701FA8 File Offset: 0x007001A8
		public string SupportUrl { get; set; }

		// Token: 0x170058BA RID: 22714
		// (get) Token: 0x060123FD RID: 74749 RVA: 0x00701FB1 File Offset: 0x007001B1
		// (set) Token: 0x060123FE RID: 74750 RVA: 0x00701FB9 File Offset: 0x007001B9
		public List<CategoryAssetInfo> Categories { get; set; }

		// Token: 0x170058BB RID: 22715
		// (get) Token: 0x060123FF RID: 74751 RVA: 0x00701FC2 File Offset: 0x007001C2
		// (set) Token: 0x06012400 RID: 74752 RVA: 0x00701FCA File Offset: 0x007001CA
		public int SubType { get; set; }

		// Token: 0x170058BC RID: 22716
		// (get) Token: 0x06012401 RID: 74753 RVA: 0x00701FD3 File Offset: 0x007001D3
		// (set) Token: 0x06012402 RID: 74754 RVA: 0x00701FDB File Offset: 0x007001DB
		public string SiteLicensePrice { get; set; }

		// Token: 0x170058BD RID: 22717
		// (get) Token: 0x06012403 RID: 74755 RVA: 0x00701FE4 File Offset: 0x007001E4
		// (set) Token: 0x06012404 RID: 74756 RVA: 0x00701FEC File Offset: 0x007001EC
		public string Prerequisites { get; set; }

		// Token: 0x170058BE RID: 22718
		// (get) Token: 0x06012405 RID: 74757 RVA: 0x00701FF5 File Offset: 0x007001F5
		// (set) Token: 0x06012406 RID: 74758 RVA: 0x00701FFD File Offset: 0x007001FD
		public string UnsafeVersion { get; set; }

		// Token: 0x170058BF RID: 22719
		// (get) Token: 0x06012407 RID: 74759 RVA: 0x00702006 File Offset: 0x00700206
		// (set) Token: 0x06012408 RID: 74760 RVA: 0x0070200E File Offset: 0x0070020E
		public string FingerprintString { get; set; }

		// Token: 0x170058C0 RID: 22720
		// (get) Token: 0x06012409 RID: 74761 RVA: 0x00702017 File Offset: 0x00700217
		// (set) Token: 0x0601240A RID: 74762 RVA: 0x0070201F File Offset: 0x0070021F
		public int SiteLicenseSeats { get; set; }

		// Token: 0x170058C1 RID: 22721
		// (get) Token: 0x0601240B RID: 74763 RVA: 0x00702028 File Offset: 0x00700228
		// (set) Token: 0x0601240C RID: 74764 RVA: 0x00702030 File Offset: 0x00700230
		public string PrivacyUrl { get; set; }

		// Token: 0x170058C2 RID: 22722
		// (get) Token: 0x0601240D RID: 74765 RVA: 0x00702039 File Offset: 0x00700239
		// (set) Token: 0x0601240E RID: 74766 RVA: 0x00702041 File Offset: 0x00700241
		public ReadOnlyCollection<int> SupportedLocales { get; private set; }

		// Token: 0x0601240F RID: 74767 RVA: 0x0070204A File Offset: 0x0070024A
		public TemplateAssetInfo()
		{
		}

		// Token: 0x06012410 RID: 74768 RVA: 0x00702094 File Offset: 0x00700294
		public TemplateAssetInfo(XElement element)
			: base(element)
		{
			long num = 0L;
			int num2 = 0;
			Guid empty = Guid.Empty;
			DateTime minValue = DateTime.MinValue;
			this.Description = (string)element.Attribute(OfficeProxy.OfficeNamespace + "desc");
			string text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "tl");
			this.TrustLevel = (TrustLevel)(int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2) ? num2 : 3);
			string text2 = (string)element.Attribute(OfficeProxy.OfficeNamespace + "lmod");
			this.LastModified = (DateTime.TryParse(text2, CultureInfo.InvariantCulture, DateTimeStyles.None, out minValue) ? minValue : DateTime.MinValue);
			text2 = (string)element.Attribute(OfficeProxy.OfficeNamespace + "cdate");
			this.Created = (DateTime.TryParse(text2, CultureInfo.InvariantCulture, DateTimeStyles.None, out minValue) ? minValue : DateTime.MinValue);
			this.ThumbnailImageUrl = (string)element.Attribute(OfficeProxy.OfficeNamespace + "icon");
			this.FirstScreenshotUrl = (string)element.Attribute(OfficeProxy.OfficeNamespace + "iurl");
			text2 = (string)element.Attribute(OfficeProxy.OfficeNamespace + "size");
			this.Size = (long.TryParse(text2, NumberStyles.Number, CultureInfo.InvariantCulture, out num) ? num : 0L);
			text2 = (string)element.Attribute(OfficeProxy.OfficeNamespace + "dls");
			this.TotalDownloads = (int.TryParse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2) ? num2 : 0);
			text2 = (string)element.Attribute(OfficeProxy.OfficeNamespace + "rat");
			this.Rating = (int.TryParse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2) ? num2 : 0);
			text2 = (string)element.Attribute(OfficeProxy.OfficeNamespace + "votes");
			this.TotalRatingVotes = (int.TryParse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2) ? num2 : 0);
			this.ProviderName = (string)element.Attribute(OfficeProxy.OfficeNamespace + "prov");
			this.ProviderUrl = (string)element.Attribute(OfficeProxy.OfficeNamespace + "provurl");
			this.EULA = (string)element.Attribute(OfficeProxy.OfficeNamespace + "eulaurl");
			this.PrivacyUrl = (string)element.Attribute(OfficeProxy.OfficeNamespace + "privurl");
			string text3 = (string)element.Attribute(OfficeProxy.OfficeNamespace + "suplvl");
			this.SupportLevel = (SupportLevel)(int.TryParse(text3, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2) ? num2 : 200);
			this.FullDescription = (string)element.Attribute(OfficeProxy.OfficeNamespace + "ldesc");
			this.Version = (string)element.Attribute(OfficeProxy.OfficeNamespace + "ver");
			if (string.IsNullOrEmpty(this.Version))
			{
				this.Version = "0.0.0.0";
			}
			text2 = (string)element.Attribute(OfficeProxy.OfficeNamespace + "pid");
			this.ProductId = (Guid.TryParse(text2, out empty) ? empty : Guid.Empty);
			text2 = (string)element.Attribute(OfficeProxy.OfficeNamespace + "trlt");
			this.Trial = (int.TryParse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2) ? num2 : 0);
			text2 = (string)element.Attribute(OfficeProxy.OfficeNamespace + "trlu");
			this.TrialUsers = (int.TryParse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2) ? num2 : 0);
			text2 = (string)element.Attribute(OfficeProxy.OfficeNamespace + "trll");
			this.TrialLength = (int.TryParse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2) ? num2 : 0);
			text2 = (string)element.Attribute(OfficeProxy.OfficeNamespace + "state");
			this.State = (int.TryParse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2) ? num2 : 0);
			this.Permissions = (string)element.Attribute(OfficeProxy.OfficeNamespace + "secnote");
			this.VideoUrl = (string)element.Attribute(OfficeProxy.OfficeNamespace + "vurl");
			this.SupportUrl = (string)element.Attribute(OfficeProxy.OfficeNamespace + "supurl");
			XElement xelement = element.Element(OfficeProxy.OfficeNamespace + "price");
			if (xelement != null)
			{
				this.Price = (string)xelement.Attribute(OfficeProxy.OfficeNamespace + "fop");
				this.PriceValue = (string)xelement.Attribute(OfficeProxy.OfficeNamespace + "pv");
				this.PricePromotion = (string)xelement.Attribute(OfficeProxy.OfficeNamespace + "fpp");
				this.PricePercentOff = (string)xelement.Attribute(OfficeProxy.OfficeNamespace + "foff");
				this.SiteLicensePrice = (string)xelement.Attribute(OfficeProxy.OfficeNamespace + "fsl");
				this.PriceContract = (string)xelement.Attribute(OfficeProxy.OfficeNamespace + "fpc");
				text2 = (string)xelement.Attribute(OfficeProxy.OfficeNamespace + "lt");
				this.PriceType = (int.TryParse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2) ? num2 : 0);
				text2 = (string)xelement.Attribute(OfficeProxy.OfficeNamespace + "cmod");
				this.PriceModel = (int.TryParse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2) ? num2 : 0);
				text2 = (string)xelement.Attribute(OfficeProxy.OfficeNamespace + "tax");
				num2 = (int.TryParse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2) ? num2 : 0);
				this.Tax = num2 == 1;
				text2 = (string)xelement.Attribute(OfficeProxy.OfficeNamespace + "pmsupp");
				num2 = (int.TryParse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2) ? num2 : 0);
				this.IsSupportedMarket = num2 == 1;
			}
			IEnumerable<string> enumerable = from imageElement in element.Descendants(OfficeProxy.OfficeNamespace + "iurl")
				select (string)imageElement.Attribute(OfficeProxy.OfficeNamespace + "url");
			this.ImageUrls = new List<string>(enumerable.Cast<string>());
			xelement = element.Element(OfficeProxy.OfficeNamespace + "tags");
			if (xelement != null)
			{
				IEnumerable<CategoryAssetInfo> enumerable2 = from categoryElement in xelement.Descendants(OfficeProxy.OfficeNamespace + "tag")
					select new CategoryAssetInfo(categoryElement);
				this.Categories = new List<CategoryAssetInfo>(enumerable2.Cast<CategoryAssetInfo>());
			}
			else
			{
				this.Categories = new List<CategoryAssetInfo>();
			}
			text2 = (string)element.Attribute(OfficeProxy.OfficeNamespace + "appst");
			this.SubType = (int.TryParse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2) ? num2 : 5);
			this.Prerequisites = (string)element.Attribute(OfficeProxy.OfficeNamespace + "prereq");
			this.UnsafeVersion = (string)element.Attribute(OfficeProxy.OfficeNamespace + "upv");
			this.FingerprintString = (string)element.Attribute(OfficeProxy.OfficeNamespace + "fp");
			xelement = element.Element(OfficeProxy.OfficeNamespace + "siteL");
			if (xelement != null)
			{
				text2 = (string)xelement.Attribute(OfficeProxy.OfficeNamespace + "seats");
				this.SiteLicenseSeats = (int.TryParse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2) ? num2 : 0);
			}
			xelement = element.Element(OfficeProxy.OfficeNamespace + "langs");
			if (xelement != null)
			{
				IEnumerable<string> enumerable3 = from languageElement in xelement.Descendants(OfficeProxy.OfficeNamespace + "lang")
					select (string)languageElement.Attribute(OfficeProxy.OfficeNamespace + "name");
				List<string> list = new List<string>(enumerable3.Cast<string>());
				List<int> list2 = new List<int>();
				foreach (string text4 in list)
				{
					try
					{
						list2.Add(CultureInfo.GetCultureInfo(text4).LCID);
					}
					catch (CultureNotFoundException)
					{
						ULS.SendTraceTag(2486921U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Invalid culture found {0} on app {1}", new object[] { text4, this.ProductId });
					}
					catch (ArgumentNullException)
					{
						ULS.SendTraceTag(2486922U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Culture not found on app {0}", new object[] { this.ProductId });
					}
				}
				this.SupportedLocales = new ReadOnlyCollection<int>(list2);
			}
		}
	}
}
