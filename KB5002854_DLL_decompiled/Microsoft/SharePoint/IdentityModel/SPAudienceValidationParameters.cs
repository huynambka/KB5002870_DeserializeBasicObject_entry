using System;

namespace Microsoft.SharePoint.IdentityModel;

internal class SPAudienceValidationParameters
{
	private string m_ApplicationId;

	private Guid? m_GuidApplicationId;

	public Uri AudienceUri { get; set; }

	public string TenantId { get; set; }

	public string ApplicationId
	{
		get
		{
			return m_ApplicationId;
		}
		set
		{
			Guid result;
			if (string.IsNullOrWhiteSpace(value))
			{
				m_ApplicationId = null;
				m_GuidApplicationId = null;
			}
			else if (!Guid.TryParse(value, out result))
			{
				m_ApplicationId = value;
				m_GuidApplicationId = null;
			}
			else
			{
				m_ApplicationId = value;
				m_GuidApplicationId = result;
			}
		}
	}

	public Guid? GuidApplicationId
	{
		get
		{
			return m_GuidApplicationId;
		}
		set
		{
			if (!value.HasValue || value == Guid.Empty)
			{
				m_GuidApplicationId = null;
				m_ApplicationId = null;
			}
			else
			{
				m_GuidApplicationId = value;
				m_ApplicationId = value.Value.ToString("D");
			}
		}
	}
}
