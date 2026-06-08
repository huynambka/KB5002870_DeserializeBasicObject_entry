using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Principal;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Web.Http.Routing;
using System.Xml;
using Microsoft.Ceres.ContentEngine.Processing.Security;
using Microsoft.Ceres.ContentEngine.SecurityUtil;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Http;
using Microsoft.SharePoint;
using Microsoft.SharePoint.IdentityModel;

namespace Microsoft.Office.Server.Search.WebServices;

public static class ChameleonTools
{
	private class KnownTypesLock
	{
	}

	public class QueryTimer
	{
		private Stopwatch stopWatch = new Stopwatch();

		private List<Tuple<string, long>> recordedTimes = new List<Tuple<string, long>>();

		public QueryTimer()
		{
			stopWatch.Start();
		}

		public void Sample(string desc)
		{
			stopWatch.Stop();
			recordedTimes.Add(Tuple.Create(desc, stopWatch.ElapsedMilliseconds));
			stopWatch.Restart();
		}

		public string GetResults()
		{
			return string.Join("/", recordedTimes.Select((Tuple<string, long> t) => t.Item1 + ":" + t.Item2));
		}
	}

	private static readonly ClaimsEncoder encoder = new ClaimsEncoder(true);

	private static Dictionary<string, HashSet<Type>> KnownTypes = null;

	private static object knownTypesLock = new KnownTypesLock();

	private static List<Type> TransportTypes = new List<Type>
	{
		typeof(ChameleonResponse),
		typeof(ChameleonRequest),
		typeof(SearchServiceApplicationFault)
	};

	public static Type[] GetKnownTypes(string method)
	{
		HashSet<Type> hashSet = new HashSet<Type>();
		if (KnownTypes == null)
		{
			lock (knownTypesLock)
			{
				if (KnownTypes == null)
				{
					KnownTypes = ExtractAllTypes(typeof(ISearchServiceApplication));
				}
			}
		}
		if (KnownTypes.Keys.Contains(method))
		{
			hashSet = KnownTypes[method];
		}
		hashSet.UnionWith(TransportTypes);
		return hashSet.ToArray();
	}

