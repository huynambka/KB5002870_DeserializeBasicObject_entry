using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPExternalListNotificationContext
{
	private const string ListIdFormat = "l";

	private const string ItemIdFormat = "i";

	private const string ItemTypeFormat = "t";

	private const char NameValueSeparator = ':';

	private const char PairSeparator = '|';

	private string encodedMetadata;

	internal Guid ListId { get; private set; }

	internal Guid SubscriberId { get; private set; }

	internal SPExternalListSubscriberType SubscriberType { get; private set; }

	internal SPExternalListNotificationContext(SPList list, Guid itemId, SPExternalListSubscriberType itemType)
	{
		ListId = list.ID;
		SubscriberId = itemId;
		SubscriberType = itemType;
	}

	internal SPExternalListNotificationContext(string encodedMetadata)
	{
		if (string.IsNullOrEmpty(encodedMetadata))
		{
			ULS.SendTraceTag(1454488u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "EncodedMetadata is null.");
			throw new ArgumentNullException("encodedMetadata");
		}
		this.encodedMetadata = encodedMetadata;
		Dictionary<string, string> pairs = GetPairs();
		if (!pairs.ContainsKey("l") || !pairs.ContainsKey("i") || !pairs.ContainsKey("t"))
		{
			ULS.SendTraceTag(1454489u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "EncodedMetadata is malformed. encodedMetadata=" + encodedMetadata);
			throw new ArgumentException(null, "encodedMetadata");
		}
		ListId = new Guid(pairs["l"]);
		SubscriberId = new Guid(pairs["i"]);
		SubscriberType = (SPExternalListSubscriberType)Enum.Parse(typeof(SPExternalListSubscriberType), pairs["t"]);
	}

	internal string GetEncodedMetadata()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", "l", ':', ListId.ToString(), '|');
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", "i", ':', SubscriberId.ToString(), '|');
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3]
		{
			"t",
			':',
			SubscriberType.ToString()
		});
		return stringBuilder.ToString();
	}

	private Dictionary<string, string> GetPairs()
	{
		string[] array = encodedMetadata.Split('|');
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split(':');
			if (array3.Length == 2)
			{
				dictionary[array3[0]] = array3[1];
			}
		}
		return dictionary;
	}
}
