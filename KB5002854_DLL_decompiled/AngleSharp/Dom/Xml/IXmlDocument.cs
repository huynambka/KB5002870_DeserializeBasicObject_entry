using System;
using AngleSharp.Attributes;
using AngleSharp.Dom.Events;

namespace AngleSharp.Dom.Xml;

[DomName("XMLDocument")]
public interface IXmlDocument : IDocument, INode, IEventTarget, IMarkupFormattable, IParentNode, IGlobalEventHandlers, IDocumentStyle, INonElementParentNode, IDisposable
{
}
