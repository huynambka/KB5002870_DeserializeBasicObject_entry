using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.ServiceModel;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Management;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Services.Clustering;
using Microsoft.Ceres.SearchCore.Services.FileTransfer;
using Microsoft.Ceres.SearchCore.Services.Seeding;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;

namespace Microsoft.Ceres.SearchCore.Seeding;

[ServiceBehavior(InstanceContextMode = InstanceContextMode.Single, IncludeExceptionDetailInFaults = true)]
internal sealed class SeedingManagementAgent : AbstractManagementAgent<ISeedingManagementAgent>, ISeedingManagementAgent
{
	private readonly SeedingService seedingService;

	private readonly SeedReceiver liveSeedReceiver;

	private readonly ISeedIo seedIo;

	private readonly IFileTransferSender fileTransferSender;

	private readonly string myEndpoint;

	private readonly string indexSystemName;

	private static readonly ReadOnlyCollection<Type> handledTypes = new ReadOnlyCollection<Type>(new List<Type>
	{
		typeof(ArgumentException),
		typeof(ArgumentNullException),
		typeof(InvalidOperationException),
		typeof(BackupRestoreSeedingException)
	});

	public SeedingManagementAgent(SeedingService seedingService, SeedReceiver liveSeedReceiver, IFileTransferSender fileTransferSender, ISeedIo seedIo, string indexSystem, string name, string host, int port)
		: base("SeedingAgent-" + indexSystem + "/" + name)
	{
		indexSystemName = indexSystem;
		this.seedingService = seedingService;
		this.liveSeedReceiver = liveSeedReceiver;
		this.seedIo = seedIo;
		this.fileTransferSender = fileTransferSender;
		myEndpoint = host + "/" + port + "/" + indexSystem + "/" + name + "@@v" + 1;
	}

	public string GetSeedingEndPoint()
	{
		return myEndpoint;
	}

	public string SeedToEndPoint(string endpoint)
	{
		return SeedToEndPointWithReason(endpoint, null);
	}

	public string SeedToEndPointWithReason(string endpoint, FailureCode reason)
	{
		return WrapCall(() => seedingService.Seed("SPECIAL:" + myEndpoint, CreateSeedTarget(endpoint), reason).ToString(CultureInfo.InvariantCulture));
	}

	public string LiveSeedToEndPointWithReason(string endpoint, FailureCode reason)
	{
		return WrapCall(() => seedingService.Seed("SPECIAL:" + myEndpoint, CreateSeedTarget(endpoint, isLiveSeeding: true), reason).ToString(CultureInfo.InvariantCulture));
	}

	public string GetCurrentLiveSeedSource()
	{
		return WrapCall(() => liveSeedReceiver.GetCurrentSeedSource());
	}

	public string BeginFirstPhaseBackup(string directory)
	{
		return WrapCall(() => seedingService.Backup((ISeedTarget)(object)new BackupDirectoryTarget(seedIo.CreateWindowsPath(Path.Combine(directory, indexSystemName)), indexSystemName, validateTransfers: false, seedIo)).ToString(CultureInfo.InvariantCulture));
	}

	public string BeginSecondPhaseBackup(string handle)
	{
		return WrapCall(() => seedingService.BackupSecondPhase(int.Parse(handle, CultureInfo.InvariantCulture)).ToString(CultureInfo.InvariantCulture));
	}

	public void Wait(string handle)
	{
		WrapCall(delegate
		{
			seedingService.Wait(int.Parse(handle, CultureInfo.InvariantCulture), TimeSpan.MaxValue);
		});
	}

	public string BeginRestore(string directory, bool allowMove)
	{
		return WrapCall(() => seedingService.Restore((ISeedSource)(object)new BackupDirectorySource(seedIo.CreateWindowsPath(directory).Combine(indexSystemName), allowMove, validateTransfer: false, indexSystemName, seedIo)).ToString(CultureInfo.InvariantCulture));
	}

	public int GetProgress(string handle)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		int handle2;
		try
		{
			handle2 = int.Parse(handle, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			return -2;
		}
		JobStatus val = seedingService.Status(handle2);
		if (val == null)
		{
			return -2;
		}
		if ((int)val.State == 5)
		{
			return -1;
		}
		if ((int)val.State == 4)
		{
			return -3;
		}
		return val.Progress.GetValueOrDefault();
	}

	public void Abort(string handle)
	{
		AbortWithReason(handle, null);
	}

	public void AbortWithReason(string handle, FailureCode reason)
	{
		WrapCall(delegate
		{
			seedingService.Abort(int.Parse(handle, CultureInfo.InvariantCulture), reason);
		});
	}

	public string[] DiskLocations()
	{
		return WrapCall(() => seedingService.DiskLocations());
	}

	private static T WrapCall<T>(Func<T> original)
	{
		try
		{
			return original();
		}
		catch (ThreadAbortException)
		{
			return default(T);
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			HandleException(ex3);
			throw Extensions.PreserveStackTrace(ex3);
		}
	}

	private static void WrapCall(Action original)
	{
		WrapCall(delegate
		{
			original();
			return 0;
		});
	}

	private static void HandleException(Exception e)
	{
		if (handledTypes.Contains(e.GetType()))
		{
			throw new FaultException(string.Format(CultureInfo.InvariantCulture, "Management called failed with {0}: '{1}' at {2}", new object[3]
			{
				e.GetType().FullName,
				e.Message,
				e.StackTrace
			}));
		}
	}

	private ISeedTarget CreateSeedTarget(string endpoint, bool isLiveSeeding = false)
	{
		ParseEndPoint(endpoint, out var indexSystem, out var protocolVersion, out var host, out var port, out var name);
		return (ISeedTarget)(object)WrapCall(() => new FileTransferTarget(fileTransferSender, new ClusterMemberInfo(indexSystem, name, host, port, 0, protocolVersion), seedIo, isLiveSeeding));
	}

	private void ParseEndPoint(string endpoint, out string indexSystem, out int protocolVersion, out string host, out int port, out string seedName)
	{
		string[] array = endpoint.Split('/');
		if (array.Length != 4)
		{
			throw new ArgumentException("Invalid endpoint: " + endpoint, "endpoint");
		}
		host = array[0];
		if (!int.TryParse(array[1], out port))
		{
			throw new ArgumentException("Invalid port: " + array[1], "endpoint");
		}
		indexSystem = array[2];
		string text = array[3];
		int result = 0;
		int num = text.LastIndexOf("@@", StringComparison.Ordinal);
		if (num >= 0)
		{
			if (!int.TryParse(text.Substring(num + 3), out result))
			{
				throw new ArgumentException("Invalid protocol version: " + text.Substring(num + 2), "endpoint");
			}
			text = text.Substring(0, num);
		}
		protocolVersion = result;
		seedName = text;
	}
}
