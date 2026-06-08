using System;
using System.Collections;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal abstract class TopologyValidatorBase
{
	internal interface ITopologyRule
	{
		bool IsValid { get; }

		void Reset();

		void Evaluate(object value);
	}

	internal sealed class HitcountRule : ITopologyRule
	{
		private int m_Hitcount;

		private int m_Minimum;

		private int m_Maximum;

		public bool IsValid
		{
			get
			{
				if (m_Hitcount >= m_Minimum)
				{
					return m_Hitcount <= m_Maximum;
				}
				return false;
			}
		}

		public HitcountRule(int minimum, int maximum)
		{
			m_Minimum = minimum;
			m_Maximum = maximum;
			m_Hitcount = 0;
		}

		public void Reset()
		{
			m_Hitcount = 0;
		}

		public void Evaluate(object value)
		{
			checked
			{
				if (value != null)
				{
					m_Hitcount += (int)value;
				}
			}
		}
	}

	internal sealed class BooleanRule : ITopologyRule
	{
		private bool m_IsValid;

		private bool m_Expected;

		public bool IsValid => m_IsValid;

		public BooleanRule(bool expected)
		{
			m_Expected = expected;
			m_IsValid = false;
		}

		public void Reset()
		{
			m_IsValid = false;
		}

		public void Evaluate(object value)
		{
			if (value == null)
			{
				m_IsValid = false;
			}
			else
			{
				m_IsValid = (bool)value == m_Expected;
			}
		}
	}

	protected const ValidatedPortalService StandaloneServices = ValidatedPortalService.WebService | ValidatedPortalService.DatabaseService;

	protected const ValidatedPortalService MinifarmServices = ValidatedPortalService.WebService;

	protected const ValidatedPortalService FederatedDeveloperServices = ValidatedPortalService.WebService | ValidatedPortalService.DatabaseService;

	private TopologyClassification m_Classification;

	private Hashtable m_GlobalRules;

	private Hashtable m_ActiveServiceRules;

	private bool m_IsValid;

	public TopologyClassification Classification => m_Classification;

	public bool IsValid => m_IsValid;

	protected TopologyValidatorBase(TopologyClassification classification)
	{
		if (!Enum.IsDefined(typeof(TopologyClassification), classification))
		{
			throw new ArgumentOutOfRangeException("classification");
		}
		m_Classification = classification;
		m_GlobalRules = new Hashtable();
		m_ActiveServiceRules = new Hashtable();
		m_IsValid = false;
	}

	protected void AddRule(GlobalSetting setting, ITopologyRule rule)
	{
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		m_GlobalRules[setting] = rule;
	}

	protected void AddRule(ValidatedPortalService service, ITopologyRule rule)
	{
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		m_ActiveServiceRules[service] = rule;
	}

	public virtual void Validate(TopologySnapshot snapshot)
	{
		if (snapshot == null)
		{
			throw new ArgumentNullException("snapshot");
		}
		bool flag = true;
		foreach (DictionaryEntry globalRule in m_GlobalRules)
		{
			ITopologyRule topologyRule = (ITopologyRule)globalRule.Value;
			if (topologyRule == null)
			{
				flag = false;
				break;
			}
			object value = snapshot.GlobalSettings[(GlobalSetting)globalRule.Key];
			topologyRule.Evaluate(value);
			if (!topologyRule.IsValid)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			foreach (ITopologyRule value2 in m_ActiveServiceRules.Values)
			{
				value2.Reset();
			}
			foreach (DictionaryEntry activeServiceCount in snapshot.ActiveServiceCounts)
			{
				ITopologyRule topologyRule3 = (ITopologyRule)m_ActiveServiceRules[activeServiceCount.Key];
				if (topologyRule3 == null)
				{
					flag = false;
					break;
				}
				topologyRule3.Evaluate(activeServiceCount.Value);
			}
			if (flag)
			{
				foreach (ITopologyRule value3 in m_ActiveServiceRules.Values)
				{
					if (!value3.IsValid)
					{
						flag = false;
						break;
					}
				}
			}
		}
		m_IsValid = flag;
	}
}
