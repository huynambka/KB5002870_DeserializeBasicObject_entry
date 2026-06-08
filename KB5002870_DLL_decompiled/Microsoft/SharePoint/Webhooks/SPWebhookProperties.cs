using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Webhooks;

internal class SPWebhookProperties
{
	private const int MaxSerializedLength = 256;

	private const string USERID_KEY = "UId";

	private const string ID_KEY = "Id";

	private const string TENANT_ID_KEY = "TId";

	private const string RESOURCE_KEY = "Rs";

	private const string CONTEXT_KEY = "Ctx";

	private const string EXPIRATIONDATETIME_KEY = "Exp";

	private string context;

	private string resourceData;

	public int UserId { get; set; }

	public string Resource
	{
		get
		{
			return resourceData;
		}
		set
		{
			int num = 60;
			if (value != null && value.Length > num)
			{
				throw new ArgumentException("resourceData");
			}
			resourceData = value;
		}
	}

	public string Context
	{
		get
		{
			return context;
		}
		set
		{
			int num = 80;
			if (value != null && value.Length > num)
			{
				throw new ArgumentException("clientState");
			}
			context = value;
		}
	}

	public Guid Id { get; set; }

	public Guid TenantId { get; set; }

	public DateTime ExpirationDateTime { get; set; }

	public SPWebhookProperties()
	{
		Id = Guid.NewGuid();
		UserId = -1;
		ExpirationDateTime = DateTime.UtcNow.AddDays(180.0);
	}

	public void DeserializeFromString(string data)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		Dictionary<string, string> dictionary = null;
		try
		{
			dictionary = javaScriptSerializer.Deserialize<Dictionary<string, string>>(data);
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendExceptionTag(17313856u, ULSCat.msoulscat_WSS_General, ex, "Failed to deserialize web hook properties.");
			throw;
		}
		catch (ArgumentException ex2)
		{
			ULS.SendExceptionTag(17313857u, ULSCat.msoulscat_WSS_General, ex2, "Failed to deserialize web hook properties.");
			throw;
		}
		if (dictionary == null)
		{
			return;
		}
		if (dictionary.ContainsKey("UId"))
		{
			UserId = int.Parse(dictionary["UId"], CultureInfo.InvariantCulture);
		}
		if (dictionary.ContainsKey("Id"))
		{
			Id = new Guid(dictionary["Id"]);
		}
		if (dictionary.ContainsKey("TId"))
		{
			TenantId = new Guid(dictionary["TId"]);
		}
		if (dictionary.ContainsKey("Rs"))
		{
			Resource = dictionary["Rs"];
		}
		if (dictionary.ContainsKey("Ctx"))
		{
			context = dictionary["Ctx"];
		}
		if (dictionary.ContainsKey("Exp"))
		{
			if (long.TryParse(dictionary["Exp"], out var result))
			{
				ExpirationDateTime = DateTime.FromBinary(result);
				return;
			}
			ULS.SendTraceTag(18367193u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to parse expiration date/time value [{0}].  Falling back to default expiration date/time.", dictionary["Exp"]);
		}
	}

	public bool TryDeserializeFromString(string data)
	{
		bool result = false;
		try
		{
			DeserializeFromString(data);
			result = true;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(18986140u, ULSCat.msoulscat_WSS_General, ex, "Failed to deserialize web hook properties.  Ignoring exception.");
		}
		return result;
	}

	public string SerializeToString()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary["UId"] = UserId.ToString(CultureInfo.InvariantCulture);
		dictionary["Id"] = Id.ToString();
		dictionary["TId"] = TenantId.ToString();
		dictionary["Ctx"] = Context;
		dictionary["Rs"] = Resource;
		dictionary["Exp"] = ExpirationDateTime.ToUniversalTime().ToBinary().ToString(CultureInfo.InvariantCulture);
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		string text = javaScriptSerializer.Serialize(dictionary);
		if (text.Length > 256)
		{
			ULS.SendTraceTag(23953423u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "receiver data string size exceeds the limit");
			throw new InvalidOperationException("The serialized webhook data is too long, and would have been truncated.");
		}
		return text;
	}
}
