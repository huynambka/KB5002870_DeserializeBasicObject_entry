using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.SharePoint.Administration.Usage
{
	// Token: 0x02000C49 RID: 3145
	public static class SPUserEngagementBagExtensions
	{
		// Token: 0x06008782 RID: 34690 RVA: 0x003C111C File Offset: 0x003BF31C
		public static string Serialize(this SPUserEngagementBag propertyBag)
		{
			Serializer serializer = new Serializer(SPUserEngagementBag.JsonEncoders);
			return (propertyBag == null) ? string.Empty : serializer.SerializeToJson(propertyBag);
		}

		// Token: 0x06008783 RID: 34691 RVA: 0x003C1148 File Offset: 0x003BF348
		public static string Serialize(this Dictionary<string, SPCustomPropertyName> propertyBag)
		{
			Serializer serializer = new Serializer(SPUserEngagementBag.JsonEncoders);
			return (propertyBag == null) ? string.Empty : serializer.SerializeToJson(propertyBag);
		}

		// Token: 0x06008784 RID: 34692 RVA: 0x003C1174 File Offset: 0x003BF374
		public static SPUserEngagementBag TryAdd(this SPUserEngagementBag bag, SPCustomPropertyName name, object value)
		{
			if (bag == null)
			{
				ULS.SendTraceTag(5904015U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "PropertyBag not initialized. Creating new instance");
				bag = new SPUserEngagementBag();
			}
			if (bag.ContainsKey(name))
			{
				ULS.SendTraceTag(5904016U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Error in SPUserEngagementBag.TryAdd() method. Property name already exists.");
			}
			else
			{
				bag.Add(name, value);
			}
			return bag;
		}

		// Token: 0x06008785 RID: 34693 RVA: 0x003C11CC File Offset: 0x003BF3CC
		public static SPUserEngagementBag TryAdd(this SPUserEngagementBag bag, string name, object value, bool scrub = false)
		{
			SPCustomPropertyName spcustomPropertyName = new SPCustomPropertyName
			{
				Scrub = scrub,
				Value = name
			};
			if (bag == null)
			{
				ULS.SendTraceTag(5904017U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "PropertyBag not initialized. Creating new instance");
				bag = new SPUserEngagementBag();
			}
			if (bag.ContainsKey(spcustomPropertyName))
			{
				ULS.SendTraceTag(5904018U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Error in SPUserEngagementBag.TryAdd() method. Property name already exists.");
			}
			else
			{
				bag.Add(spcustomPropertyName, value);
			}
			return bag;
		}

		// Token: 0x06008786 RID: 34694 RVA: 0x003C123C File Offset: 0x003BF43C
		public static Dictionary<SPCustomPropertyName, object> TryAdd(this Dictionary<SPCustomPropertyName, object> bag, SPCustomPropertyName name, object value)
		{
			if (bag == null)
			{
				ULS.SendTraceTag(5904019U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SPUserEngagementBag] Dictionary<string, SPCustomPropertyName> not initialized. Creating new instance");
				bag = new Dictionary<SPCustomPropertyName, object>();
			}
			if (bag.ContainsKey(name))
			{
				ULS.SendTraceTag(5904020U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Error in [SPUserEngagementBag] Dictionary<string, SPCustomPropertyName>.TryAdd() method. Property name already exists.");
			}
			else
			{
				bag.Add(name, value);
			}
			return bag;
		}

		// Token: 0x06008787 RID: 34695 RVA: 0x003C1294 File Offset: 0x003BF494
		public static Dictionary<SPCustomPropertyName, object> TryAdd(this Dictionary<SPCustomPropertyName, object> bag, string name, object value, bool scrub = false)
		{
			SPCustomPropertyName spcustomPropertyName = new SPCustomPropertyName
			{
				Scrub = scrub,
				Value = name
			};
			if (bag == null)
			{
				ULS.SendTraceTag(5904021U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SPUserEngagementBag] Dictionary<SPCustomPropertyName, string> not initialized. Creating new instance");
				bag = new Dictionary<SPCustomPropertyName, object>();
			}
			if (bag.ContainsKey(spcustomPropertyName))
			{
				ULS.SendTraceTag(5904022U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Error in [SPUserEngagementBag] Dictionary<SPCustomPropertyName, string>.TryAdd() method. Property name already exists.");
			}
			else
			{
				bag.Add(spcustomPropertyName, value);
			}
			return bag;
		}
	}
}
