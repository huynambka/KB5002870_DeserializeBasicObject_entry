using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Microsoft.Office.Server.Internal.Charting.WebParts.Properties;

[CompilerGenerated]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "8.0.0.0")]
internal sealed class Settings : ApplicationSettingsBase
{
	private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());

	public static Settings Default => defaultInstance;

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("http://sps2007/_vti_bin/excelservice.asmx")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	public string SharePoint_Charting_WebParts_ExcelWebService_ExcelService => (string)this["SharePoint_Charting_WebParts_ExcelWebService_ExcelService"];
}
