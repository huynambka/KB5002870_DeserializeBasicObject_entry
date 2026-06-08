using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.SharedService;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Search;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class QueryProcessorSecurityTrimmer : ISecurityTrimmer2
{
	public const string MaxAccessChecksPerSessionPropertyName = "MaxAccessChecksPerSession";

	private const string CurrentSessionAccessCheckCountPropertyName = "CurrentSessionAccessCheckCount";

	private int maxAccessChecksPerSession = 100;

	public void Initialize(NameValueCollection properties, SearchServiceApplication searchApplication)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties["MaxAccessChecksPerSession"] != null)
		{
			try
			{
				maxAccessChecksPerSession = Convert.ToInt32(properties["MaxAccessChecksPerSession"], CultureInfo.InvariantCulture);
				ULS.SendTraceTag(959983731u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Setting MaxAccessChecksPerSession for " + GetType().FullName + " to '" + maxAccessChecksPerSession + ".");
			}
			catch (FormatException ex)
			{
				ULS.SendExceptionTag(959983732u, ULSCat.msoulscat_SPS_BusinessData, ex);
			}
			catch (OverflowException ex2)
			{
				ULS.SendTraceTag(959983733u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Could not parse value of property MaxAccessChecksPerSession.");
				ULS.SendExceptionTag(959983734u, ULSCat.msoulscat_SPS_BusinessData, ex2);
			}
		}
	}

	public BitArray CheckAccess(IList<string> crawlUrls, IDictionary<string, object> sessionProperties, IIdentity userIdentity)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (crawlUrls == null)
		{
			throw new ArgumentNullException("crawlUrls");
		}
		BitArray bitArray = new BitArray(crawlUrls.Count);
		checked
		{
			for (int i = 0; i < crawlUrls.Count; i++)
			{
				bitArray[i] = false;
			}
			if (!CheckLimit(sessionProperties, crawlUrls.Count))
			{
				throw new PluggableAccessCheckException(StringResourceManager.GetString((LocStringId)8734));
			}
			IDictionary<string, IDictionary<uint, EntityAccessCheckQueue>> dictionary = new Dictionary<string, IDictionary<uint, EntityAccessCheckQueue>>();
			int num = 0;
			foreach (string crawlUrl in crawlUrls)
			{
				BdcUri bdcUri = new BdcUri(crawlUrl);
				IDictionary<uint, EntityAccessCheckQueue> value = null;
				dictionary.TryGetValue(bdcUri.Authority, out value);
				if (value == null)
				{
					value = new Dictionary<uint, EntityAccessCheckQueue>();
					dictionary[bdcUri.Authority] = value;
				}
				try
				{
					ApplicationRegistryServiceApplicationProxy context = SearchStaticHelper.GetContext(bdcUri.Authority);
					SqlSessionProvider.Instance().SetThreadLocalApplicationProxyToUse(context);
					if (bdcUri.GetLevel() < 0)
					{
						Entity byId = Entity.GetById(bdcUri.ExtractEntityId());
						LobSystemInstance byId2 = LobSystemInstance.GetById(bdcUri.ExtractSystemInstanceId());
						object[] item = EntityInstanceIdEncoder.DecodeEntityInstanceId(bdcUri.ExtractEntityInstanceId());
						EntityAccessCheckQueue value2 = null;
						value.TryGetValue(byId.Id, out value2);
						if (value2 == null)
						{
							value2 = new EntityAccessCheckQueue();
							value2.proxy = context;
							value2.lsi = byId2;
							value2.indexIntoResultList = new List<int>();
							value2.idValueList = new List<object[]>();
							value[byId.Id] = value2;
						}
						value2.idValueList.Add(item);
						value2.indexIntoResultList.Add(num);
						ULS.SendTraceTag(959983735u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entity '{0}', enqueued '{1}', at index '{2}'.", new object[3] { byId.Name, crawlUrl, num }));
					}
					else
					{
						ULS.SendTraceTag(959983736u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Skipped URI '{0}', at index '{1}'.", new object[2] { crawlUrl, num }));
					}
				}
				catch (InvalidOperationException)
				{
					ULS.SendTraceTag(1634562101u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Skipped URI '{0}', at index '{1}' since we cannot find the upgraded BDC Service Application Proxy for SSP With Id '{2}'.", new object[3] { crawlUrl, num, bdcUri.Authority }));
				}
				num++;
			}
			foreach (KeyValuePair<string, IDictionary<uint, EntityAccessCheckQueue>> item2 in dictionary)
			{
				IDictionary<uint, EntityAccessCheckQueue> value3 = item2.Value;
				foreach (uint key in value3.Keys)
				{
					EntityAccessCheckQueue entityAccessCheckQueue = value3[key];
					object[] array = new object[entityAccessCheckQueue.idValueList.Count];
					for (int j = 0; j < entityAccessCheckQueue.idValueList.Count; j++)
					{
						array[j] = entityAccessCheckQueue.idValueList[j];
					}
					Entity byId3 = Entity.GetById(key);
					if (byId3.HasAccessChecker() && byId3.GetAccessCheckerMethodInstance().GetAccessControlList().AccessCheck(BdcRights.Execute))
					{
						long num2 = 1L;
						NamedPropertyDictionary properties = byId3.GetProperties();
						if (properties.ContainsKey("DisplaySearchResultRightsMask"))
						{
							long? num3 = properties["DisplaySearchResultRightsMask"] as long?;
							if (!num3.HasValue)
							{
								throw new InvalidMetadataPropertyException("DisplaySearchResultRightsMask", byId3.Name, typeof(Entity));
							}
							num2 = num3.Value;
						}
						SqlSessionProvider.Instance().SetThreadLocalApplicationProxyToUse(entityAccessCheckQueue.proxy);
						long[] array2 = byId3.CheckAccess(array, entityAccessCheckQueue.lsi);
						for (int k = 0; k < entityAccessCheckQueue.idValueList.Count; k++)
						{
							bitArray[entityAccessCheckQueue.indexIntoResultList[k]] = (((array2[k] & num2) == num2) ? true : false);
						}
					}
					else
					{
						ULS.SendTraceTag(959983737u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Skipping access check on Entity '{0}' because access was denied or because the method does not exist.", new object[1] { byId3.Name }));
					}
				}
			}
			return bitArray;
		}
	}

	private bool CheckLimit(IDictionary<string, object> sessionProperties, int numChecks)
	{
		sessionProperties.TryGetValue("CurrentSessionAccessCheckCount", out var value);
		if (value == null)
		{
			sessionProperties["CurrentSessionAccessCheckCount"] = numChecks;
			return true;
		}
		int num = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		num = checked(num + numChecks);
		ULS.SendTraceTag(959983738u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Security trimmer will perform {0} checks.", new object[1] { num }));
		sessionProperties["CurrentSessionAccessCheckCount"] = num;
		return num <= maxAccessChecksPerSession;
	}
}
