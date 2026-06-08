using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.InfoPath.Server.Controls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class FormServerAttachments : ProcessRequestPageBase, IHttpHandler, IRequiresCultureInfo
{
	internal const string ActionQueryString = "dl";

	internal const string CanaryQueryString = "can";

	internal const string FormIdQueryString = "fid";

	internal const string KeyQueryString = "key";

	internal const string SolutionIdQueryString = "sid";

	bool IHttpHandler.IsReusable => true;

	public bool RequiresCultureInfo
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	protected internal override void ProcessRequestInternal(HttpContext context)
	{
		try
		{
			if (FileDownload(context))
			{
				return;
			}
			if (context != null && context.Request != null && context.Request.Url != null)
			{
				ULS.SendTraceTag(1831874677u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "A client requested to page FormServerAttachments is invalid url: {0}", context.Request.Url.ToString());
			}
		}
		catch (Exception ex)
		{
			string text = "";
			if (context != null && context.Request != null)
			{
				text = context.Request.RawUrl;
			}
			ULS.ShipAssertTag(1831874678u, ULSCat.msoulscat_formservices_runtime, !(ex is InfoPathException), "Unhandled exception thrown while handling request to FormServerAttachments for {0}", text);
			if (!(ex is ArgumentOutOfRangeException))
			{
				throw;
			}
		}
		context.Response.Clear();
		context.Response.Cache.SetExpires(DateTime.Now.AddSeconds(1.0));
		context.Response.StatusCode = 400;
	}

	private static bool FileDownload(HttpContext context)
	{
		string text = context.Request.QueryString["fid"];
		string text2 = context.Request.QueryString["sid"];
		string value = context.Request.QueryString["key"];
		string strA = context.Request.QueryString["dl"];
		int fileSize = 0;
		string fileName = string.Empty;
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(value) || (string.Compare(strA, "fa", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(strA, "ip", StringComparison.OrdinalIgnoreCase) != 0))
		{
			ULS.SendTraceTag(1831874679u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Invalid request incorrect or missing query strings: {0}", context.Request.Url.ToString());
			return false;
		}
		using (new GlobalStorageContext(text))
		{
			try
			{
				SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
				Solution solutionById = SolutionCache.GetSolutionById(val, new SolutionIdentity(text2));
				if (Canary.VerifyCanaryFromCookie(context, val, solutionById))
				{
					context.Response.Clear();
					context.Response.Cache.SetExpires(DateTime.Now.AddDays(2.0));
					using BinaryWriter fileDataStream = new BinaryWriter(context.Response.OutputStream);
					Base64DataStorage.Base64DataItem item = null;
					StreamUtils.DeserializeObjectsFromString(value, delegate(EnhancedBinaryReader binaryReader)
					{
						item = new Base64DataStorage.Base64DataItem(binaryReader);
						DocumentChildState.StateInfo stateInfo = new DocumentChildState.StateInfo();
						((IBinaryDeserializable)stateInfo).Deserialize(binaryReader);
						StateKey stateKey = StateKey.ParseKey(stateInfo.SerializedKey);
						item.EnsureData(stateKey);
					});
					byte[] dataAsBytes = item.GetDataAsBytes();
					using Stream stream = new MemoryStream(dataAsBytes, writable: false);
					if (string.Compare(strA, "fa", StringComparison.OrdinalIgnoreCase) == 0)
					{
						context.Response.ContentType = "application/octet-stream";
						if (FileAttachment.ReadInfoFromStream(fileDataStream, out fileSize, out fileName, stream))
						{
							FilePathUtils.AddFileDownloadHttpHeader(context, fileName);
							return true;
						}
						return false;
					}
					context.Response.AppendHeader("Content-Disposition", "attachment;filename=\"image\"");
					context.Response.AppendHeader("X-Download-Options", "noopen");
					context.Response.ContentType = ImageUtils.GetContentType(dataAsBytes);
					return InlinePicture.ReadInfoFromStream(fileDataStream, stream);
				}
				ULS.SendTraceTag(1831874680u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Can't verify canary from cookie for FileDownload");
				return false;
			}
			catch (InfoPathException)
			{
				ULS.SendTraceTag(1831874681u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "InfoPathException occurred downloading fileattachment or inline picture");
			}
		}
		return false;
	}

	protected override void Render(HtmlTextWriter writer)
	{
	}
}
