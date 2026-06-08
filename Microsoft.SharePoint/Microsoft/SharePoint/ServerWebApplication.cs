using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.Design;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint
{
	// Token: 0x020015AB RID: 5547
	internal class ServerWebApplication : IServerWebApplication, IServerNestableWebApplication
	{
		// Token: 0x0600E24C RID: 57932 RVA: 0x00593578 File Offset: 0x00591778
		internal ServerWebApplication(SPWeb web)
			: this(web, null, null)
		{
		}

		// Token: 0x0600E24D RID: 57933 RVA: 0x00593584 File Offset: 0x00591784
		internal ServerWebApplication(SPWeb web, SPLimitedWebPartManager limitedManager, Uri pageUri)
		{
			this._spWeb = web;
			this._limitedManager = limitedManager;
			this._pageUri = ((this._spWeb == null || pageUri == null) ? pageUri : this._spWeb.GetFullUrlFromUrl(pageUri.AbsolutePath));
			this._rootFolder = new ServerWebFolder(this._spWeb.RootFolder, null);
			DesignerOverrides.Initialize();
		}

		// Token: 0x170044FF RID: 17663
		// (get) Token: 0x0600E24E RID: 57934 RVA: 0x005935EC File Offset: 0x005917EC
		private SPLimitedWebPartManager LimitedManager
		{
			get
			{
				if (this._limitedManager == null)
				{
					if (this._pageUri == null)
					{
						SPWebPartManager spwebPartManager = new SPWebPartManager();
						this._limitedManager = spwebPartManager.LimitedWebPartManager;
					}
					else
					{
						SPWeb spweb = this._spWeb.Site.OpenWeb();
						if (this._spWeb.AllowUnsafeUpdates)
						{
							spweb.AllowUnsafeUpdates = this._spWeb.AllowUnsafeUpdates;
						}
						long num;
						SPWebPartManager webPartManagerInternal = spweb.GetWebPartManagerInternal(this._pageUri, 0, PageView.Shared, false, true, out num);
						if (webPartManagerInternal != null)
						{
							this._limitedManager = webPartManagerInternal.LimitedWebPartManager;
						}
					}
				}
				return this._limitedManager;
			}
		}

		// Token: 0x17004500 RID: 17664
		// (get) Token: 0x0600E24F RID: 57935 RVA: 0x0059367A File Offset: 0x0059187A
		IServerWebFolderProjectItem IServerWebApplication.RootFolder
		{
			get
			{
				return this._rootFolder;
			}
		}

		// Token: 0x0600E250 RID: 57936 RVA: 0x00593684 File Offset: 0x00591884
		IServerWebProjectItem IServerWebApplication.GetProjectItemFromUrl(string url)
		{
			try
			{
				IServerWebProjectItem serverWebProjectItem = ServerWebFileFromFileSystem.Create(url);
				if (serverWebProjectItem != null)
				{
					return serverWebProjectItem;
				}
				SPFile file = this._spWeb.GetFile(url);
				if (file != null && file.Exists)
				{
					return new ServerWebFile(file, null);
				}
				SPFolder folder = this._spWeb.GetFolder(url);
				if (folder != null && folder.Exists)
				{
					return new ServerWebFolder(folder, null);
				}
			}
			catch (ArgumentException)
			{
			}
			return null;
		}

		// Token: 0x0600E251 RID: 57937 RVA: 0x005936FC File Offset: 0x005918FC
		bool IServerWebApplication.IsTypeAllowRemoteDesigner(Type type)
		{
			SPWeb spweb;
			if (SPContext.Current != null)
			{
				spweb = SPContext.Current.Web;
			}
			else
			{
				spweb = null;
			}
			return spweb != null && spweb.SafeControls.ControlAllowRemoteDesigner(type);
		}

		// Token: 0x0600E252 RID: 57938 RVA: 0x00593730 File Offset: 0x00591930
		void IServerWebApplication.CheckTypeForSafeControls(Type controlType)
		{
			if (this._spWeb != null && controlType != null)
			{
				string text = null;
				if (!this._spWeb.SafeControls.IsSafeControl(this._spWeb.IsAppWeb, controlType, out text))
				{
					throw new SafeControls.UnsafeControlException(text);
				}
			}
		}

		// Token: 0x0600E253 RID: 57939 RVA: 0x00593777 File Offset: 0x00591977
		bool IServerWebApplication.CheckMarkupForSafeControls(string controlMarkup, RegisterDirectiveManager registerDirectiveManager)
		{
			return ((IServerNestableWebApplication)this).CheckMarkupForSafeControls(controlMarkup, registerDirectiveManager, false);
		}

		// Token: 0x0600E254 RID: 57940 RVA: 0x00593782 File Offset: 0x00591982
		bool IServerNestableWebApplication.CheckMarkupForSafeControls(string controlMarkup, RegisterDirectiveManager registerDirectiveManager, bool blockPropertyTraversal)
		{
			if (this._spWeb != null)
			{
				EditingPageParser.VerifyControlOnSafeList(controlMarkup, registerDirectiveManager, this._spWeb, true, blockPropertyTraversal);
				return true;
			}
			return false;
		}

		// Token: 0x0600E255 RID: 57941 RVA: 0x0059379E File Offset: 0x0059199E
		IDisposable IServerWebApplication.AddAllowUnsafeControlsOverride()
		{
			return new AllowUnsafeControlsOverride();
		}

		// Token: 0x0600E256 RID: 57942 RVA: 0x005937A8 File Offset: 0x005919A8
		bool IServerWebApplication.IsUserControlAllowRemoteDesigner(string path)
		{
			SPWeb spweb;
			if (SPContext.Current != null)
			{
				spweb = SPContext.Current.Web;
			}
			else
			{
				spweb = null;
			}
			if (spweb != null)
			{
				string text = path;
				if (text.StartsWith("~"))
				{
					text = text.Substring(1);
				}
				return spweb.SafeControls.AllowRemoteDesigner(text);
			}
			return false;
		}

		// Token: 0x0600E257 RID: 57943 RVA: 0x005937F4 File Offset: 0x005919F4
		void IServerWebApplication.SetDesignerContext(string pageUrl)
		{
			if (this._spWeb != null && !string.IsNullOrEmpty(pageUrl) && !pageUrl.StartsWith("unsaved://"))
			{
				Uri fullUrlFromUrl = this._spWeb.GetFullUrlFromUrl(pageUrl);
				if (!(fullUrlFromUrl != null) || (!(this._pageUri == null) && this._pageUri.Equals(fullUrlFromUrl)))
				{
					return;
				}
				this._pageUri = fullUrlFromUrl;
				this._limitedManager = null;
				try
				{
					if (SPContext.Current != null)
					{
						SPContext.Current.SetDesignTimeContext(this._spWeb, pageUrl);
					}
					return;
				}
				catch
				{
					return;
				}
			}
			this._pageUri = null;
			this._limitedManager = null;
			if (this._spWeb != null && SPContext.Current != null)
			{
				SPContext.Current.SetDesignTimeContext(this._spWeb, null);
			}
		}

		// Token: 0x0600E258 RID: 57944 RVA: 0x005938D0 File Offset: 0x00591AD0
		Configuration IServerWebApplication.OpenWebConfiguration()
		{
			if (this.configuration == null)
			{
				try
				{
					SecurityContext.RunAsProcess(delegate
					{
						this.configuration = WebConfigurationManager.OpenWebConfiguration("/");
					});
				}
				catch
				{
				}
			}
			return this.configuration;
		}

		// Token: 0x0600E259 RID: 57945 RVA: 0x00593918 File Offset: 0x00591B18
		private string GetResourceFileName(string classKey)
		{
			CultureInfo cultureInfo = Thread.CurrentThread.CurrentUICulture;
			string text = HttpContext.Current.Server.MapPath(string.Format(CultureInfo.InvariantCulture, "/App_GlobalResources/{0}.{1}.resx", new object[] { classKey, cultureInfo.Name }));
			if (!File.Exists(text))
			{
				cultureInfo = cultureInfo.Parent;
				text = HttpContext.Current.Server.MapPath(string.Format(CultureInfo.InvariantCulture, "/App_GlobalResources/{0}.{1}.ResX", new object[] { classKey, cultureInfo.Name }));
				if (!File.Exists(text))
				{
					text = HttpContext.Current.Server.MapPath(string.Format(CultureInfo.InvariantCulture, "/App_GlobalResources/{0}.ResX", new object[] { classKey }));
				}
			}
			return text;
		}

		// Token: 0x0600E25A RID: 57946 RVA: 0x00593A48 File Offset: 0x00591C48
		IResourceReader IServerWebApplication.GetResourceReader(string classKey)
		{
			IResourceReader resourceReader = null;
			try
			{
				SecurityContext.RunAsProcess(delegate
				{
					string resourceFileName = this.GetResourceFileName(classKey);
					if (File.Exists(resourceFileName))
					{
						string text = null;
						using (StreamReader streamReader = new StreamReader(resourceFileName))
						{
							text = streamReader.ReadToEnd();
						}
						resourceReader = ResXResourceReader.FromFileContents(text);
					}
				});
			}
			catch
			{
			}
			return resourceReader;
		}

		// Token: 0x0600E25B RID: 57947 RVA: 0x00593ACC File Offset: 0x00591CCC
		DateTime IServerWebApplication.GetResourceModifiedTime(string classKey)
		{
			DateTime time = DateTime.MinValue;
			try
			{
				SecurityContext.RunAsProcess(delegate
				{
					time = File.GetLastWriteTime(this.GetResourceFileName(classKey));
				});
			}
			catch
			{
			}
			return time;
		}

		// Token: 0x0600E25C RID: 57948 RVA: 0x00593B2C File Offset: 0x00591D2C
		string IServerWebApplication.GetPreviewsForEditableRegion(Uri pageUri, string editableRegionText, IServerDocumentDesigner serverDocumentDesigner)
		{
			EditingPageParser editingPageParser;
			if (this.LimitedManager != null)
			{
				editingPageParser = new EditingPageParser(pageUri, editableRegionText, this._spWeb, this.LimitedManager, SPBehaviorInternal.Version3);
			}
			else
			{
				editingPageParser = new EditingPageParser(pageUri, editableRegionText, this._spWeb);
			}
			IServerDocumentDesigner serverDocumentDesigner2 = null;
			string text = string.Empty;
			try
			{
				serverDocumentDesigner2 = PageParser.CreateAndInitializeDocumentDesigner(pageUri.AbsolutePath, this._spWeb, pageUri.AbsolutePath, null, MarkupOption.PropertiesOnly, this);
				text = editingPageParser.RenderForEdit(serverDocumentDesigner2, serverDocumentDesigner, ParseLevel.Inner);
			}
			finally
			{
				if (serverDocumentDesigner2 != null)
				{
					serverDocumentDesigner2.Destroy();
				}
			}
			return text;
		}

		// Token: 0x17004501 RID: 17665
		// (get) Token: 0x0600E25D RID: 57949 RVA: 0x00593BB4 File Offset: 0x00591DB4
		string IServerWebApplication.WebUrl
		{
			get
			{
				return this._spWeb.Url;
			}
		}

		// Token: 0x04008E84 RID: 36484
		private SPWeb _spWeb;

		// Token: 0x04008E85 RID: 36485
		private SPLimitedWebPartManager _limitedManager;

		// Token: 0x04008E86 RID: 36486
		private Uri _pageUri;

		// Token: 0x04008E87 RID: 36487
		private ServerWebFolder _rootFolder;

		// Token: 0x04008E88 RID: 36488
		private Configuration configuration;
	}
}
