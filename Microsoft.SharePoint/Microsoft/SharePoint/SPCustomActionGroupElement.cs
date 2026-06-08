using System;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001332 RID: 4914
	internal class SPCustomActionGroupElement : SPElementDefinition, IComparable<SPCustomActionGroupElement>
	{
		// Token: 0x17003B20 RID: 15136
		// (get) Token: 0x0600C4AF RID: 50351 RVA: 0x004F6D84 File Offset: 0x004F4F84
		public string Description
		{
			get
			{
				return base.GetRootAttrVal("Description");
			}
		}

		// Token: 0x17003B21 RID: 15137
		// (get) Token: 0x0600C4B0 RID: 50352 RVA: 0x004F6D91 File Offset: 0x004F4F91
		public int Sequence
		{
			get
			{
				return base.GetRootAttrAsInt32("Sequence", int.MaxValue);
			}
		}

		// Token: 0x17003B22 RID: 15138
		// (get) Token: 0x0600C4B1 RID: 50353 RVA: 0x004F6DA3 File Offset: 0x004F4FA3
		public string Title
		{
			get
			{
				return base.GetRootAttrVal("Title");
			}
		}

		// Token: 0x17003B23 RID: 15139
		// (get) Token: 0x0600C4B2 RID: 50354 RVA: 0x004F6DB0 File Offset: 0x004F4FB0
		public string ImageUrl
		{
			get
			{
				return base.GetRootAttrVal("ImageUrl");
			}
		}

		// Token: 0x17003B24 RID: 15140
		// (get) Token: 0x0600C4B3 RID: 50355 RVA: 0x004F6DC0 File Offset: 0x004F4FC0
		public AdminType RequiredAdmin
		{
			get
			{
				AdminType adminType = AdminType.Farm;
				string rootAttrVal = base.GetRootAttrVal("RequiredAdmin");
				if (!string.IsNullOrEmpty(rootAttrVal))
				{
					adminType = (AdminType)Enum.Parse(typeof(AdminType), rootAttrVal, true);
				}
				return adminType;
			}
		}

		// Token: 0x17003B25 RID: 15141
		// (get) Token: 0x0600C4B4 RID: 50356 RVA: 0x004F6DFB File Offset: 0x004F4FFB
		public static string RootTag
		{
			get
			{
				return "CustomActionGroup";
			}
		}

		// Token: 0x17003B26 RID: 15142
		// (get) Token: 0x0600C4B5 RID: 50357 RVA: 0x004F6E04 File Offset: 0x004F5004
		public string UrlAction
		{
			get
			{
				string text = "wss:UrlAction";
				XmlNode xmlNode = base.XmlDefinition.SelectSingleNode(text, base.NamespaceManager);
				if (xmlNode == null)
				{
					return null;
				}
				return SPUtility.XmlGetAttrVal(xmlNode, "Url");
			}
		}

		// Token: 0x17003B27 RID: 15143
		// (get) Token: 0x0600C4B6 RID: 50358 RVA: 0x004F6E3A File Offset: 0x004F503A
		internal string ServerRelativeUrlAction
		{
			get
			{
				return SPCustomActionElement.ServerRelativeUrlFromTokenizedUrl(this.UrlAction, SPContext.Current.Web, SPContext.Current.List, SPContext.Current.Item as SPListItem, false);
			}
		}

		// Token: 0x17003B28 RID: 15144
		// (get) Token: 0x0600C4B7 RID: 50359 RVA: 0x004F6E6B File Offset: 0x004F506B
		internal string ServerRelativeImageUrl
		{
			get
			{
				return SPCustomActionElement.ServerRelativeUrlFromTokenizedUrl(this.ImageUrl, SPContext.Current.Web, SPContext.Current.List, SPContext.Current.Item as SPListItem, false);
			}
		}

		// Token: 0x0600C4B8 RID: 50360 RVA: 0x004F6E9C File Offset: 0x004F509C
		int IComparable<SPCustomActionGroupElement>.CompareTo(SPCustomActionGroupElement caOtherGroup)
		{
			int sequence = caOtherGroup.Sequence;
			return this.Sequence - sequence;
		}

		// Token: 0x0600C4B9 RID: 50361 RVA: 0x004F6EB8 File Offset: 0x004F50B8
		private static string ServerRelativeUrlFromTokenizedUrl(string sTokenizedUrl, SPWeb web, SPList list, SPListItem listItem)
		{
			string text = SPCustomActionElement.ReplaceUrlTokens(sTokenizedUrl, web, list, listItem, false);
			if (!string.IsNullOrEmpty(text) && !SPUtility.IsAbsoluteUrl(text) && text[0] != '/' && web != null)
			{
				string text2 = web.ServerRelativeUrl;
				if (!text2.EndsWith("/"))
				{
					text2 += "/";
				}
				text = text2 + text;
			}
			return text;
		}

		// Token: 0x0400739A RID: 29594
		internal const string m_attrDescription = "Description";

		// Token: 0x0400739B RID: 29595
		internal const string m_attrSequence = "Sequence";

		// Token: 0x0400739C RID: 29596
		internal const string m_attrTitle = "Title";

		// Token: 0x0400739D RID: 29597
		internal const string m_attrImageUrl = "ImageUrl";

		// Token: 0x0400739E RID: 29598
		internal const string m_tagUrlAction = "UrlAction";

		// Token: 0x0400739F RID: 29599
		internal const string m_attrUrl = "Url";

		// Token: 0x040073A0 RID: 29600
		internal const string m_attrRequiredAdmin = "RequiredAdmin";
	}
}
