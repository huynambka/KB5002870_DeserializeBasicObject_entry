using System;
using System.IO;

namespace Microsoft.Office.Web.Common.SmartStream;

public class SmartStreamDisposer : IDisposable
{
	private readonly ISmartStreamContainer _container;

	private readonly string _name;

	private bool _fDisposed;

	public SmartStreamDisposer(string name, Stream stream, ISmartStreamContainer container)
		: this(name, container)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		_container.AddSmartStream(name, stream);
	}

	public SmartStreamDisposer(string name, ISmartStreamContainer container)
	{
		if (container == null)
		{
			throw new ArgumentNullException("container");
		}
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentException("name");
		}
		_container = container;
		_name = name;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_fDisposed)
		{
			_container.RemoveSmartStream(_name);
			_fDisposed = true;
		}
	}

	~SmartStreamDisposer()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
