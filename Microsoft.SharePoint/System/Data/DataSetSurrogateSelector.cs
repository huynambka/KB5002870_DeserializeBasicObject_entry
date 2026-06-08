using System;
using System.Reflection;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x02000004 RID: 4
	public sealed class DataSetSurrogateSelector : ISurrogateSelector
	{
		// Token: 0x06000005 RID: 5 RVA: 0x0000226D File Offset: 0x0000046D
		public DataSetSurrogateSelector(XmlValidator validator)
		{
			this._validator = validator;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000227C File Offset: 0x0000047C
		public void ChainSelector(ISurrogateSelector selector)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002283 File Offset: 0x00000483
		public ISurrogateSelector GetNextSelector()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000228C File Offset: 0x0000048C
		public ISerializationSurrogate GetSurrogate(Type type, StreamingContext context, out ISurrogateSelector selector)
		{
			if (type == typeof(DataSet) || type == typeof(DataTable) || type.IsSubclassOf(typeof(DataSet)) || type.IsSubclassOf(typeof(DataTable)))
			{
				selector = this;
				return new DataSetSurrogateSelector.ValidatingSerializationSurrogate(this._validator);
			}
			selector = null;
			return null;
		}

		// Token: 0x04000002 RID: 2
		private readonly XmlValidator _validator;

		// Token: 0x02000005 RID: 5
		private sealed class ValidatingSerializationSurrogate : ISerializationSurrogate
		{
			// Token: 0x06000009 RID: 9 RVA: 0x000022F4 File Offset: 0x000004F4
			internal ValidatingSerializationSurrogate(XmlValidator validator)
			{
				this._validator = validator;
			}

			// Token: 0x0600000A RID: 10 RVA: 0x00002303 File Offset: 0x00000503
			public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600000B RID: 11 RVA: 0x0000230C File Offset: 0x0000050C
			public object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
			{
				Type type = obj.GetType();
				Type baseType = type.BaseType;
				if (type != typeof(DataSet) && type != typeof(DataTable) && !type.IsSubclassOf(typeof(DataSet)) && !type.IsSubclassOf(typeof(DataTable)))
				{
					return null;
				}
				SerializationInfo serializationInfo = new SerializationInfo(obj.GetType(), new FormatterConverter());
				string @string = info.GetString("XmlSchema");
				if (@string != null)
				{
					this._validator.ValidateXml(@string);
					serializationInfo.AddValue("XmlSchema", @string);
				}
				string string2 = info.GetString("XmlDiffGram");
				if (string2 != null)
				{
					this._validator.ValidateXml(string2);
					serializationInfo.AddValue("XmlDiffGram", string2);
				}
				ConstructorInfo constructor = obj.GetType().GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[]
				{
					typeof(SerializationInfo),
					typeof(StreamingContext)
				}, null);
				if (constructor != null)
				{
					constructor.Invoke(obj, new object[] { serializationInfo, context });
				}
				return obj;
			}

			// Token: 0x04000003 RID: 3
			private readonly XmlValidator _validator;
		}
	}
}
