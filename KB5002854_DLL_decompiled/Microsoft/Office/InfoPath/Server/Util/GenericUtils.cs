using System;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.Util;

internal static class GenericUtils
{
	private delegate void XPathAction(XPathNavigator nav);

	private static XPathNavigatorComparer _xpathComparer = new XPathNavigatorComparer();

	internal static XPathNavigatorComparer NavigatorComparer => _xpathComparer;

	internal static bool IsDatatypeValid(SnippetElement snippet, string value)
	{
		if (snippet == null || string.IsNullOrEmpty(value))
		{
			return true;
		}
		EffectiveXmlSchemaDatatype.PersistedEffectiveXmlSchemaDatatype datatypepersisted = snippet.BaseControl.Datatypepersisted;
		if (datatypepersisted == null)
		{
			return true;
		}
		if (datatypepersisted.IsNillable && string.IsNullOrEmpty(value))
		{
			return true;
		}
		XmlSchemaType builtInSimpleType = XmlSchemaType.GetBuiltInSimpleType(XmlSchemaUtility.DatatypeMapReverse[datatypepersisted.EffectiveType]);
		if (builtInSimpleType == null)
		{
			return true;
		}
		try
		{
			object obj = builtInSimpleType.Datatype.ParseValue(value, null, null);
			return obj != null;
		}
		catch (XmlSchemaException)
		{
			return false;
		}
	}

	private static XPathNavigator AppendChild(XPathNavigator nav, XPathAction DoAppend)
	{
		XPathNavigator xPathNavigator = nav.Clone();
		if (xPathNavigator.MoveToFirstChild())
		{
			while (xPathNavigator.MoveToNext())
			{
			}
			DoAppend(nav);
			xPathNavigator.MoveToNext();
		}
		else
		{
			DoAppend(nav);
			xPathNavigator.MoveToFirstChild();
		}
		return xPathNavigator;
	}

	public static XPathNavigator AppendChild(XPathNavigator nav, string newChild)
	{
		return AppendChild(nav, delegate(XPathNavigator xPathNavigator)
		{
			xPathNavigator.AppendChild(newChild);
		});
	}

	public static XPathNavigator AppendChild(XPathNavigator nav, XmlReader newChild)
	{
		return AppendChild(nav, delegate(XPathNavigator xPathNavigator)
		{
			xPathNavigator.AppendChild(newChild);
		});
	}

	public static XPathNavigator AppendChild(XPathNavigator nav, XPathNavigator newChild)
	{
		return AppendChild(nav, delegate(XPathNavigator xPathNavigator)
		{
			xPathNavigator.AppendChild(newChild);
		});
	}

	private static XPathNavigator PrependChild(XPathNavigator nav, XPathAction DoPrepend)
	{
		XPathNavigator xPathNavigator = nav.Clone();
		if (xPathNavigator.MoveToFirstChild())
		{
			xPathNavigator.MoveToParent();
			DoPrepend(nav);
			xPathNavigator.MoveToFirstChild();
		}
		else
		{
			DoPrepend(nav);
			xPathNavigator.MoveToFirstChild();
		}
		return xPathNavigator;
	}

	public static XPathNavigator PrependChild(XPathNavigator nav, string newChild)
	{
		return PrependChild(nav, delegate(XPathNavigator xPathNavigator)
		{
			xPathNavigator.PrependChild(newChild);
		});
	}

	public static XPathNavigator PrependChild(XPathNavigator nav, XmlReader newChild)
	{
		return PrependChild(nav, delegate(XPathNavigator xPathNavigator)
		{
			xPathNavigator.PrependChild(newChild);
		});
	}

	public static XPathNavigator PrependChild(XPathNavigator nav, XPathNavigator newChild)
	{
		return PrependChild(nav, delegate(XPathNavigator xPathNavigator)
		{
			xPathNavigator.PrependChild(newChild);
		});
	}

