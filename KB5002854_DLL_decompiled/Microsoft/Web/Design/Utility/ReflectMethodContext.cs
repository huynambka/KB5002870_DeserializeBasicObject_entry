using System;
using System.Collections;
using System.Globalization;
using System.Reflection;

namespace Microsoft.Web.Design.Utility;

internal abstract class ReflectMethodContext : XmlInterpretterContext
{
	private sealed class ParameterContext : XmlInterpretterContext
	{
		private string _type;

		private string _value;

		private string _innerValue;

		internal string Type => _type;

		internal string Value
		{
			get
			{
				if (_value == null)
				{
					return _innerValue;
				}
				return _value;
			}
		}

		internal ParameterContext()
			: base("Param")
		{
		}

		private void AppendToInnerValue(string append)
		{
			if (_innerValue == null)
			{
				_innerValue = append;
			}
			else
			{
				_innerValue += append;
			}
		}

		internal override void HandleAttribute(string attributeName, string attributeValue)
		{
			if (attributeName == XmlInterpretterContext.TYPE || attributeName == XmlInterpretterContext.TYPE2)
			{
				_type = attributeValue;
			}
			else if (attributeName == XmlInterpretterContext.TEXT || attributeName == XmlInterpretterContext.TEXT2)
			{
				_value = attributeValue;
			}
		}

		internal override bool HandleStartElement(string elementName)
		{
			if (_type == "xml")
			{
				AppendToInnerValue(SkipElementReturnOuterXml());
				return true;
			}
			return base.HandleStartElement(elementName);
		}

		internal override bool HandleText(string text)
		{
			if (_type == "xml")
			{
				AppendToInnerValue(text);
				return true;
			}
			return base.HandleText(text);
		}
	}

	private string _methodName;

	private MethodInfo _method;

	private ArrayList _parameterContexts;

	private object[] _parameters;

	protected abstract Type MethodTargetType { get; }

	protected abstract object MethodTarget { get; }

	protected string MethodName => _methodName;

	internal ReflectMethodContext(string elementName)
		: base(elementName)
	{
	}

	protected virtual object TranslateValue(string value, string valueType)
	{
		return null;
	}

	internal override bool HandleException(Exception ex)
	{
		return true;
	}

	protected virtual void InvokeMethod()
	{
		try
		{
			_method.Invoke(MethodTarget, _parameters);
		}
		catch (Exception ex)
		{
			if (HandleException(ex))
			{
				throw ex;
			}
		}
	}

	private object GetValue(ParameterContext parameter)
	{
		object obj = TranslateValue(parameter.Value, parameter.Type);
		if (obj != null)
		{
			return obj;
		}
		if (parameter.Type == "string")
		{
			return parameter.Value;
		}
		if (parameter.Type == "int")
		{
			return Convert.ToInt32(parameter.Value, CultureInfo.InvariantCulture);
		}
		if (parameter.Type == "(null)")
		{
			return null;
		}
		ThrowError("Unknown value for Type attribute on Param element");
		return null;
	}

	internal override void HandleAttribute(string attributeName, string attributeValue)
	{
		if (attributeName == XmlInterpretterContext.NAME || attributeName == XmlInterpretterContext.NAME2)
		{
			_methodName = attributeValue;
		}
	}

	internal override void DoneReadingAttributes()
	{
		if (_methodName == null || MethodTarget == null || MethodTargetType == null)
		{
			SkipElement();
			return;
		}
		_method = MethodTargetType.GetMethod(_methodName);
		if (_method == null)
		{
			SkipElement();
		}
	}

	internal override bool HandleStartElement(string elementName)
	{
		if (elementName == "Param")
		{
			if (_parameterContexts == null)
			{
				_parameterContexts = new ArrayList();
			}
			ParameterContext parameterContext = new ParameterContext();
			_parameterContexts.Add(parameterContext);
			PushParseContext(parameterContext);
		}
		else
		{
			UnexpectedTag(elementName);
		}
		return true;
	}

	internal override bool HandleEndElement(string elementName)
	{
		base.HandleEndElement(elementName);
		ParameterInfo[] parameters = _method.GetParameters();
		if (_parameterContexts != null)
		{
			_parameters = new object[_parameterContexts.Count];
			if (parameters.Length != _parameterContexts.Count)
			{
				SkipElement();
				return true;
			}
			for (int i = 0; i < _parameterContexts.Count; i++)
			{
				object value = GetValue((ParameterContext)_parameterContexts[i]);
				if (parameters[i].ParameterType != value.GetType())
				{
					SkipElement();
					return true;
				}
				_parameters[i] = value;
			}
		}
		else
		{
			if (parameters.Length != 0)
			{
				SkipElement();
				return true;
			}
			_parameters = new object[0];
		}
		InvokeMethod();
		return true;
	}
}
