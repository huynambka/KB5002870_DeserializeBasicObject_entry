using System;
using System.IO;
using System.Runtime.Remoting;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataAdapterCheckSizeStream : Stream
{
	private Stream _innerStream;

	private long _currentLocation;

	private int _maxResponseSizeInKbs;

	private string _adapterName;

	private bool _isQuery;

	private WebServiceHelper.ExecWebRequestExceptionState _state;

	public override bool CanRead => _innerStream.CanRead;

	public override bool CanSeek => _innerStream.CanSeek;

	public override bool CanTimeout => _innerStream.CanTimeout;

	public override bool CanWrite => _innerStream.CanWrite;

	public override long Length => _innerStream.Length;

	public override long Position
	{
		get
		{
			return _innerStream.Position;
		}
		set
		{
			_innerStream.Position = value;
			_currentLocation = value;
			CheckResponseSizeThrowExceptionAndSendEvent();
		}
	}

	public override int ReadTimeout
	{
		get
		{
			return _innerStream.ReadTimeout;
		}
		set
		{
			_innerStream.ReadTimeout = value;
		}
	}

	public override int WriteTimeout
	{
		get
		{
			return _innerStream.WriteTimeout;
		}
		set
		{
			_innerStream.WriteTimeout = value;
		}
	}

	internal long Size => _currentLocation;

	internal DataAdapterCheckSizeStream(Stream innerStream, DataAdapter adapter)
		: this(innerStream, adapter.Name, adapter.Kind == DataAdapterKind.Query)
	{
	}

	internal DataAdapterCheckSizeStream(Stream innerStream, string adapterName, bool isQuery)
	{
		_innerStream = innerStream;
		_maxResponseSizeInKbs = DataAdapterUtil.GetAdminOMMaxResponseSize();
		_adapterName = adapterName;
		_isQuery = isQuery;
	}

	internal DataAdapterCheckSizeStream(Stream innerStream, string adapterName, bool isQuery, WebServiceHelper.ExecWebRequestExceptionState state)
		: this(innerStream, adapterName, isQuery)
	{
		_state = state;
	}

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		return _innerStream.BeginRead(buffer, offset, count, callback, state);
	}

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		return _innerStream.BeginWrite(buffer, offset, count, callback, state);
	}

	public override void Close()
	{
		try
		{
			_innerStream.Close();
		}
		finally
		{
			base.Close();
		}
	}

	public override ObjRef CreateObjRef(Type requestedType)
	{
		return _innerStream.CreateObjRef(requestedType);
	}

	public new void Dispose()
	{
		try
		{
			_innerStream.Dispose();
		}
		finally
		{
			base.Dispose();
		}
	}

	public override int EndRead(IAsyncResult asyncResult)
	{
		return _innerStream.EndRead(asyncResult);
	}

	public override void EndWrite(IAsyncResult asyncResult)
	{
		_innerStream.EndWrite(asyncResult);
	}

	public override bool Equals(object obj)
	{
		if (obj != this)
		{
			return _innerStream.Equals(obj);
		}
		return true;
	}

	public new static bool Equals(object objA, object objB)
	{
		if (objA != objB)
		{
			return objA.Equals(objB);
		}
		return true;
	}

	public override void Flush()
	{
		_innerStream.Flush();
	}

	public override int GetHashCode()
	{
		return _innerStream.GetHashCode();
	}

	public new object GetLifetimeService()
	{
		return _innerStream.GetLifetimeService();
	}

	public new Type GetType()
	{
		return _innerStream.GetType();
	}

	public override object InitializeLifetimeService()
	{
		return _innerStream.InitializeLifetimeService();
	}

	public new static bool ReferenceEquals(object objA, object objB)
	{
		return objA == objB;
	}

	public override string ToString()
	{
		return _innerStream.ToString();
	}

	public override void SetLength(long value)
	{
		_innerStream.SetLength(value);
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		int num = _innerStream.Read(buffer, offset, count);
		_currentLocation += num;
		CheckResponseSizeThrowExceptionAndSendEvent();
		return num;
	}

	public override int ReadByte()
	{
		int num = _innerStream.ReadByte();
		if (num != -1)
		{
			_currentLocation++;
			CheckResponseSizeThrowExceptionAndSendEvent();
		}
		return num;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		_currentLocation = _innerStream.Seek(offset, origin);
		CheckResponseSizeThrowExceptionAndSendEvent();
		return _currentLocation;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		_innerStream.Write(buffer, offset, count);
		_currentLocation += count;
		CheckResponseSizeThrowExceptionAndSendEvent();
	}

	public override void WriteByte(byte value)
	{
		_innerStream.WriteByte(value);
		_currentLocation++;
		CheckResponseSizeThrowExceptionAndSendEvent();
	}

	private void CheckResponseSizeThrowExceptionAndSendEvent()
	{
		long num = (long)_maxResponseSizeInKbs * 1000L;
		if (_currentLocation >= num)
		{
			if (_state != null)
			{
				_state.ExternalWebServiceFailure = true;
			}
			throw DataAdapterUtil.CreateResponseSizeExceptionAndSendEvent(_adapterName, _maxResponseSizeInKbs, _isQuery);
		}
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && _innerStream != null)
			{
				_innerStream.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}
}
