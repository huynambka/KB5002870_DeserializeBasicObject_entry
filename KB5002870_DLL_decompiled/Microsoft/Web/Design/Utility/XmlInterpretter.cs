using System;
using System.IO;
using System.Reflection;
using System.Xml;

namespace Microsoft.Web.Design.Utility;

public abstract class XmlInterpretter : XmlTextReader
{
	private XmlInterpretterContext _currentContext;

	private string _errorMessage;

	private bool _hold;

	internal XmlInterpretterContext CurrentContext
	{
		get
		{
			return _currentContext;
		}
		set
		{
			_currentContext = value;
			if (_currentContext != null)
			{
				_currentContext.Initialize(this);
			}
		}
	}

	internal string ErrorMessage => _errorMessage;

	internal XmlInterpretter(string xmlString)
		: base(new StringReader(xmlString))
	{
		base.DtdProcessing = DtdProcessing.Prohibit;
	}

	internal XmlInterpretter(StringReader xmlStringReader)
		: base(xmlStringReader)
	{
		base.DtdProcessing = DtdProcessing.Prohibit;
	}

	internal XmlInterpretter(Stream xmlStream)
		: base(xmlStream)
	{
		base.DtdProcessing = DtdProcessing.Prohibit;
	}

	internal void Hold()
	{
		_hold = true;
	}

	protected bool ParseXmlLoop()
	{
		bool result = false;
		try
		{
			Read();
			while (!EOF)
			{
				if (CurrentContext == null)
				{
					throw new Exception("Expected end of file");
				}
				switch (NodeType)
				{
				case XmlNodeType.Element:
				{
					HandleStartElement(Name);
					for (bool flag = MoveToFirstAttribute(); flag && !_hold; flag = MoveToNextAttribute())
					{
						HandleAttribute(Name, Value);
					}
					if (!_hold)
					{
						DoneReadingAttributes();
					}
					MoveToElement();
					if (IsEmptyElement && !_hold)
					{
						HandleEndElement(Name);
					}
					break;
				}
				case XmlNodeType.EndElement:
					HandleEndElement(Name);
					break;
				case XmlNodeType.Text:
					HandleText(Value);
					break;
				}
				if (_hold)
				{
					_hold = false;
				}
				else
				{
					Read();
				}
			}
			if (CurrentContext != null)
			{
				throw new Exception("Unexpected end of file");
			}
			result = true;
		}
		catch (TargetInvocationException ex)
		{
			if (ex.InnerException != null)
			{
				_errorMessage = ex.InnerException.Message;
			}
			else
			{
				_errorMessage = ex.Message;
			}
		}
		catch (NullReferenceException ex2)
		{
			Exception ex3 = ex2;
			if (ex2.InnerException != null)
			{
				ex3 = ex2.InnerException;
			}
			_errorMessage = ex3.Message + "\n" + ex3.StackTrace;
		}
		catch (Exception ex4)
		{
			_errorMessage = ex4.Message;
		}
		return result;
	}

	private void HandleStartElement(string elementName)
	{
		try
		{
			CurrentContext.HandleStartElement(elementName);
		}
		catch (Exception e)
		{
			if (!CurrentContext.HandleException(e))
			{
				throw;
			}
		}
	}

	private void HandleEndElement(string elementName)
	{
		try
		{
			CurrentContext.HandleEndElement(elementName);
		}
		catch (Exception e)
		{
			if (!CurrentContext.HandleException(e))
			{
				throw;
			}
		}
	}

	private void HandleAttribute(string attributeName, string attributeValue)
	{
		try
		{
			CurrentContext.HandleAttribute(attributeName, attributeValue);
		}
		catch (Exception e)
		{
			if (!CurrentContext.HandleException(e))
			{
				throw;
			}
		}
	}

	private void DoneReadingAttributes()
	{
		try
		{
			CurrentContext.DoneReadingAttributes();
		}
		catch (Exception e)
		{
			if (!CurrentContext.HandleException(e))
			{
				throw;
			}
		}
	}

	private void HandleText(string text)
	{
		try
		{
			CurrentContext.HandleText(text);
		}
		catch (Exception e)
		{
			if (!CurrentContext.HandleException(e))
			{
				throw;
			}
		}
	}
}
