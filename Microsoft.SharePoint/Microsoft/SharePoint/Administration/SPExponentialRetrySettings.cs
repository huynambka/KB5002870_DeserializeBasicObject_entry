using System;
using System.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A25 RID: 2597
	[Serializable]
	internal class SPExponentialRetrySettings : SPAutoSerializingObject
	{
		// Token: 0x06006C9C RID: 27804 RVA: 0x0032F0A1 File Offset: 0x0032D2A1
		public SPExponentialRetrySettings()
		{
			this.m_rand = new Random();
		}

		// Token: 0x06006C9D RID: 27805 RVA: 0x0032F0BF File Offset: 0x0032D2BF
		private SPExponentialRetrySettings(SPPersistedObject persistedObject, float exponentialBackoffBase, int maxRetryInterval)
			: this()
		{
			this.m_persistedObject = persistedObject;
			this.m_exponentialBackoffBase = exponentialBackoffBase;
			this.m_maxRetryInterval = maxRetryInterval;
			this.SetMaxRetryTimes();
		}

		// Token: 0x06006C9E RID: 27806 RVA: 0x0032F0E2 File Offset: 0x0032D2E2
		protected override void OnDeserialization()
		{
			this.m_persistedObject = this.m_ContainingObject;
			base.OnDeserialization();
			this.SetMaxRetryTimes();
		}

		// Token: 0x17001ECC RID: 7884
		// (get) Token: 0x06006C9F RID: 27807 RVA: 0x0032F0FC File Offset: 0x0032D2FC
		// (set) Token: 0x06006CA0 RID: 27808 RVA: 0x0032F104 File Offset: 0x0032D304
		public float ExponentialBackoffBase
		{
			get
			{
				return this.m_exponentialBackoffBase;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				try
				{
					if (value <= 1f || value * (float)this.MaxRetryInterval > 2.1474836E+09f)
					{
						throw new ArgumentOutOfRangeException();
					}
				}
				catch (OverflowException)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.m_exponentialBackoffBase = value;
				this.SetMaxRetryTimes();
			}
		}

		// Token: 0x17001ECD RID: 7885
		// (get) Token: 0x06006CA1 RID: 27809 RVA: 0x0032F15C File Offset: 0x0032D35C
		// (set) Token: 0x06006CA2 RID: 27810 RVA: 0x0032F164 File Offset: 0x0032D364
		public int MaxRetryInterval
		{
			get
			{
				return this.m_maxRetryInterval;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				try
				{
					if (value <= 1 || this.ExponentialBackoffBase * (float)value > 2.1474836E+09f)
					{
						throw new ArgumentOutOfRangeException();
					}
				}
				catch (OverflowException)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.m_maxRetryInterval = value;
				this.SetMaxRetryTimes();
			}
		}

		// Token: 0x06006CA3 RID: 27811 RVA: 0x0032F1B8 File Offset: 0x0032D3B8
		public static SPExponentialRetrySettings GetDefault(SPPersistedObject persistedObject)
		{
			return new SPExponentialRetrySettings(persistedObject, 2f, 604800);
		}

		// Token: 0x06006CA4 RID: 27812 RVA: 0x0032F1CA File Offset: 0x0032D3CA
		private void AssertCurrentUserIsAdministrator()
		{
			if (!this.m_persistedObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
		}

		// Token: 0x06006CA5 RID: 27813 RVA: 0x0032F1F4 File Offset: 0x0032D3F4
		public int GetRetryInterval(int retriedTimes)
		{
			int num;
			using (new SPMonitoredScope("SPExponentialRetrySettings.GetRetryInterval"))
			{
				if (retriedTimes < 0)
				{
					num = 0;
				}
				else if (retriedTimes >= this.m_maxRetryTimes)
				{
					num = this.MaxRetryInterval;
				}
				else
				{
					int num2 = Convert.ToInt32(Math.Pow((double)this.ExponentialBackoffBase, (double)retriedTimes));
					int num3 = Convert.ToInt32((float)num2 * this.ExponentialBackoffBase);
					int num4;
					lock (this.thisLock)
					{
						num4 = this.m_rand.Next(num2, num3);
					}
					num = Math.Min(num4, this.MaxRetryInterval);
				}
			}
			return num;
		}

		// Token: 0x06006CA6 RID: 27814 RVA: 0x0032F2B4 File Offset: 0x0032D4B4
		internal void SetMaxRetryTimes()
		{
			this.m_maxRetryTimes = (int)Math.Log((double)this.MaxRetryInterval, (double)this.ExponentialBackoffBase);
		}

		// Token: 0x04003FB3 RID: 16307
		private const float c_defaultexponentialBackoffBase = 2f;

		// Token: 0x04003FB4 RID: 16308
		private const int c_defaultmaxRetryInterval = 604800;

		// Token: 0x04003FB5 RID: 16309
		[Persisted]
		private float m_exponentialBackoffBase;

		// Token: 0x04003FB6 RID: 16310
		[Persisted]
		private int m_maxRetryInterval;

		// Token: 0x04003FB7 RID: 16311
		private SPPersistedObject m_persistedObject;

		// Token: 0x04003FB8 RID: 16312
		private object thisLock = new object();

		// Token: 0x04003FB9 RID: 16313
		private int m_maxRetryTimes;

		// Token: 0x04003FBA RID: 16314
		private Random m_rand;
	}
}
