using System;
using System.Globalization;
using System.IO;
using System.Runtime.Remoting;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;

internal class ThottledStream : Stream
{
	private Stream stream;

	private int bytesRead;

	private int throttleLevel;

	private bool throttle;

	public override bool CanRead => stream.CanRead;

	public override bool CanSeek => stream.CanSeek;

	public override bool CanTimeout => stream.CanTimeout;

	public override bool CanWrite => stream.CanWrite;

	public override long Length => stream.Length;

	public override long Position
	{
		get
		{
			return stream.Position;
		}
		set
		{
			stream.Position = value;
		}
	}

	public ThottledStream(Stream stream, ILoadController loadController)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		this.stream = stream;
		throttle = loadController.IsThrottleRuleEnabled((ThrottleScope)2, (ThrottleType)2);
		if (throttle)
		{
			throttleLevel = loadController.GetThrottleRuleDefault((ThrottleScope)2, (ThrottleType)2);
		}
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		int num = stream.Read(buffer, offset, count);
		bytesRead += num;
		if (throttle && bytesRead > throttleLevel)
		{
			ULS.SendTraceTag(1651079223u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Web service response throttled. Maximum amount of data that can be read through Webservice system utility is '{0}' bytes. Response from webservice contains data more than '{0}' bytes.", throttleLevel);
			bool flag = false;
			string format = (SPGlobal.IsSPO ? Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingWebserviceResponseForSPO") : Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingWebserviceResponse"));
			throw new ExceededLimitException(string.Format(CultureInfo.CurrentCulture, format, new object[1] { throttleLevel }));
		}
		return num;
	}

	public override int ReadByte()
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		int num = stream.ReadByte();
		if (num != -1)
		{
			bytesRead++;
		}
		if (throttle && bytesRead > throttleLevel)
		{
			ULS.SendTraceTag(1651079224u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Web service response throttled. Maximum amount of data that can be read through Webservice system utility is '{0}' bytes. Response from webservice contains data more than '{0}' bytes.", throttleLevel);
			bool flag = false;
			string format = (SPGlobal.IsSPO ? Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingWebserviceResponseForSPO") : Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingWebserviceResponse"));
			throw new ExceededLimitException(string.Format(CultureInfo.CurrentCulture, format, new object[1] { throttleLevel }));
		}
		return num;
	}

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		return stream.BeginRead(buffer, offset, count, callback, state);
	}

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		return stream.BeginWrite(buffer, offset, count, callback, state);
	}

	public override void Close()
	{
		base.Close();
		stream.Close();
	}

	public override ObjRef CreateObjRef(Type requestedType)
	{
		return stream.CreateObjRef(requestedType);
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
	}

	public override int EndRead(IAsyncResult asyncResult)
	{
		return stream.EndRead(asyncResult);
	}

	public override void EndWrite(IAsyncResult asyncResult)
	{
		stream.EndWrite(asyncResult);
	}

	public override bool Equals(object obj)
	{
		return stream.Equals(obj);
	}

	public override void Flush()
	{
		stream.Flush();
	}

	public override int GetHashCode()
	{
		return stream.GetHashCode();
	}

	public override object InitializeLifetimeService()
	{
		return stream.InitializeLifetimeService();
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return stream.Seek(offset, origin);
	}

	public override void SetLength(long value)
	{
		stream.SetLength(value);
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		stream.Write(buffer, offset, count);
	}
}
