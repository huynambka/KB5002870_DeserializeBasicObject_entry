using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Web.Script.Serialization;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.Office.Server.Search.WebControls;

internal class DataProviderConverter : JavaScriptConverter
{
	public override IEnumerable<Type> SupportedTypes => new ReadOnlyCollection<Type>(new Type[1] { typeof(DataProviderScriptWebPart) });

	public override IDictionary<string, object> Serialize(object obj, JavaScriptSerializer serializer)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		Type type = obj.GetType();
		PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
		foreach (PropertyInfo propertyInfo in properties)
		{
			WebBrowsableAttribute[] array = (WebBrowsableAttribute[])propertyInfo.GetCustomAttributes(typeof(WebBrowsableAttribute), inherit: true);
			if (((array.Length > 0 && array[0].Browsable) || propertyInfo.Name.Equals("Title", StringComparison.OrdinalIgnoreCase)) && propertyInfo.CanRead && propertyInfo.CanWrite)
			{
				dictionary[propertyInfo.Name] = propertyInfo.GetValue(obj, null);
			}
		}
		return dictionary;
	}

	public override object Deserialize(IDictionary<string, object> dictionary, Type type, JavaScriptSerializer serializer)
	{
		return null;
	}
}
