using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E8C RID: 11916
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class WebPartGalleryItemBase : WebPartGalleryItem
	{
		// Token: 0x0601CD25 RID: 118053 RVA: 0x009D6BF8 File Offset: 0x009D4DF8
		protected WebPartGalleryItemBase(WebPartGallerySource source, Page page)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (page == null)
			{
				throw new ArgumentNullException("page");
			}
			this.source = source;
			this.page = page;
		}

		// Token: 0x1700957B RID: 38267
		// (get) Token: 0x0601CD26 RID: 118054 RVA: 0x009D6C2A File Offset: 0x009D4E2A
		public override WebPartGallerySource Source
		{
			get
			{
				return this.source;
			}
		}

		// Token: 0x1700957C RID: 38268
		// (get) Token: 0x0601CD27 RID: 118055 RVA: 0x009D6C32 File Offset: 0x009D4E32
		public override string V3PickerKey
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x1700957D RID: 38269
		// (get) Token: 0x0601CD28 RID: 118056 RVA: 0x009D6C39 File Offset: 0x009D4E39
		internal override string ListTemplate
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700957E RID: 38270
		// (get) Token: 0x0601CD29 RID: 118057 RVA: 0x009D6C3C File Offset: 0x009D4E3C
		public override string RibbonCommand
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700957F RID: 38271
		// (get) Token: 0x0601CD2A RID: 118058 RVA: 0x009D6C3F File Offset: 0x009D4E3F
		public override bool IsSafeAgainstScript
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601CD2B RID: 118059 RVA: 0x009D6C42 File Offset: 0x009D4E42
		internal override bool IsSafeToAdd()
		{
			return true;
		}

		// Token: 0x17009580 RID: 38272
		// (get) Token: 0x0601CD2C RID: 118060 RVA: 0x009D6C45 File Offset: 0x009D4E45
		// (set) Token: 0x0601CD2D RID: 118061 RVA: 0x009D6C4D File Offset: 0x009D4E4D
		public override string WebPartContent
		{
			get
			{
				return this.m_strWebPartContent;
			}
			set
			{
				this.m_strWebPartContent = value;
			}
		}

		// Token: 0x17009581 RID: 38273
		// (get) Token: 0x0601CD2E RID: 118062 RVA: 0x009D6C56 File Offset: 0x009D4E56
		public override string OnClientAdd
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17009582 RID: 38274
		// (get) Token: 0x0601CD2F RID: 118063 RVA: 0x009D6C59 File Offset: 0x009D4E59
		public override SPWeb CurrentWeb
		{
			get
			{
				return SPContext.Current.Web;
			}
		}

		// Token: 0x0601CD30 RID: 118064
		public abstract WebPart Instantiate();

		// Token: 0x0601CD31 RID: 118065 RVA: 0x009D6C68 File Offset: 0x009D4E68
		public override string GetPreviewHtml()
		{
			SPContext.Current.SetDesignTimeContext(SPContext.Current.Web, null);
			WebPart webPart = this.Instantiate();
			WebPart webPart2 = webPart as WebPart;
			if (webPart2 != null)
			{
				webPart2.SuppressWebPartChrome = true;
				webPart2.RenderMode = RenderMode.Preview;
			}
			this.page.Controls.Add(webPart);
			string text;
			try
			{
				IDesignerEventAccessor designerEventAccessor = webPart as IDesignerEventAccessor;
				if (designerEventAccessor != null)
				{
					designerEventAccessor.OnDesignerPreRender(EventArgs.Empty);
				}
				else
				{
					WebPartGalleryItemBase.CallWithReflection(webPart, "OnPreRender", EventArgs.Empty);
				}
				IDesignTimeHtmlProvider designTimeHtmlProvider = webPart as IDesignTimeHtmlProvider;
				if (designTimeHtmlProvider != null)
				{
					text = designTimeHtmlProvider.GetDesignTimeHtml();
				}
				else
				{
					StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
					HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
					if (!WebPartGalleryItemBase.CallWithReflection(webPart, "Render", htmlTextWriter))
					{
						stringWriter = new StringWriter(CultureInfo.CurrentCulture);
						htmlTextWriter = new HtmlTextWriter(stringWriter);
						webPart.RenderBeginTag(htmlTextWriter);
						webPart.RenderControl(htmlTextWriter);
						webPart.RenderEndTag(htmlTextWriter);
					}
					text = stringWriter.ToString();
				}
			}
			finally
			{
				if (webPart2 != null)
				{
					webPart2.SaveProperties = false;
					webPart2.SaveSomeProperties = false;
				}
				this.page.Controls.Remove(webPart);
			}
			return text;
		}

		// Token: 0x0601CD32 RID: 118066 RVA: 0x009D6D88 File Offset: 0x009D4F88
		protected WebPart InstantiateFromXml(XmlDocument webPartXml)
		{
			return this.InstantiateFromXml(new XmlNodeReader(webPartXml.DocumentElement));
		}

		// Token: 0x0601CD33 RID: 118067 RVA: 0x009D6D9C File Offset: 0x009D4F9C
		protected WebPart InstantiateFromXml(string webPartXml)
		{
			return this.InstantiateFromXml(new XmlTextReader(new StringReader(webPartXml))
			{
				DtdProcessing = DtdProcessing.Prohibit
			});
		}

		// Token: 0x0601CD34 RID: 118068 RVA: 0x009D6DC4 File Offset: 0x009D4FC4
		private WebPart InstantiateFromXml(XmlReader reader)
		{
			SPWebPartManager spwebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(this.page);
			WebPartImporter webPartImporter = WebPartImporter.Import(spwebPartManager, reader, true, SPContext.Current.Web);
			if (webPartImporter.ImportedWebPart == null)
			{
				throw new WebPartPageUserException(webPartImporter.ErrorMessage);
			}
			return webPartImporter.ImportedWebPart;
		}

		// Token: 0x0601CD35 RID: 118069 RVA: 0x009D6E10 File Offset: 0x009D5010
		private static bool CallWithReflection(WebPart part, string pageEvent, object arg)
		{
			try
			{
				MethodInfo method = part.GetType().GetMethod(pageEvent, BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[] { arg.GetType() }, null);
				if (method != null)
				{
					method.Invoke(part, new object[] { arg });
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x17009583 RID: 38275
		// (get) Token: 0x0601CD36 RID: 118070 RVA: 0x009D6E78 File Offset: 0x009D5078
		internal sealed override bool SafeControlCheckEnabled
		{
			get
			{
				SPWebPartManager spwebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(this.page);
				return spwebPartManager == null || !spwebPartManager.DisableSafeControlsCheck;
			}
		}

		// Token: 0x0401802C RID: 98348
		private string m_strWebPartContent;

		// Token: 0x0401802D RID: 98349
		private readonly WebPartGallerySource source;

		// Token: 0x0401802E RID: 98350
		private readonly Page page;
	}
}
