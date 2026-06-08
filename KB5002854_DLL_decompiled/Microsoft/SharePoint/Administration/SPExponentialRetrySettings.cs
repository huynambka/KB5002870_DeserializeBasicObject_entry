using System;
using System.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
internal class SPExponentialRetrySettings : SPAutoSerializingObject
{
	private const float c_defaultexponentialBackoffBase = 2f;

	private const int c_defaultmaxRetryInterval = 604800;

	[Persisted]
	private float m_exponentialBackoffBase;

	[Persisted]
	private int m_maxRetryInterval;

	private SPPersistedObject m_persistedObject;

	private object thisLock = new object();

	private int m_maxRetryTimes;

	private Random m_rand;

	public float ExponentialBackoffBase
	{
		get
		{
			return m_exponentialBackoffBase;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			try
			{
				if (value <= 1f || value * (float)MaxRetryInterval > 2.1474836E+09f)
				{
					throw new ArgumentOutOfRangeException();
				}
			}
			catch (OverflowException)
			{
				throw new ArgumentOutOfRangeException();
			}
			m_exponentialBackoffBase = value;
			SetMaxRetryTimes();
		}
	}

	public int MaxRetryInterval
	{
		get
		{
			return m_maxRetryInterval;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			try
			{
				if (value <= 1 || ExponentialBackoffBase * (float)value > 2.1474836E+09f)
				{
					throw new ArgumentOutOfRangeException();
				}
			}
			catch (OverflowException)
			{
				throw new ArgumentOutOfRangeException();
			}
			m_maxRetryInterval = value;
			SetMaxRetryTimes();
		}
	}

	public SPExponentialRetrySettings()
	{
		m_rand = new Random();
	}

	private SPExponentialRetrySettings(SPPersistedObject persistedObject, float exponentialBackoffBase, int maxRetryInterval)
		: this()
	{
		m_persistedObject = persistedObject;
		m_exponentialBackoffBase = exponentialBackoffBase;
		m_maxRetryInterval = maxRetryInterval;
		SetMaxRetryTimes();
	}

	protected override void OnDeserialization()
	{
		m_persistedObject = m_ContainingObject;
		base.OnDeserialization();
		SetMaxRetryTimes();
	}

	public static SPExponentialRetrySettings GetDefault(SPPersistedObject persistedObject)
	{
		return new SPExponentialRetrySettings(persistedObject, 2f, 604800);
	}

	private void AssertCurrentUserIsAdministrator()
	{
		if (!m_persistedObject.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
	}

	public int GetRetryInterval(int retriedTimes)
	{
		using (new SPMonitoredScope("SPExponentialRetrySettings.GetRetryInterval"))
		{
			if (retriedTimes < 0)
			{
				return 0;
			}
			if (retriedTimes >= m_maxRetryTimes)
			{
				return MaxRetryInterval;
			}
			int num = Convert.ToInt32(Math.Pow(ExponentialBackoffBase, retriedTimes));
			int maxValue = Convert.ToInt32((float)num * ExponentialBackoffBase);
			int val;
			lock (thisLock)
			{
				val = m_rand.Next(num, maxValue);
			}
			return Math.Min(val, MaxRetryInterval);
		}
	}

	internal void SetMaxRetryTimes()
	{
		m_maxRetryTimes = (int)Math.Log(MaxRetryInterval, ExponentialBackoffBase);
	}
}
