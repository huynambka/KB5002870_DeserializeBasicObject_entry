using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace System.Data;

public static class BinarySerialization
{
	private sealed class LimitingBinder : SerializationBinder
	{
		private readonly TypeMap _allowedTypeMap;

		internal LimitingBinder(IEnumerable<Type> extraTypes)
		{
			_allowedTypeMap = new TypeMap();
			_allowedTypeMap.Add(typeof(DataSet));
			_allowedTypeMap.Add(typeof(DataTable));
			_allowedTypeMap.Add(typeof(SchemaSerializationMode));
			_allowedTypeMap.Add(typeof(Version));
			if (extraTypes == null)
			{
				return;
			}
			foreach (Type extraType in extraTypes)
			{
				if (extraType != null && !(extraType == typeof(DataSet)) && !(extraType == typeof(DataTable)))
				{
					if (typeof(DataSet).IsAssignableFrom(extraType) || typeof(DataTable).IsAssignableFrom(extraType))
					{
						throw new ArgumentException("");
					}
					_allowedTypeMap.Add(extraType);
				}
			}
		}

		public override void BindToName(Type serializedType, out string assemblyName, out string typeName)
		{
			throw new NotSupportedException();
		}

		public override Type BindToType(string assemblyName, string typeName)
		{
			string typeName2 = (string.IsNullOrEmpty(assemblyName) ? typeName : (typeName + ", " + assemblyName));
			if (_allowedTypeMap.TryLookupType(typeName2, out var type))
			{
				return type;
			}
			throw new InvalidOperationException("");
		}
	}

	public static object Deserialize(Stream stream, XmlValidator validator = null, IEnumerable<Type> extraTypes = null)
	{
		validator = validator ?? XmlValidator.Default;
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Binder = new LimitingBinder(extraTypes);
		binaryFormatter.SurrogateSelector = new DataSetSurrogateSelector(validator);
		BinaryFormatter binaryFormatter2 = binaryFormatter;
		return binaryFormatter2.Deserialize(stream);
	}
}
