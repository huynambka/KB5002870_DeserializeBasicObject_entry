using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class SearchVirtualServer : SearchResultTable
{
	internal class VirtualServerResult : SearchResult
	{
		private string _filePath;

		public string FilePath
		{
			get
			{
				return _filePath;
			}
			set
			{
				_filePath = value;
			}
		}

		public VirtualServerResult(WebPartData webPartData, SPWeb web)
		{
			FilePath = webPartData.FilePath;
			base.Title = (string.IsNullOrEmpty(webPartData.Title) ? webPartData.FileName : webPartData.Title);
			base.Description = (string.IsNullOrEmpty(webPartData.Description) ? WebPartPageResource.GetString("NoWebPartDescriptionToolTip") : webPartData.Description);
			if (webPartData.PartImageLink != null && webPartData.PartImageLink.Length > 0)
			{
				base.PartImageLink = webPartData.PartImageLink;
			}
			base.PartImageLink = Utility.ReplaceClassResourcePathTokens(base.PartImageLink, webPartData.Assembly, webPartData.TypeName);
			_resultType = SearchResultType.VirtualServerPart;
		}

		public override string Serialize()
		{
			return FilePath;
		}
	}

	internal const string WPCATALOG_PATH = "wpcatalog";

	private VirtualServerWebPartDataProvider __provider;

	private SPWeb _web;

	private SPWeb Web => _web;

	private VirtualServerWebPartDataProvider Provider => __provider;

	private Hashtable ServerResultTable
	{
		get
		{
			if (Provider == null)
			{
				return null;
			}
			return Provider.ServerResultTable;
		}
	}

	private Hashtable WebpartListForWebCulture
	{
		get
		{
			if (Provider == null)
			{
				return null;
			}
			return Provider.WebpartListForWebCulture;
		}
	}

	public SearchVirtualServer(SPWeb web)
	{
		_web = web;
		__provider = new VirtualServerWebPartDataProvider(Web);
	}

	public override int BrowseWebParts(int maxResults, int startAt)
	{
		if (maxResults > 0)
		{
			EnsureChildControls();
			ArrayList arrayList = new ArrayList();
			base.FirstResultIndex = startAt;
			base.Browse = true;
			if (ServerResultTable != null && WebpartListForWebCulture != null)
			{
				foreach (WebPartData value in WebpartListForWebCulture.Values)
				{
					arrayList.Add(new VirtualServerResult(value, Web));
				}
			}
			arrayList.Sort();
			base.MoreResults = startAt + maxResults < arrayList.Count;
			int count = arrayList.Count;
			if (maxResults > 0)
			{
				arrayList = arrayList.GetRange(startAt, Math.Min(maxResults, arrayList.Count - startAt));
				SetResults((SearchResult[])arrayList.ToArray(typeof(SearchResult)));
			}
			return count;
		}
		return WebpartListForWebCulture.Count;
	}

	public override int FindWebParts(string qryString, int maxResults, int startAt)
	{
		if (maxResults > 0)
		{
			EnsureChildControls();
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
		if (array != null && ServerResultTable != null && WebpartListForWebCulture != null)
		{
			foreach (WebPartData value in WebpartListForWebCulture.Values)
			{
				string text = ((value.Title == null) ? null : value.Title.ToUpper(currentUICulture));
				string text2 = ((value.Description == null) ? null : value.Description.ToUpper(currentUICulture));
				bool flag = false;
				VirtualServerResult virtualServerResult = null;
				string[] array2 = array;
				foreach (string text3 in array2)
				{
					if (string.IsNullOrEmpty(text3))
					{
						continue;
					}
					int num = SearchText(text, text3);
					int num2 = SearchText(text2, text3);
					int num3 = num * 12 + num2 * 10;
					if (num3 > 0)
					{
						if (!flag)
						{
							virtualServerResult = new VirtualServerResult(value, Web);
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
		arrayList.Sort();
		base.MoreResults = startAt + maxResults < arrayList.Count;
		int count = arrayList.Count;
		if (maxResults > 0)
		{
			arrayList = arrayList.GetRange(startAt, Math.Min(maxResults, arrayList.Count - startAt));
			SetResults((SearchResult[])arrayList.ToArray(typeof(SearchResult)));
		}
		return count;
	}

	protected override SearchResult CreateResult(string str)
	{
		WebPartData webPartData = (WebPartData)Provider.ServerResultTable[str];
		return new VirtualServerResult(webPartData, Web);
	}

	public override System.Web.UI.WebControls.WebParts.WebPart LoadWebPart(SearchResult result)
	{
		StreamReader streamReader = null;
		WebPartImporter webPartImporter = null;
		try
		{
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					streamReader = new StreamReader(((VirtualServerResult)result).FilePath, detectEncodingFromByteOrderMarks: true);
					SPWebPartManager sPWebPartManager = WebPartManager.GetCurrentWebPartManager(Page) as SPWebPartManager;
					Uri webPartPageUri = (ParentToolPane.InCustomToolPane ? new Uri(sPWebPartManager.Web.Url) : SPAlternateUrl.ContextUri);
					XmlTextReader xmlTextReader = new XmlTextReader(streamReader);
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					webPartImporter = WebPartImporter.Import(sPWebPartManager, xmlTextReader, clearConnections: true, webPartPageUri, Web);
				}
			}
			catch (FileNotFoundException)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("WebpartGoneInGallery"));
			}
			catch (SPException ex2)
			{
				throw new WebPartPageUserException(ex2.Message);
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
			return webPartImporter.ImportedWebPart;
		}
		catch (WebPartPageUserException)
		{
			throw;
		}
		finally
		{
			streamReader?.Close();
		}
	}

	protected override void LoadResultsFromViewState()
	{
		if (ViewState["sr"] != null)
		{
			if (base.Browse)
			{
				BrowseWebParts(10, base.FirstResultIndex);
			}
			else
			{
				FindWebParts(base.Keywords, 10, base.FirstResultIndex);
			}
		}
	}
}
