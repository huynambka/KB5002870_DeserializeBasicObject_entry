using System;
using Microsoft.Win32;

namespace BihConsumerInterop;

internal class BihConsumerRetail : IDisposable
{
	public const string BihNamedObjectPrefixForOffice = "Global\\Office";

	public const string BihRegistryEntryGateForOffice = "SOFTWARE\\Microsoft\\Office\\15.0\\BIH";

	private string context;

	private string componentName;

	private string globalObjectPrefixName;

	private volatile bool isInitialized;

	private volatile bool hasInitializeFailed;

	private object consumer;

	private object lockObject = new object();

	private int instanceId = 1;

	public BihConsumerRetail()
		: this("", "OfficeComponent", "Global\\Office")
	{
	}

	public BihConsumerRetail(string context, string componentName)
		: this(context, componentName, "Global\\Office")
	{
	}

	public BihConsumerRetail(string context, string componentName, string globalObjectPrefixName)
	{
		this.context = context;
		this.componentName = componentName;
		this.globalObjectPrefixName = globalObjectPrefixName;
	}

	protected bool Init()
	{
		if (!NeedsInitialization())
		{
			return isInitialized;
		}
		try
		{
			return InitUnsafe();
		}
		catch (Exception)
		{
			hasInitializeFailed = true;
			return false;
		}
	}

	private bool InitUnsafe()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		lock (lockObject)
		{
			if (isInitialized || hasInitializeFailed)
			{
				return isInitialized;
			}
			BIHConsumerClass val = null;
			try
			{
				val = new BIHConsumerClass();
				val.CustomInit(context, componentName, globalObjectPrefixName);
				consumer = val;
				isInitialized = true;
			}
			catch (Exception)
			{
				if (val != null)
				{
					try
					{
						val.Clean_Up();
					}
					catch
					{
					}
				}
				hasInitializeFailed = true;
				return false;
			}
		}
		return true;
	}

	protected bool NeedsInitialization()
	{
		if (isInitialized || hasInitializeFailed)
		{
			return false;
		}
		try
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office\\15.0\\BIH");
			if (registryKey == null || registryKey.GetValueKind("Enabled") != RegistryValueKind.DWord || 1 != (int)registryKey.GetValue("Enabled", 0))
			{
				hasInitializeFailed = true;
				return false;
			}
			return true;
		}
		catch (Exception)
		{
			hasInitializeFailed = true;
			return false;
		}
	}

	public virtual void Reset()
	{
		if (isInitialized)
		{
			lock (lockObject)
			{
				if (isInitialized)
				{
					object obj = consumer;
					((BIHConsumerClass)((obj is BIHConsumerClass) ? obj : null)).Clean_Up();
					consumer = null;
					isInitialized = false;
				}
			}
		}
		hasInitializeFailed = false;
	}

	public virtual void Dispose()
	{
		if (consumer != null)
		{
			Reset();
		}
	}

	public virtual void Behave(string pointId)
	{
		BehaveAndGetData(pointId);
	}

	public virtual BehaviorPointData BehaveAndGetData(string pointId)
	{
		if (!Init())
		{
			return null;
		}
		return BehaveAndGetDataUnsafe(pointId);
	}

	public virtual void BehaveAndThrow(string pointId, Exception e)
	{
		BehaviorPointData behaviorPointData = BehaveAndGetData(pointId);
		if (behaviorPointData != null && behaviorPointData.AtomicOperation == 0 && behaviorPointData.IntData.HasValue && behaviorPointData.IntData.Value != 0)
		{
			throw e;
		}
	}

	public virtual void BehaveAndThrow(string pointId, Exception[] exceptions)
	{
		BehaviorPointData behaviorPointData = BehaveAndGetData(pointId);
		if (behaviorPointData != null && behaviorPointData.AtomicOperation == 0 && behaviorPointData.IntData.HasValue && behaviorPointData.IntData.Value > 0 && behaviorPointData.IntData.Value <= exceptions.Length)
		{
			throw exceptions[behaviorPointData.IntData.Value - 1];
		}
	}

	private BehaviorPointData BehaveAndGetDataUnsafe(string pointId)
	{
		int atomicOperation = 0;
		string stringData = null;
		int intData = 0;
		int boolData = 0;
		float floatData = 0f;
		int isStringSet = 0;
		int isIntSet = 0;
		int isBoolSet = 0;
		int isFloatSet = 0;
		int num = 0;
		object obj = consumer;
		((BIHConsumerClass)((obj is BIHConsumerClass) ? obj : null)).BehaveAndGetDataForInterop(instanceId, pointId, ref atomicOperation, ref intData, ref stringData, ref boolData, ref floatData, ref isIntSet, ref isStringSet, ref isBoolSet, ref isFloatSet, ref num);
		if (num != 0)
		{
			return null;
		}
		return new BehaviorPointData(atomicOperation, intData, stringData, boolData, floatData, isIntSet, isStringSet, isBoolSet, isFloatSet);
	}
}
