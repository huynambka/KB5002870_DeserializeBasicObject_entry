using System.Collections.Concurrent;
using Microsoft.OData.Edm;

namespace System.Web.OData.Query.Expressions;

internal static class ModelContainer
{
	private static ConcurrentDictionary<IEdmModel, string> _map = new ConcurrentDictionary<IEdmModel, string>();

	private static ConcurrentDictionary<string, IEdmModel> _reverseMap = new ConcurrentDictionary<string, IEdmModel>();

	public static string GetModelID(IEdmModel model)
	{
		string orAdd = _map.GetOrAdd(model, (IEdmModel m) => Guid.NewGuid().ToString());
		_reverseMap.TryAdd(orAdd, model);
		return orAdd;
	}

	public static IEdmModel GetModel(string id)
	{
		return _reverseMap[id];
	}
}
