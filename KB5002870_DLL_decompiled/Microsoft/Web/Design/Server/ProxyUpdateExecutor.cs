using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.Web.Design.Interop;
using Microsoft.Web.Design.Utility;

namespace Microsoft.Web.Design.Server;

public class ProxyUpdateExecutor : XmlInterpretter
{
	private sealed class UpdateTransactionContext : XmlRootTagContext
	{
		private XmlWriter _responseWriter;

		private IServerWebApplication _webApplication;

		internal UpdateTransactionContext(XmlWriter responseWriter, IServerWebApplication webApplication)
			: base("UpdateTransaction")
		{
			_responseWriter = responseWriter;
			_webApplication = webApplication;
		}

		internal override bool HandleStartElement(string elementName)
		{
			if (base.HandleStartElement(elementName))
			{
				_responseWriter.WriteStartElement("UpdateResponse");
				return true;
			}
			if (elementName == "Update")
			{
				PushParseContext(new BaseUpdateContext(_responseWriter, _webApplication));
				return true;
			}
			UnexpectedTag(elementName);
			return false;
		}

		internal override bool HandleEndElement(string elementName)
		{
			base.HandleEndElement(elementName);
			_responseWriter.WriteEndElement();
			return true;
		}
	}

	private sealed class BaseUpdateContext : XmlInterpretterContext
	{
		private IServerWebApplication _webApplication;

		private ArrayList _expandos = new ArrayList();

		private XmlWriter _responseWriter;

		private string _updateType;

		internal BaseUpdateContext(XmlWriter responseWriter, IServerWebApplication webApplication)
			: base("Update")
		{
			_responseWriter = responseWriter;
			_webApplication = webApplication;
		}

		internal override void HandleAttribute(string attributeName, string attributeValue)
		{
			if (attributeName == "Type")
			{
				_updateType = attributeValue;
			}
			else
			{
				_expandos.Add(new DictionaryEntry(attributeName, attributeValue));
			}
		}

		internal override void DoneReadingAttributes()
		{
			if (_updateType != null)
			{
				if (_updateType == "Document")
				{
					ReplaceParseContext(new DocumentUpdateContext(_responseWriter, _webApplication));
				}
				else
				{
					ThrowError(SR.GetString(SR.Ids.RemoteClientRequestRequestError, CultureInfo.CurrentUICulture));
				}
			}
			else
			{
				ThrowError(SR.GetString(SR.Ids.RemoteClientRequestRequestError, CultureInfo.CurrentUICulture));
			}
			_responseWriter.WriteStartElement("Update");
			foreach (DictionaryEntry expando in _expandos)
			{
				_responseWriter.WriteAttributeString(expando.Key as string, expando.Value as string);
			}
		}
	}

	private sealed class DocumentUpdateContext : XmlInterpretterContext
	{
		private DocumentContext _documentContext;

		private IServerWebApplication _webApplication;

		private XmlWriter _responseWriter;

		internal DocumentUpdateContext(XmlWriter responseWriter, IServerWebApplication webApplication)
			: base("Update")
		{
			_responseWriter = responseWriter;
			_webApplication = webApplication;
		}

		internal override bool HandleStartElement(string elementName)
		{
			if (elementName == "Document" && _documentContext == null)
			{
				_documentContext = new DocumentContext(_responseWriter, _webApplication);
				PushParseContext(_documentContext);
			}
			else
			{
				if (!(elementName == "Actions") || _documentContext == null)
				{
					UnexpectedTag(elementName);
					return false;
				}
				PushParseContext(new ActionsContext(_documentContext.Document));
			}
			return true;
		}

		internal override bool HandleEndElement(string elementName)
		{
			base.HandleEndElement(elementName);
			_responseWriter.WriteEndElement();
			((IServerDocumentDesigner)_documentContext.Document).Destroy();
			return true;
		}

		internal override bool HandleException(Exception e)
		{
			((IServerDocumentDesigner)_documentContext.Document).Destroy();
			return base.HandleException(e);
		}
	}

	private sealed class DocumentContext : XmlInterpretterContext
	{
		private XmlWriter _responseWriter;

		private IServerWebApplication _webApplication;

		private ServerDocument _document;

		private string _documentUrl;

		private string _webUrl = string.Empty;

		private string _contextUrl;

		internal ServerDocument Document => _document;

