using System;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public sealed class Context : IDisposable
{
	private const int MaxNumberOfGuids = 1024;

	private bool _allowHostServicesToBeReplaced;

	private readonly bool _allowDispose;

	public static Context Current => PushContext.Current;

	public static Context Global { get; private set; }

	public HostServices HostServices { get; private set; }

	public GuidInternTable GuidInternTable { get; private set; }

	public ExtendedGuid.Allocator ExtendedGuidAllocator { get; private set; }

	public BytesAllocator BytesAllocator { get; private set; }

	public bool IsSynchronized { get; private set; }

	public static Context CreateInstance(bool synchronize = false, HostServices hostServices = null)
	{
		return new Context(synchronize, hostServices, allowHostServicesToBeReplaced: false, allowDispose: true);
	}

	public void SetHostServices(HostServices hostServices, bool allowOverwrite = false)
	{
		if (hostServices == null)
		{
			throw new ArgumentNullException("hostServices");
		}
		if (!object.ReferenceEquals(HostServices, hostServices))
		{
			if (!_allowHostServicesToBeReplaced && !allowOverwrite)
			{
				throw new InvalidOperationException("HostServices can only be set once on the global context");
			}
			HostServices = hostServices;
			_allowHostServicesToBeReplaced = false;
			BytesAllocator.Dispose();
			BytesAllocator = new BytesAllocator(HostServices.MemoryBudgetInBytesForTemporaryBufferAllocations, HostServices.AlwaysInMemoryThresholdForTemporaryBufferAllocations, HostServices.SizeThresholdForTrackingTemporaryBufferAllocations, HostServices.FolderForTemporaryBufferAllocations, tryDeleteFolderOnDispose: false, ComponentId.TemporaryBufferBytes, HostServices.CreateFileStreamForTemporaryBufferAllocation, !_allowDispose);
		}
	}

	public void Dispose()
	{
		if (!_allowDispose)
		{
			throw new InvalidOperationException("The global context cannot be disposed");
		}
		BytesAllocator.Dispose();
	}

	static Context()
	{
		Global = new Context(synchronize: true, HostServices.Default, allowHostServicesToBeReplaced: true, allowDispose: false);
	}

	private Context(bool synchronize, HostServices hostServices, bool allowHostServicesToBeReplaced, bool allowDispose)
	{
		IsSynchronized = synchronize;
		_allowHostServicesToBeReplaced = allowHostServicesToBeReplaced;
		_allowDispose = allowDispose;
		HostServices = hostServices ?? HostServices.Default;
		GuidInternTable = new GuidInternTable(synchronize, 1024);
		ExtendedGuidAllocator = new ExtendedGuid.Allocator(synchronize);
		BytesAllocator = new BytesAllocator(HostServices.MemoryBudgetInBytesForTemporaryBufferAllocations, HostServices.AlwaysInMemoryThresholdForTemporaryBufferAllocations, HostServices.SizeThresholdForTrackingTemporaryBufferAllocations, HostServices.FolderForTemporaryBufferAllocations, tryDeleteFolderOnDispose: false, ComponentId.TemporaryBufferBytes, HostServices.CreateFileStreamForTemporaryBufferAllocation, !_allowDispose);
	}
}