	private static XPathNavigator InsertBefore(XPathNavigator nav, XPathAction DoInsert)
	{
		XPathNavigator xPathNavigator = nav.Clone();
		if (xPathNavigator.MoveToPrevious())
		{
			DoInsert(nav);
			xPathNavigator.MoveToNext();
		}
		else
		{
			xPathNavigator.MoveToParent();
			DoInsert(nav);
			xPathNavigator.MoveToFirstChild();
		}
		return xPathNavigator;
	}

	public static XPathNavigator InsertBefore(XPathNavigator nav, string newSibling)
	{
		return InsertBefore(nav, delegate(XPathNavigator xPathNavigator)
		{
			xPathNavigator.InsertBefore(newSibling);
		});
	}

	public static XPathNavigator InsertBefore(XPathNavigator nav, XmlReader newSibling)
	{
		return InsertBefore(nav, delegate(XPathNavigator xPathNavigator)
		{
			xPathNavigator.InsertBefore(newSibling);
		});
	}

	public static XPathNavigator InsertBefore(XPathNavigator nav, XPathNavigator newSibling)
	{
		return InsertBefore(nav, delegate(XPathNavigator xPathNavigator)
		{
			xPathNavigator.InsertBefore(newSibling);
		});
	}

	private static XPathNavigator InsertAfter(XPathNavigator nav, XPathAction DoInsert)
	{
		XPathNavigator xPathNavigator = nav.Clone();
		DoInsert(nav);
		xPathNavigator.MoveToNext();
		return xPathNavigator;
	}

	public static XPathNavigator InsertAfter(XPathNavigator nav, string newSibling)
	{
		return InsertAfter(nav, delegate(XPathNavigator xPathNavigator)
		{
			xPathNavigator.InsertAfter(newSibling);
		});
	}

	public static XPathNavigator InsertAfter(XPathNavigator nav, XmlReader newSibling)
	{
		return InsertAfter(nav, delegate(XPathNavigator xPathNavigator)
		{
			xPathNavigator.InsertAfter(newSibling);
		});
	}

	public static XPathNavigator InsertAfter(XPathNavigator nav, XPathNavigator newSibling)
	{
		return InsertAfter(nav, delegate(XPathNavigator xPathNavigator)
		{
			xPathNavigator.InsertAfter(newSibling);
		});
	}

	public static void WriteNode(XmlWriter writer, XPathNavigator nav)
	{
		using ((nav is IGetXmlDocument getXmlDocument) ? new InfoPathXmlDocument.InternalBehaviorPermitted(getXmlDocument.OwningDocument, permitInternalBehavior: true) : null)
		{
			XmlNode xmlNode = (XmlNode)nav.UnderlyingObject;
			xmlNode.WriteTo(writer);
		}
	}

	internal static bool FindMethodOnStack(Type objectType, string methodName)
	{
		StackTrace stackTrace = new StackTrace(0);
		for (int i = 0; i < stackTrace.FrameCount; i++)
		{
			StackFrame frame = stackTrace.GetFrame(i);
			MethodBase method = frame.GetMethod();
			if (method.ReflectedType.FullName == objectType.FullName && method.Module.Assembly.FullName == objectType.Module.Assembly.FullName && (string.IsNullOrEmpty(methodName) || method.Name == methodName))
			{
				return true;
			}
		}
		return false;
	}

	internal static string GetServerTimeZone()
	{
		return DateFormattingInfo.CalculateSPLocalTimeOffset().ToString(CultureInfo.InvariantCulture);
	}

	internal static bool ByteArrayStartsWith(byte[] src1, byte[] src2)
	{
		if (src1 == src2)
		{
			return true;
		}
		if (src1 == null || src2 == null || src1.Length < src2.Length)
		{
			return false;
		}
		for (int i = 0; i < src2.Length; i++)
		{
			if (src1[i] != src2[i])
			{
				return false;
			}
		}
		return true;
	}
}
