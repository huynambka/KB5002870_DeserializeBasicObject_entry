using System.Reflection;
using System.Runtime.Serialization;

namespace System.Data;

public sealed class DataSetSurrogateSelector : ISurrogateSelector
{
	private sealed class ValidatingSerializationSurrogate : ISerializationSurrogate
	{
		private readonly XmlValidator _validator;

		internal ValidatingSerializationSurrogate(XmlValidator validator)
		{
			_validator = validator;
		}

		public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			throw new NotSupportedException();
		}

		public object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			Type type = obj.GetType();
			_ = type.BaseType;
			if (type != typeof(DataSet) && type != typeof(DataTable) && !type.IsSubclassOf(typeof(DataSet)) && !type.IsSubclassOf(typeof(DataTable)))
			{
				return null;
			}
			SerializationInfo serializationInfo = new SerializationInfo(obj.GetType(), new FormatterConverter());
			string text = info.GetString("XmlSchema");
			if (text != null)
			{
				_validator.ValidateXml(text);
				serializationInfo.AddValue("XmlSchema", text);
			}
			string text2 = info.GetString("XmlDiffGram");
			if (text2 != null)
			{
				_validator.ValidateXml(text2);
				serializationInfo.AddValue("XmlDiffGram", text2);
			}
			ConstructorInfo constructor = obj.GetType().GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[2]
			{
				typeof(SerializationInfo),
				typeof(StreamingContext)
			}, null);
			if (constructor != null)
			{
				constructor.Invoke(obj, new object[2] { serializationInfo, context });
			}
			return obj;
		}
	}

	private readonly XmlValidator _validator;

	public DataSetSurrogateSelector(XmlValidator validator)
	{
		_validator = validator;
	}

	public void ChainSelector(ISurrogateSelector selector)
	{
		throw new NotSupportedException();
	}

	public ISurrogateSelector GetNextSelector()
	{
		throw new NotSupportedException();
	}

	public ISerializationSurrogate GetSurrogate(Type type, StreamingContext context, out ISurrogateSelector selector)
	{
		if (type == typeof(DataSet) || type == typeof(DataTable) || type.IsSubclassOf(typeof(DataSet)) || type.IsSubclassOf(typeof(DataTable)))
		{
			selector = this;
			return new ValidatingSerializationSurrogate(_validator);
		}
		selector = null;
		return null;
	}
}
