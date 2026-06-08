using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPDocumentConverterElement : SPElementDefinition
{
	public static string RootTag => "DocumentConverter";

	public string Name => GetRootAttrVal("Name");

	public string App => GetRootAttrVal("App");

	public string From => GetRootAttrVal("From");

	public string To => GetRootAttrVal("To");

	public string ConverterUIPage => GetRootAttrVal("ConverterUIPage");

	public string ConverterSpecificSettingsUI => GetRootAttrVal("ConverterSpecificSettingsUI");

	public string ConverterSettingsForContentType => GetRootAttrVal("ConverterSettingsForContentType");

	internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
	{
		if (!(webApp == null))
		{
			SPDocumentConverter sPDocumentConverter = new SPDocumentConverter(Guid.NewGuid(), Name, webApp);
			sPDocumentConverter.ConverterId = new Guid(base.Id);
			webApp.DocumentConverters.Add(sPDocumentConverter);
			SQM.SetDpValue(SQMDP.DATAID_DOCCONVINSTALLED, (uint)webApp.DocumentConverters.Count);
			base.ElementActivated(props, sqlcmdAppendOnly, webApp, site, web, fForce);
		}
	}

	internal override void ElementDeactivating(SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
	{
		if (!(webApp == null))
		{
			webApp.DocumentConverters.RemoveConverter(new Guid(base.Id));
			SQM.SetDpValue(SQMDP.DATAID_DOCCONVINSTALLED, (uint)webApp.DocumentConverters.Count);
			base.ElementDeactivating(sqlcmdAppendOnly, webApp, site, web, fForce);
		}
	}
}
