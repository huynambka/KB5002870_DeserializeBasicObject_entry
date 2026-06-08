using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.SharePoint.Administration.Usage;

public static class SPUserEngagementBagExtensions
{
	public static string Serialize(this SPUserEngagementBag propertyBag)
	{
		Serializer serializer = new Serializer(SPUserEngagementBag.JsonEncoders);
		return (propertyBag == null) ? string.Empty : serializer.SerializeToJson(propertyBag);
	}

	public static string Serialize(this Dictionary<string, SPCustomPropertyName> propertyBag)
	{
		Serializer serializer = new Serializer(SPUserEngagementBag.JsonEncoders);
		return (propertyBag == null) ? string.Empty : serializer.SerializeToJson(propertyBag);
	}

	public static SPUserEngagementBag TryAdd(this SPUserEngagementBag bag, SPCustomPropertyName name, object value)
	{
		if (bag == null)
		{
			ULS.SendTraceTag(5904015u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "PropertyBag not initialized. Creating new instance");
			bag = new SPUserEngagementBag();
		}
		if (bag.ContainsKey(name))
		{
			ULS.SendTraceTag(5904016u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Error in SPUserEngagementBag.TryAdd() method. Property name already exists.");
		}
		else
		{
			bag.Add(name, value);
		}
		return bag;
	}

	public static SPUserEngagementBag TryAdd(this SPUserEngagementBag bag, string name, object value, bool scrub = false)
	{
		SPCustomPropertyName sPCustomPropertyName = new SPCustomPropertyName();
		sPCustomPropertyName.Scrub = scrub;
		sPCustomPropertyName.Value = name;
		SPCustomPropertyName key = sPCustomPropertyName;
		if (bag == null)
		{
			ULS.SendTraceTag(5904017u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "PropertyBag not initialized. Creating new instance");
			bag = new SPUserEngagementBag();
		}
		if (bag.ContainsKey(key))
		{
			ULS.SendTraceTag(5904018u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Error in SPUserEngagementBag.TryAdd() method. Property name already exists.");
		}
		else
		{
			bag.Add(key, value);
		}
		return bag;
	}

	public static Dictionary<SPCustomPropertyName, object> TryAdd(this Dictionary<SPCustomPropertyName, object> bag, SPCustomPropertyName name, object value)
	{
		if (bag == null)
		{
			ULS.SendTraceTag(5904019u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SPUserEngagementBag] Dictionary<string, SPCustomPropertyName> not initialized. Creating new instance");
			bag = new Dictionary<SPCustomPropertyName, object>();
		}
		if (bag.ContainsKey(name))
		{
			ULS.SendTraceTag(5904020u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Error in [SPUserEngagementBag] Dictionary<string, SPCustomPropertyName>.TryAdd() method. Property name already exists.");
		}
		else
		{
			bag.Add(name, value);
		}
		return bag;
	}

	public static Dictionary<SPCustomPropertyName, object> TryAdd(this Dictionary<SPCustomPropertyName, object> bag, string name, object value, bool scrub = false)
	{
		SPCustomPropertyName sPCustomPropertyName = new SPCustomPropertyName();
		sPCustomPropertyName.Scrub = scrub;
		sPCustomPropertyName.Value = name;
		SPCustomPropertyName key = sPCustomPropertyName;
		if (bag == null)
		{
			ULS.SendTraceTag(5904021u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SPUserEngagementBag] Dictionary<SPCustomPropertyName, string> not initialized. Creating new instance");
			bag = new Dictionary<SPCustomPropertyName, object>();
		}
		if (bag.ContainsKey(key))
		{
			ULS.SendTraceTag(5904022u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Error in [SPUserEngagementBag] Dictionary<SPCustomPropertyName, string>.TryAdd() method. Property name already exists.");
		}
		else
		{
			bag.Add(key, value);
		}
		return bag;
	}
}
