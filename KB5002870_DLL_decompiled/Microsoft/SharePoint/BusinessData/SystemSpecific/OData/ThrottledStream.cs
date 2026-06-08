using System;
using System.Globalization;
using System.IO;
using System.Runtime.Remoting;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal class ThrottledStream : Stream
{
	private Stream stream;

	private int bytesRead;

	private int throttleLevel;

	private bool throttle;

	private ODataOperation operation;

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

	public ThrottledStream(Stream stream, int maxResponseSize, ODataOperation operation)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		this.stream = stream;
		throttle = maxResponseSize > 0;
		if (throttle)
		{
			throttleLevel = maxResponseSize;
		}
		this.operation = operation;
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		int num = stream.Read(buffer, offset, count);
		bytesRead += num;
		ValidateBytesRead(bytesRead);
		return num;
	}

	public override int ReadByte()
	{
		int num = stream.ReadByte();
		if (num != -1)
		{
			bytesRead++;
		}
		ValidateBytesRead(bytesRead);
		return num;
	}

	private void ValidateBytesRead(int nrBytesRead)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		if (throttle && nrBytesRead > throttleLevel)
		{
			ULS.SendTraceTag(647495u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "OData service response throttled. Maximum amount of data that can be read through OData Service system utility is '{0}' bytes. Response from OData Service contains data more than '{0}' bytes.", throttleLevel);
			string text = string.Empty;
			if (operation == ODataOperation.Metadata)
			{
				text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("BCSApplicationProxy_MaxMetadataSizeExceededError"), new object[1] { throttleLevel });
			}
			else if (operation == ODataOperation.Service)
			{
				text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingODataResponse"), new object[1] { throttleLevel });
			}
			throw new ExceededLimitException(text);
		}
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
