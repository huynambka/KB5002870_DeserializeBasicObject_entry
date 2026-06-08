using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards.Indicators;

public static class BuiltinIndicators
{
	public enum IndicatorCode
	{
		ShapesJagged3Small,
		ShapesJagged3SmallCentered,
		ShapesJagged2Small,
		ShapesJagged2SmallCentered,
		Traffic2Medium,
		Traffic2MediumCentered,
		Traffic2Large,
		Traffic2LargeCentered,
		Traffic3Small,
		Traffic3SmallCentered,
		Traffic3Medium,
		Traffic3MediumCentered,
		Traffic3Large,
		Traffic3LargeCentered,
		Circles3Small,
		Circles3SmallCentered,
		TrafficHoriz3Small,
		TrafficHoriz3SmallCentered,
		TrafficHoriz3Medium,
		TrafficHoriz3MediumCentered,
		Shapes3Small,
		Shapes3SmallCentered,
		Shapes3Medium,
		Shapes3MediumCentered,
		Shapes3Large,
		Shapes3LargeCentered,
		CirclesSquared3Small,
		CirclesSquared3SmallCentered,
		CirclesSquared3Medium,
		CirclesSquared3MediumCentered,
		CirclesSquared3Large,
		CirclesSquared3LargeCentered,
		Cylinder3Small,
		Cylinder3SmallCentered,
		Thermometer3Small,
		Thermometer3SmallCentered,
		Thermometer5Medium,
		Thermometer5MediumCentered,
		Guage5Small,
		Guage5SmallCentered,
		GuageReverse5Small,
		GuageReverse5SmallCentered,
		Progress4Small,
		Progress4SmallCentered,
		Progress5Small,
		Progress5SmallCentered,
		Progress6Small,
		Progress6SmallCentered,
		Progress7Small,
		Progress7SmallCentered,
		Progress8Small,
		Progress8SmallCentered,
		Progress9Small,
		Progress9SmallCentered,
		Progress10Small,
		Progress10SmallCentered,
		Progress4Medium,
		Progress4MediumCentered,
		Progress5Medium,
		Progress5MediumCentered,
		Progress6Medium,
		Progress6MediumCentered,
		Progress7Medium,
		Progress7MediumCentered,
		Progress8Medium,
		Progress8MediumCentered,
		Progress9Medium,
		Progress9MediumCentered,
		Progress10Medium,
		Progress10MediumCentered,
		Progress4Large,
		Progress4LargeCentered,
		Progress5Large,
		Progress5LargeCentered,
		Progress6Large,
		Progress6LargeCentered,
		Progress7Large,
		Progress7LargeCentered,
		Progress8Large,
		Progress8LargeCentered,
		Progress9Large,
		Progress9LargeCentered,
		Progress10Large,
		Progress10LargeCentered,
		VerticalBars4Small,
		VerticalBars4SmallCentered,
		VerticalBars4Medium,
		VerticalBars4MediumCentered,
		VerticalBars4Large,
		VerticalBars4LargeCentered,
		SmileyA3Small,
		SmileyA3SmallCentered,
		SmileyA4Medium,
		SmileyA4MediumCentered,
		SmileyB4Small,
		SmileyB4SmallCentered,
		SmileyB3Medium,
		SmileyB3MediumCentered,
		SmileyB4Large,
		SmileyB4LargeCentered,
		Signs3Small,
		Signs3SmallCentered,
		Weather6Medium,
		Weather6MediumCentered,
		Operators3Small,
		Operators3SmallCentered,
		Flags3Small,
		Flags3SmallCentered,
		Flags3Medium,
		Flags3MediumCentered,
		Flags3Large,
		Flags3LargeCentered,
		CheckCircled3Small,
		CheckCircled3SmallCentered,
		CheckCircled3Medium,
		CheckCircled3MediumCentered,
		CheckCircled3Large,
		CheckCircled3LargeCentered,
		Check3Small,
		Check3SmallCentered,
		Check3Medium,
		Check3MediumCentered,
		Check3Large,
		Check3LargeCentered,
		Quadrants5Small,
		Quadrants5SmallCentered,
		Quadrants5Medium,
		Quadrants5MediumCentered,
		Quadrants5Large,
		Quadrants5LargeCentered,
		RedBlack4Small,
		RedBlack4SmallCentered,
		RedBlack4Medium,
		RedBlack4MediumCentered,
		RedBlack4Large,
		RedBlack4LargeCentered,
		Trend3Small,
		Trend3SmallCentered,
		TrendReverse3Small,
		TrendReverse3SmallCentered,
		TrendGrayA5Small,
		TrendGrayA5SmallCentered,
		Trend5Small,
		Trend5SmallCentered,
		TrendReverse5Small,
		TrendReverse5SmallCentered,
		TrendGrayB5Small,
		TrendGrayB5SmallCentered,
		Trend5Medium,
		Trend5MediumCentered,
		TrendReverse5Medium,
		TrendReverse5MediumCentered,
		TrendGray5Medium,
		TrendGray5MediumCentered,
		Trend5Large,
		Trend5LargeCentered,
		TrendReverse5Large,
		TrendReverse5LargeCentered,
		TrendGray5Large,
		TrendGray5LargeCentered
	}

	private static readonly IndicatorCollection indicators;

	private static readonly SortedList<IndicatorCode, string> codeToGuidMap;

	private static readonly SortedList<string, IndicatorCode> guidToCodeMap;

	private static readonly Dictionary<Guid, Bitmap> overviewImages;

	private static readonly Dictionary<Guid, string> indicatorItemDescription;

	public static string SiteUrl => "/PPSBUILTININDICATOR";

	public static IndicatorCollection Indicators => indicators;

	public static SortedList<IndicatorCode, string> CodeToGuidMap => codeToGuidMap;

	public static SortedList<string, IndicatorCode> GuidToCodeMap => guidToCodeMap;

	public static Dictionary<Guid, Bitmap> OverviewImages => overviewImages;

	public static Dictionary<Guid, string> IndicatorItemDescription => indicatorItemDescription;

	static BuiltinIndicators()
	{
		indicators = new IndicatorCollection();
		codeToGuidMap = new SortedList<IndicatorCode, string>();
		guidToCodeMap = new SortedList<string, IndicatorCode>();
		overviewImages = new Dictionary<Guid, Bitmap>();
		indicatorItemDescription = new Dictionary<Guid, string>();
		Initialize();
	}

	private static void Initialize()
	{
		if (indicators.Count == 0 || overviewImages.Count == 0 || indicatorItemDescription.Count == 0)
		{
			CreateStoplights();
			CreateThermometers();
			CreateGuages();
			CreateProgressBars();
			CreateSmileys();
			CreateMisc();
			CreateTrends();
		}
	}

	public static Indicator GetIndicatorByCode(IndicatorCode code)
	{
		try
		{
			return indicators[new Guid(codeToGuidMap[code])].Clone() as Indicator;
		}
		catch
		{
			return null;
		}
	}

