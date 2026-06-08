using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017B6 RID: 6070
	internal class MultiGeoCopyRestApiClient : RestApiClient
	{
		// Token: 0x17004D8B RID: 19851
		// (get) Token: 0x0600FC5C RID: 64604 RVA: 0x0063618D File Offset: 0x0063438D
		// (set) Token: 0x0600FC5D RID: 64605 RVA: 0x00636195 File Offset: 0x00634395
		public Uri Host { get; set; }

		// Token: 0x17004D8C RID: 19852
		// (get) Token: 0x0600FC5E RID: 64606 RVA: 0x0063619E File Offset: 0x0063439E
		// (set) Token: 0x0600FC5F RID: 64607 RVA: 0x006361A6 File Offset: 0x006343A6
		public string targetWebUrl { get; set; }

		// Token: 0x0600FC60 RID: 64608 RVA: 0x006361B0 File Offset: 0x006343B0
		private static ICredentials GetCredentials(string siteUrl, SPUserToken userToken = null)
		{
			SPSite spsite2;
			ICredentials credentials2;
			using ((userToken == null) ? (spsite2 = new SPSite(siteUrl)) : (spsite2 = new SPSite(siteUrl, userToken)))
			{
				ICredentials credentials = MultiGeoCopyRestApiClient.GetCredentials(spsite2);
				credentials2 = credentials;
			}
			return credentials2;
		}

		// Token: 0x0600FC61 RID: 64609 RVA: 0x00636250 File Offset: 0x00634450
		private static ICredentials GetCredentials(SPSite spSite)
		{
			ICredentials credentials = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (new SPServiceContextScope(SPServiceContext.GetContext(spSite)))
				{
					credentials = SPOAuth2BearerCredentials.Create(SPIdentityContext.Current);
				}
			});
			return credentials;
		}

		// Token: 0x0600FC62 RID: 64610 RVA: 0x00636288 File Offset: 0x00634488
		public MultiGeoCopyRestApiClient(Uri host, Uri local, SPUserToken userToken = null, SPIdentityContext context = null)
		{
			if (host == null)
			{
				throw new ArgumentNullException("host");
			}
			this.Host = new Uri("https://" + host.Host);
			string text = "https://" + local.Host;
			base.Credentials = MultiGeoCopyRestApiClient.GetCredentials(text, userToken);
			base.OnExecutingWebRequest += this.AddAdditionalHeadersForS2SCall;
		}

		// Token: 0x0600FC63 RID: 64611 RVA: 0x006362FC File Offset: 0x006344FC
		private void AddAdditionalHeadersForS2SCall(object sender, RestApiClientWebRequestEventArgs args)
		{
			args.WebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
			args.WebRequest.Headers.Add("client-request-id", ULS.CorrelationGetVisibleID().ToString("D"));
			args.WebRequest.PreAuthenticate = true;
			((HttpWebRequest)args.WebRequest).UserAgent = string.Format(CultureInfo.InvariantCulture, "MultiGeoRestApiCrossFarmClient ({0})", new object[] { SPFarm.Local.BuildVersion });
		}

		// Token: 0x0600FC64 RID: 64612 RVA: 0x00636388 File Offset: 0x00634588
		public void SendMultiGeoCopyRequest(MultiGeoCopyParameters crossFarmCopyJob)
		{
			try
			{
				Uri uri = this.CreateApiUri("MultiGeoCopyJob");
				ULS.SendTraceTag(26071190U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", new object[] { uri });
				using (base.Post<MultiGeoCopyParameters>(uri, crossFarmCopyJob, null, true, null))
				{
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x0600FC65 RID: 64613 RVA: 0x00636400 File Offset: 0x00634600
		public HttpWebResponse SendRESTResquestGetFile(Uri filePathUri, string property = null)
		{
			Uri uri = this.CreateGetFileUri(filePathUri.AbsolutePath, property);
			ULS.SendTraceTag(26071191U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", new object[] { uri });
			return base.Get(uri);
		}

		// Token: 0x0600FC66 RID: 64614 RVA: 0x00636448 File Offset: 0x00634648
		public bool SendRESTResquestGetFileExists(Uri filePathUri)
		{
			Uri uri = this.CreateGetFileUri(filePathUri.AbsolutePath, "Exists");
			ULS.SendTraceTag(26071192U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", new object[] { uri });
			return this.GetRESTResponseValueIfExists(uri);
		}

		// Token: 0x0600FC67 RID: 64615 RVA: 0x00636494 File Offset: 0x00634694
		public bool SendRESTResquestGetFolderExists(Uri folderPathUri)
		{
			Uri uri = this.CreateGetFolderUri(folderPathUri.AbsolutePath, "Exists");
			ULS.SendTraceTag(26071193U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", new object[] { uri });
			return this.GetRESTResponseValueIfExists(uri);
		}

		// Token: 0x0600FC68 RID: 64616 RVA: 0x006364E0 File Offset: 0x006346E0
		public bool GetRESTResponseValueIfExists(Uri uri)
		{
			bool flag;
			using (HttpWebResponse httpWebResponse = base.Get(uri))
			{
				using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
				{
					string text = streamReader.ReadToEnd();
					Dictionary<string, string> dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(text);
					string text2 = dictionary["value"];
					flag = "true".Equals(text2, StringComparison.InvariantCultureIgnoreCase);
				}
			}
			return flag;
		}

		// Token: 0x0600FC69 RID: 64617 RVA: 0x00636560 File Offset: 0x00634760
		public void SendRESTResquestAddFile(Uri destinationUri, string fileName)
		{
			Uri uri = this.CreateAddFileUri(destinationUri.AbsolutePath, fileName);
			ULS.SendTraceTag(26071194U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", new object[] { uri });
			using (base.Post(uri, "Dummy File", null, true, null))
			{
			}
		}

		// Token: 0x0600FC6A RID: 64618 RVA: 0x006365CC File Offset: 0x006347CC
		public void SendRESTResquestDeleteFile(Uri filePathUri)
		{
			Uri uri = this.CreateDeleteFileUri(filePathUri.AbsolutePath);
			ULS.SendTraceTag(26071195U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", new object[] { uri });
			using (base.Post(uri, string.Empty, "DELETE", true, null))
			{
			}
		}

		// Token: 0x0600FC6B RID: 64619 RVA: 0x0063663C File Offset: 0x0063483C
		public void SendRESTResquestRecycleFileWithEtag(Uri filePathUri, string etag)
		{
			Uri uri;
			if (!SPKillSwitch.IsActivated(new Guid("6995614f-feca-462e-b1d3-b6208e492567"), "12/11/2017", "RecycleFileForXGeoMove"))
			{
				uri = this.CreateRecycleFileUri(filePathUri.AbsolutePath, etag);
				ULS.SendTraceTag(26071196U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", new object[] { uri });
				using (base.Post(uri, string.Empty, null, true, null))
				{
					return;
				}
			}
			uri = this.CreateDeleteFileUri(filePathUri.AbsolutePath);
			ULS.SendTraceTag(33855575U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", new object[] { uri });
			using (base.Post(uri, string.Empty, "DELETE", true, etag))
			{
			}
		}

		// Token: 0x0600FC6C RID: 64620 RVA: 0x00636720 File Offset: 0x00634920
		public HttpWebResponse SendRESTResquestGetWebRelativeURL(Uri destinationUri)
		{
			Uri uri = this.CreateGetWebUri(destinationUri.AbsoluteUri);
			ULS.SendTraceTag(26071197U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", new object[] { uri });
			return base.Get(uri, false);
		}

		// Token: 0x0600FC6D RID: 64621 RVA: 0x00636768 File Offset: 0x00634968
		public HttpWebResponse SendRESTResquestGetListFields(Uri webUri, Uri itemUri)
		{
			Uri uri = this.CreateGetFieldsUri(webUri.AbsoluteUri, itemUri.AbsolutePath);
			ULS.SendTraceTag(26071198U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", new object[] { uri });
			return base.Get(uri, false);
		}

		// Token: 0x0600FC6E RID: 64622 RVA: 0x006367B4 File Offset: 0x006349B4
		public HttpWebResponse SendRESTResquestGetSite()
		{
			Uri uri = this.CreateApiUri("");
			ULS.SendTraceTag(26071199U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", new object[] { uri });
			return base.Get(uri);
		}

		// Token: 0x0600FC6F RID: 64623 RVA: 0x006367F8 File Offset: 0x006349F8
		private Uri CreateApiUri(string apiPathAndQuery)
		{
			return new Uri(this.Host, string.Format(CultureInfo.InvariantCulture, "_api/site/{0}", new object[] { apiPathAndQuery }));
		}

		// Token: 0x0600FC70 RID: 64624 RVA: 0x0063682C File Offset: 0x00634A2C
		private Uri CreateGetFolderUri(string folderUriAbsoluatePath, string property = null)
		{
			if (!SPKillSwitch.IsActivated(MultiGeoCopyRestApiClient.UseRelativePathKillSwitch, "12/11/2017", "UseRelativePathKillSwitch"))
			{
				return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetFolderByServerRelativePath(decodedurl={1})/{2}", new object[]
				{
					this.targetWebUrl,
					ODataUtility.EncodeLiteral(folderUriAbsoluatePath),
					property
				}));
			}
			return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetFolderByServerRelativeUrl('{1}')/{2}", new object[] { this.targetWebUrl, folderUriAbsoluatePath, property }));
		}

		// Token: 0x0600FC71 RID: 64625 RVA: 0x006368B0 File Offset: 0x00634AB0
		private Uri CreateGetFileUri(string fileUriAbsoluatePath, string property = null)
		{
			if (!SPKillSwitch.IsActivated(MultiGeoCopyRestApiClient.UseRelativePathKillSwitch, "12/11/2017", "UseRelativePathKillSwitch"))
			{
				return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetFileByServerRelativePath(decodedurl={1})/{2}", new object[]
				{
					this.targetWebUrl,
					ODataUtility.EncodeLiteral(fileUriAbsoluatePath),
					property
				}));
			}
			return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetFileByServerRelativeUrl('{1}')/{2}", new object[] { this.targetWebUrl, fileUriAbsoluatePath, property }));
		}

		// Token: 0x0600FC72 RID: 64626 RVA: 0x00636934 File Offset: 0x00634B34
		private Uri CreateAddFileUri(string folderUriAbsoluatePath, string fileName)
		{
			if (!SPKillSwitch.IsActivated(MultiGeoCopyRestApiClient.UseRelativePathKillSwitch, "12/11/2017", "UseRelativePathKillSwitch"))
			{
				return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetFolderByServerRelativePath(decodedurl={1})/Files/add(url='{2}',overwrite=true)", new object[]
				{
					this.targetWebUrl,
					ODataUtility.EncodeLiteral(folderUriAbsoluatePath),
					SPHttpUtility.UrlKeyValueEncode(fileName)
				}));
			}
			return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetFolderByServerRelativeUrl('{1}')/Files/add(url='{2}',overwrite=true)", new object[] { this.targetWebUrl, folderUriAbsoluatePath, fileName }));
		}

		// Token: 0x0600FC73 RID: 64627 RVA: 0x006369BC File Offset: 0x00634BBC
		private Uri CreateDeleteFileUri(string fileUriAbsoluatePath)
		{
			if (!SPKillSwitch.IsActivated(MultiGeoCopyRestApiClient.UseRelativePathKillSwitch, "12/11/2017", "UseRelativePathKillSwitch"))
			{
				return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetFileByServerRelativePath(decodedurl={1})", new object[]
				{
					this.targetWebUrl,
					ODataUtility.EncodeLiteral(fileUriAbsoluatePath)
				}));
			}
			return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetFileByServerRelativeUrl('{1}')", new object[] { this.targetWebUrl, fileUriAbsoluatePath }));
		}

		// Token: 0x0600FC74 RID: 64628 RVA: 0x00636A38 File Offset: 0x00634C38
		private Uri CreateRecycleFileUri(string fileUriAbsoluatePath, string etagMatch)
		{
			return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetFileByServerRelativePath(decodedurl={1})/RecycleWithETag('{2}')", new object[]
			{
				this.targetWebUrl,
				ODataUtility.EncodeLiteral(fileUriAbsoluatePath),
				SPHttpUtility.UrlKeyValueEncode(etagMatch)
			}));
		}

		// Token: 0x0600FC75 RID: 64629 RVA: 0x00636A7C File Offset: 0x00634C7C
		private Uri CreateGetFieldsUri(string webUriAbsoluateUri, string listUriAbsoluatePath)
		{
			if (!SPKillSwitch.IsActivated(MultiGeoCopyRestApiClient.UseRelativePathKillSwitch, "12/11/2017", "UseRelativePathKillSwitch"))
			{
				return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetListUsingPath(decodedUrl={1})/Fields", new object[]
				{
					webUriAbsoluateUri.TrimEnd(new char[] { '/' }),
					ODataUtility.EncodeLiteral(listUriAbsoluatePath)
				}));
			}
			return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetList('{1}')/Fields", new object[]
			{
				webUriAbsoluateUri.TrimEnd(new char[] { '/' }),
				listUriAbsoluatePath
			}));
		}

		// Token: 0x0600FC76 RID: 64630 RVA: 0x00636B14 File Offset: 0x00634D14
		private Uri CreateGetWebUri(string destinationAbsoluateUri)
		{
			if (!SPKillSwitch.IsActivated(MultiGeoCopyRestApiClient.UseRelativePathKillSwitch, "12/11/2017", "UseRelativePathKillSwitch"))
			{
				return new Uri(this.Host, string.Format(CultureInfo.InvariantCulture, "_api/SP.RemoteWeb(@remoteWeb)/web?@remoteWeb={0}", new object[] { ODataUtility.EncodeLiteral(destinationAbsoluateUri) }));
			}
			return new Uri(this.Host, string.Format(CultureInfo.InvariantCulture, "_api/SP.RemoteWeb(@remoteWeb)/web?@remoteWeb='{0}'", new object[] { destinationAbsoluateUri }));
		}

		// Token: 0x04009B98 RID: 39832
		private const string HeaderFormsBasedAuthAccepted = "X-FORMS_BASED_AUTH_ACCEPTED";

		// Token: 0x04009B99 RID: 39833
		private const string HeaderFalse = "f";

		// Token: 0x04009B9A RID: 39834
		private const string HeaderFormDigest = "X-RequestDigest";

		// Token: 0x04009B9B RID: 39835
		private const string HeaderClientRequestId = "client-request-id";

		// Token: 0x04009B9C RID: 39836
		private static readonly Guid UseRelativePathKillSwitch = new Guid("d9800646-9a0e-4bea-8859-a94139f549da");
	}
}
