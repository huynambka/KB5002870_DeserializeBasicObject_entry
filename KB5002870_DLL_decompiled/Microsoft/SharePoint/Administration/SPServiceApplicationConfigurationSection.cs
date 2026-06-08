using System;
using System.Configuration;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPServiceApplicationConfigurationSection : ConfigurationSection
{
	internal const string DefaultName = "serviceApplications";

	internal const string DefaultPath = "microsoft.sharepoint/serviceApplications";

	private const string ServiceApplicationIdKey = "applicationId";

	private static readonly ConfigurationPropertyCollection s_Properties;

	private static readonly ConfigurationProperty s_ServiceApplicationIdProperty;

	protected override ConfigurationPropertyCollection Properties => s_Properties;

	[ConfigurationProperty("applicationId", DefaultValue = "00000000-0000-0000-0000-000000000000")]
	public Guid ApplicationId
	{
		get
		{
			object obj = base[s_ServiceApplicationIdProperty];
			if (!(obj is Guid))
			{
				return Guid.Empty;
			}
			return (Guid)obj;
		}
		set
		{
			base[s_ServiceApplicationIdProperty] = value;
		}
	}

	static SPServiceApplicationConfigurationSection()
	{
		s_Properties = new ConfigurationPropertyCollection();
		s_ServiceApplicationIdProperty = new ConfigurationProperty("applicationId", typeof(Guid), Guid.Empty, ConfigurationPropertyOptions.None);
		s_Properties.Add(s_ServiceApplicationIdProperty);
	}
}
