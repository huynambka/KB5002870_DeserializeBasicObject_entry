using System;
using System.Globalization;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings
{
	// Token: 0x02002E83 RID: 11907
	internal sealed class MtgPageSettingsToolPart : MtgPagePropertiesToolPart
	{
		// Token: 0x0601CCDE RID: 117982 RVA: 0x009D4A84 File Offset: 0x009D2C84
		public MtgPageSettingsToolPart()
		{
			this.ChromeType = PartChromeType.None;
		}

		// Token: 0x0601CCDF RID: 117983 RVA: 0x009D4A94 File Offset: 0x009D2C94
		private void InitProps()
		{
			if (this.m_initedProps)
			{
				return;
			}
			SPDocumentLibrary homepageLib = MtgUtility.GetHomepageLib(base.Web);
			string serverRelativeUrlFromUrl = base.Web.GetServerRelativeUrlFromUrl(SPGlobal.GetVTIRequestUrl(this.Page.Request, base.Web.Request).ToString(), false, false);
			string text;
			string text2;
			Utility.SplitUrl(serverRelativeUrlFromUrl, out text, out text2);
			this.m_isLocal = SPUtility.StsCompareStrings("/" + text, base.Web.MeetingInformation.MakeInstanceFolder(homepageLib.RootFolder.ServerRelativeUrl));
			int num = text2.LastIndexOf('.');
			if (num > 0)
			{
				this.m_pageFileName = text2.Substring(0, num);
			}
			string text3 = homepageLib.RootFolder.Url;
			if (this.m_isLocal)
			{
				text3 = base.Web.MeetingInformation.MakeInstanceFolder(text3);
			}
			SPFolder folder = base.Web.GetFolder(text3);
			SPListItemCollection pageItems = MtgUtility.GetPageItems(homepageLib, folder);
			foreach (object obj in pageItems)
			{
				SPListItem splistItem = (SPListItem)obj;
				string text4 = splistItem.GetValue("FileRef").ToString();
				if (SPUtility.StsCompareStrings(text4, serverRelativeUrlFromUrl))
				{
					this.m_pageTitle = MtgUtility.GetLeafName(splistItem);
					this.m_id = splistItem.ID.ToString(CultureInfo.InvariantCulture);
				}
			}
			this.m_initedProps = true;
		}

		// Token: 0x0601CCE0 RID: 117984 RVA: 0x009D4C18 File Offset: 0x009D2E18
		protected override bool IsSettingsPane()
		{
			return true;
		}

		// Token: 0x0601CCE1 RID: 117985 RVA: 0x009D4C1B File Offset: 0x009D2E1B
		protected override string GetPageTitle()
		{
			this.InitProps();
			return this.m_pageTitle;
		}

		// Token: 0x0601CCE2 RID: 117986 RVA: 0x009D4C29 File Offset: 0x009D2E29
		protected override string GetPageFileName()
		{
			this.InitProps();
			return this.m_pageFileName;
		}

		// Token: 0x0601CCE3 RID: 117987 RVA: 0x009D4C37 File Offset: 0x009D2E37
		protected override string GetID()
		{
			this.InitProps();
			return this.m_id;
		}

		// Token: 0x0601CCE4 RID: 117988 RVA: 0x009D4C45 File Offset: 0x009D2E45
		protected override bool IsPageLocal()
		{
			this.InitProps();
			return this.m_isLocal;
		}

		// Token: 0x0601CCE5 RID: 117989 RVA: 0x009D4C53 File Offset: 0x009D2E53
		private void SetStateAsDirty()
		{
			this.m_initedProps = false;
		}

		// Token: 0x0601CCE6 RID: 117990 RVA: 0x009D4C5C File Offset: 0x009D2E5C
		public void OnApplyButtonClick()
		{
			this.ApplyChangesCore(true);
		}

		// Token: 0x0601CCE7 RID: 117991 RVA: 0x009D4C65 File Offset: 0x009D2E65
		public override void ApplyChanges()
		{
			this.ApplyChangesCore(false);
		}

		// Token: 0x0601CCE8 RID: 117992 RVA: 0x009D4C70 File Offset: 0x009D2E70
		internal void ApplyChangesCore(bool fApply)
		{
			if (MtgUtility.IsDefaultHomepage(base.Web, this.Page.Request))
			{
				return;
			}
			try
			{
				string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MtgTlPart_Title", SPRequestParameterSource.Form);
				base.ValidatePageName(ref value);
				SPDocumentLibrary homepageLib = MtgUtility.GetHomepageLib(base.Web);
				if (homepageLib != null)
				{
					string value2 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MtgTlPart_ID", SPRequestParameterSource.Form);
					string webRelativeUrlFromUrl = base.Web.GetWebRelativeUrlFromUrl(SPGlobal.GetVTIRequestUrl(this.Page.Request, base.Web.Request).ToString(), false, false);
					string text;
					string text2;
					Utility.SplitUrl(webRelativeUrlFromUrl, out text, out text2);
					bool flag = SPUtility.StsCompareStrings(text, base.Web.MeetingInformation.MakeInstanceFolder(homepageLib.RootFolder.Url));
					string text3 = homepageLib.RootFolder.Url;
					if (flag)
					{
						text3 = base.Web.MeetingInformation.MakeInstanceFolder(text3);
					}
					bool flag2 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MtgTlPart_PageScope", SPRequestParameterSource.Form) == "0";
					string text4 = string.Empty;
					if (fApply)
					{
						text4 = MtgUtility.GetOpenToolPaneQuery(this.Page);
					}
					if (flag != flag2)
					{
						int num = text2.IndexOf('?');
						if (num >= 0)
						{
							text2 = text2.Substring(0, num);
						}
						SPFile file = base.Web.GetFile(SPResourcePath.FromDecodedUrlUnsafe(text3 + "/" + text2, false));
						string text5 = homepageLib.RootFolder.Url;
						if (flag2)
						{
							text5 = base.Web.MeetingInformation.MakeInstanceFolder(text5);
						}
						SPFolder folder = base.Web.GetFolder(text5);
						SPListItemCollection pageItems = MtgUtility.GetPageItems(homepageLib, folder);
						string text6 = text5 + "/" + value + ".aspx";
						if (pageItems.Count >= 10)
						{
							string text7 = ((flag2 || base.Web.MeetingCount == 0 || base.Web.MeetingCount == 1) ? "MtgPageLocalScope" : "MtgPageGlobalScope");
							throw new WebPartPageUserException(WebPartPageResource.GetString("MtgPageLimit", new object[] { WebPartPageResource.GetString(text7) }));
						}
						file.MoveTo(text6);
						SPUtility.Redirect(MtgUtility.GetServerRelativeUrl(base.Web) + text6 + text4, SPRedirectFlags.Static, this.Context);
					}
					else
					{
						SPFolder folder2 = base.Web.GetFolder(text3);
						SPListItemCollection pageItems2 = MtgUtility.GetPageItems(homepageLib, folder2);
						for (int i = 0; i < pageItems2.Count; i++)
						{
							SPListItem splistItem = pageItems2[i];
							if (splistItem.ID == Convert.ToInt32(value2))
							{
								splistItem.SetValue("BaseName", value, true);
								splistItem.Update();
								this.SetStateAsDirty();
								break;
							}
						}
						SPUtility.Redirect(string.Concat(new string[]
						{
							MtgUtility.GetServerRelativeUrl(base.Web),
							text3,
							"/",
							value,
							".aspx",
							text4
						}), SPRedirectFlags.Static, this.Context);
					}
				}
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode == -2130575257 || (long)ex.ErrorCode == -2130245374L)
				{
					base.ParentToolPane.ErrorText = WebPartPageResource.GetString("MtgPageAlreadyExists");
				}
				else if (ex.ErrorCode == -2130575245 || ex.ErrorCode == -2130575312 || (long)ex.ErrorCode == -2130245264L)
				{
					base.ParentToolPane.ErrorText = WebPartPageResource.GetString("MtgInvalidCharsInPageName");
				}
				else
				{
					base.ParentToolPane.ErrorText = ex.Message;
				}
			}
			catch (WebPartPageUserException ex2)
			{
				base.ParentToolPane.ErrorText = ex2.Message;
			}
			catch
			{
				base.ParentToolPane.ErrorText = WebPartPageResource.GetString("MtgSettingsGenericError");
			}
		}

		// Token: 0x0401800F RID: 98319
		private const long V_DOC_ALREADY_EXISTS = -2130245374L;

		// Token: 0x04018010 RID: 98320
		private const long V_BAD_CHARS_IN_URL = -2130245264L;

		// Token: 0x04018011 RID: 98321
		private string m_pageTitle;

		// Token: 0x04018012 RID: 98322
		private string m_pageFileName;

		// Token: 0x04018013 RID: 98323
		private string m_id;

		// Token: 0x04018014 RID: 98324
		private bool m_initedProps;

		// Token: 0x04018015 RID: 98325
		private bool m_isLocal;
	}
}
