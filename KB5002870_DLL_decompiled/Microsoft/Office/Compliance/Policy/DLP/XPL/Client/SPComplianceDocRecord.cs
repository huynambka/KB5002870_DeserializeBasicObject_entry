using System;
using System.Globalization;
using Newtonsoft.Json;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

[JsonObject(/*Could not decode attribute arguments.*/)]
[Serializable]
public class SPComplianceDocRecord : ComplianceItem
{
	private const int SizeOfBool = 1;

	private const int SizeOfByte = 1;

	private const int SizeOfChar = 2;

	private const int SizeOfInt = 4;

	private const int SizeOfLong = 8;

	private const int SizeOfShort = 2;

	private const int SizeOfReference = 8;

	private const int SizeOfGuid = 16;

	private const int SizeOfDateTime = 8;

	private const int SizeOfStringOverhead = 26;

	private const int SizeOfArrayOverhead = 26;

	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string ContentClass { get; set; }

	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public Guid? DatabaseId { get; set; }

	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public Guid? ItemUniqueId { get; set; }

	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public DateTime? LastModifiedTimeUTC { get; set; }

	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public Guid? SiteId { get; set; }

	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public Guid? SiteSubscriptionId { get; set; }

	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public Guid? WebId { get; set; }

	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public long[] PolicyTags { get; set; }

	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public bool ViewableByExternalUsers { get; set; }

	public string LogValue => string.Format(CultureInfo.InvariantCulture, "{{\"DatabaseId\":\"{0}\",\"TenantId\":\"{1}\",\"SiteId\":\"{2}\",\"WebId\":\"{3}\",\"ItemId\":\"{4}\",\"LastModifiedUtc\":\"{5}\"}}", DatabaseId, base.TenantId, SiteId, WebId, ItemUniqueId, LastModifiedTimeUTC.HasValue ? LastModifiedTimeUTC.ToString() : "null");

	public int SizeEstimation
	{
		get
		{
			int num = 109;
			num += 26;
			if (base.ClassificationType != null)
			{
				string[] classificationType = base.ClassificationType;
				foreach (string s in classificationType)
				{
					num += StringSizeEstimation(s);
				}
			}
			num += StringSizeEstimation(ContentClass);
			num += ArraySizeEstimation(base.ClassificationCount, 8);
			num += ArraySizeEstimation(base.ClassificationConfidence, 8);
			return num + ArraySizeEstimation(PolicyTags, 8);
		}
	}

	private static int ArraySizeEstimation<T>(T[] array, int elementSize)
	{
		int num = 26;
		if (array != null)
		{
			num += elementSize * array.Length;
		}
		return num;
	}

	private static int StringSizeEstimation(string s)
	{
		int num = 26;
		if (s != null)
		{
			num += 2 * s.Length;
		}
		return num;
	}
}
