using System;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.AutoHostedAppLicensing
{
	// Token: 0x02001CBD RID: 7357
	internal class SPAutoHostedAppLicensingFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x17005891 RID: 22673
		// (get) Token: 0x06012397 RID: 74647 RVA: 0x007013D8 File Offset: 0x006FF5D8
		private SPLog Log
		{
			get
			{
				if (this.log == null)
				{
					this.log = SPLog.GetInstance(base.GetType());
				}
				return this.log;
			}
		}

		// Token: 0x06012398 RID: 74648 RVA: 0x007013FC File Offset: 0x006FF5FC
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			base.FeatureActivated(properties);
			using (SPSite spsite = (SPSite)properties.Feature.Parent)
			{
				using (SPWeb spweb = spsite.OpenWeb())
				{
					if (spweb.Features[GuidConstants.CorporateCatalogFeatureID] == null)
					{
						spweb.Features.Add(GuidConstants.CorporateCatalogFeatureID);
					}
					SPField spfield = null;
					foreach (object obj in spweb.Fields)
					{
						SPField spfield2 = (SPField)obj;
						if (spfield2.Id == AutoHostedAppLicensingConstants.AutoHostedAppLicensesAssignedFieldID)
						{
							spfield = spfield2;
							break;
						}
					}
					if (spfield == null)
					{
						this.Log.ErrorTag(2467137U, "Cannot find autohosted app licenses assigned field {0}.", new object[] { AutoHostedAppLicensingConstants.AutoHostedAppLicensesAssignedFieldID });
					}
					else
					{
						SPList corporateCatalogList = SPCorporateCuratedGalleryHelper.GetCorporateCatalogList(spweb, false);
						if (corporateCatalogList == null)
						{
							this.Log.ErrorTag(2467138U, "Cannot find app catalog list on site {0}.", new object[] { spweb.Url });
						}
						else
						{
							SPContentType spcontentType = corporateCatalogList.ContentTypes[corporateCatalogList.ContentTypes.BestMatch(new SPContentTypeId("0x01010C"))];
							if (corporateCatalogList == null)
							{
								this.Log.ErrorTag(2467139U, "Cannot find app catalog content type on list {0}.", new object[] { corporateCatalogList.ID });
							}
							else
							{
								corporateCatalogList.Fields.Add(spfield);
								corporateCatalogList.Update();
								this.Log.VerboseTag(2467140U, "List {0} updated.", new object[] { corporateCatalogList.ID });
								SPFieldLink spfieldLink = new SPFieldLink(spfield);
								spcontentType.ReadOnly = false;
								spcontentType.FieldLinks.Add(spfieldLink);
								spcontentType.ReadOnly = true;
								spcontentType.Update();
								this.Log.VerboseTag(2467141U, "Content Type {0} updated.", new object[] { spcontentType.Id });
								SPView defaultView = corporateCatalogList.DefaultView;
								defaultView.ViewFields.Add(spfield);
								defaultView.Update();
								this.Log.VerboseTag(2467142U, "Default View {0} updated .", new object[] { defaultView.ID });
							}
						}
					}
				}
			}
		}

		// Token: 0x0400BD7C RID: 48508
		private SPLog log;
	}
}