		internal DocumentContext(XmlWriter responseWriter, IServerWebApplication webApplication)
			: base("Document")
		{
			_responseWriter = responseWriter;
			_webApplication = webApplication;
		}

		internal override void HandleAttribute(string attributeName, string attributeValue)
		{
			switch (attributeName)
			{
			case "Url":
				_documentUrl = attributeValue;
				break;
			case "WebUrl":
				_webUrl = attributeValue;
				break;
			case "ContextUrl":
				_contextUrl = attributeValue;
				break;
			}
		}

		internal override void DoneReadingAttributes()
		{
			if (_documentUrl == null)
			{
				ThrowError(SR.GetString(SR.Ids.RemoteClientRequestRequestError, CultureInfo.CurrentUICulture));
			}
			_document = new ServerDocument(_documentUrl, _webUrl, _contextUrl, _webApplication);
			_document.Response = _responseWriter;
		}

		internal override bool HandleStartElement(string elementName)
		{
			if (elementName == "Control")
			{
				PushParseContext(new ControlContext(_document));
				return true;
			}
			if (elementName == "Register")
			{
				PushParseContext(new RegisterDirectiveContext(_document));
				return true;
			}
			UnexpectedTag(elementName);
			return false;
		}

		internal override bool HandleEndElement(string elementName)
		{
			base.HandleEndElement(elementName);
			((IServerDocumentDesigner)_document).OnLoadComplete(bForce: false);
			return true;
		}
	}

	private sealed class ControlContext : XmlInterpretterContext
	{
		private RegionContext _region;

		private ServerDocument _document;

		private ServerElement _element;

		private UpdateElementMarkup _markup = new UpdateElementMarkup();

		private bool _needsPreview;

		private bool _forceUseDesigner;

		internal ControlContext(ServerDocument document)
			: base("Control")
		{
			_document = document;
		}

		internal ControlContext(ServerDocument document, RegionContext region)
			: base("Control")
		{
			_document = document;
			_region = region;
		}

		internal override void HandleAttribute(string attributeName, string attributeValue)
		{
			if (attributeName == "NeedsPreview")
			{
				_needsPreview = Convert.ToBoolean(attributeValue, CultureInfo.InvariantCulture);
			}
			else if (attributeName == "ForceUseDesigner")
			{
				_forceUseDesigner = Convert.ToBoolean(attributeValue, CultureInfo.InvariantCulture);
			}
			else
			{
				_markup.HandleAttributeFromUpdateXml(attributeName, attributeValue);
			}
		}

		internal override void DoneReadingAttributes()
		{
			if (!_markup.Validate())
			{
				ThrowError(SR.GetString(SR.Ids.RemoteClientRequestRequestError, CultureInfo.CurrentUICulture));
			}
			if (_region == null)
			{
				_element = ((IServerDocumentDesigner)_document).CreateElementDesigner((IServerElementMarkup)_markup, _forceUseDesigner) as ServerElement;
			}
			else
			{
				_element = ((IServerDocumentDesigner)_document).CreateNestedElementDesigner((IServerElementMarkup)_markup, (IServerElementDesigner)_region.ParentElement, _region.RegionIndex, _forceUseDesigner) as ServerElement;
			}
			if (!_needsPreview)
			{
				_element.ForgetDesignTimeHtml();
			}
			if (_element == null)
			{
				SkipElement();
			}
		}

		internal override bool HandleStartElement(string elementName)
		{
			if (elementName == "Region")
			{
				PushParseContext(new RegionContext(_document, _element));
			}
			else
			{
				UnexpectedTag(elementName);
			}
			return false;
		}
	}

	private sealed class RegionContext : XmlInterpretterContext
	{
		private ServerDocument _document;

		private ServerElement _parentElement;

		private int _regionIndex = -1;

		internal ServerElement ParentElement => _parentElement;

		internal int RegionIndex => _regionIndex;

		internal RegionContext(ServerDocument document, ServerElement element)
			: base("Region")
		{
			_document = document;
			_parentElement = element;
		}

		internal override void HandleAttribute(string attributeName, string attributeValue)
		{
			if (attributeName == "Index")
			{
				_regionIndex = Convert.ToInt32(attributeValue, CultureInfo.InvariantCulture);
			}
		}

		internal override void DoneReadingAttributes()
		{
			if (_regionIndex < 0)
			{
				ThrowError("Regions element requires an Index attribute");
			}
		}

