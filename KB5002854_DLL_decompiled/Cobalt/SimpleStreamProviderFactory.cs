using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;

namespace Cobalt;

public class SimpleStreamProviderFactory
{
	private class SimpleStreamProvider : IStreamProvider
	{
		private readonly SimpleStreamProviderFactory _parentFactory;

		private readonly Stream _stream;

		private bool _streamReleased;

		public bool IsStreamReleased => _streamReleased;

		public SimpleStreamProvider(SimpleStreamProviderFactory parentFactory, Stream stream)
		{
			_parentFactory = parentFactory;
			_stream = stream;
			_streamReleased = false;
		}

		public Stream GetStream()
		{
			return _stream;
		}

		public void ReleaseStream(Stream stream)
		{
			stream.Dispose();
			_streamReleased = true;
			_parentFactory.TryDisposeEscrow();
			if (_parentFactory.AllowDisposalEscrowToBeDisposed)
			{
				Log.WriteTag(36487184u, ComponentId.HttpRequestHandling, Log.Level.Info, "MTOM encoded stream was released after cobalt execution.");
			}
		}
	}

	private readonly DisposalEscrow _disposalEscrow;

	private readonly List<SimpleStreamProvider> _streamProviders;

	public bool AreAllStreamsReleased => _streamProviders.All((SimpleStreamProvider simpleStreamProvider) => simpleStreamProvider.IsStreamReleased);

	public bool AllowDisposalEscrowToBeDisposed { get; set; }

	public SimpleStreamProviderFactory(DisposalEscrow disposalEscrow)
	{
		_disposalEscrow = disposalEscrow;
		_streamProviders = new List<SimpleStreamProvider>();
		AllowDisposalEscrowToBeDisposed = false;
	}

	public IStreamProvider CreateNewStreamProvider(Stream stream)
	{
		SimpleStreamProvider simpleStreamProvider = new SimpleStreamProvider(this, stream);
		_streamProviders.Add(simpleStreamProvider);
		return simpleStreamProvider;
	}

	public void TryDisposeEscrow()
	{
		if (AllowDisposalEscrowToBeDisposed && AreAllStreamsReleased)
		{
			_disposalEscrow.Dispose();
		}
	}
}
