using System;
using System.IO;
using System.Web;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint
{
	// Token: 0x020015AE RID: 5550
	internal class ServerWebFileFromFileSystem : IServerWebProjectItem
	{
		// Token: 0x0600E26B RID: 57963 RVA: 0x00593D54 File Offset: 0x00591F54
		private ServerWebFileFromFileSystem(string originalUrl, string physicalPath)
		{
			this._originalUrl = originalUrl;
			this._physicalPath = physicalPath;
			int num = this._originalUrl.LastIndexOfAny(new char[] { '\\', '/' });
			if (num >= 0)
			{
				this._name = this._originalUrl.Substring(num + 1);
				return;
			}
			this._name = this._originalUrl;
		}

		// Token: 0x0600E26C RID: 57964 RVA: 0x00593DB8 File Offset: 0x00591FB8
		internal static IServerWebProjectItem Create(string url)
		{
			if (url.StartsWith("_controltemplates/", StringComparison.OrdinalIgnoreCase) && url.EndsWith(".ascx"))
			{
				string text = HttpContext.Current.Server.MapPath("/" + url);
				if (File.Exists(text))
				{
					return new ServerWebFileFromFileSystem(url, text);
				}
			}
			return null;
		}

		// Token: 0x17004509 RID: 17673
		// (get) Token: 0x0600E26D RID: 57965 RVA: 0x00593E0C File Offset: 0x0059200C
		string IServerWebProjectItem.Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x1700450A RID: 17674
		// (get) Token: 0x0600E26E RID: 57966 RVA: 0x00593E14 File Offset: 0x00592014
		IServerWebProjectItem IServerWebProjectItem.Parent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700450B RID: 17675
		// (get) Token: 0x0600E26F RID: 57967 RVA: 0x00593E17 File Offset: 0x00592017
		string IServerWebProjectItem.AppRelativeUrl
		{
			get
			{
				return this._originalUrl;
			}
		}

		// Token: 0x1700450C RID: 17676
		// (get) Token: 0x0600E270 RID: 57968 RVA: 0x00593E20 File Offset: 0x00592020
		string IServerWebProjectItem.Contents
		{
			get
			{
				string text = null;
				using (StreamReader streamReader = new StreamReader(File.OpenRead(this._physicalPath)))
				{
					text = streamReader.ReadToEnd();
				}
				return text;
			}
		}

		// Token: 0x04008E8D RID: 36493
		private string _originalUrl;

		// Token: 0x04008E8E RID: 36494
		private string _physicalPath;

		// Token: 0x04008E8F RID: 36495
		private string _name;
	}
}
