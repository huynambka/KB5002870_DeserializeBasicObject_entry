using System.Collections.Generic;
using System.Linq;
using System.Web.Http.ModelBinding;
using System.Web.Http.Properties;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Web.Http;

[XmlRoot("Error")]
public sealed class HttpError : Dictionary<string, object>, IXmlSerializable
{
	public string Message
	{
		get
		{
			return GetPropertyValue<string>(HttpErrorKeys.MessageKey);
		}
		set
		{
			base[HttpErrorKeys.MessageKey] = value;
		}
	}

	public HttpError ModelState => GetPropertyValue<HttpError>(HttpErrorKeys.ModelStateKey);

	public string MessageDetail
	{
		get
		{
			return GetPropertyValue<string>(HttpErrorKeys.MessageDetailKey);
		}
		set
		{
			base[HttpErrorKeys.MessageDetailKey] = value;
		}
	}

	public string ExceptionMessage
	{
		get
		{
			return GetPropertyValue<string>(HttpErrorKeys.ExceptionMessageKey);
		}
		set
		{
			base[HttpErrorKeys.ExceptionMessageKey] = value;
		}
	}

	public string ExceptionType
	{
		get
		{
			return GetPropertyValue<string>(HttpErrorKeys.ExceptionTypeKey);
		}
		set
		{
			base[HttpErrorKeys.ExceptionTypeKey] = value;
		}
	}

	public string StackTrace
	{
		get
		{
			return GetPropertyValue<string>(HttpErrorKeys.StackTraceKey);
		}
		set
		{
			base[HttpErrorKeys.StackTraceKey] = value;
		}
	}

	public HttpError InnerException => GetPropertyValue<HttpError>(HttpErrorKeys.InnerExceptionKey);

	public HttpError()
		: base((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
	{
	}

	public HttpError(string message)
		: this()
	{
		if (message == null)
		{
			throw Error.ArgumentNull("message");
		}
		Message = message;
	}

	public HttpError(Exception exception, bool includeErrorDetail)
		: this()
	{
		if (exception == null)
		{
			throw Error.ArgumentNull("exception");
		}
		Message = SRResources.ErrorOccurred;
		if (includeErrorDetail)
		{
			Add(HttpErrorKeys.ExceptionMessageKey, exception.Message);
			Add(HttpErrorKeys.ExceptionTypeKey, exception.GetType().FullName);
			Add(HttpErrorKeys.StackTraceKey, exception.StackTrace);
			if (exception.InnerException != null)
			{
				Add(HttpErrorKeys.InnerExceptionKey, new HttpError(exception.InnerException, includeErrorDetail));
			}
		}
	}

	public HttpError(ModelStateDictionary modelState, bool includeErrorDetail)
		: this()
	{
		if (modelState == null)
		{
			throw Error.ArgumentNull("modelState");
		}
		if (modelState.IsValid)
		{
			throw Error.Argument("modelState", SRResources.ValidModelState);
		}
		Message = SRResources.BadRequest;
		HttpError httpError = new HttpError();
		foreach (KeyValuePair<string, ModelState> item in modelState)
		{
			string key = item.Key;
			ModelErrorCollection errors = item.Value.Errors;
			if (errors == null || errors.Count <= 0)
			{
				continue;
			}
			IEnumerable<string> value = errors.Select(delegate(ModelError error)
			{
				if (includeErrorDetail && error.Exception != null)
				{
					return error.Exception.Message;
				}
				return (!string.IsNullOrEmpty(error.ErrorMessage)) ? error.ErrorMessage : SRResources.ErrorOccurred;
			}).ToArray();
			httpError.Add(key, value);
		}
		Add(HttpErrorKeys.ModelStateKey, httpError);
	}

	internal HttpError(string message, string messageDetail)
		: this(message)
	{
		if (messageDetail == null)
		{
			throw Error.ArgumentNull("message");
		}
		Add(HttpErrorKeys.MessageDetailKey, messageDetail);
	}

	public TValue GetPropertyValue<TValue>(string key)
	{
		if (this.TryGetValue<TValue>(key, out var value))
		{
			return value;
		}
		return default(TValue);
	}

	XmlSchema IXmlSerializable.GetSchema()
	{
		return null;
	}

	void IXmlSerializable.ReadXml(XmlReader reader)
	{
		if (reader.IsEmptyElement)
		{
			reader.Read();
			return;
		}
		reader.ReadStartElement();
		while (reader.NodeType != XmlNodeType.EndElement)
		{
			string key = XmlConvert.DecodeName(reader.LocalName);
			string value = reader.ReadInnerXml();
			Add(key, value);
			reader.MoveToContent();
		}
		reader.ReadEndElement();
	}

	void IXmlSerializable.WriteXml(XmlWriter writer)
	{
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<string, object> current = enumerator.Current;
			string key = current.Key;
			object value = current.Value;
			writer.WriteStartElement(XmlConvert.EncodeLocalName(key));
			if (value != null)
			{
				if (!(value is HttpError httpError))
				{
					writer.WriteValue(value);
				}
				else
				{
					((IXmlSerializable)httpError).WriteXml(writer);
				}
			}
			writer.WriteEndElement();
		}
	}
}