		internal override bool HandleStartElement(string elementName)
		{
			if (elementName == "Control")
			{
				PushParseContext(new ControlContext(_document, this));
			}
			else
			{
				UnexpectedTag(elementName);
			}
			return true;
		}
	}

	private sealed class RegisterDirectiveContext : XmlInterpretterContext
	{
		private IServerDocumentDesigner _document;

		private string _tagPrefix;

		private string _tagName;

		private string _src;

		private string _namespace;

		private string _assembly;

		private static readonly Regex AssemblyRegex = new Regex("^[a-zA-Z_][a-zA-Z0-9_.\\s,-=]*$", RegexOptions.Compiled);

		private static readonly Regex NamespaceRegex = new Regex("^[a-zA-Z_][a-zA-Z0-9_]*(\\.[a-zA-Z_][a-zA-Z0-9_]*)*$", RegexOptions.Compiled);

		internal RegisterDirectiveContext(IServerDocumentDesigner document)
			: base("Register")
		{
			_document = document;
		}

		internal override void HandleAttribute(string attributeName, string attributeValue)
		{
			switch (attributeName)
			{
			case "TagPrefix":
				_tagPrefix = attributeValue;
				if (!string.IsNullOrEmpty(_tagPrefix))
				{
					_tagPrefix = _tagPrefix.Trim();
					ValidateNCName(_tagPrefix);
				}
				break;
			case "TagName":
				_tagName = attributeValue;
				if (!string.IsNullOrEmpty(_tagName))
				{
					_tagName = _tagName.Trim();
					ValidateNCName(_tagName);
				}
				break;
			case "Src":
				_src = attributeValue;
				if (!string.IsNullOrEmpty(_src))
				{
					_src = _src.Trim();
					CheckForUnsafeCharacters(_src);
				}
				break;
			case "Namespace":
				_namespace = attributeValue;
				if (!string.IsNullOrEmpty(_namespace))
				{
					_namespace = _namespace.Trim();
					if (!NamespaceRegex.IsMatch(_namespace))
					{
						throw new InvalidOperationException(SR.GetString(SR.Ids.RemoteClientRequestRequestError, CultureInfo.CurrentUICulture));
					}
				}
				break;
			case "Assembly":
				_assembly = attributeValue;
				if (!string.IsNullOrEmpty(_assembly))
				{
					_assembly = _assembly.Trim();
					if (!AssemblyRegex.IsMatch(_assembly))
					{
						throw new InvalidOperationException(SR.GetString(SR.Ids.RemoteClientRequestRequestError, CultureInfo.CurrentUICulture));
					}
				}
				break;
			}
		}

		private static void ValidateNCName(string value)
		{
			try
			{
				XmlConvert.VerifyNCName(value);
			}
			catch (XmlException)
			{
				throw new InvalidOperationException(SR.GetString(SR.Ids.RemoteClientRequestRequestError, CultureInfo.CurrentUICulture));
			}
		}

		private static void CheckForUnsafeCharacters(string value)
		{
			char[] anyOf = new char[13]
			{
				'<', '>', '"', '\'', '&', '#', '%', '@', '\0', '\r',
				'\n', ';', ':'
			};
			if (value.IndexOfAny(anyOf) >= 0)
			{
				throw new InvalidOperationException(SR.GetString(SR.Ids.RemoteClientRequestRequestError, CultureInfo.CurrentUICulture));
			}
		}

		internal override void DoneReadingAttributes()
		{
			if (_tagPrefix != null)
			{
				if (_tagName != null && _src != null && _namespace == null && _assembly == null)
				{
					_document.AddUserControlRegisterDirective(_tagPrefix, _tagName, _src);
					return;
				}
				if (_tagName == null && _src == null && _namespace != null && _assembly != null)
				{
					_document.AddCustomControlRegisterDirective(_tagPrefix, _namespace, _assembly);
					return;
				}
			}
			ThrowError(SR.GetString(SR.Ids.RemoteClientRequestRequestError, CultureInfo.CurrentUICulture));
		}
	}

	private sealed class ActionsContext : XmlInterpretterContext
	{
		private ServerDocument _document;

		internal ActionsContext(ServerDocument document)
			: base("Actions")
		{
			_document = document;
		}

