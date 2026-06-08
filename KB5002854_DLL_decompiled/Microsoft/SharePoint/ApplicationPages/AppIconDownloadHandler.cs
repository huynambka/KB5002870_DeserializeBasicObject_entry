using System;
using System.Globalization;
using System.IO;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class AppIconDownloadHandler : IHttpHandler
{
	private const string KeyInstanceId = "InstanceId";

	private const string KeyFingerprint = "Fingerprint";

	private const string IsTenantAppParameterName = "TenantApp";

	public bool IsReusable => true;

	public void ProcessRequest(HttpContext context)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "AppIconDownloadHandler: ProcessRequest"));
			try
			{
				SPWeb web = SPContext.Current.Web;
				string value = SPRequestParameterUtility.GetValue<string>(context.Request, "Fingerprint");
				bool flag = SPRequestParameterUtility.QueryStringEquals(context.Request, "TenantApp", "1", StringComparison.OrdinalIgnoreCase);
				Guid value2 = SPRequestParameterUtility.GetValue<Guid?>(context.Request, "InstanceId").Value;
				byte[] array = Convert.FromBase64String(value);
				if (array.Length != 64)
				{
					ULS.SendTraceTag(2110017u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppDeployment, (ULSTraceLevel)20, "AppIconDownloadHandler: ProcessRequest: Fingerprint incorrect length");
					throw new InvalidOperationException();
				}
				IconFormat val2 = (IconFormat)0;
				using (Stream stream = SPAppCatalog.GetAppInstanceIconStream(web, value2, array, flag, ref val2))
				{
					ULS.SendTraceTag(6112281u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppDeployment, (ULSTraceLevel)50, "Writing Icon information to the context output stream");
					Stream outputStream = context.Response.OutputStream;
					stream.CopyTo(outputStream);
				}
				context.Response.ContentType = SPAppCatalog.GetMimeTypeforIconFormat(val2);
				context.Response.Cache.SetExpires(DateTime.Now.AddYears(1));
				context.Response.Cache.SetCacheability(HttpCacheability.Public);
				context.Response.Cache.SetValidUntilExpires(validUntilExpires: false);
				context.Response.Flush();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2110018u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppDeployment, (ULSTraceLevel)20, "AppIconDownloadHandler: ProcessRequest: Exception encountered: " + ex.ToString());
			throw;
		}
	}

	private void WriteIconToStream(HttpContext context, Guid instanceId, SPWeb web, byte[] fingerprint, out IconFormat format)
	{
		using Stream stream = SPAppCatalog.GetAppIcon(instanceId, web, fingerprint, ref format);
		Stream outputStream = context.Response.OutputStream;
		stream.CopyTo(outputStream);
	}
}