	private static void AddIndicator(IndicatorCode code, Indicator newIndicator)
	{
		if (indicators != null && !indicators.Contains(newIndicator))
		{
			indicators.Add(newIndicator);
			string text = newIndicator.Location.HashGuid.ToString();
			codeToGuidMap.Add(code, text);
			guidToCodeMap.Add(text, code);
		}
	}

	private static void CreateStoplights()
	{
		CreateIndicator(IndicatorCode.ShapesJagged3Small, BuiltInIndicatorResources.GetString("IndicatorFolderStopLight"), BuiltInIndicatorResources.GetString("IndicatorFolderStopLights"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("IndicatorFolderStopLight"), BuiltInIndicatorResources.GetString("StoplightDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplight00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplight01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplight02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplight03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.ShapesJagged3SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("IndicatorFolderStopLight"), BuiltInIndicatorResources.GetString("StoplightDescription")));
		CreateIndicator(IndicatorCode.ShapesJagged2Small, BuiltInIndicatorResources.GetString("TwolightSmall"), BuiltInIndicatorResources.GetString("IndicatorFolderStopLights"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("TwolightSmall"), BuiltInIndicatorResources.GetString("TwolightSmallDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplight00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplight01"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplight03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmTwoLightAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.ShapesJagged2SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("TwolightSmall"), BuiltInIndicatorResources.GetString("TwolightSmallDescription")));
		CreateIndicator(IndicatorCode.Traffic2Medium, BuiltInIndicatorResources.GetString("TwolightMedium"), BuiltInIndicatorResources.GetString("IndicatorFolderStopLights"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("TwolightMedium"), BuiltInIndicatorResources.GetString("TwolightMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTwoLight00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndMdTwoLight01"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdTwoLight02"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdTwoLightAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Traffic2MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("TwolightMedium"), BuiltInIndicatorResources.GetString("TwolightMediumDescription")));
		CreateIndicator(IndicatorCode.Traffic2Large, BuiltInIndicatorResources.GetString("TwolightLarge"), BuiltInIndicatorResources.GetString("IndicatorFolderStopLights"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("TwolightLarge"), BuiltInIndicatorResources.GetString("TwolightLargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgTwoLight00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndLgTwoLight01"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgTwoLight02"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgTwoLightAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Traffic2LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("TwolightLarge"), BuiltInIndicatorResources.GetString("TwolightLargeDescription")));
		CreateIndicator(IndicatorCode.Traffic3Small, BuiltInIndicatorResources.GetString("StoplightSmall"), BuiltInIndicatorResources.GetString("IndicatorFolderStopLights"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightSmall"), BuiltInIndicatorResources.GetString("StoplightSmallDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltA00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltA01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltA02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltA03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltAAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Traffic3SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightSmall"), BuiltInIndicatorResources.GetString("StoplightSmallDescription")));
		CreateIndicator(IndicatorCode.Traffic3Medium, BuiltInIndicatorResources.GetString("StoplightMedium"), BuiltInIndicatorResources.GetString("IndicatorFolderStopLights"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightMedium"), BuiltInIndicatorResources.GetString("StoplightMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplight00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplight01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplight02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplight03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplightAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Traffic3MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightMedium"), BuiltInIndicatorResources.GetString("StoplightMediumDescription")));
		CreateIndicator(IndicatorCode.Traffic3Large, BuiltInIndicatorResources.GetString("StoplightLarge"), BuiltInIndicatorResources.GetString("IndicatorFolderStopLights"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightLarge"), BuiltInIndicatorResources.GetString("StoplightLargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgStoplight00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndLgStoplight01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgStoplight02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgStoplight03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgStoplightAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Traffic3LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightLarge"), BuiltInIndicatorResources.GetString("StoplightLargeDescription")));
		CreateIndicator(IndicatorCode.Circles3Small, BuiltInIndicatorResources.GetString("StoplightESmall"), BuiltInIndicatorResources.GetString("IndicatorFolderStopLights"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightESmall"), BuiltInIndicatorResources.GetString("StoplightESmallDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltB00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltB01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltB02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltB03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltBAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Circles3SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightESmall"), BuiltInIndicatorResources.GetString("StoplightESmallDescription")));
		CreateIndicator(IndicatorCode.TrafficHoriz3Small, BuiltInIndicatorResources.GetString("StoplightDSmall"), BuiltInIndicatorResources.GetString("IndicatorFolderStopLights"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightDSmall"), BuiltInIndicatorResources.GetString("StoplightDSmallDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltC00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltC01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltC02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltC03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltCAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.TrafficHoriz3SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightDSmall"), BuiltInIndicatorResources.GetString("StoplightDSmallDescription")));
		CreateIndicator(IndicatorCode.TrafficHoriz3Medium, BuiltInIndicatorResources.GetString("StoplightDMedium"), BuiltInIndicatorResources.GetString("IndicatorFolderStopLights"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightDMedium"), BuiltInIndicatorResources.GetString("StoplightDMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplightAltC00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplightAltC01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplightAltC02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplightAltC03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplightAltCAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.TrafficHoriz3MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightDMedium"), BuiltInIndicatorResources.GetString("StoplightDMediumDescription")));
		CreateIndicator(IndicatorCode.Shapes3Small, BuiltInIndicatorResources.GetString("StoplightASmall"), BuiltInIndicatorResources.GetString("IndicatorFolderStopLights"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightASmall"), BuiltInIndicatorResources.GetString("StoplightASmallDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltD00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltD01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltD02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltD03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltDAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Shapes3SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightASmall"), BuiltInIndicatorResources.GetString("StoplightASmallDescription")));
		CreateIndicator(IndicatorCode.Shapes3Medium, BuiltInIndicatorResources.GetString("StoplightAMedium"), BuiltInIndicatorResources.GetString("IndicatorFolderStopLights"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightAMedium"), BuiltInIndicatorResources.GetString("StoplightAMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplightAltD00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplightAltD01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplightAltD02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplightAltD03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplightAltDAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Shapes3MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightAMedium"), BuiltInIndicatorResources.GetString("StoplightAMediumDescription")));
		CreateIndicator(IndicatorCode.Shapes3Large, BuiltInIndicatorResources.GetString("StoplightAMedium"), BuiltInIndicatorResources.GetString("IndicatorFolderStopLights"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightAMedium"), BuiltInIndicatorResources.GetString("StoplightAMediumDescription1")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgStoplightAltD00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndLgStoplightAltD01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgStoplightAltD02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgStoplightAltD03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgStoplightAltDAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Shapes3LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightAMedium"), BuiltInIndicatorResources.GetString("StoplightAMediumDescription1")));
		CreateIndicator(IndicatorCode.CirclesSquared3Small, BuiltInIndicatorResources.GetString("StoplightBSmall"), BuiltInIndicatorResources.GetString("IndicatorFolderStopLights"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightBSmall"), BuiltInIndicatorResources.GetString("StoplightBSmallDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltE00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltE01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltE02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltE03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmStoplightAltEAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.CirclesSquared3SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightBSmall"), BuiltInIndicatorResources.GetString("StoplightBSmallDescription")));
		CreateIndicator(IndicatorCode.CirclesSquared3Medium, BuiltInIndicatorResources.GetString("StoplightBMedium"), BuiltInIndicatorResources.GetString("IndicatorFolderStopLights"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightBMedium"), BuiltInIndicatorResources.GetString("StoplightBMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplightAltE00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplightAltE01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplightAltE02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplightAltE03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdStoplightAltEAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.CirclesSquared3MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightBMedium"), BuiltInIndicatorResources.GetString("StoplightBMediumDescription")));
		CreateIndicator(IndicatorCode.CirclesSquared3Large, BuiltInIndicatorResources.GetString("StoplightBLarge"), BuiltInIndicatorResources.GetString("IndicatorFolderStopLights"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightBLarge"), BuiltInIndicatorResources.GetString("StoplightBLargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgStoplightAltE00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndLgStoplightAltE01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgStoplightAltE02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgStoplightAltE03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgStoplightAltEAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.CirclesSquared3LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("StoplightBLarge"), BuiltInIndicatorResources.GetString("StoplightBLargeDescription")));
	}

	private static void CreateThermometers()
	{
		CreateIndicator(IndicatorCode.Cylinder3Small, BuiltInIndicatorResources.GetString("Cylinder"), BuiltInIndicatorResources.GetString("Thermometer"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("Cylinder"), BuiltInIndicatorResources.GetString("CylinderDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmCylinder00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmCylinder01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmCylinder02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmCylinder03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmCylinderAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Cylinder3SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("Cylinder"), BuiltInIndicatorResources.GetString("CylinderDescription")));
		CreateIndicator(IndicatorCode.Thermometer3Small, BuiltInIndicatorResources.GetString("Gradient"), BuiltInIndicatorResources.GetString("Thermometer"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("Gradient"), BuiltInIndicatorResources.GetString("GradientDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmTherm00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmTherm01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmTherm02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmTherm03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmThermAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Thermometer3SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("Gradient"), BuiltInIndicatorResources.GetString("GradientDescription")));
		CreateIndicator(IndicatorCode.Thermometer5Medium, BuiltInIndicatorResources.GetString("Thermometer"), BuiltInIndicatorResources.GetString("Thermometer"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("Thermometer"), BuiltInIndicatorResources.GetString("ThermometerDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTherm00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTherm01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTherm02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTherm03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTherm04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTherm05"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdThermAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Thermometer5MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("Thermometer"), BuiltInIndicatorResources.GetString("ThermometerDescription")));
	}

	private static void CreateGuages()
	{
		CreateIndicator(IndicatorCode.Guage5Small, BuiltInIndicatorResources.GetString("HalfGauge"), BuiltInIndicatorResources.GetString("Gauges"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("HalfGauge"), BuiltInIndicatorResources.GetString("HalfGaugeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmGuage00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmGuage01"));
		CreateBand("#FF8800", BuiltInIndicatorResources.GetBitmap("ImageIndSmGuage02"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmGuage03"));
		CreateBand("#88FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmGuage04"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmGuage05"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmGuageAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Guage5SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("HalfGauge"), BuiltInIndicatorResources.GetString("HalfGaugeDescription")));
		CreateIndicator(IndicatorCode.GuageReverse5Small, BuiltInIndicatorResources.GetString("ReverseHalfGauge"), BuiltInIndicatorResources.GetString("Gauges"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("ReverseHalfGauge"), BuiltInIndicatorResources.GetString("ReverseHalfGaugeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmRevGuage00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmRevGuage01"));
		CreateBand("#FF8800", BuiltInIndicatorResources.GetBitmap("ImageIndSmRevGuage02"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmRevGuage03"));
		CreateBand("#88FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmRevGuage04"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmRevGuage05"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmRevGuageAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.GuageReverse5SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("ReverseHalfGauge"), BuiltInIndicatorResources.GetString("ReverseHalfGaugeDescription")));
	}

	private static void CreateProgressBars()
	{
		CreateIndicator(IndicatorCode.Progress4Small, BuiltInIndicatorResources.GetString("FourBar"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("FourBar"), BuiltInIndicatorResources.GetString("FourBarDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmFourBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmFourBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmFourBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmFourBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmFourBar04"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmFourBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress4SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("FourBar"), BuiltInIndicatorResources.GetString("FourBarDescription")));
		CreateIndicator(IndicatorCode.Progress5Small, BuiltInIndicatorResources.GetString("FiveBar"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("FiveBar"), BuiltInIndicatorResources.GetString("FiveBarDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmFiveBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmFiveBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmFiveBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmFiveBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmFiveBar04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmFiveBar05"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmFiveBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress5SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("FiveBar"), BuiltInIndicatorResources.GetString("FiveBarDescription")));
		CreateIndicator(IndicatorCode.Progress6Small, BuiltInIndicatorResources.GetString("SixBar"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SixBar"), BuiltInIndicatorResources.GetString("SixBarDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmSixBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmSixBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmSixBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmSixBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmSixBar04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmSixBar05"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmSixBar06"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmSixBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress6SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SixBar"), BuiltInIndicatorResources.GetString("SixBarDescription")));
		CreateIndicator(IndicatorCode.Progress7Small, BuiltInIndicatorResources.GetString("SevenBar"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SevenBar"), BuiltInIndicatorResources.GetString("SevenBarDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmSevenBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmSevenBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmSevenBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmSevenBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmSevenBar04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmSevenBar05"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmSevenBar06"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmSevenBar07"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmSevenBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress7SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SevenBar"), BuiltInIndicatorResources.GetString("SevenBarDescription")));
		CreateIndicator(IndicatorCode.Progress8Small, BuiltInIndicatorResources.GetString("EightBar"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("EightBar"), BuiltInIndicatorResources.GetString("EightBarDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmEightBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmEightBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmEightBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmEightBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmEightBar04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmEightBar05"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmEightBar06"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmEightBar07"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmEightBar08"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmEightBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress8SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("EightBar"), BuiltInIndicatorResources.GetString("EightBarDescription")));
		CreateIndicator(IndicatorCode.Progress9Small, BuiltInIndicatorResources.GetString("NineBar"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("NineBar"), BuiltInIndicatorResources.GetString("NineBarDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmNineBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmNineBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmNineBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmNineBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmNineBar04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmNineBar05"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmNineBar06"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmNineBar07"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmNineBar08"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmNineBar09"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmNineBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress9SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("NineBar"), BuiltInIndicatorResources.GetString("NineBarDescription")));
		CreateIndicator(IndicatorCode.Progress10Small, BuiltInIndicatorResources.GetString("TenBar"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("TenBar"), BuiltInIndicatorResources.GetString("TenBarDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmTenBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmTenBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmTenBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmTenBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmTenBar04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmTenBar05"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmTenBar06"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmTenBar07"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmTenBar08"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmTenBar09"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmTenBar10"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmTenBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress10SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("TenBar"), BuiltInIndicatorResources.GetString("TenBarDescription")));
		CreateIndicator(IndicatorCode.Progress4Medium, BuiltInIndicatorResources.GetString("FourBarMedium"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("FourBarMedium"), BuiltInIndicatorResources.GetString("FourBarMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdFourBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdFourBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdFourBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdFourBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdFourBar04"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdFourBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress4MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("FourBarMedium"), BuiltInIndicatorResources.GetString("FourBarMediumDescription")));
		CreateIndicator(IndicatorCode.Progress5Medium, BuiltInIndicatorResources.GetString("FiveBarMedium"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("FiveBarMedium"), BuiltInIndicatorResources.GetString("FiveBarMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdFiveBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdFiveBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdFiveBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdFiveBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdFiveBar04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdFiveBar05"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdFiveBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress5MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("FiveBarMedium"), BuiltInIndicatorResources.GetString("FiveBarMediumDescription")));
		CreateIndicator(IndicatorCode.Progress6Medium, BuiltInIndicatorResources.GetString("SixBarMedium"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SixBarMedium"), BuiltInIndicatorResources.GetString("SixBarMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdSixBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdSixBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdSixBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdSixBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdSixBar04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdSixBar05"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdSixBar06"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdSixBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress6MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SixBarMedium"), BuiltInIndicatorResources.GetString("SixBarMediumDescription")));
		CreateIndicator(IndicatorCode.Progress7Medium, BuiltInIndicatorResources.GetString("SevenBarMedium"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SevenBarMedium"), BuiltInIndicatorResources.GetString("SevenBarMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdSevenBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdSevenBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdSevenBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdSevenBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdSevenBar04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdSevenBar05"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdSevenBar06"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdSevenBar07"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdSevenBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress7MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SevenBarMedium"), BuiltInIndicatorResources.GetString("SevenBarMediumDescription")));
		CreateIndicator(IndicatorCode.Progress8Medium, BuiltInIndicatorResources.GetString("EightBarMedium"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("EightBarMedium"), BuiltInIndicatorResources.GetString("EightBarMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdEightBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdEightBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdEightBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdEightBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdEightBar04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdEightBar05"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdEightBar06"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdEightBar07"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdEightBar08"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdEightBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress8MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("EightBarMedium"), BuiltInIndicatorResources.GetString("EightBarMediumDescription")));
		CreateIndicator(IndicatorCode.Progress9Medium, BuiltInIndicatorResources.GetString("NineBarMedium"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("NineBarMedium"), BuiltInIndicatorResources.GetString("NineBarMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdNineBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdNineBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdNineBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdNineBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdNineBar04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdNineBar05"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdNineBar06"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdNineBar07"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdNineBar08"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdNineBar09"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdNineBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress9MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("NineBarMedium"), BuiltInIndicatorResources.GetString("NineBarMediumDescription")));
		CreateIndicator(IndicatorCode.Progress10Medium, BuiltInIndicatorResources.GetString("TenBarMedium"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("TenBarMedium"), BuiltInIndicatorResources.GetString("TenBarMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTenBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTenBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTenBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTenBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTenBar04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTenBar05"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTenBar06"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTenBar07"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTenBar08"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTenBar09"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTenBar10"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdTenBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress10MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("TenBarMedium"), BuiltInIndicatorResources.GetString("TenBarMediumDescription")));
		CreateIndicator(IndicatorCode.Progress4Large, BuiltInIndicatorResources.GetString("FourBarLarge"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("FourBarLarge"), BuiltInIndicatorResources.GetString("FourBarLargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgFourBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgFourBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgFourBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgFourBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgFourBar04"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgFourBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress4LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("FourBarLarge"), BuiltInIndicatorResources.GetString("FourBarLargeDescription")));
		CreateIndicator(IndicatorCode.Progress5Large, BuiltInIndicatorResources.GetString("FiveBarLarge"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("FiveBarLarge"), BuiltInIndicatorResources.GetString("FiveBarLargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgFiveBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgFiveBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgFiveBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgFiveBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgFiveBar04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgFiveBar05"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgFiveBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress5LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("FiveBarLarge"), BuiltInIndicatorResources.GetString("FiveBarLargeDescription")));
		CreateIndicator(IndicatorCode.Progress6Large, BuiltInIndicatorResources.GetString("SixBarLarge"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SixBarLarge"), BuiltInIndicatorResources.GetString("SixBarLargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgSixBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgSixBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgSixBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgSixBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgSixBar04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgSixBar05"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgSixBar06"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgSixBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress6LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SixBarLarge"), BuiltInIndicatorResources.GetString("SixBarLargeDescription")));
		CreateIndicator(IndicatorCode.Progress7Large, BuiltInIndicatorResources.GetString("SevenBarLarge"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SevenBarLarge"), BuiltInIndicatorResources.GetString("SevenBarLargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgSevenBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgSevenBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgSevenBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgSevenBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgSevenBar04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgSevenBar05"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgSevenBar06"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgSevenBar07"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgSevenBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress7LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SevenBarLarge"), BuiltInIndicatorResources.GetString("SevenBarLargeDescription")));
		CreateIndicator(IndicatorCode.Progress8Large, BuiltInIndicatorResources.GetString("EightBarLarge"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("EightBarLarge"), BuiltInIndicatorResources.GetString("EightBarLargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgEightBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgEightBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgEightBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgEightBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgEightBar04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgEightBar05"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgEightBar06"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgEightBar07"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgEightBar08"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgEightBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress8LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("EightBarLarge"), BuiltInIndicatorResources.GetString("EightBarLargeDescription")));
		CreateIndicator(IndicatorCode.Progress9Large, BuiltInIndicatorResources.GetString("NineBarLarge"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("NineBarLarge"), BuiltInIndicatorResources.GetString("NineBarLargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgNineBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgNineBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgNineBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgNineBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgNineBar04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgNineBar05"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgNineBar06"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgNineBar07"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgNineBar08"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgNineBar09"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgNineBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress9LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("NineBarLarge"), BuiltInIndicatorResources.GetString("NineBarLargeDescription")));
		CreateIndicator(IndicatorCode.Progress10Large, BuiltInIndicatorResources.GetString("TenBarLarge"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("TenBarLarge"), BuiltInIndicatorResources.GetString("TenBarLargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgTenBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgTenBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgTenBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgTenBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgTenBar04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgTenBar05"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgTenBar06"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgTenBar07"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgTenBar08"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgTenBar09"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgTenBar10"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgTenBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Progress10LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("TenBarLarge"), BuiltInIndicatorResources.GetString("TenBarLargeDescription")));
		CreateIndicator(IndicatorCode.VerticalBars4Small, BuiltInIndicatorResources.GetString("VerticalBarSmall"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("VerticalBarSmall"), BuiltInIndicatorResources.GetString("VerticalBarSmallDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmVertBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmVertBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmVertBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmVertBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmVertBar04"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmVertBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.VerticalBars4SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("VerticalBarSmall"), BuiltInIndicatorResources.GetString("VerticalBarSmallDescription")));
		CreateIndicator(IndicatorCode.VerticalBars4Medium, BuiltInIndicatorResources.GetString("VerticalBarMedium"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("VerticalBarMedium"), BuiltInIndicatorResources.GetString("VerticalBarMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdVertBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdVertBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdVertBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdVertBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdVertBar04"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdVertBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.VerticalBars4MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("VerticalBarMedium"), BuiltInIndicatorResources.GetString("VerticalBarMediumDescription")));
		CreateIndicator(IndicatorCode.VerticalBars4Large, BuiltInIndicatorResources.GetString("VerticalBarLarge"), BuiltInIndicatorResources.GetString("ProgressBars"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("VerticalBarLarge"), BuiltInIndicatorResources.GetString("VerticalBarLargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgVertBar00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgVertBar01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgVertBar02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgVertBar03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgVertBar04"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgVertBarAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.VerticalBars4LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("VerticalBarLarge"), BuiltInIndicatorResources.GetString("VerticalBarLargeDescription")));
	}

	private static void CreateSmileys()
	{
		CreateIndicator(IndicatorCode.SmileyA3Small, BuiltInIndicatorResources.GetString("SmileySmall"), BuiltInIndicatorResources.GetString("SmileyFaces"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SmileySmall"), BuiltInIndicatorResources.GetString("SmileySmallDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmSmiley00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmSmiley01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmSmiley02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmSmiley03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmSmileyAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.SmileyA3SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SmileySmall"), BuiltInIndicatorResources.GetString("SmileySmallDescription")));
		CreateIndicator(IndicatorCode.SmileyA4Medium, BuiltInIndicatorResources.GetString("SmileyMedium"), BuiltInIndicatorResources.GetString("SmileyFaces"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SmileyMedium"), BuiltInIndicatorResources.GetString("SmileyMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdSmiley00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndMdSmiley01"));
		CreateBand("#FF8800", BuiltInIndicatorResources.GetBitmap("ImageIndMdSmiley02"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdSmiley03"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdSmiley04"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdSmileyAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.SmileyA4MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SmileyMedium"), BuiltInIndicatorResources.GetString("SmileyMediumDescription")));
		CreateIndicator(IndicatorCode.SmileyB4Small, BuiltInIndicatorResources.GetString("SmileyBSmall"), BuiltInIndicatorResources.GetString("SmileyFaces"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SmileyBSmall"), BuiltInIndicatorResources.GetString("SmileyBSmallDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmSmileyB00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmSmileyB01"));
		CreateBand("#FF8800", BuiltInIndicatorResources.GetBitmap("ImageIndSmSmileyB02"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmSmileyB03"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmSmileyB04"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmSmileyBAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.SmileyB4SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SmileyBSmall"), BuiltInIndicatorResources.GetString("SmileyBSmallDescription")));
		CreateIndicator(IndicatorCode.SmileyB3Medium, BuiltInIndicatorResources.GetString("SmileyBMedium"), BuiltInIndicatorResources.GetString("SmileyFaces"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SmileyBMedium"), BuiltInIndicatorResources.GetString("SmileyBMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdSmileyB00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndMdSmileyB01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdSmileyB02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdSmileyB03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdSmileyBAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.SmileyB3MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SmileyBMedium"), BuiltInIndicatorResources.GetString("SmileyBMediumDescription")));
		CreateIndicator(IndicatorCode.SmileyB4Large, BuiltInIndicatorResources.GetString("SmileyBLarge"), BuiltInIndicatorResources.GetString("SmileyFaces"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SmileyBLarge"), BuiltInIndicatorResources.GetString("SmileyBLargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgSmileyB00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndLgSmileyB01"));
		CreateBand("#FF8800", BuiltInIndicatorResources.GetBitmap("ImageIndLgSmileyB02"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgSmileyB03"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgSmileyB04"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgSmileyBAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.SmileyB4LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("SmileyBLarge"), BuiltInIndicatorResources.GetString("SmileyBLargeDescription")));
	}

	private static void CreateMisc()
	{
		CreateIndicator(IndicatorCode.Signs3Small, BuiltInIndicatorResources.GetString("RoadSign"), BuiltInIndicatorResources.GetString("Miscellaneous"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("RoadSign"), BuiltInIndicatorResources.GetString("RoadSignDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmRoad00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmRoad01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmRoad02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmRoad03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmRoadAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Signs3SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("RoadSign"), BuiltInIndicatorResources.GetString("RoadSignDescription")));
		CreateIndicator(IndicatorCode.Weather6Medium, BuiltInIndicatorResources.GetString("Weather"), BuiltInIndicatorResources.GetString("Miscellaneous"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("Weather"), BuiltInIndicatorResources.GetString("WeatherDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdWeather00"));
		CreateBand("#0000FF", BuiltInIndicatorResources.GetBitmap("ImageIndMdWeather01"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndMdWeather02"));
		CreateBand("#FF8800", BuiltInIndicatorResources.GetBitmap("ImageIndMdWeather03"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdWeather04"));
		CreateBand("#88FF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdWeather05"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdWeather06"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdWeatherAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Weather6MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("Weather"), BuiltInIndicatorResources.GetString("WeatherDescription")));
		CreateIndicator(IndicatorCode.Operators3Small, BuiltInIndicatorResources.GetString("Operators"), BuiltInIndicatorResources.GetString("Miscellaneous"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("Operators"), BuiltInIndicatorResources.GetString("OperatorsDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmOperators00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmOperators01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmOperators02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmOperators03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmOperatorsAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Operators3SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("Operators"), BuiltInIndicatorResources.GetString("OperatorsDescription")));
		CreateIndicator(IndicatorCode.Flags3Small, BuiltInIndicatorResources.GetString("FlagsSmall"), BuiltInIndicatorResources.GetString("Miscellaneous"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("FlagsSmall"), BuiltInIndicatorResources.GetString("FlagsSmallDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmFlag00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmFlag01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmFlag02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmFlag03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmFlagAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Flags3SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("FlagsSmall"), BuiltInIndicatorResources.GetString("FlagsSmallDescription")));
		CreateIndicator(IndicatorCode.Flags3Medium, BuiltInIndicatorResources.GetString("FlagsMedium"), BuiltInIndicatorResources.GetString("Miscellaneous"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("FlagsMedium"), BuiltInIndicatorResources.GetString("FlagsMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdFlag00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndMdFlag01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdFlag02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdFlag03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdFlagAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Flags3MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("FlagsMedium"), BuiltInIndicatorResources.GetString("FlagsMediumDescription")));
		CreateIndicator(IndicatorCode.Flags3Large, BuiltInIndicatorResources.GetString("FlagsLarge"), BuiltInIndicatorResources.GetString("Miscellaneous"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("FlagsLarge"), BuiltInIndicatorResources.GetString("FlagsLargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgFlag00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndLgFlag01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgFlag02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgFlag03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgFlagAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Flags3LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("FlagsLarge"), BuiltInIndicatorResources.GetString("FlagsLargeDescription")));
		CreateIndicator(IndicatorCode.CheckCircled3Small, BuiltInIndicatorResources.GetString("CheckSmall"), BuiltInIndicatorResources.GetString("Miscellaneous"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("CheckSmall"), BuiltInIndicatorResources.GetString("CheckSmallDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmCheck00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmCheck01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmCheck02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmCheck03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmCheckAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.CheckCircled3SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("CheckSmall"), BuiltInIndicatorResources.GetString("CheckSmallDescription")));
		CreateIndicator(IndicatorCode.CheckCircled3Medium, BuiltInIndicatorResources.GetString("CheckMedium"), BuiltInIndicatorResources.GetString("Miscellaneous"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("CheckMedium"), BuiltInIndicatorResources.GetString("CheckMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdCheck00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndMdCheck01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdCheck02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdCheck03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdCheckAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.CheckCircled3MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("CheckMedium"), BuiltInIndicatorResources.GetString("CheckMediumDescription")));
		CreateIndicator(IndicatorCode.CheckCircled3Large, BuiltInIndicatorResources.GetString("CheckLarge"), BuiltInIndicatorResources.GetString("Miscellaneous"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("CheckLarge"), BuiltInIndicatorResources.GetString("CheckLargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgCheck00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndLgCheck01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgCheck02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgCheck03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgCheckAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.CheckCircled3LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("CheckLarge"), BuiltInIndicatorResources.GetString("CheckLargeDescription")));
		CreateIndicator(IndicatorCode.Check3Small, BuiltInIndicatorResources.GetString("CheckASmall"), BuiltInIndicatorResources.GetString("Miscellaneous"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("CheckASmall"), BuiltInIndicatorResources.GetString("CheckASmallDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmCheckAltA00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmCheckAltA01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmCheckAltA02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmCheckAltA03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmCheckAltAAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Check3SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("CheckASmall"), BuiltInIndicatorResources.GetString("CheckASmallDescription")));
		CreateIndicator(IndicatorCode.Check3Medium, BuiltInIndicatorResources.GetString("CheckAMedium"), BuiltInIndicatorResources.GetString("Miscellaneous"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("CheckAMedium"), BuiltInIndicatorResources.GetString("CheckAMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdCheckAltA00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndMdCheckAltA01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdCheckAltA02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdCheckAltA03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdCheckAltAAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Check3MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("CheckAMedium"), BuiltInIndicatorResources.GetString("CheckAMediumDescription")));
		CreateIndicator(IndicatorCode.Check3Large, BuiltInIndicatorResources.GetString("CheckALarge"), BuiltInIndicatorResources.GetString("Miscellaneous"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("CheckALarge"), BuiltInIndicatorResources.GetString("CheckALargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgCheckAltA00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndLgCheckAltA01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgCheckAltA02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgCheckAltA03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgCheckAltAAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Check3LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("CheckALarge"), BuiltInIndicatorResources.GetString("CheckALargeDescription")));
		CreateIndicator(IndicatorCode.Quadrants5Small, BuiltInIndicatorResources.GetString("QuartersSmall"), BuiltInIndicatorResources.GetString("Miscellaneous"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("QuartersSmall"), BuiltInIndicatorResources.GetString("QuartersSmallDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmQuarters00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmQuarters01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmQuarters02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmQuarters03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmQuarters04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmQuarters05"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmQuartersAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Quadrants5SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("QuartersSmall"), BuiltInIndicatorResources.GetString("QuartersSmallDescription")));
		CreateIndicator(IndicatorCode.Quadrants5Medium, BuiltInIndicatorResources.GetString("QuartersMedium"), BuiltInIndicatorResources.GetString("Miscellaneous"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("QuartersMedium"), BuiltInIndicatorResources.GetString("QuartersMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdQuarters00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdQuarters01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdQuarters02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdQuarters03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdQuarters04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdQuarters05"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdQuartersAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Quadrants5MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("QuartersMedium"), BuiltInIndicatorResources.GetString("QuartersMediumDescription")));
		CreateIndicator(IndicatorCode.Quadrants5Large, BuiltInIndicatorResources.GetString("QuartersLarge"), BuiltInIndicatorResources.GetString("Miscellaneous"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("QuartersLarge"), BuiltInIndicatorResources.GetString("QuartersLargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgQuarters00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgQuarters01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgQuarters02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgQuarters03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgQuarters04"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgQuarters05"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgQuartersAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Quadrants5LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("QuartersLarge"), BuiltInIndicatorResources.GetString("QuartersLargeDescription")));
		CreateIndicator(IndicatorCode.RedBlack4Small, BuiltInIndicatorResources.GetString("RedToBlackSmall"), BuiltInIndicatorResources.GetString("Miscellaneous"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("RedToBlackSmall"), BuiltInIndicatorResources.GetString("RedToBlackSmallDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmRedToBlack00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmRedToBlack01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmRedToBlack02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmRedToBlack03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmRedToBlack04"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmRedToBlackAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.RedBlack4SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("RedToBlackSmall"), BuiltInIndicatorResources.GetString("RedToBlackSmallDescription")));
		CreateIndicator(IndicatorCode.RedBlack4Medium, BuiltInIndicatorResources.GetString("RedToBlackMedium"), BuiltInIndicatorResources.GetString("Miscellaneous"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("RedToBlackMedium"), BuiltInIndicatorResources.GetString("RedToBlackMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdRedToBlack00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdRedToBlack01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdRedToBlack02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdRedToBlack03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdRedToBlack04"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdRedToBlackAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.RedBlack4MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("RedToBlackMedium"), BuiltInIndicatorResources.GetString("RedToBlackMediumDescription")));
		CreateIndicator(IndicatorCode.RedBlack4Large, BuiltInIndicatorResources.GetString("RedToBlackLarge"), BuiltInIndicatorResources.GetString("Miscellaneous"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("RedToBlackLarge"), BuiltInIndicatorResources.GetString("RedToBlackLargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgRedToBlack00"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgRedToBlack01"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgRedToBlack02"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgRedToBlack03"));
		CreateBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgRedToBlack04"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgRedToBlackAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.RedBlack4LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("RedToBlackLarge"), BuiltInIndicatorResources.GetString("RedToBlackLargeDescription")));
	}

	private static void CreateTrends()
	{
		CreateIndicator(IndicatorCode.Trend3Small, BuiltInIndicatorResources.GetString("UpTrendBMedium"), BuiltInIndicatorResources.GetString("Trends"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("UpTrendBMedium"), BuiltInIndicatorResources.GetString("UpTrendBMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmTrend00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmTrend01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmTrend02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmTrend03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmTrendAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Trend3SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("UpTrendBMedium"), BuiltInIndicatorResources.GetString("UpTrendBMediumDescription")));
		CreateIndicator(IndicatorCode.TrendReverse3Small, BuiltInIndicatorResources.GetString("DownTrendBMedium"), BuiltInIndicatorResources.GetString("Trends"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("DownTrendBMedium"), BuiltInIndicatorResources.GetString("DownTrendBMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmTrend00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmRevTrend01"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmTrend02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmRevTrend03"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmRevTrendAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.TrendReverse3SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("DownTrendBMedium"), BuiltInIndicatorResources.GetString("DownTrendBMediumDescription")));
		CreateIndicator(IndicatorCode.TrendGrayA5Small, BuiltInIndicatorResources.GetString("GrayTrendBMedium"), BuiltInIndicatorResources.GetString("Trends"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("GrayTrendBMedium"), BuiltInIndicatorResources.GetString("GrayTrendBMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmGrayTrend00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmGrayTrend01"));
		CreateBand("#FF8800", BuiltInIndicatorResources.GetBitmap("ImageIndSmGrayTrend02"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmGrayTrend03"));
		CreateBand("#88FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmGrayTrend04"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmGrayTrend05"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmGrayTrendAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.TrendGrayA5SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("GrayTrendBMedium"), BuiltInIndicatorResources.GetString("GrayTrendBMediumDescription")));
		CreateIndicator(IndicatorCode.Trend5Small, BuiltInIndicatorResources.GetString("UpTrendSmall"), BuiltInIndicatorResources.GetString("Trends"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("UpTrendSmall"), BuiltInIndicatorResources.GetString("UpTrendSmallDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmTrendAltB00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmTrendAltB01"));
		CreateBand("#FF8800", BuiltInIndicatorResources.GetBitmap("ImageIndSmTrendAltB02"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmTrendAltB03"));
		CreateBand("#88FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmTrendAltB04"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmTrendAltB05"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmTrendAltBAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Trend5SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("UpTrendSmall"), BuiltInIndicatorResources.GetString("UpTrendSmallDescription")));
		CreateIndicator(IndicatorCode.TrendReverse5Small, BuiltInIndicatorResources.GetString("DownTrendSmall"), BuiltInIndicatorResources.GetString("Trends"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("DownTrendSmall"), BuiltInIndicatorResources.GetString("DownTrendSmallDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmTrendAltB00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmRevTrendAltB01"));
		CreateBand("#FF8800", BuiltInIndicatorResources.GetBitmap("ImageIndSmTrendAltB04"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmTrendAltB03"));
		CreateBand("#88FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmTrendAltB02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmRevTrendAltB05"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmRevTrendAltBAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.TrendReverse5SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("DownTrendSmall"), BuiltInIndicatorResources.GetString("DownTrendSmallDescription")));
		CreateIndicator(IndicatorCode.TrendGrayB5Small, BuiltInIndicatorResources.GetString("GrayTrendSmall"), BuiltInIndicatorResources.GetString("Trends"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("GrayTrendSmall"), BuiltInIndicatorResources.GetString("GrayTrendSmallDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndSmTrendAltB00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndSmGrayTrendAltB01"));
		CreateBand("#FF8800", BuiltInIndicatorResources.GetBitmap("ImageIndSmGrayTrendAltB02"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmGrayTrendAltB03"));
		CreateBand("#88FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmGrayTrendAltB04"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndSmGrayTrendAltB05"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndSmGrayTrendAltBAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.TrendGrayB5SmallCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("GrayTrendSmall"), BuiltInIndicatorResources.GetString("GrayTrendSmallDescription")));
		CreateIndicator(IndicatorCode.Trend5Medium, BuiltInIndicatorResources.GetString("UpTrendMedium"), BuiltInIndicatorResources.GetString("Trends"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("UpTrendMedium"), BuiltInIndicatorResources.GetString("UpTrendMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTrendAltB00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndMdTrendAltB01"));
		CreateBand("#FF8800", BuiltInIndicatorResources.GetBitmap("ImageIndMdTrendAltB02"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdTrendAltB03"));
		CreateBand("#88FF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdTrendAltB04"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdTrendAltB05"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdTrendAltBAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Trend5MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("UpTrendMedium"), BuiltInIndicatorResources.GetString("UpTrendMediumDescription")));
		CreateIndicator(IndicatorCode.TrendReverse5Medium, BuiltInIndicatorResources.GetString("DownTrendMedium"), BuiltInIndicatorResources.GetString("Trends"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("DownTrendMedium"), BuiltInIndicatorResources.GetString("DownTrendMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTrendAltB00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndMdRevTrendAltB01"));
		CreateBand("#FF8800", BuiltInIndicatorResources.GetBitmap("ImageIndMdTrendAltB04"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdTrendAltB03"));
		CreateBand("#88FF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdTrendAltB02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdRevTrendAltB05"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdRevTrendAltBAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.TrendReverse5MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("DownTrendMedium"), BuiltInIndicatorResources.GetString("DownTrendMediumDescription")));
		CreateIndicator(IndicatorCode.TrendGray5Medium, BuiltInIndicatorResources.GetString("GrayTrendMedium"), BuiltInIndicatorResources.GetString("Trends"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("GrayTrendMedium"), BuiltInIndicatorResources.GetString("GrayTrendMediumDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndMdTrendAltB00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndMdGrayTrendAltB01"));
		CreateBand("#FF8800", BuiltInIndicatorResources.GetBitmap("ImageIndMdGrayTrendAltB02"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdGrayTrendAltB03"));
		CreateBand("#88FF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdGrayTrendAltB04"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndMdGrayTrendAltB05"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndMdGrayTrendAltBAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.TrendGray5MediumCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("GrayTrendMedium"), BuiltInIndicatorResources.GetString("GrayTrendMediumDescription")));
		CreateIndicator(IndicatorCode.Trend5Large, BuiltInIndicatorResources.GetString("UpTrendLarge"), BuiltInIndicatorResources.GetString("Trends"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("UpTrendLarge"), BuiltInIndicatorResources.GetString("UpTrendLargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgTrendAltB00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndLgTrendAltB01"));
		CreateBand("#FF8800", BuiltInIndicatorResources.GetBitmap("ImageIndLgTrendAltB02"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgTrendAltB03"));
		CreateBand("#88FF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgTrendAltB04"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgTrendAltB05"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgTrendAltBAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.Trend5LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("UpTrendLarge"), BuiltInIndicatorResources.GetString("UpTrendLargeDescription")));
		CreateIndicator(IndicatorCode.TrendReverse5Large, BuiltInIndicatorResources.GetString("DownTrendLarge"), BuiltInIndicatorResources.GetString("Trends"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("DownTrendLarge"), BuiltInIndicatorResources.GetString("DownTrendLargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgTrendAltB00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndLgRevTrendAltB01"));
		CreateBand("#FF8800", BuiltInIndicatorResources.GetBitmap("ImageIndLgTrendAltB04"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgTrendAltB03"));
		CreateBand("#88FF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgTrendAltB02"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgRevTrendAltB05"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgRevTrendAltBAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.TrendReverse5LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("DownTrendLarge"), BuiltInIndicatorResources.GetString("DownTrendLargeDescription")));
		CreateIndicator(IndicatorCode.TrendGray5Large, BuiltInIndicatorResources.GetString("GrayTrendLarge"), BuiltInIndicatorResources.GetString("Trends"));
		SetIndicatorDescription(CreateDescriptionHtml(BuiltInIndicatorResources.GetString("GrayTrendLarge"), BuiltInIndicatorResources.GetString("GrayTrendLargeDescription")));
		CreateNoDataBand(null, BuiltInIndicatorResources.GetBitmap("ImageIndLgTrendAltB00"));
		CreateBand("#FF0000", BuiltInIndicatorResources.GetBitmap("ImageIndLgGrayTrendAltB01"));
		CreateBand("#FF8800", BuiltInIndicatorResources.GetBitmap("ImageIndLgGrayTrendAltB02"));
		CreateBand("#FFFF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgGrayTrendAltB03"));
		CreateBand("#88FF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgGrayTrendAltB04"));
		CreateBand("#00FF00", BuiltInIndicatorResources.GetBitmap("ImageIndLgGrayTrendAltB05"));
		CreateOverviewImage(BuiltInIndicatorResources.GetBitmap("ImageIndLgGrayTrendAltBAll"));
		SetIndicatorBandToolTip();
		CreateCentered(IndicatorCode.TrendGray5LargeCentered, CreateDescriptionHtml(BuiltInIndicatorResources.GetString("GrayTrendLarge"), BuiltInIndicatorResources.GetString("GrayTrendLargeDescription")));
	}

	private static string CreateDescriptionHtml(string name, string description)
	{
		return string.Format(CultureInfo.CurrentCulture, BuiltInIndicatorResources.GetString("IndicatorDescriptionHtmlTemplate"), new object[2] { name, description });
	}

	private static void CreateCentered(IndicatorCode indicatorCode, string description)
	{
		if (indicators[indicators.Count - 1].Clone() is Indicator indicator)
		{
			Bitmap image = overviewImages[indicator.Guid];
			indicator.IndicatorType = IndicatorType.Centered;
			indicator.Location = new RepositoryLocation(SiteUrl + "/" + string.Format(CultureInfo.CurrentCulture, Constants.SPItemIdFormat, new object[1] { (int)indicatorCode }));
			indicator.IsBuiltIn = true;
			string text = string.Format(CultureInfo.CurrentCulture, BuiltInIndicatorResources.GetString("CenteredIndicatorName"), new object[1] { indicator.Name.Text });
			if (null != indicator.Description && !string.IsNullOrEmpty(indicator.Description.Text))
			{
				indicator.Description.Text = indicator.Description.Text.Replace(indicator.Name.Text, text);
			}
			indicator.Name.Text = text;
			indicator.Folder = CreateFolderSpecifier(BuiltInIndicatorResources.GetString("CenteredBaseFolderName")) + indicator.Folder.Substring(CreateFolderSpecifier(BuiltInIndicatorResources.GetString("StandardBaseFolderName")).Length);
			for (int num = indicator.IndicatorBands.Count - 1; num > -1; num--)
			{
				IndicatorBand value = indicator.IndicatorBands[num].Clone() as IndicatorBand;
				if (!indicator.IndicatorBands.Contains(value))
				{
					indicator.IndicatorBands.Add(value);
				}
			}
			SetIndicatorBandToolTip();
			AddIndicator(indicatorCode, indicator);
			CreateOverviewImage(image);
		}
		SetIndicatorDescription(description);
	}

	private static void CreateIndicator(IndicatorCode indicatorCode, string name, string folder)
	{
		Indicator indicator = new Indicator();
		indicator.Location = new RepositoryLocation(SiteUrl + "/" + string.Format(CultureInfo.CurrentCulture, Constants.SPItemIdFormat, new object[1] { (int)indicatorCode }));
		indicator.IsBuiltIn = true;
		indicator.CreatedDate = DateTime.Now;
		indicator.LastModified = indicator.CreatedDate;
		indicator.Name.Text = name;
		indicator.Folder = CreateFolderSpecifier(BuiltInIndicatorResources.GetString("StandardBaseFolderName")) + folder;
		indicator.IndicatorType = IndicatorType.Standard;
		indicator.NoDataIndicatorBand.ToolTip = BuiltInIndicatorResources.GetString("IndicatorBandNoData");
		if (indicators != null && !indicators.Contains(indicator))
		{
			AddIndicator(indicatorCode, indicator);
		}
	}

	private static void CreateBand(string color, Bitmap image)
	{
		IndicatorBand indicatorBand = new IndicatorBand();
		indicatorBand.BackColor = color;
		indicatorBand.ImageData = Helper.GetBase64StringForImage(image);
		if (!indicators[indicators.Count - 1].IndicatorBands.Contains(indicatorBand))
		{
			indicators[indicators.Count - 1].IndicatorBands.Add(indicatorBand);
		}
	}

	private static void CreateNoDataBand(string color, Bitmap image)
	{
		indicators[indicators.Count - 1].NoDataIndicatorBand.BackColor = color;
		indicators[indicators.Count - 1].NoDataIndicatorBand.ImageData = Helper.GetBase64StringForImage(image);
	}

	private static void CreateOverviewImage(Bitmap image)
	{
		if (!overviewImages.ContainsKey(indicators[indicators.Count - 1].Guid))
		{
			overviewImages.Add(indicators[indicators.Count - 1].Guid, image);
		}
	}

	private static void SetIndicatorDescription(string description)
	{
		if (!indicatorItemDescription.ContainsKey(indicators[indicators.Count - 1].Guid))
		{
			indicatorItemDescription.Add(indicators[indicators.Count - 1].Guid, description);
		}
	}

	public static void SetIndicatorBandToolTip()
	{
		Indicator indicator = indicators[indicators.Count - 1];
		string toolTip = BuiltInIndicatorResources.GetString("IndicatorBandOnTarget");
		string toolTip2 = BuiltInIndicatorResources.GetString("IndicatorBandSlightlyOffTarget");
		string toolTip3 = BuiltInIndicatorResources.GetString("IndicatorBandOffTarget");
		indicator.NoDataIndicatorBand.ToolTip = BuiltInIndicatorResources.GetString("IndicatorBandNoData");
		int num = ((indicator.IndicatorType == IndicatorType.Standard) ? (indicator.IndicatorBands.Count - 1) : (indicator.IndicatorBands.Count / 2));
		for (int i = 0; i < indicator.IndicatorBands.Count; i++)
		{
			if (i == 0)
			{
				indicator.IndicatorBands[i].ToolTip = toolTip3;
			}
			else if (i == num || i == num + 1)
			{
				indicator.IndicatorBands[i].ToolTip = toolTip;
			}
			else if (i == indicator.IndicatorBands.Count - 1)
			{
				indicator.IndicatorBands[i].ToolTip = toolTip3;
			}
			else
			{
				indicator.IndicatorBands[i].ToolTip = toolTip2;
			}
		}
	}

	private static string CreateFolderSpecifier(string folderName)
	{
		return folderName + "\\";
	}
}
