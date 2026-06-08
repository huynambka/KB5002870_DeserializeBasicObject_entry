using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D3A RID: 7482
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPXmlContentMapProvider : XmlSiteMapProvider
	{
		// Token: 0x170059F9 RID: 23033
		// (get) Token: 0x06012863 RID: 75875 RVA: 0x0071A376 File Offset: 0x00718576
		// (set) Token: 0x06012864 RID: 75876 RVA: 0x0071A37E File Offset: 0x0071857E
		private string PathToSiteMapFile
		{
			get
			{
				return this.m_strPathToSiteMapFile;
			}
			set
			{
				this.m_strPathToSiteMapFile = value;
			}
		}

		// Token: 0x170059FA RID: 23034
		// (get) Token: 0x06012865 RID: 75877 RVA: 0x0071A387 File Offset: 0x00718587
		private Dictionary<string, string> PageExceptions
		{
			get
			{
				if (this.m_dict == null)
				{
					this.m_dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				}
				return this.m_dict;
			}
		}

		// Token: 0x170059FB RID: 23035
		// (get) Token: 0x06012866 RID: 75878 RVA: 0x0071A3A7 File Offset: 0x007185A7
		// (set) Token: 0x06012867 RID: 75879 RVA: 0x0071A3AF File Offset: 0x007185AF
		private bool PageExceptionsInitialized
		{
			get
			{
				return this.m_bPageExceptionsInit;
			}
			set
			{
				this.m_bPageExceptionsInit = value;
			}
		}

		// Token: 0x06012868 RID: 75880 RVA: 0x0071A3B8 File Offset: 0x007185B8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Initialize(string name, NameValueCollection attributes)
		{
			if (attributes != null)
			{
				this.PathToSiteMapFile = attributes["siteMapFile"];
			}
			base.Initialize(name, attributes);
		}

		// Token: 0x06012869 RID: 75881 RVA: 0x0071A3D8 File Offset: 0x007185D8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNode BuildSiteMap()
		{
			SiteMapNode siteMapNode = base.BuildSiteMap();
			this.LoadUrlParameterList();
			return siteMapNode;
		}

		// Token: 0x0601286A RID: 75882 RVA: 0x0071A3F4 File Offset: 0x007185F4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNode FindSiteMapNode(string rawUrl)
		{
			if (rawUrl == null)
			{
				throw new ArgumentNullException();
			}
			if (DeltaPage.IsRenderingDelta(HttpContext.Current))
			{
				rawUrl = DeltaPage.RemoveDeltaQueryParameters(rawUrl);
			}
			SiteMapNode siteMapNode = null;
			try
			{
				siteMapNode = base.FindSiteMapNode(rawUrl);
				if (siteMapNode == null)
				{
					siteMapNode = this.FindSiteMapNodeWithSourceParam(rawUrl);
				}
				if (siteMapNode == null)
				{
					siteMapNode = this.FindSiteMapNodeWithScopeParam(rawUrl);
				}
			}
			catch (InvalidOperationException)
			{
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						siteMapNode = base.FindSiteMapNode(rawUrl);
						if (siteMapNode == null)
						{
							siteMapNode = this.FindSiteMapNodeWithScopeParam(rawUrl);
						}
					}
				}
				catch
				{
				}
			}
			return siteMapNode;
		}

		// Token: 0x0601286B RID: 75883 RVA: 0x0071A498 File Offset: 0x00718698
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNode FindSiteMapNode(HttpContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException();
			}
			SiteMapNode siteMapNode = base.FindSiteMapNode(context);
			SPContext spcontext = SPContext.Current;
			spcontext.SiteMapNode = siteMapNode;
			return siteMapNode;
		}

		// Token: 0x0601286C RID: 75884 RVA: 0x0071A4C4 File Offset: 0x007186C4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNode FindSiteMapNodeFromKey(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException();
			}
			return base.FindSiteMapNodeFromKey(key);
		}

		// Token: 0x0601286D RID: 75885 RVA: 0x0071A4E4 File Offset: 0x007186E4
		private SiteMapNode FindSiteMapNodeWithSourceParam(string rawUrl)
		{
			SiteMapNode siteMapNode = null;
			int num;
			int num2;
			if (SPUtility.LocateUrlKeyValue(rawUrl, "Source", out num, out num2))
			{
				string text = SPUtility.RemoveUrlKey(rawUrl, "Source");
				siteMapNode = base.FindSiteMapNode(text);
			}
			return siteMapNode;
		}

		// Token: 0x0601286E RID: 75886 RVA: 0x0071A51C File Offset: 0x0071871C
		private SiteMapNode FindSiteMapNodeWithScopeParam(string rawUrl)
		{
			SiteMapNode siteMapNode = null;
			string text = null;
			bool flag = false;
			SPContext spcontext = SPContext.Current;
			int num;
			int num2;
			if (spcontext.Item != null)
			{
				flag = true;
			}
			else if (SPUtility.LocateUrlKeyValue(rawUrl, "RootFolder", out num, out num2))
			{
				flag = true;
			}
			if (flag)
			{
				text = SPUtility.MakeUrlWithKeyValue(rawUrl, "Item", "1");
			}
			else if (spcontext.List != null)
			{
				text = SPUtility.MakeUrlWithKeyValue(rawUrl, "List", "1");
			}
			else if (spcontext.Web != null)
			{
				text = SPUtility.MakeUrlWithKeyValue(rawUrl, "Web", "1");
			}
			if (!string.IsNullOrEmpty(text))
			{
				siteMapNode = base.FindSiteMapNode(text);
			}
			return siteMapNode;
		}

		// Token: 0x0601286F RID: 75887 RVA: 0x0071A5B0 File Offset: 0x007187B0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNodeCollection GetChildNodes(SiteMapNode node)
		{
			SiteMapNodeCollection childNodes = base.GetChildNodes(node);
			SiteMapNodeCollection siteMapNodeCollection = new SiteMapNodeCollection(childNodes.Count);
			SPContext spcontext = SPContext.Current;
			foreach (object obj in childNodes)
			{
				SiteMapNode siteMapNode = (SiteMapNode)obj;
				string text = this.RebaseNodeUrl(spcontext, siteMapNode);
				if (string.IsNullOrEmpty(text))
				{
					text = siteMapNode.Url;
				}
				SiteMapNode siteMapNode2 = this.CloneNodeWithUrl(siteMapNode, text);
				siteMapNodeCollection.Add(siteMapNode2);
			}
			return siteMapNodeCollection;
		}

		// Token: 0x06012870 RID: 75888 RVA: 0x0071A650 File Offset: 0x00718850
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override SiteMapNode GetParentNode(SiteMapNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException();
			}
			SiteMapNode siteMapNode = base.GetParentNode(node);
			if (siteMapNode.Url == "/")
			{
				SPContentMapProvider spcontentMapProvider = (SPContentMapProvider)SiteMap.Providers["SPContentMapProvider"];
				if (spcontentMapProvider != null)
				{
					SiteMapNode siteMapNode2 = spcontentMapProvider.CreateContextNode(SPContext.Current, false);
					if (siteMapNode2 != null)
					{
						siteMapNode = siteMapNode2;
					}
				}
			}
			else
			{
				SPContext spcontext = SPContext.Current;
				string url = siteMapNode.Url;
				HttpContext httpRequestContext = spcontext.HttpRequestContext;
				string text;
				if (httpRequestContext != null && this.PageExceptions.TryGetValue(url, out text))
				{
					int num = url.IndexOf('?');
					if (num < 0)
					{
						num = url.IndexOf('#');
					}
					if (num < 0)
					{
						num = url.Length;
					}
					string serverRelativeUrl = spcontext.Web.ServerRelativeUrl;
					StringBuilder stringBuilder;
					if (serverRelativeUrl == "/")
					{
						stringBuilder = new StringBuilder(url, 0, num, url.Length);
					}
					else
					{
						stringBuilder = new StringBuilder(serverRelativeUrl);
						stringBuilder.Append(url, 0, num);
					}
					char c = '?';
					string[] array = text.Split(new char[] { ',' });
					foreach (string text2 in array)
					{
						string text3 = SPRequestParameterUtility.GetValue<string>(httpRequestContext.Request, text2);
						if (string.IsNullOrEmpty(text3) && spcontext.List != null && text2 == "List")
						{
							text3 = spcontext.List.InternalName;
						}
						if (!string.IsNullOrEmpty(text3))
						{
							stringBuilder.Append(c);
							stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text2));
							stringBuilder.Append('=');
							stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text3));
							c = '&';
						}
					}
					string text4 = stringBuilder.ToString();
					SiteMapNode siteMapNode3 = this.CloneNodeWithUrl(siteMapNode, text4);
					siteMapNode = siteMapNode3;
				}
				else
				{
					string text5 = this.RebaseNodeUrl(spcontext, siteMapNode);
					if (text5 != null)
					{
						SiteMapNode siteMapNode4 = this.CloneNodeWithUrl(siteMapNode, text5);
						siteMapNode = siteMapNode4;
					}
				}
			}
			return siteMapNode;
		}

		// Token: 0x06012871 RID: 75889 RVA: 0x0071A847 File Offset: 0x00718A47
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Clear()
		{
			this.PageExceptions.Clear();
			this.PageExceptionsInitialized = false;
			base.Clear();
		}

		// Token: 0x06012872 RID: 75890 RVA: 0x0071A864 File Offset: 0x00718A64
		private string RebaseNodeUrl(SPContext spContext, SiteMapNode node)
		{
			string text = null;
			string serverRelativeUrl = spContext.Web.ServerRelativeUrl;
			if (serverRelativeUrl != "/")
			{
				StringBuilder stringBuilder = new StringBuilder(serverRelativeUrl);
				stringBuilder.Append(node.Url);
				text = stringBuilder.ToString();
			}
			return text;
		}

		// Token: 0x06012873 RID: 75891 RVA: 0x0071A8A8 File Offset: 0x00718AA8
		private SiteMapNode CloneNodeWithUrl(SiteMapNode node, string urlNodeNew)
		{
			SiteMapNode siteMapNode = node.Clone();
			siteMapNode.Url = urlNodeNew;
			siteMapNode.ReadOnly = true;
			return siteMapNode;
		}

		// Token: 0x06012874 RID: 75892 RVA: 0x0071A8E8 File Offset: 0x00718AE8
		private void LoadUrlParameterList()
		{
			if (this.PageExceptionsInitialized)
			{
				return;
			}
			using (SPInitializeOnceLock.AcquireWriterLock())
			{
				if (!this.PageExceptionsInitialized)
				{
					string strPath = this.PathToSiteMapFile;
					if (string.IsNullOrEmpty(strPath))
					{
						this.PageExceptionsInitialized = true;
					}
					else
					{
						strPath = (strPath.StartsWith("/") ? strPath : ("/" + strPath));
						strPath = HttpContext.Current.Server.MapPath(strPath);
						XmlDocument xmlDoc = new XmlDocument();
						SecurityContext.RunAsProcess(delegate
						{
							xmlDoc.Load(strPath);
						});
						XmlNodeList xmlNodeList = xmlDoc.SelectNodes("//siteMapNode");
						foreach (object obj in xmlNodeList)
						{
							XmlNode xmlNode = (XmlNode)obj;
							XmlAttribute xmlAttribute = xmlNode.Attributes["requiredParameters"];
							if (xmlAttribute != null && !string.IsNullOrEmpty(xmlAttribute.Value))
							{
								XmlAttribute xmlAttribute2 = xmlNode.Attributes["url"];
								if (xmlAttribute2 != null && !string.IsNullOrEmpty(xmlAttribute2.Value))
								{
									this.AddPageParameters(xmlAttribute2.Value, xmlAttribute.Value);
								}
							}
						}
						this.PageExceptionsInitialized = true;
					}
				}
			}
		}

		// Token: 0x06012875 RID: 75893 RVA: 0x0071AA98 File Offset: 0x00718C98
		private void AddPageParameters(string strPage, string strParameters)
		{
			try
			{
				this.PageExceptions.Add(strPage, strParameters);
			}
			catch (ArgumentException)
			{
			}
		}

		// Token: 0x0400C359 RID: 50009
		private string m_strPathToSiteMapFile;

		// Token: 0x0400C35A RID: 50010
		private Dictionary<string, string> m_dict;

		// Token: 0x0400C35B RID: 50011
		private bool m_bPageExceptionsInit;
	}
}
