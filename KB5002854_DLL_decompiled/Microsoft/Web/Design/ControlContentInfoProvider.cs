using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Web.UI;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

public sealed class ControlContentInfoProvider : IWebControlContentInfoProvider
{
	private struct TagContentScope
	{
		public string _fullTagName;

		public string _tagName;

		public Type _type;

		public PropertyDescriptor _propDescriptor;

		public ControlContentType _contentType;
	}

	private const int HAS_DEFAULT_PROPERTY = 99999;

	private RegisterDirectiveManager _registerDirectiveManager;

	private IRemoteAuthoringService _remoteAuthoringService;

	private Stack<TagContentScope> _stkTagTypeContent;

	private Type GetObjectTypeFromTag(string fullTagName)
	{
		if (_registerDirectiveManager == null)
		{
			throw new Exception("No RegisterDirectiveManager");
		}
		string tagPrefix = null;
		string text = null;
		if (!string.IsNullOrEmpty(fullTagName))
		{
			int num = fullTagName.IndexOf(':');
			if (num >= 0)
			{
				tagPrefix = fullTagName.Substring(0, num);
				text = fullTagName.Substring(num + 1);
			}
		}
		Type type = null;
		type = _registerDirectiveManager.GetCustomControlType(tagPrefix, text);
		if (type == null && !_remoteAuthoringService.ShouldUseLocalControl(type))
		{
			TagPrefixRegisterDirectiveCollection registerDirectivesForTagPrefix = _registerDirectiveManager.GetRegisterDirectivesForTagPrefix(tagPrefix);
			if (registerDirectivesForTagPrefix == null)
			{
				return type;
			}
			foreach (RegisterDirective item in registerDirectivesForTagPrefix)
			{
				string text2 = null;
				string text3 = null;
				if (item.IsUserControl)
				{
					if (string.Compare(item.TagName, text, ignoreCase: true, CultureInfo.InvariantCulture) != 0)
					{
						continue;
					}
					text2 = typeof(UserControl).FullName;
					text3 = typeof(UserControl).Assembly.FullName;
				}
				else
				{
					if (item.Assembly == null)
					{
						continue;
					}
					text2 = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { item.Namespace, text });
					text3 = item.Assembly;
				}
				IRemoteProxyAssembly proxyForAssembly = _remoteAuthoringService.GetProxyForAssembly(text3);
				if (proxyForAssembly != null)
				{
					type = proxyForAssembly.GetProxyType(text2, ignoreCase: true);
				}
			}
		}
		return type;
	}

	private int GetContentTypeFromControlType(Type controlType)
	{
		if (controlType == null)
		{
			return 9;
		}
		ParseChildrenAttribute parseChildrenAttribute = null;
		PersistChildrenAttribute persistChildrenAttribute = null;
		object obj = null;
		System.ComponentModel.AttributeCollection attributes = TypeDescriptor.GetAttributes(controlType);
		obj = attributes[typeof(PersistChildrenAttribute)];
		if (obj is PersistChildrenAttribute { UsesCustomPersistence: not false })
		{
			return 4;
		}
		obj = attributes[typeof(ParseChildrenAttribute)];
		parseChildrenAttribute = obj as ParseChildrenAttribute;
		if (parseChildrenAttribute != null)
		{
			if (!parseChildrenAttribute.ChildrenAsProperties)
			{
				Type[] types = new Type[1] { typeof(object) };
				MethodInfo method = controlType.GetMethod("AddParsedSubObject", types);
				if (method != null && method.DeclaringType != typeof(Control))
				{
					return 4;
				}
			}
			else
			{
				PropertyInfo[] properties = controlType.GetProperties();
				foreach (PropertyInfo propertyInfo in properties)
				{
					if (propertyInfo.PropertyType == typeof(string))
					{
						System.ComponentModel.AttributeCollection attributes2 = TypeDescriptor.GetAttributes(propertyInfo.PropertyType);
						PersistenceModeAttribute persistenceModeAttribute = (PersistenceModeAttribute)attributes2[typeof(PersistenceModeAttribute)];
						if (persistenceModeAttribute != null && (persistenceModeAttribute.Mode == PersistenceMode.EncodedInnerDefaultProperty || persistenceModeAttribute.Mode == PersistenceMode.InnerDefaultProperty))
						{
							return 4;
						}
					}
				}
			}
		}
		bool flag = false;
		Type typeFromHandle = typeof(IParserAccessor);
		if (typeFromHandle.IsAssignableFrom(controlType))
		{
			flag = false;
			if (parseChildrenAttribute == null)
			{
				flag = false;
			}
			else if (parseChildrenAttribute.ChildrenAsProperties)
			{
				flag = true;
			}
			else if (parseChildrenAttribute.ChildControlType != typeof(Control))
			{
				flag = true;
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			string defaultProperty = parseChildrenAttribute.DefaultProperty;
			if (!string.IsNullOrEmpty(defaultProperty))
			{
				return 99999;
			}
			PropertyInfo[] properties2 = controlType.GetProperties();
			foreach (PropertyInfo propertyInfo2 in properties2)
			{
				PropertyDescriptorCollection properties3 = TypeDescriptor.GetProperties(propertyInfo2.DeclaringType);
				PropertyDescriptor propertyDescriptor = properties3[propertyInfo2.Name];
				System.ComponentModel.AttributeCollection attributeCollection = ((propertyDescriptor != null) ? propertyDescriptor.Attributes : TypeDescriptor.GetAttributes(propertyInfo2.PropertyType));
				PersistenceModeAttribute persistenceModeAttribute2 = (PersistenceModeAttribute)attributeCollection[typeof(PersistenceModeAttribute)];
				if (persistenceModeAttribute2 != null)
				{
					if (persistenceModeAttribute2.Mode == PersistenceMode.InnerDefaultProperty || persistenceModeAttribute2.Mode == PersistenceMode.InnerProperty)
					{
						return 2;
					}
					if (persistenceModeAttribute2.Mode == PersistenceMode.EncodedInnerDefaultProperty)
					{
						return 3;
					}
				}
			}
			return 10;
		}
		return 3;
	}

	private PropertyDescriptor GetPropertyDescriptorFromTag(Type objectType, string tagName)
	{
		if (objectType == null || string.IsNullOrEmpty(tagName))
		{
			return null;
		}
		PropertyDescriptor propertyDescriptor = null;
		PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(objectType);
		return properties[tagName];
	}

	private PropertyDescriptor GetPropertyDescriptorFromTag(PropertyDescriptor parentPropertyDescriptor, string tagName)
	{
		if (parentPropertyDescriptor == null || string.IsNullOrEmpty(tagName))
		{
			return null;
		}
		PropertyDescriptor propertyDescriptor = null;
		PropertyDescriptorCollection childProperties = parentPropertyDescriptor.GetChildProperties();
		return childProperties[tagName];
	}

	private ControlContentType GetPropertyTypeFromDescriptor(PropertyDescriptor pd)
	{
		if (pd == null)
		{
			return ControlContentType.Unknown;
		}
		ControlContentType controlContentType = ControlContentType.Unknown;
		System.ComponentModel.AttributeCollection attributes = pd.Attributes;
		ControlBuilderAttribute controlBuilderAttribute = (ControlBuilderAttribute)attributes[typeof(ControlBuilderAttribute)];
		if (controlBuilderAttribute != null && controlBuilderAttribute.BuilderType != null)
		{
			return ControlContentType.SpecialControl;
		}
		if (pd.PropertyType == typeof(ITemplate))
		{
			return ControlContentType.TemplateProperty;
		}
		if (typeof(ICollection).IsAssignableFrom(pd.PropertyType))
		{
			return ControlContentType.CollectionProperty;
		}
		if (pd.PropertyType == typeof(string))
		{
			return ControlContentType.StringProperty;
		}
		Type propertyType = pd.PropertyType;
		PropertyInfo[] properties = propertyType.GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			PropertyDescriptorCollection properties2 = TypeDescriptor.GetProperties(propertyInfo.DeclaringType);
			PropertyDescriptor propertyDescriptor = properties2[propertyInfo.Name];
			System.ComponentModel.AttributeCollection attributeCollection = ((propertyDescriptor != null) ? propertyDescriptor.Attributes : TypeDescriptor.GetAttributes(propertyInfo.PropertyType));
			PersistenceModeAttribute persistenceModeAttribute = (PersistenceModeAttribute)attributeCollection[typeof(PersistenceModeAttribute)];
			if (persistenceModeAttribute != null)
			{
				if (persistenceModeAttribute.Mode == PersistenceMode.InnerDefaultProperty || persistenceModeAttribute.Mode == PersistenceMode.InnerProperty)
				{
					return ControlContentType.ComplexProperty;
				}
				if (persistenceModeAttribute.Mode == PersistenceMode.EncodedInnerDefaultProperty)
				{
					return ControlContentType.TemplateProperty;
				}
			}
		}
		return ControlContentType.Empty;
	}

	void IWebControlContentInfoProvider.Initialize(IWebRegisterDirectiveManager registerDirectiveManager, IRemoteAuthoringService remoteAuthoringService)
	{
		RegisterDirectiveManager registerDirectiveManager2 = registerDirectiveManager as RegisterDirectiveManager;
		_registerDirectiveManager = registerDirectiveManager2;
		_remoteAuthoringService = remoteAuthoringService;
		TagContentScope item = new TagContentScope
		{
			_tagName = "",
			_type = null,
			_propDescriptor = null,
			_contentType = ControlContentType.ContainerControl
		};
		_stkTagTypeContent = new Stack<TagContentScope>();
		_stkTagTypeContent.Push(item);
	}

	void IWebControlContentInfoProvider.Dispose()
	{
		if (_stkTagTypeContent != null)
		{
			_stkTagTypeContent.Clear();
		}
		_registerDirectiveManager = null;
		_stkTagTypeContent = null;
	}

	void IWebControlContentInfoProvider.Reset()
	{
		if (_stkTagTypeContent != null)
		{
			_stkTagTypeContent.Clear();
		}
		else
		{
			_stkTagTypeContent = new Stack<TagContentScope>();
		}
		TagContentScope item = new TagContentScope
		{
			_tagName = "",
			_type = null,
			_propDescriptor = null,
			_contentType = ControlContentType.ContainerControl
		};
		_stkTagTypeContent.Push(item);
	}

	void IWebControlContentInfoProvider.ResetRegisterDirectiveManager(IWebRegisterDirectiveManager registerDirectiveManager)
	{
		if (registerDirectiveManager is RegisterDirectiveManager registerDirectiveManager2)
		{
			_registerDirectiveManager = registerDirectiveManager2;
		}
	}

	string IWebControlContentInfoProvider.PeekCurrentTagName()
	{
		if (_stkTagTypeContent == null)
		{
			throw new Exception("No Stack");
		}
		return _stkTagTypeContent.Peek()._fullTagName;
	}

	ControlContentType IWebControlContentInfoProvider.PushTag(string fullTagName)
	{
		if (string.IsNullOrEmpty(fullTagName))
		{
			return ControlContentType.Unknown;
		}
		if (_stkTagTypeContent == null)
		{
			throw new Exception("No Stack");
		}
		if (_registerDirectiveManager == null)
		{
			throw new Exception("No RegisterDirectiveManager");
		}
		TagContentScope tagContentScope = _stkTagTypeContent.Peek();
		TagContentScope item = default(TagContentScope);
		int num = fullTagName.IndexOf(':');
		string text = ((num < 0) ? fullTagName : fullTagName.Substring(num + 1));
		if (!CodeGenerator.IsValidLanguageIndependentIdentifier(text))
		{
			return ControlContentType.Unknown;
		}
		item._fullTagName = fullTagName;
		item._tagName = text;
		item._contentType = ControlContentType.Unknown;
		switch (tagContentScope._contentType)
		{
		case ControlContentType.ContainerControl:
		case ControlContentType.TemplateProperty:
		case ControlContentType.CollectionProperty:
			item._type = GetObjectTypeFromTag(fullTagName);
			if (item._type != null)
			{
				item._contentType = (ControlContentType)GetContentTypeFromControlType(item._type);
			}
			if (item._contentType == (ControlContentType)99999)
			{
				item._contentType = ControlContentType.Unknown;
				System.ComponentModel.AttributeCollection attributes = TypeDescriptor.GetAttributes(item._type);
				ParseChildrenAttribute parseChildrenAttribute = (ParseChildrenAttribute)attributes[typeof(ParseChildrenAttribute)];
				if (parseChildrenAttribute != null)
				{
					string defaultProperty = parseChildrenAttribute.DefaultProperty;
					if (!string.IsNullOrEmpty(defaultProperty))
					{
						item._propDescriptor = GetPropertyDescriptorFromTag(item._type, defaultProperty);
						if (item._propDescriptor != null)
						{
							System.ComponentModel.AttributeCollection attributes2 = item._propDescriptor.Attributes;
							PersistenceModeAttribute persistenceModeAttribute = (PersistenceModeAttribute)attributes2[typeof(PersistenceModeAttribute)];
							if (persistenceModeAttribute != null && persistenceModeAttribute.Mode == PersistenceMode.EncodedInnerDefaultProperty)
							{
								item._contentType = ControlContentType.ContainerControl;
							}
							else
							{
								item._contentType = GetPropertyTypeFromDescriptor(item._propDescriptor);
							}
						}
					}
					else
					{
						item._contentType = ControlContentType.Unknown;
					}
				}
				else
				{
					item._contentType = ControlContentType.SpecialControl;
				}
			}
			_stkTagTypeContent.Push(item);
			break;
		case ControlContentType.InnerProperties:
		case ControlContentType.ComplexProperty:
			if (!string.IsNullOrEmpty(text))
			{
				if (tagContentScope._contentType == ControlContentType.InnerProperties && tagContentScope._type != null)
				{
					item._propDescriptor = GetPropertyDescriptorFromTag(tagContentScope._type, text);
				}
				else if (tagContentScope._contentType == ControlContentType.ComplexProperty && tagContentScope._propDescriptor != null)
				{
					item._propDescriptor = GetPropertyDescriptorFromTag(tagContentScope._propDescriptor, text);
				}
				if (item._propDescriptor != null)
				{
					item._contentType = GetPropertyTypeFromDescriptor(item._propDescriptor);
				}
			}
			_stkTagTypeContent.Push(item);
			break;
		case ControlContentType.SpecialControl:
		case ControlContentType.StringProperty:
		case ControlContentType.Unknown:
			throw new Exception(string.Concat("Current Scope is", tagContentScope._contentType, "ContentInfoProvider will not push anything under this scope on its stack"));
		}
		return item._contentType;
	}

	ControlContentType IWebControlContentInfoProvider.PopTag()
	{
		if (_stkTagTypeContent == null)
		{
			throw new Exception("No Stack");
		}
		if (_registerDirectiveManager == null)
		{
			throw new Exception("No RegisterDirectiveManager");
		}
		string fullTagName = _stkTagTypeContent.Peek()._fullTagName;
		if (string.IsNullOrEmpty(fullTagName))
		{
			throw new Exception("Could not find a tag on the stack");
		}
		_stkTagTypeContent.Pop();
		return _stkTagTypeContent.Peek()._contentType;
	}
}