		internal override bool HandleStartElement(string elementName)
		{
			if (elementName == "Method")
			{
				PushParseContext(new ExecuteMethodContext(_document));
			}
			else if (elementName == "Prop")
			{
				PushParseContext(new PropertyContext(_document));
			}
			else
			{
				SkipElement();
			}
			return true;
		}

		internal override bool HandleEndElement(string elementName)
		{
			base.HandleEndElement(elementName);
			for (int i = 0; i < _document.ServerElements.Count; i++)
			{
				ServerElement serverElement = _document.ServerElements[i] as ServerElement;
				serverElement.OnSave();
			}
			return true;
		}
	}

	private sealed class ExecuteMethodContext : ReflectMethodContext
	{
		private ServerDocument _document;

		private string _controlID;

		private object _target;

		private Type _targetType;

		protected override Type MethodTargetType => _targetType;

		protected override object MethodTarget => _target;

		internal ExecuteMethodContext(ServerDocument document)
			: base("Method")
		{
			_document = document;
		}

		protected override object TranslateValue(string value, string valueType)
		{
			if (_document != null && valueType == "(Control)")
			{
				return _document.GetServerElementByUpdateId(value);
			}
			return null;
		}

		internal override void HandleAttribute(string attributeName, string attributeValue)
		{
			if (attributeName == "UpdateID")
			{
				_controlID = attributeValue;
			}
			else
			{
				base.HandleAttribute(attributeName, attributeValue);
			}
		}

		internal override void DoneReadingAttributes()
		{
			if (_controlID == "(Document)")
			{
				_target = _document;
				_targetType = null;
			}
			else
			{
				_target = _document.GetServerElementByUpdateId(_controlID);
				_targetType = typeof(IExecutableServerElementMethods);
			}
			base.DoneReadingAttributes();
		}
	}

	private sealed class PropertyContext : TagWithValueContext
	{
		private ServerDocument _document;

		private string _controlID;

		private bool _fromDesigner;

		private bool _isBound;

		private PropertyDescriptor _descriptor;

		private ExpressionBindingCollection _bindingExpressions;

		private object _target;

		internal PropertyContext(ServerDocument document)
			: base(null, "Prop", prependParentNames: false, valueAsInnerXml: false)
		{
			_document = document;
		}

		internal override void HandleAttribute(string attributeName, string attributeValue)
		{
			if (attributeName == "UpdateID")
			{
				_controlID = attributeValue;
			}
			else if (attributeName == "Source")
			{
				switch (attributeValue)
				{
				case "Control":
					_fromDesigner = false;
					break;
				case "Designer":
					_fromDesigner = true;
					break;
				case "Bound":
					_fromDesigner = false;
					_isBound = true;
					break;
				default:
					SkipElement();
					break;
				}
			}
			else
			{
				base.HandleAttribute(attributeName, attributeValue);
			}
		}

		internal override void DoneReadingAttributes()
		{
			ServerElement serverElementByUpdateId = _document.GetServerElementByUpdateId(_controlID);
			if (_target == null)
			{
				if (_controlID == null)
				{
					SkipElement();
					return;
				}
				if (serverElementByUpdateId == null)
				{
					SkipElement();
					return;
				}
				_target = serverElementByUpdateId.Designer.GetControl();
			}
			base.DoneReadingAttributes();
			_bindingExpressions = ((IExpressionsAccessor)_target).Expressions;
			_bindingExpressions.Remove(base.Name);
			if (_isBound)
			{
				_descriptor = TypeDescriptor.GetProperties(_target)[base.Name];
			}
			if (_fromDesigner)
			{
				_descriptor = TypeDescriptor.GetProperties(_target)[base.Name];
			}
			else
			{
				_descriptor = TypeDescriptor.GetProperties(_target.GetType())[base.Name];
			}
			if (_descriptor == null)
			{
				SkipElement();
				return;
			}
			if (base.Value != null && !_descriptor.IsReadOnly)
			{
				switch (base.Value[0])
				{
				case 'T':
					if (_isBound)
					{
						string text = base.Value.Substring(2);
						int num = text.IndexOf(':');
						string expression = text.Substring(num + 1);
						text = text.Substring(0, num);
						ExpressionBinding binding = new ExpressionBinding(base.Name, _descriptor.PropertyType, text, expression);
						_bindingExpressions.Add(binding);
						_descriptor.SetValue(_target, string.Empty);
					}
					else if (serverElementByUpdateId != null && _target is WebPart && (_descriptor.Name == "Height" || _descriptor.Name == "Width") && DocumentDesigner.IsWSSWebPartType(_target.GetType()))
					{
						WebPart webPart = _target as WebPart;
						UnitConverter unitConverter = new UnitConverter();
						Unit unit = (Unit)unitConverter.ConvertFromString(null, CultureInfo.InvariantCulture, base.Value.Substring(2));
						if (_descriptor.Name == "Height")
						{
							webPart.Height = unit;
						}
						else
						{
							webPart.Width = unit;
						}
						((IWebElement)serverElementByUpdateId).SetAttribute(_descriptor.Name, base.Value.Substring(2));
						((IControlDesignerView)serverElementByUpdateId.Designer).Update();
					}
					else
					{
						_descriptor.SetValue(_target, _descriptor.Converter.ConvertFromInvariantString(base.Value.Substring(2)));
					}
					SkipElement();
					return;
				}
			}
			if (!_descriptor.Converter.GetPropertiesSupported())
			{
				SkipElement();
			}
		}

