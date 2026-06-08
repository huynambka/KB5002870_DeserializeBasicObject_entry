using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPSitePageResourcesFeatureReceiver : SPFeatureReceiver
{
	internal const string XmlAttrCanToggleHidden = "CanToggleHidden";

	internal static readonly Guid PromotedStateFieldId = new Guid("{F5AD16A2-85BE-46B2-B5F0-2BB8B4A5074A}");

	internal static readonly Guid FirstPublishedDateFieldId = new Guid("{C84F8697-331E-457D-884A-C4FB8F30EA74}");

	internal static readonly Guid CanvasContent1FieldId = new Guid("{4966388E-6E12-4BC6-8990-5B5B66153EAE}");

	internal static readonly Guid BannerImageUrlFieldId = new Guid("{5BAF6DB5-9D25-4738-B15E-DB5789298E82}");

	private SPLog m_log;

	public SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(GetType());
			}
			return m_log;
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		SPFeature feature = properties.Feature;
		if (!(feature.Parent is SPSite sPSite))
		{
			ULS.SendTraceTag(20041889u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Not site feature");
			throw new SPException(SPResource.GetString("FeatureIsNotSiteScope"));
		}
		if (string.Equals(upgradeActionName, "FixNewsFields", StringComparison.Ordinal))
		{
			ULS.SendTraceTag(20041890u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "FixNewsFields on {0}.", sPSite.Url);
			Log.InfoTag(20041891u, "Begin FixNewsFields() [SPSite Url=" + sPSite.Url + "]");
			FixNewsFields(sPSite);
			Log.InfoTag(20041920u, "End FixNewsFields()");
		}
		else
		{
			ULS.SendTraceTag(20041921u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Unknown action.");
		}
	}

	private void FixNewsFields(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null && rootWeb.Fields != null)
		{
			MakeFieldVisibleAndHideOnForms(rootWeb.Fields, PromotedStateFieldId);
			MakeFieldVisibleAndHideOnForms(rootWeb.Fields, FirstPublishedDateFieldId);
			MakeFieldVisibleAndHideOnForms(rootWeb.Fields, CanvasContent1FieldId);
			MakeFieldVisibleAndHideOnForms(rootWeb.Fields, BannerImageUrlFieldId);
		}
		else
		{
			Log.InfoTag(20041922u, "Root web or fields do not exist");
		}
	}

	private static void SetCanToggleHidden(SPField field, bool canToggleHidden, SPLog log)
	{
		ULS.SendTraceTag(20041923u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SetCanToggleHidden: Begin. field = {0} ({1}), canToggleHidden = {2}", field.Title, field.Id.ToString(), canToggleHidden.ToString());
		string schemaXml = field.SchemaXml;
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(schemaXml));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20041924u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SetCanToggleHidden: XmlDocument.LoadXml threw.  Removing control characters.  Exception: {0}", ex.ToString());
			using XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(SPStringUtility.RemoveControlChars(schemaXml)));
			xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader2);
		}
		XmlNode documentElement = xmlDocument.DocumentElement;
		XmlAttributeCollection attributes = documentElement.Attributes;
		XmlNode namedItem = attributes.GetNamedItem("CanToggleHidden");
		bool flag = false;
		if (namedItem == null)
		{
			ULS.SendTraceTag(20041925u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SetCanToggleHidden: CanToggleHidden is currently not set.");
			XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("CanToggleHidden");
			xmlAttribute.Value = canToggleHidden.ToString().ToUpper();
			attributes.SetNamedItem(xmlAttribute);
			flag = true;
		}
		else if (!field.CanToggleHidden.Equals(canToggleHidden))
		{
			ULS.SendTraceTag(20041926u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SetCanToggleHidden: CanToggleHidden is currently set to '{0}'. Updating.", namedItem.Value);
			namedItem.Value = canToggleHidden.ToString().ToUpper();
			flag = true;
		}
		else
		{
			ULS.SendTraceTag(20041927u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SetCanToggleHidden: field = {0} ({1}), canToggleHidden is already = {2}.  No update required.", field.Title, field.Id.ToString(), canToggleHidden.ToString());
		}
		if (flag)
		{
			bool flag2 = field.Sealed;
			field.PushChangesToLists = true;
			if (flag2)
			{
				field.Sealed = false;
			}
			field.SchemaXml = xmlDocument.OuterXml;
			ULS.SendTraceTag(20041928u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SetCanToggleHidden: updating field");
			field.Update(pushChangesToLists: true);
			if (flag2)
			{
				field.Sealed = true;
			}
		}
		ULS.SendTraceTag(20041929u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SetCanToggleHidden: End. field = {0} ({1}), canToggleHidden = {2}", field.Title, field.Id.ToString(), canToggleHidden.ToString());
	}

	private void MakeFieldVisibleAndHideOnForms(SPFieldCollection fields, Guid fieldId)
	{
		ULS.SendTraceTag(20041930u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Upgrade field {0}", fieldId);
		SPField fieldById = fields.GetFieldById(fieldId, bThrowException: false);
		if (fieldById != null)
		{
			bool flag = false;
			ULS.SendTraceTag(20041931u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "CanToggleHidden:{0}", fieldById.CanToggleHidden);
			if (!fieldById.CanToggleHidden)
			{
				SetCanToggleHidden(fieldById, canToggleHidden: true, Log);
				flag = true;
			}
			fieldById.Hidden = false;
			fieldById.ShowInNewForm = false;
			fieldById.ShowInEditForm = false;
			fieldById.ShowInDisplayForm = false;
			fieldById.ShowInViewForms = false;
			fieldById.ShowInListSettings = false;
			fieldById.ShowInVersionHistory = false;
			ULS.SendTraceTag(20041932u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Updating field");
			fieldById.Update(pushChangesToLists: true);
			if (flag)
			{
				ULS.SendTraceTag(20041933u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Set CanToggleHidden to false");
				SetCanToggleHidden(fieldById, canToggleHidden: false, Log);
			}
		}
		else
		{
			ULS.SendTraceTag(20041934u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Field not found {0}", fieldId);
		}
	}
}
