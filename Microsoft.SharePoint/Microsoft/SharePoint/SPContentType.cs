using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint
{
	// Token: 0x02001305 RID: 4869
	[SubsetCallableType]
	[ClientCallableType(Name = "ContentType", ServerTypeId = "{91b5bd2d-e133-486f-b727-197ce5eb2c0d}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", EntityKeyPropertyNames = "StringId", PatchUpdateMethodClientName = "RestUpdate", PutUpdateMethodClientName = "RestUpdate", DeleteMethodClientName = "DeleteObject", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/lists({listid})/contenttypes({contenttypeid})")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPContentType
	{
		// Token: 0x14000026 RID: 38
		// (add) Token: 0x0600C0F1 RID: 49393 RVA: 0x004DEC18 File Offset: 0x004DCE18
		// (remove) Token: 0x0600C0F2 RID: 49394 RVA: 0x004DEC50 File Offset: 0x004DCE50
		internal event EventHandler<SPChangeEntry> Changed;

		// Token: 0x0600C0F3 RID: 49395 RVA: 0x004DEC85 File Offset: 0x004DCE85
		private void OnChanged(SPChangeEntry ce)
		{
			if (this.Changed == null || this.m_bLoading)
			{
				return;
			}
			this.Changed(this, ce);
		}

		// Token: 0x0600C0F4 RID: 49396 RVA: 0x004DECA8 File Offset: 0x004DCEA8
		internal void AttachMonitor(SPChangeMonitor cm)
		{
			if (this.m_cm != null)
			{
				this.DetachMonitor();
			}
			this.m_cm = cm;
			if (this.m_cm != null)
			{
				if (this.m_fldlnks != null)
				{
					this.m_fldlnks.AttachMonitor(this.m_cm);
				}
				if (this.m_wac != null)
				{
					this.m_wac.AttachMonitor(this.m_cm);
				}
				if (this.m_erdc != null)
				{
					this.m_erdc.AttachMonitor(this.m_cm);
				}
				if (this.m_xdcol != null)
				{
					this.m_xdcol.AttachMonitor(this.m_cm);
				}
				this.m_cm.Attach(ref this.Changed);
			}
		}

		// Token: 0x0600C0F5 RID: 49397 RVA: 0x004DED48 File Offset: 0x004DCF48
		internal void DetachMonitor()
		{
			if (this.m_cm != null)
			{
				this.m_cm.Detach(ref this.Changed);
			}
			if (this.m_fldlnks != null)
			{
				this.m_fldlnks.DetachMonitor();
			}
			if (this.m_wac != null)
			{
				this.m_wac.DetachMonitor();
			}
			if (this.m_erdc != null)
			{
				this.m_erdc.DetachMonitor();
			}
			if (this.m_xdcol != null)
			{
				this.m_xdcol.DetachMonitor();
			}
			this.m_cm = null;
		}

		// Token: 0x0600C0F6 RID: 49398 RVA: 0x004DEDC4 File Offset: 0x004DCFC4
		[Blank]
		internal SPContentType()
		{
			this.m_fldlnks = new SPFieldLinkCollection();
			this.m_fldlnks.Parent = this;
			this.AttachMonitor(new SPChangeMonitor());
		}

		// Token: 0x0600C0F7 RID: 49399 RVA: 0x004DEE8F File Offset: 0x004DD08F
		public SPContentType(SPContentTypeId contentTypeId, SPContentTypeCollection contentTypes, string name)
			: this(contentTypeId, null, contentTypes)
		{
			this.Initialize(this.Parent, contentTypes, name);
		}

		// Token: 0x0600C0F8 RID: 49400 RVA: 0x004DEEA8 File Offset: 0x004DD0A8
		internal SPContentType(SPContentTypeId id)
			: this()
		{
			this.m_id = id;
		}

		// Token: 0x0600C0F9 RID: 49401 RVA: 0x004DEEB8 File Offset: 0x004DD0B8
		private SPContentType(SPContentTypeId contentTypeId, SPContentType parentContentType, SPContentTypeCollection cts)
		{
			if (cts.ReadOnly)
			{
				throw new SPException(SPResource.GetString("CannotModifyCollection", new object[0]));
			}
			if (SPContentTypeManager.ContentTypesAndFieldActivationPending(cts.Web.Site))
			{
				SPContentTypeManager.TestParentContentTypeDeployment(contentTypeId, cts.Web.Site, null);
			}
			if (parentContentType == null && contentTypeId.Equals(SPContentTypeId.Empty))
			{
				parentContentType = cts.Web.AvailableContentTypes[SPBuiltInContentTypeId.Item];
			}
			if (parentContentType == null && contentTypeId.Equals(SPContentTypeId.Empty))
			{
				this.m_id = SPContentType.NewContentTypeId();
			}
			else if (parentContentType == null && !contentTypeId.Equals(SPContentTypeId.Empty))
			{
				SPContentType spcontentType = null;
				try
				{
					SPContentTypeId spcontentTypeId = new SPContentTypeId(contentTypeId.Parent.ToString());
					spcontentType = cts.Web.AvailableContentTypes[spcontentTypeId];
					if (spcontentType == null)
					{
						SPUtility.ThrowSPExceptionWithTraceTag(947351403U, ULSCat.msoulscat_WSS_General, "ParentContentTypeNotFound", new object[] { spcontentTypeId.ToString() });
					}
				}
				catch (ArgumentException)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(947351404U, ULSCat.msoulscat_WSS_General, "ContentTypeIdInvalidFormat", new object[] { contentTypeId.ToString() });
				}
				this.m_id = contentTypeId;
				this.m_bNextChild = 1;
				this.m_ctParent = spcontentType;
			}
			else
			{
				if (parentContentType.List != null)
				{
					throw new ArgumentException();
				}
				if (parentContentType.Collection[parentContentType.Id] == null)
				{
					throw new ArgumentException();
				}
				if (cts.List == null)
				{
					this.m_id = parentContentType.Id.CreateChild(parentContentType.NextChildByte);
				}
				else
				{
					this.m_id = parentContentType.Id.CreateChild(0);
					this.m_flds = parentContentType.Fields;
				}
				if (parentContentType.NextChildByte > 0)
				{
					if (parentContentType.NextChildByte == 255)
					{
						parentContentType.NextChildByte = 0;
					}
					else
					{
						SPContentType spcontentType2 = parentContentType;
						spcontentType2.NextChildByte += 1;
					}
				}
				this.m_bNextChild = 1;
				this.m_ctParent = parentContentType;
			}
			this.m_fldlnks = new SPFieldLinkCollection();
			this.m_fldlnks.Parent = this;
			this.AttachMonitor(new SPChangeMonitor());
		}

		// Token: 0x0600C0FA RID: 49402 RVA: 0x004DF1B0 File Offset: 0x004DD3B0
		private void Initialize(SPContentType parentContentType, SPContentTypeCollection collection, string name)
		{
			this.Collection = collection;
			this.List = collection.List;
			this.Web = collection.Web;
			this.m_bLoading = true;
			this.Name = name;
			this.m_bLoading = false;
			bool flag = false;
			if (parentContentType == null)
			{
				parentContentType = collection.Web.AvailableContentTypes[SPBuiltInContentTypeId.Item];
			}
			if (parentContentType != null)
			{
				string text = parentContentType.Scope.ToLower(CultureInfo.InvariantCulture);
				string text2 = this.Scope.ToLower(CultureInfo.InvariantCulture);
				if (text.Length > text2.Length || text2.IndexOf(text) < 0 || (text.Length > 1 && text2.Length > text.Length && text2[text.Length] != '/'))
				{
					throw new SPException(SPResource.GetString("ContentTypeOutOfScope", new object[0]));
				}
			}
			this.EnsureInheritance();
			if (!this.m_bLoading)
			{
				this.m_bLoading = true;
				flag = true;
			}
			if (this.List == null)
			{
				this.Group = null;
			}
			if (flag)
			{
				this.m_bLoading = false;
			}
			string strXmlNonLocalized = parentContentType.m_strXmlNonLocalized;
			if (this.List == null && strXmlNonLocalized.Length > 0)
			{
				int num = strXmlNonLocalized.IndexOf(">") + 1;
				int num2 = strXmlNonLocalized.IndexOf("<Folder", num);
				if (num > 0)
				{
					if (num2 >= num)
					{
						num2 = strXmlNonLocalized.IndexOf(">", num2) + 1;
						num = num2;
					}
					StringBuilder stringBuilder = new StringBuilder(strXmlNonLocalized.Length);
					int num3 = strXmlNonLocalized.IndexOf("Description=\"", 0, num) + 13;
					string text3 = string.Empty;
					string text4 = string.Empty;
					if (num3 >= 13)
					{
						int num4 = strXmlNonLocalized.IndexOf("\"", num3, num - num3);
						if (num4 > num3)
						{
							text3 = strXmlNonLocalized.Substring(num3, num4 - num3);
						}
					}
					if (!this.m_bRequireClientRenderingOnNew)
					{
						text4 = " RequireClientRenderingOnNew =\"FALSE\"";
					}
					string text5 = string.Empty;
					if (this.m_bKeepResourceIfNewer)
					{
						text5 = " PushDownChangedResourceFilesOnly =\"TRUE\"";
					}
					stringBuilder.AppendFormat("<ContentType ID=\"{0}\" Name=\"{1}\" Group=\"$Resources:CustomContentTypesGroup\" Description=\"{2}\" ProgId=\"{3}\" Version=\"{4}\"" + text4 + text5 + "><Folder TargetName=\"{5}\"/>", new object[]
					{
						this.m_id,
						name,
						text3,
						this.m_strProgId,
						0,
						SPResourcePath.ToDecodedUrl(this.m_strFolder)
					});
					stringBuilder.Append(strXmlNonLocalized, num, strXmlNonLocalized.Length - num);
					this.m_strXmlNonLocalized = stringBuilder.ToString();
				}
			}
			this.m_fldlnks.Scope = this.ScopePath;
			this.m_iVer = 0;
		}

		// Token: 0x0600C0FB RID: 49403 RVA: 0x004DF436 File Offset: 0x004DD636
		public SPContentType(SPContentType parentContentType, SPContentTypeCollection collection, string name)
			: this(SPContentTypeId.Empty, parentContentType, collection)
		{
			this.Initialize(parentContentType, collection, name);
		}

		// Token: 0x170039B5 RID: 14773
		// (get) Token: 0x0600C0FC RID: 49404 RVA: 0x004DF44E File Offset: 0x004DD64E
		// (set) Token: 0x0600C0FD RID: 49405 RVA: 0x004DF456 File Offset: 0x004DD656
		internal bool WebNeedClosing
		{
			get
			{
				return this.m_bWebNeedClosing;
			}
			set
			{
				this.m_bWebNeedClosing = value;
			}
		}

		// Token: 0x0600C0FE RID: 49406 RVA: 0x004DF45F File Offset: 0x004DD65F
		internal void CloseWebAsNecessary()
		{
			if (this.WebNeedClosing && this.m_web != null)
			{
				this.m_web.Close();
				this.m_web = null;
			}
		}

		// Token: 0x170039B6 RID: 14774
		// (get) Token: 0x0600C0FF RID: 49407 RVA: 0x004DF483 File Offset: 0x004DD683
		// (set) Token: 0x0600C100 RID: 49408 RVA: 0x004DF48B File Offset: 0x004DD68B
		internal bool PushingDown
		{
			get
			{
				return this.m_Pushingdown;
			}
			set
			{
				this.m_Pushingdown = value;
			}
		}

		// Token: 0x170039B7 RID: 14775
		// (get) Token: 0x0600C101 RID: 49409 RVA: 0x004DF494 File Offset: 0x004DD694
		// (set) Token: 0x0600C102 RID: 49410 RVA: 0x004DF49C File Offset: 0x004DD69C
		internal bool Upgrading
		{
			get
			{
				return this.m_upgrading;
			}
			set
			{
				this.m_upgrading = value;
			}
		}

		// Token: 0x170039B8 RID: 14776
		// (get) Token: 0x0600C103 RID: 49411 RVA: 0x004DF4A5 File Offset: 0x004DD6A5
		// (set) Token: 0x0600C104 RID: 49412 RVA: 0x004DF4AD File Offset: 0x004DD6AD
		[ClientCallable]
		public bool Sealed
		{
			get
			{
				return this.m_bSealed;
			}
			set
			{
				if (!this.Web.CurrentUser.IsSiteAdmin)
				{
					throw new UnauthorizedAccessException();
				}
				this.SetSealed(value);
			}
		}

		// Token: 0x0600C105 RID: 49413 RVA: 0x004DF4D0 File Offset: 0x004DD6D0
		private void SetSealed(bool value)
		{
			SPChangeEntry spchangeEntry = null;
			if (!this.m_bLoading)
			{
				spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_bSealed, value, MethodBase.GetCurrentMethod());
			}
			if (!this.m_bSealed)
			{
				this.m_bSealedOld = this.m_bSealed;
			}
			this.m_bSealed = value;
			this.OnChanged(spchangeEntry);
		}

		// Token: 0x170039B9 RID: 14777
		// (get) Token: 0x0600C106 RID: 49414 RVA: 0x004DF526 File Offset: 0x004DD726
		public int Version
		{
			get
			{
				return this.m_iVer;
			}
		}

		// Token: 0x0600C107 RID: 49415 RVA: 0x004DF52E File Offset: 0x004DD72E
		internal void SetVersion(int value)
		{
			this.m_iVer = value;
		}

		// Token: 0x0600C108 RID: 49416 RVA: 0x004DF537 File Offset: 0x004DD737
		internal void FixFolder(SPResourcePath folder)
		{
			if (this.m_strFolder.DecodedUrl.Length == 0 || this.m_strFolder == folder)
			{
				this.m_strFolder = SPResourcePath.FromDecodedUrl("_cts/" + SPResourcePath.ToDecodedUrl(folder));
			}
		}

		// Token: 0x170039BA RID: 14778
		// (get) Token: 0x0600C109 RID: 49417 RVA: 0x004DF574 File Offset: 0x004DD774
		// (set) Token: 0x0600C10A RID: 49418 RVA: 0x004DF58C File Offset: 0x004DD78C
		[ClientCallable]
		public string DisplayFormTemplateName
		{
			get
			{
				if (this.m_strDispForm == null)
				{
					this.ReadFormTemplates();
				}
				return this.m_strDispForm;
			}
			set
			{
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_strDispForm, value, MethodBase.GetCurrentMethod());
				}
				this.m_strDispForm = value;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x170039BB RID: 14779
		// (get) Token: 0x0600C10B RID: 49419 RVA: 0x004DF5C4 File Offset: 0x004DD7C4
		// (set) Token: 0x0600C10C RID: 49420 RVA: 0x004DF5DC File Offset: 0x004DD7DC
		[ClientCallable]
		public string EditFormTemplateName
		{
			get
			{
				if (this.m_strEditForm == null)
				{
					this.ReadFormTemplates();
				}
				return this.m_strEditForm;
			}
			set
			{
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_strEditForm, value, MethodBase.GetCurrentMethod());
				}
				this.m_strEditForm = value;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x170039BC RID: 14780
		// (get) Token: 0x0600C10D RID: 49421 RVA: 0x004DF614 File Offset: 0x004DD814
		// (set) Token: 0x0600C10E RID: 49422 RVA: 0x004DF62C File Offset: 0x004DD82C
		[ClientCallable]
		public string NewFormTemplateName
		{
			get
			{
				if (this.m_strNewForm == null)
				{
					this.ReadFormTemplates();
				}
				return this.m_strNewForm;
			}
			set
			{
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_strNewForm, value, MethodBase.GetCurrentMethod());
				}
				this.m_strNewForm = value;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x170039BD RID: 14781
		// (get) Token: 0x0600C10F RID: 49423 RVA: 0x004DF664 File Offset: 0x004DD864
		// (set) Token: 0x0600C110 RID: 49424 RVA: 0x004DF67C File Offset: 0x004DD87C
		[ClientCallable]
		public string NewFormUrl
		{
			get
			{
				if (this.m_strNewUrl == null)
				{
					this.ReadFormUrls();
				}
				return this.m_strNewUrl;
			}
			set
			{
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_strNewUrl, value, MethodBase.GetCurrentMethod());
				}
				this.m_strNewUrl = value;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x170039BE RID: 14782
		// (get) Token: 0x0600C111 RID: 49425 RVA: 0x004DF6B4 File Offset: 0x004DD8B4
		// (set) Token: 0x0600C112 RID: 49426 RVA: 0x004DF6CC File Offset: 0x004DD8CC
		[ClientCallable]
		public string MobileNewFormUrl
		{
			get
			{
				if (this.m_strMobileNewUrl == null)
				{
					this.ReadFormUrls();
				}
				return this.m_strMobileNewUrl;
			}
			set
			{
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_strMobileNewUrl, value, MethodBase.GetCurrentMethod());
				}
				this.m_strMobileNewUrl = value;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x170039BF RID: 14783
		// (get) Token: 0x0600C113 RID: 49427 RVA: 0x004DF704 File Offset: 0x004DD904
		// (set) Token: 0x0600C114 RID: 49428 RVA: 0x004DF71C File Offset: 0x004DD91C
		[ClientCallable]
		public string EditFormUrl
		{
			get
			{
				if (this.m_strEditUrl == null)
				{
					this.ReadFormUrls();
				}
				return this.m_strEditUrl;
			}
			set
			{
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_strEditUrl, value, MethodBase.GetCurrentMethod());
				}
				this.m_strEditUrl = value;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x170039C0 RID: 14784
		// (get) Token: 0x0600C115 RID: 49429 RVA: 0x004DF754 File Offset: 0x004DD954
		// (set) Token: 0x0600C116 RID: 49430 RVA: 0x004DF76C File Offset: 0x004DD96C
		[ClientCallable]
		public string MobileEditFormUrl
		{
			get
			{
				if (this.m_strMobileEditUrl == null)
				{
					this.ReadFormUrls();
				}
				return this.m_strMobileEditUrl;
			}
			set
			{
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_strMobileEditUrl, value, MethodBase.GetCurrentMethod());
				}
				this.m_strMobileEditUrl = value;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x170039C1 RID: 14785
		// (get) Token: 0x0600C117 RID: 49431 RVA: 0x004DF7A4 File Offset: 0x004DD9A4
		// (set) Token: 0x0600C118 RID: 49432 RVA: 0x004DF7BC File Offset: 0x004DD9BC
		[ClientCallable]
		public string DisplayFormUrl
		{
			get
			{
				if (this.m_strDispUrl == null)
				{
					this.ReadFormUrls();
				}
				return this.m_strDispUrl;
			}
			set
			{
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_strDispUrl, value, MethodBase.GetCurrentMethod());
				}
				this.m_strDispUrl = value;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x170039C2 RID: 14786
		// (get) Token: 0x0600C119 RID: 49433 RVA: 0x004DF7F4 File Offset: 0x004DD9F4
		// (set) Token: 0x0600C11A RID: 49434 RVA: 0x004DF80C File Offset: 0x004DDA0C
		[ClientCallable]
		public string MobileDisplayFormUrl
		{
			get
			{
				if (this.m_strMobileDispUrl == null)
				{
					this.ReadFormUrls();
				}
				return this.m_strMobileDispUrl;
			}
			set
			{
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_strMobileDispUrl, value, MethodBase.GetCurrentMethod());
				}
				this.m_strMobileDispUrl = value;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x0600C11B RID: 49435 RVA: 0x004DF844 File Offset: 0x004DDA44
		private void ReadFormTemplates()
		{
			string text = this.XmlDocuments["http://schemas.microsoft.com/sharepoint/v3/contenttype/forms"];
			if (text != null)
			{
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				bool flag = false;
				xmlTextReader.MoveToContent();
				xmlTextReader.Read();
				while (!flag && xmlTextReader.LocalName != "FormTemplates")
				{
					string localName = xmlTextReader.LocalName;
					string text2 = xmlTextReader.ReadInnerXml();
					string text3;
					if ((text3 = localName) != null)
					{
						if (!(text3 == "Display"))
						{
							if (!(text3 == "Edit"))
							{
								if (text3 == "New")
								{
									if (this.m_strNewForm == null)
									{
										this.m_strNewForm = text2;
										continue;
									}
									continue;
								}
							}
							else
							{
								if (this.m_strEditForm == null)
								{
									this.m_strEditForm = text2;
									continue;
								}
								continue;
							}
						}
						else
						{
							if (this.m_strDispForm == null)
							{
								this.m_strDispForm = text2;
								continue;
							}
							continue;
						}
					}
					flag = true;
				}
			}
			if (this.m_strDispForm == null)
			{
				this.m_strDispForm = string.Empty;
			}
			if (this.m_strEditForm == null)
			{
				this.m_strEditForm = string.Empty;
			}
			if (this.m_strNewForm == null)
			{
				this.m_strNewForm = string.Empty;
			}
		}

		// Token: 0x0600C11C RID: 49436 RVA: 0x004DF958 File Offset: 0x004DDB58
		private void SaveFormTemplates()
		{
			if (this.DisplayFormTemplateName.Length == 0 && this.EditFormTemplateName.Length == 0 && this.NewFormTemplateName.Length == 0)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			xmlTextWriter.WriteStartElement("FormTemplates", "http://schemas.microsoft.com/sharepoint/v3/contenttype/forms");
			xmlTextWriter.WriteAttributeString("xmlns", "http://schemas.microsoft.com/sharepoint/v3/contenttype/forms");
			if (this.m_strDispForm != null && this.m_strDispForm.Length > 0)
			{
				xmlTextWriter.WriteElementString("Display", this.m_strDispForm);
			}
			if (this.m_strEditForm != null && this.m_strEditForm.Length > 0)
			{
				xmlTextWriter.WriteElementString("Edit", this.m_strEditForm);
			}
			if (this.m_strNewForm != null && this.m_strNewForm.Length > 0)
			{
				xmlTextWriter.WriteElementString("New", this.m_strNewForm);
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
			string text = stringBuilder.ToString();
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			string text2 = this.XmlDocuments["http://schemas.microsoft.com/sharepoint/v3/contenttype/forms"];
			bool flag = this.XmlDocuments.SetLoading(true);
			if (text2 != null)
			{
				this.XmlDocuments.Delete("http://schemas.microsoft.com/sharepoint/v3/contenttype/forms");
			}
			this.XmlDocuments.Add(xmlDocument);
			this.XmlDocuments.SetLoading(flag);
		}

		// Token: 0x0600C11D RID: 49437 RVA: 0x004DFAE4 File Offset: 0x004DDCE4
		private void ReadFormUrls()
		{
			string text = this.XmlDocuments["http://schemas.microsoft.com/sharepoint/v3/contenttype/forms/url"];
			if (text != null)
			{
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				bool flag = false;
				xmlTextReader.MoveToContent();
				xmlTextReader.Read();
				while (!flag && xmlTextReader.LocalName != "FormUrls")
				{
					string localName = xmlTextReader.LocalName;
					string text2 = xmlTextReader.ReadInnerXml();
					string text3;
					switch (text3 = localName)
					{
					case "Display":
						if (this.m_strDispUrl == null)
						{
							this.m_strDispUrl = this.Localize(text2, this.Web.UICulture);
							continue;
						}
						continue;
					case "Edit":
						if (this.m_strEditUrl == null)
						{
							this.m_strEditUrl = this.Localize(text2, this.Web.UICulture);
							continue;
						}
						continue;
					case "New":
						if (this.m_strNewUrl == null)
						{
							this.m_strNewUrl = this.Localize(text2, this.Web.UICulture);
							continue;
						}
						continue;
					case "MobileDisplay":
						if (this.m_strMobileDispUrl == null)
						{
							this.m_strMobileDispUrl = text2;
							continue;
						}
						continue;
					case "MobileEdit":
						if (this.m_strMobileEditUrl == null)
						{
							this.m_strMobileEditUrl = text2;
							continue;
						}
						continue;
					case "MobileNew":
						if (this.m_strMobileNewUrl == null)
						{
							this.m_strMobileNewUrl = text2;
							continue;
						}
						continue;
					}
					flag = true;
				}
			}
			if (this.m_strDispUrl == null)
			{
				this.m_strDispUrl = string.Empty;
			}
			if (this.m_strEditUrl == null)
			{
				this.m_strEditUrl = string.Empty;
			}
			if (this.m_strNewUrl == null)
			{
				this.m_strNewUrl = string.Empty;
			}
			if (this.m_strMobileDispUrl == null)
			{
				this.m_strMobileDispUrl = string.Empty;
			}
			if (this.m_strMobileEditUrl == null)
			{
				this.m_strMobileEditUrl = string.Empty;
			}
			if (this.m_strMobileNewUrl == null)
			{
				this.m_strMobileNewUrl = string.Empty;
			}
		}

		// Token: 0x0600C11E RID: 49438 RVA: 0x004DFD10 File Offset: 0x004DDF10
		private void SaveFormUrls()
		{
			string text;
			bool flag;
			if (this.DisplayFormUrl.Length == 0 && this.EditFormUrl.Length == 0 && this.NewFormUrl.Length == 0 && this.MobileDisplayFormUrl.Length == 0 && this.MobileEditFormUrl.Length == 0 && this.MobileNewFormUrl.Length == 0)
			{
				text = this.XmlDocuments["http://schemas.microsoft.com/sharepoint/v3/contenttype/forms/url"];
				flag = this.XmlDocuments.SetLoading(true);
				if (text != null)
				{
					this.XmlDocuments.Delete("http://schemas.microsoft.com/sharepoint/v3/contenttype/forms/url");
				}
				this.XmlDocuments.SetLoading(flag);
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			xmlTextWriter.WriteStartElement("FormUrls", "http://schemas.microsoft.com/sharepoint/v3/contenttype/forms/url");
			xmlTextWriter.WriteAttributeString("xmlns", "http://schemas.microsoft.com/sharepoint/v3/contenttype/forms/url");
			if (this.m_strDispUrl != null && this.m_strDispUrl.Length > 0)
			{
				xmlTextWriter.WriteElementString("Display", this.m_strDispUrl);
			}
			if (this.m_strEditUrl != null && this.m_strEditUrl.Length > 0)
			{
				xmlTextWriter.WriteElementString("Edit", this.m_strEditUrl);
			}
			if (this.m_strNewUrl != null && this.m_strNewUrl.Length > 0)
			{
				xmlTextWriter.WriteElementString("New", this.m_strNewUrl);
			}
			if (this.m_strMobileDispUrl != null && this.m_strMobileDispUrl.Length > 0)
			{
				xmlTextWriter.WriteElementString("MobileDisplay", this.m_strMobileDispUrl);
			}
			if (this.m_strMobileEditUrl != null && this.m_strMobileEditUrl.Length > 0)
			{
				xmlTextWriter.WriteElementString("MobileEdit", this.m_strMobileEditUrl);
			}
			if (this.m_strMobileNewUrl != null && this.m_strMobileNewUrl.Length > 0)
			{
				xmlTextWriter.WriteElementString("MobileNew", this.m_strMobileNewUrl);
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
			string text2 = stringBuilder.ToString();
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text2)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			text = this.XmlDocuments["http://schemas.microsoft.com/sharepoint/v3/contenttype/forms/url"];
			flag = this.XmlDocuments.SetLoading(true);
			if (text != null)
			{
				this.XmlDocuments.Delete("http://schemas.microsoft.com/sharepoint/v3/contenttype/forms/url");
			}
			this.XmlDocuments.Add(xmlDocument);
			this.XmlDocuments.SetLoading(flag);
		}

		// Token: 0x170039C3 RID: 14787
		// (get) Token: 0x0600C11F RID: 49439 RVA: 0x004DFF78 File Offset: 0x004DE178
		[ClientCallableProperty]
		public SPContentTypeId Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x170039C4 RID: 14788
		// (get) Token: 0x0600C120 RID: 49440 RVA: 0x004DFF80 File Offset: 0x004DE180
		[ClientCallableProperty]
		internal string StringId
		{
			get
			{
				SPContentTypeId id = this.Id;
				return this.Id.ToString();
			}
		}

		// Token: 0x170039C5 RID: 14789
		// (get) Token: 0x0600C121 RID: 49441 RVA: 0x004DFFA8 File Offset: 0x004DE1A8
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetContentTypeCanonicalId(this);
			}
		}

		// Token: 0x170039C6 RID: 14790
		// (get) Token: 0x0600C122 RID: 49442 RVA: 0x004DFFB0 File Offset: 0x004DE1B0
		// (set) Token: 0x0600C123 RID: 49443 RVA: 0x004DFFB8 File Offset: 0x004DE1B8
		[ClientCallable]
		public bool ReadOnly
		{
			get
			{
				return this.m_bReadOnly;
			}
			set
			{
				if (this.m_bReadOnly == value)
				{
					return;
				}
				this.SetReadOnly(value);
			}
		}

		// Token: 0x0600C124 RID: 49444 RVA: 0x004DFFCC File Offset: 0x004DE1CC
		private void SetReadOnly(bool value)
		{
			SPChangeEntry spchangeEntry = null;
			if (!this.m_bLoading)
			{
				spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_bReadOnly, value, MethodBase.GetCurrentMethod());
			}
			if (!this.m_bReadOnly)
			{
				this.m_bReadOnlyOld = this.m_bReadOnly;
			}
			this.m_bReadOnly = value;
			this.OnChanged(spchangeEntry);
		}

		// Token: 0x170039C7 RID: 14791
		// (get) Token: 0x0600C125 RID: 49445 RVA: 0x004E0022 File Offset: 0x004DE222
		internal bool ReadOnlyOld
		{
			get
			{
				return this.m_bReadOnlyOld;
			}
		}

		// Token: 0x170039C8 RID: 14792
		// (get) Token: 0x0600C126 RID: 49446 RVA: 0x004E002C File Offset: 0x004DE22C
		// (set) Token: 0x0600C127 RID: 49447 RVA: 0x004E0078 File Offset: 0x004DE278
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public string Name
		{
			get
			{
				string text;
				if (CultureInfo.CurrentUICulture.LCID == this.Web.UICulture.LCID || this.NameResource == null)
				{
					text = this.NameLocalized;
				}
				else
				{
					text = this.NameResource.Value;
				}
				return text;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value == this.m_strName)
				{
					return;
				}
				string text;
				this.ValidateNameWithResource(value, out text);
				if (SPUtility.StsCompareStrings(this.Name, text))
				{
					return;
				}
				if (this.Localized && this.NameResource != null)
				{
					this.NameResource.Value = value;
				}
				string text2;
				if (CultureInfo.CurrentUICulture.LCID == this.Web.UICulture.LCID || this.m_bLoading || !this.Localized)
				{
					if (this.Collection != null && this.m_strName.Length > 0)
					{
						if (this.Collection[value] != null)
						{
							ULS.SendTraceTag(2408522U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Duplicate content type name. ID:{0}; Original name:{1}; Original localized name: {2}; New name:{3}; New localized name: {4}.", new object[] { this.Id, this.m_strName, this.Name, value, text }));
							throw new SPException(SPResource.GetString("DuplicateContentTypeName", new object[] { value }));
						}
						if (text != null && this.Collection[text] != null)
						{
							ULS.SendTraceTag(2408523U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Duplicate content type name. ID:{0}; Original name:{1}; Original localized name: {2}; New name:{3}; New localized name: {4}.", new object[] { this.Id, this.m_strName, this.Name, value, text }));
							throw new SPException(SPResource.GetString("DuplicateContentTypeName", new object[] { text }));
						}
						this.Collection.Rename(this, this.m_strName, value);
					}
					text2 = value;
				}
				else
				{
					text2 = this.NameLocalized;
				}
				if (this.m_strName.Length > 0)
				{
					this.m_bRenamed = true;
				}
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.UpdateNoPush, this.m_strName, text2, MethodBase.GetCurrentMethod());
				}
				this.m_strName = text2;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x170039C9 RID: 14793
		// (get) Token: 0x0600C128 RID: 49448 RVA: 0x004E0288 File Offset: 0x004DE488
		[ClientCallable]
		public SPUserResource NameResource
		{
			get
			{
				if (this.m_nameResource == null)
				{
					string strName = this.m_strName;
					if (this.List != null)
					{
						if (CultureInfo.CurrentUICulture.LCID != this.Web.UICulture.LCID && (string.IsNullOrEmpty(strName) || !strName.StartsWith("$Resources", StringComparison.Ordinal)))
						{
							this.m_nameResource = this.List.UserResources["_CTName" + this.Id.ToString()];
						}
						if (this.m_nameResource == null)
						{
							this.m_nameResource = new SPUserResource("_CTName" + this.Id.ToString(), this.NameLocalized, SPResourceType.SingleLine, this.List, strName, this.Web.UICulture, false);
						}
					}
					else if (this.Web != null)
					{
						if (CultureInfo.CurrentUICulture.LCID != this.Web.UICulture.LCID && (string.IsNullOrEmpty(strName) || !strName.StartsWith("$Resources", StringComparison.Ordinal)))
						{
							this.m_nameResource = this.Web.UserResources["_CTName" + this.Id.ToString()];
						}
						if (this.m_nameResource == null)
						{
							this.m_nameResource = new SPUserResource("_CTName" + this.Id.ToString(), this.NameLocalized, SPResourceType.SingleLine, this.Web, strName, this.Web.UICulture, false);
						}
					}
				}
				return this.m_nameResource;
			}
		}

		// Token: 0x170039CA RID: 14794
		// (get) Token: 0x0600C129 RID: 49449 RVA: 0x004E0430 File Offset: 0x004DE630
		internal string NameLocalized
		{
			get
			{
				string text = this.m_strName;
				if (!string.IsNullOrEmpty(text) && SPLocalizationCollection.HasLocalizations(text))
				{
					text = this.Localize(text, this.Web.LanguageCulture);
				}
				if (string.IsNullOrEmpty(text))
				{
					text = this.StringId;
					if (text == null)
					{
						text = string.Empty;
					}
				}
				return text;
			}
		}

		// Token: 0x170039CB RID: 14795
		// (get) Token: 0x0600C12A RID: 49450 RVA: 0x004E0480 File Offset: 0x004DE680
		// (set) Token: 0x0600C12B RID: 49451 RVA: 0x004E0488 File Offset: 0x004DE688
		public Guid FeatureId
		{
			get
			{
				return this.m_featureId;
			}
			internal set
			{
				this.m_featureId = value;
			}
		}

		// Token: 0x170039CC RID: 14796
		// (get) Token: 0x0600C12C RID: 49452 RVA: 0x004E0491 File Offset: 0x004DE691
		// (set) Token: 0x0600C12D RID: 49453 RVA: 0x004E0499 File Offset: 0x004DE699
		internal Guid SolutionId
		{
			get
			{
				return this.m_solutionId;
			}
			set
			{
				this.m_solutionId = value;
			}
		}

		// Token: 0x170039CD RID: 14797
		// (get) Token: 0x0600C12E RID: 49454 RVA: 0x004E04A2 File Offset: 0x004DE6A2
		internal string ProgId
		{
			get
			{
				return this.m_strProgId;
			}
		}

		// Token: 0x0600C12F RID: 49455 RVA: 0x004E04AC File Offset: 0x004DE6AC
		internal void AppendRenameProc(StringBuilder sb)
		{
			if (this.m_bRenamed)
			{
				sb.AppendFormat(" EXEC proc_RenameListItemContentType '{0}', '{1}', {2}, N'{3}';", new object[]
				{
					this.List.ParentWeb.Site.ID.ToString("D"),
					this.List.ID.ToString("D"),
					this.Id.ToString(),
					this.Name.Replace("'", "''")
				});
			}
		}

		// Token: 0x0600C130 RID: 49456 RVA: 0x004E0548 File Offset: 0x004DE748
		public static void ValidateName(string name)
		{
			if (name == null || name.Length == 0)
			{
				throw new SPException(SPResource.GetString("ContentTypeNameEmpty", new object[0]));
			}
			if (name.IndexOfAny(SPContentType.s_rgchInvalid) > -1 || name[name.Length - 1] == '.' || name.IndexOf("..") != -1 || char.IsWhiteSpace(name, 0) || char.IsWhiteSpace(name, name.Length - 1))
			{
				ULS.SendTraceTag(1664643695U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Invalid Content Type Name: {0}", new object[] { name }) });
				throw new SPInvalidContentTypeNameException(name);
			}
			if (name.Length > SPFile.MaxLeafName)
			{
				throw new SPException(SPResource.GetString("StringValueTooLong", new object[] { SPFile.MaxLeafName }));
			}
		}

		// Token: 0x0600C131 RID: 49457 RVA: 0x004E0634 File Offset: 0x004DE834
		private void ValidateNameWithResource(string strVal, out string strLocalized)
		{
			string text = strVal;
			bool flag = SPLocalizationCollection.HasLocalizations(text);
			strLocalized = null;
			if (flag && this.List == null)
			{
				if (this.Localizations != null)
				{
					this.Localizations.Localize(text, out text);
				}
				if (SPLocalizationCollection.HasLocalizations(text))
				{
					text = this.Web.Request.LocalizeText(text, this.Web.Language, null, false);
				}
				if (SPLocalizationCollection.HasLocalizations(text))
				{
					Guid rootFeatureId = this.RootFeatureId;
					text = this.Web.Request.LocalizeText(text, this.Web.Language, rootFeatureId.ToString("B"), false);
				}
			}
			strLocalized = text;
			SPContentType.ValidateName(text);
		}

		// Token: 0x170039CE RID: 14798
		// (get) Token: 0x0600C132 RID: 49458 RVA: 0x004E06D8 File Offset: 0x004DE8D8
		// (set) Token: 0x0600C133 RID: 49459 RVA: 0x004E0724 File Offset: 0x004DE924
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public string Description
		{
			get
			{
				string text;
				if (CultureInfo.CurrentUICulture.LCID == this.Web.UICulture.LCID || this.DescriptionResource == null)
				{
					text = this.DescriptionLocalized;
				}
				else
				{
					text = this.DescriptionResource.Value;
				}
				return text;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this.Localized && this.DescriptionResource != null)
				{
					this.DescriptionResource.Value = value;
				}
				string text;
				if (CultureInfo.CurrentUICulture.LCID == this.Web.UICulture.LCID || this.m_bLoading || !this.Localized)
				{
					text = value;
				}
				else
				{
					text = this.DescriptionLocalized;
				}
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.UpdateNoPush, this.m_strDesc, text, MethodBase.GetCurrentMethod());
				}
				this.m_strDesc = text;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x170039CF RID: 14799
		// (get) Token: 0x0600C134 RID: 49460 RVA: 0x004E07BD File Offset: 0x004DE9BD
		// (set) Token: 0x0600C135 RID: 49461 RVA: 0x004E07C8 File Offset: 0x004DE9C8
		[ClientCallable]
		public string JSLink
		{
			get
			{
				return this.m_strJSLink;
			}
			set
			{
				if (this.Web == null || SPWebPartManager.CanUserScript(this.Web))
				{
					string text = (string.IsNullOrEmpty(value) ? string.Empty : value);
					SPChangeEntry spchangeEntry = null;
					if (!this.m_bLoading)
					{
						spchangeEntry = new SPChangeEntry(SPChangeAction.UpdateNoPush, this.m_strJSLink, text, MethodBase.GetCurrentMethod());
					}
					this.m_strJSLink = text;
					this.OnChanged(spchangeEntry);
					return;
				}
				ULS.SendTraceTag(9200709U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Failed to Set SPContentType.JSLink for ContentType {0} in Web {1}", new object[]
				{
					this.Id,
					this.Web.Url
				});
			}
		}

		// Token: 0x170039D0 RID: 14800
		// (get) Token: 0x0600C136 RID: 49462 RVA: 0x004E0864 File Offset: 0x004DEA64
		[ClientCallable]
		public SPUserResource DescriptionResource
		{
			get
			{
				if (this.m_descriptionResource == null)
				{
					string strDesc = this.m_strDesc;
					if (this.List != null)
					{
						if (CultureInfo.CurrentUICulture.LCID != this.Web.UICulture.LCID && (string.IsNullOrEmpty(strDesc) || !strDesc.StartsWith("$Resources", StringComparison.Ordinal)))
						{
							this.m_descriptionResource = this.List.UserResources["_CTDesc" + this.Id.ToString()];
						}
						if (this.m_descriptionResource == null)
						{
							this.m_descriptionResource = new SPUserResource("_CTDesc" + this.Id.ToString(), this.DescriptionLocalized, SPResourceType.MultiLine, this.List, strDesc, this.Web.UICulture, false);
						}
					}
					else if (this.Web != null)
					{
						if (CultureInfo.CurrentUICulture.LCID != this.Web.UICulture.LCID && (string.IsNullOrEmpty(strDesc) || !strDesc.StartsWith("$Resources", StringComparison.Ordinal)))
						{
							this.m_descriptionResource = this.Web.UserResources["_CTDesc" + this.Id.ToString()];
						}
						if (this.m_descriptionResource == null)
						{
							this.m_descriptionResource = new SPUserResource("_CTDesc" + this.Id.ToString(), this.DescriptionLocalized, SPResourceType.MultiLine, this.Web, strDesc, this.Web.UICulture, false);
						}
					}
				}
				return this.m_descriptionResource;
			}
		}

		// Token: 0x170039D1 RID: 14801
		// (get) Token: 0x0600C137 RID: 49463 RVA: 0x004E0A0C File Offset: 0x004DEC0C
		private string DescriptionLocalized
		{
			get
			{
				string text = this.m_strDesc;
				if (!string.IsNullOrEmpty(text) && SPLocalizationCollection.HasLocalizations(text))
				{
					text = this.Localize(text, this.Web.LanguageCulture);
				}
				return text;
			}
		}

		// Token: 0x170039D2 RID: 14802
		// (get) Token: 0x0600C138 RID: 49464 RVA: 0x004E0A44 File Offset: 0x004DEC44
		// (set) Token: 0x0600C139 RID: 49465 RVA: 0x004E0A4C File Offset: 0x004DEC4C
		[ClientCallable]
		public bool Hidden
		{
			get
			{
				return this.m_bHidden;
			}
			set
			{
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.UpdateNoPush, this.m_bHidden, value, MethodBase.GetCurrentMethod());
				}
				this.m_bHidden = value;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x170039D3 RID: 14803
		// (get) Token: 0x0600C13A RID: 49466 RVA: 0x004E0A8E File Offset: 0x004DEC8E
		[ClientCallable]
		public string Scope
		{
			get
			{
				return SPResourcePath.ToDecodedUrl(this.ScopePath);
			}
		}

		// Token: 0x170039D4 RID: 14804
		// (get) Token: 0x0600C13B RID: 49467 RVA: 0x004E0A9B File Offset: 0x004DEC9B
		internal SPResourcePath ScopePath
		{
			get
			{
				if (this.m_strScope.DecodedUrl.Length == 0)
				{
					this.m_strScope = SPContentType.GetScope(this.List, this.Web);
				}
				return SPResourcePath.Concat(SPResourcePath.DirectorySeparator, this.m_strScope);
			}
		}

		// Token: 0x0600C13C RID: 49468 RVA: 0x004E0AD6 File Offset: 0x004DECD6
		internal void SetScope(SPResourcePath strScope)
		{
			this.m_strScope = strScope;
		}

		// Token: 0x0600C13D RID: 49469 RVA: 0x004E0ADF File Offset: 0x004DECDF
		internal static SPResourcePath GetScope(SPList list, SPWeb web)
		{
			if (list != null)
			{
				return SPContentType.ScopeFromList(list, true);
			}
			return SPUtility.ServerRelativeUrlForStore(web.ServerRelativePath);
		}

		// Token: 0x0600C13E RID: 49470 RVA: 0x004E0AF8 File Offset: 0x004DECF8
		[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
		private static SPResourcePath ScopeFromList(SPList list, bool bRelative)
		{
			string text = list.RootFolder.ServerRelativeUrl;
			if (text.Length > 0 && text[0] == '/' && bRelative)
			{
				text = text.Substring(1, text.Length - 1);
			}
			return SPResourcePath.FromDecodedUrl(text);
		}

		// Token: 0x0600C13F RID: 49471 RVA: 0x004E0B3E File Offset: 0x004DED3E
		internal SPResourcePath WebRelativeUrlFromList(SPList list)
		{
			return this.Web.GetWebRelativeUrlFromUrl(SPContentType.ScopeFromList(list, false), true, false);
		}

		// Token: 0x170039D5 RID: 14805
		// (get) Token: 0x0600C140 RID: 49472 RVA: 0x004E0B54 File Offset: 0x004DED54
		// (set) Token: 0x0600C141 RID: 49473 RVA: 0x004E0B8C File Offset: 0x004DED8C
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 128)]
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		public string Group
		{
			get
			{
				string text = this.m_strGroup;
				if (string.IsNullOrEmpty(text))
				{
					text = "$Resources:core,CustomContentTypesGroup";
				}
				if (SPLocalizationCollection.HasLocalizations(text))
				{
					text = this.Localize(text, CultureInfo.CurrentUICulture);
				}
				return text;
			}
			set
			{
				if (value == null)
				{
					value = "$Resources:core,CustomContentTypesGroup";
				}
				value = value.Trim();
				if (value.Length == 0)
				{
					throw new SPException(SPResource.GetString("GroupCantBeEmpty", new object[0]));
				}
				if (value.Length > 128)
				{
					throw new SPException(SPResource.GetString("StringValueTooLong", new object[] { 128 }));
				}
				if (!value.Equals(this.m_strGroup, StringComparison.Ordinal))
				{
					SPChangeEntry spchangeEntry = null;
					bool flag = !string.IsNullOrEmpty(this.m_strGroup);
					if (flag && !this.m_bLoading)
					{
						spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_strGroup, value, MethodBase.GetCurrentMethod());
					}
					this.m_strGroup = value;
					if (flag)
					{
						this.OnChanged(spchangeEntry);
					}
				}
			}
		}

		// Token: 0x170039D6 RID: 14806
		// (get) Token: 0x0600C142 RID: 49474 RVA: 0x004E0C4A File Offset: 0x004DEE4A
		[Child(typeof(SPFieldLinkCollection))]
		[ClientCallable]
		public SPFieldLinkCollection FieldLinks
		{
			get
			{
				return this.m_fldlnks;
			}
		}

		// Token: 0x170039D7 RID: 14807
		// (get) Token: 0x0600C143 RID: 49475 RVA: 0x004E0C54 File Offset: 0x004DEE54
		[ClientCallable]
		[Child(typeof(SPContentTypeWorkflowAssociationCollection))]
		public SPWorkflowAssociationCollection WorkflowAssociations
		{
			get
			{
				if (this.m_wac == null)
				{
					this.m_wac = new SPContentTypeWorkflowAssociationCollection(this);
					if (this.Localized)
					{
						this.m_wac.FetchData();
						if (this.m_cm != null)
						{
							this.m_wac.AttachMonitor(this.m_cm);
						}
					}
				}
				return this.m_wac;
			}
		}

		// Token: 0x0600C144 RID: 49476 RVA: 0x004E0CA8 File Offset: 0x004DEEA8
		[Obsolete("Use WorkflowAssociations.Add() instead")]
		public SPWorkflowAssociation AddWorkflowAssociation(SPWorkflowAssociation workflowAssociation)
		{
			if (SPWorkflowManager.IsLegacyWorkflowDisabled(this.Web.Site))
			{
				throw new ArgumentException(SPResource.GetString("AssociateWorkflowTemplateDisabled", new object[0]));
			}
			if (workflowAssociation == null)
			{
				throw new ArgumentNullException();
			}
			if (workflowAssociation.IsDeclarative && !this.Web.Site.UserDefinedWorkflowsEnabled)
			{
				throw new ArgumentException(SPResource.GetString("AssociateWorkflowTemplateDisabled", new object[0]));
			}
			if (this.Id.IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
			{
				throw new ArgumentException(SPResource.GetString("WorkflowAssociationWithTaskContentTypeError", new object[0]));
			}
			return this.WorkflowAssociations.Add(workflowAssociation);
		}

		// Token: 0x0600C145 RID: 49477 RVA: 0x004E0D50 File Offset: 0x004DEF50
		[Obsolete("Use WorkflowAssociations.Remove() instead")]
		public void RemoveWorkflowAssociation(SPWorkflowAssociation workflowAssociation)
		{
			if (workflowAssociation == null)
			{
				throw new ArgumentNullException();
			}
			SPContentTypeWorkflowAssociationCollection spcontentTypeWorkflowAssociationCollection = this.WorkflowAssociations as SPContentTypeWorkflowAssociationCollection;
			spcontentTypeWorkflowAssociationCollection.RemoveByParentId(workflowAssociation.ParentAssociationId);
		}

		// Token: 0x0600C146 RID: 49478 RVA: 0x004E0D7E File Offset: 0x004DEF7E
		[Obsolete("Use WorkflowAssociations.Update() instead")]
		public void UpdateWorkflowAssociation(SPWorkflowAssociation workflowAssociation)
		{
			if (workflowAssociation == null)
			{
				throw new ArgumentNullException();
			}
			this.WorkflowAssociations.Update(workflowAssociation);
		}

		// Token: 0x0600C147 RID: 49479 RVA: 0x004E0D95 File Offset: 0x004DEF95
		public void UpdateWorkflowAssociationsOnChildren()
		{
			this.UpdateWorkflowAssociationsOnChildren(true);
		}

		// Token: 0x0600C148 RID: 49480 RVA: 0x004E0D9E File Offset: 0x004DEF9E
		public void UpdateWorkflowAssociationsOnChildren(bool bGenerateFullChangeList)
		{
			this.UpdateWorkflowAssociationsOnChildren(bGenerateFullChangeList, true, true, true);
		}

		// Token: 0x0600C149 RID: 49481 RVA: 0x004E0DAA File Offset: 0x004DEFAA
		public void UpdateWorkflowAssociationsOnChildren(bool bGenerateFullChangeList, bool bPushdownDerivedCT, bool bPushdownListCTs)
		{
			this.UpdateWorkflowAssociationsOnChildren(bGenerateFullChangeList, bPushdownDerivedCT, bPushdownListCTs, false);
		}

		// Token: 0x0600C14A RID: 49482 RVA: 0x004E0DB8 File Offset: 0x004DEFB8
		public void UpdateWorkflowAssociationsOnChildren(bool bGenerateFullChangeList, bool bPushdownDerivedCT, bool bPushdownListCTs, bool bThrowOnSealedOrReadOnly)
		{
			if (bGenerateFullChangeList)
			{
				SPContentTypeWorkflowAssociationCollection spcontentTypeWorkflowAssociationCollection = (SPContentTypeWorkflowAssociationCollection)this.WorkflowAssociations;
				spcontentTypeWorkflowAssociationCollection.GenerateFullChangeList();
			}
			if (this.m_cm != null)
			{
				SPContentType.CodeToPushDownChangesToDerivedCT codeToPushDownChangesToDerivedCT = null;
				SPContentType.CodeToPushDownChangesToListCTs codeToPushDownChangesToListCTs = null;
				if (bPushdownDerivedCT)
				{
					codeToPushDownChangesToDerivedCT = new SPContentType.CodeToPushDownChangesToDerivedCT(this.PushDownWorkflowChangesToDerivedCT);
				}
				if (bPushdownListCTs)
				{
					codeToPushDownChangesToListCTs = new SPContentType.CodeToPushDownChangesToListCTs(this.PushDownWorkflowChangesToListCTs);
				}
				this.PushDownChanges(codeToPushDownChangesToDerivedCT, codeToPushDownChangesToListCTs, bThrowOnSealedOrReadOnly, null);
				this.m_cm.ResetFiltered(typeof(SPContentTypeWorkflowAssociationCollection), true);
			}
		}

		// Token: 0x0600C14B RID: 49483 RVA: 0x004E0E28 File Offset: 0x004DF028
		private void PushDownWorkflowChangesToDerivedCTCore(SPContentType ct, bool fCloseWebAsNecessary)
		{
			if (ct != null && this.m_cm != null)
			{
				SPChangeMonitor cm = ct.m_cm;
				ct.DetachMonitor();
				ct.m_Pushingdown = true;
				this.m_cm.ApplyChangesCore(ct, false, typeof(SPContentTypeWorkflowAssociationCollection), true);
				ct.m_Pushingdown = false;
				ct.AttachMonitor(cm);
				if (fCloseWebAsNecessary)
				{
					ct.CloseWebAsNecessary();
				}
			}
		}

		// Token: 0x0600C14C RID: 49484 RVA: 0x004E0E83 File Offset: 0x004DF083
		private void PushDownWorkflowChangesToDerivedCT(SPContentType ct)
		{
			this.PushDownWorkflowChangesToDerivedCTCore(ct, true);
		}

		// Token: 0x0600C14D RID: 49485 RVA: 0x004E0E90 File Offset: 0x004DF090
		private void PushDownWorkflowChangesToListCTs(SPContentTypeCollection cts, IEnumerable<SPContentTypeId> cids, bool throwOnSealedOrReadOnly)
		{
			if (cts != null && cids != null)
			{
				foreach (SPContentTypeId spcontentTypeId in cids)
				{
					this.PushDownWorkflowChangesToDerivedCTCore(cts[spcontentTypeId], false);
				}
			}
		}

		// Token: 0x0600C14E RID: 49486 RVA: 0x004E0EE8 File Offset: 0x004DF0E8
		private string DocumentTemplateFromDocLib()
		{
			SPDocumentLibrary spdocumentLibrary = this.List as SPDocumentLibrary;
			if (!this.Id.IsChildOf(SPBuiltInContentTypeId.Document) || spdocumentLibrary == null)
			{
				return string.Empty;
			}
			if (string.IsNullOrEmpty(spdocumentLibrary.DocumentTemplateUrl))
			{
				return string.Empty;
			}
			string serverRelativeUrl = this.List.ParentWeb.ServerRelativeUrl;
			if (serverRelativeUrl.EndsWith("/"))
			{
				return serverRelativeUrl + spdocumentLibrary.DocumentTemplateUrl;
			}
			return serverRelativeUrl + "/" + spdocumentLibrary.DocumentTemplateUrl;
		}

		// Token: 0x170039D8 RID: 14808
		// (get) Token: 0x0600C14F RID: 49487 RVA: 0x004E0F70 File Offset: 0x004DF170
		[ClientCallable]
		public string DocumentTemplateUrl
		{
			get
			{
				string documentTemplate = this.DocumentTemplate;
				if (string.IsNullOrEmpty(documentTemplate))
				{
					return string.Empty;
				}
				if (SPContentType.LinkedDocTempUrl(documentTemplate))
				{
					return documentTemplate;
				}
				return this.ResourceFolderServerRelativeUrl + "/" + documentTemplate;
			}
		}

		// Token: 0x0600C150 RID: 49488 RVA: 0x004E0FAD File Offset: 0x004DF1AD
		internal static bool LinkedDocTempUrl(string str)
		{
			return str != null && (str.StartsWith("http://") || str.StartsWith("https://") || str.StartsWith("/"));
		}

		// Token: 0x170039D9 RID: 14809
		// (get) Token: 0x0600C151 RID: 49489 RVA: 0x004E0FDB File Offset: 0x004DF1DB
		internal string DocumentTemplateString
		{
			get
			{
				return this.m_strTemplate;
			}
		}

		// Token: 0x170039DA RID: 14810
		// (get) Token: 0x0600C152 RID: 49490 RVA: 0x004E0FE3 File Offset: 0x004DF1E3
		// (set) Token: 0x0600C153 RID: 49491 RVA: 0x004E1008 File Offset: 0x004DF208
		[PoundPercentUnsafe(Message = "Use DocumentTemplatePath instead", ID = "43ca63e3-e573-4b98-877a-f70a14602c26", AlternateNotImplemented = true)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(FixedId = "urlconstraint", Type = ClientCallableConstraintType.Custom, Value = "It MUST be either absolute URL, server-relative URL, or relative to the content type resource folder for the content type")]
		[ClientCallable]
		public string DocumentTemplate
		{
			get
			{
				if (this.m_strTemplate.Length == 0 && !this.m_bEmptyDocTmpl)
				{
					return this.DocumentTemplateFromDocLib();
				}
				return this.m_strTemplate;
			}
			[ClientCallableExceptionConstraint(FixedId = "2", ErrorCode = -2130575338, Condition = "List is not found or has been deleted", ErrorType = typeof(SPException), ErrorValue = "Can not find list.")]
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				if (value.Length == 0)
				{
					SPChangeEntry spchangeEntry = null;
					if (!this.m_bLoading)
					{
						spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_strTemplate, value, MethodBase.GetCurrentMethod());
					}
					this.m_strTemplate = string.Empty;
					this.m_bEmptyDocTmpl = true;
					this.OnChanged(spchangeEntry);
					return;
				}
				if (SPUtility.IsAbsoluteUrl(value))
				{
					value = this.Web.GetServerRelativeUrlFromUrl(value);
				}
				string text = value;
				bool flag = this.List == null && SPLocalizationCollection.HasLocalizations(value);
				if (this.Localized && this.List == null && flag && this.Localizations != null)
				{
					this.Localizations.Localize(value, out value);
				}
				if (!this.Localized && flag)
				{
					SPChangeEntry spchangeEntry2 = null;
					if (!this.m_bLoading)
					{
						spchangeEntry2 = new SPChangeEntry(SPChangeAction.Update, this.m_strTemplate, text, MethodBase.GetCurrentMethod());
					}
					this.m_strTemplate = value;
					this.m_bEmptyDocTmpl = false;
					this.OnChanged(spchangeEntry2);
					return;
				}
				SPFile spfile = null;
				if (this.m_bDefault)
				{
					if (this.List != null && this.List is SPDocumentLibrary)
					{
						SPDocumentLibrary spdocumentLibrary = this.List as SPDocumentLibrary;
						string documentTemplateUrl = spdocumentLibrary.DocumentTemplateUrl;
						if (documentTemplateUrl != value)
						{
							this.m_bDefault = false;
						}
						else
						{
							string webRelativeUrlFromUrl = this.Web.GetWebRelativeUrlFromUrl(this.Scope);
							this.m_strTemplate = documentTemplateUrl.Substring(webRelativeUrlFromUrl.Length, documentTemplateUrl.Length - webRelativeUrlFromUrl.Length);
							spfile = spdocumentLibrary.ParentWeb.GetFile(documentTemplateUrl);
						}
					}
					else
					{
						this.m_bDefault = false;
					}
				}
				if (!this.m_bDefault)
				{
					SPChangeEntry spchangeEntry3 = null;
					if (!this.m_bLoading)
					{
						spchangeEntry3 = new SPChangeEntry(SPChangeAction.Update, this.m_strTemplate, text, MethodBase.GetCurrentMethod());
					}
					if (!SPUtility.IsValidLeafName(value))
					{
						this.m_bLinkedDocTmpl = true;
						if (!SPContentType.LinkedDocTempUrl(value))
						{
							spfile = this.Web.GetFile(this.ResourceFolderServerRelativeUrl + "/" + value);
							if (!spfile.Exists)
							{
								throw new SPException(SPResource.GetString("HTNoFileAccess", new object[0]));
							}
						}
					}
					else
					{
						spfile = this.ResourceFolder.Files[this.ResourceFolder.Url + "/" + value];
						this.m_bLinkedDocTmpl = false;
					}
					this.m_strTemplate = value;
					this.m_bEmptyDocTmpl = false;
					this.OnChanged(spchangeEntry3);
				}
				if (spfile != null)
				{
					this.StampContentType(spfile);
				}
			}
		}

		// Token: 0x170039DB RID: 14811
		// (get) Token: 0x0600C154 RID: 49492 RVA: 0x004E125A File Offset: 0x004DF45A
		// (set) Token: 0x0600C155 RID: 49493 RVA: 0x004E1270 File Offset: 0x004DF470
		public string NewDocumentControl
		{
			get
			{
				if (this.m_strNewDocumentControl == null)
				{
					return string.Empty;
				}
				return this.m_strNewDocumentControl;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					value = string.Empty;
				}
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_strNewDocumentControl, value, MethodBase.GetCurrentMethod());
				}
				this.m_strNewDocumentControl = value;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x170039DC RID: 14812
		// (get) Token: 0x0600C156 RID: 49494 RVA: 0x004E12B7 File Offset: 0x004DF4B7
		// (set) Token: 0x0600C157 RID: 49495 RVA: 0x004E12C0 File Offset: 0x004DF4C0
		public bool RequireClientRenderingOnNew
		{
			get
			{
				return this.m_bRequireClientRenderingOnNew;
			}
			set
			{
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_bRequireClientRenderingOnNew, value, MethodBase.GetCurrentMethod());
				}
				this.m_bRequireClientRenderingOnNew = value;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x0600C158 RID: 49496 RVA: 0x004E1304 File Offset: 0x004DF504
		private void StampContentType(SPFile file)
		{
			try
			{
				string text = file.Properties["ContentTypeId"] as string;
				if (this.Id.ToString() != text)
				{
					file.Properties["ContentTypeId"] = this.Id.ToString();
					file.Update();
				}
			}
			catch (FileNotFoundException)
			{
			}
			catch (SPException)
			{
			}
		}

		// Token: 0x170039DD RID: 14813
		// (get) Token: 0x0600C159 RID: 49497 RVA: 0x004E1394 File Offset: 0x004DF594
		internal SPResourcePath FolderPath
		{
			get
			{
				if (this.m_strFolder.DecodedUrl.Length == 0)
				{
					string text = SPUtility.SanitizeFilenameAndTruncate(this.Name, string.Empty, SPFile.MaxLeafName + 1, this.Web.IsPoundPercentLegalInStorePath);
					if (text.Length > SPFile.MaxLeafName)
					{
						throw new SPException(SPResource.GetString("NameTooLong", new object[]
						{
							text,
							SPFile.MaxLeafName
						}));
					}
					if (this.List != null && this.List is SPDocumentLibrary)
					{
						this.m_strFolder = SPResourcePath.FromDecodedUrl("Forms/" + text);
					}
					else if (this.List != null)
					{
						this.m_strFolder = SPResourcePath.FromDecodedUrl(text);
					}
					else
					{
						this.m_strFolder = SPResourcePath.FromDecodedUrl("_cts/" + text);
					}
					if (!this.Sealed)
					{
						this.EnsureNewFolder(this.Web, (this.List != null) ? this.WebRelativeUrlFromList(this.List) : SPResourcePath.EmptyPath, ref this.m_strFolder);
					}
				}
				return this.m_strFolder;
			}
		}

		// Token: 0x170039DE RID: 14814
		// (get) Token: 0x0600C15A RID: 49498 RVA: 0x004E14A4 File Offset: 0x004DF6A4
		internal string TemplatePath
		{
			get
			{
				if (this.m_strTemplate.Length <= 0)
				{
					return "";
				}
				if (this.m_bDefault || this.m_bLinkedDocTmpl || (!this.Localized && SPLocalizationCollection.HasLocalizations(this.m_strTemplate)))
				{
					return this.m_strTemplate;
				}
				return SPResourcePath.ToDecodedUrl(this.m_strFolder) + "/" + this.m_strTemplate;
			}
		}

		// Token: 0x0600C15B RID: 49499 RVA: 0x004E150C File Offset: 0x004DF70C
		private string GetTokenizedTemplatePath()
		{
			string text = this.TemplatePath;
			if (this.List != null)
			{
				return text;
			}
			if (this.Web == null)
			{
				return text;
			}
			if (!string.IsNullOrEmpty(text) && !SPUtility.IsAbsoluteUrl(text))
			{
				string serverRelativeUrl = this.Web.ServerRelativeUrl;
				if (string.Compare(serverRelativeUrl, "/", StringComparison.OrdinalIgnoreCase) == 0)
				{
					return text;
				}
				string text2 = serverRelativeUrl + "/";
				if (SPUtilityInternal.StsCompareStrings(serverRelativeUrl, text))
				{
					return "~site";
				}
				if (SPUtilityInternal.StsCompareStrings(text2, text))
				{
					return SPUtility.WebRelativeUrlPrefix;
				}
				if (SPUtility.StsStartsWith(text, text2))
				{
					text = text.Substring(serverRelativeUrl.Length);
					return "~site" + text;
				}
			}
			return text;
		}

		// Token: 0x170039DF RID: 14815
		// (get) Token: 0x0600C15C RID: 49500 RVA: 0x004E15B4 File Offset: 0x004DF7B4
		private SPResourcePath ResourceFolderServerRelativeUrl
		{
			get
			{
				if (this.m_resourceFolderServerRelativeUrl == null)
				{
					if (this.List != null)
					{
						this.m_resourceFolderServerRelativeUrl = SPUrlUtility.CombineUrl(SPContentType.ScopeFromList(this.List, false), this.FolderPath);
					}
					else
					{
						this.m_resourceFolderServerRelativeUrl = SPUrlUtility.CombineUrl(this.Web.ServerRelativePath, this.FolderPath);
					}
				}
				return this.m_resourceFolderServerRelativeUrl;
			}
		}

		// Token: 0x170039E0 RID: 14816
		// (get) Token: 0x0600C15D RID: 49501 RVA: 0x004E1618 File Offset: 0x004DF818
		public SPFolder ResourceFolder
		{
			get
			{
				if (this.m_folder == null)
				{
					bool allowUnsafeUpdates = this.Web.AllowUnsafeUpdates;
					try
					{
						this.Web.AllowUnsafeUpdates = true;
						this.m_folder = this.FolderEnsure(this.Web, this.ResourceFolderServerRelativeUrl);
					}
					catch
					{
						this.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
						throw;
					}
					this.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
				return this.m_folder;
			}
		}

		// Token: 0x0600C15E RID: 49502 RVA: 0x004E1690 File Offset: 0x004DF890
		internal void SetResourceFolder(SPResourcePath folderPath)
		{
			string text = SPResourcePath.ToDecodedUrl(folderPath);
			string text2 = SPResourcePath.ToDecodedUrl(folderPath);
			if (this.List != null)
			{
				int num;
				if (this.List.BaseType == SPBaseType.DocumentLibrary)
				{
					num = 2;
				}
				else
				{
					num = 1;
				}
				string[] array = folderPath.DecodedUrl.Split(SPContentType.s_rgchSlash);
				if (array.Length > num)
				{
					text = array[array.Length - num];
					for (int i = num - 1; i > 0; i--)
					{
						text = text + "/" + array[array.Length - i];
					}
				}
				text2 = SPResourcePath.ToDecodedUrl(this.WebRelativeUrlFromList(this.List)) + "/" + text;
			}
			SPFolder spfolder = new SPFolder(this.Web, SPResourcePath.FromDecodedUrl(text2), false, Guid.Empty);
			if (!spfolder.Exists)
			{
				this.FolderEnsure(this.Web, spfolder.Path);
			}
			this.m_strFolder = SPResourcePath.FromDecodedUrl(text);
			this.m_folder = null;
		}

		// Token: 0x0600C15F RID: 49503 RVA: 0x004E1774 File Offset: 0x004DF974
		internal void DeleteFolder()
		{
			SPResourcePath spresourcePath;
			if (this.List != null)
			{
				spresourcePath = this.Web.GetWebRelativeUrlFromUrl(SPUrlUtility.CombineUrl(this.ScopePath, this.FolderPath), true, false);
			}
			else
			{
				spresourcePath = this.Web.GetWebRelativeUrlFromUrl(this.FolderPath, true, false);
			}
			if (this.m_folder == null)
			{
				this.m_folder = new SPFolder(this.Web, spresourcePath, false, Guid.Empty);
			}
			if (this.m_folder.Exists)
			{
				if (this.List != null)
				{
					this.List.CheckPermissions(SPBasePermissions.ManageLists);
				}
				else
				{
					this.Web.CheckPermissions(SPBasePermissions.ManageLists);
				}
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
				{
					this.m_folder.Delete();
				}
			}
		}

		// Token: 0x170039E1 RID: 14817
		// (get) Token: 0x0600C160 RID: 49504 RVA: 0x004E184C File Offset: 0x004DFA4C
		[Child(typeof(SPXmlDocumentCollection))]
		public SPXmlDocumentCollection XmlDocuments
		{
			get
			{
				if (this.m_xdcol == null)
				{
					this.m_xdcol = new SPXmlDocumentCollection();
					if (this.m_cm != null)
					{
						this.m_xdcol.AttachMonitor(this.m_cm);
					}
					this.m_xdcol.Parent = this;
				}
				return this.m_xdcol;
			}
		}

		// Token: 0x0600C161 RID: 49505 RVA: 0x004E188C File Offset: 0x004DFA8C
		private SPFolder FolderEnsure(SPWeb web, SPResourcePath folderPath)
		{
			SPResourcePath webRelativeUrlFromUrl = web.GetWebRelativeUrlFromUrl(folderPath, true, false);
			SPFolder spfolder = new SPFolder(web, webRelativeUrlFromUrl, false, Guid.Empty);
			if (spfolder.Exists)
			{
				return spfolder;
			}
			string[] array = webRelativeUrlFromUrl.DecodedUrl.Split(SPContentType.s_rgchSlash);
			string text = string.Empty;
			spfolder = new SPFolder(web, SPResourcePath.FromDecodedUrl(text), false, Guid.Empty);
			int i;
			for (i = 0; i < array.Length; i++)
			{
				if (text.Length > 0)
				{
					text = text + "/" + array[i];
				}
				else
				{
					text += array[i];
				}
				SPFolder spfolder2 = new SPFolder(web, SPResourcePath.FromDecodedUrl(text), false, Guid.Empty);
				if (!spfolder2.Exists)
				{
					break;
				}
				spfolder = spfolder2;
			}
			if (this.List != null)
			{
				this.List.CheckPermissions(SPBasePermissions.ManageLists);
			}
			else
			{
				this.Web.CheckPermissions(SPBasePermissions.ManageLists);
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
			{
				while (i < array.Length)
				{
					SPFolderCollection spfolderCollection = new SPFolderCollection(web, spfolder);
					spfolder = spfolderCollection.Add(SPResourcePath.FromDecodedUrl(array[i]), null);
					i++;
				}
			}
			return spfolder;
		}

		// Token: 0x0600C162 RID: 49506 RVA: 0x004E19C4 File Offset: 0x004DFBC4
		private void EnsureNewFolder(SPWeb web, SPResourcePath parent, ref SPResourcePath dir)
		{
			SPResourcePath spresourcePath = ((parent.DecodedUrl.Length > 0) ? SPUrlUtility.CombineUrl(parent, dir) : dir);
			spresourcePath = web.GetWebRelativeUrlFromUrl(spresourcePath, true, false);
			SPFolder spfolder = new SPFolder(web, spresourcePath, false, Guid.Empty);
			if (spfolder.Exists)
			{
				dir = SPResourcePath.Concat(dir, SPResourcePath.FromDecodedUrl("(" + this.Id.GetHashCode().ToString() + ")"));
				if (dir.DecodedUrl.Length - (dir.DecodedUrl.LastIndexOf("/") + 1) > SPFile.MaxLeafName)
				{
					throw new SPException(SPResource.GetString("NameTooLong", new object[]
					{
						dir.DecodedUrl,
						SPFile.MaxLeafName
					}));
				}
			}
		}

		// Token: 0x170039E2 RID: 14818
		// (get) Token: 0x0600C163 RID: 49507 RVA: 0x004E1AA2 File Offset: 0x004DFCA2
		// (set) Token: 0x0600C164 RID: 49508 RVA: 0x004E1AAA File Offset: 0x004DFCAA
		internal SPWeb Web
		{
			get
			{
				return this.m_web;
			}
			set
			{
				this.m_web = value;
			}
		}

		// Token: 0x170039E3 RID: 14819
		// (get) Token: 0x0600C165 RID: 49509 RVA: 0x004E1AB3 File Offset: 0x004DFCB3
		// (set) Token: 0x0600C166 RID: 49510 RVA: 0x004E1ABB File Offset: 0x004DFCBB
		internal SPList List
		{
			get
			{
				return this.m_list;
			}
			set
			{
				this.m_list = value;
			}
		}

		// Token: 0x170039E4 RID: 14820
		// (get) Token: 0x0600C167 RID: 49511 RVA: 0x004E1AC4 File Offset: 0x004DFCC4
		public SPList ParentList
		{
			get
			{
				return this.List;
			}
		}

		// Token: 0x170039E5 RID: 14821
		// (get) Token: 0x0600C168 RID: 49512 RVA: 0x004E1ACC File Offset: 0x004DFCCC
		public SPWeb ParentWeb
		{
			get
			{
				return this.Web;
			}
		}

		// Token: 0x0600C169 RID: 49513 RVA: 0x004E1AD4 File Offset: 0x004DFCD4
		private static SPContentTypeId NewContentTypeId()
		{
			Guid guid = Guid.NewGuid();
			return SPContentType.ContentTypeIdFromGuid(guid);
		}

		// Token: 0x0600C16A RID: 49514 RVA: 0x004E1AF0 File Offset: 0x004DFCF0
		internal static SPContentTypeId ContentTypeIdFromGuid(Guid guid)
		{
			return SPContentTypeId.Root.CreateChildFromGuid(guid);
		}

		// Token: 0x170039E6 RID: 14822
		// (get) Token: 0x0600C16B RID: 49515 RVA: 0x004E1B0B File Offset: 0x004DFD0B
		// (set) Token: 0x0600C16C RID: 49516 RVA: 0x004E1B13 File Offset: 0x004DFD13
		internal byte NextChildByte
		{
			get
			{
				return this.m_bNextChild;
			}
			set
			{
				this.m_bNextChild = value;
			}
		}

		// Token: 0x170039E7 RID: 14823
		// (get) Token: 0x0600C16D RID: 49517 RVA: 0x004E1B1C File Offset: 0x004DFD1C
		internal bool IsAllowedInContentTypeOrder
		{
			get
			{
				SPContentTypeId parent = this.Id.Parent;
				return !(parent == SPBuiltInContentTypeId.Folder) && !(parent == SPBuiltInContentTypeId.UntypedDocument);
			}
		}

		// Token: 0x0600C16E RID: 49518 RVA: 0x004E1B58 File Offset: 0x004DFD58
		internal static SPContentType BuildDefaultContentType(SPWeb web, SPList list, SPContentTypeCollection contentTypes)
		{
			SPContentType spcontentType = new SPContentType(SPContentType.ContentTypeIdFromGuid(list.ID));
			spcontentType.m_strName = list.TitleResource.GetValueForUICulture(web.UICulture);
			spcontentType.m_strDesc = list.DescriptionResource.GetValueForUICulture(web.UICulture);
			spcontentType.Web = web;
			spcontentType.List = list;
			spcontentType.Collection = contentTypes;
			spcontentType.m_bDefault = true;
			SPFieldLinkCollection fieldLinks = spcontentType.FieldLinks;
			fieldLinks.SetLoading(true);
			foreach (object obj in list.Fields)
			{
				SPField spfield = (SPField)obj;
				fieldLinks.Add(new SPFieldLink(spfield)
				{
					Required = spfield.Required,
					Hidden = spfield.Hidden,
					ReadOnly = spfield.ReadOnlyField
				});
			}
			fieldLinks.SetLoading(false);
			if (list is SPDocumentLibrary)
			{
				SPDocumentLibrary spdocumentLibrary = list as SPDocumentLibrary;
				try
				{
					string documentTemplateUrl = spdocumentLibrary.DocumentTemplateUrl;
					string webRelativeUrlFromUrl = web.GetWebRelativeUrlFromUrl(list.RootFolderUrl);
					if (documentTemplateUrl != null && documentTemplateUrl.StartsWith(webRelativeUrlFromUrl))
					{
						spcontentType.m_strTemplate = documentTemplateUrl.Substring(webRelativeUrlFromUrl.Length + 1, documentTemplateUrl.Length - webRelativeUrlFromUrl.Length - 1);
						SPFile file = web.GetFile(webRelativeUrlFromUrl + "/" + spcontentType.m_strTemplate);
						spcontentType.StampContentType(file);
					}
				}
				catch (NullReferenceException)
				{
				}
			}
			return spcontentType;
		}

		// Token: 0x0600C16F RID: 49519 RVA: 0x004E1CE4 File Offset: 0x004DFEE4
		[LoadXml]
		internal void Load(XmlReader xrdr)
		{
			this.Load(xrdr, false);
		}

		// Token: 0x0600C170 RID: 49520 RVA: 0x004E1CEE File Offset: 0x004DFEEE
		internal void Load(XmlReader xrdr, bool fMerge)
		{
			this.LoadWithFieldLinks(xrdr, null, true, fMerge);
		}

		// Token: 0x0600C171 RID: 49521 RVA: 0x004E1CFA File Offset: 0x004DFEFA
		internal static void SplitSchema(string strXml, out string strXmlCt, out string strXmlFlnks)
		{
			SPContentType.ExtractFieldLinks(strXml, true, 0, out strXmlCt, out strXmlFlnks);
		}

		// Token: 0x0600C172 RID: 49522 RVA: 0x004E1D08 File Offset: 0x004DFF08
		internal static void ExtractFieldLinks(string strXml, bool bNeedXmlCt, int iStart, out string strXmlCt, out string strFlnks)
		{
			int num = strXml.IndexOf("<FieldRefs>", iStart);
			if (num < 0)
			{
				strFlnks = null;
				strXmlCt = null;
				return;
			}
			int num2 = strXml.IndexOf("</FieldRefs>", num) + 12;
			int num3 = (bNeedXmlCt ? strXml.Length : (num2 - num + 1024));
			StringBuilder stringBuilder = new StringBuilder(num3);
			if (bNeedXmlCt)
			{
				stringBuilder.Append(strXml, iStart, num);
				stringBuilder.Append("<FieldRefs/>");
				if (num2 < strXml.Length)
				{
					stringBuilder.Append(strXml, num2, strXml.Length - num2);
				}
				strXmlCt = stringBuilder.ToString();
				stringBuilder.Remove(0, strXmlCt.Length);
			}
			else
			{
				strXmlCt = null;
			}
			stringBuilder.Append(strXml, num, num2 - num);
			strFlnks = stringBuilder.ToString();
		}

		// Token: 0x0600C173 RID: 49523 RVA: 0x004E1DC0 File Offset: 0x004DFFC0
		internal void LoadWithFieldLinks(XmlReader xrdr, string strFlnks, bool bSyncUpVersion)
		{
			this.LoadWithFieldLinks(xrdr, strFlnks, bSyncUpVersion, false);
		}

		// Token: 0x0600C174 RID: 49524 RVA: 0x004E1DCC File Offset: 0x004DFFCC
		internal void LoadWithFieldLinks(XmlReader xrdr, string strFlnks, bool bSyncUpVersion, bool fMerge)
		{
			this.m_bLoading = !fMerge;
			xrdr.MoveToContent();
			if (this.m_id.Length == 0)
			{
				this.m_id = new SPContentTypeId(xrdr["ID"]);
			}
			if (xrdr.MoveToAttribute("Name"))
			{
				this.m_strName = xrdr.Value;
			}
			if (xrdr.MoveToAttribute("FeatureId"))
			{
				this.m_featureId = new Guid(xrdr.Value);
			}
			if (xrdr.MoveToAttribute("Group"))
			{
				this.Group = xrdr.Value;
			}
			if (xrdr.MoveToAttribute("Description"))
			{
				if (fMerge)
				{
					this.Description = xrdr.Value;
				}
				else
				{
					this.m_strDesc = xrdr.Value;
				}
			}
			if (xrdr.MoveToAttribute("JSLink"))
			{
				this.m_strJSLink = xrdr.Value;
			}
			if (xrdr.MoveToAttribute("Hidden"))
			{
				this.Hidden = xrdr.Value == "TRUE";
			}
			if (xrdr.MoveToAttribute("NewDocumentControl"))
			{
				this.NewDocumentControl = xrdr.Value;
			}
			if (xrdr.MoveToAttribute("RequireClientRenderingOnNew"))
			{
				this.m_bRequireClientRenderingOnNew = xrdr.Value == "TRUE";
			}
			else
			{
				this.m_bRequireClientRenderingOnNew = true;
			}
			bool flag = xrdr.MoveToAttribute("Sealed");
			if (fMerge && flag)
			{
				this.SetSealed(xrdr.Value == "TRUE");
			}
			else
			{
				this.m_bSealed = flag && xrdr.Value == "TRUE";
				this.m_bSealedOld = this.m_bSealed;
			}
			bool flag2 = xrdr.MoveToAttribute("ReadOnly");
			if (fMerge && flag2)
			{
				this.SetReadOnly(xrdr.Value == "TRUE");
			}
			else
			{
				this.m_bReadOnly = flag2 && xrdr.Value == "TRUE";
				this.m_bReadOnlyOld = this.m_bReadOnly;
			}
			this.m_bKeepResourceIfNewer = xrdr.MoveToAttribute("PushDownChangedResourceFilesOnly") && xrdr.Value == "TRUE";
			bool flag3 = xrdr.MoveToAttribute("Edited") && xrdr.Value == "TRUE";
			this.HasLocs = xrdr.MoveToAttribute("Locs") && xrdr.Value == "1";
			if (bSyncUpVersion && xrdr.MoveToAttribute("Version"))
			{
				this.m_iVer = (int)SPCodeReader.ValueFromString(typeof(int), xrdr.Value);
			}
			if (xrdr.MoveToAttribute("ProgId"))
			{
				this.m_strProgId = xrdr.Value;
			}
			xrdr.Read();
			while (xrdr.LocalName != "ContentType")
			{
				string localName;
				if ((localName = xrdr.LocalName) != null)
				{
					if (!(localName == "FieldRefs"))
					{
						if (!(localName == "Folder"))
						{
							if (!(localName == "DocumentTemplate"))
							{
								if (localName == "XmlDocuments")
								{
									this.XmlDocuments.Load(xrdr);
								}
							}
							else if (xrdr.MoveToAttribute("TargetName"))
							{
								string value = xrdr.Value;
								if (this.m_strFolder.DecodedUrl.Length > 0 && value.StartsWith(this.m_strFolder.DecodedUrl))
								{
									int num = value.LastIndexOf('/') + 1;
									this.m_strTemplate = value.Substring(num, value.Length - num);
								}
								else
								{
									this.m_bDefault = true;
									this.m_bLinkedDocTmpl = true;
									this.m_strTemplate = value;
									this.m_bEmptyDocTmpl = this.m_strTemplate.Length == 0;
								}
							}
						}
						else if (xrdr.MoveToAttribute("TargetName"))
						{
							this.m_strFolder = SPResourcePath.FromDecodedUrl(xrdr.Value);
						}
					}
					else
					{
						if (flag3 && this.List != null)
						{
							SPFieldLink spfieldLink = null;
							this.m_fldlnks.SetLoading(true);
							foreach (object obj in this.List.Fields)
							{
								SPField spfield = (SPField)obj;
								if (!this.m_fldlnks.Exists(spfield.InternalName, out spfieldLink))
								{
									SPFieldLink spfieldLink2 = new SPFieldLink(spfield);
									spfieldLink2.SetLoading(true);
									spfieldLink2.Required = spfield.Required;
									spfieldLink2.Hidden = spfield.Hidden;
									this.m_fldlnks.Add(spfieldLink2);
									spfieldLink2.SetLoading(false);
								}
							}
							xrdr.Skip();
							this.m_fldlnks.SetLoading(false);
							continue;
						}
						if (!xrdr.IsEmptyElement)
						{
							if (fMerge)
							{
								this.m_fldlnks.Update(xrdr);
								continue;
							}
							if (strFlnks != null && strFlnks.Contains("<FieldRef"))
							{
								this.m_fldlnks.SetXml(strFlnks);
								xrdr.Skip();
								continue;
							}
							this.m_fldlnks.SetXml(xrdr.ReadOuterXml());
							continue;
						}
						else
						{
							if (strFlnks != null && strFlnks.Contains("<FieldRef"))
							{
								this.m_fldlnks.SetXml(strFlnks);
							}
							this.m_fldlnks.Parent = this;
						}
					}
				}
				if (!xrdr.Read())
				{
					break;
				}
			}
			this.m_bLoading = false;
		}

		// Token: 0x0600C175 RID: 49525 RVA: 0x004E2314 File Offset: 0x004E0514
		[SaveXml]
		internal void Save(XmlTextWriter xwtr)
		{
			this.Serialize(xwtr, false, true, false, false, true, false);
		}

		// Token: 0x170039E8 RID: 14824
		// (get) Token: 0x0600C176 RID: 49526 RVA: 0x004E2324 File Offset: 0x004E0524
		[ClientCallable]
		public string SchemaXml
		{
			get
			{
				string text;
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
					{
						this.GetSchemaXml(spxmlTextWriter);
						spxmlTextWriter.Flush();
					}
					text = spchunkedStringBuffer.ToString();
				}
				return text;
			}
		}

		// Token: 0x170039E9 RID: 14825
		// (get) Token: 0x0600C177 RID: 49527 RVA: 0x004E2388 File Offset: 0x004E0588
		internal XmlNode NodeLocalized
		{
			get
			{
				string text = null;
				XmlNode xmlNode = null;
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
					{
						this.Serialize(spxmlTextWriter, false, false, false, false, true, false);
						spxmlTextWriter.Flush();
					}
					text = spchunkedStringBuffer.ToString();
				}
				if (!string.IsNullOrEmpty(text))
				{
					XmlDocument xmlDocument = new XmlDocument();
					try
					{
						using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
						{
							xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
							xmlDocument.Load(xmlTextReader);
						}
					}
					catch (Exception)
					{
						using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(SPStringUtility.RemoveControlChars(text))))
						{
							xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
							xmlDocument.Load(xmlTextReader2);
						}
					}
					xmlNode = xmlDocument.DocumentElement;
				}
				return xmlNode;
			}
		}

		// Token: 0x0600C178 RID: 49528 RVA: 0x004E2494 File Offset: 0x004E0694
		internal void GetSchemaXml(XmlTextWriter xwtr)
		{
			this.Serialize(xwtr, true, false, false, false, true, false);
		}

		// Token: 0x0600C179 RID: 49529 RVA: 0x004E24A4 File Offset: 0x004E06A4
		internal void Serialize(XmlTextWriter xwtr, bool needsFields, bool isForDb, bool useParentContentTypeIdForList, bool includeOverwriteAttribute, bool includeVersionAttribute, bool tokenizeTemplatePath)
		{
			using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
			{
				this.GetLocalizedFieldsXml(spchunkedStringBuffer);
				if (this.List != null && needsFields)
				{
					spchunkedStringBuffer.WriteRaw(xwtr);
				}
				else
				{
					xwtr.WriteStartElement("ContentType");
					if (this.List != null && useParentContentTypeIdForList)
					{
						SPContentType spcontentType = this.Web.AvailableContentTypes[this.Id];
						if (spcontentType == null)
						{
							spcontentType = this.Web.AvailableContentTypes[this.Parent.Id];
							if (spcontentType != null)
							{
								xwtr.WriteAttributeString("ID", spcontentType.Id.ToString());
							}
							else
							{
								SPUtility.ThrowSPExceptionWithTraceTag(1635150393U, ULSCat.msoulscat_WSS_General, "FailedToExportListSchemaXmlSiteContentTypeNotFound", new object[]
								{
									this.List.Title,
									this.Parent.Id.ToString()
								});
							}
						}
						else
						{
							SPUtility.ThrowSPExceptionWithTraceTag(1635150640U, ULSCat.msoulscat_WSS_General, "FailedToExportListSchemaXmlDuplicateSiteContentType", new object[]
							{
								this.List.Title,
								spcontentType.Name,
								spcontentType.Id.ToString()
							});
						}
					}
					else
					{
						xwtr.WriteAttributeString("ID", this.m_id.ToString());
					}
					this.SerializeAllAttributes(xwtr, isForDb, includeOverwriteAttribute, includeVersionAttribute);
					if (this.m_strFolder.DecodedUrl.Length > 0)
					{
						xwtr.WriteStartElement("Folder");
						xwtr.WriteAttributeString("TargetName", this.m_strFolder.DecodedUrl);
						xwtr.WriteEndElement();
					}
					if (needsFields)
					{
						spchunkedStringBuffer.WriteRaw(xwtr);
					}
					else
					{
						this.m_fldlnks.Save(xwtr, isForDb);
					}
					if (this.TemplatePath.Length > 0 || this.m_bEmptyDocTmpl)
					{
						xwtr.WriteStartElement("DocumentTemplate");
						if (this.m_bEmptyDocTmpl)
						{
							xwtr.WriteAttributeString("TargetName", "");
						}
						else if (tokenizeTemplatePath)
						{
							xwtr.WriteAttributeString("TargetName", this.GetTokenizedTemplatePath());
						}
						else
						{
							xwtr.WriteAttributeString("TargetName", this.TemplatePath);
						}
						xwtr.WriteEndElement();
					}
					this.SaveFormTemplates();
					this.SaveFormUrls();
					if (this.XmlDocuments.Count > 0)
					{
						this.XmlDocuments.Save(xwtr, isForDb);
					}
					xwtr.WriteEndElement();
				}
			}
		}

		// Token: 0x0600C17A RID: 49530 RVA: 0x004E2728 File Offset: 0x004E0928
		private void SerializeAllAttributes(XmlTextWriter xwtr, bool isForDb, bool includeOverwriteAttribute, bool includeVersionAttribute)
		{
			if (isForDb)
			{
				if (this.m_strName.Length > 0)
				{
					xwtr.WriteAttributeString("Name", this.m_strName);
				}
			}
			else if (this.NameLocalized.Length > 0)
			{
				xwtr.WriteAttributeString("Name", this.NameLocalized);
			}
			if (isForDb)
			{
				if (this.m_strGroup.Length > 0)
				{
					xwtr.WriteAttributeString("Group", this.m_strGroup);
				}
			}
			else if (this.Group.Length > 0)
			{
				xwtr.WriteAttributeString("Group", this.Group);
			}
			if (this.m_strJSLink.Length > 0)
			{
				xwtr.WriteAttributeString("JSLink", this.m_strJSLink);
			}
			if (isForDb)
			{
				if (this.m_strDesc.Length > 0)
				{
					xwtr.WriteAttributeString("Description", this.m_strDesc);
				}
			}
			else if (this.DescriptionLocalized.Length > 0)
			{
				xwtr.WriteAttributeString("Description", this.DescriptionLocalized);
			}
			if (this.m_bHidden)
			{
				xwtr.WriteAttributeString("Hidden", "TRUE");
			}
			if (this.m_strNewDocumentControl.Length > 0)
			{
				xwtr.WriteAttributeString("NewDocumentControl", this.m_strNewDocumentControl);
			}
			if (!this.m_bRequireClientRenderingOnNew)
			{
				xwtr.WriteAttributeString("RequireClientRenderingOnNew", "FALSE");
			}
			if (this.Sealed)
			{
				xwtr.WriteAttributeString("Sealed", "TRUE");
			}
			if (this.ReadOnly)
			{
				xwtr.WriteAttributeString("ReadOnly", "TRUE");
			}
			if (includeVersionAttribute)
			{
				xwtr.WriteAttributeString("Version", this.m_iVer.ToString(SPCodeReader.FormatProvider));
			}
			if (includeOverwriteAttribute)
			{
				xwtr.WriteAttributeString("Overwrite", "TRUE");
			}
			if (this.HasLocs)
			{
				xwtr.WriteAttributeString("Locs", "1");
			}
			if (this.FeatureId != Guid.Empty)
			{
				xwtr.WriteAttributeString("FeatureId", this.FeatureId.ToString("B"));
			}
			if (this.m_strProgId.Length > 0)
			{
				xwtr.WriteAttributeString("ProgId", this.m_strProgId);
			}
			if (this.m_bKeepResourceIfNewer)
			{
				xwtr.WriteAttributeString("PushDownChangedResourceFilesOnly", "TRUE");
			}
		}

		// Token: 0x0600C17B RID: 49531 RVA: 0x004E294D File Offset: 0x004E0B4D
		[ClientCallableMethod(Name = "RestUpdate", ResourceUsageHints = ResourceUsageHints.LongOperation, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
		public void Update()
		{
			this.Update(false);
		}

		// Token: 0x0600C17C RID: 49532 RVA: 0x004E2956 File Offset: 0x004E0B56
		[ClientCallableMethod(ResourceUsageHints = ResourceUsageHints.LongOperation)]
		public void Update(bool updateChildren)
		{
			this.Update(updateChildren, true);
		}

		// Token: 0x0600C17D RID: 49533 RVA: 0x004E2960 File Offset: 0x004E0B60
		public void Update(bool updateChildren, bool throwOnSealedOrReadOnly)
		{
			this.Update(updateChildren, false, throwOnSealedOrReadOnly);
		}

		// Token: 0x0600C17E RID: 49534 RVA: 0x004E296B File Offset: 0x004E0B6B
		public void UpdateIncludingSealedAndReadOnly(bool updateChildren)
		{
			this.Update(updateChildren, true, false);
		}

		// Token: 0x0600C17F RID: 49535 RVA: 0x004E2976 File Offset: 0x004E0B76
		internal void Update(bool updateChildren, bool ignoreSealedOrReadOnly, bool throwOnSealedOrReadOnly)
		{
			this.Update(updateChildren, ignoreSealedOrReadOnly, throwOnSealedOrReadOnly, null);
		}

		// Token: 0x0600C180 RID: 49536 RVA: 0x004E2984 File Offset: 0x004E0B84
		internal void Update(bool updateChildren, bool ignoreSealedOrReadOnly, bool throwOnSealedOrReadOnly, IList<Exception> exceptions)
		{
			if (!ignoreSealedOrReadOnly)
			{
				if (this.Sealed && this.m_bSealedOld)
				{
					if (throwOnSealedOrReadOnly)
					{
						throw new SPContentTypeSealedException(SPResource.GetString("ContentTypeSealed", new object[] { this.Name, this.Scope }));
					}
					return;
				}
				else if (this.ReadOnly && this.m_bReadOnlyOld)
				{
					if (throwOnSealedOrReadOnly)
					{
						throw new SPContentTypeReadOnlyException(SPResource.GetString("ContentTypeReadOnly", new object[] { this.Name, this.Scope }));
					}
					return;
				}
			}
			SPContentTypeCollection.CheckListForContentTypeSupport(this.List, false);
			if (!this.m_Pushingdown && this.Collection != null && this.Collection.ReadOnly)
			{
				throw new SPException(SPResource.GetString("CannotModifyCollection", new object[0]));
			}
			if (this.Collection != null && this.Collection[this.Id] == null)
			{
				throw new SPException(SPResource.GetString("CannotUpdateContentType", new object[0]));
			}
			if (this.List != null && updateChildren)
			{
				throw new SPException(SPResource.GetString("ContentTypeNoChildren", new object[0]));
			}
			if (this.List != null && this.Collection != null)
			{
				this.m_iVer++;
				this.Collection.UpdateContentType(this, false);
			}
			if (this.List == null && this.Web != null)
			{
				this.UpdateOnWeb(updateChildren, ignoreSealedOrReadOnly, throwOnSealedOrReadOnly, false, exceptions);
				this.Web.Invalidate(SPContentTypeClass.Type);
			}
			this.m_flds = null;
			this.m_bRenamed = false;
			this.Collection.WriteProfileChangeAuditEvent(this.SchemaXml);
			if (this.m_nameResource != null)
			{
				this.m_nameResource.UpdateInternal();
			}
			if (this.m_descriptionResource != null)
			{
				this.m_descriptionResource.UpdateInternal();
			}
		}

		// Token: 0x170039EA RID: 14826
		// (get) Token: 0x0600C181 RID: 49537 RVA: 0x004E2B39 File Offset: 0x004E0D39
		// (set) Token: 0x0600C182 RID: 49538 RVA: 0x004E2B5D File Offset: 0x004E0D5D
		internal bool HasLocs
		{
			get
			{
				return this.m_bHasLocs || (this.m_locs != null && this.m_locs.Count > 0);
			}
			set
			{
				this.m_bHasLocs = value;
			}
		}

		// Token: 0x170039EB RID: 14827
		// (get) Token: 0x0600C183 RID: 49539 RVA: 0x004E2B68 File Offset: 0x004E0D68
		internal SPContentType NotLocalizedContentType
		{
			get
			{
				SPContentType spcontentType;
				if (this.m_strXmlNonLocalized.Length > 0)
				{
					spcontentType = new SPContentType(this.Id);
					spcontentType.m_bNotLocalized = true;
					spcontentType.m_folder = this.ResourceFolder;
					spcontentType.m_strFolder = this.m_strFolder;
					spcontentType.m_bDefault = this.m_bDefault;
					spcontentType.HasLocs = this.HasLocs;
					spcontentType.NextChildByte = this.NextChildByte;
					spcontentType.Web = this.Web;
					spcontentType.List = this.List;
					spcontentType.Upgrading = this.Upgrading;
					spcontentType.Load(new XmlTextReader(new StringReader(this.m_strXmlNonLocalized))
					{
						DtdProcessing = DtdProcessing.Prohibit
					});
					spcontentType.m_strTemplate = this.m_strTemplate;
					spcontentType.m_iVer++;
					if (this.m_cm != null)
					{
						bool flag = !this.m_Pushingdown;
						spcontentType.m_Pushingdown = true;
						spcontentType.m_locs = this.m_locs;
						this.m_cm.ApplyChangesCore(spcontentType, flag, null, false);
					}
				}
				else
				{
					spcontentType = this;
				}
				return spcontentType;
			}
		}

		// Token: 0x0600C184 RID: 49540 RVA: 0x004E2C6D File Offset: 0x004E0E6D
		internal void SaveNotLocalized(XmlTextWriter xwtr)
		{
			if (this.m_strXmlNonLocalized.Length > 0)
			{
				this.NotLocalizedContentType.Save(xwtr);
				return;
			}
			this.m_iVer++;
			this.Save(xwtr);
			this.m_iVer--;
		}

		// Token: 0x170039EC RID: 14828
		// (get) Token: 0x0600C185 RID: 49541 RVA: 0x004E2CAD File Offset: 0x004E0EAD
		internal bool Localized
		{
			get
			{
				return !this.m_bNotLocalized;
			}
		}

		// Token: 0x0600C186 RID: 49542 RVA: 0x004E2CB8 File Offset: 0x004E0EB8
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
		public void Delete()
		{
			this.Collection.Delete(this.Id);
		}

		// Token: 0x0600C187 RID: 49543 RVA: 0x004E2CCB File Offset: 0x004E0ECB
		internal void UpdateOnWeb(bool bPushdown, bool ignoreSealedOrReadOnly, bool bThrowOnSealedOrReadOnly)
		{
			this.UpdateOnWeb(bPushdown, ignoreSealedOrReadOnly, bThrowOnSealedOrReadOnly, false, null);
		}

		// Token: 0x0600C188 RID: 49544 RVA: 0x004E2CD8 File Offset: 0x004E0ED8
		internal void UpdateOnWeb(bool bPushdown, bool ignoreSealedOrReadOnly, bool bThrowOnSealedOrReadOnly, bool bSetNextChildByteToZero)
		{
			this.UpdateOnWeb(bPushdown, ignoreSealedOrReadOnly, bThrowOnSealedOrReadOnly, bSetNextChildByteToZero, null);
		}

		// Token: 0x0600C189 RID: 49545 RVA: 0x004E2FAC File Offset: 0x004E11AC
		internal void UpdateOnWeb(bool bPushdown, bool ignoreSealedOrReadOnly, bool bThrowOnSealedOrReadOnly, bool bSetNextChildByteToZero, IList<Exception> exceptions)
		{
			this.Web.CheckAccessContentTypesPermission(true);
			SPSite site = this.Web.Site;
			SqlSession sqlSession = site.SqlSession;
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.SetStoredProcedure("proc_UpdateContentTypeInScope");
				spsqlCommand.Parameters.AddWithValue("@SiteId", site.ID);
				spsqlCommand.Parameters.AddWithValue("@Class", 1);
				spsqlCommand.Parameters.AddWithValue("@Scope", this.Web.StoreRelativeUrl);
				spsqlCommand.Parameters.AddWithValue("@ContentTypeId", this.Id.ToByteArray());
				spsqlCommand.Parameters.AddWithValue("@Version", this.Version);
				if (Guid.Empty != this.m_featureId)
				{
					spsqlCommand.Parameters.AddWithValue("@FeatureId", this.m_featureId);
				}
				if (Guid.Empty != this.m_solutionId)
				{
					spsqlCommand.Parameters.AddWithValue("@SolutionId", this.m_solutionId);
				}
				if (bSetNextChildByteToZero && this.Web.Site.ContentDatabase.SchemaVersion >= new Version(4, 1, 7, 0))
				{
					spsqlCommand.Parameters.AddWithValue("@SetNextChildByteToZero", 1);
				}
				StringBuilder stringBuilder = new StringBuilder();
				XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
				this.SaveNotLocalized(xmlTextWriter);
				xmlTextWriter.Flush();
				xmlTextWriter.Close();
				string text = stringBuilder.ToString();
				SqlParameter sqlParameter = new SqlParameter();
				sqlParameter.ParameterName = "@Definition";
				sqlParameter.SqlDbType = SqlDbType.NVarChar;
				sqlParameter.Value = text;
				sqlParameter.Size = -1;
				spsqlCommand.Parameters.Add(sqlParameter);
				sqlSession.ExecuteNonQuery(spsqlCommand);
				int num = (int)spsqlCommand.Parameters[0].Value;
				if (num == 1150)
				{
					throw new SPException(SPResource.GetString("UpdatedConcurrencyException", new object[0]))
					{
						ErrorCode = -2130575339
					};
				}
				this.SchemaXmlWithResourceTokens = text;
			}
			this.m_iVer++;
			using (SPSqlCommand spsqlCommand2 = new SPSqlCommand())
			{
				spsqlCommand2.SetQuery(this.m_fldlnks.SqlMapFieldsToContentType(this));
				spsqlCommand2.CommandTimeout = 0;
				sqlSession.ExecuteNonQuery(spsqlCommand2);
			}
			if (bPushdown && this.m_cm != null)
			{
				this.PushDownChanges(delegate(SPContentType ct)
				{
					SPChangeMonitor cm = ct.m_cm;
					ct.DetachMonitor();
					ct.m_Pushingdown = true;
					this.CopyResourcesToCore(ct, ignoreSealedOrReadOnly, bThrowOnSealedOrReadOnly, this.m_bKeepResourceIfNewer);
					ct.HasLocs = this.HasLocs;
					ct.Upgrading = this.Upgrading;
					this.m_cm.ApplyChanges(ct);
					ct.AttachMonitor(this.m_cm);
					ct.Update(false, ignoreSealedOrReadOnly, true);
					ct.m_Pushingdown = false;
					ct.AttachMonitor(cm);
					ct.CloseWebAsNecessary();
				}, delegate(SPContentTypeCollection ctsT, IEnumerable<SPContentTypeId> cids, bool throwOnSealedOrReadOnly)
				{
					bool flag = false;
					StringBuilder stringBuilder2 = new StringBuilder();
					foreach (SPContentTypeId spcontentTypeId in cids)
					{
						SPContentType spcontentType = ctsT[spcontentTypeId];
						if (spcontentType != null)
						{
							if (!ignoreSealedOrReadOnly && ((spcontentType.ReadOnly && (this.ReadOnly == this.m_bReadOnlyOld || this.ReadOnly)) || (spcontentType.Sealed && (this.m_bSealed == this.m_bSealedOld || this.m_bSealed))))
							{
								if (throwOnSealedOrReadOnly)
								{
									if (spcontentType.ReadOnly)
									{
										stringBuilder2.Append(SPResource.GetString("ContentTypeReadOnly", new object[] { spcontentType.Name, spcontentType.Scope }));
									}
									else
									{
										stringBuilder2.Append(SPResource.GetString("ContentTypeSealed", new object[] { spcontentType.Name, spcontentType.Scope }));
									}
									stringBuilder2.Append("\n");
								}
							}
							else
							{
								SPChangeMonitor cm2 = spcontentType.m_cm;
								spcontentType.DetachMonitor();
								spcontentType.m_Pushingdown = true;
								spcontentType.Upgrading = this.Upgrading;
								this.CopyResourcesToCore(spcontentType, ignoreSealedOrReadOnly, throwOnSealedOrReadOnly, this.m_bKeepResourceIfNewer);
								spcontentType.HasLocs = this.HasLocs;
								this.m_cm.ApplyChanges(spcontentType);
								if (this.Version > spcontentType.Version)
								{
									spcontentType.SetVersion(this.Version);
								}
								spcontentType.m_Pushingdown = false;
								spcontentType.AttachMonitor(cm2);
								flag = true;
							}
						}
					}
					if (flag)
					{
						ctsT.Update();
					}
					if (stringBuilder2.Length > 0)
					{
						throw new SPException(stringBuilder2.ToString());
					}
				}, bThrowOnSealedOrReadOnly, exceptions);
			}
			if (this.m_cm != null && !this.m_Pushingdown)
			{
				this.m_cm.Reset();
			}
		}

		// Token: 0x0600C18A RID: 49546 RVA: 0x004E32F4 File Offset: 0x004E14F4
		internal void PushDownChanges(SPContentType.CodeToPushDownChangesToDerivedCT derivedCTPushdownCode, SPContentType.CodeToPushDownChangesToListCTs listDerivedCTsPushdownCode, bool throwOnSealedOrReadOnly, IList<Exception> exceptions)
		{
			if ((derivedCTPushdownCode != null || listDerivedCTsPushdownCode != null) && this.List == null)
			{
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					using (SqlDataReader sqlDataForPushdown = this.GetSqlDataForPushdown(spsqlCommand))
					{
						if (sqlDataForPushdown != null)
						{
							StringBuilder stringBuilder = new StringBuilder();
							using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
							{
								SPContentTypeCollection spcontentTypeCollection = null;
								HybridDictionary hybridDictionary = null;
								HybridDictionary hybridDictionary2 = null;
								Dictionary<SPContentTypeId, bool> dictionary = null;
								if (derivedCTPushdownCode != null)
								{
									spcontentTypeCollection = new SPContentTypeCollection();
									spcontentTypeCollection.FetchDerivedContentTypes(this.Web, sqlDataForPushdown);
								}
								if (listDerivedCTsPushdownCode != null && sqlDataForPushdown.NextResult())
								{
									hybridDictionary = new HybridDictionary();
									SPContentTypeId root = SPContentTypeId.Root;
									Guid guid = Guid.Empty;
									Guid guid2 = Guid.Empty;
									while (sqlDataForPushdown.Read())
									{
										root = new SPContentTypeId(sqlDataForPushdown[0] as byte[]);
										Guid guid3 = (Guid)sqlDataForPushdown[1];
										Guid guid4 = (Guid)sqlDataForPushdown[2];
										if (guid != guid3)
										{
											hybridDictionary2 = new HybridDictionary();
											hybridDictionary[guid3] = hybridDictionary2;
											guid = guid3;
										}
										if (guid2 != guid4)
										{
											dictionary = new Dictionary<SPContentTypeId, bool>();
											hybridDictionary2[guid4] = dictionary;
											guid2 = guid4;
										}
										dictionary[root] = true;
									}
								}
								sqlDataForPushdown.Close();
								if (derivedCTPushdownCode != null && spcontentTypeCollection != null)
								{
									foreach (object obj in spcontentTypeCollection)
									{
										SPContentType spcontentType = (SPContentType)obj;
										try
										{
											if (spcontentType.Web.Exists)
											{
												derivedCTPushdownCode(spcontentType);
											}
										}
										catch (Exception ex)
										{
											int num;
											if (SPUtility.IsSaveConflictException(ex, out num) && ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable))
											{
												ULS.SendTraceTag(1698183017U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPContentType.PushDown/derived: SAVE CONFLICT, HR {0:X} - site {1}, web {2}, CTID {3}, stack: {4}", new object[]
												{
													num,
													this.Web.Site.Url,
													this.Web.Url,
													spcontentType.Id.ToString(),
													string.Empty
												});
											}
											SPContentType.HandlePushDownException(ex, stringBuilder, false, throwOnSealedOrReadOnly);
										}
									}
								}
								if (listDerivedCTsPushdownCode != null && hybridDictionary != null)
								{
									string serverRelativeUrl = this.Web.ServerRelativeUrl;
									foreach (object obj2 in hybridDictionary.Keys)
									{
										Guid guid5 = (Guid)obj2;
										using (SPWeb spweb = this.Web.Site.OpenWeb(guid5))
										{
											if (spweb.Exists)
											{
												string serverRelativeUrl2 = spweb.ServerRelativeUrl;
												if (serverRelativeUrl2.IndexOf(serverRelativeUrl, StringComparison.InvariantCultureIgnoreCase) == 0 && (serverRelativeUrl.Length == 1 || serverRelativeUrl.Length >= serverRelativeUrl2.Length || serverRelativeUrl2[serverRelativeUrl.Length] == '/'))
												{
													hybridDictionary2 = hybridDictionary[guid5] as HybridDictionary;
													foreach (object obj3 in hybridDictionary2.Keys)
													{
														Guid guid6 = (Guid)obj3;
														try
														{
															SPList listById = spweb.Lists.GetListById(guid6, false);
															if (listById != null && listById.AllowContentTypes)
															{
																dictionary = hybridDictionary2[guid6] as Dictionary<SPContentTypeId, bool>;
																try
																{
																	listDerivedCTsPushdownCode(listById.GetContentTypes(exceptions), dictionary.Keys, throwOnSealedOrReadOnly);
																}
																catch (Exception ex2)
																{
																	int num2;
																	if (!SPUtility.IsSaveConflictException(ex2, out num2))
																	{
																		throw;
																	}
																	if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium))
																	{
																		ULS.SendTraceTag(1698183018U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPContentType.PushDown: retrying on version conflict, HR {0:X} - site {1}, web {2}, list {3}, stack: {4}", new object[]
																		{
																			num2,
																			this.Web.Site.Url,
																			spweb.Url,
																			listById.Title,
																			string.Empty
																		});
																	}
																	listById.ResetContentTypes();
																	try
																	{
																		listDerivedCTsPushdownCode(listById.ContentTypes, dictionary.Keys, throwOnSealedOrReadOnly);
																	}
																	catch (Exception ex3)
																	{
																		int num3;
																		if (SPUtility.IsSaveConflictException(ex3, out num3) && ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable))
																		{
																			ULS.SendTraceTag(1698183019U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPContentType.PushDown/list: SECOND SAVE CONFLICT, HR {0:X} - site {1}, web {2}, list {3}, stack: {4}", new object[]
																			{
																				num3,
																				this.Web.Site.Url,
																				spweb.Url,
																				listById.Title,
																				string.Empty
																			});
																		}
																		throw;
																	}
																}
															}
														}
														catch (Exception ex4)
														{
															SPContentType.HandlePushDownException(ex4, stringBuilder, true, throwOnSealedOrReadOnly);
														}
													}
												}
											}
										}
									}
								}
							}
							if (stringBuilder.Length > 0)
							{
								throw new SPException(stringBuilder.ToString());
							}
						}
					}
				}
			}
		}

		// Token: 0x0600C18B RID: 49547 RVA: 0x004E3910 File Offset: 0x004E1B10
		private static void HandlePushDownException(Exception e, StringBuilder sbErr, bool ignoreListDeleted, bool throwOnSealedOrReadOnly)
		{
			TargetInvocationException ex = e as TargetInvocationException;
			if (ex != null && ex.InnerException != null)
			{
				e = ex.InnerException;
			}
			if (!throwOnSealedOrReadOnly && (e is SPContentTypeSealedException || e is SPContentTypeReadOnlyException))
			{
				return;
			}
			if (ignoreListDeleted)
			{
				COMException ex2 = e as COMException;
				SPException ex3 = e as SPException;
				if ((ex2 != null && ex2.ErrorCode == -2130575322) || (ex3 != null && ex3.ErrorCode == -2130575322))
				{
					return;
				}
			}
			sbErr.Append(e.Message);
			sbErr.Append("\n");
		}

		// Token: 0x0600C18C RID: 49548 RVA: 0x004E3998 File Offset: 0x004E1B98
		private SqlDataReader GetSqlDataForPushdown(SPSqlCommand cmd)
		{
			SPSite site = this.Web.Site;
			SqlSession sqlSession = site.SqlSession;
			cmd.SetStoredProcedure("proc_ListDerivedContentTypes");
			cmd.Parameters.AddWithValue("@SiteId", site.ID);
			cmd.Parameters.AddWithValue("@ContentTypeId", this.Id.ToByteArray());
			return sqlSession.ExecuteReader(cmd);
		}

		// Token: 0x0600C18D RID: 49549 RVA: 0x004E3A0C File Offset: 0x004E1C0C
		internal void EnsureInheritance()
		{
			SPFolder resourceFolder = this.ResourceFolder;
			if (this.m_ctParent != null)
			{
				this.m_ctParent.CopyResourcesTo(this);
				this.m_ctParent.CopyWorkflowAssociationsTo(this);
				StringBuilder stringBuilder = new StringBuilder();
				XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder));
				string strName = this.m_strName;
				string strDesc = this.m_strDesc;
				string strJSLink = this.m_strJSLink;
				SPResourcePath strFolder = this.m_strFolder;
				SPContentTypeId id = this.m_id;
				Guid featureId = this.m_featureId;
				this.m_ctParent.Save(xmlTextWriter);
				xmlTextWriter.Flush();
				xmlTextWriter.Close();
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(stringBuilder.ToString()));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.MoveToContent();
				this.LoadWithFieldLinks(xmlTextReader, null, false);
				this.m_bSealed = false;
				if (strName.Length > 0)
				{
					this.m_strName = strName;
				}
				if (strDesc.Length > 0)
				{
					this.m_strDesc = strDesc;
				}
				if (strJSLink.Length > 0)
				{
					this.m_strJSLink = strJSLink;
				}
				this.m_ctParent = null;
				this.m_strFolder = strFolder;
				this.m_id = id;
				this.m_featureId = featureId;
			}
		}

		// Token: 0x170039ED RID: 14829
		// (get) Token: 0x0600C18E RID: 49550 RVA: 0x004E3B20 File Offset: 0x004E1D20
		public SPContentType Parent
		{
			get
			{
				if (this.m_ctParent != null)
				{
					return this.m_ctParent;
				}
				SPContentTypeId spcontentTypeId = this.Id.Parent;
				while (spcontentTypeId.Length > 0)
				{
					SPContentType spcontentType = this.Web.AvailableContentTypes[spcontentTypeId];
					if (spcontentType != null)
					{
						return spcontentType;
					}
					spcontentTypeId = spcontentTypeId.Parent;
				}
				return this.Web.AvailableContentTypes[SPBuiltInContentTypeId.System];
			}
		}

		// Token: 0x170039EE RID: 14830
		// (get) Token: 0x0600C18F RID: 49551 RVA: 0x004E3B8C File Offset: 0x004E1D8C
		[ClientCallableProperty(Name = "Parent")]
		internal SPContentType Parent_Client
		{
			get
			{
				if (this.m_parent_client == null)
				{
					if (this.Collection == null)
					{
						this.m_parent_client = this.Parent;
					}
					else
					{
						SPContentTypeId spcontentTypeId = this.Id.Parent;
						SPContentType spcontentType = null;
						while (spcontentTypeId.Length > 0)
						{
							SPContentType spcontentType2 = this.Collection.Web.AvailableContentTypes[spcontentTypeId];
							if (spcontentType2 != null)
							{
								spcontentType = spcontentType2;
								break;
							}
							spcontentTypeId = spcontentTypeId.Parent;
						}
						if (spcontentType == null)
						{
							spcontentType = this.Collection.Web.AvailableContentTypes[SPBuiltInContentTypeId.System];
						}
						this.m_parent_client = spcontentType;
					}
				}
				return this.m_parent_client;
			}
		}

		// Token: 0x170039EF RID: 14831
		// (get) Token: 0x0600C190 RID: 49552 RVA: 0x004E3C28 File Offset: 0x004E1E28
		[ClientCallable]
		public SPFieldCollection Fields
		{
			get
			{
				if (this.m_flds != null)
				{
					return this.m_flds;
				}
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					using (SPChunkedStringBuffer spchunkedStringBuffer2 = new SPChunkedStringBuffer())
					{
						this.GetFieldsXml(spchunkedStringBuffer);
						int num = spchunkedStringBuffer.IndexOf("<Fields>");
						if (num >= 0)
						{
							int num2 = spchunkedStringBuffer.IndexOf("</Fields>", num + 8);
							if (num2 >= 0)
							{
								spchunkedStringBuffer2.Append(spchunkedStringBuffer, num, num2 - num + 9);
							}
						}
						else
						{
							int num3 = spchunkedStringBuffer.IndexOf("<Fields/>");
							if (num3 == -1)
							{
								spchunkedStringBuffer2.Append(spchunkedStringBuffer);
							}
							else
							{
								spchunkedStringBuffer2.Append("<Fields/>");
							}
						}
						this.m_flds = new SPFieldCollection(this.Web, spchunkedStringBuffer2);
						this.m_flds.SetList(this.List);
						this.m_flds.FromContentType = true;
						foreach (object obj in this.m_flds)
						{
							SPField spfield = (SPField)obj;
							SPFieldLink spfieldLink = this.FieldLinks[spfield.Id];
							if (spfieldLink != null)
							{
								if (spfieldLink.ExplicitRequired && spfieldLink.Required != spfield.Required)
								{
									spfield.Required = spfieldLink.Required;
								}
								if (spfieldLink.ExplicitHidden && spfieldLink.Hidden != spfield.Hidden)
								{
									spfield.SetHidden(spfieldLink.Hidden);
								}
							}
						}
					}
				}
				return this.m_flds;
			}
		}

		// Token: 0x0600C191 RID: 49553 RVA: 0x004E3DEC File Offset: 0x004E1FEC
		private void GetLocalizedFieldsXml(SPChunkedStringBuffer chbuf)
		{
			SPChunkedStringCallback spchunkedStringCallback = new SPChunkedStringCallback(chbuf);
			int length = chbuf.Length;
			using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
			{
				this.GetFieldsXml(spchunkedStringBuffer);
				if (SPLocalizationCollection.HasLocalizations(spchunkedStringBuffer))
				{
					using (SPBstrPtr spbstrPtr = spchunkedStringBuffer.ToSPBstrPtr())
					{
						this.Web.Request.LocalizeTextWithCallback(spbstrPtr.ToInt64(), (uint)this.Web.UICulture.LCID, "core", true, spchunkedStringCallback);
					}
					if (!SPLocalizationCollection.HasLocalizations(chbuf))
					{
						goto IL_00CF;
					}
					using (SPBstrPtr spbstrPtr2 = chbuf.ToSPBstrPtr())
					{
						chbuf.SetLength(length);
						this.Web.Request.LocalizeTextWithCallback(spbstrPtr2.ToInt64(), (uint)this.Web.UICulture.LCID, this.RootFeatureId.ToString("B"), true, spchunkedStringCallback);
						goto IL_00CF;
					}
				}
				chbuf.Append(spchunkedStringBuffer);
				IL_00CF:;
			}
		}

		// Token: 0x0600C192 RID: 49554 RVA: 0x004E3EFC File Offset: 0x004E20FC
		private void GetFieldsXml(SPChunkedStringBuffer chunkedBuf)
		{
			SPRequest request = this.Web.Request;
			int length = chunkedBuf.Length;
			if (this.List != null)
			{
				SPChunkedStringCallback spchunkedStringCallback = new SPChunkedStringCallback(chunkedBuf);
				try
				{
					request.GetContentTypeSchema(this.m_list.Lists.Web.Url, this.m_list.InternalName, this.m_strName, spchunkedStringCallback);
					return;
				}
				catch (Exception)
				{
					chunkedBuf.SetLength(length);
					using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
					{
						spchunkedStringBuffer.Append("<Fields>");
						foreach (object obj in this.FieldLinks)
						{
							SPFieldLink spfieldLink = (SPFieldLink)obj;
							SPField fieldById = this.List.Fields.GetFieldById(spfieldLink.Id, false);
							if (fieldById != null)
							{
								spchunkedStringBuffer.Append(fieldById.SchemaXmlWithResourceTokens);
							}
						}
						spchunkedStringBuffer.Append("</Fields>");
						if (this.FieldLinks.HasOverrides)
						{
							using (SPXmlTextReader spxmlTextReader = new SPXmlTextReader(spchunkedStringBuffer))
							{
								using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(chunkedBuf))
								{
									this.MergeFieldsWithFieldLinks(spxmlTextReader, spxmlTextWriter);
								}
							}
						}
					}
					return;
				}
			}
			using (SPChunkedStringBuffer spchunkedStringBuffer2 = new SPChunkedStringBuffer())
			{
				this.FetchFieldsXmlFromWeb(spchunkedStringBuffer2);
				if (this.FieldLinks.HasOverrides)
				{
					using (SPXmlTextReader spxmlTextReader2 = new SPXmlTextReader(spchunkedStringBuffer2))
					{
						using (SPXmlTextWriter spxmlTextWriter2 = new SPXmlTextWriter(chunkedBuf))
						{
							this.MergeFieldsWithFieldLinks(spxmlTextReader2, spxmlTextWriter2);
						}
					}
				}
			}
		}

		// Token: 0x0600C193 RID: 49555 RVA: 0x004E4104 File Offset: 0x004E2304
		private void MergeFieldsWithFieldLinks(XmlTextReader rdr, XmlTextWriter wtr)
		{
			wtr.WriteStartElement("Fields");
			rdr.MoveToContent();
			rdr.Read();
			int num = 0;
			while (!rdr.EOF)
			{
				if (rdr.LocalName == "Field" && rdr.Depth == 1)
				{
					if (rdr.HasAttributes)
					{
						SPFieldLink spfieldLink = ((num < this.FieldLinks.Count) ? this.FieldLinks[num] : null);
						num++;
						if (spfieldLink != null && spfieldLink.HasOverrides)
						{
							spfieldLink.MergeField(rdr, wtr);
							rdr.Read();
							if (rdr.Depth == 1 && rdr.IsStartElement())
							{
								wtr.WriteEndElement();
							}
						}
						else
						{
							wtr.WriteNode(rdr, true);
						}
					}
					else
					{
						wtr.WriteEndElement();
						rdr.Read();
					}
				}
				else
				{
					wtr.WriteNode(rdr, true);
				}
			}
			wtr.Flush();
			wtr.Close();
		}

		// Token: 0x0600C194 RID: 49556 RVA: 0x004E41E4 File Offset: 0x004E23E4
		private void FetchFieldsXmlFromWeb(SPChunkedStringBuffer csb)
		{
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
			{
				SPSite site = this.Web.Site;
				SqlSession sqlSession = site.SqlSession;
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					if (this.FieldLinks.Count > 0)
					{
						int i;
						for (i = 0; i < this.FieldLinks.Count; i++)
						{
							string text = SPUtility.ServerRelativeUrlForStore(this.Web.ServerRelativeUrl);
							SPFieldLink spfieldLink = this.FieldLinks[i];
							spsqlCommand.AppendQuery("EXEC proc_FetchContentTypeInScope ");
							spsqlCommand.AppendGuid(site.ID, true);
							spsqlCommand.AppendInt(0, true);
							spsqlCommand.AppendLiteral(text, true);
							spsqlCommand.AppendBinary(spfieldLink.Id.ToByteArray());
							spsqlCommand.AppendQuery("\n");
						}
						i = 0;
						using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
						{
							csb.Append("<Fields>");
							for (;;)
							{
								if (!sqlDataReader.Read())
								{
									i++;
									if (!sqlDataReader.NextResult())
									{
										break;
									}
								}
								else
								{
									if (sqlDataReader.IsDBNull(0))
									{
										SPWeb spweb = this.Web;
										if (this.m_cts != null && this.m_cts.ReadOnly && this.m_cts.Web != null && this.m_cts.Web != spweb)
										{
											spweb = this.m_cts.Web;
										}
										try
										{
											csb.Append(spweb.Request.GetGlobalContentTypeXml(spweb.ServerRelativeUrl, 0, this.Web.Language, this.FieldLinks[i].Id.ToByteArray()));
											continue;
										}
										catch (SPException ex)
										{
											ULS.SendTraceTag(926246450U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Unable to locate the ghosted xml-definition for field template, exception: {0}", new object[] { ex.ToString() }) });
											continue;
										}
									}
									string text2 = sqlDataReader[0].ToString();
									if (SPLocalizationCollection.HasLocalizations(text2))
									{
										using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
										{
											try
											{
												SPLocalizationCollection fieldLocalizations = this.Web.FieldLocalizations;
												string text3;
												fieldLocalizations.Localize(text2, out text3);
												csb.Append(text3);
											}
											catch (UnauthorizedAccessException)
											{
												csb.Append(text2);
											}
											continue;
										}
									}
									csb.Append(text2);
								}
							}
							csb.Append("</Fields>");
							sqlDataReader.Close();
							goto IL_0261;
						}
					}
					csb.Append("<Fields/>");
					IL_0261:;
				}
			}
		}

		// Token: 0x0600C195 RID: 49557 RVA: 0x004E4500 File Offset: 0x004E2700
		internal bool CopyResourcesTo(SPContentType ct)
		{
			return this.CopyResourcesToCore(ct, true, false, false);
		}

		// Token: 0x0600C196 RID: 49558 RVA: 0x004E450C File Offset: 0x004E270C
		private bool CopyResourcesToCore(SPContentType ct, bool ignoreSealedOrReadOnly, bool throwOnSealedOrReadOnly, bool keepNewerDestResources)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			if (ct.Web != null && ct.Web.Site.ID == this.Web.Site.ID)
			{
				string text = this.Web.ServerRelativeUrl.ToLower(CultureInfo.InvariantCulture);
				string text2 = ct.Web.ServerRelativeUrl.ToLower(CultureInfo.InvariantCulture);
				if (text2.IndexOf(text) == 0 && (text2.Length == text.Length || text.Length == 1 || text2[text.Length] == '/'))
				{
					ct.Web.CheckAccessContentTypesPermission(false);
					flag2 = true;
					if (!this.Web.DoesUserHavePermissions(SPBasePermissions.ViewListItems | SPBasePermissions.Open))
					{
						ct.Web.ValidateFormDigest();
						flag3 = true;
					}
				}
			}
			if (ignoreSealedOrReadOnly || ((!ct.ReadOnly || (this.ReadOnlyOld != this.ReadOnly && !this.ReadOnly)) && (!ct.Sealed || (this.m_bSealed != this.m_bSealedOld && !this.m_bSealed))))
			{
				try
				{
					this.Web.ReadCtResourceFolder = flag2;
					SPFolder resourceFolder = ct.ResourceFolder;
					string serverRelativeUrl = ct.ResourceFolder.ServerRelativeUrl;
					SPFolder resourceFolder2 = this.ResourceFolder;
					string url = resourceFolder2.Url;
					string serverRelativeUrl2 = this.Web.ServerRelativeUrl;
					if (flag3)
					{
						using (SPSecurity.CreateAppPrincipalSuppressionScope())
						{
							using (SPSite spsite = new SPSite(this.Web.Site.ID, SPUserToken.SystemAccount))
							{
								using (SPWeb spweb = spsite.OpenWeb(serverRelativeUrl2))
								{
									spweb.ReadCtResourceFolder = flag2;
									SPFolder spfolder = new SPFolder(spweb, url);
									foreach (object obj in spfolder.Files)
									{
										SPFile spfile = (SPFile)obj;
										spfile.CopyToFormsDir(serverRelativeUrl + "/" + spfile.Name, keepNewerDestResources);
										flag = true;
									}
								}
							}
							goto IL_02DD;
						}
					}
					foreach (object obj2 in resourceFolder2.Files)
					{
						SPFile spfile2 = (SPFile)obj2;
						spfile2.CopyToFormsDir(serverRelativeUrl + "/" + spfile2.Name, keepNewerDestResources);
						flag = true;
					}
					IL_02DD:
					if (flag)
					{
						resourceFolder.DirtyThisFolderObject();
					}
				}
				finally
				{
					this.Web.ReadCtResourceFolder = false;
				}
				return flag;
			}
			if (!throwOnSealedOrReadOnly)
			{
				return false;
			}
			if (ct.ReadOnly)
			{
				throw new SPContentTypeReadOnlyException(SPResource.GetString("ContentTypeReadOnly", new object[] { ct.NameLocalized, ct.Scope }));
			}
			throw new SPContentTypeSealedException(SPResource.GetString("ContentTypeSealed", new object[] { ct.NameLocalized, ct.Scope }));
		}

		// Token: 0x0600C197 RID: 49559 RVA: 0x004E48A4 File Offset: 0x004E2AA4
		internal void ProvisionFieldsOnList()
		{
			if (this.m_flds == null)
			{
				return;
			}
			List<SPField> list = new List<SPField>();
			foreach (object obj in this.Fields)
			{
				SPField spfield = (SPField)obj;
				if (spfield.Type == SPFieldType.Calculated || spfield.Type == SPFieldType.Computed)
				{
					list.Add(spfield);
				}
			}
			foreach (object obj2 in this.Fields)
			{
				SPField spfield2 = (SPField)obj2;
				if (spfield2.Type != SPFieldType.Calculated && spfield2.Type != SPFieldType.Computed)
				{
					this.ProvisionFieldOnList(spfield2, true);
				}
			}
			foreach (SPField spfield3 in list)
			{
				try
				{
					this.ProvisionFieldOnList(spfield3, true);
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(1667969908U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Unable to Add the field  '{0}' to list {1}, exception: {2}", new object[]
					{
						spfield3.StaticName,
						this.List.InternalName,
						ex.ToString()
					}) });
				}
			}
			this.m_flds = null;
		}

		// Token: 0x0600C198 RID: 49560 RVA: 0x004E4A44 File Offset: 0x004E2C44
		private void ProvisionFieldOnList(SPField field, bool bRecurAllowed)
		{
			SPField spfield;
			if (field.Id != Guid.Empty)
			{
				spfield = this.List.Fields.GetFieldById(field.Id, false);
			}
			else
			{
				spfield = this.List.Fields.GetFieldByInternalName(field.InternalName, false);
			}
			string text;
			if (spfield != null)
			{
				text = spfield.InternalName;
			}
			else
			{
				bool flag = false;
				if (bRecurAllowed)
				{
					IList<Guid> fieldRefIds = field.FieldRefIds;
					if (fieldRefIds != null)
					{
						foreach (Guid guid in fieldRefIds)
						{
							try
							{
								SPField spfield2 = this.Fields[guid];
								this.ProvisionFieldOnList(this.Fields[guid], false);
							}
							catch (ArgumentException)
							{
							}
						}
					}
				}
				if (field.Required)
				{
					XmlNode node = field.Node;
					flag = true;
					if (node != null)
					{
						field.Required = false;
					}
				}
				if (field.Type != SPFieldType.Attachments)
				{
					Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>(this.List.Fields.Count);
					foreach (object obj in this.List.Fields)
					{
						SPField spfield3 = (SPField)obj;
						dictionary[spfield3.Id] = true;
					}
					SPFieldCalculated spfieldCalculated = field as SPFieldCalculated;
					if (spfieldCalculated != null)
					{
						spfieldCalculated.Formula = spfieldCalculated.Formula;
						text = this.List.Fields.AddFieldAsXmlFromContentType(spfieldCalculated.SchemaXmlWithResourceTokens);
					}
					else
					{
						text = this.List.Fields.AddFieldAsXmlFromContentType(field.SchemaXmlWithResourceTokens);
					}
					if (this.List.BaseType == SPBaseType.DocumentLibrary && field.Type == SPFieldType.Note && (field as SPFieldMultiLineText).RichText)
					{
						SPFieldMultiLineText spfieldMultiLineText = this.List.Fields[field.Id] as SPFieldMultiLineText;
						if (spfieldMultiLineText != null && spfieldMultiLineText.RichText)
						{
							spfieldMultiLineText.RichText = false;
							spfieldMultiLineText.Update();
						}
					}
					if (!field.TitleResource.ResxBased)
					{
						SPField spfield4 = this.List.Fields[field.Id];
						spfield4.TitleResource.CopyValues(field.TitleResource);
						spfield4.TitleResource.UpdateInternal();
					}
					if (!field.DescriptionResource.ResxBased && !string.IsNullOrEmpty(field.Description))
					{
						SPField spfield5 = this.List.Fields[field.Id];
						spfield5.DescriptionResource.CopyValues(field.DescriptionResource);
						spfield5.DescriptionResource.UpdateInternal();
					}
					if (dictionary.Count + 1 < this.List.Fields.Count)
					{
						this.UpdateFieldsCollection(dictionary, field.Id);
					}
				}
				else
				{
					text = null;
				}
				if (flag && !field.Required)
				{
					field.Required = flag;
				}
			}
			SPFieldLinkCollection fieldLinks = this.FieldLinks;
			SPFieldLink spfieldLink = fieldLinks[field.Id];
			if (text != null && spfieldLink != null && text != spfieldLink.Name)
			{
				fieldLinks.Rename(spfieldLink, text);
			}
		}

		// Token: 0x0600C199 RID: 49561 RVA: 0x004E4D74 File Offset: 0x004E2F74
		private void UpdateFieldsCollection(Dictionary<Guid, bool> cachedFields, Guid addedField)
		{
			int num = this.List.Fields.Count - cachedFields.Count - 1;
			for (int i = this.List.Fields.Count - 1; i >= 0; i--)
			{
				bool flag;
				if (addedField != this.List.Fields[i].Id && !cachedFields.TryGetValue(this.List.Fields[i].Id, out flag))
				{
					SPFieldLink spfieldLink = new SPFieldLink(this.List.Fields[i]);
					this.FieldLinks.Add(spfieldLink);
					num--;
					if (num == 0)
					{
						i = -1;
					}
				}
			}
		}

		// Token: 0x0600C19A RID: 49562 RVA: 0x004E4E24 File Offset: 0x004E3024
		internal void DeriveContentType(SPContentTypeCollection cts, out SPContentType ctNew)
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder));
			this.Save(xmlTextWriter);
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(stringBuilder.ToString()));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			SPContentTypeId spcontentTypeId = this.Id.CreateChild(0);
			xmlTextReader.MoveToContent();
			ctNew = new SPContentType(spcontentTypeId);
			ctNew.Collection = cts;
			SPList list = cts.List;
			ctNew.Web = list.Lists.Web;
			ctNew.List = list;
			ctNew.Load(xmlTextReader);
			if (cts.List == null)
			{
				ctNew.m_bSealed = false;
			}
			ctNew.m_strFolder = SPResourcePath.EmptyPath;
			cts.AddCore(ctNew);
			ctNew.m_flds = this.Fields;
			ctNew.ProvisionFieldsOnList();
			this.CopyResourcesTo(ctNew);
			this.CopyWorkflowAssociationsTo(ctNew);
		}

		// Token: 0x0600C19B RID: 49563 RVA: 0x004E4F0C File Offset: 0x004E310C
		internal void CopyWorkflowAssociationsTo(SPContentType ctDst)
		{
			try
			{
				this.Web.ReadCtResourceFolder = true;
				if (this.WorkflowAssociations != null)
				{
					if (this.WorkflowAssociations.Count > 0)
					{
						this.WorkflowAssociations.UpdateAssociationsToLatestVersion();
					}
					if (this.WorkflowAssociations.Count > 0)
					{
						SPContentTypeWorkflowAssociationCollection spcontentTypeWorkflowAssociationCollection = ctDst.WorkflowAssociations as SPContentTypeWorkflowAssociationCollection;
						foreach (object obj in this.WorkflowAssociations)
						{
							SPWorkflowAssociation spworkflowAssociation = (SPWorkflowAssociation)obj;
							if (spworkflowAssociation.ContentTypePushDown)
							{
								spcontentTypeWorkflowAssociationCollection.CopyWorkflowAssociation(spworkflowAssociation);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1872283U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
			}
			finally
			{
				this.Web.ReadCtResourceFolder = false;
			}
		}

		// Token: 0x170039F0 RID: 14832
		// (get) Token: 0x0600C19C RID: 49564 RVA: 0x004E5014 File Offset: 0x004E3214
		// (set) Token: 0x0600C19D RID: 49565 RVA: 0x004E501C File Offset: 0x004E321C
		internal SPContentTypeCollection Collection
		{
			get
			{
				return this.m_cts;
			}
			set
			{
				this.m_cts = value;
			}
		}

		// Token: 0x170039F1 RID: 14833
		// (get) Token: 0x0600C19E RID: 49566 RVA: 0x004E5025 File Offset: 0x004E3225
		public SPEventReceiverDefinitionCollection EventReceivers
		{
			get
			{
				if (this.m_list == null)
				{
					return this.EventReceiversInternal;
				}
				return null;
			}
		}

		// Token: 0x170039F2 RID: 14834
		// (get) Token: 0x0600C19F RID: 49567 RVA: 0x004E5037 File Offset: 0x004E3237
		[Child(typeof(SPEventReceiverDefinitionCollection))]
		internal SPEventReceiverDefinitionCollection EventReceiversInternal
		{
			get
			{
				if (this.m_erdc == null)
				{
					this.m_erdc = this.GetEventReceivers();
					if (this.m_cm != null)
					{
						this.m_erdc.AttachMonitor(this.m_cm);
					}
				}
				return this.m_erdc;
			}
		}

		// Token: 0x0600C1A0 RID: 49568 RVA: 0x004E506C File Offset: 0x004E326C
		internal SPEventReceiverDefinitionCollection GetEventReceivers()
		{
			return new SPEventReceiverDefinitionCollection(this);
		}

		// Token: 0x170039F3 RID: 14835
		// (get) Token: 0x0600C1A1 RID: 49569 RVA: 0x004E5074 File Offset: 0x004E3274
		// (set) Token: 0x0600C1A2 RID: 49570 RVA: 0x004E507C File Offset: 0x004E327C
		internal bool EventReceiversChanged
		{
			get
			{
				return this.m_eventReceiversChanged;
			}
			set
			{
				this.m_eventReceiversChanged = value;
			}
		}

		// Token: 0x0600C1A3 RID: 49571 RVA: 0x004E5088 File Offset: 0x004E3288
		internal void SetEventReceiversXmlDoc(XmlDocument xd)
		{
			bool flag = this.XmlDocuments.SetLoading(true);
			this.XmlDocuments.Delete(SPEventReceiverDefinitionCollection.NameSpace);
			this.XmlDocuments.Add(xd);
			this.XmlDocuments.SetLoading(flag);
		}

		// Token: 0x170039F4 RID: 14836
		// (get) Token: 0x0600C1A4 RID: 49572 RVA: 0x004E50CC File Offset: 0x004E32CC
		internal bool CanBeFileOrFolder
		{
			get
			{
				return this.Id.CanBeFileOrFolder;
			}
		}

		// Token: 0x170039F5 RID: 14837
		// (get) Token: 0x0600C1A5 RID: 49573 RVA: 0x004E50E8 File Offset: 0x004E32E8
		internal SPLocalizationCollection Localizations
		{
			get
			{
				if (this.List != null)
				{
					return null;
				}
				if (this.m_locs != null && this.m_locs.Count > 0)
				{
					return this.m_locs;
				}
				if (this.HasLocs && this.m_locs == null && this.Web != null)
				{
					this.m_locs = this.GetLocalizations(this.Web.LanguageCulture);
				}
				return this.m_locs;
			}
		}

		// Token: 0x0600C1A6 RID: 49574 RVA: 0x004E5154 File Offset: 0x004E3354
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPLocalizationCollection GetLocalizations(CultureInfo cultureInfo)
		{
			if (this.List != null)
			{
				return null;
			}
			if (this.m_locs != null && (long)cultureInfo.LCID == (long)((ulong)this.Web.Language))
			{
				return this.m_locs;
			}
			string text = "_ctype." + cultureInfo.Name + ".resx";
			SPFile file = this.Web.GetFile(this.ResourceFolderServerRelativeUrl + "/" + text);
			SPLocalizationCollection splocalizationCollection = new SPLocalizationCollection(file);
			if (file.Exists)
			{
				splocalizationCollection.Load(file);
			}
			if (cultureInfo == this.Web.Locale)
			{
				this.m_locs = splocalizationCollection;
				this.m_locs.Created += this.OnResourceCreated;
			}
			return splocalizationCollection;
		}

		// Token: 0x0600C1A7 RID: 49575 RVA: 0x004E5205 File Offset: 0x004E3405
		private void OnResourceCreated(object sender, EventArgs args)
		{
			this.m_folder = null;
		}

		// Token: 0x0600C1A8 RID: 49576 RVA: 0x004E5210 File Offset: 0x004E3410
		internal Guid GetRootFeatureIdFromDictionary(Hashtable dictId)
		{
			if (this.FeatureId != Guid.Empty)
			{
				return this.FeatureId;
			}
			SPContentTypeId spcontentTypeId = this.Id.Parent;
			while (spcontentTypeId.Length > 0)
			{
				SPContentType spcontentType = null;
				if (this.Collection != null)
				{
					spcontentType = this.Collection[spcontentTypeId];
				}
				if (spcontentType == null)
				{
					spcontentType = dictId[spcontentTypeId] as SPContentType;
				}
				if (spcontentType != null && spcontentType.FeatureId != Guid.Empty)
				{
					return spcontentType.FeatureId;
				}
				spcontentTypeId = spcontentTypeId.Parent;
			}
			return Guid.Empty;
		}

		// Token: 0x170039F6 RID: 14838
		// (get) Token: 0x0600C1A9 RID: 49577 RVA: 0x004E52A8 File Offset: 0x004E34A8
		internal Guid RootFeatureId
		{
			get
			{
				if (this.FeatureId != Guid.Empty)
				{
					return this.FeatureId;
				}
				SPContentTypeId spcontentTypeId = this.Id.Parent;
				while (spcontentTypeId.Length > 0)
				{
					SPContentType spcontentType = null;
					if (this.Collection != null)
					{
						spcontentType = this.Collection[spcontentTypeId];
					}
					if (spcontentType == null)
					{
						spcontentType = this.Web.AvailableContentTypes[spcontentTypeId];
					}
					if (spcontentType != null && spcontentType.FeatureId != Guid.Empty)
					{
						return spcontentType.FeatureId;
					}
					spcontentTypeId = spcontentTypeId.Parent;
				}
				return Guid.Empty;
			}
		}

		// Token: 0x0600C1AA RID: 49578 RVA: 0x004E533E File Offset: 0x004E353E
		internal void Translate(CultureInfo ci, SPContentTypeId cid, string strIn, out string strXml)
		{
			this.TranslateCore(ci, cid, strIn, null, out strXml);
		}

		// Token: 0x0600C1AB RID: 49579 RVA: 0x004E534C File Offset: 0x004E354C
		internal void TranslateCore(CultureInfo ci, SPContentTypeId cid, string strIn, Hashtable dictId, out string strXml)
		{
			strXml = strIn;
			if (SPLocalizationCollection.HasLocalizations(this.SchemaXmlWithResourceTokens))
			{
				int num = this.SchemaXmlWithResourceTokens.IndexOf("<Folder TargetName=\"");
				if (num >= 0)
				{
					XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strXml.Substring(0, num) + "</ContentType>"));
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlTextReader.MoveToContent();
					if (xmlTextReader.LocalName == "ContentType")
					{
						this.HasLocs = xmlTextReader.MoveToAttribute("Locs") && xmlTextReader.Value == "1";
						if (xmlTextReader.MoveToAttribute("FeatureId"))
						{
							this.m_featureId = new Guid(xmlTextReader.Value);
						}
					}
					if (this.HasLocs)
					{
						num += 20;
						int num2 = this.SchemaXmlWithResourceTokens.IndexOf("\"", num);
						if (num2 > num)
						{
							this.m_strFolder = SPResourcePath.FromDecodedUrl(this.SchemaXmlWithResourceTokens.Substring(num, num2 - num));
							SPLocalizationCollection localizations = this.GetLocalizations(ci);
							localizations.Localize(strIn, out strXml);
						}
					}
				}
				if (SPLocalizationCollection.HasLocalizations(strXml))
				{
					strXml = this.Web.Request.LocalizeText(strXml, (uint)ci.LCID, null, false);
				}
				if (SPLocalizationCollection.HasLocalizations(strXml))
				{
					Guid guid = Guid.Empty;
					if (dictId == null)
					{
						guid = this.RootFeatureId;
					}
					else
					{
						guid = this.GetRootFeatureIdFromDictionary(dictId);
					}
					if (guid == Guid.Empty)
					{
						guid = this.RootFeatureId;
					}
					strXml = this.Web.Request.LocalizeText(strXml, (uint)ci.LCID, guid.ToString("B"), false);
				}
			}
		}

		// Token: 0x0600C1AC RID: 49580 RVA: 0x004E54E8 File Offset: 0x004E36E8
		private string Localize(string str, CultureInfo ci)
		{
			if (this.Localized)
			{
				string text = str;
				if (SPLocalizationCollection.HasLocalizations(str))
				{
					if (!SPFarm.CheckFlag(ServerDebugFlags.DisableContentTypePerfFirstFix))
					{
						text = this.Web.Request.LocalizeText(str, (uint)ci.LCID, "core", false);
					}
					else
					{
						text = SPUtility.GetLocalizedString(str, "core", (uint)ci.LCID);
					}
				}
				if (SPLocalizationCollection.HasLocalizations(text))
				{
					text = this.Web.Request.LocalizeText(text, (uint)ci.LCID, this.RootFeatureId.ToString("B"), false);
				}
				return text;
			}
			return str;
		}

		// Token: 0x0600C1AD RID: 49581 RVA: 0x004E557C File Offset: 0x004E377C
		internal void Localize(string str, out string strOut)
		{
			string text = str;
			if (this.Localizations != null)
			{
				this.Localizations.Localize(str, out text);
			}
			if (SPLocalizationCollection.HasLocalizations(text) && this.Web != null)
			{
				strOut = this.Web.Request.LocalizeText(text, this.Web.Language, null, false);
				return;
			}
			strOut = text;
		}

		// Token: 0x170039F7 RID: 14839
		// (get) Token: 0x0600C1AE RID: 49582 RVA: 0x004E55D5 File Offset: 0x004E37D5
		// (set) Token: 0x0600C1AF RID: 49583 RVA: 0x004E55DD File Offset: 0x004E37DD
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public string SchemaXmlWithResourceTokens
		{
			get
			{
				return this.m_strXmlNonLocalized;
			}
			set
			{
				this.m_strXmlNonLocalized = value;
			}
		}

		// Token: 0x0600C1B0 RID: 49584 RVA: 0x004E55E8 File Offset: 0x004E37E8
		internal static void SyncNewList(SPList list, bool bCreateFromSTP)
		{
			if (list.ContentTypes.Count == 0 || !list.AllowContentTypes)
			{
				return;
			}
			SPWeb parentWeb = list.ParentWeb;
			SPSite site = parentWeb.Site;
			SPContentTypeCollection spcontentTypeCollection = null;
			Dictionary<SPContentTypeId, KeyValuePair<SPContentTypeId, bool>> dictionary = new Dictionary<SPContentTypeId, KeyValuePair<SPContentTypeId, bool>>();
			bool flag = false;
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, list))
			{
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					for (int i = 0; i < list.ContentTypes.Count; i++)
					{
						SPContentType spcontentType = list.ContentTypes[i];
						spsqlCommand.AppendQuery("EXEC proc_IsContentTypeGhosted ");
						spsqlCommand.AppendGuid(site.ID, true);
						spsqlCommand.AppendInt(1, true);
						spsqlCommand.AppendQuery(spcontentType.Id.Parent.ToString());
						spsqlCommand.AppendQuery(" \n");
					}
					using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(spsqlCommand))
					{
						for (int j = 0; j < list.ContentTypes.Count; j++)
						{
							SPContentType spcontentType = list.ContentTypes[j];
							dictionary[spcontentType.Id] = new KeyValuePair<SPContentTypeId, bool>(spcontentType.Id.Parent, sqlDataReader.Read() && !sqlDataReader.IsDBNull(0) && (int)sqlDataReader[0] == 0);
							if (!sqlDataReader.NextResult())
							{
								break;
							}
						}
					}
				}
			}
			if (dictionary.Count == 0)
			{
				return;
			}
			spcontentTypeCollection = parentWeb.AvailableContentTypes;
			foreach (SPContentTypeId spcontentTypeId in dictionary.Keys)
			{
				SPContentType spcontentType = list.ContentTypes[spcontentTypeId];
				KeyValuePair<SPContentTypeId, bool> keyValuePair = dictionary[spcontentTypeId];
				SPContentType spcontentType2 = spcontentTypeCollection[keyValuePair.Key];
				if (spcontentType2 != null)
				{
					if (keyValuePair.Value)
					{
						flag = spcontentType2.Sync(spcontentType, bCreateFromSTP) || flag;
					}
					else if (!flag && list.BaseType == SPBaseType.DocumentLibrary && !SPBuiltInContentTypeId.Contains(keyValuePair.Key))
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				list.ContentTypes.Update();
			}
			foreach (SPContentTypeId spcontentTypeId2 in dictionary.Keys)
			{
				SPContentType spcontentType = list.ContentTypes[spcontentTypeId2];
				SPContentType spcontentType3 = spcontentTypeCollection[dictionary[spcontentTypeId2].Key];
				if (spcontentType3 != null)
				{
					spcontentType3.CopyWorkflowAssociationsTo(spcontentType);
				}
			}
		}

		// Token: 0x0600C1B1 RID: 49585 RVA: 0x004E5908 File Offset: 0x004E3B08
		private bool Sync(SPContentType ct, bool bCreateFromSTP)
		{
			bool flag = false;
			SPList list = ct.List;
			flag = this.SyncFields(ct, bCreateFromSTP) || flag;
			if (list != null && flag)
			{
				ct = list.ContentTypes[ct.Id];
			}
			flag = this.CopyResourcesTo(ct) || flag;
			flag = this.SyncXmlDocs(ct) || flag;
			if (this.m_strTemplate != ct.m_strTemplate && !bCreateFromSTP)
			{
				ct.m_strTemplate = this.m_strTemplate;
				ct.m_bEmptyDocTmpl = this.m_bEmptyDocTmpl;
				ct.m_bDefault = this.m_bDefault;
				ct.m_bLinkedDocTmpl = this.m_bLinkedDocTmpl;
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600C1B2 RID: 49586 RVA: 0x004E59AC File Offset: 0x004E3BAC
		private bool SyncFields(SPContentType ct, bool bCreateFromSTP)
		{
			SPList list = ct.List;
			if (list == null)
			{
				return false;
			}
			bool flag = false;
			SPFieldCollection fields = list.Fields;
			List<Guid> list2 = null;
			foreach (object obj in this.FieldLinks)
			{
				SPFieldLink spfieldLink = (SPFieldLink)obj;
				if (!fields.Contains(spfieldLink.Id))
				{
					if (list2 == null)
					{
						list2 = new List<Guid>();
					}
					list2.Add(spfieldLink.Id);
				}
			}
			if (list2 != null)
			{
				foreach (Guid guid in list2)
				{
					SPField fieldById = this.Fields.GetFieldById(guid, false);
					if (fieldById != null && fields.GetFieldById(guid, false) == null)
					{
						try
						{
							fields.AddFieldAsXmlInternal(fieldById.SchemaXmlWithResourceTokens, false, SPAddFieldOptions.AddToNoContentType | SPAddFieldOptions.AddFieldInternalNameHint, false, false);
						}
						catch (SPException)
						{
							if (!(fieldById is SPFieldCalculated) && string.IsNullOrEmpty(fieldById.DefaultFormula))
							{
								throw;
							}
						}
						if (list.BaseType == SPBaseType.DocumentLibrary && fieldById.Type == SPFieldType.Note && (fieldById as SPFieldMultiLineText).RichText)
						{
							SPFieldMultiLineText spfieldMultiLineText = list.Fields[fieldById.Id] as SPFieldMultiLineText;
							if (spfieldMultiLineText != null && spfieldMultiLineText.RichText)
							{
								spfieldMultiLineText.RichText = false;
								spfieldMultiLineText.Update();
							}
						}
						flag = true;
					}
				}
			}
			ct = ct.List.ContentTypes[ct.Id];
			flag = this.SyncFieldLinks(ct, bCreateFromSTP) || flag;
			return flag;
		}

		// Token: 0x0600C1B3 RID: 49587 RVA: 0x004E5B6C File Offset: 0x004E3D6C
		private bool SyncFieldLinks(SPContentType ct, bool bCreateFromSTP)
		{
			bool flag = false;
			SPFieldLinkCollection fieldLinks = ct.FieldLinks;
			foreach (object obj in fieldLinks)
			{
				SPFieldLink spfieldLink = (SPFieldLink)obj;
				if (this.FieldLinks[spfieldLink.Id] == null)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				foreach (object obj2 in this.FieldLinks)
				{
					SPFieldLink spfieldLink2 = (SPFieldLink)obj2;
					SPFieldLink spfieldLink3 = fieldLinks[spfieldLink2.Id];
					if (spfieldLink3 == null)
					{
						flag = true;
						break;
					}
					if (!bCreateFromSTP && (spfieldLink2.Required != spfieldLink3.Required || spfieldLink2.Hidden != spfieldLink3.Hidden || spfieldLink2.ReadOnly != spfieldLink3.ReadOnly || spfieldLink2.DisplayNameInternal != spfieldLink3.DisplayNameInternal || spfieldLink2.XPath != spfieldLink3.XPath || spfieldLink2.PIAttribute != spfieldLink3.PIAttribute || spfieldLink2.PrimaryPIAttribute != spfieldLink3.PrimaryPIAttribute || spfieldLink2.PITarget != spfieldLink3.PITarget || spfieldLink2.PrimaryPITarget != spfieldLink3.PrimaryPITarget || spfieldLink2.AggregationFunction != spfieldLink3.AggregationFunction))
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				this.SyncFieldLinksForReal(ct);
			}
			return flag;
		}

		// Token: 0x0600C1B4 RID: 49588 RVA: 0x004E5D3C File Offset: 0x004E3F3C
		private void SyncFieldLinksForReal(SPContentType ct)
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			this.FieldLinks.Save(xmlTextWriter);
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
			SPFieldLinkCollection spfieldLinkCollection = new SPFieldLinkCollection();
			spfieldLinkCollection.Parent = ct;
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(stringBuilder.ToString()));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.MoveToContent();
			spfieldLinkCollection.Load(xmlTextReader);
			foreach (object obj in ct.FieldLinks)
			{
				SPFieldLink spfieldLink = (SPFieldLink)obj;
				SPFieldLink spfieldLink2;
				if (!spfieldLinkCollection.Exists(spfieldLink.Id, out spfieldLink2))
				{
					spfieldLinkCollection.Add(spfieldLink);
				}
			}
			ct.m_fldlnks = spfieldLinkCollection;
		}

		// Token: 0x0600C1B5 RID: 49589 RVA: 0x004E5E18 File Offset: 0x004E4018
		private bool SyncXmlDocs(SPContentType ct)
		{
			bool flag = false;
			foreach (object obj in this.XmlDocuments.Namespaces)
			{
				string text = (string)obj;
				if (ct.XmlDocuments.Contains(text))
				{
					if (ct.XmlDocuments[text] != this.XmlDocuments[text])
					{
						ct.XmlDocuments.Delete(text);
						ct.XmlDocuments.AddString(this.XmlDocuments[text], text);
						flag = true;
					}
				}
				else
				{
					ct.XmlDocuments.AddString(this.XmlDocuments[text], text);
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x040071B9 RID: 29113
		internal const string s_strSharePointNamespace = "http://schemas.microsoft.com/sharepoint/v3";

		// Token: 0x040071BA RID: 29114
		private const string s_strFormNamespace = "http://schemas.microsoft.com/sharepoint/v3/contenttype/forms";

		// Token: 0x040071BB RID: 29115
		private const string s_strFormUrlNamespace = "http://schemas.microsoft.com/sharepoint/v3/contenttype/forms/url";

		// Token: 0x040071BC RID: 29116
		internal const int MaxGroupLength = 128;

		// Token: 0x040071BD RID: 29117
		private SPContentTypeId m_id = SPContentTypeId.Root;

		// Token: 0x040071BE RID: 29118
		private string m_strName = string.Empty;

		// Token: 0x040071BF RID: 29119
		private string m_strDesc = string.Empty;

		// Token: 0x040071C0 RID: 29120
		private string m_strGroup = string.Empty;

		// Token: 0x040071C1 RID: 29121
		private string m_strJSLink = string.Empty;

		// Token: 0x040071C2 RID: 29122
		private SPFieldLinkCollection m_fldlnks;

		// Token: 0x040071C3 RID: 29123
		private SPContentTypeWorkflowAssociationCollection m_wac;

		// Token: 0x040071C4 RID: 29124
		private SPEventReceiverDefinitionCollection m_erdc;

		// Token: 0x040071C5 RID: 29125
		private string m_strTemplate = string.Empty;

		// Token: 0x040071C6 RID: 29126
		private string m_strNewDocumentControl = string.Empty;

		// Token: 0x040071C7 RID: 29127
		private bool m_bRequireClientRenderingOnNew = true;

		// Token: 0x040071C8 RID: 29128
		private SPResourcePath m_strFolder = SPResourcePath.EmptyPath;

		// Token: 0x040071C9 RID: 29129
		private SPResourcePath m_strScope = SPResourcePath.EmptyPath;

		// Token: 0x040071CA RID: 29130
		private string m_strProgId = string.Empty;

		// Token: 0x040071CB RID: 29131
		private bool m_bKeepResourceIfNewer;

		// Token: 0x040071CC RID: 29132
		private SPFolder m_folder;

		// Token: 0x040071CD RID: 29133
		private SPWeb m_web;

		// Token: 0x040071CE RID: 29134
		private SPList m_list;

		// Token: 0x040071CF RID: 29135
		private bool m_bDefault;

		// Token: 0x040071D0 RID: 29136
		private SPXmlDocumentCollection m_xdcol;

		// Token: 0x040071D1 RID: 29137
		private SPContentTypeCollection m_cts;

		// Token: 0x040071D2 RID: 29138
		private SPContentType m_ctParent;

		// Token: 0x040071D3 RID: 29139
		private byte m_bNextChild;

		// Token: 0x040071D4 RID: 29140
		private SPFieldCollection m_flds;

		// Token: 0x040071D5 RID: 29141
		private bool m_bLoading;

		// Token: 0x040071D6 RID: 29142
		private SPChangeMonitor m_cm;

		// Token: 0x040071D7 RID: 29143
		private bool m_Pushingdown;

		// Token: 0x040071D8 RID: 29144
		private bool m_upgrading;

		// Token: 0x040071D9 RID: 29145
		private bool m_bWebNeedClosing;

		// Token: 0x040071DA RID: 29146
		private bool m_bSealed;

		// Token: 0x040071DB RID: 29147
		private bool m_bSealedOld;

		// Token: 0x040071DC RID: 29148
		private bool m_eventReceiversChanged;

		// Token: 0x040071DD RID: 29149
		private int m_iVer;

		// Token: 0x040071DE RID: 29150
		private bool m_bLinkedDocTmpl;

		// Token: 0x040071DF RID: 29151
		private bool m_bEmptyDocTmpl;

		// Token: 0x040071E0 RID: 29152
		private bool m_bRenamed;

		// Token: 0x040071E1 RID: 29153
		private string m_strNewForm;

		// Token: 0x040071E2 RID: 29154
		private string m_strDispForm;

		// Token: 0x040071E3 RID: 29155
		private string m_strEditForm;

		// Token: 0x040071E4 RID: 29156
		private string m_strNewUrl;

		// Token: 0x040071E5 RID: 29157
		private string m_strDispUrl;

		// Token: 0x040071E6 RID: 29158
		private string m_strEditUrl;

		// Token: 0x040071E7 RID: 29159
		private string m_strMobileNewUrl;

		// Token: 0x040071E8 RID: 29160
		private string m_strMobileDispUrl;

		// Token: 0x040071E9 RID: 29161
		private string m_strMobileEditUrl;

		// Token: 0x040071EA RID: 29162
		private bool m_bReadOnly;

		// Token: 0x040071EB RID: 29163
		private bool m_bReadOnlyOld;

		// Token: 0x040071EC RID: 29164
		private SPLocalizationCollection m_locs;

		// Token: 0x040071ED RID: 29165
		private string m_strXmlNonLocalized = string.Empty;

		// Token: 0x040071EE RID: 29166
		private bool m_bNotLocalized;

		// Token: 0x040071EF RID: 29167
		private bool m_bHasLocs;

		// Token: 0x040071F0 RID: 29168
		private Guid m_featureId = Guid.Empty;

		// Token: 0x040071F1 RID: 29169
		private Guid m_solutionId = Guid.Empty;

		// Token: 0x040071F2 RID: 29170
		private bool m_bHidden;

		// Token: 0x040071F3 RID: 29171
		private SPUserResource m_nameResource;

		// Token: 0x040071F4 RID: 29172
		private SPUserResource m_descriptionResource;

		// Token: 0x040071F5 RID: 29173
		private static readonly char[] s_rgchInvalid = new char[]
		{
			'\\', '/', ':', '*', '?', '"', '#', '%', '<', '>',
			'{', '}', '|', '\t', '~', '&'
		};

		// Token: 0x040071F7 RID: 29175
		private SPResourcePath m_resourceFolderServerRelativeUrl;

		// Token: 0x040071F8 RID: 29176
		private static readonly char[] s_rgchSlash = new char[] { '/' };

		// Token: 0x040071F9 RID: 29177
		private SPContentType m_parent_client;

		// Token: 0x02001306 RID: 4870
		// (Invoke) Token: 0x0600C1B8 RID: 49592
		internal delegate void CodeToPushDownChangesToDerivedCT(SPContentType ct);

		// Token: 0x02001307 RID: 4871
		// (Invoke) Token: 0x0600C1BC RID: 49596
		internal delegate void CodeToPushDownChangesToListCTs(SPContentTypeCollection cts, IEnumerable<SPContentTypeId> cids, bool throwOnSealedOrReadOnly);
	}
}
