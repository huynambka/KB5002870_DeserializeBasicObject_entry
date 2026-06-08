using System;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.OfficeGraph;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Exchange;

internal sealed class OfficeGraphItemConverter<T> : CustomCreationConverter<OfficeGraphItem> where T : OfficeGraphItem
{
	public override OfficeGraphItem Create(Type objectType)
	{
		throw new NotImplementedException();
	}

	private OfficeGraphItem Create(JObject jsonbject)
	{
		string text = (string)(JToken)(object)jsonbject.Property("@odata.type");
		if (string.IsNullOrEmpty(text))
		{
			return (OfficeGraphItem)Activator.CreateInstance(typeof(T));
		}
		return text switch
		{
			"#Microsoft.OutlookServices.FileItemExtension" => new OfficeGraphFileItemExtension(), 
			"#Microsoft.OutlookServices.DocumentExtension" => new OfficeGraphDocumentExtension(), 
			"#Microsoft.OutlookServices.SharePointFileExtension" => new OfficeGraphSharePointFileExtension(), 
			_ => null, 
		};
	}

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		JObject val = JObject.Load(reader);
		OfficeGraphItem officeGraphItem = Create(val);
		if (officeGraphItem != null)
		{
			serializer.Populate(((JToken)val).CreateReader(), (object)officeGraphItem);
		}
		return officeGraphItem;
	}
}