	public static T DataContractDeserialize<T>(byte[] data, Type[] knownTypes)
	{
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(T), knownTypes);
		using MemoryStream stream = new MemoryStream(data);
		using XmlDictionaryReader reader = XmlDictionaryReader.CreateBinaryReader(stream, XmlDictionaryReaderQuotas.Max);
		return (T)dataContractSerializer.ReadObject(reader);
	}

	public static byte[] DataContractSerialize<T>(T value, Type[] knownTypes)
	{
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(T), knownTypes);
		using MemoryStream memoryStream = new MemoryStream();
		using (XmlDictionaryWriter writer = XmlDictionaryWriter.CreateBinaryWriter(memoryStream))
		{
			dataContractSerializer.WriteObject(writer, value);
		}
		return memoryStream.ToArray();
	}

	public static T Deserialize<T>(byte[] data)
	{
		NetDataContractSerializer netDataContractSerializer = new NetDataContractSerializer();
		using MemoryStream stream = new MemoryStream(data);
		using XmlDictionaryReader reader = XmlDictionaryReader.CreateBinaryReader(stream, XmlDictionaryReaderQuotas.Max);
		return (T)netDataContractSerializer.ReadObject(reader);
	}

	public static byte[] Serialize<T>(T value)
	{
		NetDataContractSerializer netDataContractSerializer = new NetDataContractSerializer();
		using MemoryStream memoryStream = new MemoryStream();
		using (XmlDictionaryWriter writer = XmlDictionaryWriter.CreateBinaryWriter(memoryStream))
		{
			netDataContractSerializer.WriteObject(writer, value);
		}
		return memoryStream.ToArray();
	}

	public static void WriteChameleonRequestToWebrequest(ChameleonRequest request, WebRequest webrequest)
	{
		byte[] array = DataContractSerialize(request, GetKnownTypes(request.Method));
		webrequest.ContentLength = array.Length;
		using Stream stream = webrequest.GetRequestStream();
		stream.Write(array, 0, array.Length);
	}

	public static byte[] GetResponseData(WebResponse response)
	{
		using Stream input = response.GetResponseStream();
		using BinaryReader binaryReader = new BinaryReader(input);
		return binaryReader.ReadBytes((int)response.ContentLength);
	}

	public static WebResponse GetResponseWithoutException(this WebRequest request)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		try
		{
			return request.GetResponse();
		}
		catch (WebException ex)
		{
			if (ex.Response == null)
			{
				throw;
			}
			return ex.Response;
		}
	}

	public static ChameleonResponse GetResponseWithException(HttpWebResponse webResponse, string method)
	{
		byte[] array = null;
		try
		{
			array = GetResponseData(webResponse);
		}
		catch (Exception innerException)
		{
			throw new InvalidOperationException($"Chameleon: Failed to get response data for status code [{(int)webResponse.StatusCode}]", innerException);
		}
		try
		{
			return DataContractDeserialize<ChameleonResponse>(array, GetKnownTypes(method));
		}
		catch (Exception innerException2)
		{
			string arg = Encoding.Default.GetString(array, 0, array.Length);
			throw new InvalidOperationException($"Chameleon: Unable to deserialize data: [{arg}]", innerException2);
		}
	}

	public static string ResolveSiteSubscriptionToRealm(Guid partitionId)
	{
		return partitionId.ToString();
	}

	public static string ExtractRealm(Uri uri)
	{
		if (Guid.TryParse(uri.Segments.Last(), out var result))
		{
			return result.ToString();
		}
		throw new BadRequestException($"Invalid URI has been received. {uri}", null);
	}

	public static SPIdentityContext ResolveIdentityContext(string realm)
	{
		return SPIdentityContext.Current;
	}

	internal static Guid GetRealmFromContext(SPServiceContext context)
	{
		if (context.SiteSubscriptionId == SPSiteSubscriptionIdentifier.Default)
		{
			string systemTenant = SharePointAdminUtils.GetSystemTenant();
			if (string.IsNullOrEmpty(systemTenant))
			{
				throw new ArgumentException("System tenant realm is not set for the farm");
			}
			return new Guid(systemTenant);
		}
		string text = ResolveSiteSubscriptionToRealm(context.SiteSubscriptionId.Id);
		if (string.IsNullOrEmpty(text))
		{
			throw new ArgumentException($"Unable to resolve realm for SiteSubscription: [{SPServiceContext.Current.SiteSubscriptionId.Id}]");
		}
		return new Guid(text);
	}

	public static string GetSingleHeader(HttpRequestMessage request, string headerName)
	{
		if (request.Headers.TryGetValues(headerName, out var values))
		{
			using IEnumerator<string> enumerator = values.GetEnumerator();
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		return null;
	}

	public static HashSet<string> ExtractClaimsFromCurrentPrincipal()
	{
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		ClaimsIdentity val = (ClaimsIdentity)((identity is ClaimsIdentity) ? identity : null);
		HashSet<string> hashSet = new HashSet<string>();
		if (val != null)
		{
			encoder.Encode((IEnumerable<Claim>)val.Claims, (ICollection<string>)hashSet);
		}
		return hashSet;
	}

	public static HashSet<string> EncodeClaims(this List<Claim> claims)
	{
		HashSet<string> hashSet = new HashSet<string>();
		encoder.Encode((IEnumerable<Claim>)claims, (ICollection<string>)hashSet);
		return hashSet;
	}

	public static List<Claim> DecodeClaims(this HashSet<string> set)
	{
		List<Claim> list = new List<Claim>();
		foreach (string item in set)
		{
			list.Add(FastDecodeUtils.DecodeClaim(item));
		}
		return list;
	}

	private static Dictionary<string, HashSet<Type>> ExtractTypesFromSignature(Type _interface)
	{
		Dictionary<string, HashSet<Type>> dictionary = new Dictionary<string, HashSet<Type>>();
		MethodInfo[] methods = _interface.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
		if (_interface.IsGenericType)
		{
			return dictionary;
		}
		foreach (MethodInfo item in methods.Where((MethodInfo m) => Attribute.IsDefined(m, typeof(OperationContractAttribute))))
		{
			try
			{
				List<Type> list = (from p in item.GetParameters()
					select p.ParameterType).ToList();
				list.Add(item.ReturnType);
				List<Type> list2 = list.Where((Type r) => r.IsInterface || r.IsGenericType).ToList();
				foreach (Type item2 in list2)
				{
					if (item2.IsGenericType)
					{
						if (item2.GetGenericTypeDefinition() == typeof(IDictionary<, >))
						{
							Type typeFromHandle = typeof(Dictionary<, >);
							list.Remove(item2);
							list.Add(typeFromHandle.MakeGenericType(item2.GenericTypeArguments));
							continue;
						}
						List<Type> list3 = new List<Type>();
						list3.Add(typeof(IList<>));
						list3.Add(typeof(ICollection<>));
						list3.Add(typeof(IEnumerable<>));
						List<Type> list4 = list3;
						if (list4.Contains(item2.GetGenericTypeDefinition()))
						{
							list.Remove(item2);
							list.Add(item2.GenericTypeArguments[0].MakeArrayType());
							continue;
						}
					}
					if (item2.IsInterface)
					{
						list.Remove(item2);
					}
				}
				List<Type> list5 = list.Where((Type r) => r.IsAbstract).ToList();
				foreach (Type item3 in list5)
				{
					if (Attribute.IsDefined(item3, typeof(KnownTypeAttribute)))
					{
						object[] customAttributes = item3.GetCustomAttributes(typeof(KnownTypeAttribute), inherit: false);
						object[] array = customAttributes;
						for (int num = 0; num < array.Length; num++)
						{
							KnownTypeAttribute knownTypeAttribute = (KnownTypeAttribute)array[num];
							if (knownTypeAttribute.Type != null)
							{
								list.Add(knownTypeAttribute.Type);
							}
							if (!string.IsNullOrEmpty(knownTypeAttribute.MethodName))
							{
								MethodInfo method = item3.GetMethod(knownTypeAttribute.MethodName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
								list.AddRange(method.Invoke(item3, null) as IEnumerable<Type>);
							}
						}
					}
					list.Remove(item3);
				}
				if (Attribute.IsDefined(_interface, typeof(ServiceKnownTypeAttribute)))
				{
					object[] customAttributes2 = _interface.GetCustomAttributes(typeof(ServiceKnownTypeAttribute), inherit: false);
					list.AddRange(customAttributes2.Select((object t) => ((ServiceKnownTypeAttribute)t).Type));
				}
				dictionary[item.Name] = ReplaceReferences(new HashSet<Type>(list));
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(36979483u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Failed to load DLL during method {0} scan: {1}", $"{_interface.FullName}.{item}", ex);
			}
		}
		return dictionary;
	}

	private static Type[] UnrollHierarchy(Type _type)
	{
		Type[] interfaces = _type.GetInterfaces();
		IEnumerable<Type> source = interfaces.SelectMany((Type i) => UnrollHierarchy(i));
		Type[] array = new Type[interfaces.Length + source.Count()];
		interfaces.CopyTo(array, 0);
		source.ToArray().CopyTo(array, interfaces.Length);
		return array;
	}

	public static Dictionary<string, HashSet<Type>> ExtractAllTypes(Type _interface)
	{
		Dictionary<string, HashSet<Type>> dictionary = ExtractTypesFromSignature(_interface);
		Type[] array = UnrollHierarchy(_interface);
		foreach (Type type in array)
		{
			Dictionary<string, HashSet<Type>> dictionary2 = ExtractAllTypes(type);
			foreach (string key in dictionary2.Keys)
			{
				if (dictionary.Keys.Contains(key))
				{
					dictionary[key].UnionWith(dictionary2[key]);
				}
				else
				{
					dictionary[key] = dictionary2[key];
				}
			}
		}
		return dictionary;
	}

	private static HashSet<Type> ReplaceReferences(HashSet<Type> set)
	{
		List<Type> source = set.Where((Type t) => t.IsByRef).ToList();
		set.RemoveWhere((Type t) => t.IsByRef);
		set.UnionWith(source.Select((Type r) => r.GetElementType()));
		return set;
	}

	public static HashSet<Type> RemoveCollidingCollections(HashSet<Type> set)
	{
		List<Type> collections = new List<Type> { typeof(List<>) };
		List<Type> arrays = (from t in set
			where t.IsArray
			select t.GetElementType()).ToList();
		set.RemoveWhere((Type t) => t.IsGenericType && collections.Contains(t.GetGenericTypeDefinition()) && arrays.Contains(t.GenericTypeArguments[0]));
		return set;
	}

	private static bool IsSerializable(Type type)
	{
		if (!type.IsSerializable && !Attribute.IsDefined(type, typeof(SerializableAttribute)))
		{
			return Attribute.IsDefined(type, typeof(DataContractAttribute));
		}
		return true;
	}

	public static string GetWebApiQueryParameter(HttpRequestMessage request, string parameterName)
	{
		IHttpRouteData routeData = HttpRequestMessageExtensions.GetRouteData(request);
		if (routeData == null)
		{
			return string.Empty;
		}
		object value = null;
		routeData.Values.TryGetValue(parameterName, out value);
		string value2 = value as string;
		if (value2 == null)
		{
			HttpRequestMessageExtensions.GetQueryNameValuePairs(request).ToDictionary((KeyValuePair<string, string> kv) => kv.Key, (KeyValuePair<string, string> kv) => kv.Value, StringComparer.OrdinalIgnoreCase).TryGetValue(parameterName, out value2);
		}
		return value2 ?? string.Empty;
	}
}