		internal override bool HandleEndElement(string elementName)
		{
			base.HandleEndElement(elementName);
			SetChildProperties(_descriptor.GetValue(_target), _descriptor, this);
			if (_target is Control)
			{
				Control control = _target as Control;
				((IComponentChangeService)control.Site.GetService(typeof(IComponentChangeService)))?.OnComponentChanged(control, _descriptor, null, null);
			}
			return true;
		}

		private void SetChildProperties(object target, PropertyDescriptor pd, TagWithValueContext valueTag)
		{
			if (!pd.Converter.GetPropertiesSupported())
			{
				return;
			}
			PropertyDescriptorCollection childProperties = pd.GetChildProperties();
			foreach (TagWithValueContext childValue in valueTag.ChildValues)
			{
				PropertyDescriptor propertyDescriptor = childProperties[childValue.Name];
				if (childValue.Value != null && !propertyDescriptor.IsReadOnly)
				{
					if (childValue.Value.Length > 2)
					{
						switch (childValue.Value[0])
						{
						case 'T':
							propertyDescriptor.SetValue(target, propertyDescriptor.Converter.ConvertFromInvariantString(childValue.Value.Substring(2)));
							continue;
						}
					}
					else
					{
						propertyDescriptor.ResetValue(target);
					}
				}
				if (propertyDescriptor.Converter.GetPropertiesSupported())
				{
					SetChildProperties(propertyDescriptor.GetValue(target), propertyDescriptor, childValue);
				}
			}
		}
	}

	private ProxyUpdateExecutor(string updateXml)
		: base(updateXml)
	{
	}

	public static void Execute(string updateXml, string filename, Encoding encoding, IServerWebApplication webApplication)
	{
		XmlTextWriter xmlTextWriter = new XmlTextWriter(filename, encoding);
		xmlTextWriter.QuoteChar = '\'';
		ProxyUpdateExecutor proxyUpdateExecutor = new ProxyUpdateExecutor(updateXml);
		proxyUpdateExecutor.Execute(xmlTextWriter, webApplication);
	}

	public static void Execute(string updateXml, TextWriter w, IServerWebApplication webApplication)
	{
		XmlTextWriter xmlTextWriter = new XmlTextWriter(w);
		xmlTextWriter.QuoteChar = '\'';
		ProxyUpdateExecutor proxyUpdateExecutor = new ProxyUpdateExecutor(updateXml);
		proxyUpdateExecutor.Execute(xmlTextWriter, webApplication);
	}

	public static void Execute(string updateXml, Stream w, Encoding encoding, IServerWebApplication webApplication)
	{
		XmlTextWriter xmlTextWriter = new XmlTextWriter(w, encoding);
		xmlTextWriter.QuoteChar = '\'';
		ProxyUpdateExecutor proxyUpdateExecutor = new ProxyUpdateExecutor(updateXml);
		proxyUpdateExecutor.Execute(xmlTextWriter, webApplication);
	}

	private void Execute(XmlWriter xmlWriter, IServerWebApplication webApplication)
	{
		base.CurrentContext = new UpdateTransactionContext(xmlWriter, webApplication);
		if (!ParseXmlLoop())
		{
			throw new Exception(base.ErrorMessage);
		}
	}
}
