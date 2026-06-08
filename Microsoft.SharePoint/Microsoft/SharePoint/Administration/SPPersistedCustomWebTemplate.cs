using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200095F RID: 2399
	[Guid("AAFADADF-8FD8-4E78-B0B5-80B37E755068")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPPersistedCustomWebTemplate : SPPersistedObject
	{
		// Token: 0x06006371 RID: 25457 RVA: 0x002EB7BF File Offset: 0x002E99BF
		public SPPersistedCustomWebTemplate()
		{
		}

		// Token: 0x06006372 RID: 25458 RVA: 0x002EB7C8 File Offset: 0x002E99C8
		internal SPPersistedCustomWebTemplate(SPPersistedObject parent, int globalCount, int tempId, string strTitle, string strDescription, string strTemplateImageFilepath, uint LocaleId)
			: base(strTitle + LocaleId.ToString(CultureInfo.InvariantCulture), parent)
		{
			this.m_globalId = globalCount;
			this.m_templateId = tempId;
			this.m_strTitle = strTitle;
			this.m_strDescription = strDescription;
			this.m_LocaleId = LocaleId;
			this.m_strFileName = strTemplateImageFilepath;
			this.m_strFileOnly = Path.GetFileName(this.m_strFileName);
			if (!File.Exists(strTemplateImageFilepath))
			{
				throw new SPException(SPResource.GetString("CannotParseWebTemplateFile", new object[] { strTemplateImageFilepath }));
			}
			this.m_templateImage = new SPPersistedFile(strTemplateImageFilepath, parent);
		}

		// Token: 0x06006373 RID: 25459 RVA: 0x002EB864 File Offset: 0x002E9A64
		public override void Update()
		{
			bool wasCreated = base.WasCreated;
			try
			{
				if (!wasCreated)
				{
					this.TemplateImage.Update();
				}
			}
			catch (Exception)
			{
				throw new SPException(SPResource.GetString("DuplicateWebTemplate", new object[] { this.FileName }));
			}
			try
			{
				base.Update();
			}
			catch (Exception)
			{
				try
				{
					this.Delete();
				}
				catch (Exception)
				{
				}
				throw new SPException(SPResource.GetString("DuplicateWebTemplate2", new object[] { this.Title, this.LocaleId }));
			}
		}

		// Token: 0x06006374 RID: 25460 RVA: 0x002EB918 File Offset: 0x002E9B18
		public override void Delete()
		{
			base.Delete();
			if (this.m_templateImage != null)
			{
				this.m_templateImage.Delete();
				this.m_templateImage = null;
			}
		}

		// Token: 0x06006375 RID: 25461 RVA: 0x002EB940 File Offset: 0x002E9B40
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0} - %LCID%{1} - %GTID%{2} - %TMPLID%{3}", new object[] { this.Title, this.LocaleId, this.Name, this.TemplateId });
			if (this.Description.Length > 0)
			{
				text += string.Format(CultureInfo.InvariantCulture, "\r\n     {0}", new object[] { this.Description });
			}
			return text + string.Format(CultureInfo.InvariantCulture, "\r\n\r\n", new object[0]);
		}

		// Token: 0x17001C28 RID: 7208
		// (get) Token: 0x06006376 RID: 25462 RVA: 0x002EB9E5 File Offset: 0x002E9BE5
		public string FileName
		{
			get
			{
				return this.m_strFileOnly;
			}
		}

		// Token: 0x17001C29 RID: 7209
		// (get) Token: 0x06006377 RID: 25463 RVA: 0x002EB9ED File Offset: 0x002E9BED
		public SPPersistedFile TemplateImage
		{
			get
			{
				return this.m_templateImage;
			}
		}

		// Token: 0x17001C2A RID: 7210
		// (get) Token: 0x06006378 RID: 25464 RVA: 0x002EB9F8 File Offset: 0x002E9BF8
		public new string Name
		{
			get
			{
				return "_GLOBAL_#" + this.GlobalId.ToString(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x17001C2B RID: 7211
		// (get) Token: 0x06006379 RID: 25465 RVA: 0x002EBA22 File Offset: 0x002E9C22
		public uint LocaleId
		{
			get
			{
				return this.m_LocaleId;
			}
		}

		// Token: 0x17001C2C RID: 7212
		// (get) Token: 0x0600637A RID: 25466 RVA: 0x002EBA2A File Offset: 0x002E9C2A
		public int GlobalId
		{
			get
			{
				return this.m_globalId;
			}
		}

		// Token: 0x17001C2D RID: 7213
		// (get) Token: 0x0600637B RID: 25467 RVA: 0x002EBA32 File Offset: 0x002E9C32
		public int TemplateId
		{
			get
			{
				return this.m_templateId;
			}
		}

		// Token: 0x17001C2E RID: 7214
		// (get) Token: 0x0600637C RID: 25468 RVA: 0x002EBA3A File Offset: 0x002E9C3A
		// (set) Token: 0x0600637D RID: 25469 RVA: 0x002EBA42 File Offset: 0x002E9C42
		public string Title
		{
			get
			{
				return this.m_strTitle;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentNullException("value");
				}
				this.m_strTitle = value;
			}
		}

		// Token: 0x17001C2F RID: 7215
		// (get) Token: 0x0600637E RID: 25470 RVA: 0x002EBA5E File Offset: 0x002E9C5E
		// (set) Token: 0x0600637F RID: 25471 RVA: 0x002EBA66 File Offset: 0x002E9C66
		public string Description
		{
			get
			{
				return this.m_strDescription;
			}
			set
			{
				this.m_strDescription = value;
			}
		}

		// Token: 0x04003B6C RID: 15212
		[Persisted]
		private SPPersistedFile m_templateImage;

		// Token: 0x04003B6D RID: 15213
		[Persisted]
		private uint m_LocaleId;

		// Token: 0x04003B6E RID: 15214
		[Persisted]
		private int m_templateId;

		// Token: 0x04003B6F RID: 15215
		[Persisted]
		private string m_strTitle;

		// Token: 0x04003B70 RID: 15216
		[Persisted]
		private string m_strDescription;

		// Token: 0x04003B71 RID: 15217
		[Persisted]
		private int m_globalId;

		// Token: 0x04003B72 RID: 15218
		[Persisted]
		private string m_strFileOnly;

		// Token: 0x04003B73 RID: 15219
		private string m_strFileName;
	}
}
