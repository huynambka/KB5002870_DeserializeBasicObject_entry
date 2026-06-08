using System;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

public sealed class TenantPolicyConfig
{
	public string ComplianceUrl { get; set; }

	public Workload OnPremisesWorkload { get; set; }

	public PolicyRuleErrorAction RuleErrorAction { get; set; }

	public RuleSeverity ProcessingLimitExceededSeverity { get; set; }

	public PolicySenderAddressLocation SenderAddressLocation { get; set; }

	public RuleSeverity DocumentIsUnsupportedSeverity { get; set; }

	public TenantPolicyConfig()
	{
	}

	public TenantPolicyConfig(string storageValue)
	{
		TenantPolicyConfig tenantPolicyConfig = CommonUtility.StringToObject<TenantPolicyConfig>(storageValue);
		ComplianceUrl = tenantPolicyConfig.ComplianceUrl;
		OnPremisesWorkload = tenantPolicyConfig.OnPremisesWorkload;
	}

	public TenantPolicyConfig(SyncFileContent contentToSave)
	{
		ArgumentValidator.ThrowIfNull("contentToSave", contentToSave);
		ArgumentValidator.ThrowIfCollectionNullOrEmpty("contentToSave.ContentBlobs", contentToSave.ContentBlobs);
		if (contentToSave.ObjectType != ConfigurationObjectType.TenantPolicyConfig)
		{
			throw new ArgumentException("Content to save must be TenantPolicyConfig.");
		}
		try
		{
			XDocument xDocument = XDocument.Parse(contentToSave.ContentBlobs.First());
			if (xDocument.Root == null)
			{
				throw new ArgumentException("No root found in passed-in content xml.");
			}
			XNamespace defaultNamespace = xDocument.Root.GetDefaultNamespace();
			ComplianceUrl = xDocument.Descendants(defaultNamespace + "complianceUrl").First().Attributes("value")
				.First()
				.Value;
			OnPremisesWorkload = (Workload)Enum.Parse(typeof(Workload), xDocument.Descendants(defaultNamespace + "onPremisesWorkload").First().Attributes("value")
				.First()
				.Value);
				RuleErrorAction = (PolicyRuleErrorAction)Enum.Parse(typeof(PolicyRuleErrorAction), xDocument.Descendants(defaultNamespace + "ruleErrorAction").First().Attributes("value")
					.First()
					.Value);
					ProcessingLimitExceededSeverity = (RuleSeverity)Enum.Parse(typeof(RuleSeverity), xDocument.Descendants(defaultNamespace + "processingLimitExceededSeverity").First().Attributes("value")
						.First()
						.Value);
						SenderAddressLocation = (PolicySenderAddressLocation)Enum.Parse(typeof(PolicySenderAddressLocation), xDocument.Descendants(defaultNamespace + "senderAddressLocation").First().Attributes("value")
							.First()
							.Value);
							DocumentIsUnsupportedSeverity = (RuleSeverity)Enum.Parse(typeof(RuleSeverity), xDocument.Descendants(defaultNamespace + "documentIsUnsupportedSeverity").First().Attributes("value")
								.First()
								.Value);
							}
							catch (XmlException innerException)
							{
								throw new SyncAgentTransientException("Could not parse file sync XML for TenantPolicyConfig", innerException);
							}
						}

						public string ObjectToString()
						{
							return CommonUtility.ObjectToString(this);
						}
					}
