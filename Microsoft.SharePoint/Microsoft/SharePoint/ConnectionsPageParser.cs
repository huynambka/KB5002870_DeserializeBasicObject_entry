using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x020015AA RID: 5546
	internal class ConnectionsPageParser : PageParser
	{
		// Token: 0x170044FB RID: 17659
		// (get) Token: 0x0600E23E RID: 57918 RVA: 0x0059332B File Offset: 0x0059152B
		internal ArrayList WebParts
		{
			get
			{
				return this._webParts;
			}
		}

		// Token: 0x170044FC RID: 17660
		// (get) Token: 0x0600E23F RID: 57919 RVA: 0x00593333 File Offset: 0x00591533
		internal SPWebPartManager SPWebPartManager
		{
			get
			{
				return this._manager;
			}
		}

		// Token: 0x170044FD RID: 17661
		// (get) Token: 0x0600E240 RID: 57920 RVA: 0x0059333B File Offset: 0x0059153B
		internal IList SPProxyWebPartManagers
		{
			get
			{
				return this._proxyWebPartManagers;
			}
		}

		// Token: 0x170044FE RID: 17662
		// (get) Token: 0x0600E241 RID: 57921 RVA: 0x00593343 File Offset: 0x00591543
		internal bool ErrorOccured
		{
			get
			{
				return this._errorOccured;
			}
		}

		// Token: 0x0600E242 RID: 57922 RVA: 0x0059334B File Offset: 0x0059154B
		public ConnectionsPageParser(Uri pageUri, string pageText, SPWeb spWeb)
			: base(pageUri, pageText, spWeb, true)
		{
			this._currentServerControlsMax = SafeModeSettings.SafeModeDefaults.MaxControls + Utility.ConfigSettings.MaxZoneParts;
			this._webParts = new ArrayList();
		}

		// Token: 0x0600E243 RID: 57923 RVA: 0x00593384 File Offset: 0x00591584
		public void Parse()
		{
			try
			{
				ServerWebApplication serverWebApplication = new ServerWebApplication(this._spWeb, (this._manager == null) ? null : this._manager.LimitedWebPartManager, this._pageUri);
				this._parsingDocumentDesigner = PageParser.CreateAndInitializeDocumentDesigner(this._pageUri.AbsolutePath, this._spWeb, this._pageUri.AbsolutePath, null, MarkupOption.None, serverWebApplication);
				base.Parse(true);
			}
			catch (Exception)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("DesignPageParserError"));
			}
		}

		// Token: 0x0600E244 RID: 57924 RVA: 0x00593414 File Offset: 0x00591614
		protected override bool OnBeginTag()
		{
			bool flag;
			try
			{
				flag = base.OnBeginTag();
			}
			catch
			{
				this._errorOccured = true;
				return false;
			}
			return flag;
		}

		// Token: 0x0600E245 RID: 57925 RVA: 0x0059344C File Offset: 0x0059164C
		protected override bool OnAspComment()
		{
			return true;
		}

		// Token: 0x0600E246 RID: 57926 RVA: 0x0059344F File Offset: 0x0059164F
		protected override bool OnMasterDirective()
		{
			return true;
		}

		// Token: 0x0600E247 RID: 57927 RVA: 0x00593452 File Offset: 0x00591652
		protected override bool OnPageDirective()
		{
			return true;
		}

		// Token: 0x0600E248 RID: 57928 RVA: 0x00593455 File Offset: 0x00591655
		protected override bool OnUnknownDirective()
		{
			return true;
		}

		// Token: 0x0600E249 RID: 57929 RVA: 0x00593458 File Offset: 0x00591658
		protected override bool OnRegisterDirective()
		{
			try
			{
				base.AddRegisterDirective(base.CurrentTag);
			}
			catch (Exception)
			{
				this._errorOccured = true;
			}
			return true;
		}

		// Token: 0x0600E24A RID: 57930 RVA: 0x00593490 File Offset: 0x00591690
		protected override bool OnBeforeCreateInstance(Type t)
		{
			return t != null && (t.IsSubclassOf(typeof(global::System.Web.UI.WebControls.WebParts.WebPart)) || t.Equals(typeof(SPWebPartManager)) || t.Equals(typeof(SPProxyWebPartManager)));
		}

		// Token: 0x0600E24B RID: 57931 RVA: 0x005934E0 File Offset: 0x005916E0
		protected override void AddControl(Control control, TagParser beginTag, bool useAspNetToParseMarkup, TagParser childTag)
		{
			try
			{
				if (!useAspNetToParseMarkup && !base.StackIsEmpty && !base.StackTop.useAspNetToParseMarkup)
				{
					base.AddControl(control, beginTag, useAspNetToParseMarkup, childTag);
				}
			}
			catch
			{
			}
			if (useAspNetToParseMarkup)
			{
				control = base.ParseVSAttributeMarkupAsControl(beginTag, this._manager);
			}
			if (control is global::System.Web.UI.WebControls.WebParts.WebPart)
			{
				base.AddWebPartToList(control, beginTag, this._webParts);
				return;
			}
			if (control is SPWebPartManager)
			{
				this._manager = (SPWebPartManager)control;
				return;
			}
			if (control is SPProxyWebPartManager)
			{
				this._proxyWebPartManagers.Add(control);
			}
		}

		// Token: 0x04008E80 RID: 36480
		private ArrayList _webParts;

		// Token: 0x04008E81 RID: 36481
		private SPWebPartManager _manager;

		// Token: 0x04008E82 RID: 36482
		private ArrayList _proxyWebPartManagers = new ArrayList(1);

		// Token: 0x04008E83 RID: 36483
		private bool _errorOccured;
	}
}
