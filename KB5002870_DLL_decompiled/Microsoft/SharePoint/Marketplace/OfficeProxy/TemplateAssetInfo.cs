using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class TemplateAssetInfo : AssetInfo
{
	public string Description { get; set; }

	public TrustLevel TrustLevel { get; set; }

	public DateTime LastModified { get; set; }

	public DateTime Created { get; set; }

	public string ThumbnailImageUrl { get; set; }

	public string FirstScreenshotUrl { get; set; }

	public long Size { get; set; }

	public int TotalDownloads { get; set; }

	public int Rating { get; set; }

	public double FiveStarRating => (double)Rating / 20.0;

	public int TotalRatingVotes { get; set; }

	public string ProviderName { get; set; }

	public string ProviderUrl { get; set; }

	public string EULA { get; set; }

	public SupportLevel SupportLevel { get; set; }

	public string Price { get; set; }

	public string PriceValue { get; set; }

	public int PriceType { get; set; }

	public string PriceContract { get; set; }

	public int PriceModel { get; set; }

	public string PricePromotion { get; set; }

	public string PricePercentOff { get; set; }

	public string FullDescription { get; set; }

	public string Version { get; set; }

	public Guid ProductId { get; set; }

	public int Trial { get; set; }

	public int TrialUsers { get; set; }

	public int TrialLength { get; set; }

	public int State { get; set; }

	public bool Tax { get; set; }

	public bool IsSupportedMarket { get; set; }

	public string Permissions { get; set; }

	public string VideoUrl { get; set; }

	public List<string> ImageUrls { get; set; }

	public string SupportUrl { get; set; }

	public List<CategoryAssetInfo> Categories { get; set; }

	public int SubType { get; set; }

	public string SiteLicensePrice { get; set; }

	public string Prerequisites { get; set; }

	public string UnsafeVersion { get; set; }

	public string FingerprintString { get; set; }

	public int SiteLicenseSeats { get; set; }

	public string PrivacyUrl { get; set; }

	public ReadOnlyCollection<int> SupportedLocales { get; private set; }

	public TemplateAssetInfo()
	{
	}

	public TemplateAssetInfo(XElement element)
		: base(element)
	{
		string text = null;
		long result = 0L;
		int result2 = 0;
		Guid result3 = Guid.Empty;
		DateTime result4 = DateTime.MinValue;
		Description = (string)element.Attribute(OfficeProxy.OfficeNamespace + "desc");
		string s = (string)element.Attribute(OfficeProxy.OfficeNamespace + "tl");
		TrustLevel = (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2) ? ((TrustLevel)result2) : TrustLevel.CommunityNew);
		text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "lmod");
		LastModified = (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out result4) ? result4 : DateTime.MinValue);
		text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "cdate");
		Created = (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out result4) ? result4 : DateTime.MinValue);
		ThumbnailImageUrl = (string)element.Attribute(OfficeProxy.OfficeNamespace + "icon");
		FirstScreenshotUrl = (string)element.Attribute(OfficeProxy.OfficeNamespace + "iurl");
		text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "size");
		Size = (long.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out result) ? result : 0);
		text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "dls");
		TotalDownloads = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2) ? result2 : 0);
		text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "rat");
		Rating = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2) ? result2 : 0);
		text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "votes");
		TotalRatingVotes = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2) ? result2 : 0);
		ProviderName = (string)element.Attribute(OfficeProxy.OfficeNamespace + "prov");
		ProviderUrl = (string)element.Attribute(OfficeProxy.OfficeNamespace + "provurl");
		EULA = (string)element.Attribute(OfficeProxy.OfficeNamespace + "eulaurl");
		PrivacyUrl = (string)element.Attribute(OfficeProxy.OfficeNamespace + "privurl");
		string s2 = (string)element.Attribute(OfficeProxy.OfficeNamespace + "suplvl");
		SupportLevel = (int.TryParse(s2, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2) ? ((SupportLevel)result2) : SupportLevel.NoSupport);
		FullDescription = (string)element.Attribute(OfficeProxy.OfficeNamespace + "ldesc");
		Version = (string)element.Attribute(OfficeProxy.OfficeNamespace + "ver");
		if (string.IsNullOrEmpty(Version))
		{
			Version = "0.0.0.0";
		}
		text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "pid");
		ProductId = (Guid.TryParse(text, out result3) ? result3 : Guid.Empty);
		text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "trlt");
		Trial = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2) ? result2 : 0);
		text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "trlu");
		TrialUsers = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2) ? result2 : 0);
		text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "trll");
		TrialLength = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2) ? result2 : 0);
		text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "state");
		State = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2) ? result2 : 0);
		Permissions = (string)element.Attribute(OfficeProxy.OfficeNamespace + "secnote");
		VideoUrl = (string)element.Attribute(OfficeProxy.OfficeNamespace + "vurl");
		SupportUrl = (string)element.Attribute(OfficeProxy.OfficeNamespace + "supurl");
		XElement xElement = element.Element(OfficeProxy.OfficeNamespace + "price");
		if (xElement != null)
		{
			Price = (string)xElement.Attribute(OfficeProxy.OfficeNamespace + "fop");
			PriceValue = (string)xElement.Attribute(OfficeProxy.OfficeNamespace + "pv");
			PricePromotion = (string)xElement.Attribute(OfficeProxy.OfficeNamespace + "fpp");
			PricePercentOff = (string)xElement.Attribute(OfficeProxy.OfficeNamespace + "foff");
			SiteLicensePrice = (string)xElement.Attribute(OfficeProxy.OfficeNamespace + "fsl");
			PriceContract = (string)xElement.Attribute(OfficeProxy.OfficeNamespace + "fpc");
			text = (string)xElement.Attribute(OfficeProxy.OfficeNamespace + "lt");
			PriceType = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2) ? result2 : 0);
			text = (string)xElement.Attribute(OfficeProxy.OfficeNamespace + "cmod");
			PriceModel = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2) ? result2 : 0);
			text = (string)xElement.Attribute(OfficeProxy.OfficeNamespace + "tax");
			result2 = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2) ? result2 : 0);
			Tax = result2 == 1;
			text = (string)xElement.Attribute(OfficeProxy.OfficeNamespace + "pmsupp");
			result2 = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2) ? result2 : 0);
			IsSupportedMarket = result2 == 1;
		}
		IEnumerable<string> source = from imageElement in element.Descendants(OfficeProxy.OfficeNamespace + "iurl")
			select (string)imageElement.Attribute(OfficeProxy.OfficeNamespace + "url");
		ImageUrls = new List<string>(source.Cast<string>());
		xElement = element.Element(OfficeProxy.OfficeNamespace + "tags");
		if (xElement != null)
		{
			IEnumerable<CategoryAssetInfo> source2 = from categoryElement in xElement.Descendants(OfficeProxy.OfficeNamespace + "tag")
				select new CategoryAssetInfo(categoryElement);
			Categories = new List<CategoryAssetInfo>(source2.Cast<CategoryAssetInfo>());
		}
		else
		{
			Categories = new List<CategoryAssetInfo>();
		}
		text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "appst");
		SubType = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2) ? result2 : 5);
		Prerequisites = (string)element.Attribute(OfficeProxy.OfficeNamespace + "prereq");
		UnsafeVersion = (string)element.Attribute(OfficeProxy.OfficeNamespace + "upv");
		FingerprintString = (string)element.Attribute(OfficeProxy.OfficeNamespace + "fp");
		xElement = element.Element(OfficeProxy.OfficeNamespace + "siteL");
		if (xElement != null)
		{
			text = (string)xElement.Attribute(OfficeProxy.OfficeNamespace + "seats");
			SiteLicenseSeats = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2) ? result2 : 0);
		}
		xElement = element.Element(OfficeProxy.OfficeNamespace + "langs");
		if (xElement == null)
		{
			return;
		}
		IEnumerable<string> source3 = from languageElement in xElement.Descendants(OfficeProxy.OfficeNamespace + "lang")
			select (string)languageElement.Attribute(OfficeProxy.OfficeNamespace + "name");
		List<string> list = new List<string>(source3.Cast<string>());
		List<int> list2 = new List<int>();
		foreach (string item in list)
		{
			try
			{
				list2.Add(CultureInfo.GetCultureInfo(item).LCID);
			}
			catch (CultureNotFoundException)
			{
				ULS.SendTraceTag(2486921u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Invalid culture found {0} on app {1}", item, ProductId);
			}
			catch (ArgumentNullException)
			{
				ULS.SendTraceTag(2486922u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Culture not found on app {0}", ProductId);
			}
		}
		SupportedLocales = new ReadOnlyCollection<int>(list2);
	}
}
