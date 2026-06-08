using System;
using System.Collections.Specialized;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200302C RID: 12332
	[PersistChildren(false)]
	[ParseChildren(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPXmlDataSource : BaseXmlDataSource, IDataSource, ICloneable
	{
		// Token: 0x0601DDE1 RID: 122337 RVA: 0x00A50940 File Offset: 0x00A4EB40
		public SPXmlDataSource()
		{
			this._autoSave = true;
		}

		// Token: 0x0601DDE2 RID: 122338 RVA: 0x00A50950 File Offset: 0x00A4EB50
		object ICloneable.Clone()
		{
			SPXmlDataSource spxmlDataSource = new SPXmlDataSource();
			spxmlDataSource.CacheDuration = this.CacheDuration;
			spxmlDataSource.ErrorCacheDuration = this.ErrorCacheDuration;
			spxmlDataSource.CacheExpirationPolicy = this.CacheExpirationPolicy;
			spxmlDataSource.CacheKeyDependency = this.CacheKeyDependency;
			spxmlDataSource.EnableCaching = this.EnableCaching;
			spxmlDataSource.XPath = base.XPath;
			foreach (object obj in base.DataFileParameters)
			{
				Parameter parameter = (Parameter)obj;
				spxmlDataSource.DataFileParameters.Add(parameter);
			}
			spxmlDataSource.DataFile = this.DataFile;
			spxmlDataSource.AutoSave = this.AutoSave;
			return spxmlDataSource;
		}

		// Token: 0x1700999B RID: 39323
		// (get) Token: 0x0601DDE3 RID: 122339 RVA: 0x00A50A18 File Offset: 0x00A4EC18
		// (set) Token: 0x0601DDE4 RID: 122340 RVA: 0x00A50A20 File Offset: 0x00A4EC20
		public string DataFile
		{
			get
			{
				return base.XmlDocPath;
			}
			set
			{
				try
				{
					Uri uri = new Uri(value);
					if (!uri.Scheme.Equals(Uri.UriSchemeHttps) && !uri.Scheme.Equals(Uri.UriSchemeHttp))
					{
						ULS.SendTraceTag(538019521U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPXmlDataSource: Invalid datafile found: {0}", new object[] { value });
						throw new NotSupportedException("Uri of datafile is not valid");
					}
				}
				catch (FormatException)
				{
					if (!Uri.IsWellFormedUriString(value, UriKind.Relative))
					{
						throw new NotSupportedException("Uri of datafile is not valid");
					}
				}
				base.XmlDocPath = value;
			}
		}

		// Token: 0x1700999C RID: 39324
		// (get) Token: 0x0601DDE5 RID: 122341 RVA: 0x00A50AB8 File Offset: 0x00A4ECB8
		// (set) Token: 0x0601DDE6 RID: 122342 RVA: 0x00A50AC0 File Offset: 0x00A4ECC0
		public bool AutoSave
		{
			get
			{
				return this._autoSave;
			}
			set
			{
				this._autoSave = value;
			}
		}

		// Token: 0x1700999D RID: 39325
		// (get) Token: 0x0601DDE7 RID: 122343 RVA: 0x00A50AC9 File Offset: 0x00A4ECC9
		// (set) Token: 0x0601DDE8 RID: 122344 RVA: 0x00A50AF8 File Offset: 0x00A4ECF8
		private DateTime PreviousLastModifiedDateTime
		{
			get
			{
				if (this.ViewState["SPXmlDataSource_LastModifiedDateTime"] == null)
				{
					return DateTime.MinValue;
				}
				return (DateTime)this.ViewState["SPXmlDataSource_LastModifiedDateTime"];
			}
			set
			{
				this.ViewState["SPXmlDataSource_LastModifiedDateTime"] = value;
			}
		}

		// Token: 0x0601DDE9 RID: 122345 RVA: 0x00A50B10 File Offset: 0x00A4ED10
		public void SaveDocument()
		{
			string empty = string.Empty;
			string text = this.UseDataFileParameters();
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			if (contextWeb != null)
			{
				try
				{
					SPFile spfile;
					if (!SPKillSwitch.IsActivated(SPXmlDataSource.s_killSwitch_UnsafeUrl, "8/24/2016", "Don't allow encoded url input"))
					{
						spfile = contextWeb.GetFile(SPResourcePath.FromDecodedUrlUnsafe(text, false));
					}
					else
					{
						spfile = contextWeb.GetFile(text);
					}
					MemoryStream memoryStream = new MemoryStream();
					this._xmlCachedDocument.Save(memoryStream);
					spfile.SaveBinary(memoryStream.ToArray());
				}
				catch (Exception)
				{
				}
			}
			this._responseString = null;
		}

		// Token: 0x0601DDEA RID: 122346 RVA: 0x00A50BA4 File Offset: 0x00A4EDA4
		internal override bool CheckLastModifiedIsValid(string requestUrl, CachedXmlDocument cacheDoc)
		{
			string empty = string.Empty;
			try
			{
				this.MainFetch(requestUrl);
				return cacheDoc.LastModifiedOfDoc == this._lastModified;
			}
			catch (Exception)
			{
			}
			return false;
		}

		// Token: 0x0601DDEB RID: 122347 RVA: 0x00A50BE8 File Offset: 0x00A4EDE8
		private void MainFetch(string requestUrl)
		{
			if (this._responseString == null || !this.EnableCaching)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
				if (contextWeb != null)
				{
					contextWeb.Site.ValidateContextDomainCompatibility();
					string text;
					DateTime dateTime;
					byte b;
					contextWeb.GetFileAndModifiedDateLevelAsString(requestUrl, out text, out dateTime, out b);
					this._responseString = text;
					this._lastModified = dateTime;
				}
			}
		}

		// Token: 0x0601DDEC RID: 122348 RVA: 0x00A50C3A File Offset: 0x00A4EE3A
		internal override DateTime GetLastModifiedTime()
		{
			return this._lastModified;
		}

		// Token: 0x0601DDED RID: 122349 RVA: 0x00A50C42 File Offset: 0x00A4EE42
		internal void Update(IOrderedDictionary values, XmlNamespaceManager manager)
		{
			if (this._xmlCachedDocument == null)
			{
				base.GetXmlDocument();
			}
			if (this.PreviousLastModifiedDateTime != this.GetLastModifiedTime())
			{
				throw new InvalidOperationException();
			}
			BaseXmlDataSource.UpdateOnXmlDocument(this._xmlCachedDocument, values, manager);
			this.SaveDocument();
		}

		// Token: 0x0601DDEE RID: 122350 RVA: 0x00A50C7F File Offset: 0x00A4EE7F
		internal void Insert(IOrderedDictionary keys, XmlNamespaceManager manager)
		{
			if (this._xmlCachedDocument == null)
			{
				base.GetXmlDocument();
			}
			BaseXmlDataSource.InsertOnXmlDocument(this._xmlCachedDocument, keys, manager);
			this.SaveDocument();
		}

		// Token: 0x0601DDEF RID: 122351 RVA: 0x00A50CA3 File Offset: 0x00A4EEA3
		internal void Delete(IOrderedDictionary keys, XmlNamespaceManager manager)
		{
			if (this._xmlCachedDocument == null)
			{
				base.GetXmlDocument();
			}
			if (this.PreviousLastModifiedDateTime != this.GetLastModifiedTime())
			{
				throw new InvalidOperationException();
			}
			BaseXmlDataSource.DeleteOnXmlDocument(this._xmlCachedDocument, keys, manager);
			this.SaveDocument();
		}

		// Token: 0x0601DDF0 RID: 122352 RVA: 0x00A50CE0 File Offset: 0x00A4EEE0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override HierarchicalDataSourceView GetHierarchicalView(string viewName)
		{
			return new SPXmlHierarchicalDataSourceView(this, viewName);
		}

		// Token: 0x0601DDF1 RID: 122353 RVA: 0x00A50CEC File Offset: 0x00A4EEEC
		protected override string FetchData(string requestUrl)
		{
			try
			{
				this.MainFetch(requestUrl);
				return this._responseString;
			}
			catch (Exception)
			{
				this._responseString = string.Empty;
			}
			return string.Empty;
		}

		// Token: 0x0601DDF2 RID: 122354 RVA: 0x00A50D30 File Offset: 0x00A4EF30
		protected override object SaveViewState()
		{
			this.PreviousLastModifiedDateTime = this.GetLastModifiedTime();
			return base.SaveViewState();
		}

		// Token: 0x0401900C RID: 102412
		private const string LastModifiedDateTimeString = "SPXmlDataSource_LastModifiedDateTime";

		// Token: 0x0401900D RID: 102413
		private bool _autoSave;

		// Token: 0x0401900E RID: 102414
		private DateTime _lastModified;

		// Token: 0x0401900F RID: 102415
		private string _responseString;

		// Token: 0x04019010 RID: 102416
		private static Guid s_killSwitch_UnsafeUrl = new Guid("73BC9C10-86A2-4614-8E36-D7521EB08E78");
	}
}
