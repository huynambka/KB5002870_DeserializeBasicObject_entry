using System;
using System.Threading;

namespace AbsBlobStore;

public class RequestConditions
{
	internal static readonly Guid UseAccountSASKillSwitch = new Guid("3b41c285-1871-4c16-9a89-dfb922ec2702");

	public CompressionInfo.CompressionType CompressionType;

	public bool RecompressionJob;

	public uint CompressionLevel;

	public int MaxDuration;

	public bool EnableAutoBackoff;

	public bool EnableWriteVerification;

	public bool GetReadBlobInfoOnly;

	public DeleteVerificationLevel DeleteVerificationLevel;

	public bool DisableCapacityWeightedWrites;

	public bool UseSiteKeyData;

	private int _maxConcurrentHttpOperations = 150;

	private int _maxConcurrentBlobOperations = 100;

	private TimeSpan _oneSideMissingBlobFixCutOffDuration = TimeSpan.FromMinutes(-10.0);

	private int _nearContainerReadDelayMilliseconds;

	private int _farContainerReadDelayMilliseconds = 100;

	internal CancellationToken MaxDurationToken;

	public int MaxConcurrentHttpOperations
	{
		get
		{
			return _maxConcurrentHttpOperations;
		}
		set
		{
			if (value < 5 || value > 500)
			{
				throw new ArgumentOutOfRangeException("MaxConcurrentHttpOperations", value, "MaxConcurrentHttpOperations should be between 5 and 500");
			}
			_maxConcurrentHttpOperations = value;
		}
	}

	public int MaxConcurrentBlobOperations
	{
		get
		{
			return _maxConcurrentBlobOperations;
		}
		set
		{
			if (value < 10 || value > 500)
			{
				throw new ArgumentOutOfRangeException("MaxConcurrentBlobOperations", value, "MaxConcurrentBlobOperations should be between 10 and 500");
			}
			_maxConcurrentBlobOperations = value;
		}
	}

	internal TimeSpan OneSideMissingBlobFixCutOffDuration
	{
		get
		{
			return _oneSideMissingBlobFixCutOffDuration;
		}
		set
		{
			_oneSideMissingBlobFixCutOffDuration = value;
		}
	}

	public int NearContainerReadDelayMilliseconds
	{
		get
		{
			return _nearContainerReadDelayMilliseconds;
		}
		set
		{
			if (value < 0 || value > 1000)
			{
				throw new ArgumentOutOfRangeException("NearContainerReadDelayMilliseconds", value, "NearContainerReadDelayMilliseconds should be between 0 and 1000");
			}
			_nearContainerReadDelayMilliseconds = value;
		}
	}

	public int FarContainerReadDelayMilliseconds
	{
		get
		{
			return _farContainerReadDelayMilliseconds;
		}
		set
		{
			if (value < 0 || value > 1000)
			{
				throw new ArgumentOutOfRangeException("FarContainerReadDelayMilliseconds", value, "FarContainerReadDelayMilliseconds should be between 0 and 1000");
			}
			_farContainerReadDelayMilliseconds = value;
		}
	}

	internal bool TryLoadingAltCredUsingAccountSas { get; set; }

	public string AltCredTouchSourceLocator { get; set; }

	public ValidateBlobsFixMode NonLocalBlobAccessMode { get; set; }

	public bool UseSpeculativeBlobNotFoundForValidation { get; set; }

	public bool DeleteUploadedBlobOnFailure { get; set; }

	public bool UseBlobCache { get; set; }

	public RequestConditions(int maxDuration = int.MaxValue, bool enableAutoBackoff = false, bool enableWriteVerification = true, bool getReadBlobInfoOnly = false, DeleteVerificationLevel deleteVerificationLevel = DeleteVerificationLevel.Full, bool disableCapacityWeightedWrites = false, CompressionInfo.CompressionType compressionType = CompressionInfo.CompressionType.None, uint compressionLevel = 0u)
	{
		MaxDuration = maxDuration;
		EnableAutoBackoff = enableAutoBackoff;
		EnableWriteVerification = enableWriteVerification;
		GetReadBlobInfoOnly = getReadBlobInfoOnly;
		DeleteVerificationLevel = deleteVerificationLevel;
		DisableCapacityWeightedWrites = disableCapacityWeightedWrites;
		CompressionType = compressionType;
		CompressionLevel = compressionLevel;
		DeleteUploadedBlobOnFailure = false;
		TryLoadingAltCredUsingAccountSas = !HostServices.Singleton.IsKillSwitchActivated(UseAccountSASKillSwitch, "3/28/2018", "SNAP_Abs_TryUsingAccountSAS");
		NonLocalBlobAccessMode = ValidateBlobsFixMode.DownloadAndUploadBlobsToSameContainerIndex;
		UseBlobCache = false;
		UseSpeculativeBlobNotFoundForValidation = true;
	}
}
