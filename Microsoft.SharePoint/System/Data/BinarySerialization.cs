using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace System.Data
{
	// Token: 0x02000002 RID: 2
	public static class BinarySerialization
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		public static object Deserialize(Stream stream, XmlValidator validator = null, IEnumerable<Type> extraTypes = null)
		{
			validator = validator ?? XmlValidator.Default;
			BinaryFormatter binaryFormatter = new BinaryFormatter
			{
				Binder = new BinarySerialization.LimitingBinder(extraTypes),
				SurrogateSelector = new DataSetSurrogateSelector(validator)
			};
			return binaryFormatter.Deserialize(stream);
		}

		// Token: 0x02000003 RID: 3
		private sealed class LimitingBinder : SerializationBinder
		{
			// Token: 0x06000002 RID: 2 RVA: 0x00002110 File Offset: 0x00000310
			internal LimitingBinder(IEnumerable<Type> extraTypes)
			{
				this._allowedTypeMap = new TypeMap();
				this._allowedTypeMap.Add(typeof(DataSet));
				this._allowedTypeMap.Add(typeof(DataTable));
				this._allowedTypeMap.Add(typeof(SchemaSerializationMode));
				this._allowedTypeMap.Add(typeof(Version));
				if (extraTypes != null)
				{
					foreach (Type type in extraTypes)
					{
						if (type != null && !(type == typeof(DataSet)) && !(type == typeof(DataTable)))
						{
							if (typeof(DataSet).IsAssignableFrom(type) || typeof(DataTable).IsAssignableFrom(type))
							{
								throw new ArgumentException("");
							}
							this._allowedTypeMap.Add(type);
						}
					}
				}
			}

			// Token: 0x06000003 RID: 3 RVA: 0x00002224 File Offset: 0x00000424
			public override void BindToName(Type serializedType, out string assemblyName, out string typeName)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000004 RID: 4 RVA: 0x0000222C File Offset: 0x0000042C
			public override Type BindToType(string assemblyName, string typeName)
			{
				string text = (string.IsNullOrEmpty(assemblyName) ? typeName : (typeName + ", " + assemblyName));
				Type type;
				if (this._allowedTypeMap.TryLookupType(text, out type))
				{
					return type;
				}
				throw new InvalidOperationException("");
			}

			// Token: 0x04000001 RID: 1
			private readonly TypeMap _allowedTypeMap;
		}
	}
}
