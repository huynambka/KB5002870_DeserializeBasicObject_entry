using System;
using System.IO;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.Office.Excel.WebUI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ReportCenterSampleDataFeatureReceiver : SPFeatureReceiver
{
	private const string SampleDashboardName = "Sample Dashboard";

	private const string ReportsLibraryTitleResourceId = "$Resources:spscore,ReportCenterOnet_ReportListInstanceName;";

	private const string ReportsLibraryDescriptionResourceId = "$Resources:spscore,ReportCenterOnet_ReportListInstanceDescription;";

	private const int DashboardsNavNodeId = 1009;

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		try
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			if (properties.Feature == null || properties.Feature.Parent == null || (SPPersistedObject)(object)properties.Definition == (SPPersistedObject)null || properties.Definition.RootDirectory == null)
			{
				throw new InvalidOperationException();
			}
			object parent = properties.Feature.Parent;
			SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
			if (val == null)
			{
				SPSite val2 = (SPSite)((parent is SPSite) ? parent : null);
				if (val2 != null)
				{
					val = val2.RootWeb;
				}
			}
			if (val != null)
			{
				CreateReportsLibrary(val);
			}
			else
			{
				ULS.SendTraceTag(947352374u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "ReportCenterCreatorFeatureReceiver could not resolve the scope of the activated feature to a web or a site.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(947352375u, ULSCat.msoulscat_SPS_BusinessData, ex, "ReportCenterCreatorFeatureReceiver encountered an exception while trying to create a Report Center during feature activation.");
			throw;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "7aa0d937-f635-40c3-a0ac-bdc420e1062e" })]
	private static SPFile UploadSampleWorkbook(SPWeb parentWeb, SPList reportsLibrary, string templatePath)
	{
		FileStream fileStream = new FileStream(templatePath, FileMode.Open, FileAccess.Read, FileShare.Read);
		return reportsLibrary.RootFolder.Files.Add("SampleWorkbook.xlsx", (Stream)fileStream);
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	private static SPList CreateReportsLibrary(SPWeb parentWeb)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		Guid guid = new Guid("2510D73F-7109-4ccc-8A1C-314894DEEB3A");
		if (parentWeb.Features[guid] == null)
		{
			parentWeb.Features.Add(guid, true);
		}
		bool flag = false;
		foreach (SPList item in (SPBaseCollection)parentWeb.Lists)
		{
			SPList val = item;
			if (val.RootFolder.Path.DecodedUrl.EndsWith("ReportsLibrary", StringComparison.Ordinal))
			{
				flag = true;
				break;
			}
		}
		SPList result = null;
		if (!flag)
		{
			Guid guid2 = checked(parentWeb.Lists.Add(SPUtility.GetLocalizedString("$Resources:spscore,ReportCenterOnet_ReportListInstanceName;", (string)null, (uint)parentWeb.Locale.LCID), SPUtility.GetLocalizedString("$Resources:spscore,ReportCenterOnet_ReportListInstanceDescription;", (string)null, (uint)parentWeb.Locale.LCID), "ReportsLibrary", "2510D73F-7109-4ccc-8A1C-314894DEEB3A", 433, (string)null));
			result = parentWeb.Lists[guid2];
		}
		return result;
	}

	private static void CreateSampleDashboard(SPWeb parentWeb, SPList reportsLibrary, SPFile sampleWorkbook)
	{
		SPFile val = null;
		string newKpiListUrl = null;
		try
		{
			val = DashboardPage.CreateDashboard(DashboardPage.DashboardLayout.TwoColumnVertical, "Sample Dashboard", null, null, StringResourceManager.GetStringWithCultureInfo((LocStringId)2434, parentWeb.Locale), string.Empty, reportsLibrary, DashboardPage.KpiListCreation.CreateNew, out newKpiListUrl);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(947352376u, ULSCat.msoulscat_SPS_BusinessData, ex, "Failed to create a sample dashboard in {0}.", parentWeb.ServerRelativeUrl);
			val = null;
		}
		if (val != null)
		{
			SPSite site = val.ParentFolder.ParentWeb.Site;
			CreateSampleDashboardWebParts(parentWeb, val, newKpiListUrl, KPIHelper.GetAsAbsoluteUrl(sampleWorkbook.ServerRelativePath.DecodedUrl, site));
			((SPItem)val.Item).Update();
			val.CheckIn(string.Empty, (SPCheckinType)1);
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "9ce3745c-a049-4e2f-86ca-14ed4cfedc03" })]
	private static void CreateSampleDashboardWebParts(SPWeb parentWeb, SPFile dashboardFile, string kpiListUrl, string excelWorkbookUrl)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Expected O, but got Unknown
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Expected O, but got Unknown
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Expected O, but got Unknown
		SPLimitedWebPartManager limitedWebPartManager = dashboardFile.GetLimitedWebPartManager(PersonalizationScope.Shared);
		SPSlicerChoicesWebPart sPSlicerChoicesWebPart = new SPSlicerChoicesWebPart();
		sPSlicerChoicesWebPart.FilterName = StringResourceManager.GetStringWithCultureInfo((LocStringId)2437, parentWeb.Locale);
		((Part)(object)sPSlicerChoicesWebPart).Title = StringResourceManager.GetStringWithCultureInfo((LocStringId)2437, parentWeb.Locale);
		sPSlicerChoicesWebPart.FilterMainControlWidthPixels = "0";
		sPSlicerChoicesWebPart.RequireSelection = false;
		sPSlicerChoicesWebPart.AllowMultipleSelections = false;
		((WebPart)(object)sPSlicerChoicesWebPart).TitleIconImageUrl = "/_layouts/images/wp_Filter.gif";
		((Part)(object)sPSlicerChoicesWebPart).ChromeType = PartChromeType.None;
		sPSlicerChoicesWebPart.StaticValues.Add(new FilterValuePair("A. Datars"));
		sPSlicerChoicesWebPart.StaticValues.Add(new FilterValuePair("H. Loza"));
		sPSlicerChoicesWebPart.StaticValues.Add(new FilterValuePair("J. Jamjureeruk"));
		sPSlicerChoicesWebPart.StaticValues.Add(new FilterValuePair("M. Piaseczny"));
		sPSlicerChoicesWebPart.StaticValues.Add(new FilterValuePair("P. Khot"));
		limitedWebPartManager.AddWebPart((WebPart)(object)sPSlicerChoicesWebPart, "FilterZone", 0);
		ContentEditorWebPart val = new ContentEditorWebPart();
		((Part)(object)val).ChromeType = PartChromeType.TitleOnly;
		((Part)(object)val).Title = StringResourceManager.GetStringWithCultureInfo((LocStringId)2435, parentWeb.Locale);
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("Content", "http://schemas.microsoft.com/WebPart/v2/ContentEditor");
		xmlElement.InnerXml = "<![CDATA[" + StringResourceManager.GetStringWithCultureInfo((LocStringId)2436, parentWeb.Locale) + "]]>";
		val.Content = xmlElement;
		limitedWebPartManager.AddWebPart((WebPart)(object)val, "TopLeftZone", 0);
		ContactFieldControl contactFieldControl = new ContactFieldControl();
		((WebPart)contactFieldControl).FrameType = (FrameType)2;
		((Part)(object)contactFieldControl).Title = StringResourceManager.GetStringWithCultureInfo((LocStringId)2438, parentWeb.Locale);
		contactFieldControl.Contact = ((SPMember)dashboardFile.ParentFolder.ParentWeb.CurrentUser).ID;
		limitedWebPartManager.AddWebPart((WebPart)(object)contactFieldControl, "TopRightZone", 0);
		KPIListWebPart kPIListWebPart = new KPIListWebPart();
		((Part)(object)kPIListWebPart).Title = StringResourceManager.GetStringWithCultureInfo((LocStringId)2439, parentWeb.Locale);
		((Part)(object)kPIListWebPart).ChromeType = PartChromeType.TitleOnly;
		kPIListWebPart.AlwaysShowFullToolbar = true;
		kPIListWebPart.ListURL = kpiListUrl;
		limitedWebPartManager.AddWebPart((WebPart)(object)kPIListWebPart, "TopRightZone", 1);
		SPList list = dashboardFile.ParentFolder.ParentWeb.GetList(kpiListUrl);
		SPListItem val2 = list.AddItem();
		((SPItem)val2)["ContentTypeId"] = (object)new SPContentTypeId("0x00A7470EADF4194e2e9ED1031B61DA088403");
		((SPItem)val2).Update();
		ExcelKpi excelKpi = (ExcelKpi)KpiFactory.GetKpi(val2);
		excelKpi.Title = StringResourceManager.GetStringWithCultureInfo((LocStringId)2443, parentWeb.Locale);
		excelKpi.DataSource = excelWorkbookUrl;
		excelKpi.ValueCell = "Z";
		excelKpi.LowerValuesAreBetter = true;
		excelKpi.Goal = 150.0;
		excelKpi.GoalFromWorkbook = false;
		excelKpi.Warning = 200.0;
		excelKpi.WarningFromWorkbook = false;
		excelKpi.CachingEnabled = false;
		((SPItem)excelKpi.ListItem).Update();
		SPListItem val3 = list.AddItem();
		((SPItem)val3)["ContentTypeId"] = (object)new SPContentTypeId("0x00A7470EADF4194e2e9ED1031B61DA088403");
		((SPItem)val3).Update();
		ExcelKpi excelKpi2 = (ExcelKpi)KpiFactory.GetKpi(val3);
		excelKpi2.Title = StringResourceManager.GetStringWithCultureInfo((LocStringId)2445, parentWeb.Locale);
		excelKpi2.DataSource = excelWorkbookUrl;
		excelKpi2.ValueCell = "Y";
		excelKpi2.LowerValuesAreBetter = false;
		excelKpi2.Goal = 5.0;
		excelKpi2.GoalFromWorkbook = false;
		excelKpi2.Warning = 2.0;
		excelKpi2.WarningFromWorkbook = false;
		excelKpi2.CachingEnabled = false;
		((SPItem)excelKpi2.ListItem).Update();
		ExcelWebRenderer val4 = new ExcelWebRenderer();
		val4.WorkbookUri = excelWorkbookUrl;
		((Part)(object)val4).ChromeType = PartChromeType.TitleOnly;
		val4.AutoGenerateTitle = false;
		((Part)(object)val4).Title = StringResourceManager.GetStringWithCultureInfo((LocStringId)2440, parentWeb.Locale);
		((WebPart)val4).Height = "280px";
		limitedWebPartManager.AddWebPart((WebPart)(object)val4, "MiddleLeftZone", 0);
		ExcelWebRenderer val5 = new ExcelWebRenderer();
		val5.WorkbookUri = excelWorkbookUrl;
		((Part)(object)val5).ChromeType = PartChromeType.TitleOnly;
		val5.AutoGenerateTitle = false;
		((Part)(object)val5).Title = StringResourceManager.GetStringWithCultureInfo((LocStringId)2441, parentWeb.Locale);
		((WebPart)val5).Height = "170px";
		val5.AllowPivotSpecificOperations = true;
		val5.VisibleItem = "B";
		limitedWebPartManager.AddWebPart((WebPart)(object)val5, "MiddleLeftZone", 1);
		ExcelWebRenderer val6 = new ExcelWebRenderer();
		val6.WorkbookUri = excelWorkbookUrl;
		((Part)(object)val6).ChromeType = PartChromeType.TitleOnly;
		val6.AutoGenerateTitle = false;
		((Part)(object)val6).Title = StringResourceManager.GetStringWithCultureInfo((LocStringId)2442, parentWeb.Locale);
		((WebPart)val6).Height = "485px";
		val6.AllowPivotSpecificOperations = true;
		val6.VisibleItem = "CC";
		limitedWebPartManager.AddWebPart((WebPart)(object)val6, "MiddleRightZone", 0);
		ConnectFilterToEwr(limitedWebPartManager, sPSlicerChoicesWebPart, val5, "PP", excelWorkbookUrl);
		ConnectFilterToEwr(limitedWebPartManager, sPSlicerChoicesWebPart, val6, "QQ", excelWorkbookUrl);
	}

	private static void ConnectFilterToEwr(SPLimitedWebPartManager wpManager, SPSlicerChoicesWebPart filter, ExcelWebRenderer ewr, string paramName, string workbookName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		TransformableFilterValuesToFilterValuesTransformer val = new TransformableFilterValuesToFilterValuesTransformer();
		val.MappedConsumerParameterName = paramName;
		ewr.WorkbookUri = workbookName;
		wpManager.SPConnectWebParts((WebPart)(object)filter, GetProviderConnectionPoint(wpManager, (WebPart)(object)filter, typeof(ITransformableFilterValues)), (WebPart)(object)ewr, GetConsumerConnectionPoint(wpManager, (WebPart)(object)ewr, typeof(IFilterValues)), (WebPartTransformer)(object)val);
	}

	private static ProviderConnectionPoint GetProviderConnectionPoint(SPLimitedWebPartManager wpManager, WebPart part, Type interfaceType)
	{
		foreach (ProviderConnectionPoint providerConnectionPoint in wpManager.GetProviderConnectionPoints(part))
		{
			if (providerConnectionPoint.InterfaceType == interfaceType)
			{
				return providerConnectionPoint;
			}
		}
		return null;
	}

	private static ConsumerConnectionPoint GetConsumerConnectionPoint(SPLimitedWebPartManager wpManager, WebPart part, Type interfaceType)
	{
		foreach (ConsumerConnectionPoint consumerConnectionPoint in wpManager.GetConsumerConnectionPoints(part))
		{
			if (consumerConnectionPoint.InterfaceType == interfaceType)
			{
				return consumerConnectionPoint;
			}
		}
		return null;
	}
}
