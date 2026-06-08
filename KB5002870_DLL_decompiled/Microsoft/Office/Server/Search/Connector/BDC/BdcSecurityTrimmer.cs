using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Principal;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Connector.BDC;

public abstract class BdcSecurityTrimmer : ISecurityTrimmer2
{
	public const string MaxAccessChecksPerSessionPropertyName = "MaxAccessChecksPerSession";

	private const string CurrentSessionAccessCheckCountPropertyName = "CurrentSessionAccessCheckCount";

	private int maxAccessChecksPerSession = 100;

	protected abstract void ParseUri(string crawlUri, out IEntity entity, out Identity identity, out ILobSystemInstance lsi, out string applicationProxyGroupName);

	public BitArray CheckAccess(IList<string> crawlUrls, IDictionary<string, object> properties, IIdentity userIdentity)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (crawlUrls == null)
		{
			throw new ArgumentNullException("crawlUrls");
		}
		BitArray bitArray = new BitArray(crawlUrls.Count);
		for (int i = 0; i < crawlUrls.Count; i++)
		{
			bitArray[i] = false;
		}
		if (!CheckLimit(properties, crawlUrls.Count))
		{
			throw new PluggableAccessCheckException(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_QueryProcessorSecurityTrimmerTooWideSearchError, CultureInfo.InvariantCulture));
		}
		Dictionary<string, Dictionary<string, Dictionary<string, EntityAccessCheckQueue>>> dictionary = new Dictionary<string, Dictionary<string, Dictionary<string, EntityAccessCheckQueue>>>();
		int num = 0;
		foreach (string crawlUrl in crawlUrls)
		{
			try
			{
				Identity identity = null;
				IEntity entity = null;
				ILobSystemInstance lsi = null;
				string applicationProxyGroupName = null;
				ParseUri(crawlUrl, out entity, out identity, out lsi, out applicationProxyGroupName);
				if (identity != null)
				{
					Dictionary<string, Dictionary<string, EntityAccessCheckQueue>> value = null;
					dictionary.TryGetValue(applicationProxyGroupName, out value);
					if (value == null)
					{
						value = (dictionary[applicationProxyGroupName] = new Dictionary<string, Dictionary<string, EntityAccessCheckQueue>>());
					}
					Dictionary<string, EntityAccessCheckQueue> value2 = null;
					value.TryGetValue(((IDataClass)entity).Namespace, out value2);
					if (value2 == null)
					{
						value2 = new Dictionary<string, EntityAccessCheckQueue>();
						value[((IDataClass)entity).Namespace] = value2;
					}
					EntityAccessCheckQueue value3 = null;
					value2.TryGetValue(((IMetadataStruct)entity).Name, out value3);
					if (value3 == null)
					{
						value3 = new EntityAccessCheckQueue(entity);
						value2[((IMetadataStruct)entity).Name] = value3;
					}
					value3[lsi].IdValueList.Add(identity);
					value3[lsi].IndexIntoResultList.Add(num);
				}
				num++;
			}
			catch (UriFormatException)
			{
			}
			catch (BadRequestException)
			{
			}
		}
		foreach (string key in dictionary.Keys)
		{
			IDictionary<string, Dictionary<string, EntityAccessCheckQueue>> dictionary3 = dictionary[key];
			SPServiceContextScope sPServiceContextScope = ProtocolManager.GetSPServiceContextScope(key);
			SPServiceContextScope val = sPServiceContextScope;
			try
			{
				foreach (string key2 in dictionary3.Keys)
				{
					IDictionary<string, EntityAccessCheckQueue> dictionary4 = dictionary3[key2];
					foreach (string key3 in dictionary4.Keys)
					{
						long num2 = 1L;
						EntityAccessCheckQueue entityAccessCheckQueue = dictionary4[key3];
						IEntity entity2 = entityAccessCheckQueue.Entity;
						if (((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)((IDataClass)entity2).GetMethodInstances((MethodInstanceType)7)).Count <= 0)
						{
							continue;
						}
						INamedPropertyDictionary properties2 = ((IMetadataObject)entity2).GetProperties();
						if (((IReadOnlyDictionary<string, object>)(object)properties2).ContainsKey("DisplaySearchResultRightsMask"))
						{
							long? num3 = ((IReadOnlyDictionary<string, object>)(object)properties2)["DisplaySearchResultRightsMask"] as long?;
							if (num3.HasValue && num3.HasValue)
							{
								num2 = num3.Value;
							}
						}
						foreach (LobSystemInstanceAccessCheckQueue queue in entityAccessCheckQueue.GetQueues())
						{
							long[] array = entity2.CheckAccess(queue.IdValueList.ToArray(), queue.LobSystemInstance);
							for (int j = 0; j < queue.IdValueList.Count; j++)
							{
								bitArray[queue.IndexIntoResultList[j]] = (((array[j] & num2) == num2) ? true : false);
							}
						}
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return bitArray;
	}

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
			}
			catch (FormatException)
			{
			}
			catch (OverflowException)
			{
			}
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
		num += numChecks;
		sessionProperties["CurrentSessionAccessCheckCount"] = num;
		return num <= maxAccessChecksPerSession;
	}
}
