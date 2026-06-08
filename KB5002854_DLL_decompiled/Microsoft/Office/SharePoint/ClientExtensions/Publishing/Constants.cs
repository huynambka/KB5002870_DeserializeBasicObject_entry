using System;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal static class Constants
{
	internal const string PublishListUrl = "PublishedClientExtensions";

	internal const int PublishListTemplateTypeId = 907;

	internal const string DefaultOfficeApplication = "Outlook";

	internal const string DefaultAddInName = "OutlookAddIn1";

	internal const int DefaultAddInLoadBehavior = 3;

	internal const string DefaultVersion = "1.0.0.0";

	internal const string DefaultSolutionName = "Solution1";

	internal const string DefaultSolutionId = "123456789";

	internal const string GrooveApplication = "Groove";

	internal const string PropertyNamePublishedVersion = "Client_PublishedVersion";

	internal const string WSSWorkerProcessGroupName = "WSS_WPG";

	internal const string DesignListUrl = "ClientExtensions";

	internal const string ApplicationSettingListUrl = "ApplicationSettings";

	internal const int DesignListTemplateTypeId = 905;

	internal const string NameFieldName = "Name";

	internal const string DesignSolutionListUrl = "ApplicationComponents";

	internal const int DesignSolutionListTemplateTypeId = 908;

	internal const string EntryPointConfigurationListUrl = "BusinessDataAddins";

	internal const int EntryPointConfigurationListTemplateTypeId = 902;

	internal const string DefaultAddInFolderUrl = "Addins";

	internal const string SolutionFolderUrl = "Solution";

	internal const string DefaultLanguage = "neutral";

	internal const string DefaultProcessorArchitecture = "msil";

	internal const string AddInDeployManifestFileExtension = ".vsto";

	internal const string SolutionDeployManifestFileExtension = ".oba";

	internal const string ApplicationManifestFileExtension = ".manifest";

	internal const string MapFileExtension = ".deploy";

	internal const string AddInDeployManifestFileExtensionName = "vsto";

	internal const string SolutionDeployManifestFileExtensionName = "oba";

	internal const string ApplicationManifestFileExtensionName = "manifest";

	internal const string MapFileExtensionName = "deploy";

	internal const string AutoLayoutFolderName = "AutoLayout";

	internal const string GetItemByNameQuery = "<Where><Eq><FieldRef Name='{0}'/><Value Type='Text'>{1}</Value></Eq></Where>";

	internal const string PostActionAssemblyName = "Microsoft.Office.BusinessApplications.Runtime";

	internal const string AddInPostActionClassName = "Microsoft.Office.BusinessApplications.Runtime.DeploymentAction.AddInsDeploymentAction";

	internal const string SolutionPostActionClassName = "Microsoft.Office.BusinessApplications.Runtime.DeploymentAction.SolutionDeploymentAction";

	internal const string OobOutlookAddInAssemblyName = "Microsoft.Office.BusinessApplications.RuntimeUi";

	internal const string OobOutlookAddInClassName = "Microsoft.Office.BusinessApplications.Runtime.OutlookAddIn";

	internal const string OobWordAddInAssemblyName = "Microsoft.Office.BusinessApplications.WordDocument";

	internal const string OobWordAddInClassName = "Microsoft.Office.BusinessApplications.Runtime.WordDocument";

	internal const string DummyAddInAssemblyName = "Microsoft.Office.BusinessApplications.Runtime";

	internal const string DummyAddInClassName = "Microsoft.Office.BusinessApplications.Runtime.OutlookAddIn";

	internal const string InfoPathAssembleStrongName = "Microsoft.Office.InfoPath.Server, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	internal const string BrowserFormWebPartTypeName = "Microsoft.Office.InfoPath.Server.Controls.WebUI.BrowserFormWebPart";

	internal const string XsnLocationPropertyName = "FormLocation";

	internal const string DontSaveInTemplatePropertyName = "DontSaveInTemplate";

	internal static readonly string[] OfficeApplicationNames = new string[2] { "Outlook", "Word" };

	internal static readonly Guid SimpleSolutionFeatureGuid = new Guid("D250636F-0A26-4019-8425-A5232D592C01");

	internal static readonly Guid OfficeApplicationFieldId = new Guid("{B4032303-6679-4a7e-95AD-333705D79F12}");

	internal static readonly Guid OfficeItemTypeFieldId = new Guid("{7D23CE85-FB16-4aed-B08E-D4D3EC9E42CC}");

	internal static readonly Guid OIRFileFieldId = new Guid("{616187B1-CFD5-48ac-9819-9D1E2558176E}");

	internal static readonly Guid SettingIdFieldId = new Guid("{04763C65-07D2-4502-A048-461F67BC8D32}");

	internal static readonly Guid SettingValueFieldId = new Guid("{60D4D45C-0CD9-48c3-AC24-07197347F92E}");

	internal static readonly Guid ClassNameFieldId = new Guid("{C557A51F-A9E5-46aa-B4A8-3BE4C1ED2B0E}");

	internal static readonly Guid AssemblyNameFieldId = new Guid("{06D81EC4-961F-42e4-A76B-EBEC1F7FB01C}");

	internal static readonly Guid AssemblyVersionFieldId = new Guid("{ADED3085-6AD9-4f5a-A4A9-10EE42F5624A}");

	internal static readonly Guid AssemblyPublicKeyTokenFieldId = new Guid("{64446C6D-B463-4a15-90ED-CB2BA7899457}");

	internal static readonly Guid AssemlyProcessorArchitectureFieldId = new Guid("{3A8DEE87-BA49-450f-AB6A-CCD1EAAC05E5}");

	internal static readonly Guid OfficeApplicationTypeFieldId = new Guid("{43AC98E5-BD25-485a-98F6-04C51E9F06DB}");
}
