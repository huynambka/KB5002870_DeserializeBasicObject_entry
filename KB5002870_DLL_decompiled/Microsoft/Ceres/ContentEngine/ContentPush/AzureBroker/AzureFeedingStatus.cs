using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

internal sealed class AzureFeedingStatus
{
	internal class AzureFeedingStatusConverter : JavaScriptConverter
	{
		public override IEnumerable<Type> SupportedTypes => new Type[1] { typeof(AzureFeedingStatus) };

		public override object Deserialize(IDictionary<string, object> dictionary, Type type, JavaScriptSerializer serializer)
		{
			throw new NotImplementedException();
		}

		public override IDictionary<string, object> Serialize(object obj, JavaScriptSerializer serializer)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (!(obj is AzureFeedingStatus azureFeedingStatus))
			{
				return null;
			}
			dictionary.Add("target", azureFeedingStatus.Target);
			dictionary.Add("status", Enum.GetName(typeof(StatusType), azureFeedingStatus.Status).ToLowerInvariant());
			if (!string.IsNullOrWhiteSpace(azureFeedingStatus.IndexStatusCode))
			{
				dictionary.Add("indexStatusCode", azureFeedingStatus.IndexStatusCode);
			}
			if (azureFeedingStatus.Status == StatusType.Failure)
			{
				dictionary.Add("failureType", Enum.GetName(typeof(FailureTypeEnum), azureFeedingStatus.FailureType).ToLowerInvariant());
				dictionary.Add("failure", azureFeedingStatus.Failure);
				if (!string.IsNullOrEmpty(azureFeedingStatus.Operator))
				{
					dictionary.Add("operator", azureFeedingStatus.Operator);
				}
			}
			else if (azureFeedingStatus.Status == StatusType.Unsupported)
			{
				dictionary.Add("failure", azureFeedingStatus.Failure);
			}
			if (!string.IsNullOrWhiteSpace(azureFeedingStatus.CustomPayload))
			{
				dictionary.Add("customPayload", azureFeedingStatus.CustomPayload);
			}
			if (azureFeedingStatus.IsModernGroup.HasValue)
			{
				dictionary.Add("isModernGroup", azureFeedingStatus.IsModernGroup);
			}
			if (azureFeedingStatus.NumberOfAttempts > 0)
			{
				dictionary.Add("numberOfAttempts", azureFeedingStatus.NumberOfAttempts);
			}
			if (azureFeedingStatus.SubstrateResponseHeaders != null && azureFeedingStatus.SubstrateResponseHeaders.Count > 0)
			{
				dictionary.Add("substrateResponseHeaders", azureFeedingStatus.SubstrateResponseHeaders);
			}
			if (azureFeedingStatus.MsodsTenantId != default(Guid))
			{
				dictionary.Add("msodsTenantId", azureFeedingStatus.MsodsTenantId);
			}
			if (azureFeedingStatus.SiteCollectionId != default(Guid))
			{
				dictionary.Add("siteCollectionId", azureFeedingStatus.SiteCollectionId);
			}
			if (!string.IsNullOrWhiteSpace(azureFeedingStatus.SiteCollectionUrl))
			{
				dictionary.Add("siteCollectionUrl", azureFeedingStatus.SiteCollectionUrl);
			}
			return dictionary;
		}
	}

	public enum StatusType
	{
		OK,
		Failure,
		Renew,
		Throttled,
		Unsupported
	}

	public enum FailureTypeEnum
	{
		Transient,
		Permanent,
		Throttled
	}

	public string Target { get; set; }

	public StatusType Status { get; set; }

	public string IndexStatusCode { get; set; }

	public FailureTypeEnum FailureType { get; set; }

	public string Failure { get; set; }

	public string Operator { get; set; }

	public DateTime RetryAfter { get; set; }

	public string CustomPayload { get; set; }

	public bool? IsModernGroup { get; set; }

	public TimeSpan ThrottleBackoff { get; set; }

	public int NumberOfAttempts { get; set; }

	public Dictionary<string, string> SubstrateResponseHeaders { get; set; }

	public Guid MsodsTenantId { get; set; }

	public Guid SiteCollectionId { get; set; }

	public string SiteCollectionUrl { get; set; }

	private AzureFeedingStatus(string systemIdentifier, uint indexSystemOrdinal, StatusType status, string indexStatusCode = null, FailureTypeEnum? failureType = null, string failure = null, string sourceOperator = null)
	{
		Target = systemIdentifier + ":" + indexSystemOrdinal;
		Status = status;
		IndexStatusCode = indexStatusCode;
		if (Status != StatusType.OK)
		{
			FailureType = failureType ?? FailureTypeEnum.Transient;
			Failure = failure;
			Operator = sourceOperator;
		}
	}

	public static AzureFeedingStatus OK(string systemIdentifier, uint indexSystemOrdinal, string indexStatusCode = null)
	{
		return new AzureFeedingStatus(systemIdentifier, indexSystemOrdinal, StatusType.OK, indexStatusCode);
	}

	public static AzureFeedingStatus Renew(string systemIdentifier, uint indexSystemOrdinal)
	{
		return new AzureFeedingStatus(systemIdentifier, indexSystemOrdinal, StatusType.Renew);
	}

	public static AzureFeedingStatus Throttled(string systemIdentifier, uint indexSystemOrdinal, string description = null, TimeSpan throttleBackoff = default(TimeSpan), string indexStatusCode = null)
	{
		AzureFeedingStatus azureFeedingStatus = new AzureFeedingStatus(systemIdentifier, indexSystemOrdinal, StatusType.Throttled, indexStatusCode, null, description);
		azureFeedingStatus.ThrottleBackoff = throttleBackoff;
		return azureFeedingStatus;
	}

	public static AzureFeedingStatus Unsupported(string systemIdentifier, uint indexSystemOrdinal, string description, string indexStatusCode = null)
	{
		return new AzureFeedingStatus(systemIdentifier, indexSystemOrdinal, StatusType.Unsupported, indexStatusCode, null, description);
	}

	public static AzureFeedingStatus PermanentError(string systemIdentifier, uint indexSystemOrdinal, string description, string indexStatusCode = null, string sourceOperator = null)
	{
		return new AzureFeedingStatus(systemIdentifier, indexSystemOrdinal, StatusType.Failure, indexStatusCode, FailureTypeEnum.Permanent, description, sourceOperator);
	}

	public static AzureFeedingStatus TransientError(string systemIdentifier, uint indexSystemOrdinal, string description, TimeSpan throttleBackoff = default(TimeSpan), string indexStatusCode = null, string sourceOperator = null)
	{
		AzureFeedingStatus azureFeedingStatus = new AzureFeedingStatus(systemIdentifier, indexSystemOrdinal, StatusType.Failure, indexStatusCode, FailureTypeEnum.Transient, description, sourceOperator);
		azureFeedingStatus.ThrottleBackoff = throttleBackoff;
		return azureFeedingStatus;
	}

	public static AzureFeedingStatus ThrottledError(string systemIdentifier, uint indexSystemOrdinal, DateTime retryAfter, string indexStatusCode = null)
	{
		AzureFeedingStatus azureFeedingStatus = new AzureFeedingStatus(systemIdentifier, indexSystemOrdinal, StatusType.Failure, indexStatusCode, FailureTypeEnum.Throttled, "Throttled");
		azureFeedingStatus.RetryAfter = retryAfter;
		return azureFeedingStatus;
	}

	public string ToJson()
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		javaScriptSerializer.RegisterConverters(new AzureFeedingStatusConverter[1]
		{
			new AzureFeedingStatusConverter()
		});
		return javaScriptSerializer.Serialize(this);
	}
}
