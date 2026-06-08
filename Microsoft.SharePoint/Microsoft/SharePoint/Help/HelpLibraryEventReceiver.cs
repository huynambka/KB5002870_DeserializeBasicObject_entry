using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Help
{
	// Token: 0x02001AEA RID: 6890
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class HelpLibraryEventReceiver : SPItemEventReceiver
	{
		// Token: 0x06011277 RID: 70263 RVA: 0x006A6A74 File Offset: 0x006A4C74
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public override void ItemAdding(SPItemEventProperties properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			this.ValidateItemInHierarchy(properties);
		}

		// Token: 0x06011278 RID: 70264 RVA: 0x006A6A8B File Offset: 0x006A4C8B
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public override void ItemUpdating(SPItemEventProperties properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			this.ValidateItemInHierarchy(properties);
		}

		// Token: 0x06011279 RID: 70265 RVA: 0x006A6AA4 File Offset: 0x006A4CA4
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		private void ValidateItemInHierarchy(SPItemEventProperties properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			bool eventFiringEnabled = base.EventFiringEnabled;
			base.EventFiringEnabled = false;
			try
			{
				string text = properties.AfterProperties["ContentTypeId"] as string;
				SPContentTypeId spcontentTypeId = new SPContentTypeId(text);
				SPWeb web = properties.Web;
				SPList splist = web.Lists[properties.ListId];
				SPContentTypeCollection contentTypes = splist.ContentTypes;
				SPContentTypeId spcontentTypeId2 = contentTypes.BestMatch(new SPContentTypeId("0x01200096501358E9504b1a98FE7E8AC436060F"));
				SPContentType spcontentType = contentTypes[spcontentTypeId2];
				SPContentType spcontentType2 = contentTypes[spcontentTypeId];
				string name = spcontentType.Name;
				string name2 = spcontentType2.Name;
				string title = splist.Title;
				string text2 = properties.AfterProperties.Properties["Title"] as string;
				string text3 = properties.AfterUrl;
				text3 = text3.TrimStart(new char[] { '/' });
				string text4 = web.GetWebRelativeUrlFromUrl(splist.RootFolderUrl);
				text4 = text4.TrimStart(new char[] { '/' });
				string text5 = null;
				int num = -1;
				if (!string.IsNullOrEmpty(text3))
				{
					text5 = text3.Replace(text4, string.Empty);
					if (!string.IsNullOrEmpty(text5))
					{
						text5 = text5.TrimEnd(new char[] { '/' });
						text5 = text5.TrimStart(new char[] { '/' });
						num = text5.IndexOf('/');
					}
				}
				if (num > 0 && string.Compare(text5, text2, StringComparison.OrdinalIgnoreCase) != 0)
				{
					if (spcontentTypeId.IsChildOf(spcontentTypeId2))
					{
						string @string = SPResource.GetString("HelpErrorHcOnlyValidAtLibraryRoot", new object[] { text2, name2, title, name });
						ULS.SendTraceTag(1630629689U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "An error occured when adding or updating the item: {0}", new object[] { @string }) });
						throw new SPException(@string);
					}
				}
				else if (!spcontentTypeId.IsChildOf(spcontentTypeId2))
				{
					string string2 = SPResource.GetString("HelpErrorOnlyHcValidAtLibraryRoot", new object[] { text2, name2, title, name });
					ULS.SendTraceTag(1630629729U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "An error occured when adding or updating the item: {0}", new object[] { string2 }) });
					throw new SPException(string2);
				}
				properties.Status = SPEventReceiverStatus.Continue;
			}
			catch (SPException ex)
			{
				properties.Status = SPEventReceiverStatus.CancelWithError;
				properties.ErrorMessage = ex.Message;
			}
			finally
			{
				base.EventFiringEnabled = eventFiringEnabled;
			}
		}
	}
}
