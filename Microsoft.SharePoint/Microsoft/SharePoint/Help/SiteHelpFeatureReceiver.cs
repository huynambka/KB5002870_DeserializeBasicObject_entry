using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Help
{
	// Token: 0x02001AF2 RID: 6898
	internal class SiteHelpFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x060112BB RID: 70331 RVA: 0x006A9491 File Offset: 0x006A7691
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public override void FeatureInstalled(SPFeatureReceiverProperties properties)
		{
		}

		// Token: 0x060112BC RID: 70332 RVA: 0x006A9493 File Offset: 0x006A7693
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
		{
		}

		// Token: 0x060112BD RID: 70333 RVA: 0x006A9498 File Offset: 0x006A7698
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			using (SPSite spsite = properties.Feature.Parent as SPSite)
			{
				using (SPWeb rootWeb = spsite.RootWeb)
				{
					SPList splist = null;
					try
					{
						SPListTemplate splistTemplate = null;
						foreach (object obj in rootWeb.ListTemplates)
						{
							SPListTemplate splistTemplate2 = (SPListTemplate)obj;
							if (splistTemplate2.InternalName.Equals("HelpLibrary", StringComparison.OrdinalIgnoreCase))
							{
								splistTemplate = splistTemplate2;
							}
						}
						string text = "$Resources:core,HelpSiteHelpLibraryName;";
						string text2 = "$Resources:core,HelpSiteHelpLibraryDescription;";
						string text3 = splistTemplate.FeatureId.ToString();
						string localizedString = SPUtility.GetLocalizedString("$Resources:core,lists_Folder;", "core", rootWeb.Language);
						string text4 = localizedString + "/" + SPUtility.GetLocalizedString("$Resources:core,HelpSiteHelpLibraryFolder;", "core", rootWeb.Language);
						try
						{
							splist = rootWeb.GetList(rootWeb.GetServerRelativeUrlFromUrl(text4));
						}
						catch (ArgumentException)
						{
							splist = null;
						}
						catch (IOException)
						{
							splist = null;
						}
						if (splist == null)
						{
							Guid guid = rootWeb.Lists.Add(text, text2, text4, text3, (int)splistTemplate.Type, Convert.ToString(splistTemplate.Type, CultureInfo.InvariantCulture));
							splist = rootWeb.Lists[guid];
							splist.EnableAttachments = false;
							splist.ContentTypesEnabled = true;
							splist.EnableFolderCreation = false;
							splist.ForceCheckout = true;
							splist.OnQuickLaunch = false;
							splist.EnableVersioning = true;
							splist.EnableSchemaCaching = true;
							splist.Update();
						}
						if (splist.Fields.ContainsField("HelpCollectionIsOnByDefault"))
						{
							SPField fieldByInternalName = splist.Fields.GetFieldByInternalName("HelpCollectionIsOnByDefault");
							fieldByInternalName.DefaultValue = "TRUE";
							fieldByInternalName.Hidden = true;
							fieldByInternalName.Update(true);
						}
						splist.EventReceivers.Add(SPEventReceiverType.ItemAdding, typeof(HelpLibraryEventReceiver).Assembly.FullName, typeof(HelpLibraryEventReceiver).FullName);
						splist.EventReceivers.Add(SPEventReceiverType.ItemUpdating, typeof(HelpLibraryEventReceiver).Assembly.FullName, typeof(HelpLibraryEventReceiver).FullName);
						splist.Update();
						string webRelativeUrlFromUrl = rootWeb.GetWebRelativeUrlFromUrl(splist.RootFolderUrl);
						HelpContextManager.SetWebHelpUrl(rootWeb, webRelativeUrlFromUrl);
					}
					catch
					{
						if (splist != null)
						{
							rootWeb.Lists.Delete(splist.ID);
						}
						throw;
					}
				}
			}
		}

		// Token: 0x060112BE RID: 70334 RVA: 0x006A9794 File Offset: 0x006A7994
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
		{
			using (SPSite spsite = properties.Feature.Parent as SPSite)
			{
				using (SPWeb rootWeb = spsite.RootWeb)
				{
					string webHelpUrl = HelpContextManager.GetWebHelpUrl(rootWeb);
					if (string.IsNullOrEmpty(webHelpUrl) || string.Compare(webHelpUrl, HelpContextManager.ProductHelpLibraryUrl, StringComparison.OrdinalIgnoreCase) != 0)
					{
						HelpContextManager.DeleteSiteHelpUrl(rootWeb);
					}
				}
			}
		}
	}
}
