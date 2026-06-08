using System;
using System.Globalization;
using System.Security.Principal;
using Microsoft.Web.Administration;

namespace Microsoft.Office.Server.Metabase;

internal class ApplicationPool : MetabaseObject
{
	private const string IdentityTypeProperty = "IdentityType";

	private const string UserNameProperty = "UserName";

	private const string PasswordProperty = "UserPass";

	private const string IdleTimeoutProperty = "IdleTimeout";

	private const string PeriodicRestartTimeProperty = "Time";

	private const string RecyclingElement = "recycling";

	private const string PeriodicRestartElement = "periodicRestart";

	private const string PeriodicRestartScheduleProperty = "schedule";

	private const string PeriodicRestartPrivateMemoryProperty = "PrivateMemory";

	private const string LogEventOnRecycleProperty = "LogEventOnRecycle";

	private ApplicationPool m_ApplicationPool;

	public ApplicationPoolIdentityType IdentityType
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected I4, but got Unknown
			ProcessModelIdentityType identityType = m_ApplicationPool.ProcessModel.IdentityType;
			return (ApplicationPoolIdentityType)identityType;
		}
		set
		{
			if (!Enum.IsDefined(typeof(ApplicationPoolIdentityType), value))
			{
				throw new ArgumentOutOfRangeException("value");
			}
			if (ApplicationPoolIdentityType.Undefined != value)
			{
				((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("IdentityType", (object)(int)value);
				if (ApplicationPoolIdentityType.Configurable != value)
				{
					((ConfigurationElement)m_ApplicationPool.ProcessModel).GetAttribute("UserName").Delete();
					((ConfigurationElement)m_ApplicationPool.ProcessModel).GetAttribute("UserPass").Delete();
				}
			}
			else
			{
				((ConfigurationElement)m_ApplicationPool.ProcessModel).GetAttribute("IdentityType").Delete();
				((ConfigurationElement)m_ApplicationPool.ProcessModel).GetAttribute("UserName").Delete();
				((ConfigurationElement)m_ApplicationPool.ProcessModel).GetAttribute("UserPass").Delete();
			}
		}
	}

	public string UserName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Expected I4, but got Unknown
			string text = null;
			ProcessModelIdentityType identityType = m_ApplicationPool.ProcessModel.IdentityType;
			return (ApplicationPoolIdentityType)(int)identityType switch
			{
				ApplicationPoolIdentityType.LocalSystem => new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null).Translate(typeof(NTAccount)).Value, 
				ApplicationPoolIdentityType.LocalService => new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null).Translate(typeof(NTAccount)).Value, 
				ApplicationPoolIdentityType.NetworkService => new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null).Translate(typeof(NTAccount)).Value, 
				ApplicationPoolIdentityType.Configurable => m_ApplicationPool.ProcessModel.UserName, 
				_ => null, 
			};
		}
		set
		{
			if (value != null)
			{
				SecurityIdentifier securityIdentifier = (SecurityIdentifier)new NTAccount(value).Translate(typeof(SecurityIdentifier));
				if (securityIdentifier.IsWellKnown(WellKnownSidType.LocalSystemSid))
				{
					IdentityType = ApplicationPoolIdentityType.LocalSystem;
					return;
				}
				if (securityIdentifier.IsWellKnown(WellKnownSidType.LocalServiceSid))
				{
					IdentityType = ApplicationPoolIdentityType.LocalService;
					return;
				}
				if (securityIdentifier.IsWellKnown(WellKnownSidType.NetworkServiceSid))
				{
					IdentityType = ApplicationPoolIdentityType.NetworkService;
					return;
				}
				((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("IdentityType", (object)ApplicationPoolIdentityType.Configurable);
				((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("UserName", (object)value);
			}
			else
			{
				((ConfigurationElement)m_ApplicationPool.ProcessModel).GetAttribute("UserName").Delete();
			}
		}
	}

	public string Password
	{
		get
		{
			return m_ApplicationPool.ProcessModel.Password;
		}
		set
		{
			if (value != null)
			{
				((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("UserPass", (object)value);
			}
			else
			{
				((ConfigurationElement)m_ApplicationPool.ProcessModel).GetAttribute("UserPass").Delete();
			}
		}
	}

	public bool AutoStart
	{
		set
		{
			m_ApplicationPool.AutoStart = value;
		}
	}

	public TimeSpan IdleTimeout
	{
		set
		{
			((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("IdleTimeout", (object)value);
		}
	}

	public TimeSpan PeriodicRestartTime
	{
		set
		{
			((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("Time", (object)value.TotalMinutes);
		}
	}

	public DateTime PeriodicRestartSchedule
	{
		set
		{
			ConfigurationElement childElement = ((ConfigurationElement)m_ApplicationPool).GetChildElement("recycling");
			ConfigurationElement childElement2 = childElement.GetChildElement("periodicRestart");
			ConfigurationElementCollection collection = childElement2.GetCollection("schedule");
			((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Clear();
			if (DateTime.MinValue != value)
			{
				ConfigurationElement val = ((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).CreateElement("add");
				val["value"] = TimeSpan.Parse(value.ToString("HH:mm", DateTimeFormatInfo.InvariantInfo));
				((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Add(val);
			}
		}
	}

	public int PeriodicRestartPrivateMemory
	{
		set
		{
			if (value < 0)
			{
				((ConfigurationElement)m_ApplicationPool.Recycling.PeriodicRestart).SetAttributeValue("PrivateMemory", (object)0);
			}
			else
			{
				((ConfigurationElement)m_ApplicationPool.Recycling.PeriodicRestart).SetAttributeValue("PrivateMemory", (object)value);
			}
		}
	}

	public ApplicationPoolRecycleReason LogEventOnRecycle
	{
		set
		{
			((ConfigurationElement)m_ApplicationPool.Recycling).SetAttributeValue("LogEventOnRecycle", (object)value);
		}
	}

	public ApplicationPool()
	{
	}

	public ApplicationPool(ApplicationPool applicationPool)
	{
		m_ApplicationPool = applicationPool;
	}

	public void Start()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		m_ApplicationPool.Start();
	}

	public void Stop()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		m_ApplicationPool.Stop();
	}

	public void Recycle()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		m_ApplicationPool.Recycle();
	}
}
