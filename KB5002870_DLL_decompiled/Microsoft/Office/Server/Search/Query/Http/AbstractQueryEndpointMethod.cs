using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.WebServices;

namespace Microsoft.Office.Server.Search.Query.Http;

internal abstract class AbstractQueryEndpointMethod : IQueryEndpointMethod
{
	private class KnownTypesLock
	{
	}

	private static Dictionary<string, HashSet<Type>> KnownTypes = null;

	private static object knownTypesLock = new KnownTypesLock();

	private static List<Type> TransportTypes = new List<Type>
	{
		typeof(ChameleonResponse),
		typeof(ChameleonRequest),
		typeof(SearchServiceApplicationFault),
		typeof(QuerySuggestionParameters),
		typeof(QueryCompletionParameters)
	};

	protected readonly Dictionary<string, object> Properties = new Dictionary<string, object>();

	protected IImsService Service { get; set; }

	protected IQuerySerializer Serializer { get; set; }

	protected Guid SsaId { get; set; }

	protected HttpListenerContextBase Context { get; set; }

	protected Type[] GetKnownTypes(string method)
	{
		HashSet<Type> hashSet = new HashSet<Type>();
		if (KnownTypes == null)
		{
			lock (knownTypesLock)
			{
				if (KnownTypes == null)
				{
					KnownTypes = ChameleonTools.ExtractAllTypes(typeof(IImsService));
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

	protected AbstractQueryEndpointMethod(IImsService service, Guid ssaId, IQuerySerializer serializer, HttpListenerContextBase context)
	{
		Service = service;
		SsaId = ssaId;
		Serializer = serializer;
		Context = context;
	}

	protected bool IsSpoRequest()
	{
		if (Context.Request.Headers.AllKeys.Contains("X-SP-TokenType"))
		{
			return Context.Request.Headers.GetValues("X-SP-TokenType").FirstOrDefault() == "EVO";
		}
		return false;
	}

	protected static byte[] ReadInputStream(HttpListenerRequestBase request)
	{
		int contentLength = request.ContentLength;
		if (contentLength < 0 || contentLength > 2097152)
		{
			throw BadRequestException.WrapNewInvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Invalid ContentLength {0}", new object[1] { contentLength }));
		}
		byte[] array = new byte[contentLength];
		int num = 0;
		while (num < contentLength)
		{
			int num2 = request.InputStream.Read(array, num, contentLength - num);
			num += num2;
			if (num2 == 0)
			{
				throw BadRequestException.WrapNewInvalidOperationException("Request ContentLength and actual paylod length missmatch");
			}
		}
		return array;
	}

	public object ExecuteEndpointMethod(QueryTimer timer, SearchScope searchScope)
	{
		Properties.TryGetValue("X-Chameleon-Request", out var value);
		return ExecuteEndpointMethodWithParameter(timer, searchScope, value);
	}

	public virtual object UnpackParameters(byte[] payload)
	{
		ChameleonRequest chameleonRequest = ChameleonTools.DataContractDeserialize<ChameleonRequest>(payload, GetKnownTypes(GetImplementedMethod()));
		object obj = chameleonRequest.Parameters.FirstOrDefault();
		if (obj == null)
		{
			throw new BadRequestException("Got request without parameters, while they are expected", null);
		}
		Properties["PrincipalClaims"] = chameleonRequest.Claims;
		return obj;
	}

	protected string GetImplementedMethod()
	{
		return GetType().Name.Replace("Method", string.Empty);
	}

	public virtual byte[] PackResult(object payload)
	{
		ChameleonResponse chameleonResponse = new ChameleonResponse();
		chameleonResponse.Parameters = new ChameleonParameters();
		chameleonResponse.ReturnObject = new ChameleonParameter(payload);
		ChameleonResponse value = chameleonResponse;
		return ChameleonTools.DataContractSerialize(value, GetKnownTypes(GetImplementedMethod()));
	}

	public abstract object ExecuteEndpointMethodWithParameter(QueryTimer timer, SearchScope searchScope, object parameters);

	public virtual List<Claim> ExtractClaimsFromRequest()
	{
		List<Claim> list = new List<Claim>();
		Properties.TryGetValue("PrincipalClaims", out var value);
		if (value is HashSet<string> set)
		{
			list.AddRange(set.DecodeClaims());
		}
		return list;
	}

	public void ReadRequest()
	{
		object value = UnpackParameters(ReadInputStream(Context.Request));
		Properties["X-Chameleon-Request"] = value;
	}
}
