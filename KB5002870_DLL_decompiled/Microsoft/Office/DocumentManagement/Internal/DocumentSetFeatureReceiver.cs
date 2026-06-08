using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.DocumentManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DocumentSetFeatureReceiver : SPFeatureReceiver
{
	private const string propertiesWebPartRelativeUrl = "/_catalogs/wp/documentsetproperties.dwp";

	private const string contentWebPartRelativeUrl = "/_catalogs/wp/documentsetcontents.dwp";

	private const string webPartZoneTop = "WebPartZone_Top";

	private const string webPartZoneCenterMain = "WebPartZone_CenterMain";

	private const int webPartZoneIndex = 2;

	private const uint propertiesWebPartUlsTag = 892694891u;

	private const uint contentsWebPartUlsTag = 892694892u;

	private static Guid s_guidUseSPResourcePath = new Guid("{86DFE66B-9E55-4975-B913-F499A4385A24}");

	[SuppressPoundPercentUnsafeRef(new string[] { "0ddeba9e-e53e-456c-a84f-9d371e2b5958", "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		ULS.SendTraceTag(892694837u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentSet FeatureActivating: start");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			return;
		}
		try
		{
			if (DocumentId.IsFeatureEnabled(val) && DocumentId.IsAssignmentEnabled(val))
			{
				DocumentId.EnableAssignment(val, string.Empty, fEnable: true, fScheduleAssignment: false, fOverwriteExistingIds: false, fDocsetCtUpdateOnly: true);
			}
			SPSite val2 = new SPSite(val.ID);
			try
			{
				SPWeb rootWeb = val2.RootWeb;
				try
				{
					SPContentTypeCollection contentTypes = rootWeb.ContentTypes;
					SPContentType val3 = contentTypes[DlcContentTypeIds.DocumentSet];
					if (val3 != null)
					{
						if (SPImportContext.Current.IsRunning)
						{
							return;
						}
						SPResourcePath welcomePagePath = DocumentSetTemplate.GetWelcomePagePath(DlcContentTypeIds.DocumentSet);
						string decodedUrl = welcomePagePath.DecodedUrl;
						byte[] array = File.ReadAllBytes(SPUtility.GetVersionedGenericSetupPath("Template\\Features\\DocumentSet\\" + decodedUrl, val2.CompatibilityLevel));
						SPFolder resourceFolder = val3.ResourceFolder;
						SPFile val5;
						if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSetFeatureReceiver.FeatureActivatedKillSwitchId"))
						{
							SPFileCollectionAddParameters val4 = new SPFileCollectionAddParameters();
							val4.Overwrite = true;
							val5 = resourceFolder.Files.Add(welcomePagePath, array, val4);
						}
						else
						{
							val5 = resourceFolder.Files.Add(decodedUrl, array, true);
						}
						ULS.SendTraceTag(892694888u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet FeatureActivating: {0} copied to {1}", decodedUrl, resourceFolder);
						DocumentSetTemplate documentSetTemplate = DocumentSetTemplate.GetDocumentSetTemplate(val3);
						documentSetTemplate.AllowedContentTypes.Add(SPBuiltInContentTypeId.Document);
						CommonUtility.AddEventHandler(val3, "DocumentSet ItemUpdated", typeof(DocumentSetEventReceiver), (SPEventReceiverType)10002, 100, (SPEventReceiverSynchronization)1);
						CommonUtility.AddEventHandler(val3, "DocumentSet ItemAdded", typeof(DocumentSetItemsEventReceiver), (SPEventReceiverType)10001, 100, (SPEventReceiverSynchronization)1);
						CommonUtility.AddEventHandler(val3, "DocumentSet ItemAdding", typeof(DocumentSetItemsEventReceiver), (SPEventReceiverType)1, 100, (SPEventReceiverSynchronization)1);
						CommonUtility.AddEventHandler(val3, "DocumentSet ItemUpdating", typeof(DocumentSetItemsEventReceiver), (SPEventReceiverType)2, 100, (SPEventReceiverSynchronization)1);
						documentSetTemplate.Update(bPushDown: true);
						SPLimitedWebPartManager limitedWebPartManager = rootWeb.GetLimitedWebPartManager(val5.Url, PersonalizationScope.Shared);
						try
						{
							bool flag = false;
							bool flag2 = false;
							bool flag3 = false;
							foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
							{
								if (!flag || !flag2 || !flag3)
								{
									if (item.GetType() == typeof(ImageWebPart))
									{
										flag = true;
										ULS.SendTraceTag(19962075u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentSet FeatureActivating: Found the Image Web Part on the Document Set Homepage; not adding.");
									}
									if (item.GetType() == typeof(DocumentSetPropertiesWebPart))
									{
										flag2 = true;
										ULS.SendTraceTag(19962076u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentSet FeatureActivating: Found the Properties Web Part on the Document Set Homepage; not adding.");
									}
									if (item.GetType() == typeof(DocumentSetContentsWebPart))
									{
										flag3 = true;
										ULS.SendTraceTag(19962077u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentSet FeatureActivating: Found the Content Web Part on the Document Set Homepage; not adding.");
									}
									continue;
								}
								break;
							}
							if (!flag)
							{
								AddImageWebPart(limitedWebPartManager);
							}
							if (!flag2)
							{
								AddDocumentSetWebPart(limitedWebPartManager, rootWeb, "/_catalogs/wp/documentsetproperties.dwp", "idDocSetPropertiesWebPart", "WebPartZone_Top", 2, 892694891u);
							}
							if (!flag3)
							{
								AddDocumentSetWebPart(limitedWebPartManager, rootWeb, "/_catalogs/wp/documentsetcontents.dwp", "idDocSetContentsWebPart", "WebPartZone_CenterMain", 2, 892694892u);
							}
						}
						finally
						{
							((IDisposable)limitedWebPartManager)?.Dispose();
						}
					}
					else
					{
						ULS.SendTraceTag(892694897u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet FeatureActivating: Document Set content type missing.");
					}
				}
				finally
				{
					((IDisposable)rootWeb)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(892695092u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet FeatureActivating: throws exception: {0}. Stacktrace: {1}.", ex.Message, ex.StackTrace);
			throw;
		}
		ULS.SendTraceTag(892695094u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentSet FeatureActivating: end");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		ULS.SendTraceTag(845380149u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentSet FeatureDeactivating: start");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			return;
		}
		bool flag = false;
		try
		{
			SPContentTypeCollection contentTypes = val.RootWeb.ContentTypes;
			SPContentType val2 = contentTypes[DlcContentTypeIds.DocumentSet];
			if (val2 != null)
			{
				IList<SPContentTypeUsage> usages = SPContentTypeUsage.GetUsages(val2);
				if (usages.Count > 0)
				{
					flag = true;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(943092341u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet FeatureDeactivating: throws exception: {0}. Stacktrace: {1}.", ex.Message, ex.StackTrace);
		}
		if (flag)
		{
			ULS.SendTraceTag(845380150u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentSet FeatureDeactivating: Cannot deactivate because the Document Set content type is in use.");
			throw new SPException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSet_DocSetCTInUse, CultureInfo.CurrentUICulture));
		}
		ULS.SendTraceTag(845380193u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentSet FeatureDeactivating: end");
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	private static void AddImageWebPart(SPLimitedWebPartManager wpManager)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		if (wpManager == null)
		{
			throw new ArgumentNullException("wpManager");
		}
		ImageWebPart val = new ImageWebPart();
		val.ImageLink = "/_layouts/images/docset_welcomepage_big.png";
		wpManager.AddWebPart((WebPart)(object)val, "WebPartZone_TopLeft", 1);
		ULS.SendTraceTag(930445874u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet FeatureActivating: ImageWebPart added to the welcome page");
	}

	private static void AddDocumentSetWebPart(SPLimitedWebPartManager wpManager, SPWeb web, string webPartRelativeUrl, string documentSetWebPartId, string zoneId, int zoneIndex, uint ulsTag)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (wpManager == null)
		{
			throw new ArgumentNullException("wpManager");
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		string text = web.Url + webPartRelativeUrl;
		string fileAsString = web.GetFileAsString(text);
		WebPart webPart;
		using (StringReader input = new StringReader(fileAsString))
		{
			XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			string text2 = default(string);
			webPart = wpManager.ImportWebPart((XmlReader)xmlTextReader, ref text2);
			if (webPart == null)
			{
				throw new WebPartPageUserException(text2);
			}
			webPart.ID = documentSetWebPartId;
		}
		wpManager.AddWebPart(webPart, zoneId, zoneIndex);
		ULS.SendTraceTag(ulsTag, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet FeatureActivating: {0} added to the welcome page", webPart.Title);
	}
}
