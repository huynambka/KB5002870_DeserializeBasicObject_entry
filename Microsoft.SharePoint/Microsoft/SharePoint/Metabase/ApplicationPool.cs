using System;
using System.Globalization;
using System.Security.Principal;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Metabase
{
	// Token: 0x02002C2A RID: 11306
	internal class ApplicationPool : MetabaseObject
	{
		// Token: 0x0601B426 RID: 111654 RVA: 0x0095E794 File Offset: 0x0095C994
		public ApplicationPool()
		{
		}

		// Token: 0x0601B427 RID: 111655 RVA: 0x0095E79C File Offset: 0x0095C99C
		public ApplicationPool(ApplicationPool applicationPool)
		{
			this.m_ApplicationPool = applicationPool;
		}

		// Token: 0x17008A66 RID: 35430
		// (get) Token: 0x0601B428 RID: 111656 RVA: 0x0095E7AC File Offset: 0x0095C9AC
		// (set) Token: 0x0601B429 RID: 111657 RVA: 0x0095E7D0 File Offset: 0x0095C9D0
		public ApplicationPoolIdentityType IdentityType
		{
			get
			{
				return (ApplicationPoolIdentityType)this.m_ApplicationPool.ProcessModel.IdentityType;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ApplicationPoolIdentityType), value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (ApplicationPoolIdentityType.Undefined != value)
				{
					this.m_ApplicationPool.ProcessModel.SetAttributeValue("IdentityType", (int)value);
					if (ApplicationPoolIdentityType.Configurable != value)
					{
						this.m_ApplicationPool.ProcessModel.GetAttribute("UserName").Delete();
						this.m_ApplicationPool.ProcessModel.GetAttribute("UserPass").Delete();
						return;
					}
				}
				else
				{
					this.m_ApplicationPool.ProcessModel.GetAttribute("IdentityType").Delete();
					this.m_ApplicationPool.ProcessModel.GetAttribute("UserName").Delete();
					this.m_ApplicationPool.ProcessModel.GetAttribute("UserPass").Delete();
				}
			}
		}

		// Token: 0x17008A67 RID: 35431
		// (get) Token: 0x0601B42A RID: 111658 RVA: 0x0095E8A8 File Offset: 0x0095CAA8
		// (set) Token: 0x0601B42B RID: 111659 RVA: 0x0095E958 File Offset: 0x0095CB58
		public string UserName
		{
			get
			{
				string text;
				switch (this.m_ApplicationPool.ProcessModel.IdentityType)
				{
				case ProcessModelIdentityType.LocalSystem:
					text = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null).Translate(typeof(NTAccount)).Value;
					break;
				case ProcessModelIdentityType.LocalService:
					text = new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null).Translate(typeof(NTAccount)).Value;
					break;
				case ProcessModelIdentityType.NetworkService:
					text = new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null).Translate(typeof(NTAccount)).Value;
					break;
				case ProcessModelIdentityType.SpecificUser:
					text = this.m_ApplicationPool.ProcessModel.UserName;
					break;
				default:
					text = null;
					break;
				}
				return text;
			}
			set
			{
				if (value == null)
				{
					this.m_ApplicationPool.ProcessModel.GetAttribute("UserName").Delete();
					return;
				}
				SecurityIdentifier securityIdentifier = (SecurityIdentifier)new NTAccount(value).Translate(typeof(SecurityIdentifier));
				if (securityIdentifier.IsWellKnown(WellKnownSidType.LocalSystemSid))
				{
					this.IdentityType = ApplicationPoolIdentityType.LocalSystem;
					return;
				}
				if (securityIdentifier.IsWellKnown(WellKnownSidType.LocalServiceSid))
				{
					this.IdentityType = ApplicationPoolIdentityType.LocalService;
					return;
				}
				if (securityIdentifier.IsWellKnown(WellKnownSidType.NetworkServiceSid))
				{
					this.IdentityType = ApplicationPoolIdentityType.NetworkService;
					return;
				}
				this.m_ApplicationPool.ProcessModel.SetAttributeValue("IdentityType", ApplicationPoolIdentityType.Configurable);
				this.m_ApplicationPool.ProcessModel.SetAttributeValue("UserName", value);
			}
		}

		// Token: 0x17008A68 RID: 35432
		// (get) Token: 0x0601B42C RID: 111660 RVA: 0x0095EA08 File Offset: 0x0095CC08
		// (set) Token: 0x0601B42D RID: 111661 RVA: 0x0095EA1A File Offset: 0x0095CC1A
		public string Password
		{
			get
			{
				return this.m_ApplicationPool.ProcessModel.Password;
			}
			set
			{
				if (value != null)
				{
					this.m_ApplicationPool.ProcessModel.SetAttributeValue("UserPass", value);
					return;
				}
				this.m_ApplicationPool.ProcessModel.GetAttribute("UserPass").Delete();
			}
		}

		// Token: 0x17008A69 RID: 35433
		// (set) Token: 0x0601B42E RID: 111662 RVA: 0x0095EA50 File Offset: 0x0095CC50
		public bool AutoStart
		{
			set
			{
				this.m_ApplicationPool.AutoStart = value;
			}
		}

		// Token: 0x17008A6A RID: 35434
		// (set) Token: 0x0601B42F RID: 111663 RVA: 0x0095EA5E File Offset: 0x0095CC5E
		public TimeSpan IdleTimeout
		{
			set
			{
				this.m_ApplicationPool.ProcessModel.SetAttributeValue("IdleTimeout", value);
			}
		}

		// Token: 0x17008A6B RID: 35435
		// (set) Token: 0x0601B430 RID: 111664 RVA: 0x0095EA7B File Offset: 0x0095CC7B
		public TimeSpan PeriodicRestartTime
		{
			set
			{
				this.m_ApplicationPool.ProcessModel.SetAttributeValue("Time", value.TotalMinutes);
			}
		}

		// Token: 0x17008A6C RID: 35436
		// (set) Token: 0x0601B431 RID: 111665 RVA: 0x0095EAA0 File Offset: 0x0095CCA0
		public DateTime PeriodicRestartSchedule
		{
			set
			{
				ConfigurationElement childElement = this.m_ApplicationPool.GetChildElement("recycling");
				ConfigurationElement childElement2 = childElement.GetChildElement("periodicRestart");
				ConfigurationElementCollection collection = childElement2.GetCollection("schedule");
				collection.Clear();
				if (DateTime.MinValue != value)
				{
					ConfigurationElement configurationElement = collection.CreateElement("add");
					configurationElement["value"] = TimeSpan.Parse(value.ToString("HH:mm", DateTimeFormatInfo.InvariantInfo));
					collection.Add(configurationElement);
				}
			}
		}

		// Token: 0x17008A6D RID: 35437
		// (set) Token: 0x0601B432 RID: 111666 RVA: 0x0095EB24 File Offset: 0x0095CD24
		public int PeriodicRestartPrivateMemory
		{
			set
			{
				if (value < 0)
				{
					this.m_ApplicationPool.Recycling.PeriodicRestart.SetAttributeValue("PrivateMemory", 0);
					return;
				}
				this.m_ApplicationPool.Recycling.PeriodicRestart.SetAttributeValue("PrivateMemory", value);
			}
		}

		// Token: 0x17008A6E RID: 35438
		// (set) Token: 0x0601B433 RID: 111667 RVA: 0x0095EB76 File Offset: 0x0095CD76
		public ApplicationPoolRecycleReason LogEventOnRecycle
		{
			set
			{
				this.m_ApplicationPool.Recycling.SetAttributeValue("LogEventOnRecycle", value);
			}
		}

		// Token: 0x0601B434 RID: 111668 RVA: 0x0095EB93 File Offset: 0x0095CD93
		public void Start()
		{
			this.m_ApplicationPool.Start();
		}

		// Token: 0x0601B435 RID: 111669 RVA: 0x0095EBA1 File Offset: 0x0095CDA1
		public void Stop()
		{
			this.m_ApplicationPool.Stop();
		}

		// Token: 0x0601B436 RID: 111670 RVA: 0x0095EBAF File Offset: 0x0095CDAF
		public void Recycle()
		{
			this.m_ApplicationPool.Recycle();
		}

		// Token: 0x04011F1F RID: 73503
		private const string IdentityTypeProperty = "IdentityType";

		// Token: 0x04011F20 RID: 73504
		private const string UserNameProperty = "UserName";

		// Token: 0x04011F21 RID: 73505
		private const string PasswordProperty = "UserPass";

		// Token: 0x04011F22 RID: 73506
		private const string IdleTimeoutProperty = "IdleTimeout";

		// Token: 0x04011F23 RID: 73507
		private const string PeriodicRestartTimeProperty = "Time";

		// Token: 0x04011F24 RID: 73508
		private const string RecyclingElement = "recycling";

		// Token: 0x04011F25 RID: 73509
		private const string PeriodicRestartElement = "periodicRestart";

		// Token: 0x04011F26 RID: 73510
		private const string PeriodicRestartScheduleProperty = "schedule";

		// Token: 0x04011F27 RID: 73511
		private const string PeriodicRestartPrivateMemoryProperty = "PrivateMemory";

		// Token: 0x04011F28 RID: 73512
		private const string LogEventOnRecycleProperty = "LogEventOnRecycle";

		// Token: 0x04011F29 RID: 73513
		private ApplicationPool m_ApplicationPool;
	}
}
