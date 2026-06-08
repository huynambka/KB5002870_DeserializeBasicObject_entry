using System;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.Xml;

internal sealed class XmlWriterHost : XmlWriter, IDisposable
{
	private Solution _solution;

	private InfoPathXmlWriter _inner;

	public override WriteState WriteState => _inner.WriteState;

	public override XmlSpace XmlSpace => _inner.XmlSpace;

	public override string XmlLang => _inner.XmlLang;

	internal XmlWriterHost(XmlWriter inner, Solution solution)
	{
		_inner = inner as InfoPathXmlWriter;
		_solution = solution;
	}

	internal static XmlWriterHost Wrap(XmlWriter inner, Solution solution)
	{
		if (inner == null)
		{
			return null;
		}
		if (inner is XmlWriterHost result)
		{
			return result;
		}
		return new XmlWriterHost(inner, solution);
	}

	internal static XmlWriter UnWrap(XmlWriter outer)
	{
		if (!(outer is XmlWriterHost xmlWriterHost))
		{
			return outer;
		}
		return xmlWriterHost._inner;
	}

	public override void WriteStartDocument()
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteStartDocument();
		});
	}

	public override void WriteStartDocument(bool standalone)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteStartDocument(standalone);
		});
	}

	public override void WriteEndDocument()
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteEndDocument();
		});
	}

	public override void WriteDocType(string name, string pubid, string sysid, string subset)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteDocType(name, pubid, sysid, subset);
		});
	}

	public override void WriteStartElement(string prefix, string localName, string ns)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteStartElement(prefix, localName, ns);
		});
	}

	public override void WriteEndElement()
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteEndElement();
		});
	}

	public override void WriteFullEndElement()
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteFullEndElement();
		});
	}

	public override void WriteStartAttribute(string prefix, string localName, string ns)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteStartAttribute(prefix, localName, ns);
		});
	}

	public override void WriteEndAttribute()
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteEndAttribute();
		});
	}

	public override void WriteCData(string text)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteCData(text);
		});
	}

	public override void WriteComment(string text)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteComment(text);
		});
	}

	public override void WriteProcessingInstruction(string name, string text)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteProcessingInstruction(name, text);
		});
	}

	public override void WriteEntityRef(string name)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteEntityRef(name);
		});
	}

	public override void WriteCharEntity(char ch)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteCharEntity(ch);
		});
	}

	public override void WriteWhitespace(string ws)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteWhitespace(ws);
		});
	}

	public override void WriteString(string text)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteString(text);
		});
	}

	public override void WriteSurrogateCharEntity(char lowChar, char highChar)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteSurrogateCharEntity(lowChar, highChar);
		});
	}

	public override void WriteChars(char[] buffer, int index, int count)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteChars(buffer, index, count);
		});
	}

	public override void WriteRaw(char[] buffer, int index, int count)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteRaw(buffer, index, count);
		});
	}

	public override void WriteRaw(string data)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteRaw(data);
		});
	}

	public override void WriteBase64(byte[] buffer, int index, int count)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteBase64(buffer, index, count);
		});
	}

	public override void WriteBinHex(byte[] buffer, int index, int count)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteBinHex(buffer, index, count);
		});
	}

	public override void Close()
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.Close();
		});
	}

	public override void Flush()
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.Flush();
		});
	}

	public override string LookupPrefix(string ns)
	{
		string prefix = string.Empty;
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			prefix = _inner.LookupPrefix(ns);
		});
		return prefix;
	}

	public override void WriteNmToken(string name)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteNmToken(name);
		});
	}

	public override void WriteName(string name)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteName(name);
		});
	}

	public override void WriteQualifiedName(string localName, string ns)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteQualifiedName(localName, ns);
		});
	}

	public override void WriteValue(object value)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteValue(value);
		});
	}

	public override void WriteValue(string value)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteValue(value);
		});
	}

	public override void WriteValue(bool value)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteValue(value);
		});
	}

	public override void WriteValue(DateTime value)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteValue(value);
		});
	}

	public override void WriteValue(double value)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteValue(value);
		});
	}

	public override void WriteValue(int value)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteValue(value);
		});
	}

	public override void WriteValue(long value)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteValue(value);
		});
	}

	public override void WriteAttributes(XmlReader reader, bool defattr)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteAttributes(reader, defattr);
		});
	}

	public override void WriteNode(XmlReader reader, bool defattr)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteNode(reader, defattr);
		});
	}

	public override void WriteNode(XPathNavigator navigator, bool defattr)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			_inner.WriteNode(navigator, defattr);
		});
	}

	public new void Dispose()
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DefaultExceptionNoFilter, delegate
		{
			((IDisposable)_inner).Dispose();
		});
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (WriteState != WriteState.Closed)
			{
				Close();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}
}
