using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Dynamic;
using System.ServiceModel.Channels;
using System.Web.ModelBinding;
using System.Web.Routing;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.Server.Search.Analytics.ContentPushStore;

internal sealed class InheritIDictionaryBinder : Microsoft.Office.Server.Security.SafeSerialization.ValidatingSerializationBinder
{
	private static readonly Type[] mayKnownTypes = new Type[9]
	{
		typeof(ConcurrentDictionary<string, object>),
		typeof(Dictionary<string, object>),
		typeof(SortedDictionary<string, object>),
		typeof(SortedList<string, object>),
		typeof(ReadOnlyDictionary<string, object>),
		typeof(ExpandoObject),
		typeof(MessageProperties),
		typeof(ModelStateDictionary),
		typeof(RouteValueDictionary)
	};

	public InheritIDictionaryBinder()
		: base("DeserializeIDictionary", mayKnownTypes)
	{
	}
}
