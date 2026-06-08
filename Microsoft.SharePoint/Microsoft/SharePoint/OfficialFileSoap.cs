using System;
using System.ComponentModel;
using System.Net;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace Microsoft.SharePoint
{
	// Token: 0x02001552 RID: 5458
	[WebServiceBinding(Name = "RecordsRepositorySoap", Namespace = "http://schemas.microsoft.com/sharepoint/soap/officialfile/")]
	[DesignerCategory("code")]
	internal class OfficialFileSoap : SoapHttpClientProtocol
	{
		// Token: 0x0600DFDE RID: 57310 RVA: 0x0058817C File Offset: 0x0058637C
		public OfficialFileSoap(string url)
		{
			base.Url = url;
		}

		// Token: 0x0600DFDF RID: 57311 RVA: 0x0058818B File Offset: 0x0058638B
		public OfficialFileSoap(Uri uri)
		{
			base.Url = uri.AbsoluteUri;
		}

		// Token: 0x0600DFE0 RID: 57312 RVA: 0x005881A0 File Offset: 0x005863A0
		[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/recordsrepository/SubmitFile", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string SubmitFile([XmlElement(DataType = "base64Binary")] byte[] fileToSubmit, [XmlArrayItem(IsNullable = false)] RecordsRepositoryProperty[] properties, string recordRouting, string sourceUrl, string userName)
		{
			object[] array = base.Invoke("SubmitFile", new object[] { fileToSubmit, properties, recordRouting, sourceUrl, userName });
			return (string)array[0];
		}

		// Token: 0x0600DFE1 RID: 57313 RVA: 0x005881E0 File Offset: 0x005863E0
		public IAsyncResult BeginSubmitFile(byte[] fileToSubmit, RecordsRepositoryProperty[] properties, string recordRouting, string sourceUrl, string userName, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("SubmitFile", new object[] { fileToSubmit, properties, recordRouting, sourceUrl, userName }, callback, asyncState);
		}

		// Token: 0x0600DFE2 RID: 57314 RVA: 0x0058821C File Offset: 0x0058641C
		public string EndSubmitFile(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (string)array[0];
		}

		// Token: 0x17004484 RID: 17540
		// (get) Token: 0x0600DFE3 RID: 57315 RVA: 0x00588239 File Offset: 0x00586439
		public string GetServerInformation
		{
			get
			{
				return this.GetServerInfo();
			}
		}

		// Token: 0x0600DFE4 RID: 57316 RVA: 0x00588244 File Offset: 0x00586444
		[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/recordsrepository/GetServerInfo", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetServerInfo()
		{
			object[] array = base.Invoke("GetServerInfo", new object[0]);
			return (string)array[0];
		}

		// Token: 0x0600DFE5 RID: 57317 RVA: 0x0058826B File Offset: 0x0058646B
		public IAsyncResult BeginGetServerInfo(AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("GetServerInfo", new object[0], callback, asyncState);
		}

		// Token: 0x0600DFE6 RID: 57318 RVA: 0x00588280 File Offset: 0x00586480
		public string EndGetServerInfo(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (string)array[0];
		}

		// Token: 0x0600DFE7 RID: 57319 RVA: 0x005882A0 File Offset: 0x005864A0
		protected override WebRequest GetWebRequest(Uri uri)
		{
			WebRequest webRequest = base.GetWebRequest(uri);
			webRequest.Headers["X-FORMS_BASED_AUTH_ACCEPTED"] = "f";
			return webRequest;
		}
	}
}
