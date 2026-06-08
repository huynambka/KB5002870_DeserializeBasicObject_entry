using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Web.Http.Filters;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.REST;

public sealed class CustomJsonSerializer : ActionFilterAttribute
{
	private sealed class InternalPropertiesResolver : DefaultContractResolver
	{
		protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			List<JsonProperty> list = (from p in type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
				select _003C_003En__FabricatedMethod5(p, memberSerialization)).ToList();
			list.ForEach(delegate(JsonProperty p)
			{
				p.Writable = true;
				p.Readable = true;
			});
			return list;
		}

		[CompilerGenerated]
		private JsonProperty _003C_003En__FabricatedMethod5(MemberInfo P_0, MemberSerialization P_1)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			return ((DefaultContractResolver)this).CreateProperty(P_0, P_1);
		}
	}

	private sealed class ResponseWrapper
	{
		public object d { get; set; }

		public ResponseWrapper(object response)
		{
			d = response;
		}
	}

	public bool WrapObjectToPreventJsonHijacking { get; set; }

	public bool SerializeInternalProperties { get; set; }

	public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		if (actionExecutedContext.Response != null)
		{
			HttpContent content = actionExecutedContext.Response.Content;
			ObjectContent val = (ObjectContent)(object)((content is ObjectContent) ? content : null);
			if (val != null)
			{
				string text = val.Value as string;
				if (text == null)
				{
					object obj = (WrapObjectToPreventJsonHijacking ? new ResponseWrapper(val.Value) : val.Value);
					JsonSerializerSettings val2 = new JsonSerializerSettings();
					if (SerializeInternalProperties)
					{
						val2.ContractResolver = (IContractResolver)(object)new InternalPropertiesResolver();
					}
					text = JsonConvert.SerializeObject(obj, val2);
				}
				actionExecutedContext.Response.Content = new StringContent(text, Encoding.UTF8, "application/json");
			}
		}
		((ActionFilterAttribute)this).OnActionExecuted(actionExecutedContext);
	}
}
