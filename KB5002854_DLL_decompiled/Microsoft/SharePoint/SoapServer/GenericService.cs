using System;
using System.IO;
using System.Web;
using System.Web.Services;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.SoapServer;

public class GenericService : WebService
{
	private IProxyFactory m_Factory;

	private static int MaxStreamLogSize = ((!ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100)) ? 2048 : (MaxStreamLogSize = 60000));

	internal IProxyFactory Factory
	{
		get
		{
			if (m_Factory == null)
			{
				m_Factory = new ProxyFactoryImpl(this);
			}
			return m_Factory;
		}
	}

	internal virtual bool BypassULSLog => false;

	public GenericService()
	{
		InitializeComponent();
		LogSoapMethod();
	}

	private void InitializeComponent()
	{
	}

	private void LogSoapMethod()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		if (BypassULSLog)
		{
			return;
		}
		try
		{
			ULSCat msoulscat_WSS_General = ULSCat.msoulscat_WSS_General;
			ULSTraceLevel val = (ULSTraceLevel)50;
			if (!ULS.ShouldTrace((ULSCatBase)(object)msoulscat_WSS_General, val))
			{
				return;
			}
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return;
			}
			HttpRequest request = current.Request;
			if (request == null)
			{
				return;
			}
			string text = request.Headers["SoapAction"];
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(1717728821u, (ULSCatBase)(object)msoulscat_WSS_General, val, "SoapAction: {0}", new object[1] { text });
			}
			using TextReader textReader = new StreamReader(request.InputStream);
			long position = request.InputStream.Position;
			request.InputStream.Position = 0L;
			int num = (int)Math.Min(MaxStreamLogSize, request.InputStream.Length);
			char[] array = new char[num];
			textReader.Read(array, 0, num);
			request.InputStream.Position = position;
			ULS.SendTraceTag(1717728822u, (ULSCatBase)(object)msoulscat_WSS_General, val, new string(array));
		}
		catch (Exception)
		{
		}
	}

	protected override void Dispose(bool disposing)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			SPSite val = (SPSite)current.Items["HttpHandlerSPSite"];
			if (val != null)
			{
				val.Close();
			}
			SPWeb val2 = (SPWeb)current.Items["HttpHandlerSPWeb"];
			if (val2 != null)
			{
				val2.Close();
			}
		}
	}
}
