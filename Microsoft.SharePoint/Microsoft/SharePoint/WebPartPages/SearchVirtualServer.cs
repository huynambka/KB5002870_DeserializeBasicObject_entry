using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002ECE RID: 11982
	internal class SearchVirtualServer : SearchResultTable
	{
		// Token: 0x170095E9 RID: 38377
		// (get) Token: 0x0601CF9F RID: 118687 RVA: 0x009E98E4 File Offset: 0x009E7AE4
		private SPWeb Web
		{
			get
			{
				return this._web;
			}
		}

		// Token: 0x170095EA RID: 38378
		// (get) Token: 0x0601CFA0 RID: 118688 RVA: 0x009E98EC File Offset: 0x009E7AEC
		private VirtualServerWebPartDataProvider Provider
		{
			get
			{
				return this.__provider;
			}
		}

		// Token: 0x170095EB RID: 38379
		// (get) Token: 0x0601CFA1 RID: 118689 RVA: 0x009E98F4 File Offset: 0x009E7AF4
		private Hashtable ServerResultTable
		{
			get
			{
				if (this.Provider == null)
				{
					return null;
				}
				return this.Provider.ServerResultTable;
			}
		}

		// Token: 0x170095EC RID: 38380
		// (get) Token: 0x0601CFA2 RID: 118690 RVA: 0x009E990B File Offset: 0x009E7B0B
		private Hashtable WebpartListForWebCulture
		{
			get
			{
				if (this.Provider == null)
				{
					return null;
				}
				return this.Provider.WebpartListForWebCulture;
			}
		}

		// Token: 0x0601CFA3 RID: 118691 RVA: 0x009E9922 File Offset: 0x009E7B22
		public SearchVirtualServer(SPWeb web)
		{
			this._web = web;
			this.__provider = new VirtualServerWebPartDataProvider(this.Web);
		}

		// Token: 0x0601CFA4 RID: 118692 RVA: 0x009E9944 File Offset: 0x009E7B44
		public override int BrowseWebParts(int maxResults, int startAt)
		{
			if (maxResults > 0)
			{
				this.EnsureChildControls();
				ArrayList arrayList = new ArrayList();
				base.FirstResultIndex = startAt;
				base.Browse = true;
				if (this.ServerResultTable != null && this.WebpartListForWebCulture != null)
				{
					foreach (object obj in this.WebpartListForWebCulture.Values)
					{
						WebPartData webPartData = (WebPartData)obj;
						arrayList.Add(new SearchVirtualServer.VirtualServerResult(webPartData, this.Web));
					}
				}
				arrayList.Sort();
				base.MoreResults = startAt + maxResults < arrayList.Count;
				int count = arrayList.Count;
				if (maxResults > 0)
				{
					arrayList = arrayList.GetRange(startAt, Math.Min(maxResults, arrayList.Count - startAt));
					base.SetResults((SearchResult[])arrayList.ToArray(typeof(SearchResult)));
				}
				return count;
			}
			return this.WebpartListForWebCulture.Count;
		}

		// Token: 0x0601CFA5 RID: 118693 RVA: 0x009E9A44 File Offset: 0x009E7C44
		public override int FindWebParts(string qryString, int maxResults, int startAt)
		{
			if (maxResults > 0)
			{
				this.EnsureChildControls();
			}
			ArrayList arrayList = new ArrayList();
			string[] array = qryString.Split(null);
			base.Keywords = qryString;
			base.FirstResultIndex = startAt;
			CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = array[i].ToUpper(currentUICulture);
			}
			if (array != null && this.ServerResultTable != null && this.WebpartListForWebCulture != null)
			{
				foreach (object obj in this.WebpartListForWebCulture.Values)
				{
					WebPartData webPartData = (WebPartData)obj;
					string text = ((webPartData.Title == null) ? null : webPartData.Title.ToUpper(currentUICulture));
					string text2 = ((webPartData.Description == null) ? null : webPartData.Description.ToUpper(currentUICulture));
					bool flag = false;
					SearchVirtualServer.VirtualServerResult virtualServerResult = null;
					foreach (string text3 in array)
					{
						if (!string.IsNullOrEmpty(text3))
						{
							int num = base.SearchText(text, text3);
							int num2 = base.SearchText(text2, text3);
							int num3 = num * 12 + num2 * 10;
							if (num3 > 0)
							{
								if (!flag)
								{
									virtualServerResult = new SearchVirtualServer.VirtualServerResult(webPartData, this.Web);
									virtualServerResult.Score = num3;
									arrayList.Add(virtualServerResult);
									flag = true;
								}
								else
								{
									virtualServerResult.Score += num3;
								}
							}
						}
					}
				}
			}
			arrayList.Sort();
			base.MoreResults = startAt + maxResults < arrayList.Count;
			int count = arrayList.Count;
			if (maxResults > 0)
			{
				arrayList = arrayList.GetRange(startAt, Math.Min(maxResults, arrayList.Count - startAt));
				base.SetResults((SearchResult[])arrayList.ToArray(typeof(SearchResult)));
			}
			return count;
		}

		// Token: 0x0601CFA6 RID: 118694 RVA: 0x009E9C30 File Offset: 0x009E7E30
		protected override SearchResult CreateResult(string str)
		{
			WebPartData webPartData = (WebPartData)this.Provider.ServerResultTable[str];
			return new SearchVirtualServer.VirtualServerResult(webPartData, this.Web);
		}

		// Token: 0x0601CFA7 RID: 118695 RVA: 0x009E9C60 File Offset: 0x009E7E60
		public override WebPart LoadWebPart(SearchResult result)
		{
			StreamReader streamReader = null;
			WebPartImporter webPartImporter = null;
			WebPart importedWebPart;
			try
			{
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						streamReader = new StreamReader(((SearchVirtualServer.VirtualServerResult)result).FilePath, true);
						SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
						Uri uri = (this.ParentToolPane.InCustomToolPane ? new Uri(spwebPartManager.Web.Url) : SPAlternateUrl.ContextUri);
						webPartImporter = WebPartImporter.Import(spwebPartManager, new XmlTextReader(streamReader)
						{
							DtdProcessing = DtdProcessing.Prohibit
						}, true, uri, this.Web);
					}
				}
				catch (FileNotFoundException)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("WebpartGoneInGallery"));
				}
				catch (SPException ex)
				{
					throw new WebPartPageUserException(ex.Message);
				}
				catch (WebPartPageUserException)
				{
					throw;
				}
				catch (Exception)
				{
					return null;
				}
				if (webPartImporter.ImportedWebPart is ListViewWebPart)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("CannotImportListViewWebPart"));
				}
				importedWebPart = webPartImporter.ImportedWebPart;
			}
			catch (WebPartPageUserException)
			{
				throw;
			}
			finally
			{
				if (streamReader != null)
				{
					streamReader.Close();
				}
			}
			return importedWebPart;
		}

		// Token: 0x0601CFA8 RID: 118696 RVA: 0x009E9DA8 File Offset: 0x009E7FA8
		protected override void LoadResultsFromViewState()
		{
			if (this.ViewState["sr"] == null)
			{
				return;
			}
			if (base.Browse)
			{
				this.BrowseWebParts(10, base.FirstResultIndex);
				return;
			}
			this.FindWebParts(base.Keywords, 10, base.FirstResultIndex);
		}

		// Token: 0x040181D3 RID: 98771
		internal const string WPCATALOG_PATH = "wpcatalog";

		// Token: 0x040181D4 RID: 98772
		private VirtualServerWebPartDataProvider __provider;

		// Token: 0x040181D5 RID: 98773
		private SPWeb _web;

		// Token: 0x02002ECF RID: 11983
		internal class VirtualServerResult : SearchResult
		{
			// Token: 0x170095ED RID: 38381
			// (get) Token: 0x0601CFA9 RID: 118697 RVA: 0x009E9DF5 File Offset: 0x009E7FF5
			// (set) Token: 0x0601CFAA RID: 118698 RVA: 0x009E9DFD File Offset: 0x009E7FFD
			public string FilePath
			{
				get
				{
					return this._filePath;
				}
				set
				{
					this._filePath = value;
				}
			}

			// Token: 0x0601CFAB RID: 118699 RVA: 0x009E9E08 File Offset: 0x009E8008
			public VirtualServerResult(WebPartData webPartData, SPWeb web)
			{
				this.FilePath = webPartData.FilePath;
				base.Title = (string.IsNullOrEmpty(webPartData.Title) ? webPartData.FileName : webPartData.Title);
				base.Description = (string.IsNullOrEmpty(webPartData.Description) ? WebPartPageResource.GetString("NoWebPartDescriptionToolTip") : webPartData.Description);
				if (webPartData.PartImageLink != null && webPartData.PartImageLink.Length > 0)
				{
					base.PartImageLink = webPartData.PartImageLink;
				}
				base.PartImageLink = Utility.ReplaceClassResourcePathTokens(base.PartImageLink, webPartData.Assembly, webPartData.TypeName);
				this._resultType = SearchResultType.VirtualServerPart;
			}

			// Token: 0x0601CFAC RID: 118700 RVA: 0x009E9EB4 File Offset: 0x009E80B4
			public override string Serialize()
			{
				return this.FilePath;
			}

			// Token: 0x040181D6 RID: 98774
			private string _filePath;
		}
	}
}
