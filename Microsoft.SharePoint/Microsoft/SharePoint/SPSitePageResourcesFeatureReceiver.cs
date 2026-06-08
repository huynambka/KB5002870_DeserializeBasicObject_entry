using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200332B RID: 13099
	internal sealed class SPSitePageResourcesFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x17009EC1 RID: 40641
		// (get) Token: 0x0601EC16 RID: 125974 RVA: 0x00A96BA4 File Offset: 0x00A94DA4
		public SPLog Log
		{
			get
			{
				if (this.m_log == null)
				{
					this.m_log = SPLog.GetInstance(base.GetType());
				}
				return this.m_log;
			}
		}

		// Token: 0x0601EC17 RID: 125975 RVA: 0x00A96BC8 File Offset: 0x00A94DC8
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			SPFeature feature = properties.Feature;
			SPSite spsite = feature.Parent as SPSite;
			if (spsite == null)
			{
				ULS.SendTraceTag(20041889U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Not site feature");
				throw new SPException(SPResource.GetString("FeatureIsNotSiteScope", new object[0]));
			}
			if (string.Equals(upgradeActionName, "FixNewsFields", StringComparison.Ordinal))
			{
				ULS.SendTraceTag(20041890U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "FixNewsFields on {0}.", new object[] { spsite.Url });
				this.Log.InfoTag(20041891U, "Begin FixNewsFields() [SPSite Url=" + spsite.Url + "]");
				this.FixNewsFields(spsite);
				this.Log.InfoTag(20041920U, "End FixNewsFields()");
				return;
			}
			ULS.SendTraceTag(20041921U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Unknown action.");
		}

		// Token: 0x0601EC18 RID: 125976 RVA: 0x00A96CA4 File Offset: 0x00A94EA4
		private void FixNewsFields(SPSite site)
		{
			SPWeb rootWeb = site.RootWeb;
			if (rootWeb != null && rootWeb.Fields != null)
			{
				this.MakeFieldVisibleAndHideOnForms(rootWeb.Fields, SPSitePageResourcesFeatureReceiver.PromotedStateFieldId);
				this.MakeFieldVisibleAndHideOnForms(rootWeb.Fields, SPSitePageResourcesFeatureReceiver.FirstPublishedDateFieldId);
				this.MakeFieldVisibleAndHideOnForms(rootWeb.Fields, SPSitePageResourcesFeatureReceiver.CanvasContent1FieldId);
				this.MakeFieldVisibleAndHideOnForms(rootWeb.Fields, SPSitePageResourcesFeatureReceiver.BannerImageUrlFieldId);
				return;
			}
			this.Log.InfoTag(20041922U, "Root web or fields do not exist");
		}

		// Token: 0x0601EC19 RID: 125977 RVA: 0x00A96D20 File Offset: 0x00A94F20
		private static void SetCanToggleHidden(SPField field, bool canToggleHidden, SPLog log)
		{
			ULS.SendTraceTag(20041923U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SetCanToggleHidden: Begin. field = {0} ({1}), canToggleHidden = {2}", new object[]
			{
				field.Title,
				field.Id.ToString(),
				canToggleHidden.ToString()
			});
			string schemaXml = field.SchemaXml;
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(schemaXml)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20041924U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SetCanToggleHidden: XmlDocument.LoadXml threw.  Removing control characters.  Exception: {0}", new object[] { ex.ToString() });
				using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(SPStringUtility.RemoveControlChars(schemaXml))))
				{
					xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader2);
				}
			}
			XmlNode documentElement = xmlDocument.DocumentElement;
			XmlAttributeCollection attributes = documentElement.Attributes;
			XmlNode namedItem = attributes.GetNamedItem("CanToggleHidden");
			bool flag = false;
			if (namedItem == null)
			{
				ULS.SendTraceTag(20041925U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SetCanToggleHidden: CanToggleHidden is currently not set.");
				XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("CanToggleHidden");
				xmlAttribute.Value = canToggleHidden.ToString().ToUpper();
				attributes.SetNamedItem(xmlAttribute);
				flag = true;
			}
			else if (!field.CanToggleHidden.Equals(canToggleHidden))
			{
				ULS.SendTraceTag(20041926U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SetCanToggleHidden: CanToggleHidden is currently set to '{0}'. Updating.", new object[] { namedItem.Value });
				namedItem.Value = canToggleHidden.ToString().ToUpper();
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(20041927U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SetCanToggleHidden: field = {0} ({1}), canToggleHidden is already = {2}.  No update required.", new object[]
				{
					field.Title,
					field.Id.ToString(),
					canToggleHidden.ToString()
				});
			}
			if (flag)
			{
				bool @sealed = field.Sealed;
				field.PushChangesToLists = true;
				if (@sealed)
				{
					field.Sealed = false;
				}
				field.SchemaXml = xmlDocument.OuterXml;
				ULS.SendTraceTag(20041928U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SetCanToggleHidden: updating field");
				field.Update(true);
				if (@sealed)
				{
					field.Sealed = true;
				}
			}
			ULS.SendTraceTag(20041929U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SetCanToggleHidden: End. field = {0} ({1}), canToggleHidden = {2}", new object[]
			{
				field.Title,
				field.Id.ToString(),
				canToggleHidden.ToString()
			});
		}

		// Token: 0x0601EC1A RID: 125978 RVA: 0x00A96FE8 File Offset: 0x00A951E8
		private void MakeFieldVisibleAndHideOnForms(SPFieldCollection fields, Guid fieldId)
		{
			ULS.SendTraceTag(20041930U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Upgrade field {0}", new object[] { fieldId });
			SPField fieldById = fields.GetFieldById(fieldId, false);
			if (fieldById != null)
			{
				bool flag = false;
				ULS.SendTraceTag(20041931U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "CanToggleHidden:{0}", new object[] { fieldById.CanToggleHidden });
				if (!fieldById.CanToggleHidden)
				{
					SPSitePageResourcesFeatureReceiver.SetCanToggleHidden(fieldById, true, this.Log);
					flag = true;
				}
				fieldById.Hidden = false;
				fieldById.ShowInNewForm = new bool?(false);
				fieldById.ShowInEditForm = new bool?(false);
				fieldById.ShowInDisplayForm = new bool?(false);
				fieldById.ShowInViewForms = new bool?(false);
				fieldById.ShowInListSettings = new bool?(false);
				fieldById.ShowInVersionHistory = false;
				ULS.SendTraceTag(20041932U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Updating field");
				fieldById.Update(true);
				if (flag)
				{
					ULS.SendTraceTag(20041933U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Set CanToggleHidden to false");
					SPSitePageResourcesFeatureReceiver.SetCanToggleHidden(fieldById, false, this.Log);
					return;
				}
			}
			else
			{
				ULS.SendTraceTag(20041934U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Field not found {0}", new object[] { fieldId });
			}
		}

		// Token: 0x040193CB RID: 103371
		internal const string XmlAttrCanToggleHidden = "CanToggleHidden";

		// Token: 0x040193CC RID: 103372
		internal static readonly Guid PromotedStateFieldId = new Guid("{F5AD16A2-85BE-46B2-B5F0-2BB8B4A5074A}");

		// Token: 0x040193CD RID: 103373
		internal static readonly Guid FirstPublishedDateFieldId = new Guid("{C84F8697-331E-457D-884A-C4FB8F30EA74}");

		// Token: 0x040193CE RID: 103374
		internal static readonly Guid CanvasContent1FieldId = new Guid("{4966388E-6E12-4BC6-8990-5B5B66153EAE}");

		// Token: 0x040193CF RID: 103375
		internal static readonly Guid BannerImageUrlFieldId = new Guid("{5BAF6DB5-9D25-4738-B15E-DB5789298E82}");

		// Token: 0x040193D0 RID: 103376
		private SPLog m_log;
	}
}
