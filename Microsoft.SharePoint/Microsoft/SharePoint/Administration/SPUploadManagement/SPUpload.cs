using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.SPUploadManagement
{
	// Token: 0x020002C3 RID: 707
	internal class SPUpload
	{
		// Token: 0x06002335 RID: 9013 RVA: 0x001E7F3C File Offset: 0x001E613C
		internal SPUpload()
		{
			this.userAgent = "SharePointClientLogging";
		}

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06002336 RID: 9014 RVA: 0x001E7F4F File Offset: 0x001E614F
		// (set) Token: 0x06002337 RID: 9015 RVA: 0x001E7F57 File Offset: 0x001E6157
		internal Uri EndPointUri
		{
			get
			{
				return this.endPointUri;
			}
			set
			{
				this.endPointUri = value;
			}
		}

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06002338 RID: 9016 RVA: 0x001E7F60 File Offset: 0x001E6160
		// (set) Token: 0x06002339 RID: 9017 RVA: 0x001E7F68 File Offset: 0x001E6168
		internal string UserAgent
		{
			get
			{
				return this.userAgent;
			}
			set
			{
				this.userAgent = value;
			}
		}

		// Token: 0x0600233A RID: 9018 RVA: 0x001E7F74 File Offset: 0x001E6174
		internal bool SendUploadEngagementsToEndPoint(List<string> upLoadStrings)
		{
			if (this.EndPointUri == null)
			{
				return false;
			}
			bool flag = true;
			int i = 0;
			string text = string.Empty;
			while (i < 3)
			{
				try
				{
					foreach (string text2 in upLoadStrings)
					{
						text = text2;
						if (string.IsNullOrEmpty(text))
						{
							break;
						}
						HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(this.EndPointUri);
						httpWebRequest.Method = "POST";
						httpWebRequest.Timeout = 10000;
						byte[] bytes = Encoding.UTF8.GetBytes(text);
						httpWebRequest.ContentLength = (long)bytes.Length;
						httpWebRequest.ContentType = "application/json";
						Version version = ((SPFarm.Local != null) ? SPFarm.Local.BuildVersion : null);
						httpWebRequest.UserAgent = string.Format(CultureInfo.InvariantCulture, "{0}/{1} (SharePointVersion = {2}; ProcessStartUTC = {3:yyyy-MM-ddTHH:mm:ssZ})", new object[]
						{
							this.userAgent,
							base.GetType().Assembly.GetName().Version,
							version,
							DateTime.UtcNow
						});
						Stream requestStream = httpWebRequest.GetRequestStream();
						using (requestStream)
						{
							requestStream.Write(bytes, 0, bytes.Length);
							requestStream.Flush();
						}
						using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
						{
							if (httpWebResponse.StatusCode != HttpStatusCode.OK)
							{
								throw new WebException("Failed to upload the client log");
							}
							ULS.SendTraceTag(20553932U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Medium, "Successful uploading the client logs: {0}", new object[] { text });
						}
					}
					break;
				}
				catch (WebException ex)
				{
					i++;
					ULS.SendExceptionTag(20553933U, ULSCat.msoulscat_WSS_ODL, ex, "Exception while uploading logs, retry count: {0}", new object[] { i });
					if (i == 3)
					{
						ULS.SendExceptionTag(20553934U, ULSCat.msoulscat_WSS_ODL, ex, "Send client logs failed: {0}", new object[] { text });
						flag = false;
						break;
					}
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(20553935U, ULSCat.msoulscat_WSS_ODL, ex2, "Send client logs failed: {0}", new object[] { text });
					flag = false;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0400178C RID: 6028
		private Uri endPointUri;

		// Token: 0x0400178D RID: 6029
		private string userAgent;
	}
}
